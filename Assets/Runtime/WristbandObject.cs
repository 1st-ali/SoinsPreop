using UnityEngine;

namespace SoinsPreop
{
    public class WristbandObject : StepInteractable
    {
        protected override string StepId { get { return "verify_identity"; } }
        protected override string PromptText { get { return "Lire le bracelet d'identité"; } }
        protected override string BuildFeedback(PatientCase c)
        {
            return "Bracelet : " + c.BraceletLabel + " — né(e) le " + c.birthDate + ".";
        }
    }
}
