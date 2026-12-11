using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Sequential training stages enforced by TrainingManager.
    /// </summary>
    public enum TrainingStage
    {
        SafetyBriefing,
        Checkpoint1_HarnessInspection,
        Checkpoint2_FallProtection,
        ClimbToPlatform,
        Checkpoint3_ElectricalHazard,
        Completed
    }

    /// <summary>
    /// Final training assessment outcomes evaluated from completed checkpoints and total mistakes.
    /// </summary>
    public enum AssessmentOutcome
    {
        Incomplete,
        Pass,
        Fail
    }

    /// <summary>
    /// Coordinates the end-to-end VR tower safety training sequence, locking future
    /// steps until prerequisites pass and computing central assessment totals directly
    /// from each checkpoint's MistakeCount and IsPassed state.
    /// </summary>
    public class TrainingManager : MonoBehaviour
    {
        [Header("Checkpoint & Ladder References")]
        [SerializeField]
        private HarnessInspectionCheckpoint m_Checkpoint1;

        [SerializeField]
        private ClimbingSafetyCheckpoint m_Checkpoint2;

        [SerializeField]
        private ElectricalHazardCheckpoint m_Checkpoint3;

        [SerializeField]
        private ClickLadderClimber m_LadderClimber;

        [Header("Safety Briefing UI")]
        [SerializeField]
        private GameObject m_BriefingRoot;

        [SerializeField]
        private Button m_StartTrainingButton;

        [SerializeField]
        private Text m_BriefingStatusText;

        [Header("Top-Platform Final Assessment UI")]
        [SerializeField]
        private GameObject m_AssessmentRoot;

        [SerializeField]
        private Text m_AssessmentOutcomeText;

        [SerializeField]
        private Text m_AssessmentBreakdownText;

        [SerializeField]
        private Text m_AssessmentSummaryText;

        [SerializeField]
        private Button m_RestartTrainingButton;

        [SerializeField]
        private TrainingNarrationAudio m_NarrationAudio;

        private bool m_EventsSubscribed;
        private bool m_HasReachedTopPlatform;
        private bool m_HasInitializedStage;
        private bool m_IsRestarting;

        public event Action<TrainingStage> StageEntered;
        public event Action<int> CheckpointIncorrect;
        public event Action IncompleteAssessmentDisplayed;

        private static readonly Color s_PassColor = new Color(0.30f, 0.95f, 0.50f, 1f);
        private static readonly Color s_FailColor = new Color(1f, 0.38f, 0.34f, 1f);
        private static readonly Color s_IncompleteColor = new Color(1f, 0.85f, 0.30f, 1f);

        /// <summary>
        /// Active training stage.
        /// </summary>
        public TrainingStage CurrentStage { get; private set; } = TrainingStage.SafetyBriefing;

        /// <summary>
        /// True once the trainee has climbed to and stepped onto the working platform.
        /// </summary>
        public bool HasReachedTopPlatform => m_HasReachedTopPlatform;

        /// <summary>
        /// Central count of completed checkpoints read directly from the three checkpoints.
        /// </summary>
        public int CompletedCheckpoints =>
            (m_Checkpoint1 != null && m_Checkpoint1.IsPassed ? 1 : 0) +
            (m_Checkpoint2 != null && m_Checkpoint2.IsPassed ? 1 : 0) +
            (m_Checkpoint3 != null && m_Checkpoint3.IsPassed ? 1 : 0);

        /// <summary>
        /// Central total mistakes summed directly from each checkpoint's MistakeCount (no duplication).
        /// </summary>
        public int TotalMistakes =>
            (m_Checkpoint1 != null ? m_Checkpoint1.MistakeCount : 0) +
            (m_Checkpoint2 != null ? m_Checkpoint2.MistakeCount : 0) +
            (m_Checkpoint3 != null ? m_Checkpoint3.MistakeCount : 0);

        private void Awake()
        {
            ResolveReferencesIfNeeded();
        }

        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void Start()
        {
            ApplyStageState(TrainingStage.SafetyBriefing);
        }

        /// <summary>
        /// Starts training from the Safety Briefing stage and unlocks Checkpoint 1.
        /// </summary>
        public void BeginTraining()
        {
            if (CurrentStage != TrainingStage.SafetyBriefing)
                return;

            ApplyStageState(TrainingStage.Checkpoint1_HarnessInspection);
        }

        /// <summary>
        /// Stops any active or queued narration and cleanly reloads the active scene from the start.
        /// </summary>
        public void RestartTraining()
        {
            if (m_IsRestarting)
                return;

            m_IsRestarting = true;

            if (m_RestartTrainingButton != null)
                m_RestartTrainingButton.interactable = false;

            if (m_NarrationAudio != null)
                m_NarrationAudio.StopCurrentNarration();

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex >= 0)
                SceneManager.LoadScene(activeScene.buildIndex);
            else if (!string.IsNullOrEmpty(activeScene.name))
                SceneManager.LoadScene(activeScene.name);
            else
                SceneManager.LoadScene("GameScene");
        }

        /// <summary>
        /// Evaluates the training outcome using the approved Pass / Fail / Incomplete rules.
        /// </summary>
        public AssessmentOutcome EvaluateOutcome()
        {
            if (CompletedCheckpoints < 3)
                return AssessmentOutcome.Incomplete;

            return TotalMistakes == 0 ? AssessmentOutcome.Pass : AssessmentOutcome.Fail;
        }

        /// <summary>
        /// Refreshes the top-platform final assessment UI directly from live checkpoint states.
        /// </summary>
        public void RefreshAssessmentDisplay()
        {
            AssessmentOutcome outcome = EvaluateOutcome();
            int completed = CompletedCheckpoints;
            int totalMistakes = TotalMistakes;

            if (m_AssessmentOutcomeText != null)
            {
                switch (outcome)
                {
                    case AssessmentOutcome.Pass:
                        m_AssessmentOutcomeText.color = s_PassColor;
                        m_AssessmentOutcomeText.text = "RESULT: PASS";
                        break;
                    case AssessmentOutcome.Fail:
                        m_AssessmentOutcomeText.color = s_FailColor;
                        m_AssessmentOutcomeText.text = "RESULT: FAIL - Retraining Required";
                        break;
                    default:
                        m_AssessmentOutcomeText.color = s_IncompleteColor;
                        m_AssessmentOutcomeText.text = "RESULT: INCOMPLETE";
                        break;
                }
            }

            if (m_AssessmentBreakdownText != null)
            {
                string cp1State = FormatCheckpointLine("1. Harness & Lanyard Inspection", m_Checkpoint1 != null && m_Checkpoint1.IsPassed, m_Checkpoint1 != null ? m_Checkpoint1.MistakeCount : 0);
                string cp2State = FormatCheckpointLine("2. Safe Climbing & Fall Protection", m_Checkpoint2 != null && m_Checkpoint2.IsPassed, m_Checkpoint2 != null ? m_Checkpoint2.MistakeCount : 0);
                string cp3State = FormatCheckpointLine("3. Electrical & Site Hazard", m_Checkpoint3 != null && m_Checkpoint3.IsPassed, m_Checkpoint3 != null ? m_Checkpoint3.MistakeCount : 0);

                m_AssessmentBreakdownText.text =
                    $"{cp1State}\n{cp2State}\n{cp3State}\n\n" +
                    $"Completed Checkpoints: {completed} / 3   |   Total Mistakes: {totalMistakes}";
            }

            if (m_AssessmentSummaryText != null)
            {
                switch (outcome)
                {
                    case AssessmentOutcome.Pass:
                        m_AssessmentSummaryText.color = s_PassColor;
                        m_AssessmentSummaryText.text =
                            "All 3 checkpoints completed with 0 mistakes. Safe inspection, climbing, and hazard procedures verified.";
                        break;
                    case AssessmentOutcome.Fail:
                        m_AssessmentSummaryText.color = s_FailColor;
                        m_AssessmentSummaryText.text =
                            $"Retraining Required: All 3 checkpoints completed, but {totalMistakes} mistake(s) were recorded. Review safety procedures with a supervisor.";
                        break;
                    default:
                        m_AssessmentSummaryText.color = s_IncompleteColor;
                        m_AssessmentSummaryText.text =
                            $"Training Incomplete ({completed}/3 checkpoints passed). Complete all 3 checkpoints to qualify for assessment.";
                        break;
                }
            }

            if (m_RestartTrainingButton != null)
            {
                m_RestartTrainingButton.gameObject.SetActive(true);
                m_RestartTrainingButton.interactable = !m_IsRestarting;
            }

            if (outcome == AssessmentOutcome.Incomplete)
                IncompleteAssessmentDisplayed?.Invoke();
        }

        private static string FormatCheckpointLine(string title, bool passed, int mistakes)
        {
            string status = passed ? "PASSED" : "Pending";
            return $"{title}: {status} (Mistakes: {mistakes})";
        }

        private void ApplyStageState(TrainingStage stage)
        {
            bool stageChanged = !m_HasInitializedStage || CurrentStage != stage;
            m_HasInitializedStage = true;
            CurrentStage = stage;

            switch (stage)
            {
                case TrainingStage.SafetyBriefing:
                    SetBriefingState(true, "Review the steps above and click \"Start Training\".");
                    if (m_Checkpoint1 != null)
                        m_Checkpoint1.SetCheckpointUnlocked(false, "Locked. Click \"Start Training\" at the Safety Briefing first.");
                    if (m_Checkpoint2 != null)
                        m_Checkpoint2.SetCheckpointUnlocked(false, "Locked. Complete Checkpoint 1 first.");
                    if (m_Checkpoint3 != null)
                        m_Checkpoint3.SetCheckpointUnlocked(false, "Locked. Reach the working platform first.");
                    if (m_LadderClimber != null)
                        m_LadderClimber.SetClimbingAllowed(false);
                    if (m_AssessmentRoot != null)
                        m_AssessmentRoot.SetActive(false);
                    break;

                case TrainingStage.Checkpoint1_HarnessInspection:
                    SetBriefingState(false, "Briefing Complete — Next: Checkpoint 1 (Inspection Station).");
                    if (m_Checkpoint1 != null)
                        m_Checkpoint1.SetCheckpointUnlocked(true);
                    if (m_Checkpoint2 != null)
                        m_Checkpoint2.SetCheckpointUnlocked(false, "Locked. Complete Checkpoint 1 first.");
                    if (m_Checkpoint3 != null)
                        m_Checkpoint3.SetCheckpointUnlocked(false, "Locked. Complete Checkpoint 2 and climb to the platform.");
                    if (m_LadderClimber != null)
                        m_LadderClimber.SetClimbingAllowed(false);
                    break;

                case TrainingStage.Checkpoint2_FallProtection:
                    SetBriefingState(false, "Checkpoint 1 Passed — Next: Checkpoint 2 (Tower Base).");
                    if (m_Checkpoint2 != null)
                        m_Checkpoint2.SetCheckpointUnlocked(true);
                    if (m_Checkpoint3 != null)
                        m_Checkpoint3.SetCheckpointUnlocked(false, "Locked. Complete Checkpoint 2 and climb to the platform.");
                    if (m_LadderClimber != null)
                        m_LadderClimber.SetClimbingAllowed(false);
                    break;

                case TrainingStage.ClimbToPlatform:
                    SetBriefingState(false, "Checkpoint 2 Passed — Climb the ladder to the working platform.");
                    if (m_LadderClimber != null)
                        m_LadderClimber.SetClimbingAllowed(true);
                    if (m_Checkpoint3 != null)
                        m_Checkpoint3.SetCheckpointUnlocked(false, "Locked. Climb to the working platform first.");
                    break;

                case TrainingStage.Checkpoint3_ElectricalHazard:
                    SetBriefingState(false, "Top Platform Reached — Next: Checkpoint 3 (Hazard Check).");
                    if (m_LadderClimber != null)
                        m_LadderClimber.SetClimbingAllowed(false);
                    if (m_Checkpoint3 != null)
                        m_Checkpoint3.SetCheckpointUnlocked(true);
                    break;

                case TrainingStage.Completed:
                    SetBriefingState(false, "All Training Checkpoints Complete.");
                    if (m_LadderClimber != null)
                        m_LadderClimber.SetClimbingAllowed(false);
                    if (m_AssessmentRoot != null)
                        m_AssessmentRoot.SetActive(true);
                    RefreshAssessmentDisplay();
                    break;
            }

            if (stageChanged)
                StageEntered?.Invoke(stage);
        }

        private void SetBriefingState(bool canStart, string statusMessage)
        {
            if (m_BriefingRoot != null)
                m_BriefingRoot.SetActive(true);

            if (m_StartTrainingButton != null)
                m_StartTrainingButton.interactable = canStart;

            if (m_BriefingStatusText != null)
                m_BriefingStatusText.text = statusMessage;
        }

        private void SubscribeEvents()
        {
            if (m_EventsSubscribed)
                return;

            m_EventsSubscribed = true;

            if (m_StartTrainingButton != null)
                m_StartTrainingButton.onClick.AddListener(BeginTraining);

            if (m_RestartTrainingButton != null)
                m_RestartTrainingButton.onClick.AddListener(RestartTraining);

            if (m_Checkpoint1 != null)
            {
                m_Checkpoint1.Passed += OnCheckpoint1Passed;
                m_Checkpoint1.MistakeRecorded += OnCheckpoint1Mistake;
            }

            if (m_Checkpoint2 != null)
            {
                m_Checkpoint2.Passed += OnCheckpoint2Passed;
                m_Checkpoint2.MistakeRecorded += OnCheckpoint2Mistake;
            }

            if (m_Checkpoint3 != null)
            {
                m_Checkpoint3.Passed += OnCheckpoint3Passed;
                m_Checkpoint3.MistakeRecorded += OnCheckpoint3Mistake;
            }

            if (m_LadderClimber != null)
                m_LadderClimber.ReachedTopPlatform += OnReachedTopPlatform;
        }

        private void UnsubscribeEvents()
        {
            if (!m_EventsSubscribed)
                return;

            m_EventsSubscribed = false;

            if (m_StartTrainingButton != null)
                m_StartTrainingButton.onClick.RemoveListener(BeginTraining);

            if (m_RestartTrainingButton != null)
                m_RestartTrainingButton.onClick.RemoveListener(RestartTraining);

            if (m_Checkpoint1 != null)
            {
                m_Checkpoint1.Passed -= OnCheckpoint1Passed;
                m_Checkpoint1.MistakeRecorded -= OnCheckpoint1Mistake;
            }

            if (m_Checkpoint2 != null)
            {
                m_Checkpoint2.Passed -= OnCheckpoint2Passed;
                m_Checkpoint2.MistakeRecorded -= OnCheckpoint2Mistake;
            }

            if (m_Checkpoint3 != null)
            {
                m_Checkpoint3.Passed -= OnCheckpoint3Passed;
                m_Checkpoint3.MistakeRecorded -= OnCheckpoint3Mistake;
            }

            if (m_LadderClimber != null)
                m_LadderClimber.ReachedTopPlatform -= OnReachedTopPlatform;
        }

        private void OnCheckpoint1Passed()
        {
            if (CurrentStage == TrainingStage.Checkpoint1_HarnessInspection)
                ApplyStageState(TrainingStage.Checkpoint2_FallProtection);
        }

        private void OnCheckpoint2Passed()
        {
            if (CurrentStage == TrainingStage.Checkpoint2_FallProtection)
                ApplyStageState(TrainingStage.ClimbToPlatform);
        }

        private void OnReachedTopPlatform()
        {
            m_HasReachedTopPlatform = true;
            if (CurrentStage == TrainingStage.ClimbToPlatform)
                ApplyStageState(TrainingStage.Checkpoint3_ElectricalHazard);
        }

        private void OnCheckpoint3Passed()
        {
            if (CurrentStage == TrainingStage.Checkpoint3_ElectricalHazard)
                ApplyStageState(TrainingStage.Completed);
        }

        private void OnCheckpoint1Mistake() => HandleCheckpointMistake(1);

        private void OnCheckpoint2Mistake() => HandleCheckpointMistake(2);

        private void OnCheckpoint3Mistake() => HandleCheckpointMistake(3);

        private void HandleCheckpointMistake(int checkpointNumber)
        {
            if (m_AssessmentRoot != null && m_AssessmentRoot.activeSelf)
                RefreshAssessmentDisplay();

            CheckpointIncorrect?.Invoke(checkpointNumber);
        }

        private void ResolveReferencesIfNeeded()
        {
            if (m_Checkpoint1 == null)
                m_Checkpoint1 = FindFirstObjectByType<HarnessInspectionCheckpoint>(FindObjectsInactive.Include);

            if (m_Checkpoint2 == null)
                m_Checkpoint2 = FindFirstObjectByType<ClimbingSafetyCheckpoint>(FindObjectsInactive.Include);

            if (m_Checkpoint3 == null)
                m_Checkpoint3 = FindFirstObjectByType<ElectricalHazardCheckpoint>(FindObjectsInactive.Include);

            if (m_LadderClimber == null)
                m_LadderClimber = FindFirstObjectByType<ClickLadderClimber>(FindObjectsInactive.Include);

            if (m_NarrationAudio == null)
                m_NarrationAudio = GetComponent<TrainingNarrationAudio>();

            if (m_NarrationAudio == null)
                m_NarrationAudio = FindFirstObjectByType<TrainingNarrationAudio>(FindObjectsInactive.Include);
        }
    }
}
