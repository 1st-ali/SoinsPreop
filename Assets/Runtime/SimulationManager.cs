using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SoinsPreop.Core;

namespace SoinsPreop
{
    public class SimulationManager : MonoBehaviour
    {
        static int s_startIndex;   

        [SerializeField] PatientCase[] cases;
        [SerializeField] ProcedureDefinition procedure;
        [SerializeField] ProcedureTracker tracker;

        public event Action SessionStarted;
        public event Action<Report> SessionEnded;

        public PatientCase CurrentCase { get; private set; }
        public int CaseIndex { get; private set; }
        public int CaseCount { get { return cases != null ? cases.Length : 0; } }
        public bool Running { get { return tracker != null && tracker.Running; } }
        public float Elapsed { get { return tracker != null ? tracker.Elapsed : 0f; } }
        public Report LastReport { get; private set; }
        public string LastExportMessage { get; private set; }

        bool _valid;

        void Awake()
        {
            _valid = Guard.Require(this, tracker, nameof(tracker));
            _valid &= Guard.Require(this, procedure, nameof(procedure));
            _valid &= Guard.RequireNotEmpty(this, cases, nameof(cases));
            if (_valid)
            {
                foreach (PatientCase c in cases)
                    _valid &= Guard.Require(this, c, "cases[]");
            }
        }

        void Start()
        {
            if (!_valid) return;
            BeginSession(Mathf.Clamp(s_startIndex, 0, cases.Length - 1));
        }

        void BeginSession(int index)
        {
            CaseIndex = index;
            CurrentCase = cases[index];
            try
            {
                tracker.Begin(procedure.ToSpecs(), CurrentCase.expectedDecision);
            }
            catch (ArgumentException ex)
            {
                Debug.LogError("[Soins] Procédure invalide (« " + procedure.name + " ») : " + ex.Message, procedure);
                return;
            }
            LastReport = null;
            if (SessionStarted != null) SessionStarted();
        }

        void Update()
        {
            if (!_valid) return;
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            if (kb.rKey.wasPressedThisFrame) Reload(CaseIndex);
            else if (kb.nKey.wasPressedThisFrame) Reload((CaseIndex + 1) % cases.Length);
        }

        void Reload(int index)
        {
            s_startIndex = index;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Decide(Decision decision)
        {
            if (!Running) return;   
            Report report = tracker.Finish(decision);
            LastReport = report;

            SessionLog log = SessionLog.Create(procedure.id, CurrentCase.id, tracker.StartedAtIso,
                                               tracker.Elapsed, tracker.Engine, report);
            string msg;
            SessionExporter.Export(log, out msg);
            LastExportMessage = msg;

            if (SessionEnded != null) SessionEnded(report);
        }
    }
}
