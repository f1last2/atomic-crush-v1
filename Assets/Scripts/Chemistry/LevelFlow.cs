using System.Collections;
using System.Collections.Generic;
using Game;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Characters.ThirdPerson;

namespace AtomicCrush
{
    /// <summary>Déroulement d'un niveau : équilibrer, collecter, assembler, puis expliquer.</summary>
    public class LevelFlow : MonoBehaviour
    {
        const float ReachDistance = 2.9f;
        const int AtomCount = 26, WrongAtomPenalty = 3, GemsPerAtom = 5;
        const int MaxCombo = 5;
        static readonly Vector3 StartPosition = new Vector3(0f, 0.2f, 17f);

        /// <summary>Niveau déjà équilibré : après un échec, on ne refait que la collecte.</summary>
        static string s_SolvedScene;

        enum Phase { Balance, Collect, Finished }

        class Need { public Element Element; public int Count, Collected; public TextMeshProUGUI Text; public Image Frame; }

        LevelController m_Controller;
        AppController m_App;
        Reaction m_Reaction;
        int[] m_Answers;
        Phase m_Phase = Phase.Balance;
        float m_TimeLeft;
        int m_Errors, m_Combo, m_Gems;

        Transform m_Player;
        ThirdPersonUserControl m_Control;
        FollowCamera m_Camera;
        GameObject m_AtomTemplate;
        Atom m_Target;
        readonly List<Atom> m_Atoms = new List<Atom>();
        readonly List<Atom> m_Caught = new List<Atom>();
        readonly List<Need> m_Needs = new List<Need>();

        Canvas m_Canvas;
        RectTransform m_Root, m_Hud;
        BalanceBoard m_Board;
        TextMeshProUGUI m_Timer, m_Speech, m_ComboText, m_CollectLabel, m_GemsText;
        Image m_CollectButton;
        RawImage m_Face;
        Texture m_Happy, m_Sad;
        GameObject m_SpeechBox;
        float m_FaceUntil;
        AudioSource m_Audio;

        public void Begin(LevelController controller, AppController app, Reaction reaction)
        {
            m_Controller = controller;
            m_App = app;
            m_Reaction = reaction;
            m_Answers = System.Array.ConvertAll(reaction.Terms, term => term.Answer);
            m_TimeLeft = reaction.Time;
            m_Audio = gameObject.AddComponent<AudioSource>();
            m_Happy = Resources.Load<Texture>("AtomicCrush/prof_content");
            m_Sad = Resources.Load<Texture>("AtomicCrush/prof_decu");

            PrepareScene();
            BuildCanvas();
            BuildProfessor();

            if (s_SolvedScene == SceneManager.GetActiveScene().name) StartCollecting();
            else
            {
                m_Board = Ui.Stretch(m_Root, "Étape 1").gameObject.AddComponent<BalanceBoard>();
                m_Board.transform.SetAsFirstSibling();
                m_Board.Build(reaction, m_Control.joystick, app.ACTUAL_LEVEL);
                m_Board.Said += Say;
                m_Board.Moved += () => Play("clic", 0.4f);
                m_Board.Solved += OnBalanced;
                Say(reaction.Lesson, true);
            }
        }

        // ---------- Préparation ----------

