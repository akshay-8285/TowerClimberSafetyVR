# Tower Climber Safety VR

## Project Overview

**Tower Climber Safety VR** is a Unity desktop VR-simulated safety training prototype designed for telecom tower technicians. The simulation guides a trainee through a mandatory pre-climb, ladder-ascent, and elevated-work safety workflow in a greybox telecom tower environment, reinforcing PPE inspection, fall-protection verification, and electrical hazard awareness before work begins.

All interactions were implemented and verified on desktop using Unity's **XR Device Simulator** (`WindowsEditor`) rather than a physical VR headset.

---

## Training Objectives

By completing the simulation, the trainee practices and demonstrates:

1. **Pre-Climb PPE Inspection:** Identifying visible wear and hardware defects on a safety harness and lanyard and tagging damaged gear out of service.
2. **Fall-Protection Verification:** Checking the ladder's fall-protection rail and carabiner connection at the tower base and refusing to climb when fall arrest is unsecured.
3. **Procedural Compliance:** Following mandatory safety gates in strict order without skipping inspections or attempting unauthorized climbs.
4. **Controlled Tower Ascent:** Approaching the vertical ladder once cleared and climbing step-by-step to the top working platform.
5. **Electrical & Site Hazard Awareness:** Identifying exposed electrical conductors and damaged equipment on a conductive steel tower without touching or attempting repairs, stopping work immediately, and reporting hazards to a supervisor or authorized person.

---

## Safety Checkpoints

### Checkpoint 1: Harness and Lanyard Inspection
- **Location:** `InspectionStation` (near `StartArea`)
- **Script:** [`HarnessInspectionCheckpoint.cs`](Assets/Scripts/Training/HarnessInspectionCheckpoint.cs)
- **Implemented Scenario:** The trainee inspects a safety harness and lanyard prop on the table featuring visible defect cues (frayed/torn lanyard webbing and a bent snap hook gate).
- **Choices & Behavior:**
  - **Equipment is Safe** *(Incorrect)*: Increments `MistakeCount`, explains why damaged fall-arrest gear can snap under load, and allows retry.
  - **Equipment is Damaged** *(Correct)*: Marks Checkpoint 1 passed, disables both checkpoint buttons, confirms the unsafe gear is tagged out of service, and unlocks Checkpoint 2.

### Checkpoint 2: Safe Climbing and Fall Protection
- **Location:** `ClimbingSafetyStation` (at the tower ladder base)
- **Script:** [`ClimbingSafetyCheckpoint.cs`](Assets/Scripts/Training/ClimbingSafetyCheckpoint.cs)
- **Implemented Scenario:** The trainee inspects the fall-protection rail and carabiner connection on the left side of the ladder, where the carabiner is unlatched and disconnected from the ladder safety anchor.
- **Choices & Behavior:**
  - **Continue Climbing** *(Incorrect)*: Increments `MistakeCount`, warns why climbing without a secured fall-arrest connection risks a fatal fall (without initiating climbing), and allows retry.
  - **Stop and Report** *(Correct)*: Marks Checkpoint 2 passed, disables both checkpoint buttons, confirms the trainee remained safely on the ground to report the issue, and unlocks ladder climbing.

### Checkpoint 3: Electrical and Site Hazard Awareness
- **Location:** `ElectricalHazardStation` (on the top working platform)
- **Script:** [`ElectricalHazardCheckpoint.cs`](Assets/Scripts/Training/ElectricalHazardCheckpoint.cs)
- **Implemented Scenario:** Upon reaching the working platform, the trainee inspects the platform equipment (`DamagedElectricalProp`), where exposed wires on a damaged power cable and an open, damaged junction box are visible. On-screen instructions explicitly state **not** to touch or attempt to repair damaged electrical equipment.
- **Choices & Behavior:**
  - **Area is Safe** *(Incorrect)*: Increments `MistakeCount`, explains the electrocution and arc-flash risk on a conductive steel tower, and allows retry.
  - **Area is Unsafe** *(Correct)*: Marks Checkpoint 3 passed, reinforces stopping work immediately, staying clear without touching or repairing the equipment, and reporting to a supervisor or authorized person, then triggers the Final Assessment.

---

## Training Workflow

