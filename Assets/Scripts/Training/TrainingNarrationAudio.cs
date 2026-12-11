using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Identifiers for the 19 voice narration clips across the Tower Climber Safety VR training flow.
    /// </summary>
    public enum NarrationClipId
    {
        None,
        NAR_01_SafetyBriefing,
        NAR_02_StartTraining,
        NAR_03_Checkpoint1Instructions,
        NAR_04_Checkpoint1Incorrect,
        NAR_05_Checkpoint1Correct,
        NAR_06_Checkpoint1PassedTransition,
        NAR_07_Checkpoint2Instructions,
        NAR_08_Checkpoint2Incorrect,
        NAR_09_Checkpoint2Correct,
        NAR_10_Checkpoint2PassedTransition,
        NAR_11_LadderLockedPrompt,
        NAR_12_LadderClimbPrompt,
        NAR_13_TopPlatformReached,
        NAR_14_Checkpoint3Instructions,
        NAR_15_Checkpoint3Incorrect,
        NAR_16_Checkpoint3Correct,
        NAR_17_FinalPass,
        NAR_18_FinalFail,
        NAR_19_FinalIncomplete
    }

    /// <summary>
    /// Central non-overlapping narration audio controller that connects all 19 voice clips
    /// to TrainingManager and ClickLadderClimber events.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class TrainingNarrationAudio : MonoBehaviour
    {
        private readonly struct NarrationRequest
        {
            public readonly NarrationClipId ClipId;
            public readonly AudioClip Clip;
            public readonly string Label;

            public NarrationRequest(NarrationClipId clipId, AudioClip clip, string label)
            {
                ClipId = clipId;
                Clip = clip;
                Label = label;
            }
        }

        [Header("Scene References")]
        [SerializeField]
        private TrainingManager m_TrainingManager;

        [SerializeField]
        private ClickLadderClimber m_LadderClimber;

        [SerializeField]
        private AudioSource m_AudioSource;

        [Header("Playback Settings")]
        [SerializeField]
        [Range(0f, 1f)]
        private float m_Volume = 1f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Short pause between consecutive narration clips in a stage transition sequence.")]
        private float m_InterClipGapSeconds = 0.25f;

        [Header("Safety Briefing & Start (NAR_01 – NAR_02)")]
        [SerializeField]
        private AudioClip m_Nar01_SafetyBriefing;

        [SerializeField]
        private AudioClip m_Nar02_StartTraining;

        [Header("Checkpoint 1 – Harness & Lanyard (NAR_03 – NAR_06)")]
        [SerializeField]
        private AudioClip m_Nar03_Checkpoint1Instructions;

        [SerializeField]
        private AudioClip m_Nar04_Checkpoint1Incorrect;

        [SerializeField]
        private AudioClip m_Nar05_Checkpoint1Correct;

        [SerializeField]
        private AudioClip m_Nar06_Checkpoint1PassedTransition;

        [Header("Checkpoint 2 – Safe Climbing & Fall Protection (NAR_07 – NAR_10)")]
        [SerializeField]
        private AudioClip m_Nar07_Checkpoint2Instructions;

        [SerializeField]
        private AudioClip m_Nar08_Checkpoint2Incorrect;

        [SerializeField]
        private AudioClip m_Nar09_Checkpoint2Correct;

        [SerializeField]
        private AudioClip m_Nar10_Checkpoint2PassedTransition;

        [Header("Ladder Prompts (NAR_11 – NAR_12)")]
        [SerializeField]
        private AudioClip m_Nar11_LadderLockedPrompt;

        [SerializeField]
        private AudioClip m_Nar12_LadderClimbPrompt;

        [Header("Checkpoint 3 – Electrical & Site Hazard (NAR_13 – NAR_16)")]
        [SerializeField]
        private AudioClip m_Nar13_TopPlatformReached;

        [SerializeField]
        private AudioClip m_Nar14_Checkpoint3Instructions;

        [SerializeField]
        private AudioClip m_Nar15_Checkpoint3Incorrect;

        [SerializeField]
        private AudioClip m_Nar16_Checkpoint3Correct;

        [Header("Final Assessment Outcomes (NAR_17 – NAR_19)")]
        [SerializeField]
        private AudioClip m_Nar17_FinalPass;

        [SerializeField]
        private AudioClip m_Nar18_FinalFail;

        [SerializeField]
        private AudioClip m_Nar19_FinalIncomplete;

        private readonly Queue<NarrationRequest> m_PendingSequence = new Queue<NarrationRequest>();
        private Coroutine m_PlaybackCoroutine;
        private int m_PlaybackGeneration;
        private bool m_EventsSubscribed;

        /// <summary>
        /// Identifier of the narration clip currently playing (or None when idle).
        /// </summary>
        public NarrationClipId ActiveClipId { get; private set; } = NarrationClipId.None;

        /// <summary>
        /// AudioClip currently loaded on the AudioSource.
        /// </summary>
        public AudioClip CurrentAudioClip => m_AudioSource != null ? m_AudioSource.clip : null;

        /// <summary>
        /// True while the AudioSource is actively playing narration.
        /// </summary>
        public bool IsPlaying => m_AudioSource != null && m_AudioSource.isPlaying;

        /// <summary>
        /// Number of follow-up narration clips waiting in the active transition sequence.
        /// </summary>
        public int QueuedCount => m_PendingSequence.Count;

        private void Reset()
        {
            ResolveReferences();
            ConfigureAudioSource();
        }

        private void Awake()
        {
            ResolveReferences();
            ConfigureAudioSource();
            ValidateClipAssignments();
        }

        private void OnEnable()
        {
            ResolveReferences();
            SubscribeEvents();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
            StopCurrentNarration();
        }

        /// <summary>
        /// Stops any active or queued narration immediately without overlapping.
        /// </summary>
        public void StopCurrentNarration()
        {
            m_PlaybackGeneration++;
            m_PendingSequence.Clear();

            if (m_PlaybackCoroutine != null)
            {
                StopCoroutine(m_PlaybackCoroutine);
                m_PlaybackCoroutine = null;
            }

            if (m_AudioSource != null)
            {
                m_AudioSource.Stop();
                m_AudioSource.clip = null;
            }

            ActiveClipId = NarrationClipId.None;
        }

        /// <summary>
        /// Stops any previous narration and plays a single narration clip immediately.
        /// </summary>
        public void PlayClip(NarrationClipId clipId, string description)
        {
            StopCurrentNarration();
            PlaySequenceInternal(new NarrationRequest(clipId, GetClip(clipId), description));
        }

        private void PlaySequenceInternal(params NarrationRequest[] requests)
        {
            StopCurrentNarration();

            if (requests == null || requests.Length == 0)
                return;

            for (int i = 0; i < requests.Length; i++)
            {
                NarrationRequest req = requests[i];
                if (req.Clip == null)
                {
                    Debug.LogWarning($"[TrainingNarrationAudio] Missing AudioClip for {req.ClipId} ({req.Label}). Narration skipped.");
                    continue;
                }

                m_PendingSequence.Enqueue(req);
            }

            if (m_PendingSequence.Count == 0)
                return;

            if (!isActiveAndEnabled || !gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[TrainingNarrationAudio] Cannot start narration coroutine while GameObject/component is inactive.");
                m_PendingSequence.Clear();
                return;
            }

            int generation = m_PlaybackGeneration;
            m_PlaybackCoroutine = StartCoroutine(PlaySequenceRoutine(generation));
        }

        private IEnumerator PlaySequenceRoutine(int generation)
        {
            while (m_PendingSequence.Count > 0 && m_PlaybackGeneration == generation)
            {
                NarrationRequest next = m_PendingSequence.Dequeue();
                if (next.Clip == null || m_AudioSource == null)
                    continue;

                ConfigureAudioSource();
                m_AudioSource.Stop();
                m_AudioSource.clip = next.Clip;
                ActiveClipId = next.ClipId;
                m_AudioSource.Play();

                while (m_PlaybackGeneration == generation && m_AudioSource != null && m_AudioSource.isPlaying)
                    yield return null;

                if (m_PlaybackGeneration != generation)
                    yield break;

                if (m_PendingSequence.Count > 0 && m_InterClipGapSeconds > 0f)
                {
                    float elapsed = 0f;
                    while (elapsed < m_InterClipGapSeconds && m_PlaybackGeneration == generation)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        yield return null;
                    }
                }
            }

            if (m_PlaybackGeneration == generation)
            {
                if (m_AudioSource != null && !m_AudioSource.isPlaying)
                    m_AudioSource.clip = null;

                ActiveClipId = NarrationClipId.None;
                m_PlaybackCoroutine = null;
            }
        }

        private void OnStageEntered(TrainingStage stage)
        {
            switch (stage)
            {
                case TrainingStage.SafetyBriefing:
                    PlaySequenceInternal(
                        new NarrationRequest(NarrationClipId.NAR_01_SafetyBriefing, m_Nar01_SafetyBriefing, "Safety Briefing"));
                    break;

                case TrainingStage.Checkpoint1_HarnessInspection:
                    PlaySequenceInternal(
                        new NarrationRequest(NarrationClipId.NAR_02_StartTraining, m_Nar02_StartTraining, "Start Training"),
                        new NarrationRequest(NarrationClipId.NAR_03_Checkpoint1Instructions, m_Nar03_Checkpoint1Instructions, "Checkpoint 1 Instructions"));
                    break;

                case TrainingStage.Checkpoint2_FallProtection:
                    PlaySequenceInternal(
                        new NarrationRequest(NarrationClipId.NAR_05_Checkpoint1Correct, m_Nar05_Checkpoint1Correct, "CP1 Correct Feedback"),
                        new NarrationRequest(NarrationClipId.NAR_06_Checkpoint1PassedTransition, m_Nar06_Checkpoint1PassedTransition, "CP1 Passed Transition"),
                        new NarrationRequest(NarrationClipId.NAR_07_Checkpoint2Instructions, m_Nar07_Checkpoint2Instructions, "Checkpoint 2 Instructions"));
                    break;

                case TrainingStage.ClimbToPlatform:
                    PlaySequenceInternal(
                        new NarrationRequest(NarrationClipId.NAR_09_Checkpoint2Correct, m_Nar09_Checkpoint2Correct, "CP2 Correct Feedback"),
                        new NarrationRequest(NarrationClipId.NAR_10_Checkpoint2PassedTransition, m_Nar10_Checkpoint2PassedTransition, "CP2 Passed / Climbing Transition"));
                    break;

                case TrainingStage.Checkpoint3_ElectricalHazard:
                    PlaySequenceInternal(
                        new NarrationRequest(NarrationClipId.NAR_13_TopPlatformReached, m_Nar13_TopPlatformReached, "Top Platform Reached"),
                        new NarrationRequest(NarrationClipId.NAR_14_Checkpoint3Instructions, m_Nar14_Checkpoint3Instructions, "Checkpoint 3 Instructions"));
                    break;

                case TrainingStage.Completed:
                    AssessmentOutcome outcome = m_TrainingManager != null
                        ? m_TrainingManager.EvaluateOutcome()
                        : AssessmentOutcome.Incomplete;

                    if (outcome == AssessmentOutcome.Pass)
                    {
                        PlaySequenceInternal(
                            new NarrationRequest(NarrationClipId.NAR_16_Checkpoint3Correct, m_Nar16_Checkpoint3Correct, "CP3 Correct Feedback"),
                            new NarrationRequest(NarrationClipId.NAR_17_FinalPass, m_Nar17_FinalPass, "Final PASS Result"));
                    }
                    else if (outcome == AssessmentOutcome.Fail)
                    {
                        PlaySequenceInternal(
                            new NarrationRequest(NarrationClipId.NAR_16_Checkpoint3Correct, m_Nar16_Checkpoint3Correct, "CP3 Correct Feedback"),
                            new NarrationRequest(NarrationClipId.NAR_18_FinalFail, m_Nar18_FinalFail, "Final FAIL Result"));
                    }
                    else
                    {
                        PlaySequenceInternal(
                            new NarrationRequest(NarrationClipId.NAR_16_Checkpoint3Correct, m_Nar16_Checkpoint3Correct, "CP3 Correct Feedback"),
                            new NarrationRequest(NarrationClipId.NAR_19_FinalIncomplete, m_Nar19_FinalIncomplete, "Final INCOMPLETE Result"));
                    }
                    break;
            }
        }

        private void OnCheckpointIncorrect(int checkpointNumber)
        {
            switch (checkpointNumber)
            {
                case 1:
                    PlayClip(NarrationClipId.NAR_04_Checkpoint1Incorrect, "CP1 Incorrect Feedback");
                    break;
                case 2:
                    PlayClip(NarrationClipId.NAR_08_Checkpoint2Incorrect, "CP2 Incorrect Feedback");
                    break;
                case 3:
                    PlayClip(NarrationClipId.NAR_15_Checkpoint3Incorrect, "CP3 Incorrect Feedback");
                    break;
            }
        }

        private void OnIncompleteAssessmentDisplayed()
        {
            PlayClip(NarrationClipId.NAR_19_FinalIncomplete, "Final INCOMPLETE Result");
        }

        private void OnLadderLockedPromptShown()
        {
            PlayClip(NarrationClipId.NAR_11_LadderLockedPrompt, "Ladder Locked Prompt");
        }

        private void OnLadderClimbPromptShown()
        {
            PlayClip(NarrationClipId.NAR_12_LadderClimbPrompt, "Ladder Climb Prompt");
        }

        private void SubscribeEvents()
        {
            if (m_EventsSubscribed)
                return;

            m_EventsSubscribed = true;

            if (m_TrainingManager != null)
            {
                m_TrainingManager.StageEntered += OnStageEntered;
                m_TrainingManager.CheckpointIncorrect += OnCheckpointIncorrect;
                m_TrainingManager.IncompleteAssessmentDisplayed += OnIncompleteAssessmentDisplayed;
            }
            else
            {
                Debug.LogWarning("[TrainingNarrationAudio] TrainingManager reference is missing. Stage and checkpoint narration will not play.");
            }

            if (m_LadderClimber != null)
            {
                m_LadderClimber.LadderLockedPromptShown += OnLadderLockedPromptShown;
                m_LadderClimber.LadderClimbPromptShown += OnLadderClimbPromptShown;
            }
            else
            {
                Debug.LogWarning("[TrainingNarrationAudio] ClickLadderClimber reference is missing. Ladder prompt narration will not play.");
            }
        }

        private void UnsubscribeEvents()
        {
            if (!m_EventsSubscribed)
                return;

            m_EventsSubscribed = false;

            if (m_TrainingManager != null)
            {
                m_TrainingManager.StageEntered -= OnStageEntered;
                m_TrainingManager.CheckpointIncorrect -= OnCheckpointIncorrect;
                m_TrainingManager.IncompleteAssessmentDisplayed -= OnIncompleteAssessmentDisplayed;
            }

            if (m_LadderClimber != null)
            {
                m_LadderClimber.LadderLockedPromptShown -= OnLadderLockedPromptShown;
                m_LadderClimber.LadderClimbPromptShown -= OnLadderClimbPromptShown;
            }
        }

        private void ResolveReferences()
        {
            if (m_AudioSource == null)
                m_AudioSource = GetComponent<AudioSource>();

            if (m_TrainingManager == null)
                m_TrainingManager = GetComponent<TrainingManager>();
            if (m_TrainingManager == null)
                m_TrainingManager = FindFirstObjectByType<TrainingManager>(FindObjectsInactive.Include);

            if (m_LadderClimber == null)
                m_LadderClimber = FindFirstObjectByType<ClickLadderClimber>(FindObjectsInactive.Include);
        }

        private void ConfigureAudioSource()
        {
            if (m_AudioSource == null)
                return;

            m_AudioSource.playOnAwake = false;
            m_AudioSource.loop = false;
            m_AudioSource.spatialBlend = 0f;
            m_AudioSource.volume = Mathf.Clamp01(m_Volume);
            m_AudioSource.priority = 0;
        }

        private void ValidateClipAssignments()
        {
            NarrationClipId[] ids =
            {
                NarrationClipId.NAR_01_SafetyBriefing,
                NarrationClipId.NAR_02_StartTraining,
                NarrationClipId.NAR_03_Checkpoint1Instructions,
                NarrationClipId.NAR_04_Checkpoint1Incorrect,
                NarrationClipId.NAR_05_Checkpoint1Correct,
                NarrationClipId.NAR_06_Checkpoint1PassedTransition,
                NarrationClipId.NAR_07_Checkpoint2Instructions,
                NarrationClipId.NAR_08_Checkpoint2Incorrect,
                NarrationClipId.NAR_09_Checkpoint2Correct,
                NarrationClipId.NAR_10_Checkpoint2PassedTransition,
                NarrationClipId.NAR_11_LadderLockedPrompt,
                NarrationClipId.NAR_12_LadderClimbPrompt,
                NarrationClipId.NAR_13_TopPlatformReached,
                NarrationClipId.NAR_14_Checkpoint3Instructions,
                NarrationClipId.NAR_15_Checkpoint3Incorrect,
                NarrationClipId.NAR_16_Checkpoint3Correct,
                NarrationClipId.NAR_17_FinalPass,
                NarrationClipId.NAR_18_FinalFail,
                NarrationClipId.NAR_19_FinalIncomplete
            };

            for (int i = 0; i < ids.Length; i++)
            {
                if (GetClip(ids[i]) == null)
                    Debug.LogWarning($"[TrainingNarrationAudio] AudioClip field for {ids[i]} is not assigned on '{gameObject.name}'.");
            }
        }

        private AudioClip GetClip(NarrationClipId clipId)
        {
            switch (clipId)
            {
                case NarrationClipId.NAR_01_SafetyBriefing: return m_Nar01_SafetyBriefing;
                case NarrationClipId.NAR_02_StartTraining: return m_Nar02_StartTraining;
                case NarrationClipId.NAR_03_Checkpoint1Instructions: return m_Nar03_Checkpoint1Instructions;
                case NarrationClipId.NAR_04_Checkpoint1Incorrect: return m_Nar04_Checkpoint1Incorrect;
                case NarrationClipId.NAR_05_Checkpoint1Correct: return m_Nar05_Checkpoint1Correct;
                case NarrationClipId.NAR_06_Checkpoint1PassedTransition: return m_Nar06_Checkpoint1PassedTransition;
                case NarrationClipId.NAR_07_Checkpoint2Instructions: return m_Nar07_Checkpoint2Instructions;
                case NarrationClipId.NAR_08_Checkpoint2Incorrect: return m_Nar08_Checkpoint2Incorrect;
                case NarrationClipId.NAR_09_Checkpoint2Correct: return m_Nar09_Checkpoint2Correct;
                case NarrationClipId.NAR_10_Checkpoint2PassedTransition: return m_Nar10_Checkpoint2PassedTransition;
                case NarrationClipId.NAR_11_LadderLockedPrompt: return m_Nar11_LadderLockedPrompt;
                case NarrationClipId.NAR_12_LadderClimbPrompt: return m_Nar12_LadderClimbPrompt;
                case NarrationClipId.NAR_13_TopPlatformReached: return m_Nar13_TopPlatformReached;
                case NarrationClipId.NAR_14_Checkpoint3Instructions: return m_Nar14_Checkpoint3Instructions;
                case NarrationClipId.NAR_15_Checkpoint3Incorrect: return m_Nar15_Checkpoint3Incorrect;
                case NarrationClipId.NAR_16_Checkpoint3Correct: return m_Nar16_Checkpoint3Correct;
                case NarrationClipId.NAR_17_FinalPass: return m_Nar17_FinalPass;
                case NarrationClipId.NAR_18_FinalFail: return m_Nar18_FinalFail;
                case NarrationClipId.NAR_19_FinalIncomplete: return m_Nar19_FinalIncomplete;
                default: return null;
            }
        }
    }
}
