# Art (généré par code) et table des espèces

> Détail du projet, sorti de CLAUDE.md pour l'alléger. À lire quand on travaille sur ce domaine.

## Art provisoire


- Tout le pixel art actuel est **provisoire** et **redessiné à chaque lancement du menu** du prototype
  (`PixelArt.cs` pour l'écriture/import des PNG) :
  - **Échelle unique** : 16 px par case et caméra orthographique de taille 6 (`MapSetup.CameraSize`), pour qu'un
    pixel du monde ait la même taille à l'écran qu'un pixel de poisson sur la carte de prise (≈ 5,6 px en 1080p).
  - tuiles détaillées 16×16 (`TileArt.cs`) : eau du large et lagon clair près des côtes (`DistanceToLand`),
    **eau du large animée** (`World/AnimatedWaterTile`, une `Tile` qui enchaîne 4 images de houle, `TileArt.DeepWater(variant,
    frame)`, `MapSetup.SaveAnimatedWater` ; île et lac) ; **reflets qui scintillent** sur l'eau autour du joueur
    (`AmbientLife._glint`, `LakeLifeArt.Glint`, ordre -17 donc seulement sur l'eau) ;
    sable (coquillage, étoile de mer), herbe (hibiscus, frangipanier), variantes choisies par `CellHash` ; sur l'île
    principale, sable, herbe, lagon et mer du large animée sont en volume à 32 px (`VolumeGroundArt`, motifs
    périodiques sur 32 px ; houle identique sur les variantes pour se raccorder) ; le lagon s'y fond dans le large sur environ
    trois cases : il s'efface en transparence (`TransitionArt.Style.Fade` / `InnerFade` / `MaxAlpha`, paliers de 1/8 tramés
    en Bayer 4×4) sur une couche `Rendu - Eau moyenne` (ordre -19, `VolumeGroundArt.MidWater`, à 60 % d'opacité) qui
    prolonge le lagon de `MidWaterReach` = 2 cases puis s'efface à son tour ; la houle animée reste visible à travers ;
    cocotiers 80×112 en volume (2,5 × 3,5 cases, `VolumeIslandArt.Palm` : palmes en arcs à folioles pendantes, tronc
    à cicatrices en chevrons, noix de coco ; aussi sur l'Atoll) sur la Tilemap `Décor` en tri individuel, même ordre que le joueur ;
  - tri par profondeur : Renderer2D en *Custom Axis* (0, 1, 0) — plus au nord = dessiné derrière ;
  - pêcheur 16×24, pivot **aux pieds**, 4 directions × 3 images (`CharacterArt.cs` → `Art/Characters/`), animé par `PlayerAnimator`. **Poses de pêche** (`Player/FishingPose`, `CharacterPainter.Fishing`, construites pour le joueur seul par `CharacterSprites.BuildFishing`) : canne tenue, bras levé au début du lancer, moulinet sur deux images (penché en arrière de profil), joie de face pendant la carte de prise et 1,2 s après ; choisies par `Fishing/FishingPoseRules` (testé) et posées par `FishingPrototypeView` sur `PlayerAnimator.Pose`.
    Même style que les poissons : formes rondes éclairées par paliers (`DetailedFish.Shade`), contour sélectif
    partagé (`PixelArt.SelectiveOutline`), ombre douce au sol. Le marchand est dessiné de la même façon
    (`CharacterArt.Merchant`, appelé par `ShopArt.Merchant`). Nouveau personnage = même `Canvas` de `CharacterArt` ;
  - poissons de profil, tête à droite, un par espèce (`FishArt.cs` → `Art/Fish/`), assignés au champ
    `_sprite` de chaque `FishSpecies`. Dessins **détaillés** (≈ 96 px de long) via le moteur paramétrable
    `DetailedFish` (silhouette, dégradé, nageoires, queue, tête, motifs) : profils lissés (Catmull-Rom), corps
    éclairé comme un volume rond (paliers nets, ombres froides, lumières chaudes, reflet), écailles en arcs,
    nageoires à rayons inclinés, pectorales translucides, contour sélectif teinté. Fiches des espèces de l'île dans
    `MahanaFishArt.cs`, Annecy (brochet compris) dans `AnnecyFishArt.cs`, deuxième fournée dans `ExtraFishArt.cs`. Les autres espèces gardent le dessin simple 48×24.
  - Nouvelle espèce = une ligne dans `Data/Especes.csv` (voir Table des espèces) ; pour un dessin plus fidèle, une fiche
    `DetailedFish` d'après l'anatomie réelle du poisson (dessin original, ne jamais recopier une illustration existante).
- Pour remplacer un dessin par un vrai, utiliser un autre nom de fichier, sinon il sera écrasé.
- Le poisson **frétille** sur la carte de prise : `UI/WigglingImage` (image découpée en tranches qui ondulent, tête
  stable, queue qui bat, décalages au pixel du dessin) et `UI/WiggleMath` (testé : vague, sursaut toutes les 2,6 s avec
  petit saut et bascule). Crustacés, reptiles et amphibiens ne font que se balancer.
- **Nouveau record** (`CatchLog.WouldBeRecord`, testé ; `FishingController.LastBeatenRecord`) : une prise plus grande
  que le record de l'espèce (pas la toute première) affiche « Nouveau record ! », la taille gagnée en doré (« 70 cm (+8) »),
  l'ancien record, un tampon doré « NOUVEAU RECORD ! » et des confettis dorés (sans flash ni photo).
- **Éclat sur les écailles** (`UI/ShineSweep`, calculs `UI/ShineMath` testés) : sur les espèces rares, épiques et
  légendaires déjà découvertes, une bande de lumière translucide en biais traverse le dessin (le dessin sert de `Mask`),
  toutes les 3 / 2,2 / 1,6 s ; étincelles dorées sur les légendaires. Carte de prise, fiche et cases du carnet.
- **Bouteille à la mer** (`Fishing/Core/BottleMessage`, testé ; `FishingController.FindBottle`, `_bottleChance` = 5 %) :
  une prise réussie sur 20 est une bouteille (tirée dès le lancer : c'est alors un poisson commun de la zone, en forme de poisson, qui donne sa silhouette et son combat). Avec la pelle du cartographe, une bouteille sur trois contient la carte au trésor de la zone (voir `batiments-et-progression.md`). 10 à 40 pièces, et un message signé : 2 fois sur 3 un indice sur une
  espèce de la zone pas encore pêchée (rareté, heure, taille max, type de leurre, sans la nommer), sinon une anecdote.
  Carte `Fishing/BottleCard` (bouteille de verre qui flotte, message sur papier), à la place de la carte de prise.
- **Photo de prise** (toute première prise de l'espèce seulement, d'après le journal ; une espèce relâchée puis repêchée n'y a plus
  droit, la carte rappelle juste qu'elle manque à l'aquarium ; `CatchCard.AnimateCelebration`) : flash d'appareil photo, bord blanc de
  photo souvenir qui se redresse, tampon rouge « AJOUTÉE AU CARNET ! » qui s'abat en biais, 70 confettis qui tombent
  en tournant (dont la couleur de la rareté).
- Carte de prise : `CatchCard` (dessin du poisson, nom, nom scientifique, taille, rareté en couleur). Le dessin est
  **à l'échelle de la vraie taille de la prise** (`FishDisplayScale`, testé : échelle logarithmique de 8 cm = 32 % à
  150 cm = toute la largeur, proportions gardées, hauteur du cadre jamais dépassée). Même échelle dans l'index (cases et fiche),
  d'après la taille maximale de l'espèce.
- **Charte d'interface** (`UiSkin`, asset `Data/UiSkin.asset`, sprites de `UiSkinArt.cs` générés par `UiSkinSetup`) :
  cadre doré à coins arrondis, case creusée, bandeau de titre, fond d'eau, pierre de rareté, halo. Sprites
  étirables en 9 parties, 25 px/unité (1 pixel = 4 unités d'interface). Construire l'interface avec `UiFactory`
  (`Sliced`, `Label` avec ombre portée, `TitlePlaque`) ; ne plus utiliser de rectangles plats + `Outline`.
  Utilisée par la carte de prise, l'inventaire et le menu du marchand.
- **Police** : Jersey 10 (`Art/Fonts/Jersey10-Regular.ttf`, licence SIL OFL dans `Jersey10-OFL.txt`, à garder),
  champ `_font` de `UiSkin`, rendu *Smooth*. Les tailles passent par `UiFactory.Size` (échelle `_fontScale` = 1,35) ;
  mettre le gras avec `UiFactory.Bold` (pas de faux gras sur une police pixel, il rend les chiffres illisibles).
  Pixelify Sans a été essayée et rejetée (illisible).
- Tests : les espèces de test (`TestFish`) sont en `HideAndDontSave`, sinon Unity les décharge entre deux lancements.


## Table des espèces


- **Toutes les espèces sont dans `Assets/_Project/Data/Especes.csv`** : une ligne par espèce, séparateur `;`, s'ouvre
  dans un tableur (Excel, LibreOffice). Lue par `Collection/SpeciesTable` (testé) → `SpeciesRow`, puis le menu de
  génération crée les `FishSpecies`, remplit les zones (colonne Zone = nom de l'asset de zone : IleMahana, LacAnnecy,
  FleuveAmazone, BaieJaponaise, GrandeBarriere, Maldives, CoteDesSquelettes, FjordsNorvege, BaieHaLong, GrotteHaLong, Banquise), les types de leurres (colonne Appats : naturel, cuillere, ondulante, nageur, souple, surface, jig, turlutte, traine, mouche) et les hameçons (colonne Hamecons : aberdeen, triple, circulaire, forge, texan, mouche), voir `LureRules`. Dernière colonne **Engin** (canne ou épuisette ; vide = canne pour un poisson, épuisette pour le reste, `CreatureKindExtensions.DefaultMethod`). Colonne **Genre** après Engin : « f » pour un nom féminin (accords des messages : « ta perche », « vendue », `Collection/SpeciesGrammar`) ; vide = masculin. Zone `Reserve` = espèces gardées pour plus tard (aucune fiche créée).
  Erreurs de la table (valeur inconnue, nombre mal écrit) affichées dans la console, la ligne est sautée.
- **Espèces préhistoriques** : table à part, `Assets/_Project/Data/Prehistoire.csv` (période, âge, taille, morceaux du fossile,
  description ; trois par zone, 30 en tout). Dessins dans `Editor/PrehistoricArt*`, mêmes identifiants. Lue par `Collection/PrehistoricTable` (testé) ; **FishAndChill → Prototype → Générer les espèces préhistoriques**
  (`Editor/PrehistoricSetup`) redessine tout (`Art/Prehistoire/` : bête ranimée, empreinte vide, un sprite par morceau, bébé et jeune tirés de l'adulte par `Editor/BabyArt`, versions minuscules pour la nurserie), refait les
  fiches `PrehistoricSpecies` (`Data/Prehistoire/`) et les relie au carnet. À relancer après une retouche de texte ou de dessin.
- **Bêtes préhistoriques animées** : chaque bête est faite de pièces qui bougent (nageoires, rames, pattes, tentacules, queue, mâchoire, pupille,
  paupière). Pendant le dessin, `PrehistoricArt.Motion` (`Still`, `Swing`, `Jaw`, `Mouth`, `Gaze`, `EyeMoves`, `Swims` pour un `DetailedFish`, `Body` à la fin)
  range ce qui vient d'être dessiné dans une pièce (`Editor/BeastCutter`) ; hors découpe, ces appels ne font rien. **Après le dernier détail de la tête,
  toujours un `Still`**, sinon il part avec le membre suivant. `Editor/BeastRigSetup` enregistre `Pieces.png` et la fiche `<id>_Mouvement.asset`
  (`Collection/BeastRig`). En jeu : `UI/BeastImage` (15 images par seconde) assemble avec `Collection/BeastPainter` (testé) dans la pose de
  `Collection/BeastMotion` (nage, élan, respiration, clignements et regards au hasard, gueule ouverte sur demande). Bébé et jeune :
  `YoungPainter` rejoue sur l'adulte animé la déformation de `BabyArt` (`YoungShape`) et pose leurs gros yeux par-dessus.
  Toute nouvelle bête doit avoir sa ligne dans `BabyArt.Shapes` (place de l'oeil, couleur, museau), sinon la génération s'arrête.
  Un corps de serpent (`BodyWave.Coil` > 0, Palaeophis) est posé sur une vague qui descend de la tête à la queue sans changer sa
  longueur : `Collection/SerpentCurve` (testé), appliquée par `BeastPainter.Bend` après l'assemblage des pièces.
- Valeurs en français, sans souci des accents : Rarete (commune, peu commune, rare, épique, légendaire), Nature
  (poisson, crustacé, reptile, amphibien, céphalopode, mollusque, échinoderme, cnidaire ou méduse, ver, limule), Forme (ombre sous l'eau : poisson, crabe, langouste, tortue,
  grenouille, poulpe, calmar ou seiche, raie ; un céphalopode sans forme est un poulpe),
  Combat (calme, nerveux, fuyant, rush, lourd), Heure (toujours, jour, nuit), Meteo (vide = par tous les temps, pluie, orage, brouillard, beau ; « pluie » mord aussi
  pendant l'orage). Nombres avec virgule ou point.
  Vitesse, LargeurZone, Reussites, Rates, Prix, Frequence vides = valeurs par défaut de la rareté (`SpeciesTable.Default…`).
- **Bêtes de l'épuisette** (passent avant tout le reste dans `FishArt.Generate`), dessinées en volume d'après les vraies
  espèces, des formes organiques plutôt que géométriques : `CrabArt` (crabes vus de dessus, pinces articulées repliées
  devant), `CrustaceanArt` (homard, langoustes, crevettes, squilles, triops, dessinés tête en haut puis couchés tête à
  droite), `MolluscArt` (coquillages de dessus, escargots de mer de profil, limaces de mer), `EchinoArt` (étoiles,
  oursins aux épines qui rayonnent, concombre de mer), `CephaloArt` (pieuvres en pleine nage, de trois quarts : gros manteau rond en oeuf couché vers le haut à gauche, d'un seul tenant avec la tête, huit bras serrés d'un seul tenant qui filent vers le bas à droite en ondulant et s'enroulent au bout (`SwimOctopus`), aplats sans grain — seuls les motifs comptent, anneaux bleus ou rayures (`Octo.Pattern`) ; celles à toile, parapluie, vampire et dumbo, gardent les bras qui tombent —, calmars de profil en diagonale — manteau trapu vers le haut à droite, nageoire en flèche, bras en éventail vers le bas à gauche —,
  seiches, nautile de profil d'après photo), `OtherNetArt` (méduses de profil, vers, tortues, grenouille, limule,
  lamproie), `NewNetArt` (le deuxième arrivage de 15 bêtes : gammare, moule géante, patelle, ascidie, ormeau, sipuncle,
  lièvre de mer, porcelaines, pipa, tortue de l'Amazone, larve de libellule, sangsue, triton alpestre, hippocampe à
  queue tigrée ; les crabes, crevettes, langouste, oursin et concombre de cet arrivage sont dans leurs fichiers de
  famille). Les bénitiers sont en réserve (dessin pas encore réussi).
  `MoreNetArt` (le lot de décembre 2026, qui remplace 21 coquillages, moules et bêtes immobiles retirés du jeu :
  crevettes arlequin, pistolet, empereur, cardinale et bourdon, méduses-boîte, fantôme géante, crinière de lion, jaune
  d'oeuf et atolla, nudibranches rose de Hopkins et opalescent, lapin de mer, magnapinna, hippocampe pygmée, dragon de mer
  feuillu, axolotl) ; la pieuvre mimétique et le poulpe dumbo sont dans `CephaloArt`. Les anciens dessins des bêtes
  retirées restent dans leurs fichiers mais ne servent plus. Une bête retirée disparaît d'une sauvegarde au chargement.
  `ShrimpArt` passe en premier : les 11 crevettes (bandes rouges et blanches, tigre épineuse, Amazonie, géante d'eau
  douce, tigrée, nordique, arlequin, pistolet, empereur, cardinale, bourdon) sur un même modèle de profil, tête à droite,
  la queue repliée en C ; corps d'un seul tube le long de l'échine, anneaux lus par un trait sombre et un reflet ;
  chaque espèce y pose ses couleurs, son motif (`Style.Pattern`) et ses pinces (petites, longues, grosse, en pétale).
  Leurs anciens dessins (`CrustaceanArt`, `ArcticNetArt`, `MoreNetArt`…) ne servent plus. Squilles, crevette-mante et
  gammare gardent les leurs.
  Les 4 seiches (`CephaloArt.Cuttle`) sont de profil en pleine nage, tête à droite : manteau d'un seul tenant resserré à
  l'arrière, nageoire ondulée tout autour, œil doré à pupille en W, bras serrés en pointe vers l'avant ; `Cu.Scale` et
  `Cu.Stubby` règlent la taille et la longueur.
- **Dessin** : une fiche dessinée à la main dans le code (`MahanaFishArt`, `AnnecyFishArt`, `AmazonFishArt`, `JapanFishArt`,
  `ExtraFishArt`, `CreatureArt`…) reste prioritaire. Sinon, colonne Dessin = silhouette (`FishArchetypes` :
  fuseau, haut, allonge, serpent, rond, disque, poisson-chat) + couleurs `#RRVVBB` (Dos, Flancs, Ventre, Nageoires, Oeil),
  Motif (bandes, points, lignes, marbre, ocelle) + CouleurMotif, Queue (fourchue, croissant, droite, ronde), Extras
  (barbillons, dents, epines, pinnules, adipeuse). Les non-poissons ont besoin d'une fiche à la main.
- **Raies** : dessinées à la main, vues de dessus, tête à droite (`Editor/RayArt` pour la manta, `Editor/StingrayArt` pour
  les raies de fond : relief tiré de la distance au bord du disque, une recette pour toutes les formes), branchées dans
  `CreatureArt.TryGet`. Forme `raie` dans la table : ombre de raie sous l'eau.
  Raie manta, raie léopard, pastenague à points bleus, raie motoro, raie bouclée, torpille noire.
- **Requins** : `Editor/SharkArt` (corps `DetailedFish` sans écailles + ailerons en polygones à bords courbes peints
  par-dessus via `DetailedFish.Overlays`) : aileron rejeté en arrière, queue au lobe haut plus long, fentes branchiales,
  gueule sous le museau, pointes colorées (`Tip`). Tous les requins du jeu y passent ; tête en marteau, barbillons, épines
  du requin dormeur en détails. Requin-baleine (légendaire de la baie d'Ha Long) : tête large, bouche au bout du
  museau, damier de rayures et de taches blanches, crêtes des flancs.
- **Céphalopodes** : `Editor/CephalopodArt` (bras en courbes qui s'affinent et s'enroulent, ventouses, peau marbrée).
  **Curiosités** : `Editor/CuriosityArt` (hippocampe debout en anneaux, poisson-lune).
  **Catalogue des espèces** : menu **FishAndChill → Catalogue des espèces** (`Editor/SpeciesCatalogExport`) écrit
  `docs/catalogue-especes.html`, page autonome (dessins intégrés, non versionnée) de toutes les espèces zone par zone avec
  dessin, noms, rareté, nature, taille, heure et description ; à relancer après un ajout d'espèce.
  **Poissons ajoutés de la liste du propriétaire**, dans le style détaillé des autres (`DetailedFish`) :
  `Editor/NewDetailedFishArt` (marlin bleu et son rostre, poisson-flûte, blobfish au nez mou, poisson porc-épic gonflé
  et ses épines, ranchu et sa bosse, poisson-ruban et sa crête, guppy et sa queue en éventail, carpe koï) ; dans
  `SharkArt` : requin-renard pélagique (queue en fouet), requin-tapis barbu (frange), poisson-scie ; raie-guitare géante
  vue de dessus dans `RayArt.GiantGuitarfish` (d'après photo : museau pointu, bords piquetés de blanc) et requin-tapis barbu vu de dessus (`RayArt.TasselledWobbegong`) ; ranchu d'après photo (blanc nacré, bonnet rouge).
  **Poissons étonnants** (`Editor/OddFishArt`, branché en tête des fiches détaillées de `FishArt.Generate`) : 15 espèces
  réelles aux formes curieuses, ajoutées aux zones les moins remplies (décembre 2026). Banquise : chaboisseau à quatre
  cornes (bosses osseuses sur le crâne), poisson-alligator arctique (cuirasse de plaques), liparis des glaces (gélatineux,
  ventouse), lycode polaire (anguille rayée), grenadier de roche (oeil immense, queue de rat). Baie d'Ha Long :
  périophtalme (yeux sur le dessus, pectorales en bras), plotose rayé (deux bandes blanches, barbillons), poisson-pierre
  (verrues, gueule vers le haut), pégase dragon (ailes, queue en anneaux, museau en tube). Annecy : chabot, épinoche
  (épines libres, gorge rouge), loche franche (six barbillons). Fjords : chimère commune (oeil vert, queue en fouet).
  Amazonie : poisson-feuille, poisson-hachette (ventre en lame).
  **Poissons étonnants et géants rares** (`Editor/WonderFishArt`, juste après `OddFishArt` dans `FishArt.Generate` ;
  quatre requins dans `SharkArt`, la raie arctique dans `StingrayArt` via `CreatureArt`) : 30 espèces de plus, trois par
  zone (décembre 2026). Mahana : poisson-grenouille géant (canne et leurre sur le front), rascasse feuille (voile dorsale),
  voilier (immense voile bleue). Grande Barrière : poisson-chauve-souris (disque haut, nageoires en faux),
  poisson-crocodile (tête plate, oeil en dentelle), thon à dents de chien (crocs visibles). Maldives : poisson-fantôme
  arlequin (nageoires en éventail), poisson-lime à taches orange, requin océanique (pectorales en pagaie à pointes
  blanches). Japon : poisson-pomme de pin (plaques jaunes, lanterne à la mâchoire), poisson-démon (yeux en tourelles,
  doigts libres), requin-lutin (museau en lame, mâchoire projetée). Ha Long : poisson-lézard, poisson-vache à cornes,
  tarpon indo-pacifique (écailles en miroir, filament). Banquise : petite lompe épineuse (boule à cônes, ventouse), raie
  arctique, taimen (queue rouge, croix noires). Côte des Squelettes : requin-pyjama (bandes noires), Saint-Pierre (tache
  noire cerclée, filaments), espadon (épée plate). Fjords : grondin rouge (doigts libres), vieille commune (grosses
  lèvres), requin pèlerin (gueule ouverte, ouïes en collier). Amazonie : poisson-couteau fantôme noir (sans dorsale,
  anneaux blancs), quatre-yeux (oeil coupé en deux), piraiba (barbillons immenses). Annecy : bouvière (bande bleu-vert,
  oeil rouge), perche-soleil (tache de l'ouïe, joues rayées de bleu), sandre (bandes, crocs, dorsale tachetée).
  **Poissons vedettes** (`Editor/VividFishArt` pour les mers chaudes, `VividFishArt.Cold` pour le reste, juste après
  `WonderFishArt`) : 20 espèces faciles à reconnaître, deux par zone (décembre 2026). Mahana : baliste clown,
  poisson-trompette. Grande Barrière : poisson-mandarin (labyrinthe bleu et orange), gaterin arlequin. Maldives :
  chirurgien voilier, gobie de feu. Japon : balaou du Pacifique, béryx long. Ha Long : scatophage tacheté, mérou bossu
  (épique). Banquise : saumon rouge, lompénie tachetée. Côte des Squelettes : sar zèbre, abadèche du Cap. Fjords :
  coquette, orphie. Amazonie : scalaire (voiles dessinées par `Sail`), corydoras panda. Annecy : goujon, black-bass.
  **Plus aucun poisson ne passe par `FishArchetypes`** : chacun a sa fiche (la plupart dans `NewDetailedFishArt`, avec des
  modèles partagés : `Gadoid` pour la famille de la morue, `Clupeid` pour hareng, pilchard et anchois, `Moray`, `Croaker`,
  `Anglerfish`). Beaucoup sont refaits d'après les photos du propriétaire.
  **Relevé de silhouette sur photo** : `Editor/PhotoSilhouette.Measure` lit une photo (PNG ou JPG, fond uni), sépare le
  poisson du fond, retire les nageoires fines (ouverture morphologique) et rend le haut et le bas du corps colonne par
  colonne à la taille du sprite ; on recopie ces mesures dans `Upper`/`Lower`. Une photo WebP se convertit d'abord en PNG
  (décodeur Windows). Quand le museau est placé plus haut que le ventre, `DetailedFish.LowerCanRise` permet au profil
  du bas de passer au-dessus de la ligne du milieu (sinon il est ramené à 0 et le museau sort coupé). Toujours raccorder
  le corps à la queue par un pédoncule qui s'affine (premiers points du profil petits), sinon la jonction paraît coupée.
  Recolorés dans `CreatureArt.TryGet` : seiche pharaon (seiche à larges bras), crabe nageur bleu (crabe de palétuvier),
  squille (crevette d'Amazonie, forme langouste dans la table).
- **Nouvelle espèce = une ligne dans la table**, puis le menu **Générer seulement les poissons** (`PrototypeSetup.GenerateFishOnly`, ~20 s : zones, espèces et catalogue des cartes, sans la scène ; garder la scène de pêche ouverte pour les cartes). Exemples faits uniquement par la
  table, avant d'avoir leur fiche : poisson-ballon à taches blanches, vairon, aimara, murène japonaise.


## Style « en volume »


- Le style choisi pour tout le jeu est celui du **médaillon au poisson** de l'aquarium et des poissons (`DetailedFish`) :
  formes en courbes lissées, chaque pièce éclairée comme un volume rond par paliers (ombres froides, lumières chaudes,
  reflet), matière (tissage, écorce, planches, chaume), ombre portée sous ce qui passe devant, contour sélectif teinté.
- Moteur : `Editor/VolumeCanvas` (`Piece(forme, couleur, bombé, texture)`, formes `Ellipse`/`Capsule`/`Box`/`Union`,
  `Finish`), à **32 px par case** (`VolumeCanvas.PixelsPerUnit`) : deux fois plus fin, même taille à l'écran.
- Déjà passés dans ce style : cocotiers, rochers et façade de la boutique (`Editor/VolumeIslandArt`), intérieur de la
  maison (`Editor/VolumeHouseArt`, même disposition que les obstacles de `HouseBuilding`, rideaux, lambris, lampe, livres),
  intérieur et comptoir de la boutique (`Editor/VolumeShopArt`, 320×224 et 160×44, mêmes limites que `ShopBuilding` :
  voir « Boutique » dans `batiments-et-progression.md`), animalerie et magasin de cartes (outils communs des pièces :
  `Editor/RoomKit`, mur ombré, sol éclairé, fenêtre, tapis, suspensions, plantes ; calques animés posés par
  `MapSetup.LoopLayer`), aquarium en grandes vitres (`Editor/AquariumPanorama*Art`, 1920×360 par étage ; bancs et
  paillasson du hall dans `Editor/VolumeAquariumHallArt`, coraux dans `Editor/VolumeAquariumTankArt`)),
  façades de la maison du joueur et de la tour de l'aquarium (`Editor/VolumeTownArt`), du phare (`Editor/LighthouseFacadeArt`),
  du labo (`Editor/LabFacadeArt`), de l'animalerie (`Editor/PetShopFacadeArt`), des maisons d'habitants
  (`Editor/VillageFacadeArt`), du magasin de cartes (`Editor/CardShopArt`) et de la boutique de vêtements (`Editor/ClothesShopFacadeArt`) : toute l'île principale.
  Décor de l'île aussi (`Editor/VolumeDecorArt` : haies, buissons, massif, lampadaire, tonneau, caisses, panneau).
  Animaux de l'île aussi (`Editor/VolumeIslandLifeArt` : raie, poisson volant, papillon, bernard-l'ermite, frégate).
  Lac d'Annecy entier (`Editor/VolumeLakeArt` : eau calme, galets, pré alpin, chemin, falaise, cascade, passerelle,
  sapin, hêtre, bouleau, roseaux, nénuphars, fleurs ; `Editor/VolumeLakeLifeArt` : cygne, colvert, libellule, poisson qui saute).
  Fleuve Amazone entier (`Editor/VolumeAmazonArt` : sol, eau, fougères, Victoria ; plantes de `AmazonTerrainArt` à l'échelle 2 ;
  `Editor/VolumeAmazonLifeArt` : dauphin rose, caïman, morpho, ara).
  Baie japonaise entière (`Editor/VolumeJapanArt` : mer, eau peu profonde, sable volcanique, mousse, dalles, terre, pont rouge ;
  arbres et décor de `JapanTerrainArt` à l'échelle 2 ; `Editor/VolumeJapanLifeArt` : canard mandarin, grue, pétale ;
  les repères de `JapanLandmarkArt` l'étaient déjà).
  Grande Barrière entière (`Editor/VolumeReefArt` : mer, eau du récif, sable, brousse, piste, coraux, passerelle, fleurs,
  laisse de mer ; `Editor/VolumeReefLifeArt` : tortue, kangourou, pélican ; papillon = morpho en volume ; arbres et
  repères déjà en volume).
  Atoll entier (`Editor/VolumeAtollArt` : océan, lagon, sable, végétation, chemin, hibiscus, ipomée, torche ; coraux,
  laisse de mer, passerelle et tortue du récif ; animaux de l'île en volume).
  Fjords entiers (`Editor/VolumeFjordArt` : eau, eau froide, galets, toundra, gravier ; `Editor/VolumeFjordLifeArt` :
  phoque, macareux, pygargue ; repères et végétation déjà en volume).
  Côte des Squelettes entière (`Editor/VolumeSkeletonArt` : océan, eau laiteuse, sable, graviers, lit à sec craquelé,
  piste, touffes, os ; `Editor/VolumeSkeletonLifeArt` : otaries, vautour).
  Baie d'Ha Long entière (`Editor/VolumeHaLongArt` : eau émeraude, eau jade, sable doré, végétation, chemin de terre
  rouge, bougainvillier, frangipanier ; passerelle du récif, animaux de l'île, du récif et du lac ; pitons et repères
  déjà en volume). Un dessin en volume à 16 px passe à 32 px sans être
  réécrit avec `new VolumeCanvas(largeur, hauteur, 2)` (contours et volumes fins, textures au grain d'origine).
  Personnages : le propriétaire garde le pêcheur actuel à 16 px (deux essais en volume refusés, dont un corps de base
  habillé par couches : « terrifiant »). Sol et mer aussi (`Editor/VolumeGroundArt` : herbe, sable, lagon, mer du large).
  À faire ensuite : les autres zones, une par une.
