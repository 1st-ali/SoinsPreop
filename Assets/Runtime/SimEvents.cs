using System;
using UnityEngine;
using SoinsPreop.Core;

namespace SoinsPreop
{
    public static class SimEvents
    {
        public static event Action<string> ActionPerformed;  
        public static event Action<string> Feedback;          
        public static event Action DecisionRequested;         

        public static void RaiseAction(string stepId) { if (ActionPerformed != null) ActionPerformed(stepId); }
        public static void RaiseFeedback(string message) { if (Feedback != null) Feedback(message); }
        public static void RaiseDecisionRequested() { if (DecisionRequested != null) DecisionRequested(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            ActionPerformed = null;
            Feedback = null;
            DecisionRequested = null;
        }
    }
}
