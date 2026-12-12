using NUnit.Framework;
using UnityEngine;

namespace SoinsPreop.Tests
{
    public class PatientCaseTests
    {
        static PatientCase New(string prep, string meal, float fallback = 12f)
        {
            PatientCase c = ScriptableObject.CreateInstance<PatientCase>();
            c.preparationTime = prep;
            c.lastMealTime = meal;
            c.lastMealHoursAgo = fallback;
            return c;
        }

        [Test]
        public void HoursSinceLastMeal_SameDay() { Assert.AreEqual(2f, New("08:00", "06:00").HoursSinceLastMeal, 0.001f); }

        [Test]
        public void HoursSinceLastMeal_MealTheDayBefore() { Assert.AreEqual(12f, New("08:00", "20:00").HoursSinceLastMeal, 0.001f); }

        [Test]
        public void HoursSinceLastMeal_FallsBackWhenTimesMissingOrInvalid()
        {
            Assert.AreEqual(7f, New("08:00", "", 7f).HoursSinceLastMeal, 0.001f);
            Assert.AreEqual(7f, New("08:00", "25:99", 7f).HoursSinceLastMeal, 0.001f);
            Assert.AreEqual(7f, New("08:00", "abc", 7f).HoursSinceLastMeal, 0.001f);
        }

        [Test]
        public void BraceletLabel_FallsBackToChartName()
        {
            PatientCase c = ScriptableObject.CreateInstance<PatientCase>();
            c.displayName = "Karim Alaoui";
            Assert.AreEqual("Karim Alaoui", c.BraceletLabel);
            c.braceletName = "K. Alaoui";
            Assert.AreEqual("K. Alaoui", c.BraceletLabel);
        }
    }
}
