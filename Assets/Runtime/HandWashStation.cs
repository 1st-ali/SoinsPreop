using UnityEngine;

namespace SoinsPreop
{
    public class HandWashStation : StepInteractable
    {
        protected override string StepId { get { return "hand_hygiene"; } }
        protected override string PromptText { get { return "Se laver les mains"; } }
        protected override string BuildFeedback(PatientCase c)
        {
            return "Vous vous lavez les mains : eau, savon, 40 secondes.";
        }
    }
}
