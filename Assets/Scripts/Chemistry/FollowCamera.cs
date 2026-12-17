using UnityEngine;

namespace AtomicCrush
{
    /// <summary>Suit Aj sans tourner avec lui : pousser le stick vers le haut avance toujours vers le fond.</summary>
    public class FollowCamera : MonoBehaviour
    {
        const float CorridorEnd = 25f, CorridorHalfWidth = 5.2f;

        Transform m_Target;
        float m_Distance = 8.5f;

        public bool CloseUp { get; set; }

        public void Follow(Transform target)
        {
            m_Target = target;
            transform.SetParent(null, true);
            Move(1f);
        }

        void LateUpdate()
        {
            if (m_Target != null) Move(1f - Mathf.Exp(-6f * Time.deltaTime));
        }

        void Move(float amount)
        {
            m_Distance = Mathf.Lerp(m_Distance, CloseUp ? 6.5f : 8.5f, amount);
            Vector3 target = m_Target.position;
            float z = target.z - m_Distance;
            float limit = z < CorridorEnd + 1f ? CorridorHalfWidth : 20f; // ne pas entrer dans les murs du couloir
            var position = new Vector3(Mathf.Clamp(target.x * 0.75f, -limit, limit), target.y + (CloseUp ? 3.4f : 5.2f), z);
            var look = target + new Vector3(0f, CloseUp ? 2.5f : 1.2f, CloseUp ? 0f : 2.5f);

            transform.position = Vector3.Lerp(transform.position, position, amount);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look - transform.position), amount);
        }
    }
}
