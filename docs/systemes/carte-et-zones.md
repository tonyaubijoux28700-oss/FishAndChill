# Carte, zones et voyage

> Détail du projet, sorti de CLAUDE.md pour l'alléger. À lire quand on travaille sur ce domaine.


- Île de départ sur Tilemaps (`Carte` → `Eau` + `Terre`), générée par `IslandGenerator` (graine fixe,
  96×72 cases, 1 case = 1 unité) via `MapSetup.cs`, appelé par le menu du prototype.
- **Tuiles hors de la scène** : en fin de génération, `Editor/TilemapExport` range les 8 Tilemaps de `Carte` dans
  `Data/Carte_Tuiles.asset` (`World/TilemapStoreData` : palette + suites de cases identiques par ligne, environ 2 Mo) et
  les vide ; la scène pèse ainsi moins de 1 Mo au lieu de 60. `World/TilemapStore` (sur `Carte`, Awake en tout premier)
  les remplit au lancement ; dans l'éditeur il montre des copies cachées « (aperçu) », jamais sauvegardées. Les tuiles
  ne se retouchent donc plus à la main : tout passe par la génération.
- `Terre` est une couche **logique** (renderer désactivé) : une tuile par case de terre.
- **Côtes sans angles (double grille)** : le rendu passe par 3 couches décalées d'une demi-case
  (`Rendu - Lagon`, `Rendu - Sable`, `Rendu - Herbe`) ; chaque tuile lit ses 4 coins (16 masques) et dessine une
  frontière en biseau (`SmoothTerrain`, interpolation bilinéaire, seuil 0,5) avec écume, sable mouillé, lisière.
  Tuiles dans `Art/Tiles/Bords/` (`TransitionArt.cs`, à la taille de la texture de remplissage : 32 px pour l'île
  principale, 16 px ailleurs).
- `WorldMap.IsLand` utilise **le même champ lissé** : on marche et on vise exactement selon la côte dessinée.
  Pour retoucher l'île à la main, peindre sur `Terre` puis relancer le remplissage des couches de rendu
  (à faire : un menu dédié qui ne régénère que le rendu).
- Le joueur ne marche que sur la terre ; le lancer part dans la direction du regard (`PlayerMovement.Facing`)
  et doit tomber dans l'eau (`CastTargeting`). `CameraFollow` sur la caméra, bloquée aux limites de la carte.
- Tuiles pixel art provisoires (16×16, 16 px/unité, filtre Point) dans `Assets/_Project/Art/Tiles/`,
  **redessinées à chaque génération** : pour garder un dessin fait main, le renommer.
- Zone de départ : **Île Mahana** (artificielle, tropicale) avec 16 vraies espèces indo-pacifiques : 13 poissons, 2 crustacés
  (crabe de palétuvier, langouste porcelaine) et 1 reptile (tortue verte) (crustacés, céphalopodes, reptiles et amphibiens de toutes les zones : fiches gardées mais mis de côté pour la plongée). Deuxième fournée (poisson-papillon cocher,
  rouget-barbet à bande jaune, vivaneau à raies bleues, baliste Picasso, poisson-lion radié ; et à Annecy ablette,
  chevesne, tanche, carpe commune, lotte) dessinée dans `ExtraFishArt`.
  Palmiers sur la Tilemap `Décor` (tronc bloquant).