`TrainingManager` ([`TrainingManager.cs`](Assets/Scripts/Training/TrainingManager.cs)) enforces six sequential `TrainingStage` states so future stages remain locked until prerequisites pass:

1. **Safety Briefing (`SafetyBriefing`)**
   - Trainee spawns at `StartArea` (`XR Origin (XR Rig)` initial position `(0, 0, -0.4)`).
   - `BriefingUICanvas` displays the ordered 4-step workflow and pass criteria (`0` mistakes across all `3` checkpoints), and narration `NAR_01` plays.
   - Checkpoints 1, 2, 3 and ladder climbing remain locked. Clicking **Start Training** transitions to Checkpoint 1.
2. **Harness Inspection (`Checkpoint1_HarnessInspection`)**
   - Plays `NAR_02` followed by `NAR_03`, unlocks `InspectionStation`, and awaits trainee decision.
3. **Fall Protection Assessment (`Checkpoint2_FallProtection`)**
   - Passing Checkpoint 1 plays `NAR_05` → `NAR_06` → `NAR_07` and unlocks `ClimbingSafetyStation` at the tower base.
4. **Interactive Ladder Climbing (`ClimbToPlatform`)**
   - Passing Checkpoint 2 plays `NAR_09` → `NAR_10` and sets `ClickLadderClimber.ClimbingAllowed = true`.
   - Entering `LadderApproachTrigger` at the ladder base hides visible controller meshes, enables simulated 3D hand models (`SimulatedClimbHand_Left` / `SimulatedClimbHand_Right`) for desktop feedback (not real VR hand tracking), highlights the next rung in emissive green, displays `"Press Left Click to Climb"`, and plays `NAR_12`. *(Approaching the ladder before Checkpoint 2 passes displays `"Locked: Complete Checkpoint 2 First"` and plays `NAR_11`.)*
   - Each left mouse click climbs one rung across `34` rungs with alternating hand animations and transitions onto `TopPlatformAnchor` at the top platform.
5. **Electrical Hazard Assessment (`Checkpoint3_ElectricalHazard`)**
   - Landing on the working platform fires `ReachedTopPlatform`, restores normal locomotion and controller meshes, plays `NAR_13` → `NAR_14`, and unlocks `ElectricalHazardStation`.
6. **Final Assessment (`Completed`)**
   - Passing Checkpoint 3 plays `NAR_16` followed by the outcome narration (`NAR_17` for PASS or `NAR_18` for FAIL), and activates `AssessmentUICanvas` on the working platform with the **Restart Training** button.

---

## Assessment System

`TrainingManager.EvaluateOutcome()` evaluates results centrally from each checkpoint's `IsPassed` and `MistakeCount` without duplicating mistake counters. Every incorrect submission remains counted in `TotalMistakes`, even after the trainee retries and passes.

| Outcome | Condition | On-Screen Result Text | Narration Clip |
| :--- | :--- | :--- | :--- |
| **PASS** | `CompletedCheckpoints == 3` and `TotalMistakes == 0` | `RESULT: PASS` | `NAR_17` (queued after `NAR_16`) |
| **FAIL** | `CompletedCheckpoints == 3` and `TotalMistakes >= 1` | `RESULT: FAIL - Retraining Required` | `NAR_18` (queued after `NAR_16`) |
| **INCOMPLETE** | `CompletedCheckpoints < 3` | `RESULT: INCOMPLETE` | `NAR_19` (when evaluated/displayed while incomplete) |

`AssessmentUICanvas` also displays each checkpoint's status and individual mistake count above `Completed Checkpoints: {completed} / 3 | Total Mistakes: {totalMistakes}`.

---

## Key Features

