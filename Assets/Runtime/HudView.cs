using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SoinsPreop.Core;

namespace SoinsPreop
{
    
    public class HudView : MonoBehaviour
    {
        [Header("Game systems")]
        [SerializeField] SimulationManager sim;
        [SerializeField] ProcedureTracker tracker;
        [SerializeField] Interactor interactor;
        [SerializeField] DecisionController decision;

        [Header("Scene UI - Text components")]
        [SerializeField] Text prompt;
        [SerializeField] Text feedback;
        [SerializeField] Text header;
        [SerializeField] Text checklist;
        [SerializeField] Text decisionText;
        [SerializeField] Text reportLeft;
        [SerializeField] Text reportRight;

        [Header("Scene UI - Panels")]
        [SerializeField] GameObject feedbackPanel;
        [SerializeField] GameObject checklistPanel;
        [SerializeField] GameObject decisionPanel;
        [SerializeField] GameObject reportPanel;

        [Header("Styled checklist (optional - created automatically if empty)")]
        [SerializeField] PreopChecklistView checklistView;

        const string Green = "#4CD964";
        const string Orange = "#FFB000";
        const string Yellow = "#FFE066";
        const string Red = "#FF5C5C";
        const string Grey = "#AAAAAA";

        float feedbackUntil;
        int lastSecond = -1;
        bool valid;

        void Awake()
        {
            valid = Guard.Require(this, sim, nameof(sim));
            valid &= Guard.Require(this, tracker, nameof(tracker));
            valid &= Guard.Require(this, interactor, nameof(interactor));
            valid &= Guard.Require(this, decision, nameof(decision));

            valid &= RequireReference(prompt, nameof(prompt));
            valid &= RequireReference(feedback, nameof(feedback));
            valid &= RequireReference(header, nameof(header));
            valid &= RequireReference(decisionText, nameof(decisionText));
            valid &= RequireReference(reportLeft, nameof(reportLeft));
            valid &= RequireReference(reportRight, nameof(reportRight));
            valid &= RequireReference(feedbackPanel, nameof(feedbackPanel));
            valid &= RequireReference(checklistPanel, nameof(checklistPanel));
            valid &= RequireReference(decisionPanel, nameof(decisionPanel));
            valid &= RequireReference(reportPanel, nameof(reportPanel));

            if (checklistPanel != null) SetupChecklistView();
            if (checklistView == null) valid &= RequireReference(checklist, nameof(checklist));

            if (!valid) return;

            feedbackPanel.SetActive(false);
            decisionPanel.SetActive(false);
            reportPanel.SetActive(false);
            checklistPanel.SetActive(true);
        }

        
        void SetupChecklistView()
        {
            if (checklistView == null) checklistView = checklistPanel.GetComponent<PreopChecklistView>();
            if (checklistView == null && checklistPanel.transform is RectTransform)
                checklistView = checklistPanel.AddComponent<PreopChecklistView>();
            if (checklistView == null) return;

            Image background = checklistPanel.GetComponent<Image>();
            if (background != null) background.enabled = false;

            if (checklist != null)
            {
                if (checklist.gameObject != checklistPanel) checklist.gameObject.SetActive(false);
                else checklist.enabled = false;
            }
            checklistView.Build();
        }

        bool RequireReference(Object reference, string fieldName)
        {
            if (reference != null) return true;
            Debug.LogError("[HudView] Inspector reference is missing: " + fieldName, this);
            return false;
        }

        void OnEnable()
        {
            if (!valid) return;

            interactor.PromptChanged += OnPrompt;
            SimEvents.Feedback += OnFeedback;
            tracker.StepRecorded += OnStepRecorded;
            decision.Opened += OnDecisionOpened;
            decision.Closed += OnDecisionClosed;
            sim.SessionStarted += OnSessionStarted;
            sim.SessionEnded += OnSessionEnded;
        }

        void OnDisable()
        {
            if (!valid) return;

            interactor.PromptChanged -= OnPrompt;
            SimEvents.Feedback -= OnFeedback;
            tracker.StepRecorded -= OnStepRecorded;
            decision.Opened -= OnDecisionOpened;
            decision.Closed -= OnDecisionClosed;
            sim.SessionStarted -= OnSessionStarted;
            sim.SessionEnded -= OnSessionEnded;
        }