- **Plusieurs zones sur la même grille** : chaque zone est une **région** de `WorldMap` (`SetRegions`, `CurrentRegion`) ;
  `WorldBounds` (caméra, minimap) ne donne que la région actuelle. **Lac d'Annecy** : plan dessiné `World/LakePlan`
  (80×60 cases : montagnes enneigées au nord sur un plateau inaccessible, falaise, cascade animée et torrent franchi par
  une passerelle praticable, lac en trois bassins, presqu'île avec chalet savoyard, îlot et son sapin, rive de galets,
  chemin de terre qui fait le tour, prairie fleurie, forêts de sapins mêlés de hêtres et bouleaux), à `LakeGap` = 200 cases
  à l'est de l'île (au-delà des intérieurs), construit par `MapSetup.BuildLake` dans les mêmes Tilemaps (tout en volume à 32 px :
  sol, eau, falaise, cascade, passerelle, arbres et plantes dans `VolumeLakeArt` ; chalet et montagnes dans `LakeLandmarkArt`). 13 espèces : 11 poissons (`AnnecyFishArt` + `ExtraFishArt`), écrevisse signal et grenouille rieuse
  (`FreshwaterCreatureArt`). Sur place, **pêche seulement** (aquarium et marchand à Mahana).
  **Décor** (`BuildLake`) : roseaux sur la rive au bord de l'eau, nénuphars à 2-4 cases du bord, rochers solides,
  prés fleuris (gentianes, marguerites ; `LakeArt`). **Vie** (`World/AmbientLife`, objet « Vie du lac », dessins
  en volume `VolumeLakeLifeArt` → `Art/Ambient/Lac_*` ; les autres zones gardent `LakeLifeArt` à 16 px) : cygnes et canards qui nagent en eau libre (hors ponton), libellules autour du
  joueur, poissons qui sautent près de lui avec un rond dans l'eau, ombres de nuages qui dérivent ; ne tourne que
  dans sa région (`WorldMap.RegionBounds`), purement décoratif. Calculs dans `AmbientMath` (testés).
  **Habitants du lac** (`Editor/LakeVillageSetup`, dessins `LakeVillageArt` → `Art/Characters/Lac/` ; menu « Installer les
  habitants du lac » pour les reposer sans régénérer la carte) : **Josette** la fromagère derrière son étal, **Camille** la
  peintre devant son chevalet au bout de la presqu'île, **Émile** le berger dans la prairie avec quatre vaches tarines
  (`World/Herd`, une `GrazingAnimal` par bête, testée : broute, regarde, marche ; arrêtée, elle barre le passage) et **Flocon**
  le patou (`Villagers/VillagerDog`, suit son maître, remue la queue près du joueur). On entre dans le chalet. Commandes et tableau : voir
  `batiments-et-progression.md`.
  **Vie de l'île** (même `AmbientLife`, objet « Vie de l'île », `MapSetup.BuildIslandLife`, dessins en volume à 32 px
  `VolumeIslandLifeArt` → `Art/Ambient/Mahana_*` ; l'Atoll et Ha Long les reprennent) :
  raies sous l'eau du lagon (`Swimmer.Order` = -17, sous le sable), bernard-l'ermite qui trottinent sur la plage
  (`_walkers`, toujours à une case de l'eau), papillons, poissons volants (saut long : `_jumpLength`/`_jumpHeight`/
  `_jumpSeconds`), frégate qui traverse le ciel avec son ombre au sol (`_passer`), ombres de nuages.
- **Fleuve Amazone** (3e zone, région 2) : plan dessiné `World/AmazonPlan` (90×64 cases, testé : fleuve qui serpente
  d'ouest en est, rives de vase, **banc de sable pâle** à l'ouest qui le traverse, igarapé au nord franchi par une
  **passerelle** praticable (`AmazonBridgeArea`), bras mort au sud-est couvert de nénuphars Victoria, forêt inondée à l'est,
  **village sur pilotis** autour du ponton avec pirogue et bananiers, **fromager géant** dans sa clairière au nord, chemin
  de terre rouge qui relie tout, jungle dense et mur d'arbres au bord ; plantes posées par le plan dans `Plants`), à
  `AmazonGap` = 20 cases à l'est du lac, construit par `MapSetup.BuildAmazon` (tout en volume à 32 px : eau limoneuse qui coule,
  hauts-fonds, vase, jungle, terre rouge, sable, fougères, Victoria dans `VolumeAmazonArt` ; grands arbres, arbres dans l'eau,
  açaí, bananier, héliconias, grandes feuilles, troncs couchés dans `AmazonTerrainArt`, rendus à l'échelle 2 ; maisons, fromager et pirogue dans
  `AmazonLandmarkArt`). Arbres, palmiers, maisons, fromager et troncs sont solides. `RiverGenerator` n'est plus utilisé. Vie (`BuildAmazonLife`, dessins en volume `VolumeAmazonLifeArt` → `Art/Ambient/Fleuve_*`) : dauphins roses, caïmans, morphos, aras
  avec leur ombre. 14 espèces (table des espèces) : 12 poissons (`AmazonFishArt` : piranha, oscar, pléco,
  discus, tucunaré, tambaqui, arowana, surubim, payara, pirarara, gymnote électrique, arapaïma légendaire), matamata et
  crevette d'Amazonie (`AmazonCreatureArt`). **Étage Amazonie** à l'aquarium (`AmazonTank`) : une grande vitre de 60 cases, du ruisseau au grand fleuve (voir Aquarium).
