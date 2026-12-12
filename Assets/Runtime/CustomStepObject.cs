using UnityEngine;

namespace SoinsPreop
{
    public class CustomStepObject : StepInteractable
    {
        [SerializeField] string stepId = "new_step";
        [SerializeField] string prompt = "Utiliser";
        [SerializeField, TextArea] string message = "Action effectuée.";

        protected override string StepId { get { return stepId; } }
        protected override string PromptText { get { return prompt; } }
        protected override string BuildFeedback(PatientCase c) { return message; }
    }
}
