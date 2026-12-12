using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SoinsPreop.Core;

namespace SoinsPreop.Tests
{
    public class SessionLogTests
    {
        static ProcedureEngine FinishedEngine()
        {
            ProcedureEngine e = new ProcedureEngine(DefaultProcedure.Specs(), Decision.Continue);
            e.Perform("hand_hygiene", 1.5f);
            e.Perform("verify_identity", 4.25f);
            e.SetDecision(Decision.Continue, 9f);
            return e;
        }

        [Test]
        public void Json_RoundTrip_ThenReplay_GivesTheSameReport()
        {
            ProcedureEngine e = FinishedEngine();
            Report original = e.BuildReport();
            SessionLog log = SessionLog.Create("proc", "case", "2026-01-01T00:00:00", 9f, e, original);

            SessionLog loaded = JsonUtility.FromJson<SessionLog>(JsonUtility.ToJson(log));
            Report replayed = loaded.Replay(DefaultProcedure.Specs());

            Assert.AreEqual(log.entries.Count, loaded.entries.Count);
            Assert.AreEqual(original.Score, replayed.Score);
            Assert.AreEqual(original.Passed, replayed.Passed);
        }

        [Test]
        public void Csv_HasOneLinePerAction_PlusHeader()
        {
            ProcedureEngine e = FinishedEngine();
            SessionLog log = SessionLog.Create("proc", "case", "t", 9f, e, e.BuildReport());
            string[] lines = SessionExporter.ToCsv(log).Split('\n').Where(l => l.Trim().Length > 0).ToArray();
            Assert.AreEqual(1 + log.entries.Count, lines.Length);
            StringAssert.StartsWith("temps_s;", lines[0]);
        }

        [Test]
        public void Csv_EscapesSeparatorsInNotes()
        {
            SessionLog log = new SessionLog();
            log.entries.Add(new JournalEntry { Time = 1f, StepId = "x", Status = StepStatus.Early, Note = "avant : a; b \"c\"" });
            string csv = SessionExporter.ToCsv(log);
            StringAssert.Contains("\"avant : a; b \"\"c\"\"\"", csv);
        }

        [Test]
        public void CorruptedFile_IsCaught_NotThrown()
        {
            string path = System.IO.Path.GetTempFileName();
            System.IO.File.WriteAllText(path, "{ ceci n'est pas du json");
            SessionLog log;
            LogAssert.ignoreFailingMessages = true;
            bool ok = SessionExporter.TryLoad(path, out log);
            LogAssert.ignoreFailingMessages = false;
            Assert.IsFalse(ok);
            System.IO.File.Delete(path);
        }
    }
}