- **Baie d'Izu** (4e zone, région 3, Japon) : plan dessiné `World/BayPlan` (90×64 cases, testé : mer au sud qui s'enfonce
  en arrondi entre deux caps rocheux, plage de sable volcanique, forêt de pins au nord, ruisseau sorti de la forêt et
  franchi par un **pont rouge** praticable (`JapanBridgeArea`), **sanctuaire** shinto dans l'axe d'une allée de dalles avec
  torii et lanternes, le **mont Fuji** dressé juste derrière lui (13 cases sur 5, collines de pins à son pied, solide),
  **torii dans l'eau** dans le même axe, hameau de deux
  maisons de pêcheurs (la première est la cabane de Chiyo, où l'on entre) et une barque, **onsen** fumant, bambouseraie, érables autour du sanctuaire, cerisiers, pins noirs,
  rochers mariés dans la mer), à `JapanGap` = 20 cases à l'est du fleuve, `MapSetup.BuildJapan` (tout en volume à 32 px :
  mer, eau peu profonde, sable volcanique, mousse et pétales, dalles, terre du chemin et pont rouge dans `VolumeJapanArt` ;
  arbres, lanternes `Lampadaire_ToroPierre` allumées la nuit, rochers et fleurs dans `JapanTerrainArt`, rendus à l'échelle 2 ;
  repères dans `JapanLandmarkArt`). Ponton au
  bout d'un petit chemin, vers le sud. `BayGenerator` n'est plus utilisé. Vie (`BuildJapanLife`, dessins en volume `VolumeJapanLifeArt` → `Art/Ambient/Baie_*`) : canards mandarins, pétales de cerisier, grues du Japon. 14 espèces
  (table des espèces, dessins `JapanFishArt`, crabe-araignée géant dans `JapanCreatureArt`), thon rouge
  légendaire. Salle Japon à l'aquarium (voir Aquarium).
- **Grande Barrière** (5e zone, région 4, Queensland) : plan dessiné `World/ReefPlan` (90×64 cases, testé : mer de Corail
  au sud, **récif frangeant** au large (platier clair, coraux à travers l'eau) et **îlot de sable corallien** avec son
  pandanus ; longue plage de sable blanc de silice, lisière douce ; à l'ouest, **estuaire turquoise aux tourbillons de
  sable** (bras de sable en spirale) d'où remonte une **crique de mangrove** franchie par une **passerelle de planches**
  praticable (`ReefBridgeArea`), panneau « attention crocodiles » (sans texte) au bout ; brousse d'eucalyptus,
  **termitières cathédrales** et acacias dorés ; **forêt tropicale** au nord (grands arbres à contreforts et lianes,
  fougères arborescentes) ; **cap de granit rose** à l'est ; **maison Queenslander** sur pilotis (véranda, auvent rayé,
  toit de tôle rouge, citerne) ; **tour des sauveteurs** et drapeaux rouge et jaune sur la plage ; **barque en alu** ;
  **plateforme de plongée** amarrée sur le récif ; **piste de terre rouge** qui relie tout au ponton), à `ReefGap` = 20
  cases à l'est de la baie, `MapSetup.BuildReef` (tout en volume à 32 px : mer de corail, eau du récif, sable de silice,
  herbe sèche, piste rouge, coraux `Decor/Recif_Corail_*`, passerelle, fleurs et laisse de mer dans `VolumeReefArt` ;
  arbres, termitières, granit et panneau dans `ReefTerrainArt` ; repères dans `ReefLandmarkArt` ; cocotiers de l'atoll en
  haut de plage ; l'atoll a ses propres fichiers de coraux `Decor/Corail_*`, mêmes dessins). Arbres, termitières,
  granit et repères solides, acacias non. `ReefGenerator` n'est plus utilisé. Vie (`BuildReefLife`, dessins en volume `VolumeReefLifeArt` → `Art/Ambient/Recif_*`, papillon = morpho en volume) : tortues de mer sous l'eau,
  kangourous sur la plage, papillons Ulysse, pélicans. **Première zone faite uniquement par la table** : 14 espèces
  dessinées par `FishArchetypes` (poisson-clown, barramundi, saumonée, requin à pointes noires, Napoléon, mérou géant
  légendaire…). Salle Grande Barrière à l'aquarium (voir Aquarium).
