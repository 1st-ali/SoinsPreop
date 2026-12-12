using UnityEngine;

namespace SoinsPreop
{
    public class PatientContact : StepInteractable
    {
        public enum ContactKind { Greet, AskFasting }

        [SerializeField] ContactKind kind = ContactKind.Greet;

        protected override string StepId { get { return kind == ContactKind.Greet ? "greet_patient" : "check_fasting"; } }
        protected override string PromptText { get { return kind == ContactKind.Greet ? "Accueillir le patient (contact)" : "Demander le dernier repas"; } }

        protected override string BuildFeedback(PatientCase c)
        {
            if (kind == ContactKind.Greet)
                return "Vous vous présentez et touchez doucement l'épaule du patient.";
            string when = string.IsNullOrEmpty(c.lastMealTime) ? "" : " à " + c.lastMealTime;
            return "Le patient répond : « J'ai mangé pour la dernière fois" + when + ", il y a " + c.HoursSinceLastMeal.ToString("0.#") + " heures. »";
        }
    }
}