        void PrepareScene()
        {
            // Sol coloré, et murs sans ombre portée : les atomes restent lisibles partout.
            foreach (var surface in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (surface.name == "Floor") surface.material.color = new Color(0.17f, 0.27f, 0.45f);
                if (surface.name.EndsWith("Wall")) surface.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            var player = GameObject.FindWithTag("Player");
            m_Player = player.transform;
            m_Control = player.GetComponent<ThirdPersonUserControl>();
            m_Control.locked = true;
            player.GetComponent<Rigidbody>().position = StartPosition;
            m_Player.SetPositionAndRotation(StartPosition, Quaternion.identity);

            m_Camera = Camera.main.gameObject.AddComponent<FollowCamera>();
            m_Camera.Follow(m_Player);

            // L'équation est maintenant dans l'interface : les anciens panneaux cacheraient la vue.
            foreach (var board in new[] { "ReactDescription", "HideReacDescScreenBack", "ReacDescription" })
            {
                var old = GameObject.Find(board);
                if (old != null) old.SetActive(false);
            }

            // On garde une boule comme modèle, les autres sont remplacées par des atomes marqués de leur symbole.
            var molecules = GameObject.Find("Molecules");
            var template = molecules.GetComponentInChildren<Rigidbody>();
            m_AtomTemplate = Instantiate(template.gameObject);
            m_AtomTemplate.SetActive(false);
            molecules.SetActive(false);
        }

        void SpawnAtoms()
        {
            var elements = new List<Element>();
            foreach (var need in m_Needs)
                for (int i = 0; i < need.Count + Mathf.Max(2, need.Count / 2); i++) elements.Add(need.Element);
            var others = System.Array.FindAll(Element.All, element => !m_Needs.Exists(need => need.Element == element));
            while (elements.Count < AtomCount) elements.Add(others[Random.Range(0, others.Length)]);

            foreach (var element in elements)
            {
                var go = Instantiate(m_AtomTemplate, Atom.RandomPosition(), Quaternion.identity);
                go.SetActive(true);
                var atom = go.AddComponent<Atom>();
                atom.Setup(element, m_Camera.transform);
                m_Atoms.Add(atom);
            }
        }

        // ---------- Interface ----------

        void BuildCanvas()
        {
            m_Canvas = new GameObject("Interface du niveau", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            m_Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            m_Canvas.sortingOrder = 50;
            var scaler = m_Canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f; // en paysage, c'est la hauteur qui manque

            // Zone sûre : rien sous l'encoche de l'appareil photo.
            m_Root = Ui.Stretch(m_Canvas.transform, "Zone sûre");
            var safe = Screen.safeArea;
            m_Root.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            m_Root.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
        }

        void BuildProfessor()
        {
            var box = Ui.Box(m_Root, "Professeur", Ui.Panel, new Vector2(1f, 0f), new Vector2(-30f, 30f), new Vector2(660f, 170f));
            m_SpeechBox = box.gameObject;
            m_Face = Ui.Rect(box.transform, "Visage", new Vector2(0f, 0.5f), new Vector2(14f, 0f), Vector2.one * 142f).gameObject.AddComponent<RawImage>();
            m_Face.texture = m_Happy;
            m_Face.raycastTarget = false;
            m_Speech = Ui.Label(box.transform, "", 30f, new Vector2(1f, 0.5f), new Vector2(-18f, 0f), new Vector2(465f, 150f), TextAlignmentOptions.Left);
            m_Speech.enableAutoSizing = true;
            m_Speech.fontSizeMin = 22f;
            m_Speech.fontSizeMax = 32f;
        }

        void BuildHud()
        {
            m_Hud = Ui.Stretch(m_Root, "Étape 2");
            var top = new Vector2(0.5f, 1f);

            var equation = Ui.Box(m_Hud, "Équation", Ui.Panel, top, new Vector2(0f, -20f), new Vector2(900f, 88f));
            Ui.Label(equation.transform, m_Reaction.Equation(m_Answers, true), 46f, Vector2.one * 0.5f, Vector2.zero, new Vector2(880f, 80f));

            const float width = 220f, gap = 20f;
            float x = -(m_Needs.Count * width + (m_Needs.Count - 1) * gap) / 2f + width / 2f;
            foreach (var need in m_Needs)
            {
                need.Frame = Ui.Box(m_Hud, "Il faut " + need.Element.Symbol, Ui.Card, top, new Vector2(x, -120f), new Vector2(width, 88f));
                Ui.Atom(need.Frame.transform, need.Element, new Vector2(0f, 0.5f), new Vector2(9f, 0f), 70f);
                need.Text = Ui.Label(need.Frame.transform, $"0 / {need.Count}", 44f, new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(130f, 70f));
                need.Text.fontStyle = FontStyles.Bold;
                x += width + gap;
            }

            var clock = Ui.Box(m_Hud, "Temps", Ui.Panel, new Vector2(0f, 1f), new Vector2(30f, -20f), new Vector2(210f, 88f));
            m_Timer = Ui.Label(clock.transform, "", 52f, Vector2.one * 0.5f, Vector2.zero, new Vector2(200f, 80f));
            m_Timer.fontStyle = FontStyles.Bold;

            var status = Ui.Box(m_Hud, "Vies et gemmes", Ui.Panel, Vector2.one, new Vector2(-30f, -20f), new Vector2(330f, 88f));
            m_GemsText = Ui.Label(status.transform, "", 32f, Vector2.one * 0.5f, Vector2.zero, new Vector2(320f, 80f));
            RefreshGems();

            var button = Ui.Button(m_Hud, "", 46f, Ui.Card, new Vector2(1f, 0f), new Vector2(-60f, 230f), new Vector2(300f, 150f), () => { });
            // On réagit dès que le doigt touche le bouton : un atome en mouvement n'attend pas.
            var trigger = button.gameObject.AddComponent<EventTrigger>();
            var press = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            press.callback.AddListener(_ => Collect());
            trigger.triggers.Add(press);
            m_CollectButton = button.GetComponent<Image>();
            m_CollectLabel = button.GetComponentInChildren<TextMeshProUGUI>();

            m_ComboText = Ui.Label(m_Hud, "", 70f, Vector2.one * 0.5f, new Vector2(0f, 150f), new Vector2(900f, 100f));
            m_ComboText.fontStyle = FontStyles.Bold;
            m_ComboText.color = Ui.Accent;
        }

        void RefreshGems() => m_GemsText.text = $"Vies : {m_App.LIFES}\nGemmes : {m_App.GEMS + m_Gems}";

        void Say(string text, bool happy)
        {
            m_SpeechBox.SetActive(true);
            m_Speech.text = text;
            m_Face.texture = happy ? m_Happy : m_Sad;
            m_FaceUntil = Time.time + 2.5f;
            if (!happy) Play("erreur", 0.5f);
        }

        void Play(string clip, float volume)
        {
            var sound = Resources.Load<AudioClip>("AtomicCrush/" + clip);
            if (sound != null) m_Audio.PlayOneShot(sound, volume);
        }

        // ---------- Étape 1 vers étape 2 ----------

        void OnBalanced()
        {
            s_SolvedScene = SceneManager.GetActiveScene().name;
            Play("reussite", 0.8f);
            Say($"Équilibrée ! Maintenant, va construire {m_Reaction.Missing.Formula} avec les bons atomes.", true);
            Ui.Button(m_Board.transform, "C'est parti !", 46f, Ui.Good, new Vector2(0.5f, 0f), new Vector2(0f, 45f), new Vector2(380f, 110f), () =>
            {
                Destroy(m_Board.gameObject);
                StartCollecting();
            });
        }

        void StartCollecting()
        {
            var missing = m_Reaction.Missing;
            var wanted = new List<string>();
            foreach (var atom in missing.Atoms)
            {
                m_Needs.Add(new Need { Element = atom.Key, Count = atom.Value * missing.Answer });
                wanted.Add($"{atom.Value * missing.Answer} {atom.Key.Symbol}");
            }
            BuildHud();
            m_SpeechBox.transform.SetAsLastSibling();
            SpawnAtoms();
            m_Phase = Phase.Collect;
            m_Control.locked = false;
            m_Controller.PlayBackgroundMusic();
            Say($"Il te faut {string.Join(" et ", wanted)}. Approche-toi d'un atome, puis appuie sur le bouton.", true);
        }

        // ---------- Étape 2 ----------

        void Update()
        {
            if (m_FaceUntil > 0f && Time.time > m_FaceUntil)
            {
                m_FaceUntil = 0f;
                m_Face.texture = m_Happy;
            }
            if (m_Phase != Phase.Collect) return;

            m_TimeLeft -= Time.deltaTime;
            m_Timer.text = $"{Mathf.CeilToInt(Mathf.Max(0f, m_TimeLeft))} s";
            m_Timer.color = m_TimeLeft < 10f ? Ui.Bad : Color.white;
            if (m_TimeLeft <= 0f)
            {
                TimeOut();
                return;
            }

            FindTarget();
            if (Input.GetKeyDown(KeyCode.Space)) Collect();
        }

        void FindTarget()
        {
            Atom best = null;
            float bestDistance = ReachDistance;
            Vector3 chest = m_Player.position + Vector3.up * 1.2f;
            foreach (var atom in m_Atoms)
            {
                if (!atom.IsFree) continue;
                float distance = Vector3.Distance(chest, atom.transform.position);
                if (distance >= bestDistance) continue;
                best = atom;
                bestDistance = distance;
            }
            if (best == m_Target && m_CollectLabel.text.Length > 0) return;
            if (m_Target != null) m_Target.IsTarget = false;
            m_Target = best;
            if (best != null) best.IsTarget = true;
            m_CollectButton.color = best != null ? best.Element.Color : Ui.Card;
            m_CollectLabel.text = best != null ? "Prendre\n" + best.Element.Symbol : "Approche-toi";
            m_CollectLabel.fontSize = best != null ? 46f : 36f;
            m_CollectLabel.color = best != null ? best.Element.LabelColor : new Color(1f, 1f, 1f, 0.6f);
        }

        void Collect()
        {
            if (m_Phase != Phase.Collect || m_Target == null) return;
            var atom = m_Target;
            var need = m_Needs.Find(n => n.Element == atom.Element);
            if (need == null || need.Collected >= need.Count)
            {
                RefuseAtom(atom, need);
                return;
            }

            need.Collected++;
            m_Combo++;
            m_Gems += GemsPerAtom * Mathf.Min(m_Combo, MaxCombo);
            atom.Catch(m_Player, m_Caught.Count);
            m_Caught.Add(atom);
            m_Target = null;
            Play("prendre", 0.8f);
            Taptic.Light();
            RefreshGems();
            need.Text.text = $"{need.Collected} / {need.Count}";
            if (need.Collected == need.Count) need.Frame.color = Ui.Good;
            if (m_Combo > 1) StartCoroutine(ShowCombo());

            if (m_Needs.TrueForAll(n => n.Collected == n.Count)) StartCoroutine(Celebrate());
        }

#if UNITY_EDITOR
        /// <summary>Essais dans l'éditeur : règle l'équation, puis attrape un atome utile à chaque appel.</summary>
        public void TestStep()
        {
            if (m_Phase == Phase.Balance)
            {
                s_SolvedScene = SceneManager.GetActiveScene().name;
                Destroy(m_Board.gameObject);
                StartCollecting();
                return;
            }
            m_Target = m_Atoms.Find(a => a.IsFree && m_Needs.Exists(n => n.Element == a.Element && n.Collected < n.Count));
            Collect();
        }
#endif

        void RefuseAtom(Atom atom, Need need)
        {
            m_Errors++;
            m_Combo = 0;
            m_TimeLeft -= WrongAtomPenalty;
            atom.Bounce(m_Player.position);
            string formula = m_Reaction.Missing.Formula;
            Say(need == null
                ? $"Il n'y a pas de {atom.Element.Name} ({atom.Element.Symbol}) dans {formula}. -{WrongAtomPenalty} s !"
                : $"Tu as déjà assez de {atom.Element.Symbol}. -{WrongAtomPenalty} s !", false);
        }

        IEnumerator ShowCombo()
        {
            m_ComboText.text = $"Série x{m_Combo} !";
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                m_ComboText.transform.localScale = Vector3.one * (1f + 0.3f * Mathf.Max(0f, 0.3f - t) / 0.3f);
                yield return null;
            }
            m_ComboText.text = "";
        }

        void TimeOut()
        {
            m_Phase = Phase.Finished;
            m_Control.locked = true;
            m_Canvas.gameObject.SetActive(false);
            m_Controller.StopBackgroundMusic();
            m_Controller.LoseLife();
        }

        // ---------- Réussite ----------

        IEnumerator Celebrate()
        {
            m_Phase = Phase.Finished;
            m_Control.locked = true;
            m_CollectButton.gameObject.SetActive(false);
            m_Camera.CloseUp = true;
            m_Player.rotation = Quaternion.Euler(0f, 180f, 0f);
            foreach (var atom in m_Atoms) if (atom.IsFree) atom.gameObject.SetActive(false);
            Say("Regarde, les atomes s'assemblent !", true);
            yield return new WaitForSeconds(0.5f);

            var product = new GameObject("Produit").transform;
            product.position = m_Player.position + Vector3.up * 3.6f;
            AssembleProduct(product);
            yield return new WaitForSeconds(0.75f);
            Play("reussite", 1f);
            Burst(product.position);
            for (float t = 0f; t < 2.6f; t += Time.deltaTime)
            {
                product.Rotate(0f, 75f * Time.deltaTime, 0f);
                yield return null;
            }
            ShowResult();
        }

        /// <summary>Range les atomes en petits groupes : un groupe par formule (2 groupes pour 2 Fe2O3).</summary>
        void AssembleProduct(Transform product)
        {
            var missing = m_Reaction.Missing;
            var atoms = new List<Atom>(m_Caught);
            for (int unit = 0; unit < missing.Answer; unit++)
            {
                var center = new Vector3((unit - (missing.Answer - 1) / 2f) * 2.9f, 0f, 0f);
                int centers = missing.Atoms[0].Value, around = 0;
                foreach (var part in missing.Atoms)
                    for (int i = 0; i < part.Value; i++)
                    {
                        var atom = atoms.Find(a => a.Element == part.Key);
                        atoms.Remove(atom);
                        Vector3 offset;
                        if (part.Key == missing.Atoms[0].Key) offset = Vector3.right * (i - (centers - 1) / 2f) * 0.95f;
                        else
                        {
                            int total = part.Value;
                            float angle = total == 1 ? 0f : total == 2 ? i * Mathf.PI : Mathf.PI / 2f + around++ * 2f * Mathf.PI / total;
                            offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * (total == 3 ? 0.95f : 0.8f);
                            if (total == 3 && centers == 2) offset = new Vector3((i - 1) * 0.95f, i == 1 ? 0.75f : -0.7f, 0f);
                        }
                        atom.PlaceIn(product, center + offset);
                    }
            }
        }

        void Burst(Vector3 position)
        {
            var go = new GameObject("Éclat");
            go.transform.position = position;
            var particles = go.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.startColor = new ParticleSystem.MinMaxGradient(m_Reaction.Effect, Color.white);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.26f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startLifetime = 1.4f;
            main.gravityModifier = 0.4f;
            main.loop = false;
            var emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 90) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.6f;
            var material = new Material(Shader.Find("Sprites/Default")) { mainTexture = Ui.Circle.texture };
            go.GetComponent<ParticleSystemRenderer>().material = material;
            particles.Play();
        }