- **Interactive Safety Checkpoints:** Three stage-gated world-space UI panels (`TrackedDeviceGraphicRaycaster` + `XRUIInputModule`) paired with primitive 3D defect cues.
- **Correct & Incorrect Feedback:** Visual status and feedback messages (`Pending`, `LOCKED`, `Try Again`, `PASSED`) allowing retries while retaining mistake totals.
- **19 Audio Narration Clips (`01.mp3` – `19.mp3`):** Managed by [`TrainingNarrationAudio.cs`](Assets/Scripts/Training/TrainingNarrationAudio.cs) on `TrainingManager` using a non-overlapping `AudioSource` (`spatialBlend = 0`, `playOnAwake = false`), queued transition playback, duplicate-trigger guards, and missing-clip `Debug.LogWarning` checks.
- **Ladder Climbing Interaction:** [`ClickLadderClimber.cs`](Assets/Scripts/Training/ClickLadderClimber.cs) and [`LadderApproachTrigger.cs`](Assets/Scripts/Training/LadderApproachTrigger.cs) provide contextual hand visuals, green rung highlighting across 34 rungs, left-click ascent, and automatic platform landing.
- **Final Assessment Panel:** Displays per-checkpoint results, completed checkpoints, total mistakes, and final **PASS / FAIL / INCOMPLETE** outcome.
- **Restart Training Functionality:** `RestartTrainingButton` on `AssessmentUICanvas` (shown for **PASS**, **FAIL**, and **INCOMPLETE** results) stops active/queued narration and reloads `GameScene`, resetting all checkpoint progress, mistake counts (`0`), ladder state, player starting pose, Safety Briefing UI, and `NAR_01` narration.

---

## Technology Stack

Verified from [`ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt) and [`manifest.json`](Packages/manifest.json):

- **Unity Editor:** `6000.3.9f1`
- **Render Pipeline:** Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.3.0`)
- **XR Interaction Toolkit:** `com.unity.xr.interaction.toolkit` `3.3.2` (Starter Assets and XR Device Simulator samples)
- **OpenXR Plugin:** `com.unity.xr.openxr` `1.16.1`
- **XR Plugin Management:** `com.unity.xr.management` `4.7.0`
- **XR Hands:** `com.unity.xr.hands` `1.10.0`
- **Input System:** `com.unity.inputsystem` `1.18.0`
- **UI Framework:** Unity UI (`com.unity.ugui` `2.0.0`)

---

