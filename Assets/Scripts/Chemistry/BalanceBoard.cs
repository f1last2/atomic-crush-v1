using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AtomicCrush
{
    /// <summary>
    /// Étape 1 : équilibrer l'équation. Stick gauche/droite = choisir une molécule, haut/bas = changer son nombre.
    /// On peut aussi toucher directement les boutons + et -.
    /// </summary>
    public class BalanceBoard : MonoBehaviour
    {
        const int MaxNumber = 9;
        const float Threshold = 0.55f, FirstRepeat = 0.45f, NextRepeat = 0.22f;

        class CardView { public Image Frame; public TextMeshProUGUI Number; }
        class CounterView { public Element Element; public Image Frame; public TextMeshProUGUI Text; }

        Reaction m_Reaction;
        Joystick m_Joystick;
        int[] m_Numbers;
        int m_Selected;
        bool m_Done;
        Vector2Int m_LastDirection;
        float m_NextMove;
        RectTransform m_Beam;
        Button m_HintButton;
        readonly List<CardView> m_Cards = new List<CardView>();
        readonly List<CounterView> m_Counters = new List<CounterView>();

        public event Action Solved;
        public event Action Moved;
        public event Action<string, bool> Said; // phrase du professeur, content ou non

        public void Build(Reaction reaction, Joystick joystick, int level)
        {
            m_Reaction = reaction;
            m_Joystick = joystick;
            m_Numbers = Array.ConvertAll(reaction.Terms, term => term.Start);
            var center = Vector2.one * 0.5f;

            var background = Ui.Stretch(transform, "Fond").gameObject.AddComponent<Image>();
            background.rectTransform.sizeDelta = new Vector2(1200f, 600f); // déborde de la zone sûre
            background.color = new Color(0.03f, 0.05f, 0.14f, 0.78f);
            background.raycastTarget = false; // le stick doit rester utilisable dessous

            var title = Ui.Label(transform, $"Niveau {level}  -  {reaction.Title}", 54f, new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(1500f, 70f));
            title.fontStyle = FontStyles.Bold;
            title.color = Ui.Accent;
            Ui.Label(transform, "Étape 1 sur 2 : équilibre l'équation", 36f, new Vector2(0.5f, 1f), new Vector2(0f, -98f), new Vector2(1500f, 50f));

            BuildCards(center);
            BuildBeam(center);
            BuildCounters(center);

            Ui.Label(transform, "Stick  gauche / droite : choisir\nStick  haut / bas : changer le nombre", 30f, Vector2.zero, new Vector2(50f, 40f), new Vector2(620f, 90f), TextAlignmentOptions.Left);
            m_HintButton = Ui.Button(transform, "Indice", 38f, Ui.Card, new Vector2(0.5f, 0f), new Vector2(0f, 45f), new Vector2(240f, 90f), ShowHint);
            Refresh();
        }

        void BuildCards(Vector2 center)
        {
            const float cardWidth = 270f, gap = 90f;
            int count = m_Reaction.Terms.Length;
            float x = -(count * cardWidth + (count - 1) * gap) / 2f + cardWidth / 2f;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                var term = m_Reaction.Terms[i];
                if (i > 0)
                {
                    string sign = term.IsProduct && !m_Reaction.Terms[i - 1].IsProduct ? "→" : "+";
                    Ui.Label(transform, sign, 70f, center, new Vector2(x - (cardWidth + gap) / 2f, 160f), new Vector2(gap, 90f));
                }
                var frame = Ui.Box(transform, "Carte " + term.Formula, Ui.Card, center, new Vector2(x, 160f), new Vector2(cardWidth, 390f));
                var inside = Ui.Box(frame.transform, "Fond", Ui.Card, center, Vector2.zero, new Vector2(cardWidth - 12f, 378f));
                Ui.Button(inside.transform, "+", 60f, new Color(1f, 1f, 1f, 0.14f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(210f, 78f), () => Change(index, 1));
                var number = Ui.Label(inside.transform, "", 92f, center, new Vector2(0f, 48f), new Vector2(200f, 100f));
                number.fontStyle = FontStyles.Bold;
                number.color = Ui.Accent;
                Ui.Label(inside.transform, term.Formula, 64f, center, new Vector2(0f, -42f), new Vector2(cardWidth, 90f));
                Ui.Button(inside.transform, "-", 60f, new Color(1f, 1f, 1f, 0.14f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(210f, 78f), () => Change(index, -1));
                m_Cards.Add(new CardView { Frame = frame, Number = number });
                x += cardWidth + gap;
            }
        }

        void BuildBeam(Vector2 center)
        {
            Ui.Box(transform, "Pied", Color.white, center, new Vector2(0f, -122f), new Vector2(14f, 46f));
            m_Beam = Ui.Box(transform, "Balance", Color.white, center, new Vector2(0f, -100f), new Vector2(560f, 12f)).rectTransform;
            foreach (float x in new[] { -250f, 250f })
                Ui.Box(m_Beam, "Plateau", Ui.Accent, center, new Vector2(x, 20f), new Vector2(110f, 26f));
        }

        void BuildCounters(Vector2 center)
        {
            var elements = m_Reaction.Elements;
            const float width = 290f, gap = 24f;
            float x = -(elements.Count * width + (elements.Count - 1) * gap) / 2f + width / 2f;
            foreach (var element in elements)
            {
                var frame = Ui.Box(transform, "Compteur " + element.Symbol, Ui.Bad, center, new Vector2(x, -215f), new Vector2(width, 92f));
                Ui.Atom(frame.transform, element, new Vector2(0f, 0.5f), new Vector2(10f, 0f), 72f);
                var text = Ui.Label(frame.transform, "", 46f, new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(190f, 70f));
                text.fontStyle = FontStyles.Bold;
                m_Counters.Add(new CounterView { Element = element, Frame = frame, Text = text });
                x += width + gap;
            }
        }

        void Update()
        {
            UpdateBeam();
            if (m_Done) return;

            var stick = new Vector2(m_Joystick.Horizontal + Input.GetAxisRaw("Horizontal"), m_Joystick.Vertical + Input.GetAxisRaw("Vertical"));
            var direction = Vector2Int.zero;
            if (Mathf.Abs(stick.x) > Mathf.Abs(stick.y)) { if (Mathf.Abs(stick.x) > Threshold) direction.x = (int)Mathf.Sign(stick.x); }
            else if (Mathf.Abs(stick.y) > Threshold) direction.y = (int)Mathf.Sign(stick.y);

            bool isNew = direction != m_LastDirection;
            m_LastDirection = direction;
            if (direction == Vector2Int.zero || !isNew && Time.time < m_NextMove) return;
            m_NextMove = Time.time + (isNew ? FirstRepeat : NextRepeat);

            if (direction.x != 0)
            {
                m_Selected = Mathf.Clamp(m_Selected + direction.x, 0, m_Cards.Count - 1);
                Moved?.Invoke();
                Refresh();
            }
            else Change(m_Selected, direction.y);
        }

        void Change(int index, int step)
        {
            if (m_Done) return;
            m_Selected = index;
            m_Numbers[index] = Mathf.Clamp(m_Numbers[index] + step, 1, MaxNumber);
            Moved?.Invoke();
            Refresh();

            if (!m_Reaction.IsBalanced(m_Numbers)) return;
            if (!m_Reaction.IsSimplest(m_Numbers))
            {
                Said?.Invoke("C'est équilibré ! Mais essaie avec des nombres plus petits.", true);
                return;
            }
            m_Done = true;
            m_HintButton.gameObject.SetActive(false);
            Solved?.Invoke();
        }

        void ShowHint()
        {
            foreach (var element in m_Reaction.Elements)
            {
                int left = m_Reaction.Count(element, false, m_Numbers), right = m_Reaction.Count(element, true, m_Numbers);
                if (left == right) continue;
                string side = left < right ? "à gauche" : "à droite";
                Said?.Invoke($"Regarde {element.Symbol} : {left} à gauche, {right} à droite. Il en manque {side}.", true);
                return;
            }
        }

        void Refresh()
        {
            for (int i = 0; i < m_Cards.Count; i++)
            {
                m_Cards[i].Number.text = m_Numbers[i].ToString();
                m_Cards[i].Frame.color = i == m_Selected ? Ui.Accent : new Color(1f, 1f, 1f, 0.12f);
            }
            foreach (var counter in m_Counters)
            {
                int left = m_Reaction.Count(counter.Element, false, m_Numbers), right = m_Reaction.Count(counter.Element, true, m_Numbers);
                counter.Text.text = left == right ? $"{left} = {right}" : $"{left} / {right}";
                counter.Frame.color = left == right ? Ui.Good : Ui.Bad;
            }
        }

        void UpdateBeam()
        {
            int difference = 0;
            foreach (var element in m_Reaction.Elements)
                difference += m_Reaction.Count(element, false, m_Numbers) - m_Reaction.Count(element, true, m_Numbers);
            bool balanced = m_Reaction.IsBalanced(m_Numbers);
            // Même nombre total mais mauvais éléments : on garde une petite inclinaison pour ne pas tromper.
            float angle = balanced ? 0f : difference == 0 ? 2f : Mathf.Clamp(difference * 2.5f, -10f, 10f);
            m_Beam.localRotation = Quaternion.Lerp(m_Beam.localRotation, Quaternion.Euler(0f, 0f, angle), Time.deltaTime * 8f);
        }
    }
}
