using FishAndChill.Player;
using FishAndChill.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.World
{
    /// <summary>
    /// Le laboratoire de biologie marine de l'île : pièce de 11×8 cases (aquarium d'étude, étagères à bocaux, bureau de
    /// la scientifique, socle de pierre). Devant le bureau, E fait parler la scientifique (boîte de dialogue en bas de
    /// l'écran, E / Espace pour la suite, Échap pour fermer). Entrée et sortie : voir <see cref="InteriorBuilding"/>.
    /// </summary>
    public sealed class LabBuilding : InteriorBuilding
    {
        public const float InteriorWidth = 13f;
        public const float InteriorHeight = 8f;

        // ---------- Le Gouffre (derrière la porte blindée, au fond à droite) : voir LegendChasm ----------

        /// <summary>Porte blindée dans le mur du fond (relatif à la pièce, en cases) : on y entre en poussant vers le haut.</summary>
        public static readonly Rect ChasmDoor = new Rect(11.2f, 4.2f, 1.3f, 0.6f);

        public const float ChasmWidth = 30f;
        public const float ChasmHeight = 14f;
        /// <summary>Jusqu'où l'on marche : juste devant les socles, en cases depuis le bas de la salle.</summary>
        public const float ChasmWalkTop = 2.95f;
        public const int StandCount = 10;

        /// <summary>Pied d'un socle (relatif à la salle, en cases).</summary>
        public static Vector2 StandFoot(int index) => new Vector2(ChasmWidth * 0.5f + (index - (StandCount - 1) * 0.5f) * 2.6875f, 3f);

        /// <summary>Coin bas-gauche du Gouffre (à droite de la pièce, hors de l'île).</summary>
        public Vector2 ChasmOrigin => InteriorOrigin + new Vector2(InteriorWidth + 7f, 0f);

        /// <summary>La trappe du Gouffre, au milieu du bas : on en ressort en descendant.</summary>
        public Vector2 ChasmExit => ChasmOrigin + new Vector2(ChasmWidth * 0.5f, 0.9f);

        /// <summary>Le joueur est dans le Gouffre.</summary>
        public bool InChasm { get; private set; }

        public override bool HidesMinimap => InChasm;

        /// <summary>Le joueur, pour ce qui vit dans les salles.</summary>
        public Transform Visitor => Player != null ? Player.transform : null;

        // ---------- Nurserie préhistorique (porte dans le mur de gauche) ----------

        /// <summary>Porte de la nurserie, contre le mur de gauche (relatif à la pièce) : on y entre en poussant vers la gauche.</summary>
        public static readonly Rect NurseryDoor = new Rect(0f, 2.3f, 1f, 1.35f);

        public const float NurseryWidth = 18f;
        public const float NurseryHeight = 9f;
        /// <summary>Haut du sol (le pied du mur), en cases depuis le bas.</summary>
        public const float NurseryFloorTop = 5.5f;
        /// <summary>Pied de la cuve de réanimation et des trois bassins (relatif à la salle).</summary>
        public static readonly Vector2 VatFoot = new Vector2(4.06f, 2.56f);
        public static readonly Vector2[] NurseryTankFeet = { new Vector2(7.88f, 3.44f), new Vector2(11.66f, 3.44f), new Vector2(15.44f, 3.44f) };
        public static readonly Vector2 NurseryRackFoot = new Vector2(1.44f, 4.31f);
        public static readonly Vector2 NurseryTableFoot = new Vector2(12.5f, 0.63f);
        /// <summary>La longue-vue sous-marine, d'où l'on observe les bêtes relâchées.</summary>
        public static readonly Vector2 NurseryScopeFoot = new Vector2(1.63f, 0.5f);
        private const float NurseryExitX = 3.88f;

        /// <summary>Coin bas-gauche de la nurserie (au-dessus du Gouffre, hors de l'île).</summary>
        public Vector2 NurseryOrigin => InteriorOrigin + new Vector2(20f, 15f);

        public Rect NurseryRect => new Rect(NurseryOrigin, new Vector2(NurseryWidth, NurseryHeight));

        /// <summary>Le joueur est dans la nurserie.</summary>
        public bool InNursery { get; private set; }

        /// <summary>La Dr Teva ouvre la nurserie une fois le premier fossile dégagé.</summary>
        public bool NurseryOpen => _progress != null && _progress.Fossils.Step == Collection.FossilStep.Cleaned;

        protected override float EntranceX => 5.5f;   // le paillasson reste sous le bureau, la pièce s'élargit à droite

        protected override Rect CameraRect => InChasm ? new Rect(ChasmOrigin, new Vector2(ChasmWidth, ChasmHeight)) : InNursery ? NurseryRect : InteriorRect;

        private LegendChasm _chasm;

        /// <summary>Nom de la scientifique, affiché sur sa boîte de dialogue.</summary>
        public const string ScientistName = "Dr Hina Teva";

        [SerializeField] private UiSkin _skin;
        [SerializeField, Tooltip("Progression du joueur : la scientifique parle des fragments trouvés.")] private Collection.PlayerProgress _progress;
        [SerializeField, Tooltip("La pêche, qui connaît les poissons de légende.")] private Fishing.FishingController _fishing;
        [SerializeField, Min(0.5f)] private float _talkRadius = 1.1f;
        [SerializeField, Tooltip("Décor de l'atelier des artefacts (établi, dalle de pierre, cases de velours, fiches).")]
        private ArtifactWorkshop.Look _workshopLook = new ArtifactWorkshop.Look();

        private Text _prompt;
        private GameObject _dialog;
        private Text _line;
        private Text _hint;
        private string[] _lines;
        private int _index;
        private float _typed;
        private bool _metBefore;
        private bool _nurseryTold;
        [SerializeField, Tooltip("La fouille des fossiles, sur le bureau.")] private FossilDigGame _dig;
        private bool _digAfter;
        private int _openedFrame = -1;

        /// <summary>Le joueur est devant le bureau (E sert alors à parler, pas à ouvrir le sac).</summary>
        public static bool PlayerAtDesk { get; private set; }

        /// <summary>La scientifique parle (le jeu attend la fin du dialogue).</summary>
        public static bool DialogOpen { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetFlags()
        {
            PlayerAtDesk = false;
            DialogOpen = false;
            PlayerAtPedestal = false;
        }

        public override string ClosedReason => Story.IntroQuest.LabOpen ? null : "« Expérience en cours, ne pas déranger ! »";

        public override string DoorName => "Laboratoire";

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        protected override Rect FloorArea => new Rect(0.3f, 0.15f, InteriorWidth - 0.6f, 4.6f);

        /// <summary>Aquarium d'étude contre le mur, à gauche (relatif à la pièce, en cases).</summary>
        public static readonly Rect StudyTank = new Rect(0.3f, 3.9f, 2.9f, 1.1f);

        /// <summary>Étagères à bocaux contre le mur, à droite.</summary>
        public static readonly Rect Shelves = new Rect(8.0f, 4.1f, 2.7f, 0.9f);

        /// <summary>Bureau de la scientifique, au milieu.</summary>
        public static readonly Rect Desk = new Rect(3.7f, 3.2f, 3.6f, 0.8f);

        /// <summary>Socle de pierre (on y posera les artefacts), devant à droite.</summary>
        public static readonly Rect Pedestal = new Rect(8.4f, 1.5f, 1.2f, 0.6f);

        /// <summary>Plante en pot, devant à gauche.</summary>
        public static readonly Rect Plant = new Rect(11.5f, 0.5f, 0.9f, 0.6f);

        /// <summary>Pied du bureau (pivot de son sprite).</summary>
        public Vector2 DeskSpot => InteriorOrigin + new Vector2(Desk.center.x, Desk.yMin);

        /// <summary>Pied de la scientifique, derrière son bureau.</summary>
        public Vector2 ScientistSpot => InteriorOrigin + new Vector2(Desk.center.x, Desk.yMax + 0.35f);

        /// <summary>Pied du socle (pivot de son sprite).</summary>
        public Vector2 PedestalSpot => InteriorOrigin + new Vector2(Pedestal.center.x, Pedestal.yMin);

        /// <summary>Pied de la plante (pivot de son sprite).</summary>
        public Vector2 PlantSpot => InteriorOrigin + new Vector2(Plant.center.x, Plant.yMin);

        /// <summary>Là où l'on se tient pour parler : devant le bureau.</summary>
        public Vector2 DeskFront => InteriorOrigin + new Vector2(Desk.center.x, Desk.yMin - 0.55f);

        private static readonly string[] FirstMeeting =
        {
            "Oh ! Un visiteur ! Bienvenue au laboratoire de Mahana. Je suis le Dr Hina Teva, biologiste marine.",
            "J'étudie les poissons de légende : des créatures immenses dont parlent les vieux pêcheurs de chaque coin du monde.",
            "On raconte que chacune garde un artefact ancien, brisé en morceaux et dispersé au fond de ses eaux.",
            "Si tu pêches ces fragments et que tu me rapportes un artefact complet, je saurai le restaurer… et réveiller la créature.",
            "Ce sera le combat de ta vie ! Reviens me voir dès que tu auras trouvé un fragment.",
        };

        /// <summary>
        /// La fin de l'introduction : envoyé par le conservateur après l'attaque vue du phare, le joueur raconte ; la scientifique
        /// lui confie la première légende (Tuna, « Idole de corail »). L'Introduction est alors terminée.
        /// </summary>
        private static readonly string[] IntroLines =
        {
            "Oh ! Un visiteur ! Bienvenue au laboratoire de Mahana. Je suis le Dr Hina Teva, biologiste marine.",
            "(Tu lui racontes la baleine dévorée au large du phare, et la légende du conservateur.)",
            "Un corps de murène, des éclairs sur la peau... et il a avalé une baleine ? Attends, ne bouge pas.",
            "Regarde ce relevé : depuis des semaines, mes sondes enregistrent quelque chose d'énorme sous le lagon. Je croyais à une panne.",
            "Alors c'est vrai. Tuna, le gardien du lagon... Une anguille électrique géante, réveillée à moitié. Voilà ce qui grille mes sondes !",
            "J'étudie les poissons de légende : chacun garde un artefact ancien, brisé et dispersé au fond de ses eaux. Celui de Tuna, c'est l'Idole de corail.",
            "Pêche autour de Mahana : les morceaux de l'idole remontent parfois au bout de la ligne, comme un poisson. Rapporte-les-moi, et pose-les sur le socle, là.",
            "Une fois l'idole complète, elle le fera remonter. Et ce jour-là... il faudra le capturer. Ce sera le combat de ta vie !",
            "(Nouvelle quête principale : Les légendes de la mer.)",
            "(Quête terminée : Introduction.)",
        };

        /// <summary>Le bloc de la plage : elle reconnaît un fossile et le marteau de Marco, et donne son pinceau.</summary>
        private static readonly string[] StoneLines =
        {
            "(Tu poses le bloc de roche sur son bureau.)",
            "Attends... cette spirale, ces côtes bien régulières... C'est un fossile ! Où as-tu trouvé ça ?",
            "Sur la plage, après la tempête ? Et tu l'as détaché avec... Fais voir ce marteau. « M. R. »... C'est celui de Marco !",
            "Il venait souvent me poser des questions sur les vieilles pierres. Je n'ai jamais su ce qu'il cherchait, et il est parti sans un mot.",
            "On verra ça plus tard. Ton fossile est encore pris dans la roche. Tiens, prends mon pinceau : il est à toi.",
            "(Tu reçois le pinceau de fouille.)",
            "Le marteau casse la roche dure, mais il peut fendre le fossile. Le pinceau enlève ce qui s'effrite, sans danger. Allez, on le dégage ensemble !",
        };

        /// <summary>L'ammonite est dégagée mais la cuve n'a pas servi.</summary>
        private static readonly string[] NurseryLines =
        {
            "Ton ammonite t'attend dans la nurserie ! C'est la porte à gauche. Marco et moi, on y avait installé une cuve pour ranimer les fossiles.",
            "S'il en sort un petit, il faudra l'élever : un repas par jour, avec les poissons que tu as en double. Chacun a son plat préféré, à toi de trouver lequel !",
        };

        private static readonly string[] DepositLines =
        {
            "Un bloc de gisement ! Pose-le là, on va voir ce qu'il cache. Marteau sur la roche sombre, pinceau dès qu'elle devient claire.",
        };

        private static readonly string[] DigAgainLines =
        {
            "Ton bloc est resté sur mon bureau. On continue ? Marteau sur la roche sombre, pinceau dès qu'elle devient claire.",
        };

                private static readonly string[] LaterMeetings =
        {
            "Alors, ces fragments ? Ouvre bien les yeux : ils se prennent à l'hameçon comme un poisson.",
            "Tu savais que certains poissons vivent plus de cent ans ? Les légendes, elles, sont bien plus vieilles encore.",
            "Mes bocaux sont pleins d'écailles étranges… Je suis sûre qu'il existe des géants que personne n'a jamais pêchés.",
        };

        protected override void SetupInterior(WorldMap map)
        {
            foreach (Rect r in new[] { StudyTank, Shelves, Desk, Pedestal, Plant })
            {
                map.AddObstacle(new Rect(InteriorOrigin + r.position, r.size));
            }

            // Nurserie : son sol, l'étagère, la cuve, les bassins et la table.
            map.AddWalkableArea(new Rect(NurseryOrigin + new Vector2(0.3f, 0.15f), new Vector2(NurseryWidth - 0.6f, NurseryFloorTop - 0.15f)));
            void Block(Vector2 foot, float width, float depth) => map.AddObstacle(new Rect(NurseryOrigin.x + foot.x - width * 0.5f, NurseryOrigin.y + foot.y, width, depth));
            Block(VatFoot, 2.9f, NurseryFloorTop - VatFoot.y);
            foreach (Vector2 foot in NurseryTankFeet) Block(foot, 3.8f, NurseryFloorTop - foot.y);
            Block(NurseryRackFoot, 2.4f, NurseryFloorTop - NurseryRackFoot.y);
            Block(NurseryTableFoot, 3.4f, 0.7f);
            Block(NurseryScopeFoot, 2.1f, 0.7f);

            // Le Gouffre : on marche devant les socles.
            map.AddWalkableArea(new Rect(ChasmOrigin + new Vector2(1.2f, 0.15f), new Vector2(ChasmWidth - 2.4f, ChasmWalkTop - 0.15f)));
            _chasm = FindAnyObjectByType<LegendChasm>(FindObjectsInactive.Include);
        }

        /// <summary>Passe la porte blindée : du laboratoire au Gouffre (la caméra recule, les bêtes y sont immenses), ou retour devant la porte.</summary>
        public void GoToChasm(bool enter)
        {
            InChasm = enter;
            if (enter)
            {
                Player.Teleport(ChasmExit + new Vector2(0f, 0.3f), Vector2.up);
            }
            else
            {
                Player.Teleport(InteriorOrigin + new Vector2(ChasmDoor.center.x, ChasmDoor.yMin - 0.5f), Vector2.down);
            }

            if (FollowCamera != null)
            {
                FollowCamera.SetBoundsOverride(CameraRect, enter ? ChasmHeight * 0.5f : 0f);
                FollowCamera.SnapToTarget();
            }
        }

        /// <summary>Passe la porte de la nurserie, ou en ressort devant elle.</summary>
        public void GoToNursery(bool enter)
        {
            InNursery = enter;
            if (enter) Player.Teleport(NurseryOrigin + new Vector2(NurseryExitX, 1.1f), Vector2.up);
            else Player.Teleport(InteriorOrigin + new Vector2(NurseryDoor.xMax + 0.3f, NurseryDoor.center.y), Vector2.right);
            if (FollowCamera != null)
            {
                FollowCamera.SetBoundsOverride(CameraRect);
                FollowCamera.SnapToTarget();
            }
        }

        /// <summary>Le bassin devant lequel se tient le joueur dans la nurserie (-1 : aucun).</summary>
        public int NurseryTankInFront()
        {
            if (!InNursery || Player == null) return -1;
            Vector2 feet = (Vector2)Player.transform.position - NurseryOrigin;
            return System.Array.FindIndex(NurseryTankFeet, f => Mathf.Abs(feet.x - f.x) < 1.5f && feet.y <= f.y + 0.1f && feet.y > f.y - 1.2f);
        }

        /// <summary>Le joueur est devant la cuve de réanimation.</summary>
        public bool AtVat
        {
            get
            {
                if (!InNursery || Player == null) return false;
                Vector2 feet = (Vector2)Player.transform.position - NurseryOrigin;
                return Mathf.Abs(feet.x - VatFoot.x) < 1.6f && feet.y <= VatFoot.y + 0.1f && feet.y > VatFoot.y - 1.1f;
            }
        }

        /// <summary>Le joueur est à côté de la longue-vue.</summary>
        public bool AtScope => InNursery && Player != null && !AtVat
            && Vector2.Distance((Vector2)Player.transform.position - NurseryOrigin, NurseryScopeFoot + new Vector2(0f, 0.35f)) < 1.75f;

        /// <summary>Le joueur est contre la porte de la nurserie, côté laboratoire.</summary>
        private bool AtNurseryDoor()
        {
            Vector2 feet = (Vector2)Player.transform.position - InteriorOrigin;
            return NurseryDoor.Contains(feet);
        }

        /// <summary>Ce que dit la plaque d'un socle du Gouffre.</summary>
        public static string PlaqueText(Collection.LegendFish legend, bool beaten) => beaten
            ? $"{legend.Title}  —  {legend.KindName}, {legend.SizeCm:0} cm  —  {legend.Zone?.DisplayName}"
            : $"???  —  Une légende à vaincre  —  {legend.Zone?.DisplayName}";

        /// <summary>La porte blindée du Gouffre ne s'ouvre qu'après la première légende vaincue : avant, la salle serait vide.</summary>
        public bool ChasmOpen
        {
            get
            {
                if (_progress == null || _fishing == null) return false;
                foreach (Collection.LegendFish legend in _fishing.Legends)
                {
                    if (legend != null && _progress.Legends.State(legend.Id) == Collection.LegendState.Beaten) return true;
                }

                return false;
            }
        }

        /// <summary>Portes du Gouffre : vers le haut dans le labo, vers le bas à la trappe. Vrai tant qu'on est dans le Gouffre.</summary>
        private bool UpdateChasmDoors()
        {
            if (!IsPlayerInside || Player == null || Player.Locked)
            {
                return false;
            }

            Vector2 feet = Player.transform.position;
            Vector2 input = Player.LastInput;
            if (!InChasm)
            {
                Rect door = new Rect(InteriorOrigin + ChasmDoor.position, ChasmDoor.size);
                if (door.Contains(feet) && input.y > 0.5f && ChasmOpen)
                {
                    GoToChasm(true);
                    return true;
                }

                return false;
            }

            if (Mathf.Abs(feet.x - ChasmExit.x) < 0.9f && feet.y < ChasmOrigin.y + 0.6f && input.y < -0.5f)
            {
                GoToChasm(false);
            }

            return true;
        }

        /// <summary>Là où l'on se tient pour ouvrir l'atelier des artefacts : devant le socle.</summary>
        public Vector2 PedestalFront => InteriorOrigin + new Vector2(Pedestal.center.x, Pedestal.yMin - 0.5f);

        /// <summary>Le joueur est devant le socle (E ouvre l'atelier des artefacts, pas le sac).</summary>
        public static bool PlayerAtPedestal { get; private set; }

        /// <summary>L'atelier des artefacts (créé au démarrage).</summary>
        public ArtifactWorkshop Workshop { get; private set; }

        protected override void Start()
        {
            base.Start();
            BuildUi();
            if (_progress != null && _fishing != null)
            {
                var go = new GameObject("Atelier des artefacts");
                go.transform.SetParent(transform, false);
                Workshop = go.AddComponent<ArtifactWorkshop>();
                Workshop.Init(_skin, _progress, _fishing.Legends, Player, _workshopLook);

                // L'artefact assemblé trône sur le socle (petit, au-dessus du creux).
                var idol = new GameObject("Artefact sur le socle");
                idol.transform.SetParent(transform, false);
                idol.transform.position = PedestalSpot + new Vector2(0f, 1.53f + 0.5f);
                idol.transform.localScale = Vector3.one * 0.5f;
                _pedestalIdol = idol.AddComponent<SpriteRenderer>();
                _pedestalIdol.sortingOrder = 12;
            }
        }

        private SpriteRenderer _pedestalIdol;

        /// <summary>
        /// Montre sur le socle le dernier artefact assemblé ; il bouge davantage une fois son gardien réveillé.
        /// Ancienne sauvegarde (dernier inconnu) : le dernier assemblé dans l'ordre des légendes.
        /// </summary>
        private void UpdatePedestal()
        {
            if (_pedestalIdol == null || !IsPlayerInside)
            {
                return;
            }

            Collection.LegendFish shown = null;
            string last = _progress.Legends.LastAssembled;
            foreach (Collection.LegendFish legend in _fishing.Legends)
            {
                if (legend == null || _progress.Legends.State(legend.Id) == Collection.LegendState.Collecting)
                {
                    continue;
                }

                shown = legend;
                if (legend.Id == last)
                {
                    break;
                }
            }

            _pedestalIdol.enabled = shown != null;
            if (shown == null)
            {
                return;
            }

            _pedestalIdol.sprite = shown.Artifact;
            bool awake = _progress.Legends.State(shown.Id) == Collection.LegendState.Summoned;
            float bob = Mathf.Sin(Time.time * (awake ? 2.6f : 1.2f)) * (awake ? 0.06f : 0.03f);
            _pedestalIdol.transform.position = PedestalSpot + new Vector2(0f, 2.03f + bob);
        }

        protected override void Update()
        {
            UpdatePedestal();
            if (DialogOpen)
            {
                UpdateDialog();
                return;
            }

            if (!IsPlayerInside)
            {
                InChasm = false;
                InNursery = false;
            }

            if (InNursery)
            {
                // Dans la nurserie : la cuve et les bassins ont leur propre aide (UI.NurseryView) ; on ressort par le tapis.
                PlayerAtDesk = false;
                PlayerAtPedestal = false;
                if (_prompt != null) _prompt.gameObject.SetActive(false);
                Vector2 spot = (Vector2)Player.transform.position - NurseryOrigin;
                if (!Player.Locked && Mathf.Abs(spot.x - NurseryExitX) < 0.9f && spot.y < 0.6f && Player.LastInput.y < -0.5f) GoToNursery(false);
                return;
            }

            if (UpdateChasmDoors())
            {
                // Dans le Gouffre : la plaque du socle devant soi, et E active son artefact.
                Collection.LegendFish near = _chasm != null && InChasm ? _chasm.Near : null;
                PlayerAtDesk = false;
                PlayerAtPedestal = near != null && _chasm.Beaten(near);   // E ne doit pas ouvrir le sac
                if (near != null && _chasm.CanCall(near) && InteractInput.PressedThisFrame())
                {
                    _chasm.Call(near);
                    if (FollowCamera != null) FollowCamera.Shake(0.12f, 0.6f);
                }

                if (_prompt != null)
                {
                    _prompt.gameObject.SetActive(near != null);
                    if (near != null) _prompt.text = _chasm.CanCall(near) ? $"E : activer l'artefact   •   {near.Title}" : PlaqueText(near, _chasm.Beaten(near));
                }

                return;
            }

            bool atNursery = IsPlayerInside && Player != null && !Player.Locked && AtNurseryDoor();
            if (atNursery && NurseryOpen && Player.LastInput.x < -0.5f)
            {
                GoToNursery(true);
                return;
            }

            bool workshopOpen = Workshop != null && Workshop.IsOpen;
            base.Update();
            bool free = IsPlayerInside && Player != null && !Player.Locked;
            bool atDesk = free && Vector2.Distance(Player.transform.position, DeskFront) <= _talkRadius;
            bool atPedestal = Workshop != null && IsPlayerInside && Player != null
                              && Vector2.Distance(Player.transform.position, PedestalFront) <= _talkRadius;
            PlayerAtDesk = atDesk;
            PlayerAtPedestal = atPedestal;   // reste vrai pendant que l'atelier est ouvert : E ne doit pas ouvrir le sac
            if (_prompt != null)
            {
                Vector2 doorFront = InteriorOrigin + new Vector2(ChasmDoor.center.x, ChasmDoor.yMin);
                bool atDoor = free && Vector2.Distance(Player.transform.position, doorFront) <= 1.2f;
                _prompt.gameObject.SetActive((atDesk || atPedestal || atDoor || atNursery) && !workshopOpen);
                _prompt.text = atPedestal ? "E : atelier des artefacts" : atDesk ? $"E : parler au {ScientistName}" 
                    : atNursery ? (NurseryOpen ? "Gauche : nurserie" : "Cette porte est fermée à clé") : ChasmOpen ? "Haut : le Gouffre" : "Cette porte blindée est verrouillée";
            }

            // L'appui sur E qui vient de fermer l'atelier ne le rouvre pas.
            bool pressed = InteractInput.PressedThisFrame() && (Workshop == null || Time.frameCount != Workshop.ClosedFrame);
            if (atDesk && pressed)
            {
                Talk();
            }
            else if (atPedestal && free && !workshopOpen && pressed)
            {
                Workshop.Open();
            }
        }

        /// <summary>Parle à la scientifique. Public pour pouvoir le déclencher hors clavier (tests).</summary>
        public void Talk()
        {
            if (Story.IntroQuest.Active && Story.IntroQuest.LegendTold)
            {
                // L'introduction se termine ici : la première légende est confiée, les fragments peuvent mordre.
                Story.IntroQuest.MarkDone();
                _lines = (string[])IntroLines.Clone();
                if (_metBefore) _lines[0] = "Ah, te revoilà ! Tu en fais une tête... Qu'est-ce qui se passe ?";
                _metBefore = true;
                OpenDialog();
                return;
            }

            _metBefore |= Story.IntroQuest.Done;   // partie rechargée : elle te connaît déjà
            Collection.FossilHunt fossils = _progress != null ? _progress.Fossils : null;
            if (fossils != null && _dig != null && (fossils.Step == Collection.FossilStep.Stone || fossils.Step == Collection.FossilStep.Brush))
            {
                _lines = fossils.ReceiveBrush() ? StoneLines : DigAgainLines;
                _metBefore = true;
                _digAfter = true;
                OpenDialog();
                return;
            }

            if (NurseryOpen && fossils.Revived.Count == 0 && !_nurseryTold)
            {
                // Fossile prêt, cuve jamais essayée : elle rappelle la nurserie, une fois par partie lancée.
                _nurseryTold = true;
                _lines = NurseryLines;
                OpenDialog();
                return;
            }

            if (_dig != null && FossilSite.Instance != null && NurseryOpen && fossils.Stones.Count > 0)
            {
                _lines = DepositLines;
                _digAfter = true;
                OpenDialog();
                return;
            }

            System.Collections.Generic.List<string> critterLines = CritterLines();
            if (critterLines != null)
            {
                if (!_metBefore) critterLines.InsertRange(0, FirstMeeting);
                _metBefore = true;
                _lines = critterLines.ToArray();
                OpenDialog();
                return;
            }

            string[] legendLines = LegendLines();
            _lines = !_metBefore ? FirstMeeting
                : legendLines ?? new[] { LaterMeetings[Random.Range(0, LaterMeetings.Length)] };
            if (_metBefore && _progress != null && _progress.HasNet && _progress.Critters.Count == 0)
            {
                // Elle n'a encore rien reçu : elle dit ce qu'elle cherche.
                var more = new System.Collections.Generic.List<string>(_lines) { "Au fait, cette épuisette... Si tu ramasses des petites bêtes, apporte-les-moi ! Je paie une prime pour chaque nouvelle espèce." };
                _lines = more.ToArray();
            }

            _metBefore = true;
            OpenDialog();
        }

        /// <summary>La fouille : l'ammonite du début, ou le plus ancien des blocs de gisement.</summary>
        private void OpenDig()
        {
            Collection.FossilHunt fossils = _progress.Fossils;
            if (fossils.Step != Collection.FossilStep.Cleaned)
            {
                _dig.Open(PraiseFossil);
                return;
            }

            string piece = fossils.Stones[0];
            Collection.PrehistoricSpecies species = FossilSite.Instance.SpeciesOf(piece);
            if (species != null) _dig.Open(() => PraisePiece(species, piece), species, piece);
        }

        /// <summary>Un morceau de gisement est dégagé : complet, le fossile peut aller dans la cuve.</summary>
        private void PraisePiece(Collection.PrehistoricSpecies species, string piece)
        {
            int total = species.Pieces.Count, missing = total - _progress.Fossils.FoundPieces(species.Id, total);
            bool intact = _progress.Fossils.Cleaned.TryGetValue(piece, out int cracks) && cracks == 0;
            var lines = new System.Collections.Generic.List<string>
            {
                intact ? "Pas une fissure, quel travail !" : "Un peu fendu, mais on voit très bien ce que c'est.",
                missing == 0 ? $"Et le fossile est complet : {species.DisplayName} ! Va le ranimer dans la cuve de la nurserie, s'il te reste un bassin."
                    : $"Il manque encore {(missing == 1 ? "un morceau" : missing + " morceaux")} à cette bête. Guette les prochains orages, là où tu as trouvé celui-ci.",
            };
            if (_progress.Fossils.Stones.Count > 0) lines.Add("Et tu as encore un bloc sur toi ! Reparle-moi quand tu veux t'y mettre.");
            _lines = lines.ToArray();
            OpenDialog();
        }

        /// <summary>Le premier fossile est dégagé : ce qu'elle en dit.</summary>
        private void PraiseFossil()
        {
            int cracks = _progress.Fossils.Cleaned.TryGetValue(Collection.FossilHunt.FirstFossil, out int n) ? n : 0;
            _lines = new[]
            {
                "Une ammonite ! Une cousine des calmars, avec une coquille en spirale. Elle nageait ici bien avant les premiers poissons que tu connais.",
                cracks == 0 ? "Et pas une seule fissure ! Tu as la main sûre. Marco aurait été fier de toi."
                    : "Elle a pris un coup ou deux, mais pour une première fois, c'est du beau travail.",
                "Une bête vieille de 180 millions d'années, sur notre plage... Marco savait, j'en suis sûre.",
                "Attends, j'ai une idée un peu folle. Tu vois la porte, là, à gauche ? C'est la nurserie. Marco et moi, on y avait installé une cuve pour ranimer les fossiles. On n'a jamais eu de fossile entier à y mettre...",
                "Aujourd'hui, on en a un. La porte est ouverte : va devant la cuve, et voyons ce qui se passe ! Et garde bien le marteau et le pinceau : chaque orage peut dégager un gisement, ici comme ailleurs.",
                "(Quête terminée : Le secret de Marco.)",
            };
            OpenDialog();
        }

        /// <summary>
        /// Les bestioles du sac : elle les prend toutes, paie les nouvelles et dit un mot de chacune. Null s'il n'y en a pas.
        /// </summary>
        private System.Collections.Generic.List<string> CritterLines()
        {
            if (_progress == null || !Collection.CritterStudy.HasAny(_progress.Bag)) return null;
            Collection.CritterStudy study = _progress.Critters;
            bool firstTime = study.Count == 0;
            Collection.CritterStudy.Delivery delivery = study.Deliver(_progress.Bag, _progress.Wallet);
            var lines = new System.Collections.Generic.List<string>();
            if (firstTime)
            {
                lines.Add("Oh, mais qu'est-ce que tu m'apportes là ? Des petites bêtes ramassées à l'épuisette ! Tout le monde ne jure que par les poissons, personne ne pense à elles.");
                lines.Add("Je les étudie, je les dessine, puis je les rends à la mer. Et le laboratoire te verse une prime pour chaque espèce que je n'ai pas encore vue. Les autres rempliront mon bocal : quand il est plein, j'en tire un appât formidable !");
            }

            foreach (Collection.CaughtFish critter in delivery.New)
            {
                Collection.FishSpecies species = critter.Species;
                lines.Add($"{species.CommonName} ! {species.Description}\n(Prime : +{Collection.CritterStudy.NewReward(species.Rarity)} pièces)");
            }

            if (delivery.Known.Count > 0)
            {
                string jar = delivery.Baits > 0 ? "Le bocal est plein !" : $"Bocal : {study.Jar} / {Collection.CritterStudy.JarSize}";
                lines.Add((delivery.Known.Count == 1 ? $"{delivery.Known[0].Species.CommonName}... Je connais déjà ! Un peu de gelée marine pour mon bocal, et hop, retour à la mer."
                    : $"Et {delivery.Known.Count} bêtes que je connais déjà. Un peu de gelée marine pour mon bocal, et hop, retour à la mer.") + $"\n({jar})");
                if (delivery.Baits > 0)
                {
                    _progress.Baits.Add(Collection.CritterStudy.BaitId, delivery.Baits);
                    lines.Add($"Tiens, voilà {delivery.Baits} appâts du labo ! Les poissons rares en raffolent, quel que soit leur leurre préféré. Accroche-les depuis ton sac.\n(Bocal : {study.Jar} / {Collection.CritterStudy.JarSize})");
                }
            }

            int total = 0, studied = 0;
            foreach (FishingZone zone in NetZones.All())
            {
                System.Collections.Generic.List<string> ids = NetZones.SpeciesIds(zone);
                total += ids.Count;
                studied += study.CountOf(ids);
                if (study.ClaimZone(zone.Id, ids, _progress.Wallet))
                {
                    lines.Add($"Attends, mais... c'était la dernière ! J'ai étudié toutes les bestioles de « {zone.DisplayName} » grâce à toi.\n(Zone complète : +{Collection.CritterStudy.ZoneReward} pièces)");
                }
            }

            if (delivery.New.Count > 0) lines.Add($"Ça nous fait {studied} espèce{(studied > 1 ? "s" : string.Empty)} sur {total}. Reviens me voir dès que tu en as d'autres !");
            return lines;
        }

        private void OpenDialog()
        {
            _index = 0;
            DialogOpen = true;
            PlayerAtDesk = false;
            _openedFrame = Time.frameCount;
            if (Player != null)
            {
                Player.Locked = true;
            }

            _prompt.gameObject.SetActive(false);
            _dialog.SetActive(true);
            ShowLine();
        }

        /// <summary>
        /// Ce que la scientifique dit des légendes en cours : un artefact complet d'abord, sinon des fragments déjà trouvés
        /// (combien il en manque, et où les pêcher). Null si le joueur n'a encore rien trouvé.
        /// </summary>
        private string[] LegendLines()
        {
            if (_progress == null || _fishing == null)
            {
                return null;
            }

            Collection.LegendFish started = null;
            foreach (Collection.LegendFish legend in _fishing.Legends)
            {
                if (legend == null)
                {
                    continue;
                }

                if (_progress.Legends.State(legend.Id) == Collection.LegendState.Complete)
                {
                    return new[]
                    {
                        $"Incroyable… L'artefact « {legend.ArtifactName} » est complet ! Tu as réussi !",
                        "Ces gravures parlent d'un gardien immense qui dort quelque part du côté de "
                        + $"« {ZoneName(legend)} ». L'artefact peut le réveiller.",
                        "Retourne au socle quand tu te sens prêt… et prends ta meilleure canne.",
                    };
                }

                if (_progress.Legends.State(legend.Id) == Collection.LegendState.Summoned)
                {
                    return new[]
                    {
                        $"{legend.Title} est {Collection.LegendGrammar.Agree(legend, "réveillé")} ! Mes instruments s'affolent depuis ce matin.",
                        $"Cherche un grand remous sombre du côté de « {ZoneName(legend)} » : il est marqué en or sur ta carte.",
                        "Lance en plein dedans. Et surtout… ne lâche rien.",
                    };
                }

                if (started == null && _progress.Legends.State(legend.Id) == Collection.LegendState.Collecting
                    && _progress.Legends.Fragments(legend.Id) > 0)
                {
                    started = legend;
                }
            }

            if (started == null)
            {
                // Une légende déjà vaincue : la scientifique s'en souvient.
                foreach (Collection.LegendFish legend in _fishing.Legends)
                {
                    if (legend != null && _progress.Legends.State(legend.Id) == Collection.LegendState.Beaten)
                    {
                        return new[]
                        {
                            $"{legend.Title}, {legend.SizeCm:0} cm… Tout le monde ne parle plus que de ça sur l'île !",
                            "Il paraît que d'autres gardiens dorment ailleurs dans le monde. Mes recherches continuent…",
                        };
                    }
                }

                return null;
            }

            int missing = started.FragmentCount - _progress.Legends.Fragments(started.Id);
            int inHand = _progress.Legends.InHand(started.Id);
            var lines = new System.Collections.Generic.List<string>
            {
                $"Montre-moi ça… Des fragments de l'artefact « {started.ArtifactName} » ! Je n'en croyais pas mes yeux.",
            };
            if (inHand > 0)
            {
                lines.Add(inHand == 1
                    ? "Pose ce fragment sur le socle de pierre, là, à droite : l'artefact se reconstituera morceau par morceau."
                    : $"Tu en as {inHand} en poche. Pose-les sur le socle de pierre, là, à droite : l'artefact se reconstituera morceau par morceau.");
            }

            if (missing > 0)
            {
                lines.Add($"Il t'en manque encore {missing} à pêcher, du côté de « {ZoneName(started)} ». "
                          + "N'importe quelle prise de là-bas peut en remonter un : ouvre l'oeil !");
            }

            return lines.ToArray();
        }

        private static string ZoneName(Collection.LegendFish legend) => legend.Zone != null ? legend.Zone.DisplayName : "sa zone";

        /// <summary>Passe à la réplique suivante (ferme le dialogue après la dernière).</summary>
        public void Next()
        {
            if (!DialogOpen)
            {
                return;
            }

            string full = _lines[_index];
            if (_typed < full.Length)
            {
                _typed = full.Length;   // Espace : toute la réplique d'un coup
                _line.text = full;
                return;
            }

            _index++;
            if (_index >= _lines.Length)
            {
                bool dig = _digAfter;
                CloseDialog();
                if (dig) OpenDig();
                return;
            }

            ShowLine();
        }

        public void CloseDialog()
        {
            _digAfter = false;
            DialogOpen = false;
            _dialog.SetActive(false);
            if (Player != null)
            {
                Player.Locked = false;
            }
        }

        private void UpdateDialog()
        {
            TypeLine();
            // L'appui qui a ouvert le dialogue ne doit pas déjà le faire avancer.
            if (Time.frameCount == _openedFrame)
            {
                return;
            }

            if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
            {
                CloseDialog();
            }
            else if (InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame())
            {
                Next();
            }
        }

        /// <summary>Le texte s'écrit lettre par lettre, comme dans les autres dialogues.</summary>
        private void TypeLine()
        {
            string full = _lines[_index];
            if (_typed >= full.Length) return;
            int before = (int)_typed;
            _typed = Mathf.Min(full.Length, _typed + Time.unscaledDeltaTime * DialogueBox.LettersPerSecond);
            _line.text = full.Substring(0, (int)_typed);
            UI.Talk.Type(ScientistName, full, before, (int)_typed);
        }

        private void ShowLine()
        {
            _typed = 0f;
            _line.text = string.Empty;
            _hint.text = _index < _lines.Length - 1 ? "E / Espace : suite   •   Échap : fermer" : "E / Espace : au revoir";
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Laboratoire - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 14;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Aide du bureau", 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.60f));
            _prompt.text = $"E : parler au {ScientistName}";
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -395f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);

            // Boîte de dialogue en bas de l'écran : cadre de la charte, bandeau au nom de la scientifique.
            Image box = UiFactory.Sliced(root, "Dialogue", _skin != null ? _skin.Panel : null, _skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f, 0.95f));
            _dialog = box.gameObject;
            UiFactory.Place(box.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-90f, 40f), new Vector2(1260f, 250f));
            UiFactory.TitlePlaque(box.rectTransform, _skin, ScientistName, 30, new Vector2(-410f, 125f), new Vector2(360f, 64f), out _);

            _line = UiFactory.Label(box.rectTransform, "Réplique", 30, TextAnchor.UpperLeft, new Color(0.96f, 0.94f, 0.88f));
            _line.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_line.rectTransform, new Vector2(0f, 6f), new Vector2(1130f, 130f));

            _hint = UiFactory.Label(box.rectTransform, "Aide", 22, TextAnchor.MiddleRight, new Color(0.70f, 0.76f, 0.82f));
            UiFactory.Center(_hint.rectTransform, new Vector2(0f, -92f), new Vector2(1130f, 30f));
            _dialog.SetActive(false);
        }
    }
}
