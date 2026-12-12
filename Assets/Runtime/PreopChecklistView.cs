using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SoinsPreop.Core;

namespace SoinsPreop
{
    /// <summary>
    /// Liste de contrôle « PRE-OPERATIVE CHECKLIST » : titre, cadre marron, lignes avec case à cocher.
    /// À poser sur le panneau de la checklist (un objet UI avec RectTransform) : tout est construit par le code
    /// et remplit le rectangle du panneau. Chaque ligne peut regrouper plusieurs étapes de la procédure
    /// (ex. « Vital Signs » = tension + température). Les libellés se changent dans l'Inspector.
    /// </summary>
    public class PreopChecklistView : MonoBehaviour
    {
        [Serializable]
        public class Row
        {
            public string label;
            public string[] stepIds;

            public Row() { }
            public Row(string label, params string[] stepIds) { this.label = label; this.stepIds = stepIds; }
        }

        [SerializeField] string title = "PRE-OPERATIVE CHECKLIST";
        [Tooltip("Coché : une ligne par étape de la procédure (textes lus dans les ScriptableObjects). Décoché : on utilise la liste Rows ci-dessous.")]
        [SerializeField] bool useProcedureSteps = true;
        [SerializeField] Row[] rows;

        class RowView
        {
            public Image box;
            public GameObject checkA, checkB, bang, dot;
        }

        static readonly Color FrameColor = new Color(0.35f, 0.17f, 0.07f, 1f);
        static readonly Color PanelColor = new Color(0.52f, 0.48f, 0.47f, 0.95f);
        static readonly Color BoxEmpty = new Color(0.66f, 0.63f, 0.62f, 1f);
        static readonly Color BoxDone = new Color(0.30f, 0.80f, 0.40f, 1f);
        static readonly Color BoxWarn = new Color(1f, 0.69f, 0f, 1f);

        static Sprite s_round;

        RowView[] _views;
        Row[] _active;
        RectTransform _list;
        string _signature;
        Font _font;
        bool _built;

        public static Row[] DefaultRows()
        {
            return new[]
            {
                new Row("Hand Hygiene", "hand_hygiene"),
                new Row("Identification Verification", "verify_identity"),
                new Row("Allergy Verification", "review_allergies"),
                new Row("Surgical Consent", "check_consent"),
                new Row("Fasting Verification", "check_fasting"),
                new Row("Vital Signs", "measure_bp", "measure_temp"),
                new Row("IV Preparation", "prepare_iv"),
                new Row("Jewelry Removal", "remove_jewelry"),
                new Row("Final Handoff", ProcedureEngine.DecisionStepId)
            };
        }

        /// <summary>Construit le cadre (une seule fois). Les lignes arrivent avec la procédure.</summary>
        public void Build()
        {
            if (_built) return;
            RectTransform root = transform as RectTransform;
            if (root == null)
            {
                Debug.LogError("[Soins] PreopChecklistView doit être sur un objet UI (RectTransform) : « " + name + " ».", this);
                return;
            }
            _built = true;

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 20);

            // Titre
            RectTransform titleRt = NewRect("Title", root, new Vector2(0f, 0.89f), new Vector2(1f, 1f), 0f);
            Text t = AddText(titleRt, title, 30, TextAnchor.MiddleCenter, FontStyle.Bold);
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 14;
            t.resizeTextMaxSize = 32;

            // Cadre marron + panneau intérieur gris
            RectTransform frame = NewRect("Frame", root, new Vector2(0.03f, 0.01f), new Vector2(0.97f, 0.88f), 0f);
            AddImage(frame, FrameColor, 0.7f);
            RectTransform inner = NewRect("Inner", frame, Vector2.zero, Vector2.one, 8f);
            AddImage(inner, PanelColor, 1.2f);
            _list = NewRect("Rows", inner, Vector2.zero, Vector2.one, 6f);

            if (!useProcedureSteps)
            {
                if (rows == null || rows.Length == 0) rows = DefaultRows();
                BuildRows(rows);
            }
        }

        /// <summary>(Re)crée les lignes : une case + un libellé par ligne.</summary>
        void BuildRows(Row[] source)
        {
            for (int i = _list.childCount - 1; i >= 0; i--)
                Destroy(_list.GetChild(i).gameObject);

            _active = source;
            int n = source.Length;
            _views = new RowView[n];
            for (int i = 0; i < n; i++)
            {
                float yMax = 1f - (float)i / n;
                float yMin = 1f - (float)(i + 1) / n;
                RectTransform row = NewRect("Row " + (i + 1), _list, new Vector2(0f, yMin), new Vector2(1f, yMax), 0f);
                _views[i] = BuildRow(row, (i + 1) + ". " + source[i].label);
            }
        }