- **Atoll des Maldives** (6e zone, région 5, océan Indien) : plan dessiné `World/AtollPlan` (90×64 cases, testé : anneau
  de récif (platier, coraux à travers l'eau) autour d'un grand lagon turquoise, coupé de **3 passes** où entre l'océan
  profond ; pâtés de corail dans le lagon ; **île habitée** au nord (plage de sable blanc plus large côté lagon, cocoteraie,
  chemin de sable corallien bordé de **torches de bambou** allumées la nuit, deux grandes **maisons en pierre de corail** chaulée (5 × 5 cases, comme les villas)
  à volets turquoise, l'une sous un toit de feuilles tressées, l'autre sous la tôle rouge, avec muret et joali, frangipaniers
  autour, **bar de plage** sous chaume au bout de la plage est) ; îlot sauvage à l'est, îlot au sud-ouest, langue de sable
  au sud, **banc de sable** et son unique cocotier au milieu du lagon ; **passerelle sur pilotis en T** qui part de la plage,
  praticable (`AtollJetty`, on y pêche), bordée de **6 grandes villas sur l'eau** (5 × 5 cases, toit de chaume centré) à piscine privée ;
  **dhoni** amarré dans le lagon), à `AtollGap` = 20 cases à l'est de la Grande Barrière, `MapSetup.BuildAtoll` (tout en volume à 32 px :
  océan, lagon, sable de corail, végétation, chemin, hibiscus, ipomée et torches dans `VolumeAtollArt` ; coraux, laisse de
  mer et passerelle de `VolumeReefArt` ; cocotiers droits et penchés vers l'eau, frangipanier, veloutier dans
  `AtollTerrainArt` ; repères dans `AtollLandmarkArt`).
  Ponton des voyages au bout du chemin, vers le sud, dans le lagon. `AtollGenerator` n'est plus utilisé. Vie (`BuildAtollLife`, dessins en volume repris de l'île `Mahana_*` et du récif `Recif_TortueDeMer`) : raies et tortues sous l'eau, bernard-l'ermite, papillons,
  poissons volants, frégate. 14 espèces faites par la table (`Zone` = `Maldives` : chirurgien à poitrine blanche,
  poisson-ange empereur, idole des Maures, baliste titan, thon jaune, murène javanaise, requin-tigre légendaire…).
  **Étage Maldives** à l'aquarium (`AtollTank`) : une grande vitre de 60 cases, du récif au grand bleu (voir
  `batiments-et-progression.md`). `LakeGap` passe à 220, et l'intérieur de la maison est au-dessus de celui de la boutique.
- **Côte des Squelettes** (7e zone, région 6, Namibie, **zone qui fait peur**) : plan dessiné `World/SkeletonPlan` (90×64
  cases, testé : Atlantique froid au sud et à l'ouest, longue plage pâle, plaine de graviers du désert, grandes **dunes**
  rouges au nord (solides), **cap rocheux** aux rochers noirs tachés de guano, **lagune salée** derrière la plage, **lit de
  rivière à sec** bordé d'**arbres morts**, **piste de 4x4** jusqu'au ponton ; **cargo échoué** à moitié ensablé (coque
  éventrée, château aux vitres brisées), **chalutier couché** dans les vagues, **squelette de baleine**, **cabane de
  prospecteur** en tôle rouillée et éolienne cassée, fûts et ancre, welwitschias, touffes sèches, os blanchis), à
  `SkeletonGap` = 20 cases à l'est de l'atoll, `MapSetup.BuildSkeleton` (tout en volume à 32 px : eau, sable, graviers, lit à sec, piste, touffes et os dans `VolumeSkeletonArt` ; décor `SkeletonTerrainArt` ;
  repères `SkeletonLandmarkArt`). **Réglage sombre** : lumière grise de la zone et brume toujours présente
  (`FishingZone._ambient` / `_minimumFog`, `PrototypeSetup.SetGloom`, voir `jour-nuit-et-minimap.md`), climat très
  brumeux (brouillard 45 %, orages). Vie (`BuildSkeletonLife`, dessins en volume `VolumeSkeletonLifeArt` → `Art/Ambient/Squelettes_*`) : otaries sur la plage et sous l'eau,
  vautours, pas de papillons. 14 espèces faites par la table (`Zone` = `CoteDesSquelettes` : chinchard et pilchard du
  Cap, galjoen, tassergal, thyrsite, courbine du Benguela, merlu du Cap, poisson-sabre, baudroie, requin plat-nez, requin
  cuivre, grand requin blanc légendaire…). **Étage Côte des Squelettes** à l'aquarium (7e étage, `SkeletonTank`) : une grande
  vitre de 60 cases, de la forêt de kelp à l'épave et au large (voir Aquarium). **L'intérieur de l'aquarium est 40 cases sous l'île**
  (`bounds.yMin - 40`) : sa rangée de salles s'allonge à chaque zone sans déborder sur le lac (ne pas décaler `LakeGap` :
  des positions dans le monde peuvent être sauvegardées).
