using UnityEngine;

namespace SoinsPreop
{
    public class PhoneObject : MonoBehaviour, IInteractable
    {
        public string Prompt { get { return "Décision finale : bloc ou chirurgien"; } }

        public void Interact(Interactor who)
        {
            SimEvents.RaiseDecisionRequested();
        }
    }
}
