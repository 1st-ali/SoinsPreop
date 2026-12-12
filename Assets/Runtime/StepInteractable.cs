using UnityEngine;

namespace SoinsPreop
{
   
    public abstract class StepInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] protected SimulationManager sim;

        protected abstract string StepId { get; }
        protected abstract string PromptText { get; }
        protected abstract string BuildFeedback(PatientCase c);

        public string Prompt { get { return PromptText; } }

        protected virtual void Awake()
        {
            Guard.Require(this, sim, nameof(sim));
        }

        public void Interact(Interactor who)
        {
            if (sim == null || !sim.Running || sim.CurrentCase == null) return;
            SimEvents.RaiseFeedback(BuildFeedback(sim.CurrentCase));
            SimEvents.RaiseAction(StepId);
        }
    }
}
