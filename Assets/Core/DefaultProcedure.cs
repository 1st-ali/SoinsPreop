namespace SoinsPreop.Core
{
    public static class DefaultProcedure
    {
        public const string Id = "preop_signin_v1";
        public const string Title = "Préparation préopératoire (Sign In)";

        public static StepSpec[] Specs()
        {
            return new[]
            {
                new StepSpec("hand_hygiene",   "Hygiène des mains",                          true,  15),
                new StepSpec("greet_patient",  "Accueillir le patient (contact)",            false, 5,  "hand_hygiene"),
                new StepSpec("verify_identity","Vérifier l'identité sur le bracelet",        true,  15, "hand_hygiene"),
                new StepSpec("review_allergies","Vérifier allergies et prescription (dossier)", true, 15, "verify_identity"),
                new StepSpec("check_consent",  "Vérifier le consentement signé",             true,  15, "verify_identity"),
                new StepSpec("check_fasting",  "Vérifier le jeûne (dernier repas)",          true,  15, "verify_identity"),
                new StepSpec("measure_bp",     "Prendre la tension et le pouls",             false, 5,  "hand_hygiene", "greet_patient"),
                new StepSpec("measure_temp",   "Prendre la température et la SpO2",          false, 5,  "hand_hygiene", "greet_patient"),
                new StepSpec("remove_jewelry", "Retirer les bijoux",                         false, 5),
                new StepSpec("prepare_iv",     "Préparer la perfusion",                      false, 5,  "hand_hygiene", "verify_identity"),
                new StepSpec(ProcedureEngine.DecisionStepId, "Décision finale (bloc ou chirurgien)", true, 20,
                             "review_allergies", "check_consent", "check_fasting")
            };
        }
    }
}
