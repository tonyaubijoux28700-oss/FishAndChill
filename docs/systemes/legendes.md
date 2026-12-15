# Laboratoire et poissons de légende (boss)

> Détail du projet, sorti de CLAUDE.md pour l'alléger. À lire quand on travaille sur ce domaine.

- **Laboratoire** (`World/LabBuilding`, objet « Laboratoire », façade en volume `LabFacadeArt` : station marine en pierre de taille
  gris-bleu, toit de cuivre vert-de-gris, fronton à oculus au nautile, porte cintrée entre deux lanternes, fenêtres à bocaux,
  anémomètre ; intérieur `LabArt` ; scientifique `CharacterArt.Scientist`) : dans les terres de l'est
  (`FindBuildingSite` autour du centre + 22 cases, `alsoAvoid` = boutique et maison), cour pavée, chemin et décor
  (`TownLayout.DecorateLab`), icône sur la minimap. Intérieur 13×8 à `bounds.xMax + 20, yMin + 20` (au-dessus de la
  maison) : aquarium d'étude, étagères à bocaux, carte, affiche du poisson de légende, bureau, socle de pierre et plante
  (sprites à part, obstacles dans `LabBuilding`). **Vie** (`World/LabLife`, objet « Vie du laboratoire », dessins
  `LabArt.TankFish` / `Seaweed` / `Bubble` / `PedestalGlow` → `Art/Buildings/Laboratoire/`, seulement quand le joueur est
  dedans) : poissons qui nagent dans l'aquarium d'étude (queue qui bat, demi-tour), algues qui ondulent, bulles de la
  pompe, lueur du socle qui pulse, scientifique qui se penche sur ses papiers. Devant le bureau, **E** fait parler le **Dr Hina Teva** (boîte de
  dialogue, E/Espace suite, Échap ferme ; `PlayerAtDesk` / `DialogOpen` empêchent le sac de s'ouvrir). Première étape
  des **poissons de légende** (boss) : fragments d'artefact pêchés → artefact complet donné à la scientifique → boss
  invoqué dans sa zone, combat en 3 phases.
- **Labo redessiné et aile des spécimens** : façade de 352 px (`ExteriorWithNursery` : nurserie de 96 px à gauche, voir `batiments-et-progression.md` ; bâtiment principal de 160 px, porte à x = 176, et
  **aile des spécimens** à droite : serre de verre et de fer blanc en berceau où luisent les tubes, sur un muret de pierre,
  plantes en pot ; dessinée avec la façade dans `LabFacadeArt.Exterior`),
  emprise 7,8 cases décalée de 1,5 à droite (`InteriorBuilding._footprintShift`), place réservée plus large
  (`TownLayout.Block`, `FindBuildingSite` halfWidth 7). Pièce du labo élargie à **13×8** (paillasson toujours à x = 5,5,
  `EntranceX`) : enduit bleu des grands fonds, lambris sombre et main courante de laiton, tuyau de cuivre au plafond,
  **tableau noir** où les légendes sont esquissées à la craie (carte du monde punaisée dans le coin), lampe de banquier,
  parquet de bateau avec flaques de lumière, tapis de marin à rose des vents, câble au sol, papiers tombés. Au fond à
  droite, la **porte blindée** (`LabBuilding.SpecimenDoor`, « Haut : salle des spécimens ») mène à la **salle des
  spécimens** (42×12 cases, élargie à 10 tubes pour la 10e légende, `SpecimenOrigin` = 7 cases à droite de la pièce ; `SpecimenLabArt.Room` : panneaux d'acier
  rivetés, tuyaux, câbles, tableaux de voyants, caillebotis, bandes jaunes et noires, sas au milieu du bas pour
  ressortir). La caméra suit la salle où l'on est (`CameraRect`, `InSpecimenRoom`). **10 tubes** (`World/SpecimenTube`,
  un par place, cuve + spécimen + verre dans un `SortingGroup`) : la légende n° i du `FishingController` dans le tube i
  (`PrototypeSetup`), sa bête redressée tête en haut et réduite (`SpecimenLabArt.Specimen` →
  `Art/Buildings/Laboratoire/Specimen_<id>.png`) n'apparaît qu'une fois la légende **vaincue** ; elle ondule, des bulles
  montent, le liquide pulse ; sinon le tube reste vide et sombre. Devant un tube, la plaque s'affiche (nom, espèce,
  taille, zone, ou « ??? »). Une lueur verte pulse au sol devant chaque tube occupé (`_floorGlow`). **Mobilier** (dessins
  `SpecimenLabArt`, pieds et obstacles dans `LabBuilding` : `TableFoot`, `ConsoleFoot`, `CartFoot`, `CratesFoot`,
  `PoolFoot`, `VentSpots`) : table de dissection au squelette géant, console d'analyse à deux écrans (courbe et sonar,
  8 images chacun), chariot de bocaux qui luisent, caisses de transport, bassin de quarantaine où tourne un petit
  poisson, bouches d'aération qui crachent de la vapeur, flaques de liquide, câbles au sol. Voyants qui clignotent,
  écrans qui défilent, vapeur, écrans de console et poisson animés par `World/SpecimenRoomLife`. Animé seulement quand
  on est dans la salle.
