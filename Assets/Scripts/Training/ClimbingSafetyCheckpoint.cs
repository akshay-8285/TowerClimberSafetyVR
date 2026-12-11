using System;
using UnityEngine;
using UnityEngine.UI;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Handles the Safe Climbing and Fall Protection checkpoint at the base of the tower ladder.
    /// </summary>
    public class ClimbingSafetyCheckpoint : MonoBehaviour
    {
        public event Action Passed;
        public event Action MistakeRecorded;
        [Header("Fall Protection Setup")]
        [SerializeField]
        [Tooltip("Whether the ladder fall-protection connection is properly secured.")]
        private bool m_IsFallProtectionSecured = false;

        [Header("UI References")]
        [SerializeField]
        private Text m_InstructionText;

        [SerializeField]
        private Text m_FeedbackText;

        [SerializeField]
        private Text m_StatusText;

        [SerializeField]
        private Button m_ContinueButton;

        [SerializeField]
        private Button m_StopReportButton;

        /// <summary>
        /// True once the trainee identifies the unsecured fall protection and stops to report it.
        /// </summary>
        public bool IsPassed { get; private set; }

        /// <summary>
        /// True when this checkpoint is currently unlocked for trainee interaction.
        /// </summary>
        public bool IsUnlocked { get; private set; } = true;

        /// <summary>
        /// Number of incorrect submissions recorded during this checkpoint.
        /// </summary>
        public int MistakeCount { get; private set; }

        private static readonly Color s_NeutralColor = new Color(0.92f, 0.94f, 0.96f, 1f);
        private static readonly Color s_ErrorColor = new Color(1f, 0.45f, 0.38f, 1f);
        private static readonly Color s_PassColor = new Color(0.35f, 0.92f, 0.55f, 1f);

        private void Awake()
        {
            if (m_ContinueButton != null)
                m_ContinueButton.onClick.AddListener(SelectContinueClimbing);

            if (m_StopReportButton != null)
                m_StopReportButton.onClick.AddListener(SelectStopAndReport);

            ResetDisplay();
        }

        private void OnDestroy()
        {
            if (m_ContinueButton != null)
                m_ContinueButton.onClick.RemoveListener(SelectContinueClimbing);

            if (m_StopReportButton != null)
                m_StopReportButton.onClick.RemoveListener(SelectStopAndReport);
        }

        /// <summary>
        /// Enables or locks trainee interaction with this checkpoint without modifying MistakeCount.
        /// </summary>
        public void SetCheckpointUnlocked(bool unlocked, string lockedMessage = null)
        {
            IsUnlocked = unlocked;
            if (IsPassed)
            {
                SetButtonsInteractable(false);
                return;
            }

            if (unlocked)
            {
                ResetDisplay();
                SetButtonsInteractable(true);
            }
            else
            {
                SetButtonsInteractable(false);
                if (m_FeedbackText != null)
                {
                    m_FeedbackText.color = s_NeutralColor;
                    m_FeedbackText.text = string.IsNullOrEmpty(lockedMessage)
                        ? "Locked. Complete the previous training step first."
                        : lockedMessage;
                }
                UpdateStatusText("LOCKED");
            }
        }

        /// <summary>
        /// Called when the trainee selects "Continue Climbing".
        /// Only records a mistake and warns the trainee; does not initiate climbing.
        /// </summary>
        public void SelectContinueClimbing()
        {
            if (!IsUnlocked || IsPassed)
                return;

            if (!m_IsFallProtectionSecured)
            {
                RecordMistake(
                    "Unsafe! The fall-protection carabiner is unlatched and disconnected from the ladder safety anchor. " +
                    "Climbing without a secured fall-arrest connection leaves you unprotected against a fatal fall. " +
                    "Do not climb—select \"Stop and Report\" instead.");
                return;
            }

            PassCheckpoint("Passed! Fall protection is properly secured and ready for safe climbing.");
        }

        /// <summary>
        /// Called when the trainee selects "Stop and Report".
        /// </summary>
        public void SelectStopAndReport()
        {
            if (!IsUnlocked || IsPassed)
                return;

            if (!m_IsFallProtectionSecured)
            {
                PassCheckpoint(
                    "Checkpoint Passed! You noticed the unsecured fall-protection connection, refused to climb, " +
                    "remained safely on the ground, and reported the issue so it can be secured before anyone ascends.");
                return;
            }

            RecordMistake("Incorrect. Inspect the fall-protection connection on the ladder again before deciding.");
        }

        private void ResetDisplay()
        {
            if (m_InstructionText != null)
            {
                m_InstructionText.text =
                    "Checkpoint 2: Safe Climbing & Fall Protection\n" +
                    "Inspect the fall-protection rail and carabiner connection on the left side of the ladder before climbing, then choose an option below.";
            }

            if (m_FeedbackText != null)
            {
                m_FeedbackText.color = s_NeutralColor;
                m_FeedbackText.text = "Awaiting pre-climb safety check...";
            }

            UpdateStatusText("Pending");
        }

        private void RecordMistake(string explanation)
        {
            MistakeCount++;

            if (m_FeedbackText != null)
            {
                m_FeedbackText.color = s_ErrorColor;
                m_FeedbackText.text = explanation;
            }

            UpdateStatusText("Try Again");
            MistakeRecorded?.Invoke();
        }

        private void PassCheckpoint(string message)
        {
            IsPassed = true;

            if (m_FeedbackText != null)
            {
                m_FeedbackText.color = s_PassColor;
                m_FeedbackText.text = message;
            }

            UpdateStatusText("PASSED");
            SetButtonsInteractable(false);
            Passed?.Invoke();
        }

        private void SetButtonsInteractable(bool interactable)
        {
            if (m_ContinueButton != null)
                m_ContinueButton.interactable = interactable;

            if (m_StopReportButton != null)
                m_StopReportButton.interactable = interactable;
        }

        private void UpdateStatusText(string stateLabel)
        {
            if (m_StatusText != null)
                m_StatusText.text = $"Status: {stateLabel}   |   Mistakes: {MistakeCount}";
        }
    }
}
