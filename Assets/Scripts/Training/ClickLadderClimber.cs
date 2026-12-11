using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Gravity;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Desktop-friendly click-to-climb system for VerticalLadder with contextual hand swap:
    /// approaching the dedicated LadderApproachTrigger hides controller meshes, shows
    /// simulated 3D hands, displays "Press Left Click to Climb", highlights the next rung
    /// bright green, animates alternating hands per click up the ladder, and restores normal
    /// controllers and locomotion when exiting or reaching the top working platform.
    /// </summary>
    public class ClickLadderClimber : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField]
        [Tooltip("XR Origin root transform moved during climbing. Auto-resolved if left unset.")]
        private Transform m_XROrigin;

        [SerializeField]
        [Tooltip("Parent transform containing the ordered ladder rung objects. Auto-resolved to child 'Rungs' if unset.")]
        private Transform m_RungsRoot;

        [SerializeField]
        [Tooltip("Target landing transform on the working platform. Auto-resolved to 'TopPlatformAnchor' if unset.")]
        private Transform m_TopPlatformAnchor;

        [SerializeField]
        [Tooltip("Dedicated trigger collider detecting player entry/exit near the ladder base.")]
        private Collider m_ApproachTriggerCollider;

        [SerializeField]
        [Tooltip("Root GameObject of the \"Press Left Click to Climb\" prompt UI.")]
        private GameObject m_ClimbPromptRoot;

        [Header("Controller & Hand Visuals")]
        [SerializeField]
        [Tooltip("Visible controller model root under Left Controller (renderers hidden during climb mode).")]
        private Transform m_LeftControllerVisual;

        [SerializeField]
        [Tooltip("Visible controller model root under Right Controller (renderers hidden during climb mode).")]
        private Transform m_RightControllerVisual;

        [SerializeField]
        [Tooltip("Simulated 3D Left Hand model attached to Left Controller.")]
        private Transform m_LeftHandModel;

        [SerializeField]
        [Tooltip("Simulated 3D Right Hand model attached to Right Controller.")]
        private Transform m_RightHandModel;

        [Header("Climb Motion & Highlight")]
        [SerializeField]
        [Tooltip("Horizontal distance in front of the ladder center where the player stands while climbing.")]
        private float m_StandOffsetFromLadder = 0.56f;

        [SerializeField]
        [Tooltip("Duration in seconds to smoothly move up one rung.")]
        private float m_RungStepDuration = 0.18f;

        [SerializeField]
        [Tooltip("Duration in seconds to step over the top rung onto the working platform.")]
        private float m_PlatformExitDuration = 0.45f;

        [SerializeField]
        [Tooltip("Bright green base color applied to the currently highlighted next rung.")]
        private Color m_HighlightColor = new Color(0.10f, 1.00f, 0.25f, 1f);

        [SerializeField]
        [Tooltip("Bright green emission color applied to the currently highlighted next rung.")]
        private Color m_EmissionColor = new Color(0.15f, 1.80f, 0.30f, 1f);

        private readonly List<Transform> m_Rungs = new List<Transform>();
        private ContinuousMoveProvider m_MoveProvider;
        private GravityProvider m_GravityProvider;
        private CharacterController m_CharacterController;
        private Transform m_PlayerCamera;
        private NearFarInteractor[] m_NearFarInteractors = new NearFarInteractor[0];

        private Renderer[] m_LeftControllerRenderers = new Renderer[0];
        private Renderer[] m_RightControllerRenderers = new Renderer[0];
        private Renderer[] m_LeftHandRenderers = new Renderer[0];
        private Renderer[] m_RightHandRenderers = new Renderer[0];
        private Text m_ClimbPromptText;

        private Vector3 m_LadderCenter;
        private Material m_OriginalRungMaterial;
        private Material m_HighlightMaterial;
        private Renderer m_HighlightedRenderer;

        private bool m_ClimbingAllowed = true;
        private bool m_IsInApproachZone;
        private bool m_IsHandModeActive;
        private bool m_IsClimbing;
        private bool m_IsMovingStep;
        private bool m_IsExitingToPlatform;
        private int m_CurrentRungIndex = -1;

        private enum ApproachPromptState
        {
            None,
            Locked,
            ClimbReady
        }

        private ApproachPromptState m_ActivePromptState = ApproachPromptState.None;

        private Vector3 m_MoveStartPos;
        private Vector3 m_MoveMidPos;
        private Vector3 m_MoveEndPos;
        private float m_MoveElapsed;
        private float m_MoveDuration;

        private bool m_UseLeftHandNext = true;
        private bool m_ActiveHandIsLeft;
        private float m_HandAnimTimer;
        private float m_HandAnimDuration = 0.24f;
        private Vector3 m_LeftHandInitialLocalPos;
        private Quaternion m_LeftHandInitialLocalRot;
        private Vector3 m_RightHandInitialLocalPos;
        private Quaternion m_RightHandInitialLocalRot;
        private bool m_HasCachedHandPoses;

        private bool m_SavedMoveEnabled;
        private bool m_SavedGravityEnabled;
        private bool m_SavedCharacterControllerEnabled;
        private bool m_HasDisabledLocomotion;

        public event Action ReachedTopPlatform;
        public event Action LadderLockedPromptShown;
        public event Action LadderClimbPromptShown;

        /// <summary>
        /// True when sequential training progression allows climbing the ladder.
        /// </summary>
        public bool ClimbingAllowed => m_ClimbingAllowed;

        /// <summary>
        /// True while the player is inside the ladder approach trigger or actively climbing.
        /// </summary>
        public bool IsHandModeActive => m_IsHandModeActive;

        /// <summary>
        /// True while the player is actively climbing the ladder or stepping onto the top platform.
        /// </summary>
        public bool IsClimbing => m_IsClimbing;

        /// <summary>
        /// Zero-based index of the rung the player is currently on (-1 while on the ground/platform).
        /// </summary>
        public int CurrentRungIndex => m_CurrentRungIndex;

        private void Awake()
        {
            ResolveSceneReferences();
            CacheVisualRenderers();
            CollectRungs();
            PrepareHighlightMaterial();
            CacheInitialHandPoses();
            SetHandClimbVisualState(false);
        }

        private void OnDisable()
        {
            ClearRungHighlight();
            ResetHandVisuals();
            SetHandClimbVisualState(false);
            RestoreLocomotion();
            m_IsInApproachZone = false;
            m_IsClimbing = false;
            m_IsMovingStep = false;
            m_IsExitingToPlatform = false;
            m_CurrentRungIndex = -1;
            m_ActivePromptState = ApproachPromptState.None;
        }

        private void OnDestroy()
        {
            if (m_HighlightMaterial != null)
            {
                Destroy(m_HighlightMaterial);
                m_HighlightMaterial = null;
            }
        }

        private void Update()
        {
            if (m_Rungs.Count == 0 || m_XROrigin == null)
                return;

            UpdateClimbMotion();
            UpdateHandAnimation();

            if (m_IsExitingToPlatform)
                return;

            if (!m_IsClimbing)
                SyncApproachBoundsWhenIdle();

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                TryHandleClimbClick();
        }

        /// <summary>
        /// Called by <see cref="LadderApproachTrigger"/> when XR Origin enters the ladder approach collider.
        /// </summary>
        public void NotifyApproachTriggerEntered()
        {
            if (m_IsClimbing || m_IsExitingToPlatform || m_IsInApproachZone)
                return;

            EnterApproachContext();
        }

        /// <summary>
        /// Called by <see cref="LadderApproachTrigger"/> when XR Origin exits the ladder approach collider.
        /// </summary>
        public void NotifyApproachTriggerExited()
        {
            if (m_IsClimbing || m_IsExitingToPlatform)
                return;

            // Only exit if the player's actual body/camera position is outside the approach collider.
            if (!IsPlayerInApproachBounds())
                ExitApproachContext();
        }

        /// <summary>
        /// Enables or locks ladder climbing and contextual hand/rung activation.
        /// Controlled by TrainingManager so climbing only unlocks after Checkpoint 2 passes.
        /// </summary>
        public void SetClimbingAllowed(bool allowed)
        {
            m_ClimbingAllowed = allowed;

            if (!allowed && !m_IsClimbing && !m_IsExitingToPlatform)
            {
                ClearRungHighlight();
                ResetHandVisuals();
                SetHandClimbVisualState(false);

                if (m_IsInApproachZone)
                    ShowLockedPrompt();
            }
            else if (allowed && !m_IsClimbing && !m_IsExitingToPlatform)
            {
                if (IsPlayerInApproachBounds())
                    EnterApproachContext();
            }
        }

        /// <summary>
        /// Advances the climb by one rung when valid (can also be called directly in tests).
        /// </summary>
        public bool TryHandleClimbClick()
        {
            if (!m_ClimbingAllowed || m_Rungs.Count == 0 || m_XROrigin == null || m_IsExitingToPlatform)
                return false;

            if (!m_IsClimbing && !IsPlayerInApproachBounds())
                return false;

            if (IsPointerOrRayOverUI())
                return false;

            AdvanceOneRung();
            return true;
        }

        private void ResolveSceneReferences()
        {
            if (m_XROrigin == null)
            {
                GameObject rigGo = GameObject.Find("XR Origin (XR Rig)");
                if (rigGo != null)
                    m_XROrigin = rigGo.transform;
            }

            if (m_RungsRoot == null)
                m_RungsRoot = transform.Find("Rungs");

            if (m_TopPlatformAnchor == null)
            {
                m_TopPlatformAnchor = transform.Find("TopPlatformAnchor");
                if (m_TopPlatformAnchor == null)
                {
                    GameObject anchorGo = GameObject.Find("TopPlatformAnchor");
                    if (anchorGo != null)
                        m_TopPlatformAnchor = anchorGo.transform;
                }
            }

            if (m_ApproachTriggerCollider == null)
            {
                Transform triggerTf = transform.Find("LadderApproachTrigger");
                if (triggerTf != null)
                    m_ApproachTriggerCollider = triggerTf.GetComponent<Collider>();
            }

            if (m_ClimbPromptRoot == null)
            {
                Transform promptTf = transform.Find("LadderClimbPromptCanvas");
                if (promptTf != null)
                    m_ClimbPromptRoot = promptTf.gameObject;
            }

            if (m_ClimbPromptRoot != null)
                m_ClimbPromptText = m_ClimbPromptRoot.GetComponentInChildren<Text>(true);

            if (m_XROrigin != null)
            {
                m_MoveProvider = m_XROrigin.GetComponentInChildren<ContinuousMoveProvider>(true);
                m_GravityProvider = m_XROrigin.GetComponentInChildren<GravityProvider>(true);
                m_CharacterController = m_XROrigin.GetComponent<CharacterController>();
                m_NearFarInteractors = m_XROrigin.GetComponentsInChildren<NearFarInteractor>(true);

                Transform camTf = m_XROrigin.Find("Camera Offset/Main Camera");
                if (camTf == null && Camera.main != null)
                    camTf = Camera.main.transform;
                m_PlayerCamera = camTf;

                if (m_LeftControllerVisual == null)
                    m_LeftControllerVisual = m_XROrigin.Find("Camera Offset/Left Controller/Left Controller Visual");

                if (m_RightControllerVisual == null)
                    m_RightControllerVisual = m_XROrigin.Find("Camera Offset/Right Controller/Right Controller Visual");

                if (m_LeftHandModel == null)
                    m_LeftHandModel = m_XROrigin.Find("Camera Offset/Left Controller/SimulatedClimbHand_Left");

                if (m_RightHandModel == null)
                    m_RightHandModel = m_XROrigin.Find("Camera Offset/Right Controller/SimulatedClimbHand_Right");
            }
        }

        private void CacheVisualRenderers()
        {
            m_LeftControllerRenderers = m_LeftControllerVisual != null
                ? m_LeftControllerVisual.GetComponentsInChildren<Renderer>(true)
                : new Renderer[0];

            m_RightControllerRenderers = m_RightControllerVisual != null
                ? m_RightControllerVisual.GetComponentsInChildren<Renderer>(true)
                : new Renderer[0];

            m_LeftHandRenderers = m_LeftHandModel != null
                ? m_LeftHandModel.GetComponentsInChildren<Renderer>(true)
                : new Renderer[0];

            m_RightHandRenderers = m_RightHandModel != null
                ? m_RightHandModel.GetComponentsInChildren<Renderer>(true)
                : new Renderer[0];
        }

        private void CollectRungs()
        {
            m_Rungs.Clear();
            if (m_RungsRoot == null)
                return;

            for (int i = 0; i < m_RungsRoot.childCount; i++)
                m_Rungs.Add(m_RungsRoot.GetChild(i));

            m_Rungs.Sort((a, b) => a.position.y.CompareTo(b.position.y));

            m_LadderCenter = m_Rungs.Count > 0 ? m_Rungs[0].position : transform.position;
        }

        private void PrepareHighlightMaterial()
        {
            if (m_Rungs.Count == 0)
                return;

            Renderer firstRenderer = m_Rungs[0].GetComponent<Renderer>();
            if (firstRenderer == null || firstRenderer.sharedMaterial == null)
                return;

            m_OriginalRungMaterial = firstRenderer.sharedMaterial;
            m_HighlightMaterial = new Material(m_OriginalRungMaterial)
            {
                name = "M_LadderRungHighlightGreen (Instance)"
            };

            if (m_HighlightMaterial.HasProperty("_BaseColor"))
                m_HighlightMaterial.SetColor("_BaseColor", m_HighlightColor);
            if (m_HighlightMaterial.HasProperty("_Color"))
                m_HighlightMaterial.SetColor("_Color", m_HighlightColor);
            if (m_HighlightMaterial.HasProperty("_EmissionColor"))
            {
                m_HighlightMaterial.EnableKeyword("_EMISSION");
                m_HighlightMaterial.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                m_HighlightMaterial.SetColor("_EmissionColor", m_EmissionColor);
            }
        }

        private void CacheInitialHandPoses()
        {
            if (m_HasCachedHandPoses)
                return;

            if (m_LeftHandModel != null)
            {
                m_LeftHandInitialLocalPos = m_LeftHandModel.localPosition;
                m_LeftHandInitialLocalRot = m_LeftHandModel.localRotation;
            }

            if (m_RightHandModel != null)
            {
                m_RightHandInitialLocalPos = m_RightHandModel.localPosition;
                m_RightHandInitialLocalRot = m_RightHandModel.localRotation;
            }

            m_HasCachedHandPoses = true;
        }

        /// <summary>
        /// Returns the player's actual world-space position.
        /// In XR Device Simulator FPS mode, WASD moves Main Camera & CharacterController.bounds.center
        /// while XR Origin.transform.position remains fixed.
        /// </summary>
        private Vector3 GetPlayerWorldBodyPoint()
        {
            if (m_CharacterController != null && m_CharacterController.enabled)
                return m_CharacterController.bounds.center;

            if (m_PlayerCamera != null)
                return new Vector3(m_PlayerCamera.position.x, m_XROrigin.position.y + 0.75f, m_PlayerCamera.position.z);

            return m_XROrigin.position + Vector3.up * 0.75f;
        }

        private Vector3 GetPlayerWorldXZOffsetFromRig()
        {
            Vector3 bodyPos = m_PlayerCamera != null ? m_PlayerCamera.position : GetPlayerWorldBodyPoint();
            return new Vector3(bodyPos.x - m_XROrigin.position.x, 0f, bodyPos.z - m_XROrigin.position.z);
        }

        private bool IsPlayerInApproachBounds()
        {
            if (m_ApproachTriggerCollider != null)
                return m_ApproachTriggerCollider.bounds.Contains(GetPlayerWorldBodyPoint());

            return m_IsInApproachZone;
        }

        private void SyncApproachBoundsWhenIdle()
        {
            bool inside = IsPlayerInApproachBounds();
            if (inside && !m_IsInApproachZone)
                EnterApproachContext();
            else if (!inside && m_IsInApproachZone)
                ExitApproachContext();
        }

        private void EnterApproachContext()
        {
            m_IsInApproachZone = true;

            if (!m_ClimbingAllowed)
            {
                ClearRungHighlight();
                ResetHandVisuals();
                SetHandClimbVisualState(false);
                ShowLockedPrompt();
                return;
            }

            UpdatePromptLabel("Press Left Click to Climb", new Color(1f, 0.94f, 0.35f, 1f));
            SetHandClimbVisualState(true);
            HighlightRung(0);

            if (m_ActivePromptState != ApproachPromptState.ClimbReady)
            {
                m_ActivePromptState = ApproachPromptState.ClimbReady;
                LadderClimbPromptShown?.Invoke();
            }
        }

        private void ShowLockedPrompt()
        {
            UpdatePromptLabel("Locked: Complete Checkpoint 2 First", new Color(1f, 0.52f, 0.42f, 1f));
            if (m_ClimbPromptRoot != null)
                m_ClimbPromptRoot.SetActive(true);

            if (m_ActivePromptState != ApproachPromptState.Locked)
            {
                m_ActivePromptState = ApproachPromptState.Locked;
                LadderLockedPromptShown?.Invoke();
            }
        }

        private void UpdatePromptLabel(string message, Color color)
        {
            if (m_ClimbPromptText != null)
            {
                m_ClimbPromptText.text = message;
                m_ClimbPromptText.color = color;
            }
        }

        private void ExitApproachContext()
        {
            m_IsInApproachZone = false;
            m_ActivePromptState = ApproachPromptState.None;
            ClearRungHighlight();
            ResetHandVisuals();
            SetHandClimbVisualState(false);
        }

        private void SetHandClimbVisualState(bool showHands)
        {
            if (showHands)
            {
                // Activate hands first and verify they are active before hiding controller meshes.
                if (m_LeftHandModel != null)
                    m_LeftHandModel.gameObject.SetActive(true);
                if (m_RightHandModel != null)
                    m_RightHandModel.gameObject.SetActive(true);

                EnableRenderers(m_LeftHandRenderers, true);
                EnableRenderers(m_RightHandRenderers, true);

                bool handsActive =
                    m_LeftHandModel != null && m_LeftHandModel.gameObject.activeInHierarchy &&
                    m_RightHandModel != null && m_RightHandModel.gameObject.activeInHierarchy;

                m_IsHandModeActive = handsActive;

                // Only hide visible controller renderers once hands are confirmed active; never disable controller input.
                if (handsActive)
                {
                    EnableRenderers(m_LeftControllerRenderers, false);
                    EnableRenderers(m_RightControllerRenderers, false);
                }

                if (m_ClimbPromptRoot != null)
                    m_ClimbPromptRoot.SetActive(true);
            }
            else
            {
                m_IsHandModeActive = false;

                EnableRenderers(m_LeftHandRenderers, false);
                EnableRenderers(m_RightHandRenderers, false);

                if (m_LeftHandModel != null)
                    m_LeftHandModel.gameObject.SetActive(false);
                if (m_RightHandModel != null)
                    m_RightHandModel.gameObject.SetActive(false);

                EnableRenderers(m_LeftControllerRenderers, true);
                EnableRenderers(m_RightControllerRenderers, true);

                if (m_ClimbPromptRoot != null)
                    m_ClimbPromptRoot.SetActive(false);
            }
        }

        private static void EnableRenderers(Renderer[] renderers, bool enabledState)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].enabled = enabledState;
            }
        }

        private bool IsPointerOrRayOverUI()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return true;

            for (int i = 0; i < m_NearFarInteractors.Length; i++)
            {
                NearFarInteractor nf = m_NearFarInteractors[i];
                if (nf != null && nf.isActiveAndEnabled && nf.TryGetCurrentUIRaycastResult(out _))
                    return true;
            }

            return false;
        }

        private void AdvanceOneRung()
        {
            if (!m_IsClimbing)
            {
                m_IsClimbing = true;
                m_CurrentRungIndex = 0;
                SetHandClimbVisualState(true);
                DisableLocomotionForClimb();
            }
            else if (m_CurrentRungIndex < m_Rungs.Count - 1)
            {
                m_CurrentRungIndex++;
            }

            int clampedIndex = Mathf.Clamp(m_CurrentRungIndex, 0, m_Rungs.Count - 1);
            Vector3 rungPos = m_Rungs[clampedIndex].position;
            Vector3 headOffsetXZ = GetPlayerWorldXZOffsetFromRig();

            m_MoveStartPos = m_XROrigin.position;
            m_MoveEndPos = new Vector3(
                m_LadderCenter.x - headOffsetXZ.x,
                rungPos.y,
                (m_LadderCenter.z - m_StandOffsetFromLadder) - headOffsetXZ.z);
            m_MoveMidPos = (m_MoveStartPos + m_MoveEndPos) * 0.5f;
            m_MoveElapsed = 0f;
            m_MoveDuration = Mathf.Max(0.05f, m_RungStepDuration);
            m_IsMovingStep = true;

            TriggerAlternatingHandAnimation();

            if (clampedIndex < m_Rungs.Count - 1)
                HighlightRung(clampedIndex + 1);
            else
                ClearRungHighlight();
        }

        private void UpdateClimbMotion()
        {
            if (!m_IsMovingStep)
                return;

            m_MoveElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(m_MoveElapsed / m_MoveDuration);
            float smoothT = t * t * (3f - 2f * t);

            if (m_IsExitingToPlatform)
            {
                float oneMinusT = 1f - smoothT;
                m_XROrigin.position =
                    (oneMinusT * oneMinusT * m_MoveStartPos) +
                    (2f * oneMinusT * smoothT * m_MoveMidPos) +
                    (smoothT * smoothT * m_MoveEndPos);
            }
            else
            {
                m_XROrigin.position = Vector3.Lerp(m_MoveStartPos, m_MoveEndPos, smoothT);
            }

            if (t < 1f)
                return;

            m_XROrigin.position = m_MoveEndPos;
            m_IsMovingStep = false;

            if (m_IsExitingToPlatform)
                FinishPlatformExit();
            else if (m_CurrentRungIndex >= m_Rungs.Count - 1)
                BeginPlatformExit();
        }

        private void BeginPlatformExit()
        {
            m_IsExitingToPlatform = true;
            ClearRungHighlight();

            Vector3 anchorPos = m_TopPlatformAnchor != null
                ? m_TopPlatformAnchor.position
                : new Vector3(m_LadderCenter.x, 10.04f, m_LadderCenter.z + 0.57f);
            Vector3 headOffsetXZ = GetPlayerWorldXZOffsetFromRig();

            m_MoveStartPos = m_XROrigin.position;
            m_MoveEndPos = new Vector3(
                anchorPos.x - headOffsetXZ.x,
                anchorPos.y + 0.02f,
                anchorPos.z - headOffsetXZ.z);
            float clearanceY = Mathf.Max(m_MoveStartPos.y, anchorPos.y + 0.25f);
            m_MoveMidPos = new Vector3(
                (m_MoveStartPos.x + m_MoveEndPos.x) * 0.5f,
                clearanceY,
                (m_MoveStartPos.z + m_MoveEndPos.z) * 0.5f);
            m_MoveElapsed = 0f;
            m_MoveDuration = Mathf.Max(0.15f, m_PlatformExitDuration);
            m_IsMovingStep = true;
        }

        private void FinishPlatformExit()
        {
            m_IsExitingToPlatform = false;
            m_IsClimbing = false;
            m_IsInApproachZone = false;
            m_ActivePromptState = ApproachPromptState.None;
            m_CurrentRungIndex = -1;
            ClearRungHighlight();
            ResetHandVisuals();
            SetHandClimbVisualState(false);
            RestoreLocomotion();
            ReachedTopPlatform?.Invoke();
        }

        private void TriggerAlternatingHandAnimation()
        {
            m_ActiveHandIsLeft = m_UseLeftHandNext;
            m_UseLeftHandNext = !m_UseLeftHandNext;
            m_HandAnimDuration = Mathf.Max(0.18f, m_RungStepDuration * 1.25f);
            m_HandAnimTimer = m_HandAnimDuration;
        }

        private void UpdateHandAnimation()
        {
            if (m_HandAnimTimer <= 0f)
                return;

            m_HandAnimTimer = Mathf.Max(0f, m_HandAnimTimer - Time.deltaTime);
            float progress = 1f - (m_HandAnimTimer / m_HandAnimDuration);

            float reach = Mathf.Sin(progress * Mathf.PI);
            float pull = Mathf.Sin(progress * Mathf.PI * 2f) * 0.05f;
            Vector3 activeOffset = new Vector3(0f, 0.16f * reach - pull, 0.16f * reach);
            Quaternion activeRotOffset = Quaternion.Euler(-24f * reach, 0f, 0f);

            Vector3 restingOffset = new Vector3(0f, -0.06f * reach, 0.02f * reach);
            Quaternion restingRotOffset = Quaternion.Euler(10f * reach, 0f, 0f);

            if (m_LeftHandModel != null)
            {
                bool leftActive = m_ActiveHandIsLeft;
                m_LeftHandModel.localPosition = m_LeftHandInitialLocalPos + (leftActive ? activeOffset : restingOffset);
                m_LeftHandModel.localRotation = m_LeftHandInitialLocalRot * (leftActive ? activeRotOffset : restingRotOffset);
            }

            if (m_RightHandModel != null)
            {
                bool rightActive = !m_ActiveHandIsLeft;
                m_RightHandModel.localPosition = m_RightHandInitialLocalPos + (rightActive ? activeOffset : restingOffset);
                m_RightHandModel.localRotation = m_RightHandInitialLocalRot * (rightActive ? activeRotOffset : restingRotOffset);
            }

            if (m_HandAnimTimer <= 0f)
                ResetHandVisuals();
        }

        private void ResetHandVisuals()
        {
            if (!m_HasCachedHandPoses)
                return;

            m_HandAnimTimer = 0f;

            if (m_LeftHandModel != null)
            {
                m_LeftHandModel.localPosition = m_LeftHandInitialLocalPos;
                m_LeftHandModel.localRotation = m_LeftHandInitialLocalRot;
            }

            if (m_RightHandModel != null)
            {
                m_RightHandModel.localPosition = m_RightHandInitialLocalPos;
                m_RightHandModel.localRotation = m_RightHandInitialLocalRot;
            }
        }

        private void HighlightRung(int rungIndex)
        {
            if (rungIndex < 0 || rungIndex >= m_Rungs.Count || m_HighlightMaterial == null)
                return;

            Renderer targetRenderer = m_Rungs[rungIndex].GetComponent<Renderer>();
            if (targetRenderer == null || targetRenderer == m_HighlightedRenderer)
                return;

            ClearRungHighlight();
            m_HighlightedRenderer = targetRenderer;
            m_HighlightedRenderer.sharedMaterial = m_HighlightMaterial;
        }

        private void ClearRungHighlight()
        {
            if (m_HighlightedRenderer != null && m_OriginalRungMaterial != null)
                m_HighlightedRenderer.sharedMaterial = m_OriginalRungMaterial;

            m_HighlightedRenderer = null;
        }

        private void DisableLocomotionForClimb()
        {
            if (m_HasDisabledLocomotion)
                return;

            m_HasDisabledLocomotion = true;

            if (m_GravityProvider != null)
            {
                m_SavedGravityEnabled = m_GravityProvider.enabled;
                m_GravityProvider.enabled = false;
            }

            if (m_MoveProvider != null)
            {
                m_SavedMoveEnabled = m_MoveProvider.enabled;
                m_MoveProvider.enabled = false;
            }

            if (m_CharacterController != null)
            {
                m_SavedCharacterControllerEnabled = m_CharacterController.enabled;
                m_CharacterController.enabled = false;
            }
        }

        private void RestoreLocomotion()
        {
            if (!m_HasDisabledLocomotion)
                return;

            m_HasDisabledLocomotion = false;

            if (m_CharacterController != null)
                m_CharacterController.enabled = m_SavedCharacterControllerEnabled;

            if (m_MoveProvider != null)
                m_MoveProvider.enabled = m_SavedMoveEnabled;

            if (m_GravityProvider != null)
                m_GravityProvider.enabled = m_SavedGravityEnabled;
        }
    }
}