        void ShowResult()
        {
            m_Hud.gameObject.SetActive(false);
            m_SpeechBox.SetActive(false);
            m_App.GEMS += m_Gems;
            int stars = m_Errors == 0 && m_TimeLeft > m_Reaction.Time * 0.4f ? 3 : m_Errors <= 2 ? 2 : 1;

            var center = Vector2.one * 0.5f;
            var card = Ui.Box(m_Root, "Découverte", Ui.Panel, center, Vector2.zero, new Vector2(1250f, 820f));
            var title = Ui.Label(card.transform, m_Reaction.Title, 60f, center, new Vector2(0f, 345f), new Vector2(1180f, 80f));
            title.fontStyle = FontStyles.Bold;
            title.color = Ui.Accent;
            for (int i = 0; i < 3; i++)
                Ui.Box(card.transform, "Étoile", i < stars ? Ui.Accent : new Color(1f, 1f, 1f, 0.15f), center, new Vector2((i - 1) * 130f, 235f), Vector2.one * 115f, Ui.Star);
            Ui.Label(card.transform, m_Reaction.Equation(m_Answers, false), 56f, center, new Vector2(0f, 125f), new Vector2(1180f, 80f));

            var face = Ui.Rect(card.transform, "Professeur", center, new Vector2(-470f, -70f), Vector2.one * 210f).gameObject.AddComponent<RawImage>();
            face.texture = m_Happy;
            var heading = Ui.Label(card.transform, "Dans la vraie vie", 40f, center, new Vector2(125f, 40f), new Vector2(880f, 50f), TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            Ui.Label(card.transform, m_Reaction.Fact, 37f, center, new Vector2(125f, -100f), new Vector2(880f, 220f), TextAlignmentOptions.TopLeft);
            Ui.Label(card.transform, $"+{m_Gems} gemmes", 36f, center, new Vector2(-400f, -335f), new Vector2(360f, 60f)).color = Ui.Accent;
            Ui.Button(card.transform, "Continuer", 46f, Ui.Good, center, new Vector2(0f, -335f), new Vector2(380f, 110f), () =>
            {
                m_Canvas.gameObject.SetActive(false);
                m_Controller.StopBackgroundMusic();
                UIManager.Instance.CollectCoinsPanel.Show();
            });
        }
    }
}
