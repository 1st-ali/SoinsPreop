using UnityEngine;

namespace SoinsPreop
{
    public class ConsentObject : StepInteractable
    {
        protected override string StepId { get { return "check_consent"; } }
        protected override string PromptText { get { return "Vérifier le formulaire de consentement"; } }
        protected override string BuildFeedback(PatientCase c)
        {
            return c.consentSigned ? "Consentement : signé et daté." : "Consentement : NON signé.";
        }
    }
}
