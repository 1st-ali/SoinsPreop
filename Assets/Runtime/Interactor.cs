using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SoinsPreop
{
    public class Interactor : MonoBehaviour
    {
        [SerializeField] Camera cam;
        [SerializeField] SimulationManager sim;
        [SerializeField] DecisionController decision;
        [SerializeField] float range = 2.5f;
        [SerializeField] LayerMask mask = ~0;

        public event Action<string> PromptChanged;

        IInteractable _current;
        string _lastPrompt = "";

        void Awake()
        {
            Guard.Require(this, cam, nameof(cam));
            Guard.Require(this, sim, nameof(sim));
            Guard.Require(this, decision, nameof(decision));
        }

        void Update()
        {
            if (cam == null || sim == null || decision == null) return;

            _current = null;
            bool active = sim.Running && !decision.IsOpen;
            if (active)
            {
                Transform t = cam.transform;
                RaycastHit hit;
                if (Physics.Raycast(t.position, t.forward, out hit, range, mask, QueryTriggerInteraction.Ignore))
                    _current = hit.collider.GetComponentInParent<IInteractable>();
            }

            string prompt = _current != null ? "[E] " + _current.Prompt : "";
            if (prompt != _lastPrompt)
            {
                _lastPrompt = prompt;
                if (PromptChanged != null) PromptChanged(prompt);
            }

            Keyboard kb = Keyboard.current;
            if (_current != null && kb != null && kb.eKey.wasPressedThisFrame)
                _current.Interact(this);
        }
    }
}