## Installation and Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/akshay-8285/TowerClimberSafetyVR.git
   ```
2. **Open in Unity Hub:**
   - Open **Unity Hub** and choose **Add** → **Add project from disk**.
   - Select the cloned `TowerClimberSafetyVR` directory.
   - Open the project with **Unity `6000.3.9f1`**.
3. **Run the training scene:**
   - Open [`Assets/Scenes/GameScene.unity`](Assets/Scenes/GameScene.unity) (enabled at Build Settings index `0` in `ProjectSettings/EditorBuildSettings.asset`).
   - Confirm **Mute Audio** is unchecked in the Game view toolbar so the narration clips are audible.
   - Enter **Play** mode in the Unity Editor to test the complete flow using `XR Device Simulator`.

---

## Desktop Testing Controls

Verified directly from the `XR Device Simulator` component in `GameScene.unity` and its assigned Input Action assets ([`XR Device Simulator Controls.inputactions`](Assets/Samples/XR%20Interaction%20Toolkit/3.3.2/XR%20Device%20Simulator/XR%20Device%20Simulator%20Controls.inputactions) and [`XR Device Controller Controls.inputactions`](Assets/Samples/XR%20Interaction%20Toolkit/3.3.2/XR%20Device%20Simulator/XR%20Device%20Controller%20Controls.inputactions)):

### Movement, Camera & Training Actions
| Input | Bound Action | Purpose |
| :--- | :--- | :--- |
| `W` / `A` / `S` / `D` | `Keyboard Z Translate` / `Keyboard X Translate` | Move forward / left / backward / right |
| `Q` / `E` | `Keyboard Y Translate` | Translate vertically down / up |
| Hold `Right Mouse Button` + Mouse Move | `Manipulate Head` + `Mouse Delta` | Look around (rotate camera / simulated HMD) |
| `Left Mouse Button` | `Trigger` / `ClickLadderClimber` | Aim and click UI buttons (`Start Training`, checkpoint answers, `Restart Training`); climb one rung per click at the ladder |

### Simulated Controller & Simulator Mode Controls
| Input | Bound Action | Purpose |
| :--- | :--- | :--- |
| Hold `Left Shift` / Press `T` | `Manipulate Left` / `Toggle Manipulate Left` | Manipulate left simulated controller with mouse |
| Hold `Space` / Press `Y` | `Manipulate Right` / `Toggle Manipulate Right` | Manipulate right simulated controller with mouse |
| Hold `Left Ctrl` | `Rotate Mode Override` | Rotate controlled device while held |
| `R` | `Toggle Mouse Transformation Mode` | Toggle mouse translate / rotate mode |
| `X` / `C` / `Z` | `X` / `Y` / `Z Constraint` | Constrain device manipulation to X / Y / Z axis |
| `Middle Mouse Button` | `Negate Mode` | Invert active transformation direction |
| `G` | `Grip` | Simulated controller grip input |
| `B` / `N` / `M` | `Primary` / `Secondary` / `Menu Button` | Simulated controller face and menu buttons |
| `U` | `Toggle Manipulate Body` | Toggle body manipulation mode |
| `H` | `Hand-Controller Mode` | Toggle between controller and hand simulation |
| `\` (Backslash) | `Toggle Cursor Lock` | Lock or unlock the mouse cursor |
| `Tab` / `Esc` / `V` | `Cycle Devices` / `Stop Manipulation` / `Reset` | Cycle devices, exit manipulation, or reset simulated device poses |
| `1` / `2` / `3` | `Toggle Primary 2D Axis` / `Secondary 2D Axis` / `Device Position Target` | Switch simulator axis/position targets |

---

## Project Structure

The tree below shows a **representative layout** of the key assignment folders and files verified in this repository. Additional Unity configuration folders (`Assets/Settings/`, `Assets/XR/`, `Assets/XRI/`, `Assets/TutorialInfo/`) and standard Unity-ignored workspace directories (`Library/`, `Temp/`, `Logs/`, `UserSettings/`) are omitted for clarity.

```text
TowerClimberSafetyVR/
├── README.md
├── Training_UI_Text_Inventory.md
├── ElevenLabs_Narration_Script.md
├── Packages/
│   └── manifest.json
├── ProjectSettings/
│   ├── EditorBuildSettings.asset
│   ├── ProjectSettings.asset
│   └── ProjectVersion.txt
└── Assets/
    ├── InputSystem_Actions.inputactions
    ├── Audio/
    │   └── 01.mp3 ... 19.mp3
    ├── Materials/
    ├── Samples/
    │   ├── XR Hands/1.10.0/
    │   └── XR Interaction Toolkit/3.3.2/
    ├── Scenes/
    │   └── GameScene.unity
    └── Scripts/
        └── Training/
            ├── ClickLadderClimber.cs
            ├── ClimbingSafetyCheckpoint.cs
            ├── ElectricalHazardCheckpoint.cs
            ├── HarnessInspectionCheckpoint.cs
            ├── LadderApproachTrigger.cs
            ├── TrainingManager.cs
            └── TrainingNarrationAudio.cs
