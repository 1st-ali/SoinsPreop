using UnityEngine;

namespace SoinsPreop
{
    public class IvKitObject : StepInteractable
    {
        protected override string StepId { get { return "prepare_iv"; } }
        protected override string PromptText { get { return "Préparer la perfusion"; } }
        protected override string BuildFeedback(PatientCase c)
        {
            return "Perfusion préparée : cathéter, tubulure et soluté prêts.";
        }
    }
}
