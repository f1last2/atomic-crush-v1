using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AtomicCrush
{
    /// <summary>Un élément chimique : symbole, nom et couleur dans le jeu.</summary>
    public class Element
    {
        public readonly string Symbol, Name;
        public readonly Color Color, LabelColor;

        Element(string symbol, string name, Color color, bool darkLabel = false)
        {
            Symbol = symbol;
            Name = name;
            Color = color;
            LabelColor = darkLabel ? new Color(0.08f, 0.1f, 0.16f) : Color.white;
        }

        public static readonly Element H = new Element("H", "hydrogène", new Color(0.95f, 0.95f, 0.97f), true);
        public static readonly Element O = new Element("O", "oxygène", new Color(0.88f, 0.13f, 0.12f));
        public static readonly Element C = new Element("C", "carbone", new Color(0.16f, 0.16f, 0.19f));
        public static readonly Element Ca = new Element("Ca", "calcium", new Color(0.58f, 0.60f, 0.63f), true);
        public static readonly Element S = new Element("S", "soufre", new Color(0.98f, 0.85f, 0.15f), true);
        public static readonly Element Na = new Element("Na", "sodium", new Color(0.55f, 0.36f, 0.85f));
        public static readonly Element Cl = new Element("Cl", "chlore", new Color(0.25f, 0.70f, 0.30f));
        public static readonly Element Fe = new Element("Fe", "fer", new Color(0.87f, 0.45f, 0.18f));

        public static readonly Element[] All = { H, O, C, Ca, S, Na, Cl, Fe };
    }

    /// <summary>Une formule de l'équation, avec le nombre attendu devant elle.</summary>
    public class Term
    {
        public readonly int Answer, Start;
        public readonly bool IsProduct, IsMissing;
        public readonly List<KeyValuePair<Element, int>> Atoms = new List<KeyValuePair<Element, int>>();

        public Term(int answer, int start, bool isProduct, bool isMissing, params object[] atoms)
        {
            Answer = answer;
            Start = start;
            IsProduct = isProduct;
            IsMissing = isMissing;
            for (int i = 0; i < atoms.Length; i += 2)
                Atoms.Add(new KeyValuePair<Element, int>((Element)atoms[i], (int)atoms[i + 1]));
        }

        /// <summary>Formule avec les petits chiffres en indice.</summary>
        public string Formula
        {
            get
            {
                var text = new StringBuilder();
                foreach (var atom in Atoms)
                {
                    text.Append(atom.Key.Symbol);
                    if (atom.Value > 1) text.Append("<sub>").Append(atom.Value).Append("</sub>");
                }
                return text.ToString();
            }
        }

        public int Count(Element element)
        {
            int total = 0;
            foreach (var atom in Atoms) if (atom.Key == element) total += atom.Value;
            return total;
        }
    }

    /// <summary>Une réaction : équation, temps de collecte et explication de la vie courante.</summary>
    public class Reaction
    {
        public string Title, Lesson, Fact;
        public int Time;
        public Color Effect;
        public Term[] Terms;

        public Term Missing => System.Array.Find(Terms, term => term.IsMissing);

        public List<Element> Elements
        {
            get
            {
                var list = new List<Element>();
                foreach (var term in Terms)
                    foreach (var atom in term.Atoms)
                        if (!list.Contains(atom.Key)) list.Add(atom.Key);
                return list;
            }
        }

        /// <summary>Nombre d'atomes d'un élément d'un côté de la flèche, pour les nombres choisis.</summary>
        public int Count(Element element, bool products, int[] numbers)
        {
            int total = 0;
            for (int i = 0; i < Terms.Length; i++)
                if (Terms[i].IsProduct == products) total += Terms[i].Count(element) * numbers[i];
            return total;
        }

        public bool IsBalanced(int[] numbers)
        {
            foreach (var element in Elements)
                if (Count(element, false, numbers) != Count(element, true, numbers)) return false;
            return true;
        }

        /// <summary>Vrai si les nombres sont les plus petits possibles (2, 4, 2, 4 peut se simplifier).</summary>
        public bool IsSimplest(int[] numbers)
        {
            for (int i = 0; i < Terms.Length; i++) if (numbers[i] != Terms[i].Answer) return false;
            return true;
        }

        public string Equation(int[] numbers, bool hideMissing)
        {
            var text = new StringBuilder();
            for (int i = 0; i < Terms.Length; i++)
            {
                if (i > 0) text.Append(Terms[i].IsProduct && !Terms[i - 1].IsProduct ? "  →  " : "  +  ");
                if (numbers[i] > 1) text.Append(numbers[i]).Append(' ');
                text.Append(hideMissing && Terms[i].IsMissing ? "<color=#FFD54A>[ " + Terms[i].Formula + " ]</color>" : Terms[i].Formula);
            }
            return text.ToString();
        }
    }

    /// <summary>Les cinq réactions, de la plus simple à la plus difficile.</summary>
    public static class Reactions
    {
        static readonly Dictionary<string, Reaction> s_ByScene = new Dictionary<string, Reaction>
        {
            ["Level1"] = new Reaction
            {
                Title = "Du calcaire à la chaux",
                Lesson = "Une réaction ne crée et ne détruit aucun atome : il en faut autant à gauche qu'à droite.",
                Fact = "Chauffé vers 900 °C, le calcaire donne de la chaux vive, CaO. On l'utilise depuis l'Antiquité pour faire du mortier, et aujourd'hui du ciment.",
                Time = 60, Effect = new Color(0.95f, 0.93f, 0.85f),
                Terms = new[]
                {
                    new Term(1, 2, false, false, Element.Ca, 1, Element.C, 1, Element.O, 3),
                    new Term(1, 1, true, true, Element.Ca, 1, Element.O, 1),
                    new Term(1, 1, true, false, Element.C, 1, Element.O, 2),
                },
            },
            ["Level5"] = new Reaction
            {
                Title = "La flamme bleue du soufre",
                Lesson = "Le petit 2 de O<sub>2</sub> compte les atomes dans la molécule. Le grand nombre devant compte les molécules.",
                Fact = "Le soufre brûle avec une flamme bleue. Le SO<sub>2</sub> formé est un gaz irritant, rejeté par les volcans. Sous le nom E220, il sert aussi à conserver les fruits secs.",
                Time = 60, Effect = new Color(0.35f, 0.55f, 1f),
                Terms = new[]
                {
                    new Term(1, 2, false, false, Element.S, 1),
                    new Term(1, 1, false, false, Element.O, 2),
                    new Term(1, 1, true, true, Element.S, 1, Element.O, 2),
                },
            },
            ["Level4"] = new Reaction
            {
                Title = "Fabriquer du sel de table",
                Lesson = "Compte l'hydrogène dans toutes les formules d'un même côté, puis additionne.",
                Fact = "Un acide et une base, tous deux corrosifs, se neutralisent et donnent... de l'eau salée ! Ne le fais jamais chez toi : le mélange chauffe et peut brûler.",
                Time = 60, Effect = new Color(0.9f, 0.95f, 1f),
                Terms = new[]
                {
                    new Term(1, 1, false, false, Element.H, 1, Element.Cl, 1),
                    new Term(1, 2, false, false, Element.Na, 1, Element.O, 1, Element.H, 1),
                    new Term(1, 1, true, true, Element.Na, 1, Element.Cl, 1),
                    new Term(1, 1, true, false, Element.H, 2, Element.O, 1),
                },
            },
            ["Level2"] = new Reaction
            {
                Title = "La flamme du gaz de cuisine",
                Lesson = "Astuce : équilibre d'abord le carbone, puis l'hydrogène, et garde l'oxygène pour la fin.",
                Fact = "Le gaz de ville est surtout du méthane, CH<sub>4</sub>. En brûlant, il chauffe ta casserole et rejette du CO<sub>2</sub>, un gaz à effet de serre.",
                Time = 60, Effect = new Color(0.4f, 0.65f, 1f),
                Terms = new[]
                {
                    new Term(1, 1, false, false, Element.C, 1, Element.H, 4),
                    new Term(2, 1, false, false, Element.O, 2),
                    new Term(1, 1, true, true, Element.C, 1, Element.O, 2),
                    new Term(2, 1, true, false, Element.H, 2, Element.O, 1),
                },
            },
            ["Level3"] = new Reaction
            {
                Title = "Pourquoi le fer rouille",
                Lesson = "Astuce : cherche un nombre d'oxygènes qui se divise par 2 et par 3.",
                Fact = "Avec l'air et l'humidité, le fer rouille lentement : un vélo laissé sous la pluie devient orange. Cette équation est simplifiée, car la vraie rouille contient aussi de l'eau.",
                Time = 90, Effect = new Color(0.9f, 0.45f, 0.15f),
                Terms = new[]
                {
                    new Term(4, 1, false, false, Element.Fe, 1),
                    new Term(3, 1, false, false, Element.O, 2),
                    new Term(2, 1, true, true, Element.Fe, 2, Element.O, 3),
                },
            },
        };

        /// <summary>Ordre de jeu des scènes, du plus facile au plus difficile.</summary>
        public static readonly string[] SceneOrder = { "Level1", "Level5", "Level4", "Level2", "Level3" };

        public static Reaction ForScene(string scene) => s_ByScene.TryGetValue(scene, out var reaction) ? reaction : null;
    }
}
