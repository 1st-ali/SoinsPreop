using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SoinsPreop.Core;

namespace SoinsPreop
{
    [CreateAssetMenu(menuName = "Soins/Procédure", fileName = "Procedure")]
    public class ProcedureDefinition : ScriptableObject
    {
        public string id = "procedure";
        public string title = "Procédure";
        public List<ProcedureStep> steps = new List<ProcedureStep>();

        public StepSpec[] ToSpecs()
        {
            return steps.Where(s => s != null).Select(s => s.ToSpec()).ToArray();
        }
    }
}
