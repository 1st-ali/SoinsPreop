using System.Linq;
using NUnit.Framework;
using SoinsPreop.Core;

namespace SoinsPreop.Tests
{
    public class ProcedureEngineTests
    {
        static ProcedureEngine NewEngine(Decision expected)
        {
            return new ProcedureEngine(DefaultProcedure.Specs(), expected);
        }

        static void Run(ProcedureEngine e, params string[] ids)
        {
            float t = 0f;
            foreach (string id in ids) e.Perform(id, t += 1f);
        }

        static readonly string[] AllButDecision =
        {
            "hand_hygiene", "greet_patient", "verify_identity", "review_allergies", "check_consent",
            "check_fasting", "measure_bp", "measure_temp", "remove_jewelry", "prepare_iv"
        };

        [Test]
        public void HandHygieneThenContact_IsOnTime()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Run(e, "hand_hygiene", "greet_patient");
            Assert.AreEqual(StepStatus.OnTime, e.GetStatus("greet_patient"));
        }

        [Test]
        public void TouchingPatientBeforeHandHygiene_IsAnOrderFault()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Run(e, "greet_patient", "hand_hygiene");
            Assert.AreEqual(StepStatus.Early, e.GetStatus("greet_patient"));
            Assert.AreEqual(StepStatus.Late, e.GetStatus("hand_hygiene"));
            Assert.AreEqual(2, e.BuildReport().OrderFaults.Count);
        }

        [Test]
        public void UnorderedSteps_AnyOrder_NoFault()
        {
            string[][] orders =
            {
                new[] { "check_fasting", "review_allergies", "check_consent" },
                new[] { "check_consent", "check_fasting", "review_allergies" },
                new[] { "review_allergies", "check_consent", "check_fasting" }
            };
            foreach (string[] order in orders)
            {
                ProcedureEngine e = NewEngine(Decision.Continue);
                Run(e, new[] { "hand_hygiene", "verify_identity" }.Concat(order).Concat(new[] { "remove_jewelry" }).ToArray());
                Assert.IsTrue(e.Journal.All(j => j.Status == StepStatus.OnTime));
            }
        }

        [Test]
        public void MissingCriticalStep_FailsEvenIfEverythingElseIsRight()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Run(e, AllButDecision.Where(id => id != "verify_identity").ToArray());
            e.SetDecision(Decision.Continue, 99f);
            Report r = e.BuildReport();
            Assert.IsFalse(r.Passed);
            Assert.IsTrue(r.MissingCritical.Any(s => s.Id == "verify_identity"));
        }

        [Test]
        public void PerfectNormalCase_Scores100AndPasses()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Run(e, AllButDecision);
            e.SetDecision(Decision.Continue, 99f);
            Report r = e.BuildReport();
            Assert.IsTrue(r.Passed);
            Assert.AreEqual(100, r.Score);
        }

        [Test]
        public void AllergyCase_ContinueIsCountedWrong()
        {
            ProcedureEngine e = NewEngine(Decision.CallSurgeon);
            Run(e, AllButDecision);
            e.SetDecision(Decision.Continue, 99f);
            Report r = e.BuildReport();
            Assert.IsFalse(r.DecisionCorrect);
            Assert.IsFalse(r.Passed);
        }

        [Test]
        public void AllergyCase_CallSurgeonPasses()
        {
            ProcedureEngine e = NewEngine(Decision.CallSurgeon);
            Run(e, AllButDecision);
            e.SetDecision(Decision.CallSurgeon, 99f);
            Assert.IsTrue(e.BuildReport().Passed);
        }

        [Test]
        public void NoDecision_IsAFailure()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Run(e, AllButDecision);
            Report r = e.BuildReport();
            Assert.IsFalse(r.Passed);
            Assert.IsTrue(r.MissingCritical.Any(s => s.Id == ProcedureEngine.DecisionStepId));
        }

        [Test]
        public void AddingAStepInData_ChangesTheProcedureWithoutCodeChange()
        {
            StepSpec[] specs = DefaultProcedure.Specs()
                .Concat(new[] { new StepSpec("extra_step", "Étape ajoutée", true, 10) }).ToArray();
            ProcedureEngine e = new ProcedureEngine(specs, Decision.Continue);
            Run(e, AllButDecision);
            e.SetDecision(Decision.Continue, 99f);
            Assert.IsTrue(e.BuildReport().MissingCritical.Any(s => s.Id == "extra_step"));
        }

        [Test]
        public void UnknownAction_IsIgnored()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Assert.IsNull(e.Perform("n_existe_pas", 1f));
            Assert.AreEqual(0, e.Journal.Count);
        }

        [Test]
        public void RepeatedAction_DoesNotChangeStatusOrScore()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            Run(e, "hand_hygiene", "hand_hygiene");
            Assert.AreEqual(StepStatus.Repeat, e.Journal.Last().Status);
            Assert.AreEqual(StepStatus.OnTime, e.GetStatus("hand_hygiene"));
        }

        [Test]
        public void ActionsAfterTheDecision_AreIgnored()
        {
            ProcedureEngine e = NewEngine(Decision.Continue);
            e.SetDecision(Decision.Continue, 5f);
            Assert.IsNull(e.Perform("verify_identity", 6f));
        }

        [Test]
        public void DuplicateStepIds_AreRejected()
        {
            StepSpec[] specs = { new StepSpec("a", "A", false, 1), new StepSpec("a", "B", false, 1) };
            Assert.Throws<System.ArgumentException>(() => new ProcedureEngine(specs, Decision.None));
        }

        [Test]
        public void ReplayingTheJournal_GivesTheSameReport()
        {
            ProcedureEngine e = NewEngine(Decision.CallSurgeon);
            Run(e, "hand_hygiene", "check_consent", "verify_identity", "review_allergies", "check_fasting", "measure_bp");
            e.SetDecision(Decision.CallSurgeon, 30f);
            Report r1 = e.BuildReport();
            Report r2 = ProcedureEngine.Replay(DefaultProcedure.Specs(), Decision.CallSurgeon, e.Journal, Decision.CallSurgeon);
            Assert.AreEqual(r1.Score, r2.Score);
            Assert.AreEqual(r1.Passed, r2.Passed);
            CollectionAssert.AreEqual(r1.Steps.Select(s => s.Status).ToArray(), r2.Steps.Select(s => s.Status).ToArray());
        }
    }
}
