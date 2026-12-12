using UnityEngine;
using SoinsPreop.Core;

namespace SoinsPreop
{
    [CreateAssetMenu(menuName = "Soins/Étape de procédure", fileName = "Step")]
    public class ProcedureStep : ScriptableObject
    {
        public string id;
        [TextArea] public string text;
        public bool critical;
        public int weight = 5;
        [Tooltip("Identifiants des étapes qui doivent précéder celle-ci (vide = ordre libre).")]
        public string[] mustFollow = new string[0];

        public StepSpec ToSpec()
        {
            return new StepSpec(id, text, critical, weight, mustFollow);
        }
    }
}