- **Fjords de Norvège** (8e zone, région 7) : plan dessiné `World/FjordPlan` (90×64 cases, testé : un long **fjord**
  d'eau sombre qui entre par le sud et se resserre vers le nord (`CenterAt` / `HalfWidthAt`) jusqu'à son fond arrondi, au
  pied d'une rangée de **falaises de granit enneigées** (pans de 8 cases, solides, `CliffFoot` = 54) d'où tombe une
  **grande cascade animée** (tuile `AnimatedWaterTile` de 3 images sur la couche du décor, devant les falaises) ; sur la
  rive est, le **village** au bord d'une petite **anse** (`FjordPlan.Bay`) : trois **rorbuer** rouges sur pilotis
  au-dessus de l'eau, **église en bois blanc** à flèche, **séchoir à morue**, barques, **chemin de gravier** du ponton à
  l'église avec une branche vers la passerelle ; sur la rive ouest, la **forêt** de sapins poudrés de neige et de
  bouleaux et un **grenier au toit d'herbe** sur pilotis de pierre ; une **passerelle de bois** praticable au fond du
  fjord relie les deux rives (`FjordBridgeArea`, rangée `BridgeRow`) ; rives de galets gris, toundra, blocs de granit au
  lichen, bruyère, plaques de neige au pied des falaises). Ponton des voyages dans l'anse, vers le sud. À `FjordGap` =
  20 cases à l'est de la Côte des Squelettes, `MapSetup.BuildFjord` (tout en volume à 32 px : eau du fjord, eau froide,
  galets, toundra, gravier dans `VolumeFjordArt` ; arbres, rochers, bruyère et neige dans `FjordTerrainArt` ; repères, passerelle, falaises et cascade dans
  `FjordLandmarkArt`). Lumière froide et bleutée (`SetGloom`), climat changeant et pluvieux. Vie (`BuildFjordLife`,
  dessins en volume `VolumeFjordLifeArt` → `Art/Ambient/Fjord_*`) : phoques sous l'eau, macareux sur les galets, pygargue à queue blanche qui plane. 16 espèces faites par
  la table (`Zone` = `FjordsNorvege` : hareng, maquereau, lieu noir, églefin, plie, lompe, lingue, morue, saumon
  atlantique, sébaste du Nord, baudroie commune, calmar veiné, loup de mer, flétan, **crabe royal** mis de côté pour la plongée (dessin du crabe-araignée
  recoloré, `CreatureArt.KingCrab`), **requin du Groenland** légendaire). **Salle des fjords** à l'aquarium (8e étage,
  `AquariumFjordArt`, `FjordTank`, mobilier `AquariumRoomLayout.Fjord`) : cabane de pêcheur en rondins jointés de
  mousse, plancher de pin, bassin d'eau froide aux laminaires, rochers aux algues roses, oursins et étoiles de mer ;
  poêle à bois, tonneau au filet, lampes-tempête. Gardien : le Kraken (voir `legendes.md`). Pas encore d'aurores boréales.
