using System.Collections;
using System.Collections.Generic;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.UI;
using FishAndChill.Villagers;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.Story
{
    /// <summary>
    /// L'arrivée sur Mahana, au début d'une nouvelle partie : le noir se dissipe sur un coin isolé de la plage où le
    /// pêcheur gît, inconscient, deux bernard-l'hermite curieux autour de lui. Le conservateur passe par hasard (les
    /// crabes filent), le réveille, puis l'emmène jusqu'à l'aquarium en l'attendant quand il traîne, et lui montre ses
    /// bassins vides. Ensuite seulement le joueur est libre, avec la quête « Remplir l'aquarium ».
    /// Le coin isolé et le chemin sont trouvés sur la carte (<see cref="IntroPath"/>), à partir de la porte de l'aquarium.
    /// </summary>
    public sealed class IntroScene : MonoBehaviour
    {
        private const string Curator = "Le conservateur";
        private const float WaitDistance = 4.5f;
        private const float ResumeDistance = 2.6f;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private AquariumBuilding _aquarium;
        [SerializeField] private WorldMap _map;
        [SerializeField] private DialogueBox _dialogue;
        [SerializeField, Tooltip("Les deux images du bernard-l'hermite qui marche.")] private Sprite[] _crab = new Sprite[0];

        private Image _black;
        private Villager _curator;
        private bool _lockPlayer;

        /// <summary>La scène est en cours (le joueur ne peut pas encore tout faire).</summary>
        public static bool Playing { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Playing = false;

        private void Start()
        {
            var save = FindAnyObjectByType<SaveManager>();
            if (!SaveManager.InGame || save == null || save.Loaded || !string.IsNullOrEmpty(save.SavedZone)) return;
            if (_player == null || _aquarium == null || _map == null || _dialogue == null) return;
            foreach (Villager villager in Villager.Everyone)
            {
                if (villager.DisplayName == Curator) _curator = villager;
            }

            if (_curator == null) return;
            BuildFade();
            StartCoroutine(Play());
        }

        private void LateUpdate()
        {
            if (_lockPlayer && _player != null) _player.Locked = true;
        }

        private IEnumerator Play()
        {
            Playing = true;
            _lockPlayer = true;
            _black.color = Color.black;
            yield return null;   // que les habitants aient pris leur place
            yield return null;
            HideInterface();

            List<Vector2> path = IntroPath.Find(_map, _aquarium.OutsideDoor);
            if (path == null || path.Count < 8)
            {
                Finish();
                yield break;
            }

            // Le pêcheur gît sur le sable, la tête vers la mer ; deux bernard-l'hermite tournent autour de lui.
            // Sur le ventre (on voit son dos), la tête vers la mer, le corps entier sur le sable.
            Vector2 sea = SeaDirection(path[0]);
            Vector2 spot = Inland(path[0], sea);
            _player.Teleport(spot, Vector2.up);
            float lying = Mathf.Round((Mathf.Atan2(sea.y, sea.x) * Mathf.Rad2Deg - 90f) / 90f) * 90f;
            _player.transform.rotation = Quaternion.Euler(0f, 0f, lying);
            var crabs = new List<Crab> { MakeCrab(spot + new Vector2(1.3f, 0.4f), 0f), MakeCrab(spot + new Vector2(-0.6f, -0.9f), 2.1f) };

            // Le conservateur se promène plus loin sur le chemin, hors de l'écran : on le voit arriver.
            Camera view = Camera.main;
            float offScreen = view != null ? view.orthographicSize * Mathf.Max(1f, view.aspect) + 4f : 16f;
            int start = path.Count - 1;
            for (int i = 3; i < path.Count; i++)
            {
                if (Vector2.Distance(path[i], spot) > offScreen)
                {
                    start = i;
                    break;
                }
            }

            _curator.BeginScript(path[start]);
            _curator.ScriptFace(path[start - 1] - path[start]);

            yield return Fade(1f, 0f, 6f, crabs);
            yield return Wait(1.5f, crabs);
            yield return Wait(0.8f, crabs);
            yield return Say(crabs, null, "(Le bruit des vagues... Tout tourne...)");

            // Il arrive en marchant vers le pêcheur ; en le voyant, les crabes filent.
            for (int i = start - 1; i >= 2; i--)
            {
                _curator.ScriptWalk(path[i]);
                while (!_curator.ScriptArrived)
                {
                    if (Vector2.Distance(_curator.transform.position, spot) < 4.5f) Flee(crabs);
                    AnimateCrabs(crabs, Time.deltaTime);
                    yield return null;
                }
            }

            Flee(crabs);
            Vector2 kneel = Beside(spot, path[2]);
            _curator.ScriptWalk(kneel);
            while (!_curator.ScriptArrived) { AnimateCrabs(crabs, Time.deltaTime); yield return null; }
            _curator.ScriptFace(spot - kneel);
            yield return Wait(0.4f, crabs);

            yield return Say(crabs,
                Curator, "Oh ! Mais... il y a quelqu'un !",
                Curator, "Hé ! Tu m'entends ? Doucement, doucement...",
                null, "(Une voix... Quelqu'un est penché sur moi.)",
                Curator, "Ah, tu ouvres les yeux ! Tu m'as fait une de ces peurs.");

            // Il se redresse, encore étourdi.
            foreach (float k in new[] { 0.66f, 0.33f, 0f })
            {
                _player.transform.rotation = Quaternion.Euler(0f, 0f, lying * k);
                yield return Wait(0.18f, crabs);
            }

            _player.Teleport(_player.transform.position, kneel - spot);
            yield return Wait(0.5f, crabs);
            yield return Say(crabs,
                Curator, "La mer t'a déposé ici, on dirait. Tu te souviens de quelque chose ? D'un bateau ? D'où tu viens ?",
                null, "(Rien. Le vide. Juste le sel sur les lèvres.)",
                Curator, "Rien du tout ? Bon... Ça reviendra. Ici, on dit que la mer prend, et que la mer rend.",
                Curator, "Pardon, je ne me suis pas présenté : je suis le conservateur de l'aquarium de Mahana. Enfin... d'un aquarium presque vide.",
                Curator, "En tout cas, tu as des mains de pêcheur, toi. Je me trompe ?",
                Curator, "Viens, suis-moi. J'ai quelque chose à te montrer.");
            foreach (Crab crab in crabs) if (crab.Renderer != null) Destroy(crab.Renderer.gameObject);

            // L'escorte : il avance jusqu'à l'aquarium, et attend le pêcheur quand il traîne.
            _lockPlayer = false;
            _player.Locked = false;
            for (int i = 3; i < path.Count && !_aquarium.IsPlayerInside; i++)
            {
                _curator.ScriptWalk(path[i]);
                while (!_curator.ScriptArrived && !_aquarium.IsPlayerInside)
                {
                    if (Gap() > WaitDistance)
                    {
                        // Le pêcheur traîne : il s'arrête et se retourne vers lui jusqu'à ce qu'il le rejoigne.
                        _curator.ScriptWalk(null);
                        while (Gap() > ResumeDistance && !_aquarium.IsPlayerInside)
                        {
                            _curator.ScriptFace((Vector2)_player.transform.position - (Vector2)_curator.transform.position);
                            yield return null;
                        }

                        _curator.ScriptWalk(path[i]);
                    }

                    yield return null;
                }
            }

            // Arrivé à la porte, il entre le premier ; on le retrouve dans le grand hall.
            _curator.ScriptHide(true);
            while (!_aquarium.IsPlayerInside) yield return null;
            _lockPlayer = true;
            // Sur le parquet du hall, devant la grande vitre.
            _player.Teleport(_aquarium.InsideDoor + new Vector2(-0.8f, 1.1f), Vector2.up);
            Vector2 hall = _aquarium.InsideDoor + new Vector2(0.8f, 1.5f);
            _curator.BeginScript(hall);
            _curator.ScriptFace(Vector2.down);
            yield return Wait(0.8f, null);
            _player.Teleport(_player.transform.position, hall - (Vector2)_player.transform.position);
            yield return Say(null,
                Curator, "Voilà. L'aquarium de Mahana.",
                Curator, "Autrefois, les visiteurs venaient du monde entier. Aujourd'hui, mes bassins prennent la poussière.",
                Curator, "Dix salles, une pour chaque coin du monde... et pas un seul poisson.",
                Curator, "Avant, Mahana vivait de la pêche. Les bateaux partaient à l'aube, et chaque pêcheur me rapportait ses plus belles prises.",
                Curator, "Puis les filets sont revenus de plus en plus légers. Les pêcheurs ont quitté l'île, un par un, pour chercher fortune ailleurs.",
                Curator, "Plus personne pour remplir mes bassins... Alors j'ai rendu mes poissons à la mer, un bassin après l'autre.",
                Curator, "Mais toi, la mer t'a amené ici. Et un pêcheur sur Mahana, ça ne s'était pas vu depuis longtemps.",
                Curator, "Tiens, prends ma vieille canne. Elle dormait dans un placard... Elle sera mieux entre tes mains.",
                null, "(Tu reçois une canne à pêche.)",
                Curator, "Il te faudra aussi de quoi ranger tes prises et ton matériel. Prends ce vieux sac : il en a vu, des marées.");
            var bag = FindAnyObjectByType<InventoryHud>(FindObjectsInactive.Include);
            var map = FindAnyObjectByType<Minimap>(FindObjectsInactive.Include);
            var journal = FindAnyObjectByType<QuestJournal>(FindObjectsInactive.Include);
            yield return Give(KeepsakeGift.Item.Bag, bag != null ? bag.Icon : null, bag, "Interface du sac");
            yield return Say(null, Curator, "Et voici une carte de l'île. Garde-la sur toi, comme ça tu ne te perdras pas.");
            yield return Give(KeepsakeGift.Item.Map, map != null ? map.Corner : null, map, "Carte (minimap)");
            yield return Say(null,
                Curator, "Pour commencer, ramène-moi trois espèces différentes. Je les installerai dans leurs bassins : de quoi redonner un peu de vie à ce hall.",
                Curator, "Et prends ce journal. Note tout là-dedans. Moi, j'oublie tout... même que j'oublie tout.");
            yield return Give(KeepsakeGift.Item.Journal, journal != null ? journal.Icon : null, journal, "Journal de quêtes - Interface");
            yield return Say(null,
                null, "(Nouvelle quête : Introduction.)");
            _curator.EndScript(hall);
            Finish();
        }

        private float Gap() => Vector2.Distance(_curator.transform.position, _player.transform.position);

        private void Finish()
        {
            VillagerMemory.MarkMet("conservateur");
            _player.transform.rotation = Quaternion.identity;
            if (_curator != null) _curator.ScriptHide(false);
            _black.color = Color.clear;
            _lockPlayer = false;
            _player.Locked = false;
            ShowInterface();
            Playing = false;
        }

        /// <summary>Un objet en main propre : son menu apparaît quand il se range (<see cref="KeepsakeGift"/>).</summary>
        private IEnumerator Give(KeepsakeGift.Item item, RectTransform icon, Behaviour menu, string canvas)
        {
            var gifts = FindAnyObjectByType<KeepsakeGift>();
            if (gifts == null) yield break;   // tout s'affichera à la fin de la scène
            yield return gifts.Give(item, icon, () =>
            {
                foreach (GameObject hidden in _hiddenCanvases) if (hidden != null && hidden.name == canvas) hidden.SetActive(true);
                if (menu != null) menu.enabled = true;
            });
        }

        // ---------- Interface cachée pendant la scène ----------

        private static readonly string[] HiddenCanvases =
        {
            "Interface (prototype)", "Interface du sac", "Carte (minimap)", "Journal de quêtes - Interface", "Interface de l'index",
        };

        private readonly List<GameObject> _hiddenCanvases = new List<GameObject>();
        private readonly List<Behaviour> _pausedUi = new List<Behaviour>();

        /// <summary>Ni sac, ni carte, ni journal, ni pièces pendant la scène (leurs touches non plus).</summary>
        private void HideInterface()
        {
            foreach (Canvas canvas in FindObjectsByType<Canvas>())
            {
                if (System.Array.IndexOf(HiddenCanvases, canvas.gameObject.name) < 0 || !canvas.gameObject.activeSelf) continue;
                canvas.gameObject.SetActive(false);
                _hiddenCanvases.Add(canvas.gameObject);
            }

            foreach (Behaviour ui in new Behaviour[] { FindAnyObjectByType<InventoryHud>(), FindAnyObjectByType<QuestJournal>(), FindAnyObjectByType<Minimap>(), FindAnyObjectByType<FishIndex>() })
            {
                if (ui == null || !ui.enabled) continue;
                ui.enabled = false;
                _pausedUi.Add(ui);
            }
        }

        private void ShowInterface()
        {
            foreach (GameObject canvas in _hiddenCanvases) if (canvas != null) canvas.SetActive(true);
            foreach (Behaviour ui in _pausedUi) if (ui != null) ui.enabled = true;
            _hiddenCanvases.Clear();
            _pausedUi.Clear();
        }

        /// <summary>Vers la mer : la moyenne des directions où l'on trouve de l'eau, à deux cases et demie.</summary>
        private Vector2 SeaDirection(Vector2 point)
        {
            Vector2 sum = Vector2.zero;
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 8f;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                if (_map.IsWater(point + dir * 2.5f)) sum += dir;
            }

            return sum.sqrMagnitude > 0.01f ? sum.normalized : Vector2.left;
        }

        /// <summary>Recule vers la terre jusqu'à ce que tout le corps allongé (2 cases vers la mer) soit sur le sable.</summary>
        private Vector2 Inland(Vector2 point, Vector2 sea)
        {
            for (float back = 0f; back <= 4f; back += 0.25f)
            {
                Vector2 feet = point - sea * back;
                bool dry = _map.CanStandAt(feet, 0.3f);
                for (float d = 0f; d <= 2.2f && dry; d += 0.25f) dry = !_map.IsWater(feet + sea * d);
                if (dry) return feet;
            }

            return point;
        }

        /// <summary>À côté du pêcheur, du côté d'où l'on vient (là où il s'accroupit).</summary>
        private Vector2 Beside(Vector2 spot, Vector2 from)
        {
            Vector2 dir = (from - spot).normalized;
            Vector2 point = spot + dir * 1.1f;
            return _map.CanStandAt(point, 0.2f) ? point : from;
        }

        // ---------- Dialogues ----------

        /// <summary>Une suite de répliques, par paires (orateur, texte) ; orateur null : une pensée du pêcheur.</summary>
        private IEnumerator Say(List<Crab> crabs, params string[] pairs)
        {
            int count = pairs.Length / 2;
            var speakers = new string[count];
            var lines = new string[count];
            var portraits = new Sprite[count];
            for (int i = 0; i < count; i++)
            {
                speakers[i] = pairs[i * 2];
                lines[i] = pairs[i * 2 + 1];
                portraits[i] = speakers[i] == Curator ? _curator.Portrait : null;
            }

            _dialogue.OpenScene(speakers, portraits, lines);
            while (_dialogue.IsOpen)
            {
                if (crabs != null) AnimateCrabs(crabs, Time.deltaTime);
                yield return null;
            }

            if (_lockPlayer) _player.Locked = true;
        }

        private IEnumerator Wait(float seconds, List<Crab> crabs)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                if (crabs != null) AnimateCrabs(crabs, Time.deltaTime);
                yield return null;
            }
        }

        // ---------- Fondu ----------

        private void BuildFade()
        {
            var canvasObject = new GameObject("Arrivée - Fondu", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 13;   // par-dessus l'interface, sous les dialogues (14)
            _black = UiFactory.Plain(canvasObject.GetComponent<RectTransform>(), "Noir", Color.black);
            UiFactory.Stretch(_black.rectTransform);
            _black.raycastTarget = false;
        }

        private IEnumerator Fade(float from, float to, float seconds, List<Crab> crabs)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / seconds);
                _black.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, k));
                if (crabs != null) AnimateCrabs(crabs, Time.deltaTime);
                yield return null;
            }

            _black.color = new Color(0f, 0f, 0f, to);
        }

        // ---------- Les deux crabes curieux ----------

        private sealed class Crab
        {
            public SpriteRenderer Renderer;
            public Vector2 Home;
            public float Phase;
            public float Time;
            public Vector2 FleeDirection;
            public bool Fleeing;
        }

        private Crab MakeCrab(Vector2 at, float phase)
        {
            var go = new GameObject("Bernard-l'hermite curieux");
            go.transform.position = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 10;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            renderer.sprite = _crab.Length > 0 ? _crab[0] : null;
            return new Crab { Renderer = renderer, Home = at, Phase = phase };
        }

        /// <summary>Ils trottinent en petits allers-retours autour du pêcheur ; en fuite, ils filent vers la mer et s'effacent.</summary>
        private void AnimateCrabs(List<Crab> crabs, float dt)
        {
            foreach (Crab crab in crabs)
            {
                if (crab.Renderer == null) continue;
                crab.Time += dt;
                Vector2 position = crab.Renderer.transform.position;
                Vector2 next;
                if (crab.Fleeing)
                {
                    next = position + crab.FleeDirection * 3.2f * dt;
                    var c = crab.Renderer.color;
                    crab.Renderer.color = new Color(c.r, c.g, c.b, Mathf.Clamp01(1.6f - crab.Time));
                    if (crab.Time > 1.6f)
                    {
                        Destroy(crab.Renderer.gameObject);
                        crab.Renderer = null;
                        continue;
                    }
                }
                else
                {
                    // Trotte, s'arrête, repart : un aller-retour sur le côté, avec de petites pauses.
                    float cycle = Mathf.Repeat(crab.Time * 0.45f + crab.Phase, 2f);
                    float x = cycle < 1f ? Mathf.SmoothStep(-0.5f, 0.5f, Mathf.Clamp01(cycle * 1.4f)) : Mathf.SmoothStep(0.5f, -0.5f, Mathf.Clamp01((cycle - 1f) * 1.4f));
                    next = crab.Home + new Vector2(x, 0.15f * Mathf.Sin(crab.Time * 1.3f + crab.Phase));
                }

                Vector2 step = next - position;
                bool moving = step.sqrMagnitude > 1e-6f;
                if (moving) crab.Renderer.flipX = step.x < 0f;
                if (_crab.Length > 1) crab.Renderer.sprite = moving ? _crab[(int)(crab.Time * 8f) % 2] : _crab[0];
                crab.Renderer.transform.position = next;
            }
        }

        private void Flee(List<Crab> crabs)
        {
            Vector2 from = _curator.transform.position;
            foreach (Crab crab in crabs)
            {
                if (crab.Renderer == null || crab.Fleeing) continue;
                crab.Fleeing = true;
                crab.Time = 0f;
                Vector2 away = (Vector2)crab.Renderer.transform.position - from;
                crab.FleeDirection = away.sqrMagnitude > 0.01f ? away.normalized : Vector2.down;
            }
        }
    }
}
