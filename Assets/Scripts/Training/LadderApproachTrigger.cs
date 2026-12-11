using UnityEngine;

namespace TowerClimberSafetyVR.Training
{
    /// <summary>
    /// Dedicated trigger collider helper that detects when the XR Origin enters or exits
    /// the ladder approach zone and notifies <see cref="ClickLadderClimber"/>.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class LadderApproachTrigger : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Reference to ClickLadderClimber on VerticalLadder. Auto-resolved from parent if unset.")]
        private ClickLadderClimber m_Climber;

        [SerializeField]
        [Tooltip("XR Origin transform to detect. Auto-resolved if unset.")]
        private Transform m_XROrigin;

        private Collider m_TriggerCollider;

        private void Awake()
        {
            m_TriggerCollider = GetComponent<Collider>();
            if (m_TriggerCollider != null)
                m_TriggerCollider.isTrigger = true;

            if (m_Climber == null)
                m_Climber = GetComponentInParent<ClickLadderClimber>();

            if (m_XROrigin == null)
            {
                GameObject rigGo = GameObject.Find("XR Origin (XR Rig)");
                if (rigGo != null)
                    m_XROrigin = rigGo.transform;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (m_Climber == null || !IsPlayerCollider(other))
                return;

            Vector3 camPos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            Vector3 rigPos = m_XROrigin != null ? m_XROrigin.position : Vector3.zero;
            Debug.Log(
                $"[LadderApproachTrigger] OnTriggerEnter: XR Origin='{other.name}', " +
                $"rigPos={rigPos:F2}, camPos={camPos:F2}, colliderCenter={other.bounds.center:F2}");

            m_Climber.NotifyApproachTriggerEntered();
        }

        private void OnTriggerExit(Collider other)
        {
            if (m_Climber == null || !IsPlayerCollider(other))
                return;

            Vector3 camPos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            Vector3 rigPos = m_XROrigin != null ? m_XROrigin.position : Vector3.zero;
            Debug.Log(
                $"[LadderApproachTrigger] OnTriggerExit: XR Origin='{other.name}', " +
                $"rigPos={rigPos:F2}, camPos={camPos:F2}, colliderCenter={other.bounds.center:F2}");

            m_Climber.NotifyApproachTriggerExited();
        }

        private bool IsPlayerCollider(Collider other)
        {
            if (other == null || m_XROrigin == null)
                return false;

            return other.transform == m_XROrigin || other.transform.IsChildOf(m_XROrigin);
        }
    }
}
