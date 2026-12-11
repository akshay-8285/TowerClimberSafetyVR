using System;
using UnityEngine;
using UnityEngine.UI;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Handles the Electrical and Site Hazard Awareness checkpoint on the tower working platform.
    /// </summary>
    public class ElectricalHazardCheckpoint : MonoBehaviour
    {
        public event Action Passed;
        public event Action MistakeRecorded;
        [Header("Hazard Setup")]
        [SerializeField]
        [Tooltip("Whether the platform currently has an active electrical hazard.")]
        private bool m_HasElectricalHazard = true;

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
        private Button m_UnsafeButton;

        /// <summary>
        /// True once the trainee identifies the hazard and completes the checkpoint.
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
                m_SafeButton.onClick.AddListener(SelectAreaSafe);

            if (m_UnsafeButton != null)
                m_UnsafeButton.onClick.AddListener(SelectAreaUnsafe);

            ResetDisplay();
        }

        private void OnDestroy()
        {
            if (m_SafeButton != null)
                m_SafeButton.onClick.RemoveListener(SelectAreaSafe);

            if (m_UnsafeButton != null)
                m_UnsafeButton.onClick.RemoveListener(SelectAreaUnsafe);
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
        /// Called when the trainee selects "Area is Safe".
        /// </summary>
        public void SelectAreaSafe()
        {
            if (!IsUnlocked || IsPassed)
                return;

            if (m_HasElectricalHazard)
            {
                RecordMistake(
                    "Unsafe! Exposed wires on the damaged power cable and the open, damaged junction box " +
                    "pose a severe electrocution and arc-flash risk on a conductive steel tower. " +
                    "Do NOT touch or try to repair it—re-inspect and select \"Area is Unsafe\".");
                return;
            }

            PassCheckpoint("Passed! No electrical or site hazards were found—you may proceed with work.");
        }

        /// <summary>
        /// Called when the trainee selects "Area is Unsafe".
        /// </summary>
        public void SelectAreaUnsafe()
        {
            if (!IsUnlocked || IsPassed)
                return;

            if (m_HasElectricalHazard)
            {
                PassCheckpoint(
                    "Checkpoint Passed! Stop work immediately, do NOT touch or attempt to repair the damaged electrical equipment, " +
                    "stay clear of the hazard, and report it to a supervisor or authorized person.");
                return;
            }

            RecordMistake("Incorrect. Inspect the platform equipment again carefully before deciding.");
        }

        private void ResetDisplay()
        {
            if (m_InstructionText != null)
            {
                m_InstructionText.text =
                    "Checkpoint 3: Electrical & Site Hazard Awareness\n" +
                    "Inspect the working platform and electrical equipment before starting work. " +
                    "Do NOT touch or attempt to repair damaged electrical equipment.";
            }

            if (m_FeedbackText != null)
            {
                m_FeedbackText.color = s_NeutralColor;
                m_FeedbackText.text = "Awaiting site safety assessment...";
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

            if (m_UnsafeButton != null)
                m_UnsafeButton.interactable = interactable;
        }

        private void UpdateStatusText(string stateLabel)
        {
            if (m_StatusText != null)
                m_StatusText.text = $"Status: {stateLabel}   |   Mistakes: {MistakeCount}";
        }
    }
}
