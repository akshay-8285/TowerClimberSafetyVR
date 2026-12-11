using System;
using UnityEngine;
using UnityEngine.UI;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Handles the Harness and Lanyard Inspection checkpoint UI logic.
    /// </summary>
    public class HarnessInspectionCheckpoint : MonoBehaviour
    {
        public event Action Passed;
        public event Action MistakeRecorded;
        [Header("Inspection Setup")]
        [SerializeField]
        [Tooltip("Whether the inspected harness/lanyard prop currently has a safety defect.")]
        private bool m_IsEquipmentDamaged = true;

        [Header("UI References")]
        [SerializeField]
        private Text m_InstructionText;

        [SerializeField]
        private Text m_FeedbackText;

        [SerializeField]
        private Text m_StatusText;

        [SerializeField]
        private Button m_SafeButton;

        [SerializeField]
        private Button m_DamagedButton;

        /// <summary>
        /// True once the trainee completes the inspection correctly.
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
            if (m_SafeButton != null)
                m_SafeButton.onClick.AddListener(SelectEquipmentSafe);

            if (m_DamagedButton != null)
                m_DamagedButton.onClick.AddListener(SelectEquipmentDamaged);

            ResetDisplay();
        }

        private void OnDestroy()
        {
            if (m_SafeButton != null)
                m_SafeButton.onClick.RemoveListener(SelectEquipmentSafe);

            if (m_DamagedButton != null)
                m_DamagedButton.onClick.RemoveListener(SelectEquipmentDamaged);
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
        /// Called when the trainee selects "Equipment is Safe".
        /// </summary>
        public void SelectEquipmentSafe()
        {
            if (!IsUnlocked || IsPassed)
                return;

            if (m_IsEquipmentDamaged)
            {
                RecordMistake(
                    "Unsafe! The lanyard webbing is visibly frayed/torn and the snap hook gate is bent. " +
                    "Damaged fall-arrest gear can snap under load. Re-inspect the gear and select \"Equipment is Damaged\".");
                return;
            }

            PassCheckpoint("Passed! The harness and lanyard passed inspection and are safe for climbing.");
        }

        /// <summary>
        /// Called when the trainee selects "Equipment is Damaged".
        /// </summary>
        public void SelectEquipmentDamaged()
        {
            if (!IsUnlocked || IsPassed)
                return;

            if (m_IsEquipmentDamaged)
            {
                PassCheckpoint(
                    "Checkpoint Passed! You spotted the frayed lanyard webbing and damaged hook, " +
                    "rejected the unsafe gear, and tagged it out of service.");
                return;
            }

            RecordMistake("Incorrect. This equipment has no defects—re-inspect carefully and try again.");
        }

        private void ResetDisplay()
        {
            if (m_InstructionText != null)
            {
                m_InstructionText.text =
                    "Checkpoint 1: Harness & Lanyard Inspection\n" +
                    "Inspect the safety harness and lanyard on the table for frayed webbing, tears, or damaged hardware, then choose an option below.";
            }

            if (m_FeedbackText != null)
            {
                m_FeedbackText.color = s_NeutralColor;
                m_FeedbackText.text = "Awaiting inspection decision...";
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
            if (m_SafeButton != null)
                m_SafeButton.interactable = interactable;

            if (m_DamagedButton != null)
                m_DamagedButton.interactable = interactable;
        }

        private void UpdateStatusText(string stateLabel)
        {
            if (m_StatusText != null)
                m_StatusText.text = $"Status: {stateLabel}   |   Mistakes: {MistakeCount}";
        }
    }
}
