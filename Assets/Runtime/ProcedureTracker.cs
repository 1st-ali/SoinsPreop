using System;
using UnityEngine;
using SoinsPreop.Core;

namespace SoinsPreop
{
    public class ProcedureTracker : MonoBehaviour
    {
        public event Action<JournalEntry> StepRecorded;

        public ProcedureEngine Engine { get; private set; }
        public bool Running { get; private set; }
        public float Elapsed { get; private set; }
        public string StartedAtIso { get; private set; }

        void OnEnable() { SimEvents.ActionPerformed += OnAction; }
        void OnDisable() { SimEvents.ActionPerformed -= OnAction; }

        public void Begin(StepSpec[] specs, Decision expected)
        {
            Engine = new ProcedureEngine(specs, expected);
            Elapsed = 0f;
            StartedAtIso = DateTime.Now.ToString("o");
            Running = true;
        }

        void Update()
        {
            if (Running) Elapsed += Time.deltaTime;
        }

        void OnAction(string stepId)
        {
            if (!Running || Engine == null) return;
            JournalEntry e = Engine.Perform(stepId, Elapsed);
            if (e == null)
            {
                Debug.LogWarning("[Soins] Action inconnue ignorée : « " + stepId + " » (absente de la procédure).");
                return;
            }
            e.WallClock = DateTime.Now.ToString("o");
            if (StepRecorded != null) StepRecorded(e);
        }

        public Report Finish(Decision decision)
        {
            JournalEntry e = Engine.SetDecision(decision, Elapsed);
            Running = false;
            if (e != null)
            {
                e.WallClock = DateTime.Now.ToString("o");
                if (StepRecorded != null) StepRecorded(e);
            }
            return Engine.BuildReport();
        }
    }
}
