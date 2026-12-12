using UnityEngine;

namespace SoinsPreop
{
    public class ChartObject : StepInteractable
    {
        protected override string StepId { get { return "review_allergies"; } }
        protected override string PromptText { get { return "Consulter le dossier du patient"; } }
        protected override string BuildFeedback(PatientCase c)
        {
            return "Dossier de " + c.displayName + "\nAllergies : " + (c.allergies != null && c.allergies.Length > 0 ? string.Join(", ", c.allergies) : "aucune connue") + "\nAntibiotique prescrit : " + c.prescribedAntibiotic;
        }
    }
}
