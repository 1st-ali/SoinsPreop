using System;
using UnityEngine;
using UnityEngine.InputSystem;
using SoinsPreop.Core;

namespace SoinsPreop
{
   
    public class DecisionController : MonoBehaviour
    {
        [SerializeField] SimulationManager sim;

        public bool IsOpen { get; private set; }
        public event Action Opened;
        public event Action Closed;

        void Awake() { Guard.Require(this, sim, nameof(sim)); }
        void OnEnable() { SimEvents.DecisionRequested += Open; }
        void OnDisable() { SimEvents.DecisionRequested -= Open; }

        void Open()
        {
            if (sim == null || !sim.Running || IsOpen) return;
            IsOpen = true;
            if (Opened != null) Opened();
        }

        void Close()
        {
            IsOpen = false;
            if (Closed != null) Closed();
        }

        void Update()
        {
            if (!IsOpen) return;
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) Choose(Decision.Continue);
            else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) Choose(Decision.CallSurgeon);
            else if (kb.escapeKey.wasPressedThisFrame) Close();
        }

        void Choose(Decision d)
        {
            Close();
            sim.Decide(d);
        }
    }
}
