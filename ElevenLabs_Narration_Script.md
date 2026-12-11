# Tower Climber Safety VR — Final ElevenLabs Narration Script

This document contains the final **19 core narration clips (`NAR_01` – `NAR_19`)** extracted verbatim from [Training_UI_Text_Inventory.md](file:///e:/Assignmnet/TowerClimberSafetyVR/Training_UI_Text_Inventory.md).

> [!NOTE]
> - **Locked-State Prompt (`NAR_11`):** `NAR_11` is a locked-state prompt triggered only when the trainee approaches the ladder before passing Checkpoint 2. It does **not** play during the normal successful training flow.
> - **Dynamic UI Counts (`NAR_18`, `NAR_19`):** Only `NAR_18` and `NAR_19` have dynamic count placeholders removed from the spoken text (`{totalMistakes} mistake(s)` in `NAR_18` and `({completed}/3 checkpoints passed)` in `NAR_19`), while keeping the rest of the original wording unchanged. The on-screen UI (`AssessmentUICanvas`) will still display the actual runtime counts.
> - **Excluded Items:** Button labels, visual-only status/counter readouts, optional checkpoint locked-panel messages, and optional `ALT_01`–`ALT_06` clips are excluded.

---

### `NAR_01`
- **Training Stage:** `SafetyBriefing`
- **Trigger:** On entering `SafetyBriefing` stage (scene start)
- **Exact Narration Text:**
```text
Follow the mandatory safety workflow in order:
  1. Checkpoint 1: Inspect harness & lanyard at Inspection Station.
  2. Checkpoint 2: Check fall-protection rail at Tower Base.
  3. Climb the vertical ladder onto the working platform.
  4. Checkpoint 3: Inspect electrical hazards before starting work.

Pass Criteria: Complete all 3 checkpoints with 0 mistakes.
```

---

### `NAR_02`
- **Training Stage:** `Checkpoint1_HarnessInspection`
- **Trigger:** Immediately when trainee clicks **Start Training** (`BeginTraining`)
- **Exact Narration Text:**
```text
Briefing Complete — Next: Checkpoint 1 (Inspection Station).
```

---

### `NAR_03`
- **Training Stage:** `Checkpoint1_HarnessInspection`
- **Trigger:** On entering `Checkpoint1_HarnessInspection` (or when trainee arrives at `InspectionStation`)
- **Exact Narration Text:**
```text
Checkpoint 1: Harness & Lanyard Inspection
Inspect the safety harness and lanyard on the table for frayed webbing, tears, or damaged hardware, then choose an option below.
```

---

### `NAR_04`
- **Training Stage:** `Checkpoint1_HarnessInspection`
- **Trigger:** On selecting **Equipment is Safe** (`m_IsEquipmentDamaged == true`)
- **Exact Narration Text:**
```text
Unsafe! The lanyard webbing is visibly frayed/torn and the snap hook gate is bent. Damaged fall-arrest gear can snap under load. Re-inspect the gear and select "Equipment is Damaged".
```

---

### `NAR_05`
- **Training Stage:** `Checkpoint1_HarnessInspection`
- **Trigger:** On selecting **Equipment is Damaged** (`m_IsEquipmentDamaged == true`)
- **Exact Narration Text:**
```text
Checkpoint Passed! You spotted the frayed lanyard webbing and damaged hook, rejected the unsafe gear, and tagged it out of service.
```

---

### `NAR_06`
- **Training Stage:** `Checkpoint2_FallProtection`
- **Trigger:** On transitioning into `Checkpoint2_FallProtection` after CP1 passes
- **Exact Narration Text:**
```text
Checkpoint 1 Passed — Next: Checkpoint 2 (Tower Base).
```

---

### `NAR_07`
- **Training Stage:** `Checkpoint2_FallProtection`
- **Trigger:** On entering `Checkpoint2_FallProtection` (after CP1 passes)
- **Exact Narration Text:**
```text
Checkpoint 2: Safe Climbing & Fall Protection
Inspect the fall-protection rail and carabiner connection on the left side of the ladder before climbing, then choose an option below.
```

---

### `NAR_08`
- **Training Stage:** `Checkpoint2_FallProtection`
- **Trigger:** On selecting **Continue Climbing** (`m_IsFallProtectionSecured == false`)
- **Exact Narration Text:**
```text
Unsafe! The fall-protection carabiner is unlatched and disconnected from the ladder safety anchor. Climbing without a secured fall-arrest connection leaves you unprotected against a fatal fall. Do not climb—select "Stop and Report" instead.
```

---

### `NAR_09`
- **Training Stage:** `Checkpoint2_FallProtection`
- **Trigger:** On selecting **Stop and Report** (`m_IsFallProtectionSecured == false`)
- **Exact Narration Text:**
```text
Checkpoint Passed! You noticed the unsecured fall-protection connection, refused to climb, remained safely on the ground, and reported the issue so it can be secured before anyone ascends.
```

---

### `NAR_10`
- **Training Stage:** `ClimbToPlatform`
- **Trigger:** On transitioning into `ClimbToPlatform` after CP2 passes
- **Exact Narration Text:**
```text
Checkpoint 2 Passed — Climb the ladder to the working platform.
```

---

### `NAR_11`
- **Training Stage:** `SafetyBriefing` – `Checkpoint2_FallProtection`
- **Trigger:** When entering `LadderApproachTrigger` while `ClimbingAllowed == false`
- **Note:** `NAR_11` is a **locked-state prompt**, so it does **not** play during the normal successful training flow.
- **Exact Narration Text:**
```text
Locked: Complete Checkpoint 2 First
```

---

### `NAR_12`
- **Training Stage:** `ClimbToPlatform`
- **Trigger:** When entering `LadderApproachTrigger` (or when CP2 unlocks while already inside trigger)
- **Exact Narration Text:**
```text
Press Left Click to Climb
```

---

### `NAR_13`
- **Training Stage:** `Checkpoint3_ElectricalHazard`
- **Trigger:** When player lands on `TopPlatformAnchor` (`OnReachedTopPlatform`)
- **Exact Narration Text:**
```text
Top Platform Reached — Next: Checkpoint 3 (Hazard Check).
```

---

### `NAR_14`
- **Training Stage:** `Checkpoint3_ElectricalHazard`
- **Trigger:** On entering `Checkpoint3_ElectricalHazard` upon reaching the top platform
- **Exact Narration Text:**
```text
Checkpoint 3: Electrical & Site Hazard Awareness
Inspect the working platform and electrical equipment before starting work. Do NOT touch or attempt to repair damaged electrical equipment.
```

---

### `NAR_15`
- **Training Stage:** `Checkpoint3_ElectricalHazard`
- **Trigger:** On selecting **Area is Safe** (`m_HasElectricalHazard == true`)
- **Exact Narration Text:**
```text
Unsafe! Exposed wires on the damaged power cable and the open, damaged junction box pose a severe electrocution and arc-flash risk on a conductive steel tower. Do NOT touch or try to repair it—re-inspect and select "Area is Unsafe".
```

---

### `NAR_16`
- **Training Stage:** `Checkpoint3_ElectricalHazard`
- **Trigger:** On selecting **Area is Unsafe** (`m_HasElectricalHazard == true`)
- **Exact Narration Text:**
```text
Checkpoint Passed! Stop work immediately, do NOT touch or attempt to repair the damaged electrical equipment, stay clear of the hazard, and report it to a supervisor or authorized person.
```

---

### `NAR_17`
- **Training Stage:** `Completed` *(PASS: 3/3 completed, 0 mistakes)*
- **Trigger:** On entering `Completed` stage when `EvaluateOutcome() == Pass`
- **Exact Narration Text:**
```text
RESULT: PASS
All 3 checkpoints completed with 0 mistakes. Safe inspection, climbing, and hazard procedures verified.
```

---

### `NAR_18`
- **Training Stage:** `Completed` *(FAIL: 3/3 completed, 1+ mistakes)*
- **Trigger:** On entering `Completed` stage when `EvaluateOutcome() == Fail`
- **Dynamic Count Note:** The dynamic `{totalMistakes}` count placeholder (and `(s)`) has been removed from the spoken version only. The UI (`AssessmentSummaryText`) will still display the actual mistake count (`Retraining Required: All 3 checkpoints completed, but {totalMistakes} mistake(s) were recorded. Review safety procedures with a supervisor.`).
- **Exact Narration Text:**
```text
RESULT: FAIL - Retraining Required
Retraining Required: All 3 checkpoints completed, but mistakes were recorded. Review safety procedures with a supervisor.
```

---

### `NAR_19`
- **Training Stage:** `SafetyBriefing` – `Checkpoint3_ElectricalHazard` *(INCOMPLETE: <3 completed)*
- **Trigger:** Whenever assessment is evaluated/displayed while `EvaluateOutcome() == Incomplete`
- **Dynamic Count Note:** The dynamic `({completed}/3 checkpoints passed)` count placeholder has been removed from the spoken version only. The UI (`AssessmentSummaryText`) will still display the actual completed checkpoint count (`Training Incomplete ({completed}/3 checkpoints passed). Complete all 3 checkpoints to qualify for assessment.`).
- **Exact Narration Text:**
```text
RESULT: INCOMPLETE
Training Incomplete. Complete all 3 checkpoints to qualify for assessment.
```

---

## Verification Summary
- **Total Narration Clips:** **19** (`NAR_01` – `NAR_19`)
- **Wording Parity:** All narration text matches [Training_UI_Text_Inventory.md](file:///e:/Assignmnet/TowerClimberSafetyVR/Training_UI_Text_Inventory.md) verbatim, with only the dynamic count placeholders removed in `NAR_18` (`{totalMistakes}`) and `NAR_19` (`({completed}/3 checkpoints passed)`).
- **Locked-State Exception:** `NAR_11` is documented as a locked-state prompt and is skipped during the normal successful training flow.