- **Poissons de légende** (`Collection/LegendFish`, ScriptableObjects dans `Data/Legendes/`, générés par `LegendSetup` ;
  champ `_legends` du `FishingController`). Premier : **Tuna**, anguille électrique géante de 420 cm de l'île Mahana (espèce de base la
  murène javanaise ; nom de l'anguille géante d'une légende polynésienne), dessin `TunaArt` → `Art/Legendes/Tuna.png` et ses pièces animées (`LegendFish.Rig`, voir « Légendes animées »)
  (`LegendFish.Art`, `KindName`), artefact
  **Idole de corail** en 4 fragments (`LegendArt` : idole en volume, fragments aux cassures dentelées dans le même cadre,
  silhouette ; `Art/Legendes/`). **Fragments** (`FragmentRules`, testé) : dans la zone de la légende, une prise réussie (tirée dès le lancer, combat et silhouette d'un poisson commun)
  sur ≈ 33 (3 %, ≈ 130 prises pour l'artefact) est un fragment, jamais en double, plus aucun
  une fois tous trouvés. Un fragment pêché va **en poche** ; l'artefact n'est complet qu'une fois tous ses fragments
  **posés** au labo, dans l'ordre. Avancée dans `PlayerProgress.Legends` (`LegendProgress`, testé : `Fragments`,
  `Placed`, `InHand`, `PlaceFragment` ; `Collecting` → `Complete` → `Summoned` → `Beaten`), sauvegardée
  (`SaveData.Legends`, avec `Placed`). Carte `Fishing/FragmentCard` (fragment qui flotte et tourne dans un halo,
  artefact en silhouette, phrase du fragment). Onglet **« Reliques »** de l'inventaire (`InventoryHud`, Tab ou
  ←/→ entre « Sac et matériel » et « Reliques », pas d'onglets pendant le choix « sac plein » ; `OpenRelics()` par
  script) : un **coffre ouvert** (`UI/RelicChestPage`, dessin `Editor/RelicChestArt` → `Art/UI/Reliques/Coffre.png`,
  champ `_relicChest` du HUD) : couvercle relevé avec le titre sur une plaque de laiton, fond de velours bordeaux
  creusé d'un emplacement lisse en forme de chaque artefact (sa silhouette teintée, bord clair en bas à droite).
  Les fragments posés y sont en couleur, ceux en poche à demi transparents ; un emplacement vide attend son
  artefact. Une rangée jusqu'à 5 légendes, deux jusqu'à 12, trois au-delà. Souris ou Haut / Bas choisit une relique
  (halo doré) ; l'étiquette en papier à droite donne son nom, sa zone, une pierre par fragment (or = posé, turquoise =
  en poche), l'étape et la suite. Les fragments ne prennent pas de place dans le sac.
  **Atelier des artefacts** (`UI/ArtifactWorkshop`, créé par `LabBuilding`, canvas ordre 15) : **E devant le socle**
  (`LabBuilding.PedestalFront`, `PlayerAtPedestal`). Liste des légendes à gauche (« ??? » tant que rien n'est trouvé),
  artefact **grisé** au centre rempli morceau par morceau, fragments en poche sur le plateau en bas ; **Espace** pose le
  suivant : il s'envole en arc jusqu'à sa place (rotation, rebond), éclair, secousse, étincelles ; le dernier illumine
  l'artefact d'un halo doré. Haut/Bas change d'artefact, E/Échap ferme. Décor (`Editor/WorkshopArt` →
  `Art/UI/Atelier/`, `ArtifactWorkshop.Look` dans le champ `_workshopLook` du `LabBuilding`, 1 pixel = 4 unités) :
  l'établi du labo (bois sombre éclairé par la lampe, tapis de feutre, carnet ouvert où l'atelier pose le croquis de l'artefact choisi (`_sketch`), loupe,
  pinceau, bocal), dalle de pierre gravée pour l'artefact, cases de velours du plateau, fiches de papier épinglées. Par script : `lab.Workshop.Open()`,
  `PlaceNext()`. La scientifique dit combien il en manque, invite à les poser, puis réagit à l'artefact complet.
  Par script : `FishingController.DebugFindFragment()`.
  **Réveil** : artefact complet → Espace dans l'atelier (`ArtifactWorkshop.Summon`) : l'idole tremble, étincelles,
  éclair blanc, bandeau « Tuna s'est réveillé ! », état `Summoned` ; le socle du labo montre le **dernier artefact assemblé** (`LegendProgress.LastAssembled`, sauvegardé dans `LastArtifact`).
  **Remous légendaire** (`World/LegendSpot`, objets « Remous légendaire de l'île » et « … du lac », `MapSetup.BuildLegendSpot`, relié à
  sa légende par `PrototypeSetup`) : visible seulement tant que la légende est réveillée ; eau libre fixe (graine) à
  portée de lancer d'une rive **qu'on rejoint à pied depuis le ponton** (`World/ShoreReach`, partagé avec les coins de pêche :
  jamais au large d'un îlot inaccessible ; la rive retenue est `LegendSpot.Shore`, où « Aller au remous » du menu de test
  pose le joueur), remous en spirale qui tourne et ondes (`Editor/LegendSpotArt` → `Art/Ambient/Remous_*.png`, à 16 px par case, jamais agrandis), ombre géante qui tourne (cachée quand la ligne est
  dedans), gros point doré sur la minimap. Le lancer y va tout seul (visée) ; dedans, c'est la légende qui mord
  (`FishingController.HookedLegend`, attente 5-8 s, ombre géante de 72 px sous le bouchon).
  **Combat de légende** (`Fishing/Core/LegendFight`, testé ; phases `LegendPhase` dans la fiche, `LegendFish.Phases`) :
  phases enchaînées, chacune une jauge `QteChallenge` avec son style (matériel appliqué), pause de 1,3 s entre deux
  (appuis ignorés, titre « Phase N ! »), endurance sur tout le combat ; un échec = elle s'échappe (reste réveillée, on
  retente). Tuna : rush (« Il file se réfugier dans sa grotte ! »), lourd (« Il s'enroule autour du corail et tire ! »),
  nerveux (« Il se tord dans tous les sens ! »). Vue : barre d'endurance au-dessus de la jauge, cri de la phase en grand (du côté
  libre de l'écran), secousse et flash. Victoire : `LegendBeaten`, état `Beaten`, `RewardCoins` (600), carte
  `Fishing/LegendVictoryCard` (la bête en grand, rayons dorés, confettis), le remous disparaît. Par script :
  `FishingController.DebugWinLegendPhase()`. Trophée à l'aquarium et légende dans le carnet : reportés (idée pas encore choisie).
- **Deuxième légende : Bramafan**, écrevisse titan de 380 cm du **Lac d'Annecy** (espèce de base l'écrevisse signal ;
  « qui crie famine » en patois savoyard), même fonctionnement que Tuna de bout en bout. Dessin `Editor/BramafanArt`
  (470×290) → `Art/Legendes/Bramafan.png` et ses pièces animées : de profil, dressé sur ses pattes, armure de bronze sombre fendue et
  verdie par les algues, moules sur le dos, oeil bleu glacé à facettes sous une arcade, deux pinces énormes à dents rondes marquées de
  la tache claire de l'écrevisse signal, queue repliée en éventail.
  Silhouette sous l'eau `BodyShape.Crayfish` (`FishShadowSprites.Crayfish` : pinces qui claquent, pattes qui marchent).
  Artefact **Médaillon des palafittes** (`Editor/MedallionArt`, même cadre 48×64 que l'idole : pendentif de bronze
  verdi, bord perlé, pinces gravées en spirale autour d'une ambre ; 4 quartiers dentelés, haut puis sens horaire).
  Combat : rush (« Il file à reculons d'un grand coup de queue ! »), lourd (« Il plante ses pinces dans les galets du
  fond ! »), nerveux (« Il claque des pinces dans tous les sens ! »), un peu plus dur que Tuna, 800 pièces. Remous dans la
  région 1.
- **Troisième légende : Ipupiara**, payara titan de 340 cm du **Fleuve Amazone** (espèce de base le payara, le
  « poisson-vampire » ; nom tupi d'un monstre des eaux décrit par les premiers voyageurs au Brésil), même fonctionnement
  de bout en bout. Dessin `Editor/IpupiaraArt` (470×290) → `Art/Legendes/Ipupiara.png` et ses pièces animées : de profil, écailles
  d'acier, côtes saillantes et veines rouges, nageoires en ailes de chauve-souris griffues et déchirées, oeil rouge sang, deux crocs géants
  plantés dans la mâchoire du bas qui passent devant le museau gueule fermée (lignes cassées et cuillère rouillée retirées). Silhouette sous l'eau `BodyShape.Payara` (`FishShadowSprites.Payara` :
  corps fuselé, crocs devant le museau, pectorales qui battent, queue fourchue déchirée). Artefact **Grenouille de jade**
  (`Editor/JadeFrogArt`, même cadre 48×64 : amulette-grenouille de pierre verte veinée, pattes repliées gravées, yeux d'or
  qui luisent, cordon tressé dans deux trous ; 4 quartiers dentelés comme le médaillon). Combat : rush (« Il fonce dans le
  courant du fleuve ! »), nerveux (« Il bondit hors de l'eau en secouant la tête ! »), lourd (« Il plonge au fond et tire
  de tout son poids ! »), plus dur que Bramafan, 1000 pièces. Remous « Remous légendaire du fleuve » dans la région 2.
  Esquisses écartées (non branchées) : `MatamataArt` (matamata titan) et `PlecoArt` (pléco titan).
- **Quatrième légende : l'Isonade**, rascasse démon de 400 cm de la **Baie d'Izu** (espèce de base la rascasse marbrée ;
  monstre des légendes de pêcheurs japonais dont la queue hérissée de crochets arrache les marins des barques), même
  fonctionnement de bout en bout. Redessiné par `Editor/IsonadeDemonArt` (470×290) → `Art/Legendes/Isonade.png` et ses pièces
  animées : masque d'os craquelé aux traînées rouges de kabuki, deux cornes annelées, mâchoire du bas énorme à défenses, oeil
  d'ambre à pupille fendue ; écailles rouges et noires, neuf épines venimeuses tendues de voiles déchirées, pectorales en éventail ;
  queue dont chaque rayon finit en gros hameçon de fer rouillé, une rame brisée prise dedans ; corde sacrée shimenawa au cou, avec ses
  papiers pliés qui flottent. L'ancien dessin (`IsonadeArt`) est supprimé. Silhouette sous l'eau `BodyShape.Isonade`
  (`FishShadowSprites.Isonade` : deux cornes devant la tête, pectorales en éventail, cinq rayons finis en hameçons). Artefact **Miroir
  des marées** (`Editor/TideMirrorArt`, même cadre 48×64 : miroir de bronze à manche vu de dos, vert-de-gris, vagues en écailles
  gravées, queue à crochets enroulée autour d'une perle qui luit, manche entouré de soie rouge et gland ; 4 quartiers dentelés). Combat :
  rush (« Sa queue à crochets fouette l'eau ! »), nerveux (« Il hérisse ses épines et se secoue ! »), lourd (« Il se plaque au fond
  comme un rocher ! »), plus dur qu'Ipupiara, 1200 pièces. Remous « Remous légendaire de la baie » dans la région 3.
- **Cinquième légende : Rannamaari**, démon aux mille yeux de 460 cm de l'**Atoll des Maldives** (espèce de base la bécune à
  nageoires noires ; démon de la mer de la légende maldivienne, qui surgissait de l'horizon les nuits de pleine lune
  « comme un navire couvert de lumières » : ici, ces lumières sont des yeux). Redessiné par `Editor/RannamaariDemonArt` (470×290) →
  `Art/Legendes/Rannamaari.png` et ses pièces animées : long corps noir aux reflets violets, deux rangées d'yeux dorés le long des
  flancs qui clignent par groupes (`BeastMove.Spark`), grand oeil à pupille fendue, gueule de poisson-vipère aux crocs de verre, cornes
  noires annelées, crête de rayons aux pointes lumineuses, pectorale et queue en éventails déchirés, barbillon à appât doré.
  L'ancien dessin (`RannamaariArt`, barracuda noir-vert) est supprimé. Silhouette sous
  l'eau `BodyShape.Rannamaari` (`FishShadowSprites.Rannamaari` : corps fin qui ondule, cornes, pectorales en faux, queue
  en croissant, yeux, perle et photophores lumineux). Artefact **Lanterne de corail** (`Editor/CoralLanternArt`, 48×64 :
  cage de branches de corail rouge autour d'une perle qui luit comme la lune, pied de corail mort couvert de cauris,
  deux cauris qui pendent ; 4 quartiers dentelés). Combat : rush (« Ses mille yeux s'ouvrent dans la nuit ! »),
  nerveux (« Ses yeux clignent, il se tord comme un ruban ! »), lourd (« Il plonge vers les abysses de l'atoll ! »),
  le plus dur jusqu'ici, 1500 pièces. Remous « Remous légendaire de l'atoll » dans la région 5. Tube n° 5 de la salle des
  spécimens. La liste de l'atelier des artefacts rapetisse ses fiches au-delà de 5 légendes.
- **Sixième légende : la Guêpe de mer**, méduse-boîte (cuboméduse) géante de 600 cm de la **Grande Barrière**, d'après *Chironex fleckeri*,
  l'animal le plus venimeux de ces eaux (espèce de base le mérou géant, jamais comparée sur la carte de victoire). Elle a remplacé le
  Moha-moha, tortue au long cou, à la demande du propriétaire (une tortue redessinée a été refusée) ; elle garde son identifiant
  `moha-moha` pour que les sauvegardes suivent. Dessin `Editor/SeaWaspArt` (470×290) → `Art/Legendes/GuepeDeMer.png` et ses pièces
  animées : elle nage cloche en avant, cloche carrée de verre bleuté où luisent par transparence les gonades violettes (`BeastMove.Spark`)
  et l'estomac rose, deux grappes d'yeux dorés dans leurs niches, une palette à chaque coin d'où traînent des tentacules annelés. Sa cloche se
  serre vite et se rouvre lentement, et la poussée descend les tentacules (`BodyWave.Pulse`, `Mouth`, `Axis` dans `BeastPainter`).
  Silhouette sous l'eau `BodyShape.SeaWasp` (cloche qui se contracte, gonades et yeux qui luisent, gerbes de tentacules). Artefact
  **Perle de verre** (`Editor/GlassPearlArt`, 48×64 : perle où dort un oeil de méduse, griffe d'argent, filaments de verre perlés ;
  4 fragments : la griffe, deux moitiés de la perle, les filaments). Combat : lourd (« Elle serre sa cloche et plonge au fond ! »), rush
  (« Elle file, ses filaments à la traîne ! »), nerveux (« Ses tentacules fouettent l'eau partout ! »), 1800 pièces. Remous
  « Remous légendaire du récif » dans la région 4. Tube n° 6 de la salle des spécimens, debout, tentacules pendants. Première légende au
  féminin : les messages s'accordent par `Collection/LegendGrammar` (titre en « La … »).
- **Septième légende : Le Naufrageur**, requin scie de 750 cm de la **Côte des Squelettes** (espèce de base le grand requin
  blanc ; créature inventée, morte depuis longtemps, qui s'est rebâti un corps avec les navires coulés et les attire avec une
  fausse lumière, comme les naufrageurs des légendes de marins). Il a remplacé le Spectre des épaves et garde son identifiant
  `spectre-des-epaves` pour que les sauvegardes suivent. Dessin `Editor/WreckSharkArt` (470×290) et pièces animées : crâne et scie
  d'os, coque de planches éventrée d'où sort un feu follet vert (`BeastMove.Spark`), côtes refermées sur la coque, voiles déchirées sur
  des bouts de mât pour nageoires, ancre qui traîne, lanterne pendue devant la gueule. Silhouette sous l'eau `BodyShape.BoneSawShark`
  (`FishShadowSprites.BoneSawShark` : corps fuselé, scie dentée, pectorales en faux, queue en croissant, orbites et
  côtes qui luisent). Artefact **Cloche de l'épave** (`Editor/ShipBellArt`, 48×64 : cloche de navire en bronze, corde
  effilochée dans l'anneau, bandes gravées, vert-de-gris, bernacles et étoile de mer, battant, lueur verte au fond ;
  la cloche étant étroite, elle se casse en 4 morceaux égaux haut / bas et gauche / droite). Combat : nerveux (il fauche de sa scie), rush (toutes
  voiles dehors), lourd (il jette l'ancre), 2500 pièces. Remous « Remous légendaire de la Côte des Squelettes » dans la région
  6. Tube n° 7 : les sept premiers tubes de la salle des spécimens sont pris.
- **Huitième légende : le Kraken**, calmar colossal de 1400 cm des **fjords de Norvège** (espèce de base le **calmar
  veiné**, ajouté pour l'occasion : dessin = calmar colossal réduit et éclairci, `CreatureArt` ; dans les récits des marins
  norvégiens, le Kraken était si grand qu'on prenait son dos pour une île). Choisi parmi trois esquisses (calmar
  colossal, pieuvre des abysses, Kraken des légendes au dos de rocher) ; `Editor/KrakenArt.Draw(v)` garde les trois,
  `Draw()` sert encore de modèle au calmar veiné. Le boss est redessiné par `Editor/KrakenMonsterArt` (470×290) →
  `Art/Legendes/Kraken.png` et ses pièces animées : calmar rouge sang de profil, cicatrices rondes, bernacles, vieux harpon
  planté dans le dos avec sa corde, oeil doré à pupille ondulée sous une arcade, grand bec noir qui claque, huit bras à ventouses
  et deux tentacules à massues griffues (refusés : proue de drakkar dans un bras, corolle de chair à dents autour du bec). Silhouette sous l'eau `BodyShape.Kraken`
  (`FishShadowSprites.Kraken` : manteau, nageoires, yeux qui luisent, bras qui ondulent, tentacules à massues).
  Artefact **Corne des marins** (`Editor/SeaHornArt`, 48×64 : corne d'appel viking en os jauni, trois bagues d'argent
  gravées de runes, lanière de cuir tressé, lueur dorée au fond du pavillon ; cassée en **4 tronçons le long de sa
  longueur**, du pavillon à l'embouchure). Combat : lourd (« Il enroule ses bras autour de la ligne ! »), rush (« Il file
  vers le fond du fjord ! »), nerveux (« Il se débat de ses dix bras à la fois ! »), le plus dur de tous, 3000 pièces.
  Remous « Remous légendaire du fjord » dans la région 7. Tube n° 8 : la salle des spécimens passe à 34 cases et 8 tubes.
- **Neuvième légende : Long Vuong**, le Roi-Dragon de 1600 cm de la **baie d'Ha Long** (« Long Vương » sans accents, la
  police ne les a pas ; espèce de base le **platycéphale**, le « poisson-crocodile » ; selon la légende, un dragon a semé
  les pitons de la baie en frappant la mer de sa queue). Redessiné par `Editor/PearlDragonArt` (572×276) →
  `Art/Legendes/LongVuong.png` et ses pièces animées (voir plus bas). Silhouette sous l'eau `BodyShape.Dragon`
  (`FishShadowSprites.Dragon` : bois de cerf, crinière, moustaches, quatre pattes, pitons ronds sur l'échine, perle et yeux
  qui luisent). Artefact **Tambour de bronze**
  (`Editor/BronzeDrumArt`, 48×64 : tambour ancien couvert de vert-de-gris, étoile et anneaux d'oiseaux gravés sur la
  face, quatre grenouilles sur le bord, vagues gravées sur le fût, deux anses, lueur de jade ; cassé en **4 quarts** :
  haut gauche, haut droit, bas gauche, bas droit). Combat : rush (« Il ondule et file entre les pitons ! »),
  lourd (« Il plonge en spirale vers le fond ! »), nerveux (« Sa queue frappe la mer, la vague se lève ! »), le plus dur de tous, 3500 pièces. Remous « Remous légendaire de la baie d'Ha Long » dans la région 8.
  Tube n° 9 : la salle des spécimens passe à 38 cases et 9 tubes.
- **Dixième légende : Skalugsuak**, requin dormeur de glace de 900 cm, de la **banquise** (10e zone, région 9) : nom inuit du requin du
  Groenland (dans la légende, le premier requin, né d'un linge emporté dans la mer). Espèce de base : le requin dormeur du Pacifique.
  Il a remplacé le Dunkleosteus des glaces, qui faisait doublon avec la bête préhistorique ; il garde son identifiant
  `dunkleosteus-glaces` pour que les sauvegardes suivent. Dessin `IceSharkArt` (470×290) et pièces animées : bloc de glace bleu nuit à
  facettes où l'on voit l'échine, les côtes, deux poissons avalés et un cristal pour coeur, qui bat (`BeastMove.Spark`) ; givre et cristaux
  sur le dos, stalactites dessous, dents en glaçons. Silhouette sous l'eau `BodyShape.SleeperShark` (gros corps en cigare au
  museau rond, petites nageoires, coeur qui luit et bat dans le dos). Artefact : le **Cristal du dégel** (`IceCrystalArt` : gerbe de cristaux où dort une
  dent de requin, coeur qui luit), 4 fragments (un par cristal). Combat : il fonce gueule ouverte, plonge
  sous la banquise, puis se débat dans les éclats de glace. Remous « Remous légendaire de la banquise ». Tube n° 10 : la
  salle des spécimens passe à 42 cases et 10 tubes.
- **Nouvelle légende** : une méthode dans `LegendSetup` (découpe des fragments avec `LegendArt.Cut` /
  `Center` / `Silhouette`), un `BuildLegendSpot` dans la région de sa zone (`PrototypeSetup.RegionOf` relie remous et
  légende). Le menu de test (**FishAndChill → Légendes (test)**) agit sur la légende de la zone où l'on est (sinon Tuna) et
  « Aller au remous » choisit le remous actif.

- **Tempête des boss** (`World/LegendStorm`, sur l'objet « Météo » ; règles `LegendStormMath`, testé) : pour chaque boss réveillé,
  la tempête monte à mesure qu'on s'approche de son remous (rien au-delà de 30 cases, au comble à 6 cases) et pendant
  tout le combat, puis retombe en s'éloignant ou après la victoire. Ciel presque noir et violacé, déluge couché par le
  vent, brume, lanternes allumées même de jour, éclairs toutes les 1 à 3 s, et **vraie foudre dessinée** (`WeatherArt.Bolt`,
  3 tracés, pied = point d'impact) qui frappe souvent le remous, avec une lueur d'impact et une secousse de la caméra
  (`CameraFollow.Shake`). L'en-tête affiche « Tempête ». Le temps de la zone reprend ensuite son cours.

## Légendes animées

Les dix légendes ont été redessinées et animées. Chacune est découpée en pièces
comme les bêtes préhistoriques (`BeastCutter`, `BeastRigSetup.Save` → `Art/Legendes/<Nom>_Pieces.png` et
`Data/Legendes/<Nom>_Mouvement.asset`) et sa fiche a un `Rig`. Alors :

- **Elle surgit pendant le combat** (`Fishing/LegendSurge`, trajectoire `LegendSurgeMath`, testée) : au début de chaque phase,
  elle traverse l'écran en grand (2,3 s), ralentit au milieu gueule ouverte (avec l'effet `SurgeEffect` de sa fiche : éclair blanc pour
  Tuna ; pour le Kraken, nuage d'encre `SurgeCloud` qui noie l'écran puis se déchire avant que la jauge reparte ;
  pour Bramafan, coup de pince qui secoue l'écran et soulève la vase du fond avec une volée de cailloux, même `SurgeCloud` ;
  pour Ipupiara, coup de crocs : écran rouge et deux griffures qui saignent, `FangSlashes` ; pour Skalugsuak, givre qui
  gagne l'écran depuis les bords puis éclate en morceaux, `FrostScreen` ; pour Le Naufrageur, brouillard où
  approche la lueur de sa lanterne, déchiré d'un coup de scie, `FogBank` ; pour Rannamaari,
  nuit où des dizaines d'yeux s'ouvrent deux par deux puis se ferment d'un coup, `WakingEyes` ; pour la Guêpe de mer, filaments
  annelés qui s'abattent du haut de l'écran, s'arrachent et laissent des brûlures rouges, `StingingStrands` ; pour l'Isonade,
  hameçons au bout de cordes qui se plantent dans l'écran puis l'arrachent en lambeaux, `HookTear` ; pour Long Vuong, pitons qui
  jaillissent de la mer, volent en éclats d'un coup de queue, et vague qui balaie l'écran, `KarstWave` ; toutes ces images sont des `ISurgePicture`), son cri écrit à l'opposé de la jauge, puis
  replonge. La jauge attend (`LegendFight.Hold`). Sans `Rig`, le cri s'affiche au-dessus de la jauge comme avant.
- Elle nage sur la **carte de victoire**, et sa carte à collectionner a un dessin réduit (`Art/UI/Cartes/Legendes/`).
- `UI/BeastImage` la redessine dans une tâche à part (trop grande pour être repeinte entre deux images).
- `BeastPart.Carrier` / `Carry` : mâchoire portée par un membre raide (le doigt de la pince au bout du bras de Bramafan).
- `BeastPart.Held` / `Anchor` / `Turn` (`BeastCutter.Hold` / `Release`) : sur un corps de serpent (`SerpentCurve`), pièce portée par l'échine
  sans se courber avec elle : tête, pattes et pitons de Long Vuong. `BodyWave.Neck` : la vague ne commence qu'après la tête.
- Mouvement `BeastMove.Spark` : pièce qui n'apparaît qu'un instant à chaque battement. Pour Tuna (`TunaArt`, 452×216), les veines
  s'allument de la queue à la tête et des arcs claquent entre ses crocs et autour du corps ; tout est allumé sur le dessin fixe.

## Dessins des légendes


- Ce sont de **vrais monstres marins**, pas des poissons, dans le style très détaillé et sombre de `Editor/TunaArt`
  et `Editor/PearlDragonArt` (outils communs dans `Editor/CreatureShapes` : épine dorsale avec repère local pour
  peindre écailles et motifs qui suivent la courbe, tubes qui s'affinent, courbes, polygones, bruit doux `Noise`,
  anneaux `Ring`, nageoires `FinAlong`). Une créature unique et
  cohérente avec sa zone, de plus en plus impressionnante au fil des zones.
- `PearlDragonArt` (572×276) : **dragon vietnamien**, la légende de la **baie d'Ha Long** (Long Vuong, 9e zone). Long corps mince
  de serpent qui ondule vraiment (`SerpentCurve`), écailles de jade sombre dont certaines bordées d'or, ventre en plaques de
  bronze, crête de flammes, queue en gerbe ; grosse tête au museau en volute, bois de cerf couverts de balanes, crinière et
  barbe d'or sombre, deux longues moustaches, langue fourchue, oeil d'ambre ; quatre **pitons de calcaire** couverts de jungle sur le
  dos, et sa **perle** serrée dans la griffe de devant. Il remplace `HaLongDragonArt` (supprimé).