- **Baie d'Ha Long** (9e zone, région 8, Viêt Nam ; **habitants** : `Editor/HaLongVillageSetup`, dessins `HaLongVillageArt` →
  `Art/Characters/HaLong/`, menu « Installer les habitants d'Ha Long », deux buffles `World/Herd` près des maisons, brûle-encens
  du temple ; voir `batiments-et-progression.md`) : plan dessiné `World/HaLongPlan` (90×64 cases, testé : la baie
  d'eau émeraude au sud-est, la terre au nord (`CoastAt`) et une presqu'île de forêt à l'ouest (`WestAt`) ; **10 pitons
  calcaires** dans l'eau (3 formes : aiguille, double sommet, dôme ; encoche d'érosion au ras de l'eau, jungle sur les
  corniches), posés loin de la rive et des passages ; **jonques** aux voiles rouges lattées et **bateaux-paniers** ;
  **village flottant** : plate-forme de planches (`Platform`) et longue **passerelle** depuis la plage (`Walkway`), toutes
  deux praticables et on y pêche (`MapSetup.HaLongWalkways`), deux maisons sur radeaux de bidons bleus (on entre dans la verte), deux cages à
  poissons ; au nord, rangée de **montagnes de calcaire** en dômes couverts de jungle (pans de 8 cases, solides,
  `CliffFoot` = 56) dont l'une s'ouvre sur une **grotte** (`CaveIndex`, stalactites, lanternes rouges) ; **village de la
  rive** : **temple** (đình) au double toit à coins relevés, dragons et perle sur le faîte, deux maisons crépies (jaune,
  bleu pâle) aux toits de tuiles, chemin de terre du ponton au temple, aux maisons et à la passerelle ; banians, arbres de
  la jungle, bambous, bananiers, rochers de calcaire, buissons, fleurs). Ponton des voyages sous le village, vers le
  sud. À `HaLongGap` = 20 cases à l'est des fjords, `MapSetup.BuildHaLong` (tout en volume à 32 px : `VolumeHaLongArt`
  pour l'eau émeraude, l'eau jade du bord, le sable doré, le vert profond, le chemin de terre rouge, le bougainvillier et
  le frangipanier ; passerelle de `VolumeReefArt` ; arbres de jungle, bananier et bambous du fleuve et du Japon dessinés
  deux fois plus fins ; repères `HaLongLandmarkArt` ; banian `HaLongTerrainArt`).
  Climat : brumes et orages. Vie (`BuildHaLongLife`, dessins en volume repris du récif, de l'île et du lac) : tortues de
  mer, bernard-l'ermite, papillons, frégate, poissons qui sautent.
  15 espèces faites par la table (`Zone` = `BaieHaLong` : stromatée argenté, mulet cabot, sigan doré, anchois de Commerson,
  poisson-archer, platycéphale, cohana doré, pagre jaune, crabe nageur bleu, mérou à taches orange, courbine jaune,
  cobia, squille, seiche pharaon, **requin-baleine** légendaire). Salle de la baie à l'aquarium (9e étage). Gardien
  : Long Vuong, le Roi-Dragon (voir `legendes.md`).
- **Banquise** (10e zone, région 9, Arctique canadien) : plan dessiné `World/IcePlan` (64×46 cases, testé), à `IceGap`
  = 20 cases à l'est d'Ha Long, construit par `MapSetup.BuildIce` (`Editor/MapSetupIce.cs`, partie de `MapSetup`). Terrain :
  glace = `Sand`, neige = `Grass` (tuiles de l'île recolorées par `IceArt`). Au sud la côte enneigée (cabane en
  rondins d'Anik et Nuka où l'on entre, inukshuk, rochers, arbustes) ; au centre le camp de pêche (trois cabanes rouge, bleue, jaune, séchoir à poissons,
  feu de camp, caisses, tonneaux ; `IceCampArt` ; habitants, traîneau à chiens, igloo et renard : `IceVillageSetup`) et une polynie ; une crevasse d'eau libre
  traverse la glace d'ouest en est, franchie par une passerelle de planches (`IceBridgeArea`, praticable) ; au nord, une
  épave prise dans la glace et le ponton (vers le nord, au bord de la glace) ; au-delà, l'eau libre et ses icebergs ; des
  traces dans la neige (couche des pavés) relient les lieux. Crêtes de pression solides. **Pêche sur la glace**
  (`World/IceHoles`, logique `IceHoleField`) : pas d'eau devant soi sur la glace, l'action perce un trou à la tarière
  (1,4 s, 1,1 case devant), puis le lancer va droit dans le trou visé (`FishingController.ExtraCastTarget`,
  `NoWaterAhead`) ; 4 trous au plus, ils regèlent au bout de 3 minutes. 13 poissons (`ArcticFishArt`) et 6 bêtes à
  l'épuisette (`ArcticNetArt`). Étage à l'aquarium (10e) : une grande vitre vue sous la glace (voir Aquarium). Flaque de l'épuisette dessinée (`TidePoolArt.IcePool` : gravier sombre, blocs givrés, laminaires, glace au bord et plaques qui flottent) ; sa perle, « de nacre blanche », est la 10e du collier de Chiyo (`PearlLore`, avant celle d'Ha Long). Légende : le Dunkleosteus des glaces (voir `legendes.md`).
  `MapSetup.BuildDock` refuse un ponton vers le côté (la recherche de l'eau ne finirait jamais).
- **Voyage** (`World/ZoneTravel`, `UI/TravelMenu`, objet « Partie ») : un **ponton** par zone (`MapSetup.BuildDock`,
  2 cases × 6, praticable au-dessus de l'eau via `WorldMap._staticWalkable`). **Le même ponton dans toutes les zones**
  (`Editor/DockArt`, style en volume, `Art/Tiles/Ponton.png` et `Ponton_VersLeHaut.png` retourné pour les pontons qui
  partent vers le haut) : planches vernies, poteaux cerclés de corde, main courante de corde, panneau à la rose des
  vents, caisses et tonneau côté rive, bouée, rouleau de corde, taquets et réverbère au bout ; amarré à côté, le
  **voilier** des voyages (`DockArt.Boat`, `Voilier.png`), le même que sur la carte du monde. Sur le ponton, **E** ouvre
  la **carte du monde** (←/→, Espace part, Échap ferme ; le sac ne s'ouvre pas sur le ponton) : fondu au noir, arrivée
  au bout du ponton, zone de pêche (`FishingController.SetZone`), région, minimap (`SetTitle`/`Rebuild`), grand bandeau
  du nom de la zone. Position sur la carte du monde et pays dans `FishingZone` (`_mapPosition`, `_region`).
  **Carte du monde** (`UI/TravelMenu`) : vraie carte en pixel art dessinée au démarrage (280×130, `UI/WorldChart`, testé :
  continents en polygones lon/lat, déserts, toundra, glaces, écume ; projection `ToLonLat`/`FromLonLat` qui place chaque
  zone à sa vraie position, ex. Annecy (6°E, 46°N) = (0,52 ; 0,74)). Vaguelettes, nuages, repères à la couleur de l'eau
  de la zone, onde sur la destination choisie, route en pointillés animés depuis la zone actuelle (chemin le plus court,
  passe par le bord pour traverser le Pacifique), voilier qui navigue jusqu'à la destination (1,5 s) avant le fondu.
  Fiche : barre des espèces découvertes et décompte par rareté.
  Zones fermées : voir « Déroulé du jeu », plus bas. La zone actuelle est
  sauvegardée (`SaveData.Zone` = nom de l'asset de zone) et on y reprend au lancement.
  Nouvelle zone = une région de plus dans `MapSetup`, une destination dans `PrototypeSetup` (`SetDestination`), et la
  zone dans les `_zones` de l'index et du `SaveManager`.
- **Aménagement** (`TownLayout`, appelé par `MapSetup`) : l'aquarium est au **milieu de l'île** (`LandCentroid`, porte une case sous le centre),
  la boutique près du départ. Aménagement **ordonné**, rues droites de 3 cases qui ne se longent jamais (pas de bande d'herbe coincée) : parvis symétrique
  devant l'aquarium, ouvert sur la **grande rue** (est-ouest, jusqu'au laboratoire) ; **allée centrale** dans l'axe de la porte, jusqu'à
  la **rue du port** (animalerie, boutique de vêtements, boutique, maison du sud-est) ; chemin de la plage en face de la boutique ; **route de l'ouest** (cour
  de la maison, maison du nord-ouest) et **route de l'est** avec sa traverse (magasin de cartes, maison du nord-est). Tout est calculé
  depuis les portes des bâtiments (`PavePaths`). Décor de l'aquarium posé en miroir (`Mirror`, variantes imposées), lampadaires
  réguliers au bord des rues (`LightStreets`), à 4 cases minimum les uns des autres. **Petits pavés ronds** à bordure de pierres (`Editor/CobblePavingArt`, motif qui se répète toutes les 4 cases ; tuiles `Editor/CobblePavingTiles` dans un seul asset, `Bords/PavesRonds_Tuiles.asset`, choisies selon la case du monde) sur la couche `Rendu - Pavés` (double grille, bords arrondis) ; menu **Redessiner les pavés de Mahana** pour retoucher le dessin sans régénérer la carte. Décor sur `Décor`
  (`Art/Tiles/Decor/`, en volume à 32 px par case : `VolumeDecorArt`) : haies en touffes arrondies au pied des façades,
  massifs à bordure de pierres, lampadaires de fonte verte, tonneaux et caisses de la boutique, panneau indicateur à
  flèches, buissons en trois touffes, et rochers (`VolumeIslandArt`). Les cocotiers évitent tout ça (`Result.Reserved`).
  **Décor et troncs de cocotiers sont solides** : leur pied (`TownLayout.Footprint` / `PalmFootprint`) est enregistré
  dans `WorldMap._staticObstacles` à la génération ; `CanStandAt` teste la boîte du joueur contre chaque obstacle.
- **Maisons des habitants** (`World/VillagerHouseBuilding`, façades `Editor/VillageFacadeArt` 128×128 px, intérieurs
  `Editor/HomeArt` 288×224 px = 9×7 cases, style en volume) : **trois**, éparpillées aux coins libres de l'île par
  `MapSetup.FindVillagerSite` (départs nord-ouest, nord-est, sud-est ; 14 cases au moins de l'aquarium, 12 des autres
  bâtiments, 22 entre elles), posées par `MapSetup.BuildVillagerHouse` (modèles `VillagerLooks` = 0, 1, 3). On y entre
  comme dans les autres bâtiments ; pièces hors de l'île, espacées de 14 cases (la caméra voit plus haut qu'une pièce de
  7 cases). Pièces au niveau de la maison du joueur (ombre sous le plafond, plinthe, tache de soleil sous une fenêtre ouverte sur la
  mer ou le jardin, lueur du feu sur le parquet). Ce qui bouge est posé par-dessus en deux calques `SpriteLoop`
  (« Animation - Feux », 4 images à 0,14 s ; « Animation - Chat », 6 images à 0,45 s), dessinés par `HomeArt.Animation`
  et enregistrés en `Maison_{modèle}_Feux_{n}.png` / `_Chat_{n}.png` : feu du poêle, vapeur de la bouilloire, lanterne et
  lampe qui vacillent chez le pêcheur ; feu de la cheminée, étincelles, soupe qui bout, bougies et chat qui respire et remue
  la queue dans la chaumière (rien dans la maison pastel). Meubles peints dans le décor, pieds infranchissables (`HomeArt.Obstacles` → `_furniture`), habitants
  debout chez eux la nuit (`HomeArt.Residents`, objets « Habitant id ») :
  - cabane du pêcheur (façade : planches bleues délavées, toit de palmes à faîtage lié, filet à flotteurs sous l'avant-toit,
    volets rouille, casier à crabes, rames, bouée, canne, lanterne de marin, mouette sur le toit ; dedans : murs de planches bleues, poutre à lanterne et poissons séchés, guirlande de filet à flotteurs, rames
    croisées, poêle à bouilloire et tas de bûches, tonneaux, cannes dans un seau, bouée, table à toile cirée au poisson grillé,
    tabourets, tapis tressé, bottes, casier à crabes) ; **le vieux pêcheur** (ciré jaune, bonnet à pompon, barbe grise) ;
  - maison pastel (façade : enduit pêche, tuiles rondes, oeil-de-boeuf, porte en arc sous un fronton, jardinières, ballon,
    seau et pelle, cerf-volant coincé sur le toit, bougainvillée ; dedans : papier peint rayé fleuri et lambris, fenêtre à rideaux roses et
    géraniums, cadres et dessin d'enfant, lampadaire, canapé à coussins et plaid, bibliothèque à globe, carrelage menthe,
    table ronde fleurie au gâteau, jouets : ours, bateau, cubes, ballon) ; **la maman** (robe rouge à
    fleurs, hibiscus) et **l'enfant** (t-shirt rayé) ;
  - chaumière de pierre (façade : moellons variés, lucarne éclairée dans le chaume, porte ronde à pentures, dentelle,
    roses trémières, arrosoir, lierre, chat sur la marche ; dedans : mur de pierres, herbes séchées aux poutres, cheminée voûtée à chaudron, horloge et
    bougeoirs, casseroles de cuivre, jardinière, étagère de confitures, lit à courtepointe et table de nuit, fauteuil à bascule
    et panier à tricot, tapis et chat endormi, balai) ; **la
    grand-mère** (chignon blanc, lunettes, gilet violet).
  Leur vie (balade, retour le soir, dialogues) : voir « Habitants » dans `batiments-et-progression.md`.
  Chaque maison a sa petite cour pavée, un chemin vers le pavé le plus proche
  (`TownLayout.PavePaths`) et un buisson à côté (`DecorateVillagers`).

- **Déroulé du jeu** (`Collection/VoyagePlan`, données `Data/Voyage.asset` écrites par `Editor/VoyageSetup` ; composant
  `World/Voyage` sur « Partie ») : deux verrous.
  - **Le voilier** ouvre les chapitres, il se mérite et ne se paie pas : 1 « le lagon » (Mahana) ; 2 « les premiers voyages »
    (Annecy, Amazone, Izu : 15 espèces à l'aquarium et Tuna vaincue) ; 3 « le grand large » (Maldives, Grande Barrière,
    Squelettes : 55 espèces et une légende du chapitre 2) ; 4 « les mers dangereuses » (Fjords, Ha Long, Banquise : 110 espèces
    et une légende du chapitre 3). Réparé dès que le joueur est libre, avec un grand bandeau (`TravelMenu.Announce`). Quatre
    dessins (`DockArt.Boat(chapitre)`), changés à tous les pontons.
  - **La licence** ouvre une zone pour toujours (`Collection/LicenceBook`) : 400, 1200 ou 3000 pièces selon le chapitre, celle de
    Mahana offerte ; le voyage reste gratuit. Elle s'achète sur la carte du monde, depuis n'importe quel ponton : cadenas doré = à
    vendre (prix, poissons en ombres), cadenas gris et brume = trop loin (ce qu'il manque au voilier). Achetée : le cadenas saute
    et le tampon de la zone tombe (`Editor/LicenceArt`). La grotte de Chiyo suit Ha Long, rien de plus à payer.
  - Les habitants ne commandent que des poissons de zones ouvertes (sinon du lagon de Mahana).
  - Chiffres réglés sur des parties simulées à la canne : chapitre 2 vers 1 h, chapitre 3 vers 2 h 30, chapitre 4 vers 4 h 30.
  - Triche : **Toutes les licences**.