        static Row[] RowsFromSteps(IReadOnlyList<StepSpec> specs)
        {
            Row[] result = new Row[specs.Count];
            for (int i = 0; i < specs.Count; i++) result[i] = new Row(specs[i].Text, specs[i].Id);
            return result;
        }

        RowView BuildRow(RectTransform row, string text)
        {
            RowView v = new RowView();

            RectTransform box = NewRect("Box", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), 0f);
            box.pivot = new Vector2(0f, 0.5f);
            box.anchoredPosition = new Vector2(14f, 0f);
            box.sizeDelta = new Vector2(34f, 34f);
            v.box = AddImage(box, BoxEmpty, 2.5f);

            // Coche dessinée avec deux barres tournées (aucune police ni image requise)
            v.checkA = Bar(box, new Vector2(-6f, -3f), new Vector2(5f, 13f), 45f);
            v.checkB = Bar(box, new Vector2(4f, 1f), new Vector2(5f, 24f), -45f);

            RectTransform bang = NewRect("Bang", box, Vector2.zero, Vector2.one, 0f);
            AddText(bang, "!", 26, TextAnchor.MiddleCenter, FontStyle.Bold);
            v.bang = bang.gameObject;

            RectTransform dot = NewRect("Dot", box, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 0f);
            dot.sizeDelta = new Vector2(10f, 10f);
            AddImage(dot, new Color(1f, 1f, 1f, 0.7f), 2.5f);
            v.dot = dot.gameObject;

            RectTransform label = NewRect("Label", row, Vector2.zero, Vector2.one, 0f);
            label.offsetMin = new Vector2(60f, 2f);
            label.offsetMax = new Vector2(-8f, -2f);
            Text lt = AddText(label, text, 22, TextAnchor.MiddleLeft, FontStyle.Normal);
            lt.resizeTextForBestFit = true;
            lt.resizeTextMinSize = 12;
            lt.resizeTextMaxSize = 24;
            return v;
        }

        GameObject Bar(RectTransform parent, Vector2 pos, Vector2 size, float angle)
        {
            RectTransform rt = NewRect("Check", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 0f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = Color.white;
            img.raycastTarget = false;
            return rt.gameObject;
        }

        /// <summary>Met les cases à jour. engine = null : tout est décoché.</summary>
        public void Refresh(ProcedureEngine engine)
        {
            if (!_built) Build();
            if (!_built) return;

            // Une ligne par étape de la procédure : on reconstruit si la procédure change.
            if (useProcedureSteps && engine != null)
            {
                List<string> ids = new List<string>();
                foreach (StepSpec spec in engine.Specs) ids.Add(spec.Id);
                string signature = string.Join("|", ids.ToArray());
                if (signature != _signature)
                {
                    _signature = signature;
                    BuildRows(RowsFromSteps(engine.Specs));
                }
            }
            if (_views == null || _active == null) return;

            for (int i = 0; i < _views.Length; i++)
            {
                int known = 0, done = 0;
                bool order = false;
                if (engine != null && _active[i].stepIds != null)
                {
                    foreach (string id in _active[i].stepIds)
                    {
                        if (!engine.IsKnown(id)) continue;
                        known++;
                        StepStatus st = engine.GetStatus(id);
                        if (st == StepStatus.Missing) continue;
                        done++;
                        if (st == StepStatus.Early || st == StepStatus.Late) order = true;
                    }
                }

                bool complete = known > 0 && done == known;
                bool partial = done > 0 && !complete;
                RowView v = _views[i];
                v.box.color = complete ? (order ? BoxWarn : BoxDone) : BoxEmpty;
                v.checkA.SetActive(complete && !order);
                v.checkB.SetActive(complete && !order);
                v.bang.SetActive(complete && order);
                v.dot.SetActive(partial);
            }
        }

        // ---------- Utilitaires ----------

        static RectTransform NewRect(string name, Transform parent, Vector2 aMin, Vector2 aMax, float pad)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
            return rt;
        }

        static Image AddImage(RectTransform rt, Color color, float cornerScale)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = Rounded();
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = cornerScale;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        Text AddText(RectTransform rt, string content, int size, TextAnchor anchor, FontStyle style)
        {
            Text t = rt.gameObject.AddComponent<Text>();
            t.font = _font;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = anchor;
            t.color = Color.white;
            t.text = content;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        /// <summary>Carré à coins arrondis généré par le code (sprite 9-slice).</summary>
        static Sprite Rounded()
        {
            if (s_round != null) return s_round;
            const int size = 32;
            const int r = 10;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float cx = Mathf.Clamp(px, r, size - r);
                    float cy = Mathf.Clamp(py, r, size - r);
                    float dx = px - cx, dy = py - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d + 0.5f)));
                }
            }
            tex.Apply();
            s_round = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                                    SpriteMeshType.FullRect, new Vector4(r, r, r, r));
            return s_round;
        }
    }
}
