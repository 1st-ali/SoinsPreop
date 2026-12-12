using System;
using System.Collections.Generic;
using SoinsPreop.Core;

namespace SoinsPreop
{
    [Serializable]
    public class SessionLog
    {
        public int version = 1;
        public string procedureId;
        public string caseId;
        public string startedAt;
        public float duration;
        public Decision decision;
        public Decision expectedDecision;
        public int score;
        public bool passed;
        public List<JournalEntry> entries = new List<JournalEntry>();

        public static SessionLog Create(string procedureId, string caseId, string startedAt,
                                        float duration, ProcedureEngine engine, Report report)
        {
            SessionLog log = new SessionLog();
            log.procedureId = procedureId;
            log.caseId = caseId;
            log.startedAt = startedAt;
            log.duration = duration;
            log.decision = engine.Decision;
            log.expectedDecision = engine.Expected;
            log.score = report.Score;
            log.passed = report.Passed;
            log.entries.AddRange(engine.Journal);
            return log;
        }

        public Report Replay(IEnumerable<StepSpec> specs)
        {
            return ProcedureEngine.Replay(specs, expectedDecision, entries, decision);
        }
    }
}
