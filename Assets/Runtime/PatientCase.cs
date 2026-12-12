using UnityEngine;
using SoinsPreop.Core;

namespace SoinsPreop
{
    [CreateAssetMenu(menuName = "Soins/Cas de patient", fileName = "PatientCase")]
    public class PatientCase : ScriptableObject
    {
        public string id = "case";
        [Tooltip("Nom du patient dans le dossier.")]
        public string displayName = "Patient";
        [Tooltip("Nom écrit sur le bracelet d'identité. Vide = identique au dossier.")]
        public string braceletName = "";
        public string birthDate = "01/01/1980";
        public string[] allergies = new string[0];
        public string prescribedAntibiotic = "Céfazoline 2 g IV";

        [Header("Dernier repas")]
        [Tooltip("Heure de la préparation, format HH:mm (ex. 08:00).")]
        public string preparationTime = "08:00";
        [Tooltip("Heure du dernier repas, format HH:mm (ex. 20:00). Vide = on utilise « Last Meal Hours Ago ».")]
        public string lastMealTime = "";
        [Tooltip("Utilisé seulement si les deux heures ci-dessus ne sont pas renseignées.")]
        public float lastMealHoursAgo = 12f;

        public bool consentSigned = true;
        public int systolic = 120;
        public int diastolic = 78;
        public int pulse = 72;
        public float temperature = 36.8f;
        public int spo2 = 98;
        public Decision expectedDecision = Decision.Continue;
        [TextArea] public string explanation = "";

        public string BraceletLabel
        {
            get { return string.IsNullOrEmpty(braceletName) ? displayName : braceletName; }
        }

        public float HoursSinceLastMeal
        {
            get
            {
                int prep, meal;
                if (TryParseTime(preparationTime, out prep) && TryParseTime(lastMealTime, out meal))
                {
                    int diff = prep - meal;
                    if (diff < 0) diff += 24 * 60;  
                    return diff / 60f;
                }
                return lastMealHoursAgo;
            }
        }

        public static bool TryParseTime(string text, out int minutes)
        {
            minutes = 0;
            if (string.IsNullOrEmpty(text)) return false;
            string[] parts = text.Split(':');
            int h, m;
            if (parts.Length != 2 || !int.TryParse(parts[0], out h) || !int.TryParse(parts[1], out m)) return false;
            if (h < 0 || h > 23 || m < 0 || m > 59) return false;
            minutes = h * 60 + m;
            return true;
        }
    }
}