        void Update()
        {
            if (!valid) return;

            int sec = Mathf.FloorToInt(sim.Elapsed);
            if (sec != lastSecond)
            {
                lastSecond = sec;
                RefreshHeader();
            }

            if (feedbackPanel.activeSelf && Time.time > feedbackUntil)
                feedbackPanel.SetActive(false);

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.tabKey.wasPressedThisFrame && sim.Running)
                checklistPanel.SetActive(!checklistPanel.activeSelf);
        }

        void RefreshHeader()
        {
            int seconds = Mathf.FloorToInt(sim.Elapsed);
            PatientCase current = sim.CurrentCase;
            header.text =
                "CAS " + (sim.CaseIndex + 1) + "/" + sim.CaseCount +
                "  |  " + current.displayName +
                "\nScénario : " + current.id.ToUpper() +
                "\nDurée : " + (seconds / 60).ToString("00") + ":" +
                (seconds % 60).ToString("00") +
                "\n<size=16>Tab : liste de contrôle   ·   R : recommencer   ·   N : cas suivant</size>";
        }

        void OnPrompt(string message)
        {
            prompt.text = message;
        }

        void OnFeedback(string message)
        {
            feedback.text = message;
            feedbackPanel.SetActive(true);
            feedbackUntil = Time.time + 7f;
        }

        void OnStepRecorded(JournalEntry entry)
        {
            RefreshChecklist();

            if (entry.Status == StepStatus.Early || entry.Status == StepStatus.Late)
            {
                feedback.text += "\n<color=" + Orange + ">Ordre : action " +
                    (entry.Status == StepStatus.Early ? "trop tôt" : "trop tard") +
                    " (" + entry.Note + ")</color>";
                feedbackPanel.SetActive(true);
                feedbackUntil = Time.time + 7f;
            }
        }

        void OnDecisionOpened()
        {
            decisionPanel.SetActive(true);
            decisionText.text =
                "<b>DÉCISION FINALE</b>\n\n" +
                "1  —  Tout est conforme : transmettre le patient au bloc\n\n" +
                "2  —  Anomalie : arrêter et appeler le chirurgien\n\n" +
                "<size=18>Échap : annuler (pavé numérique accepté)</size>";
        }

        void OnDecisionClosed()
        {
            decisionPanel.SetActive(false);
        }

        void OnSessionStarted()
        {
            reportPanel.SetActive(false);
            feedbackPanel.SetActive(false);
            checklistPanel.SetActive(true);
            RefreshHeader();
            RefreshChecklist();
        }

        void RefreshChecklist()
        {
            if (tracker.Engine == null) return;

            if (checklistView != null)
            {
                checklistView.Refresh(tracker.Engine);
                return;
            }

            StringBuilder sb = new StringBuilder("<b>Liste de contrôle</b>\n\n");
            foreach (StepSpec step in tracker.Engine.Specs)
            {
                StepStatus status = tracker.Engine.GetStatus(step.Id);
                string box = status == StepStatus.Missing ? "[  ]" : "[x]";
                string color = status == StepStatus.OnTime ? Green :
                    status == StepStatus.Early ? Orange :
                    status == StepStatus.Late ? Yellow : "#FFFFFF";

                sb.Append("<color=").Append(color).Append('>')
                    .Append(box).Append(' ').Append(step.Text);
                if (step.Critical) sb.Append(" *");
                sb.Append("</color>\n");
            }

            sb.Append("\n<size=16>* = étape critique</size>");
            checklist.text = sb.ToString();
        }

