using UnityEngine;

namespace SoinsPreop
{
    public class VitalsObject : StepInteractable
    {
        public enum VitalKind { BloodPressure, Temperature }

        [SerializeField] VitalKind kind = VitalKind.BloodPressure;

        protected override string StepId { get { return kind == VitalKind.BloodPressure ? "measure_bp" : "measure_temp"; } }
        protected override string PromptText { get { return kind == VitalKind.BloodPressure ? "Prendre la tension et le pouls" : "Prendre la température et la SpO2"; } }

        protected override string BuildFeedback(PatientCase c)
        {
            if (kind == VitalKind.BloodPressure)
                return "Tension : " + c.systolic + "/" + c.diastolic + " mmHg — pouls : " + c.pulse + "/min.";
            return "Température : " + c.temperature.ToString("0.0") + " °C — SpO2 : " + c.spo2 + " %.";
        }
    }
}
