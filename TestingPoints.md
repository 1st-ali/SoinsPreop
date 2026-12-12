# Testing Points — Projet : SoinsPreop (Simulation de soins préopératoires)

**Environnement de test :** Unity 6 (`6000.6.4f1`) — Scène `Assets/Scenes/ChambrePreop.unity`
**Tests automatisés :** `Assets/Tests/EditMode/` (Test Runner > EditMode)

---

- [x] **1. Toucher le patient avant l'hygiène des mains est enregistré comme une faute d'ordre.**
  - **Statut :** Validé (PASS)
  - **Justification :** `ProcedureEngine.Perform()` vérifie les prérequis (`MustFollow`) de chaque étape : le contact avant l'hygiène donne `greet_patient` = `Early` et `hand_hygiene` = `Late`, soit 2 fautes dans `OrderFaults`. Test : `TouchingPatientBeforeHandHygiene_IsAnOrderFault`.

- [x] **2. Les étapes à ordre libre se font dans n'importe quel ordre sans faute.**
  - **Statut :** Validé (PASS)
  - **Justification :** `review_allergies`, `check_consent` et `check_fasting` dépendent seulement de `verify_identity`, et `remove_jewelry` n'a aucun prérequis. Test : `UnorderedSteps_AnyOrder_NoFault` (3 ordres, toutes les entrées `OnTime`).

- [x] **3. Oublier une étape critique (la vérification d'identité) fait échouer la séance, même si tout le reste est juste.**
  - **Statut :** Validé (PASS)
  - **Justification :** `BuildReport()` met `Passed = false` dès qu'une étape critique est `Missing`. Test : `MissingCriticalStep_FailsEvenIfEverythingElseIsRight`.

- [x] **4. Le cas « allergie » n'est réussi qu'en appelant le chirurgien ; « continuer » est compté faux.**
  - **Statut :** Validé (PASS)
  - **Justification :** `Case2_Allergie.asset` attend `CallSurgeon`, et `DecisionCorrect` est faux pour toute autre décision, ce qui fait échouer la séance. Tests : `AllergyCase_ContinueIsCountedWrong` et `AllergyCase_CallSurgeonPasses`.

- [x] **5. Ajouter une étape dans le ScriptableObject change la procédure sans modifier le code.**
  - **Statut :** Validé (PASS)
  - **Justification :** `ProcedureDefinition.ToSpecs()` construit la procédure à partir des assets `ProcedureStep`, sans liste d'étapes en dur. Test : `AddingAStepInData_ChangesTheProcedureWithoutCodeChange`. À noter : pour réaliser la nouvelle étape en jeu, il faut aussi un objet interactif dans la scène.

- [x] **6. Le journal contient chaque action avec son horodatage ; le rejouer donne le même bilan.**
  - **Statut :** Validé (PASS)
  - **Justification :** Chaque `JournalEntry` porte `Time` et `WallClock`, exportés en JSON et CSV par `SessionExporter`. `ProcedureEngine.Replay()` redonne le même score et les mêmes statuts. Tests : `ReplayingTheJournal_GivesTheSameReport` et `Json_RoundTrip_ThenReplay_GivesTheSameReport`.

- [ ] **7. Pour aller plus loin : la version XR produit le même journal que la version écran pour les mêmes actions.**
  - **Statut :** Non realisé (pas de version XR dans le projet)
