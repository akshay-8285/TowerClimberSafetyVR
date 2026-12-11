# Tower Climber Safety VR — UI Text & Voice Narration Inventory

This document inventories every English text string currently displayed (statically in `Assets/Scenes/SampleScene.unity` or dynamically in C# scripts) across the training flow, without altering any wording.

---

## 1. Safety Briefing

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| UI-only *(header)* | `SafetyBriefing` | `Tower Climber Safety VR - Safety Briefing` | `Environment/StartArea/BriefingUICanvas/BriefingTitleText` | `SampleScene.unity` | Visual panel header *(paired with `NAR_01` if narrated)* |
| `NAR_01` | `SafetyBriefing` | `Follow the mandatory safety workflow in order:`<br>`  1. Checkpoint 1: Inspect harness & lanyard at Inspection Station.`<br>`  2. Checkpoint 2: Check fall-protection rail at Tower Base.`<br>`  3. Climb the vertical ladder onto the working platform.`<br>`  4. Checkpoint 3: Inspect electrical hazards before starting work.`<br><br>`Pass Criteria: Complete all 3 checkpoints with 0 mistakes.` | `Environment/StartArea/BriefingUICanvas/BriefingBodyText` | `SampleScene.unity` | On entering `SafetyBriefing` stage (scene start) |
| UI-only *(status)* | `SafetyBriefing` | `Review the steps above and click "Start Training".` | `Environment/StartArea/BriefingUICanvas/BriefingStatusText` | `TrainingManager.cs` (`ApplyStageState`, line 222) & `SampleScene.unity` | Visual prompt under briefing *(optional addendum to `NAR_01`)* |
| UI-only *(button)* | `SafetyBriefing` | `Start Training` | `Environment/StartArea/BriefingUICanvas/StartTrainingButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| `NAR_02` | `Checkpoint1_HarnessInspection` | `Briefing Complete — Next: Checkpoint 1 (Inspection Station).` | `Environment/StartArea/BriefingUICanvas/BriefingStatusText` | `TrainingManager.cs` (`ApplyStageState`, line 236) | Immediately when trainee clicks **Start Training** (`BeginTraining`) |

---

## 2. Checkpoint 1 – Harness and Lanyard Inspection

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `NAR_03` | `Checkpoint1_HarnessInspection` | `Checkpoint 1: Harness & Lanyard Inspection`<br>`Inspect the safety harness and lanyard on the table for frayed webbing, tears, or damaged hardware, then choose an option below.` | `InspectionStation/InspectionUICanvas/Panel/InstructionText` | `HarnessInspectionCheckpoint.cs` (`ResetDisplay`, lines 148–149) & `SampleScene.unity` | On entering `Checkpoint1_HarnessInspection` (or when trainee arrives at `InspectionStation`) |
| UI-only *(status)* | `Checkpoint1_HarnessInspection` | `Awaiting inspection decision...` | `InspectionStation/InspectionUICanvas/Panel/FeedbackText` | `HarnessInspectionCheckpoint.cs` (`ResetDisplay`, line 155) & `SampleScene.unity` | Visual waiting status (not spoken) |
| Optional *(locked)* | `SafetyBriefing` | `Locked. Click "Start Training" at the Safety Briefing first.` | `InspectionStation/InspectionUICanvas/Panel/FeedbackText` | `TrainingManager.cs` (`ApplyStageState`, line 224) | Shown visually while CP1 is locked during `SafetyBriefing` |
| UI-only *(button)* | `Checkpoint1_HarnessInspection` | `Equipment is Safe` | `InspectionStation/InspectionUICanvas/Panel/SafeButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| UI-only *(button)* | `Checkpoint1_HarnessInspection` | `Equipment is Damaged` | `InspectionStation/InspectionUICanvas/Panel/DamagedButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| UI-only *(counter)* | `SafetyBriefing` – `Completed` | `Status: {Pending \| LOCKED \| Try Again \| PASSED}   \|   Mistakes: {MistakeCount}` | `InspectionStation/InspectionUICanvas/Panel/StatusText` | `HarnessInspectionCheckpoint.cs` (`UpdateStatusText`, line 202) & `SampleScene.unity` | Dynamic status/counter readout (not spoken) |

---

## 3. Checkpoint 2 – Safe Climbing and Fall Protection

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `NAR_06` | `Checkpoint2_FallProtection` | `Checkpoint 1 Passed — Next: Checkpoint 2 (Tower Base).` | `Environment/StartArea/BriefingUICanvas/BriefingStatusText` | `TrainingManager.cs` (`ApplyStageState`, line 248) | On transitioning into `Checkpoint2_FallProtection` after CP1 passes |
| `NAR_07` | `Checkpoint2_FallProtection` | `Checkpoint 2: Safe Climbing & Fall Protection`<br>`Inspect the fall-protection rail and carabiner connection on the left side of the ladder before climbing, then choose an option below.` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/InstructionText` | `ClimbingSafetyCheckpoint.cs` (`ResetDisplay`, lines 150–151) & `SampleScene.unity` | On entering `Checkpoint2_FallProtection` (after CP1 passes) |
| UI-only *(status)* | `Checkpoint2_FallProtection` | `Awaiting pre-climb safety check...` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/FeedbackText` | `ClimbingSafetyCheckpoint.cs` (`ResetDisplay`, line 157) & `SampleScene.unity` | Visual waiting status (not spoken) |
| Optional *(locked)* | `SafetyBriefing` – `Checkpoint1_HarnessInspection` | `Locked. Complete Checkpoint 1 first.` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/FeedbackText` | `TrainingManager.cs` (`ApplyStageState`, lines 226 & 240) | Shown visually while CP2 is locked before CP1 passes |
| UI-only *(button)* | `Checkpoint2_FallProtection` | `Continue Climbing` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/ContinueClimbingButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| UI-only *(button)* | `Checkpoint2_FallProtection` | `Stop and Report` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/StopAndReportButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| UI-only *(counter)* | `SafetyBriefing` – `Completed` | `Status: {Pending \| LOCKED \| Try Again \| PASSED}   \|   Mistakes: {MistakeCount}` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/StatusText` | `ClimbingSafetyCheckpoint.cs` (`UpdateStatusText`, line 204) & `SampleScene.unity` | Dynamic status/counter readout (not spoken) |

---

## 4. Ladder Climbing Instructions

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `NAR_10` | `ClimbToPlatform` | `Checkpoint 2 Passed — Climb the ladder to the working platform.` | `Environment/StartArea/BriefingUICanvas/BriefingStatusText` | `TrainingManager.cs` (`ApplyStageState`, line 258) | On transitioning into `ClimbToPlatform` after CP2 passes |
| `NAR_11` | `SafetyBriefing` – `Checkpoint2_FallProtection` | `Locked: Complete Checkpoint 2 First` | `Environment/VerticalLadder/LadderClimbPromptCanvas/ClimbPromptBadge/PromptText` | `ClickLadderClimber.cs` (`ShowLockedPrompt`, line 471) | When entering `LadderApproachTrigger` while `ClimbingAllowed == false` |
| `NAR_12` | `ClimbToPlatform` | `Press Left Click to Climb` | `Environment/VerticalLadder/LadderClimbPromptCanvas/ClimbPromptBadge/PromptText` | `ClickLadderClimber.cs` (`EnterApproachContext`, line 464) & `SampleScene.unity` | When entering `LadderApproachTrigger` (or when CP2 unlocks while already inside trigger) |

---

## 5. Checkpoint 3 – Electrical and Site Hazard Awareness

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `NAR_13` | `Checkpoint3_ElectricalHazard` | `Top Platform Reached — Next: Checkpoint 3 (Hazard Check).` | `Environment/StartArea/BriefingUICanvas/BriefingStatusText` | `TrainingManager.cs` (`ApplyStageState`, line 266) | When player lands on `TopPlatformAnchor` (`OnReachedTopPlatform`) |
| `NAR_14` | `Checkpoint3_ElectricalHazard` | `Checkpoint 3: Electrical & Site Hazard Awareness`<br>`Inspect the working platform and electrical equipment before starting work. Do NOT touch or attempt to repair damaged electrical equipment.` | `ElectricalHazardStation/HazardUICanvas/Panel/InstructionText` | `ElectricalHazardCheckpoint.cs` (`ResetDisplay`, lines 149–151) & `SampleScene.unity` | On entering `Checkpoint3_ElectricalHazard` upon reaching the top platform |
| UI-only *(status)* | `Checkpoint3_ElectricalHazard` | `Awaiting site safety assessment...` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `ElectricalHazardCheckpoint.cs` (`ResetDisplay`, line 157) & `SampleScene.unity` | Visual waiting status (not spoken) |
| Optional *(locked)* | `SafetyBriefing` | `Locked. Reach the working platform first.` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `TrainingManager.cs` (`ApplyStageState`, line 228) | Shown visually on CP3 during `SafetyBriefing` |
| Optional *(locked)* | `Checkpoint1_HarnessInspection` – `Checkpoint2_FallProtection` | `Locked. Complete Checkpoint 2 and climb to the platform.` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `TrainingManager.cs` (`ApplyStageState`, lines 242 & 252) | Shown visually on CP3 during `Checkpoint1` and `Checkpoint2` |
| Optional *(locked)* | `ClimbToPlatform` | `Locked. Climb to the working platform first.` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `TrainingManager.cs` (`ApplyStageState`, line 262) | Shown visually on CP3 while climbing before reaching platform |
| UI-only *(button)* | `Checkpoint3_ElectricalHazard` | `Area is Safe` | `ElectricalHazardStation/HazardUICanvas/Panel/SafeButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| UI-only *(button)* | `Checkpoint3_ElectricalHazard` | `Area is Unsafe` | `ElectricalHazardStation/HazardUICanvas/Panel/UnsafeButton/Label` | `SampleScene.unity` | Button label (not spoken) |
| UI-only *(counter)* | `SafetyBriefing` – `Completed` | `Status: {Pending \| LOCKED \| Try Again \| PASSED}   \|   Mistakes: {MistakeCount}` | `ElectricalHazardStation/HazardUICanvas/Panel/StatusText` | `ElectricalHazardCheckpoint.cs` (`UpdateStatusText`, line 204) & `SampleScene.unity` | Dynamic status/counter readout (not spoken) |

---

## 6. Correct Answer Feedback

### Active Scene Configuration *(used in current `SampleScene`)*

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `NAR_05` | `Checkpoint1_HarnessInspection` | `Checkpoint Passed! You spotted the frayed lanyard webbing and damaged hook, rejected the unsafe gear, and tagged it out of service.` | `InspectionStation/InspectionUICanvas/Panel/FeedbackText` | `HarnessInspectionCheckpoint.cs` (`SelectEquipmentDamaged`, lines 135–136) | On selecting **Equipment is Damaged** (`m_IsEquipmentDamaged == true`) |
| `NAR_09` | `Checkpoint2_FallProtection` | `Checkpoint Passed! You noticed the unsecured fall-protection connection, refused to climb, remained safely on the ground, and reported the issue so it can be secured before anyone ascends.` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/FeedbackText` | `ClimbingSafetyCheckpoint.cs` (`SelectStopAndReport`, lines 137–138) | On selecting **Stop and Report** (`m_IsFallProtectionSecured == false`) |
| `NAR_16` | `Checkpoint3_ElectricalHazard` | `Checkpoint Passed! Stop work immediately, do NOT touch or attempt to repair the damaged electrical equipment, stay clear of the hazard, and report it to a supervisor or authorized person.` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `ElectricalHazardCheckpoint.cs` (`SelectAreaUnsafe`, lines 136–137) | On selecting **Area is Unsafe** (`m_HasElectricalHazard == true`) |

### Alternate Inspector-Flag Variants *(inactive unless Inspector flags are changed)*

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `ALT_01` | `Checkpoint1_HarnessInspection` | `Passed! The harness and lanyard passed inspection and are safe for climbing.` | `InspectionStation/InspectionUICanvas/Panel/FeedbackText` | `HarnessInspectionCheckpoint.cs` (`SelectEquipmentSafe`, line 121) | On selecting **Equipment is Safe** when `m_IsEquipmentDamaged == false` |
| `ALT_02` | `Checkpoint2_FallProtection` | `Passed! Fall protection is properly secured and ready for safe climbing.` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/FeedbackText` | `ClimbingSafetyCheckpoint.cs` (`SelectContinueClimbing`, line 123) | On selecting **Continue Climbing** when `m_IsFallProtectionSecured == true` |
| `ALT_03` | `Checkpoint3_ElectricalHazard` | `Passed! No electrical or site hazards were found—you may proceed with work.` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `ElectricalHazardCheckpoint.cs` (`SelectAreaSafe`, line 122) | On selecting **Area is Safe** when `m_HasElectricalHazard == false` |

---

## 7. Incorrect Answer Feedback

### Active Scene Configuration *(used in current `SampleScene`)*

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `NAR_04` | `Checkpoint1_HarnessInspection` | `Unsafe! The lanyard webbing is visibly frayed/torn and the snap hook gate is bent. Damaged fall-arrest gear can snap under load. Re-inspect the gear and select "Equipment is Damaged".` | `InspectionStation/InspectionUICanvas/Panel/FeedbackText` | `HarnessInspectionCheckpoint.cs` (`SelectEquipmentSafe`, lines 116–117) | On selecting **Equipment is Safe** (`m_IsEquipmentDamaged == true`) |
| `NAR_08` | `Checkpoint2_FallProtection` | `Unsafe! The fall-protection carabiner is unlatched and disconnected from the ladder safety anchor. Climbing without a secured fall-arrest connection leaves you unprotected against a fatal fall. Do not climb—select "Stop and Report" instead.` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/FeedbackText` | `ClimbingSafetyCheckpoint.cs` (`SelectContinueClimbing`, lines 117–119) | On selecting **Continue Climbing** (`m_IsFallProtectionSecured == false`) |
| `NAR_15` | `Checkpoint3_ElectricalHazard` | `Unsafe! Exposed wires on the damaged power cable and the open, damaged junction box pose a severe electrocution and arc-flash risk on a conductive steel tower. Do NOT touch or try to repair it—re-inspect and select "Area is Unsafe".` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `ElectricalHazardCheckpoint.cs` (`SelectAreaSafe`, lines 116–118) | On selecting **Area is Safe** (`m_HasElectricalHazard == true`) |

### Alternate Inspector-Flag Variants *(inactive unless Inspector flags are changed)*

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `ALT_04` | `Checkpoint1_HarnessInspection` | `Incorrect. This equipment has no defects—re-inspect carefully and try again.` | `InspectionStation/InspectionUICanvas/Panel/FeedbackText` | `HarnessInspectionCheckpoint.cs` (`SelectEquipmentDamaged`, line 140) | On selecting **Equipment is Damaged** when `m_IsEquipmentDamaged == false` |
| `ALT_05` | `Checkpoint2_FallProtection` | `Incorrect. Inspect the fall-protection connection on the ladder again before deciding.` | `ClimbingSafetyStation/ClimbingUICanvas/Panel/FeedbackText` | `ClimbingSafetyCheckpoint.cs` (`SelectStopAndReport`, line 142) | On selecting **Stop and Report** when `m_IsFallProtectionSecured == true` |
| `ALT_06` | `Checkpoint3_ElectricalHazard` | `Incorrect. Inspect the platform equipment again carefully before deciding.` | `ElectricalHazardStation/HazardUICanvas/Panel/FeedbackText` | `ElectricalHazardCheckpoint.cs` (`SelectAreaUnsafe`, line 141) | On selecting **Area is Unsafe** when `m_HasElectricalHazard == false` |

---

## 8. Final PASS, FAIL, and INCOMPLETE Results

| Clip ID | Training Stage | Exact English Text | UI GameObject Name | Script / Source | When It Should Be Spoken |
| :--- | :--- | :--- | :--- | :--- | :--- |
| UI-only *(header)* | `Completed` | `Final Training Assessment` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentHeaderText` | `SampleScene.unity` | Visual panel header (not spoken separately) |
| UI-only *(status)* | `Completed` | `All Training Checkpoints Complete.` | `Environment/StartArea/BriefingUICanvas/BriefingStatusText` | `TrainingManager.cs` (`ApplyStageState`, line 274) | Visual status on `BriefingUICanvas` at start area *(optional)* |
| UI-only *(initial)* | `SafetyBriefing` – `Checkpoint3_ElectricalHazard` | `Checkpoint breakdown pending...` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentBreakdownText` | `SampleScene.unity` | Initial hidden placeholder before `RefreshAssessmentDisplay()` |
| UI-only *(initial)* | `SafetyBriefing` – `Checkpoint3_ElectricalHazard` | `Complete all 3 checkpoints to finish assessment.` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentSummaryText` | `SampleScene.unity` | Initial hidden placeholder before `RefreshAssessmentDisplay()` |
| UI-only *(dynamic table)* | `Completed` | `1. Harness & Lanyard Inspection: {PASSED \| Pending} (Mistakes: {mistakes})`<br>`2. Safe Climbing & Fall Protection: {PASSED \| Pending} (Mistakes: {mistakes})`<br>`3. Electrical & Site Hazard: {PASSED \| Pending} (Mistakes: {mistakes})`<br><br>`Completed Checkpoints: {completed} / 3   \|   Total Mistakes: {totalMistakes}` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentBreakdownText` | `TrainingManager.cs` (`RefreshAssessmentDisplay`, lines 177–183) | Visual dynamic breakdown table (`FormatCheckpointLine`, lines 209–213) |
| `NAR_17` | `Completed` *(PASS: 3/3 completed, 0 mistakes)* | **Outcome:** `RESULT: PASS`<br>**Summary:** `All 3 checkpoints completed with 0 mistakes. Safe inspection, climbing, and hazard procedures verified.` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentOutcomeText` & `AssessmentSummaryText` | `TrainingManager.cs` (`RefreshAssessmentDisplay`, lines 162 & 192–193) | On entering `Completed` stage when `EvaluateOutcome() == Pass` |
| `NAR_18` | `Completed` *(FAIL: 3/3 completed, 1+ mistakes)* | **Outcome:** `RESULT: FAIL - Retraining Required`<br>**Summary:** `Retraining Required: All 3 checkpoints completed, but {totalMistakes} mistake(s) were recorded. Review safety procedures with a supervisor.` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentOutcomeText` & `AssessmentSummaryText` | `TrainingManager.cs` (`RefreshAssessmentDisplay`, lines 166 & 197–198) | On entering `Completed` stage when `EvaluateOutcome() == Fail` *(note: contains dynamic `{totalMistakes}` count)* |
| `NAR_19` | `SafetyBriefing` – `Checkpoint3_ElectricalHazard` *(INCOMPLETE: <3 completed)* | **Outcome:** `RESULT: INCOMPLETE`<br>**Summary:** `Training Incomplete ({completed}/3 checkpoints passed). Complete all 3 checkpoints to qualify for assessment.` | `ElectricalHazardStation/AssessmentUICanvas/AssessmentOutcomeText` & `AssessmentSummaryText` | `TrainingManager.cs` (`RefreshAssessmentDisplay`, lines 170 & 202–203) & `SampleScene.unity` | Whenever assessment is evaluated/displayed while `EvaluateOutcome() == Incomplete` *(note: contains dynamic `{completed}` count)* |

---

## Summary: Unique Narration Clips Required

- **19 Core Unique Narration Clips (`NAR_01` – `NAR_19`)** cover the entire live active training experience:
  - **Safety Briefing & Stage Transitions (5 clips):** `NAR_01`, `NAR_02`, `NAR_06`, `NAR_10`, `NAR_13`
  - **Checkpoint Instructions (3 clips):** `NAR_03`, `NAR_07`, `NAR_14`
  - **Ladder Prompts (2 clips):** `NAR_11`, `NAR_12`
  - **Incorrect Answer Feedback (3 clips):** `NAR_04`, `NAR_08`, `NAR_15`
  - **Correct Answer Feedback (3 clips):** `NAR_05`, `NAR_09`, `NAR_16`
  - **Final Assessment Outcomes — PASS / FAIL / INCOMPLETE (3 clips):** `NAR_17`, `NAR_18`, `NAR_19` *(note: `NAR_18` and `NAR_19` include dynamic `{totalMistakes}` / `{completed}` counts; for pre-recorded static audio, either omit the exact count or generate number variants / runtime TTS)*
- **Optional Additions (not required for the default scene flow):**
  - **6 Alternate-Config Clips (`ALT_01` – `ALT_06`)** — only needed if the Inspector defect/hazard flags (`m_IsEquipmentDamaged`, `m_IsFallProtectionSecured`, `m_HasElectricalHazard`) are ever flipped.
  - **4 Locked-Panel Messages** (`CP1` during Briefing, `CP2` during Briefing/CP1, `CP3` during Briefing, `CP3` during CP1/CP2, and `CP3` during ClimbToPlatform — `4` distinct strings) — only needed if you want audio feedback when a trainee looks at or attempts a locked checkpoint panel.
