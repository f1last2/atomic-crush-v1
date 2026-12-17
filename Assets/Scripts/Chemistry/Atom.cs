using TMPro;
using UnityEngine;

namespace AtomicCrush
{
    /// <summary>Un atome qui tombe et rebondit dans la salle, puis tourne autour d'Aj une fois attrapé.</summary>
    public class Atom : MonoBehaviour
    {
        const float Diameter = 1.35f, MaxSpeed = 7f;
        static readonly Vector3 ZoneMin = new Vector3(-8f, 0f, 27.5f), ZoneMax = new Vector3(8f, 0f, 39.5f);

        Rigidbody m_Body;
        TextMeshPro m_Label;
        Transform m_Camera;
        Transform m_Center;
        int m_Slot;
        float m_Scale = Diameter;

        public Element Element { get; private set; }
        public bool IsTarget { get; set; }
        public bool IsFree { get; private set; } = true;

        public static Vector3 RandomPosition() =>
            new Vector3(Random.Range(ZoneMin.x, ZoneMax.x), Random.Range(3f, 13f), Random.Range(ZoneMin.z, ZoneMax.z));

        public void Setup(Element element, Transform camera)
        {
            Element = element;
            m_Camera = camera;
            name = "Atome " + element.Symbol;
            transform.localScale = Vector3.one * Diameter;
            GetComponent<Renderer>().material.color = element.Color;
            m_Body = GetComponent<Rigidbody>();
            m_Body.linearVelocity = new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));

            m_Label = new GameObject("Symbole").AddComponent<TextMeshPro>();
            m_Label.transform.SetParent(transform, false);
            m_Label.rectTransform.sizeDelta = new Vector2(2f, 1f);
            m_Label.text = element.Symbol;
            m_Label.fontSize = 7f;
            m_Label.fontStyle = FontStyles.Bold;
            m_Label.alignment = TextAlignmentOptions.Center;
            m_Label.color = element.LabelColor;
        }

        /// <summary>Attache l'atome à Aj.</summary>
        public void Catch(Transform center, int slot)
        {
            IsFree = IsTarget = false;
            m_Center = center;
            m_Slot = slot;
            m_Body.isKinematic = true;
            GetComponent<Collider>().enabled = false;
        }

        /// <summary>Repousse un atome dont on n'a pas besoin.</summary>
        public void Bounce(Vector3 from)
        {
            Vector3 away = transform.position - from;
            away.y = 0f;
            m_Body.linearVelocity = away.normalized * 6f + Vector3.up * 5f;
        }

        /// <summary>Place l'atome dans la molécule finale.</summary>
        public void PlaceIn(Transform molecule, Vector3 localPosition)
        {
            m_Center = null;
            transform.SetParent(molecule, true);
            StartCoroutine(MoveTo(localPosition));
        }

        System.Collections.IEnumerator MoveTo(Vector3 target)
        {
            Vector3 start = transform.localPosition;
            float startScale = m_Scale;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
            {
                float eased = t * t * (3f - 2f * t);
                transform.localPosition = Vector3.Lerp(start, target, eased);
                m_Scale = Mathf.Lerp(startScale, 0.85f, eased);
                yield return null;
            }
            transform.localPosition = target;
        }

        void FixedUpdate()
        {
            if (!IsFree) return;
            // Les atomes restent dans la zone de jeu, sans mur invisible.
            Vector3 p = transform.position, push = Vector3.zero;
            if (p.x < ZoneMin.x) push.x = 1f; else if (p.x > ZoneMax.x) push.x = -1f;
            if (p.z < ZoneMin.z) push.z = 1f; else if (p.z > ZoneMax.z) push.z = -1f;
            m_Body.AddForce(push * 14f, ForceMode.Acceleration);
            m_Body.linearVelocity = Vector3.ClampMagnitude(m_Body.linearVelocity, MaxSpeed);
        }

        void Update()
        {
            if (m_Center != null)
            {
                float angle = Time.time * 1.6f + m_Slot * 2f * Mathf.PI / 10f;
                var orbit = new Vector3(Mathf.Cos(angle) * 1.25f, 2.1f + 0.15f * Mathf.Sin(angle * 2f), Mathf.Sin(angle) * 1.25f);
                transform.position = Vector3.Lerp(transform.position, m_Center.position + orbit, Time.deltaTime * 9f);
                m_Scale = Mathf.Lerp(m_Scale, 0.45f, Time.deltaTime * 6f);
            }
            float pulse = IsTarget ? 1.12f + 0.08f * Mathf.Sin(Time.time * 10f) : 1f;
            transform.localScale = Vector3.one * m_Scale * pulse;
        }

        void LateUpdate()
        {
            // Le symbole reste face au joueur, posé devant la boule.
            Vector3 toCamera = (m_Camera.position - transform.position).normalized;
            m_Label.transform.SetPositionAndRotation(transform.position + toCamera * transform.lossyScale.x * 0.53f, Quaternion.LookRotation(-toCamera, m_Camera.up));
        }
    }
}
