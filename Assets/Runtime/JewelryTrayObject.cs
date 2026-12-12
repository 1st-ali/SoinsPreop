using UnityEngine;

namespace SoinsPreop
{
    public class JewelryTrayObject : StepInteractable
    {
        protected override string StepId { get { return "remove_jewelry"; } }
        protected override string PromptText { get { return "Retirer les bijoux du patient"; } }
        protected override string BuildFeedback(PatientCase c)
        {
            return "Bijoux retirés et rangés dans le plateau.";
        }
    }
}