        void OnSessionEnded(Report result)
        {
            prompt.text = "";
            feedbackPanel.SetActive(false);
            checklistPanel.SetActive(false);
            reportPanel.SetActive(true);

            Dictionary<string, string> names = new Dictionary<string, string>();
            foreach (StepSpec step in tracker.Engine.Specs)
                names[step.Id] = step.Text;

            StringBuilder left = new StringBuilder("<b>Chronologie</b>\n\n");
            foreach (JournalEntry entry in result.Timeline)
            {
                int time = Mathf.FloorToInt(entry.Time);
                string stepName = names.ContainsKey(entry.StepId) ? names[entry.StepId] : entry.StepId;

                left.Append('[').Append((time / 60).ToString("00")).Append(':')
                    .Append((time % 60).ToString("00")).Append("] ")
                    .Append("<color=").Append(StatusColor(entry.Status)).Append('>')
                    .Append(stepName).Append(" — ").Append(StatusLabel(entry.Status))
                    .Append("</color>\n");
            }

            left.Append("\n<b>Étapes</b>\n");
            foreach (StepResult step in result.Steps)
            {
                if (step.Status != StepStatus.Missing) continue;

                string color = step.Spec.Critical ? Red : Grey;
                left.Append("<color=").Append(color).Append('>')
                    .Append(step.Spec.Critical ? "CRITIQUE oubliée : " : "Oubliée : ")
                    .Append(step.Spec.Text).Append("</color>\n");
            }
            reportLeft.text = left.ToString();

            PatientCase patientCase = sim.CurrentCase;
            int total = Mathf.FloorToInt(sim.Elapsed);
            StringBuilder right = new StringBuilder();
            right.Append("<b>BILAN</b>\n");
            right.Append("Cas ").Append(sim.CaseIndex + 1).Append('/')
                .Append(sim.CaseCount).Append(" : ").Append(patientCase.displayName).Append("\n\n");
            right.Append("<size=34><color=").Append(result.Passed ? Green : Red).Append("><b>")
                .Append(result.Passed ? "SÉANCE RÉUSSIE" : "SÉANCE ÉCHOUÉE")
                .Append("</b></color></size>\n");
            right.Append("Score : ").Append(result.Score).Append(" / 100   ·   Durée : ")
                .Append((total / 60).ToString("00")).Append(':')
                .Append((total % 60).ToString("00")).Append("\n\n");
            right.Append("Décision : ").Append(DecisionLabel(result.Decision)).Append(" — ")
                .Append(result.DecisionCorrect
                    ? "<color=" + Green + ">correcte</color>"
                    : "<color=" + Red + ">incorrecte</color> (attendu : " +
                      DecisionLabel(result.Expected) + ")")
                .Append("\n\n");

            if (result.MissingCritical.Count > 0)
            {
                right.Append("<color=").Append(Red).Append("><b>Étapes critiques oubliées :</b></color>\n");
                foreach (StepSpec step in result.MissingCritical)
                    right.Append("<color=").Append(Red).Append(">• ")
                        .Append(step.Text).Append("</color>\n");
                right.Append('\n');
            }

            if (result.OrderFaults.Count > 0)
            {
                right.Append("<color=").Append(Orange).Append("><b>Fautes d'ordre :</b></color>\n");
                foreach (string fault in result.OrderFaults)
                    right.Append("<color=").Append(Orange).Append(">• ")
                        .Append(fault).Append("</color>\n");
                right.Append('\n');
            }

            if (!string.IsNullOrEmpty(patientCase.explanation))
                right.Append("<b>Ce qu'il fallait voir :</b>\n")
                    .Append(patientCase.explanation).Append("\n\n");

            right.Append("<size=18><b>R</b> : recommencer ce cas   ·   <b>N</b> : cas suivant</size>");
            reportRight.text = right.ToString();
        }

        static string StatusColor(StepStatus status)
        {
            switch (status)
            {
                case StepStatus.OnTime: return Green;
                case StepStatus.Early: return Orange;
                case StepStatus.Late: return Yellow;
                default: return Grey;
            }
        }

        static string StatusLabel(StepStatus status)
        {
            switch (status)
            {
                case StepStatus.OnTime: return "dans l'ordre";
                case StepStatus.Early: return "trop tôt";
                case StepStatus.Late: return "trop tard";
                case StepStatus.Repeat: return "répétée";
                default: return "manquante";
            }
        }

        static string DecisionLabel(Decision value)
        {
            switch (value)
            {
                case Decision.Continue: return "transmettre au bloc";
                case Decision.CallSurgeon: return "arrêter et appeler le chirurgien";
                default: return "aucune";
            }
        }
    }
}