```

---

## Limitations and Safety Disclaimer

- **Desktop Simulation Only:** All development and verification used Unity's **XR Device Simulator** on Windows desktop (`WindowsEditor`), without testing on a physical VR headset.
- **Greybox Prototype Scope:** Environment structures, ladder rungs, and safety props (damaged harness/lanyard, disconnected carabiner, damaged electrical cable and junction box) are built from Unity primitive shapes for procedural workflow demonstration.
- **Desktop Ladder & Hand Simulation:** Ladder climbing uses left-click rung progression paired with simulated 3D hand meshes (`ClickLadderClimber`) rather than physical VR grip climbing or optical hand tracking.
- **Safety Disclaimer:** This simulation is an educational software prototype created for academic assessment. It is **not** a certified occupational health and safety training program and must not replace accredited telecom tower climbing, fall-arrest, or electrical safety certification.

---

## Demo Video and Screenshots

> **Note:** Add your recorded video link and captured image files below before final submission.

### Demo Video
- **Walkthrough Video:** [Watch Demo Video](https://drive.google.com/file/d/1uWc0dVIXJjgeedNh4eQPk2mnrcWtIar7/view?usp=sharing)

### Screenshots
| Stage | Screenshot |
| :--- | :--- |
| **Safety Briefing** | `[Placeholder — Add Screenshot: docs/screenshots/01_safety_briefing.png]` |
| **Checkpoint 1: Harness & Lanyard Inspection** | `[Placeholder — Add Screenshot: docs/screenshots/02_checkpoint1_harness.png]` |
| **Checkpoint 2: Fall Protection Inspection** | `[Placeholder — Add Screenshot: docs/screenshots/03_checkpoint2_fall_protection.png]` |
| **Ladder Climbing (Simulated Hands & Green Rung Highlight)** | `[Placeholder — Add Screenshot: docs/screenshots/04_ladder_climbing.png]` |
| **Checkpoint 3: Electrical & Site Hazard Awareness** | `[Placeholder — Add Screenshot: docs/screenshots/05_checkpoint3_electrical.png]` |
| **Final Assessment Panel (PASS / FAIL & Restart)** | `[Placeholder — Add Screenshot: docs/screenshots/06_final_assessment.png]` |

---

## References

### Safety & Regulatory Guidance (India)
*Note: The official standards and regulatory resources below provide real-world Indian occupational safety context relevant to telecom tower technicians, harnesses, ladders, and electrical hazards. They are independent of the prototype's Unity software implementation.*

- **Telecom Sector Skill Council (TSSC) — Tower Technician Qualification Pack (`TEL/Q4100`, NSQF Level 4, Passive Infrastructure):** Defines the Indian telecom tower technician occupational role, site maintenance responsibilities, reporting issues to supervisors, and workplace health and safety standards (`TEL/N4138`, `TEL/N4139`, `TEL/N9101`) — [Official TSSC `TEL/Q4100` Qualification Pack PDF](https://www.tsscindia.com/App_Files/Documents/b913a29a-3a60-4561-8810-a52f7e66827dTEL_Q4100_Tower%20Technician_v2.0.pdf)
- **Bureau of Indian Standards (BIS) — `IS 3521 (Part 1):2021` & `IS 3696 (Part 2):1991`:**
  - `IS 3521 (Part 1):2021` (*Personal Fall Arrest Systems — Specification: Part 1 Full Body Harness*): Governs design, materials, and static/dynamic strength requirements for full-body harnesses.
  - `IS 3696 (Part 2):1991` (*Scaffolds and Ladders — Code of Safety: Part 2 Ladders*): Sets safety rules for ladder construction, inspection, safe usage (including three-point contact), removing defective ladders from service, and keeping metal ladders away from electrical equipment.
  - Portal: [Bureau of Indian Standards (BIS)](https://www.bis.gov.in)
- **Directorate General Factory Advice Service & Labour Institutes (DGFASLI), Ministry of Labour & Employment, Government of India:** Provides non-respiratory PPE performance and quality testing—including safety belts and full-body harnesses against BIS specifications—at the Central Labour Institute (CLI), Mumbai — [DGFASLI PPE Testing](https://dgfasli.gov.in/en/PPE-Testing)
- **Central Electricity Authority (CEA) — Measures Relating to Safety and Electric Supply:** Statutory Indian electrical safety regulations requiring qualified/licensed electrical personnel, proper earthing, protective devices, and insulation verification under the *CEA (Measures relating to Safety and Electric Supply) Regulations, 2023* (superseded the 2010 regulations), together with the notified *CEA (Measures relating to Safety and Electric Supply) Amendment Regulations, 2026* (adding Battery Energy Storage System provisions) — [CEA Official Notified Safety Regulations](https://cea.nic.in/regulations-subcategory/c1ee1f4f-a5d8-4bec-ada5-4f90697b0134?lang=en)

### Project Implementation Sources
- **GitHub Repository:** [https://github.com/akshay-8285/TowerClimberSafetyVR](https://github.com/akshay-8285/TowerClimberSafetyVR)
- **Repository Narration Docs:** [`Training_UI_Text_Inventory.md`](Training_UI_Text_Inventory.md) and [`ElevenLabs_Narration_Script.md`](ElevenLabs_Narration_Script.md)
- **Verified Unity Packages ([`manifest.json`](Packages/manifest.json)):** Unity Editor `6000.3.9f1`, XR Interaction Toolkit `3.3.2`, OpenXR `1.16.1`, XR Plugin Management `4.7.0`, XR Hands `1.10.0`, Input System `1.18.0`, Universal RP `17.3.0`, Unity UI `2.0.0`
- **Unity `.gitignore` Template Referenced in Repository:** [https://github.com/github/gitignore/blob/main/Unity.gitignore](https://github.com/github/gitignore/blob/main/Unity.gitignore)
