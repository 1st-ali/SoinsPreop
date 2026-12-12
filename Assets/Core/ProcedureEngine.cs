using System;
using System.Collections.Generic;
using System.Linq;

namespace SoinsPreop.Core
{
    public class ProcedureEngine
    {
        public const string DecisionStepId = "final_decision";

        readonly List<StepSpec> _specs;
        readonly Dictionary<string, StepSpec> _byId = new Dictionary<string, StepSpec>();
        readonly Dictionary<string, JournalEntry> _done = new Dictionary<string, JournalEntry>();
        readonly List<JournalEntry> _doneOrder = new List<JournalEntry>();
        readonly List<JournalEntry> _journal = new List<JournalEntry>();

        public IReadOnlyList<JournalEntry> Journal { get { return _journal; } }
        public IReadOnlyList<StepSpec> Specs { get { return _specs; } }
        public Decision Expected { get; private set; }
        public Decision Decision { get; private set; }
        public bool Finished { get; private set; }

        public ProcedureEngine(IEnumerable<StepSpec> specs, Decision expected)
        {
            if (specs == null) throw new ArgumentNullException("specs");
            _specs = specs.ToList();
            foreach (StepSpec s in _specs)
            {
                if (string.IsNullOrEmpty(s.Id))
                    throw new ArgumentException("Une étape a un identifiant vide.");
                if (_byId.ContainsKey(s.Id))
                    throw new ArgumentException("Identifiant d'étape en double : " + s.Id);
                _byId[s.Id] = s;
            }
            Expected = expected;
        }

        public bool IsKnown(string stepId) { return stepId != null && _byId.ContainsKey(stepId); }
        public bool IsDone(string stepId) { return stepId != null && _done.ContainsKey(stepId); }

        public StepStatus GetStatus(string stepId)
        {
            JournalEntry e;
            return stepId != null && _done.TryGetValue(stepId, out e) ? e.Status : StepStatus.Missing;
        }

        public JournalEntry Perform(string stepId, float time)
        {
            StepSpec spec;
            if (Finished || stepId == null || !_byId.TryGetValue(stepId, out spec)) return null;

            JournalEntry entry = new JournalEntry { Time = time, StepId = stepId, Note = "" };

            if (_done.ContainsKey(stepId))
            {
                entry.Status = StepStatus.Repeat;
                _journal.Add(entry);
                return entry;
            }

            List<StepSpec> missing = spec.MustFollow
                .Where(p => _byId.ContainsKey(p) && !_done.ContainsKey(p))
                .Select(p => _byId[p])
                .ToList();

            if (missing.Count > 0)
            {
                entry.Status = StepStatus.Early;
                entry.Note = "avant : " + string.Join(", ", missing.Select(m => m.Text).ToArray());
            }
            else
            {
                List<StepSpec> dependents = _doneOrder
                    .Select(e => _byId[e.StepId])
                    .Where(s => s.MustFollow.Contains(stepId))
                    .ToList();
                if (dependents.Count > 0)
                {
                    entry.Status = StepStatus.Late;
                    entry.Note = "après : " + string.Join(", ", dependents.Select(d => d.Text).ToArray());
                }
                else
                {
                    entry.Status = StepStatus.OnTime;
                }
            }

            _done[stepId] = entry;
            _doneOrder.Add(entry);
            _journal.Add(entry);
            return entry;
        }

        public JournalEntry SetDecision(Decision decision, float time)
        {
            if (Finished) return null;
            JournalEntry e = Perform(DecisionStepId, time);
            Decision = decision;
            Finished = true;
            return e;
        }

        public Report BuildReport()
        {
            Report r = new Report();
            r.Expected = Expected;
            r.Decision = Decision;
            r.DecisionCorrect = Finished && Decision == Expected;
            r.Timeline.AddRange(_journal);

            int points = 0, max = 0;
            foreach (StepSpec spec in _specs)
            {
                JournalEntry e;
                _done.TryGetValue(spec.Id, out e);
                StepStatus status = e != null ? e.Status : StepStatus.Missing;

                r.Steps.Add(new StepResult
                {
                    Spec = spec,
                    Status = status,
                    Time = e != null ? e.Time : -1f,
                    Note = e != null ? e.Note : ""
                });

                max += spec.Weight;
                int p = 0;
                if (status == StepStatus.OnTime) p = spec.Weight;
                else if (status == StepStatus.Early || status == StepStatus.Late) p = spec.Weight / 2;
                if (spec.Id == DecisionStepId && !r.DecisionCorrect) p = 0;
                points += p;

                if (status == StepStatus.Missing && spec.Critical) r.MissingCritical.Add(spec);
                if (status == StepStatus.Early)
                    r.OrderFaults.Add(spec.Text + " : fait trop tôt (" + e.Note + ")");
                else if (status == StepStatus.Late)
                    r.OrderFaults.Add(spec.Text + " : fait trop tard (" + e.Note + ")");
            }

            r.Points = points;
            r.MaxPoints = max;
            r.Score = max > 0 ? (int)Math.Round(100.0 * points / max) : 0;
            r.Passed = r.MissingCritical.Count == 0 && r.DecisionCorrect;
            return r;
        }

        public static Report Replay(IEnumerable<StepSpec> specs, Decision expected,
                                    IEnumerable<JournalEntry> journal, Decision decision)
        {
            ProcedureEngine engine = new ProcedureEngine(specs, expected);
            foreach (JournalEntry e in journal)
            {
                if (e.StepId == DecisionStepId) engine.SetDecision(decision, e.Time);
                else engine.Perform(e.StepId, e.Time);
            }
            return engine.BuildReport();
        }
    }
}
