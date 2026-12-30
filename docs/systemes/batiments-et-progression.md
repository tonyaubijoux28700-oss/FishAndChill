# Bâtiments, progression, interfaces et sauvegarde

> Détail du projet, sorti de CLAUDE.md pour l'alléger. À lire quand on travaille sur ce domaine.


- `PlayerProgress` (objet « Partie ») : `Inventory` (sac, 3 places au départ, `UpgradeCapacity` pour plus tard),
  `AquariumCollection` (un exemplaire par espèce), `Wallet` (pièces). Logique pure testée.
- Triche d'essai : menu **FishAndChill → Triche (test) → +10000 pièces** (raccourci Ctrl + Alt + M, `Editor/CheatMenu`),
  actif seulement en partie en Play mode ; les pièces sont sauvegardées comme de vraies pièces.
- Chaque prise va dans le sac. Sac plein → état `FishingState.BagFull` : 1/2/3 relâche ce poisson du sac
  (`ChooseReplace`), Espace relâche le nouveau (`ChooseRelease`).
- **Maison du joueur** (`World/HouseBuilding`, objet « Maison », façade en volume `VolumeTownArt.PlayerHouse`, 160×160 px : enduit à colombages, toit de tuiles
  rondes, volets bleus, jardinières, et la vie du pêcheur : girouette en poisson, filet à flotteurs sous l'avant-toit, boîte aux
  lettres, bouée, casier, rames ; icône de minimap `HouseArt.Icon`) : celle du vieux Marco, parti de l'île ; **fermée à clé** jusqu'à ce que le conservateur en donne la clé (`IntroQuest.HouseLocked`)
  (`InteriorBuilding.DoorLocked`, message « C'est fermé à clé. » en poussant la porte, `OnDoorClosed`) : il
  la donne une fois l'Introduction terminée. Elle est dans la prairie de l'ouest (`MapSetup.FindBuildingSite` autour du centre - 24 cases), cour pavée et
  chemin jusqu'au chemin principal (`TownLayout`, `DecorateHouse`). Intérieur 9×7 (`VolumeHouseArt` : lit à la taille du pêcheur, chevet
  et lampe, coffre, tapis tissé, table à nappe et chaises, plante, caisse de matériel, bottes ; au mur carte, fenêtre
  sur la mer, applique, trophée ; soleil sur le parquet ; obstacles dans
  `HouseBuilding.SetupInterior`). Devant le lit, **E** fait dormir jusqu'à 7 h la nuit (18 h - 7 h) ou faire
  la **sieste jusqu'à 18 h** le jour (`SleepRules`, testé) : fondu, le pêcheur disparaît et sa **tête endormie**
  (`CharacterPainter.SleepingHead` : son apparence, yeux fermés, sans chapeau) se pose sur l'oreiller sous la couette
  bombée (`Maison_Couette.png`, `VolumeHouseArt.SleeperBlanket`), « Z » qui montent pendant que l'horloge file jusqu'au réveil, puis **sauvegarde**
  automatique et message ; le sac ne s'ouvre pas devant le lit (`HouseBuilding.PlayerAtBed`).
- **Petit aquarium de la maison** (`Collection/HomeTank`, C# pur testé ; vue `UI/HomeTankView` sur « Partie », posée par
  `Editor/HomeTankSetup` ; dessins `HomeTankArt`) : meuble bas à droite contre le mur du fond (`HouseBuilding.TankCabinet`,
  `Maison_PetitAquarium.png`), la table ronde descendue d'autant pour qu'on se tienne devant. Vide au départ, **un seul
  pensionnaire**. Parfois (3,5 %, `FishingController.EggChance`, maison ouverte, aucun oeuf ni dans le sac ni dans le bac)
  la ligne remonte un **oeuf de poisson** (`CaughtFish.Egg`, id « oeuf:zone » dans la sauvegarde) : carte de prise
  ambrée (`CatchCard.ShowEgg`), il prend une place du **sac** (icône `UiSkin.FishEgg`), ne se vend pas, ne part pas à
  l'aquarium ; sac plein, on choisit comme pour un poisson quelle prise relâcher pour le garder (Espace le rend à l'eau). Devant le meuble, **E** ouvre le **gros plan** (vue de 480×270 à ×4, dessin en volume à 960×540 `HomeTankArt.Detail` = 2 : bois veiné, portes à panneaux, roches et herbes estompées au fond, sable à grains, jarre couchée, plante à larges feuilles ; 4 images
  animées, teinté le soir et la nuit ; le sac ne s'ouvre pas là, `HouseBuilding.PlayerAtTank`) : Espace pose l'oeuf sur le
  sable, puis tape sur la vitre (« Toc toc ! », le poisson file se cacher puis revient voir) ; F nourrit (une fois par
  jour, flocons qui coulent et qu'il va manger) ; R (deux fois) relâche ; Échap part. L'oeuf **éclot le lendemain matin**
  (jour de l'aquarium qui change à 6 h, `HomeTank.DayOf`) en un **alevin** (dessin `Alevin_0/1`, espèce cachée) d'une
  espèce au hasard de sa zone (`HomeTank.Hatchable` : poisson de la canne, jamais une légende) ; chaque repas le fait
  grandir (3 repas : adulte, `HomeTank.SizeFactor`), l'espèce se révèle au premier. Dans la pièce, il nage dans le bac
  du meuble. Ne rapporte rien pour l'instant. Sauvegardé (`SaveData.Tank*`).
- **Phare** (`World/Lighthouse`, objet « Phare », façade en volume `LighthouseFacadeArt`, 80×240 px (grille de 64×192 agrandie de 1,25) : phare de granit,
  tour en blocs qui s'affine, bandeau rouge, fenêtres éclairées le long de l'escalier, porte en arc et ses marches, rochers moussus
  et ancre, galerie sur consoles de pierre à balustrade de fer forgé, lanterne à vitres en losanges, coupole de cuivre vert-de-gris
  et girouette ; centre de la lanterne `LighthouseFacadeArt.LanternOffset` ; icône `LighthouseArt.Icon`) : sur la pointe nord (`FindLighthouseSite`),
  pied solide. La nuit (`DayCycleMath.LampLevel`), lanterne allumée (`Light2D`) et double faisceau qui tourne
  (sprite créé en jeu, matériau *Sprite-Unlit-Default*). Maison et phare ont leur icône sur la minimap.
  **Haut du phare** (`World/LighthouseTop`, intérieur posé par `Editor/LookoutSetup.BuildTop`, dessins `LighthouseTopArt`) :
  on monte en poussant vers la porte du phare. Galerie ronde de 10×8 cases vue de dessus (plancher de fonte riveté, en bas la pointe nord
  de l'île et la mer tout autour, animées en 4 images par `World/SpriteLoop` : herbe, chemin, plage, rochers, vagues des tuiles de l'île, eau claire et ressac ;
  balustrade rouge, caisse, cordage, seau), lanterne vitrée au centre et longue-vue sur trépied en haut à
  droite (sprites triés avec le pêcheur). On marche à l'intérieur de la balustrade (bandes marchables) ; on arrive et on
  repart par la trappe de l'escalier, en bas. La galerie est en plein air (`InteriorBuilding.Outdoors`) : pluie, brume, éclairs et ciel
  du dehors y restent (`InteriorBuilding.Sheltered` ne vaut que pour les pièces fermées), et pas de cache autour : la mer remplit l'écran. Devant la longue-vue (`LighthouseTop.PlayerAtScope`, le sac ne s'ouvre pas),
  « E : regarder dans la longue-vue ».
  **Observation en mer** (`UI/LighthouseLookout`, sur « Partie », dessins `Editor/LookoutArt`) :
  on voit d'abord dans la lunette (mer grossie 4 fois, anneau de laiton gradué sur du cuir cousu) ; Espace (clic, A) relève la
  tête vers tout le large (balustrade au premier plan), Gauche / Droite balaient l'horizon, Échap (B) fait reculer. Ciel jour /
  soir / nuit selon l'heure. **Ciel et mer** : shader `Shaders/MerDuPhare` (houle, écume, nuages, lune ou soleil et son chemin de
  lumière) calculé en 960×540 puis affiché en gros pixels, pour les deux vues. Des mouettes passent de temps en temps (pas la
  nuit) ; des rafales de vent filent en traits pâles. La météo suit celle du dehors (`WeatherSystem` : teinte, éclairs, pluie en
  biais, brume ; pas de mouettes sous la pluie). Pur spectacle, sans effet sur la pêche. Événement : **troupeau de baleines à
  bosse** (`World/WhaleHerd`, C# pur) qui entre au bord de la vue et traverse le large : dos, souffle, queue, parfois un saut.
  Une baleine n'avance que sous l'eau. Un premier troupeau peu après l'arrivée, puis un autre toutes les 25 à 55 s. À l'oeil nu, petits
  sprites `Baleine_*_Loin` ; dans la lunette, `UI/SpyglassPainter` les peint point par point (baleine entière tournée et coupée
  à la ligne d'eau, gerbes, gouttes, écume, liseré de lune) en arrière-plan, 20 fois par seconde au plus. Introduction :
  la nuit, tant que `IntroQuest.ShadowDue`, l'**attaque de Tuna** (`World/TunaStrike`, C# pur : instants, chemin, gueule, secousses ;
  couches `TunaArt.StrikeLayer`) commence dès l'ouverture : dix secondes de baleines tranquilles, la mer se vide, une ombre approche, une
  baleine bondit et Tuna surgit dessous, l'attrape en l'air et replonge avec elle ; puis la pensée « (Une baleine entière... D'un
  seul coup !) ». Le regard est fixé sur la scène de 9,8 à 18,5 s ; l'étape est vue dès la morsure (`MarkLegendSeen`), et l'attaque
  recommence si on a reculé avant. D'autres événements viendront (à définir avec le propriétaire).
- **Boutique** (`ShopBuilding`, objet « Boutique », placée dans les terres par `MapSetup.FindShopSite`) :
  infranchissable ; on entre en poussant vers la porte (`PlayerMovement.LastInput`), on sort en redescendant sur
  le paillasson. L'intérieur est une pièce hors de l'île (`_interiorOrigin`, sol ajouté via
  `WorldMap.AddWalkableArea`), la caméra s'y cale (`CameraFollow.SetBoundsOverride`), et quatre caches de la couleur du fond recouvrent ce qui dépasse quand la pièce est plus petite que l'écran. **Pas de pêche dedans**
  (`FishingController.CanFishHere`).
  Intérieur (`Editor/VolumeShopArt`) : fenêtre sur la mer, étagères d'appâts, trophées, râtelier de cannes, bouée et
  guirlande de flotteurs, deux suspensions, plante et tonneau d'épuisettes, tapis à losanges ; devant, vivier d'appâts
  (vairons, crevette et bulles animés : `VolumeShopArt.Animation`, calque « Animation - Vivier ») et table de matériel
  (obstacles `ShopBuilding.BaitTank` / `GearTable`).
- **Marchand** (`UI/ShopMenu`) : E devant le comptoir ouvre d'abord un **choix** en bas de l'écran (bandeau « Le
  marchand », une réplique, boutons « 1. Vendre », « 2. Acheter », « 3. Partir » ; Q / D, 1 2 3 ou souris, Espace / E
  valide, Échap part). « Vendre » ouvre la fenêtre sur la vente seule (pas de rayons), « Acheter » sur les quatre
  vitrines seules (Tab les parcourt) ; Échap ou un clic à côté revient au choix. Grande fenêtre 1520×940 (canvas ordre
  13, joueur `Locked`), cinq rayons en tout : « Vendre » (liste du sac : 1, 2, 3… vend un poisson, V vend tout), puis « Cannes »,
  « Hameçons », « Appâts », « Sacs » en **vitrine** (`UI/ShopShowcase`, objets `ShowcaseEntry`, calculs `ShowcaseMath`
  testés) : un objet à la fois, en grand dans une scène éclairée (fond, socle à coussin de velours, râtelier où la canne
  se tient debout, flèches : dessins en volume `Editor/ShopDisplayArt`, `Art/UI/Vitrine/`, affichés ×3 ; l'objet flotte
  doucement), fiche à droite (nom, effet, état, prix, « Clic ou Espace : acheter / prendre en main / l'accrocher »), vignettes du
  rayon dessous. **Q / D** (touches physiques), ←/→ ou la croix font défiler, 1 à 8 choisit, **Espace** / Entrée / bouton A
  achète. **Tout à la souris** (`ShopMenu.HandleMouse`) : clic sur un rayon, sur un poisson du sac (le vend), sur le
  bouton « Tout vendre (V) » (à côté des pièces, rayon « Vendre » seulement), sur les flèches, les vignettes, l'objet
  ou le bandeau « Clic ou Espace : … » ; molette pour l'objet précédent / suivant ; clic à côté du menu pour sortir.
  Ce qui est survolé s'éclaire en doré (`ApplyHover`, `ShopShowcase.Hover`). Chaque rayon s'ouvre sur l'objet en main (le prochain sac
  pour « Sacs »). Échap/E ferme. Règles dans `FishShop` (testées) : il n'achète que les doublons (espèce déjà dans
  l'aquarium, ou exemplaires en trop : il laisse le plus gros), prix de 80 % à 130 % du `BasePrice` selon la taille.
- **Matériel** (`Scripts/Gear`, données dans `Data/Gear/`, générées par `GearSetup`) : 3 familles (`GearLine`,
  ScriptableObjects) réunies dans `GearCatalog` (l'appât a son propre système, voir Leurres et appâts), chacune avec un niveau 0 gratuit puis 3 améliorations :
  sac (4/5/6 places, niveaux). **Cannes et hameçons = objets à choisir** (pas des niveaux) : on les achète puis on
  équipe celui qu'on veut ; chacun a sa **spécialité** (`GearLevel.WithStats` : curseur, tension, portée du lancer,
  poissons nerveux / rushs / fuyants ; `GearEffects` multiplie canne × hameçon, appliqué par `QteChallenge` et
  `FishingController`). **Chaque canne a un rôle** que les autres n'ont pas, et sa propre construction (`GearArt.RodLarge`
  et `GearArt.Rod` : même courbe pour toutes, mais poignée, moulinet, anneaux et épaisseur différents) : bambou (perche à
  nœuds sans moulinet, plioir en bois ; discrète : touches 20 % plus rapides via `Value2`, ajouté à celui de l'appât
  dans `GearEffects`), légère (brin blanc très fin, petit moulinet ; nerveux ×0,35, zone +20 %, mais tension ×1,5), longue
  (surfcasting, trois brins emmanchés, gros moulinet ; +3 cases, zone +15 %, fuyants ×0,3), lourde (pêche au gros, cardan, anneaux à
  rouleaux, moulinet doré dessus ; 300 p. ; zone +20 %, tension ×0,35, rushs ×1,6 plus espacés, curseur ×0,95 : la meilleure pour les gros et les légendes),
  compétition (carbone, garnitures dorées, moulinet casting ; 900 p. ; zone +30 %, curseur ×0,9, mais tension ×2,2 : la meilleure partout sauf sur les lourds). La **canne en
  main** pendant la pêche (`FishingPrototypeView.RodLooks`) prend les couleurs, l'épaisseur et la longueur de celle équipée. Hameçons : voir « Trois hameçons » plus bas. Possédés dans `GearLoadout` (`Owns`/`Own`/`Equip`/`Cycle`), achat par
  `GearShop.TryBuyItem` / `PlayerProgress.BuyGearItem` (testés), sauvegardés dans `SaveData.GearOwned` (ancienne
  sauvegarde : tout ce qui était sous le niveau atteint est gardé). Marchand : onglets Vendre / Cannes / Hameçons /
  Leurres / Sacs. Inventaire : **R** (physique) change de canne, **F** d'hameçon (gâchettes hautes à la manette). Niveaux du joueur dans
  `PlayerProgress.Gear` (`GearLoadout`), achat par `PlayerProgress.BuyGear` / `GearShop` (testés). Effets calculés par
  `GearEffects` (testé) et appliqués par `FishingController` (QTE, tirage de l'espèce, attente de la touche).
- **Leurres et appâts** (`Scripts/Gear` : `Bait`, `BaitCatalog`, `LureType`, `HookType`, `LureRules`, `LureGuide` ; ScriptableObjects dans
  `Data/Gear/Appats/`, générés par `BaitSetup`, dessins `Editor/LureArt` 48×32 nez à droite, icônes
  `Art/UI/Materiel/Leurre_<id>.png`). **Sept leurres, un rôle chacun** (28 décembre 2026 : il y en avait 21, trop semblables et aux noms
  obscurs) : ver de terreau (gratuit, illimité : communes et peu communes), appât frais (paquet de 10 ; les rares et plus qui aiment
  le naturel), cuillère (chasseurs d'eau douce et d'eau froide), poisson nageur (chasseurs près de la surface, a repris les leurres de
  surface), leurre de fond, leurre du large, mouche. Les leurres sont **réutilisables**. Les identifiants d'origine sont gardés
  (`CrevetteGrise` = appât frais, `Crankbait` = poisson nageur…) ; `LureRules.ConvertOldBait` convertit les anciennes sauvegardes et
  `BaitBag.Restore` additionne les stocks devenus identiques. L'appât frais doit rester **le deuxième de la vitrine** : c'est celui que
  l'introduction fait acheter (`IntroQuest.SecondBait`). **Qui mord à quoi** (`LureRules.Allows`, testé, appliqué au tirage par
  `FishingController.Cast`) : chaque espèce a ses types de leurres et ses hameçons (colonnes Appats et Hamecons de la
  table) ; les **communes** mordent à tout ; les **peu communes et rares** exigent un de leurs types de leurre ; les
  **épiques et légendaires** exigent en plus un de leurs hameçons. Le bon type de leurre attire aussi l'espèce ×3.
  **Le ver de terreau** (appât de départ, `BaitCatalog.Default`) n'attrape **jamais de rare** ni au-dessus
  (`LureRules.Allows`, paramètre `starterBait`). Dans la table, « ondulante » compte comme cuillère, « surface » et « souple » comme
  poisson nageur, « turlutte » comme jig. **Leurre conseillé** pour une espèce : `BaitCatalog.For` (testé), utilisé par le carnet, le
  marchand et la bouteille à la mer. Pas de message au bord de l'eau (refusé par le propriétaire).
  **Trois hameçons** (28 décembre 2026, il y en avait six ; `GearSetup`, ordre = `HookType`) : petit (départ : petits et délicats), triple (60 p.,
  +2 ratés, rushs ×1,3 plus espacés : les chasseurs), gros (240 p., +3 ratés, tension ×0,8 : les géants). Chaque épique ou légendaire en exige
  **un seul** (colonne Hamecons : petit, triple ou gros). Anciennes sauvegardes : `LureRules.ConvertOldHook`, appliqué par `SaveSerializer.Restore`. Anciens appâts
  des sauvegardes convertis (`LureRules.ConvertOldBait`). Possédés et accroché dans `PlayerProgress.Baits` (`BaitBag`,
  testé ; `SaveData.Baits`, `EquippedBait`) ; un lancer consomme une utilisation d'appât naturel, le dernier parti on
  revient au ver de terreau. Marchand : onglet **« Leurres »** (combien d'espèces y mordent, combien restent à trouver, les deux meilleures zones : `LureGuide`). Inventaire : touche physique Q
  (A en AZERTY) ou X manette pour changer. Carnet : encadré avec l'image du bon leurre, l'hameçon exigé, et Espace ou clic pour accrocher les deux (`FishIndex.HookLure`), ou son prix chez le marchand ; affiché même pour les « ??? » ; la bouteille à la mer donne aussi le type.
- **Bestioles pour la Dr Hina Teva** (`Collection/CritterStudy`, logique pure testée) : une bestiole (`CaughtFish.IsCritter`) prend une
  place dans le sac. Sac plein : la flaque se ferme et l'écran habituel propose quoi relâcher (`FishingController.OfferCritter`,
  événement `CritterOffered`, carte à gauche). Ni l'aquarium (`Deposit`), ni le marchand (`FishShop.IsSellable`, « Pour la Dr Teva »)
  ne les prennent (`CaughtFish.IsFish`) ; le conservateur renvoie au laboratoire. Au laboratoire, `LabBuilding.Talk` les prend
  toutes d'un coup (après la fin de l'introduction et la pierre à fossile, avant les légendes) : prime par espèce nouvelle
  (commune 20, peu commune 40, rare 80, épique 160, légendaire 320) avec sa description du carnet, et 250 pièces par zone complète, une seule fois (`ClaimZone` ; zones listées par `World/NetZones`, grotte
  comprise). Sauvegarde : `CrittersStudied`, `CritterZones`. Quête secondaire « Les bestioles de la Dr Teva »
  (`QuestCatalog.AddCritters`). Les bestioles notées avant ce système doivent être reprises. Les perles de Chiyo dépendent
  toujours du carnet, pas de ce qu'on rapporte.
- **Appât du labo** (doublons de bestioles) : une espèce déjà étudiée ne rapporte pas de pièces mais remplit le **bocal** d'Hina
  (`CritterStudy.Jar`, `JarPoints` : 1, 2, 4, 8, 16 de commune à légendaire ; `SaveData.CritterJar`). À 10 points (`JarSize`), elle
  donne 5 appâts du labo, le surplus reste. L'appât (`Bait.LabBait`, `AppatDuLabo`, créé par `BaitSetup`) convient à tous les types
  de leurre, multiplie les rares et plus par 2,5, mais l'hameçon des épiques et légendaires compte toujours ; jamais vendu
  (`Bait.ForSale`) ni trouvé par la poule. Bocal sur le bureau : `World/LabJar`, 11 niveaux dessinés par `Editor/LabBaitArt`, posé
  par `Editor/LabJarSetup` (appelé par `MapSetup`, ou menu **Installer le bocal et l'appât du labo**).
- **Épuisette (pêche à pied, en cours)** : les casiers à crustacés ont été retirés. Chaque espèce a un **engin**
  (`Collection/CatchMethod` : canne ou épuisette, colonne Engin de la table, `FishSpecies.Method`).
  `PrototypeSetup.CreateOrUpdateZone` range les espèces de la canne dans `FishingZone.Species` (carnet, aquarium,
  demandes des habitants, tirage de la canne) et celles de l'épuisette à part dans `FishingZone.NetSpecies` : 69 espèces
  (crustacés, coquillages, oursins, étoiles, méduses, vers, tortues, grenouille, limule, lamproie), 5 à 10 par zone, de
  commune à légendaire (les bêtes du large). Elles ne vont pas à l'aquarium : elles sont pour la Dr Hina Teva. La canne ne les attrape jamais
  (`FishingController.Cast`). Le calmar veiné (Kraken) et l'écrevisse signal (Bramafan) restent l'espèce de base de leur
  légende. Dessins validés (`Editor/TidePoolArt`) : l'épuisette, les bulles, la flaque de Mahana et une seule bestiole
  sous l'eau pour toutes les espèces (`Critter`).
  **Mini-jeu** (`UI/TidePoolGame` sur « Partie », installé par `Editor/NetSetup` ; menu **Installer l'épuisette** pour la
  scène ouverte ; règles pures testées `Fishing/Core/NetRules`) : face à un coin à bulles à moins de 4,8 cases, invite
  « Espace : sortir l'épuisette » ; l'action ouvre la flaque au lieu de lancer (`FishingController.BeforeCast`).
  Flaque 320×192 affichée ×4 (fenêtre de presque tout l'écran), 5 bestioles tirées dans `FishingZone.NetSpecies` (fréquences, heure), plus grandes et plus
  plus dures à garder quand elles sont rares (`NetRules.Scale`). **« Coince-la »** (choisi le 21 décembre 2026 sur trois prototypes
  jouables, à la place du coup d'épuisette et des anneaux de remontée) : l'épuisette suit vite la souris, le stick ou ZQSD,
  et un contour blanc montre la bête visée. **Maintenir** l'action (clic, Espace, A) plonge le filet : un cercle se remplit
  autour de la bête tant qu'elle reste dessous (`NetRules.Progress`, `HoldSeconds` : 0,8 s pour une commune à 2,2 s pour une
  légendaire, x1,3 pour celles qui s'enfouissent ; il se vide hors du filet). Elle se débat pour sortir
  (`TidePoolGame.Struggle`, `NetRules.StruggleSpeed`) : crabes et crustacés louvoient, la lamproie et les vers filent par
  à-coups, le céphalopode lâche son encre à mi-cercle et saute plus loin, coquillages et oursins traînent ; plus rare = plus
  vite. Plongé, le filet est freiné (`NetRules.DiveSpeed`, 90 px/s) : il faut la suivre. Lâcher l'action ou dépasser
  3,2 s relève le filet : elle file se cacher. La plongée effraie les autres bêtes proches (rocher, encre, sable).
  **3 plongées, une seule prise par flaque.** Sans prise, la flaque se ferme toute seule 2,5 s après la fin (un clic la ferme tout de suite). Dessin du filet (`TidePoolArt.Landing`, 60×60 dans l'eau, 32×32 en icône) : cerceau en D au bord droit devant comme un haveneau, poche à mailles en losange qui se resserrent vers le fond, fourche, long manche en bambou.
  Réussie : une **carte de prise** s'ouvre (`CatchCard.ShowCritter`, la même que pour les poissons : photo et tampon pour une nouvelle
  espèce, record), avec taille (au dixième sous 10 cm), rareté, famille et le nombre de bestioles de la zone au carnet, ou la perle
  trouvée ; Espace, clic ou A ferme la flaque ; la bête est dans le sac. La bête est notée, le coin à bulles se disperse (`FishingSpots.Deplete`) ; ratée : elle s'échappe et la
  flaque s'inquiète, on peut retenter tant qu'il reste des coups. Réactions (`CritterBehaviour`) : crustacés, limule,
  grenouille se cachent sous le rocher le plus proche ; céphalopodes presque invisibles, encre puis réapparition
  ailleurs ; coquillages, oursins, étoiles, méduses s'enfouissent sur place ; les autres filent. Prises notées dans le
  journal (`CatchLog`) et rangées dans le sac ; sans prise, le coin s'épuise (`FishingSpots.Consume`). Échap ou B pour revenir. Les coins
  à bulles montrent la grappe de bulles (`FishingSpots._cluster`, `Art/Ambient/Bulles_*`). **Une flaque par zone** (`TidePoolArt.Pool(zone)`, `Art/UI/Epuisette/Flaque_<zone>.png`), chacune avec sa disposition :
  Mahana (lave, corail, herbiers), Annecy (galets, branche noyée, characées, nénuphars), Amazone (racines, feuilles mortes,
  nénuphars géants), Izu (sable noir, colonnes de basalte, varech, pétales), Grande Barrière (coraux branchu, cerveau,
  table, mou), Maldives (dalles du platier), Côte des Squelettes (côtes et vertèbre de baleine, moules, kelp), Fjords
  (galets, granit à balanes, varech), Ha Long (racines de palétuvier, calcaire, huîtres). Ses cachettes
  (`TidePoolArt.HideSpots`) sont rangées avec elle dans `TidePoolGame._looks` ; la flaque suit la zone de la pêche. **Obtention** : plus vendue ; **Chiyo**, la vieille ama d'Izu, la donne en lui parlant (répliques `VillagerLines.NetGift`,
  `PlayerProgress.ReceiveNet` / `HasNet`, testé ; sauvegardée dans `SaveData.HasNet`, une épuisette achetée avant reste). Sans elle, **les coins à
  bulles n'apparaissent dans aucune zone** (`FishingSpots.Revealed`).
  **Perles du collier de Chiyo** (`Collection/PearlNecklace`, testé ; noms, couleurs et souvenirs dans `PearlLore`, une par
  zone) : quand une prise à l'épuisette complète toutes les bestioles d'une zone au carnet, la perle de la zone brille au fond
  du filet (`TidePoolGame.FindPearl`, une seule fois). En parlant à Chiyo, elle enfile les perles rapportées et raconte un
  souvenir pour chacune, puis dit combien il en manque (`Villager.PearlLines`). Carnet, page Épuisette : la perle au bout de
  la barre de progression (silhouette à l'encre pâle, puis à sa couleur ; « À rapporter à Chiyo » / « Sur son collier »,
  dessinée en jeu par `UI/PearlSprite`). **Boîte à bijoux** (onglet Reliques : la plaque du coffre est un menu déroulant
  « Coffre des reliques / Boîte à bijoux », clic ou Espace / Y ; dessin `Editor/JewelBoxArt`, même format que le coffre) :
  laque noire et coussin de soie indigo creusé d'un seul emplacement en forme de collier (`PearlLore.NecklacePixel`) ;
  perles en silhouette ombrée, puis à demi une fois trouvées, puis à leur couleur une fois enfilées ; l'étiquette donne
  nom, zone et le souvenir de Chiyo (`RelicChestPage.RefreshJewels`). Sauvegarde : `SaveData.PearlsFound` / `PearlsThreaded`.
  **Grotte de Chiyo** (baie d'Ha Long, montagne `HaLongPlan.CaveIndex` ; `World/CaveBuilding`, posée par `MapSetup.BuildCave`) :
  lanternes éteintes (`KarstRange(..., lit: false)`) et entrée trop noire tant que le collier n'a pas ses 10 perles (ou qu'on y est déjà entré : `PearlLore.CaveUnlocked`) (on lit
  une phrase en poussant l'entrée) ; collier complet : Chiyo y envoie le joueur, lanternes allumées, on entre. Salle de
  13×9 cases (`Editor/CaveArt` : grotte de calcaire en volume, draperies de calcite, stalactites en grappes, colonne, stalagmites, rayon de soleil tombant d'une fente du plafond avec lianes et fougères, grande flaque claire au bord et profonde au milieu ; animée en 16 images, `CaveArt.InteriorFrame` posé par `MapSetup.LoopLayer` : l'eau ondule, des gouttes tombent des grandes stalactites et font des ronds, la poussière dérive dans le rayon), intérieur au-dessus de la cabane de
  Chiyo. Au bord de la flaque, Espace sort l'épuisette (`TidePoolGame.UpdateCave`) ; zone **GrotteHaLong** (« Grotte de
  Chiyo », pas une zone du carnet : ses bêtes sont en page 2 de la page Épuisette de la baie d'Ha Long, en « ??? » sans dessin tant que le collier est incomplet, hors de la barre de progression : `FishIndex._cave` / `Secret` ; sans voyage ni perle) : 8 bêtes étranges (`Editor/CaveNetArt`, table des espèces) qui se
  montrent l'une après l'autre (celles déjà au carnet + la suivante, `Collection/CaveRules`, testé), méduse immortelle en
  dernier ; **une prise par jour** (`PlayerProgress.CaveDay`, `SaveData.CaveDay`). **Fin** : à la première méduse immortelle, Chiyo apparaît dans la grotte
  (`CaveBuilding.ChiyoHere`, son portrait près de la flaque) et dit ses adieux (`Villagers/ChiyoEnding.Reveal`, scène écrite
  `DialogueBox.OpenScript`) ; ensuite E près d'elle : une phrase de `ChiyoEnding.Later`. La suite de son histoire viendra
  avec l'histoire du jeu.
- **Bâtiments à intérieur** : base commune `InteriorBuilding` (entrée par la porte, pièce hors de l'île, caméra
  calée, `InteriorBuilding.Occupied` = bâtiment où se trouve le joueur ; pas de pêche dedans). `ShopBuilding` et
  `AquariumBuilding` en héritent. Sites choisis par `MapSetup.FindBuildingSite` (l'aquarium au centre, la boutique à ≥ 14 cases).
- **Habitants** (`Scripts/Villagers`, profils `VillagerProfile` dans `Data/Habitants/`, générés et posés par
  `Editor/VillagerSetup`, objets sous « Habitants ») : **Tavita** le vieux pêcheur (cabane du pêcheur, 7 h - 17 h 30, du
  côté du ponton), **Hinano** la maman et **Manu** son fils (maison pastel, 9 h - 18 h, parvis de l'aquarium ; Manu suit
  sa maman, `_leader`), **Mamie Rose** (chaumière, 10 h - 17 h, devant chez elle), **Chiyo** la vieille ama (baie d'Izu, toujours chez elle : 9e maison
  d'habitant, façade de la première maison de pêcheurs, cabane aux tatamis `HomeArt.AmaHut`, foulard `NpcExtras.Headscarf` ; donne l'épuisette,
  pas de commandes, absente des commandes du journal de quêtes). Dessinés par le même peintre que le
  pêcheur, dans les 4 directions avec le même pas (`CharacterPainter` + `NpcExtras` : barbe, bonnet à pompon, jupe,
  pantalon et bottes, lunettes, fleur dans les cheveux, taille d'enfant ; images faites au lancement par
  `CharacterSprites.Build(look, extras)`). **Leur journée** (`Villager`) : la nuit debout chez eux (« Habitant id » dans
  la maison) ; à l'heure de sortie ils apparaissent devant leur porte, marchent jusqu'à leur coin, s'y baladent (un point
  au hasard dans `_wanderRadius`, une pause, un autre point ; `VillagerSchedule`, testé), puis rentrent à pied le soir.
  **Au lac d'Annecy** : Josette, Camille et Émile (`LakeVillageSetup.Profiles`) vivent au chalet (10e maison d'habitant,
  `LakeVillageSetup.BuildChalet`, pièce `HomeArt.Chalet` : poêle de faïence animé, étagères de fromages, chaudron, échelle vers la
  chambre de Camille, table de la fondue) ; Flocon y dort la nuit dans son panier (`VillagerDog._basket`). Réglages de `Villager` :
  `_doorstep` = porte où disparaître le soir pour un habitant sans pièce à visiter, `_route` = chemin imposé de la porte au coin (Émile fait le tour du lac
  matin et soir), `_focus` = ce qu'ils regardent à l'arrêt, `_whereabouts` = lieu écrit dans le journal. Commandes : poissons
  du lac. **Tableau de Camille** (`Story/LakePainting`, testé, gardé dans `VillagerMemory`) : chaque commande servie le fait
  avancer sur le chevalet (`PaintingEasel`) ; à la 4e, elle l'offre et il apparaît au mur de la maison du joueur.
  **Sur la banquise** (`Editor/IceVillageSetup`, répliques dans `IceVillageSetup.Profiles.cs`, dessins `Editor/IceVillageArt`) : Anik
  pêche au trou ; Siku et son traîneau (`Villagers/DogSled`, circuit `World/SledCourse` tracé par `IcePlan.SledTrack` : tour de
  glace, repos, arrêt net près du pêcheur ; le villageois se laisse porter, `Villager._sled` / `Ride`) ; Nuka bâtit un igloo. Vieux
  husky près du feu (`Villagers/CampDog`), renard polaire qui vole un poisson au séchoir et file quand on approche (`World/SnowFox`,
  logique `World/FoxRaid`). Chaque commande servie monte l'igloo d'un rang (`Story/IglooBuild`, 4 rangs, gardé dans `VillagerMemory` ;
  `World/IglooSite`) ; fini, la nuit il s'éclaire, le camp y veille jusqu'à 1 h puis y dort (`Villager._vigil`, `_vigilDoor`), et le
  reflet de l'aurore ondule sur la glace par temps clair (`World/AuroraSky`, maillage en colonnes). Tenue : `NpcExtras.Parka` et
  `Braids`. Anik et Nuka vivent dans la cabane en rondins (12e maison d'habitant, `IceVillageSetup.BuildLogCabin`, pièce
  `HomeArt.LogCabin` : poêle, établi aux sculptures, lit de fourrures, lampe à huile, animés par `LogCabinLife`), vide les nuits de
  veillée ; Siku disparaît à la cabane bleue (`_doorstep`).
  **En baie d'Ha Long** (`Editor/HaLongVillageSetup`, répliques dans `HaLongVillageSetup.Profiles.cs`) : Mai la marchande
  (`Villager._aboard` : sur l'eau, va et vient de gauche à droite le long de la plate-forme, on lui parle du bord ; sa barque
  `VillagerBoat` la suit et reste amarrée la nuit), Bao le gardien du temple, Nam et Linh les enfants du village flottant (Linh
  suit Nam ; cerf-volant `VillagerKite`, rangé la nuit et sous la pluie ; Nam ne passe pas de commande). Mai, Nam et Linh
  dorment dans la maison flottante verte (11e maison d'habitant, `HaLongVillageSetup.BuildFloatingHouse`, pièce
  `HomeArt.Floating` : fourneau, trappe sur la mer, hamacs, animés par `FloatingLife`) ; Bao disparaît au temple (`_doorstep`). **Fête des lanternes** (`Story/LanternFestival`, testé, gardé dans `VillagerMemory`) : chaque commande
  servie à Ha Long accroche une paire de lanternes sur la passerelle (`World/LanternWalk`) ; aux 5 paires, elles s'allument
  chaque soir et des lanternes-lotus flottent sur la baie.
  **Au bord du fleuve Amazone** (`Editor/AmazonVillageSetup`, répliques dans `AmazonVillageSetup.Profiles.cs`, dessins
  `Editor/AmazonVillageArt`) : Iara, debout dans sa pirogue à côté de son radeau-potager (`_aboard`, pirogue `VillagerBoat`, on
  lui parle depuis la berge), Seu Raimundo son grand-père, devant la maison bleue sur pilotis, et Cauã son petit frère, qui le
  suit (pas de commande). Tous trois dorment dans la maison bleue (13e maison d'habitant, `AmazonVillageSetup.BuildStiltHouse`, pièce
  `HomeArt.Stilt` : fourneau et poêle à farine de manioc, fenêtre où saute un dauphin rose, boutures d'Iara, hamac et arc de Seu
  Raimundo, dessins de colibris de Cauã, perroquet ; animés par `StiltFire` et `StiltSlow`). **Potager flottant**
  (`Story/FloatingGarden`, testé, gardé dans `VillagerMemory`) : chaque commande servie à Iara ou à Seu Raimundo le fait
  pousser d'une étape (radeau nu, manioc, piments, treille au fruit de la passion et pots de fleurs, papayer ; `World/GardenRaft` :
  plantes au vent, radeau qui flotte) ; fini, deux colibris le butinent le jour.
  **Dans les fjords de Norvège** (`Editor/FjordVillageSetup`, répliques dans `FjordVillageSetup.Profiles.cs`, dessins
  `Editor/FjordVillageArt`) : Ingrid la pêcheuse (ciré jaune, bonnet rouge, tresses grises) travaille à son chantier, sur la
  pointe de galets à gauche du ponton ; Sander, son petit-fils, la suit (pas de commande) ; le pasteur Halvor se promène devant
  l'église et y disparaît le soir (`_doorstep`). Ingrid et Sander dorment dans le rorbu rouge près du ponton (14e maison d'habitant,
  `FjordVillageSetup.BuildRorbu`, pièce `HomeArt.RorbuHome` : poêle en fonte, gaufres en coeur, lits clos, flotteurs de verre,
  coffre peint ; animés par `RorbuFire` et `RorbuSlow`) ; sa porte donne sur la plate-forme au-dessus de l'eau, rendue
  praticable depuis la rive (`World/WalkableDeck`). **Barque d'Ingrid** (`Story/BoatRebuild`, testé, gardé dans `VillagerMemory`) : chaque commande servie à Ingrid ou à
  Halvor fait avancer la barque de son père sur ses tréteaux (quille, membrures, premiers bordages, coque fermée, barque
  goudronnée et peinte ; pot de goudron qui fume ; `World/BoatYard`) ; finie, elle fait le tour du fjord sous sa voile carrée
  rayée le jour (tréteaux vides) et revient sur ses tréteaux la nuit.
  **Sur la Côte des Squelettes** (`Editor/SkeletonVillageSetup`, dessins `Editor/SkeletonVillageArt`) : un seul habitant, choix du
  propriétaire : **Naar**, silhouette voilée dont on ne voit jamais le visage, ni les mains, ni les pieds (`NpcExtras.Veil`,
  `CharacterPainter.DrawVeil` ; le pan du voile flotte au vent, `VeilFrames` images), aux phrases courtes et mystérieuses. Le jour
  devant le cargo ; la nuit dans la **cabane du prospecteur** (15e maison d'habitant, `SkeletonVillageSetup.BuildShack`, pièce
  `HomeArt.DarkShack`, `Editor/HomeArt.Shack` : jours comptés dans la tôle, voiles vides, bocaux, lit-caisse, poupée face au coin), seule
  pièce sombre du jeu : `World/CandleRoom` baisse la lumière (`InteriorBuilding.RoomLight`) et une seule bougie, vraie lumière qui
  vacille, éclaire murs et gens, ombres mouvantes. `World/CandleHaunting` (logique testée) tire au hasard des yeux à la fenêtre, qui
  suivent le pêcheur (toutes les 12 à 30 s), et la bougie qui faiblit 2,8 s (toutes les 35 à 80 s) : dans le noir, les yeux, parfois
  deux lueurs dans le voile du milieu et la poupée retournée. **Fanal du cargo**
  (`Story/WreckLight`, testé, gardé dans `VillagerMemory`) : chaque commande servie avance d'une étape (panneau solaire et batteries,
  guirlande, lanterne sur le mât, allumage ; `World/WreckBeacon`, images posées sur le cargo) ; fini, il brille toutes les nuits.
  **Aux Maldives** (`Editor/MaldivesVillageSetup`, répliques dans `MaldivesVillageSetup.Profiles.cs`, dessins
  `Editor/MaldivesVillageArt`) : Aïcha (masque de plongée sur le front, `NpcExtras.Mask` ; sarong rayé, `Hem`) sur la plage face à son
  jardin, Ibrahim le vieux capitaine (calotte, `Cap`) près du dhoni, Yassir, le petit frère d'Aïcha, assis au bar derrière son tambour
  (`World/BeachDrum` : ses mains frappent quand il est à sa place et qu'on ne lui parle pas ; muet pour l'instant). Le soir, Ibrahim
  disparaît à la maison de l'ouest (`_doorstep`), qui reste fermée ; Aïcha et Yassir rentrent dans la **maison au toit rouge**, où l'on
  entre (16e maison d'habitant, `MaldivesVillageSetup.BuildCoralHouse`, pièce `HomeArt.CoralHouse`, `Editor/HomeArt.Coral` : bac à
  boutures, coin plongée, tambours, balancelle « undholi » qui berce, natte tressée, gecko ; dhoni qui passe dans la fenêtre, où la nuit tombe en fondu avec l'allumage des lampadaires, `World/NightWindow`). **Jardin de corail** (`Story/CoralNursery`,
  testé, gardé dans `VillagerMemory`) : chaque commande servie à l'un des trois le fait pousser d'une étape au fond du lagon, entre les
  villas et le ponton (cadres nus, boutures, couleurs et premiers poissons, récif, jardin plein de vie ; `World/CoralGarden`) ; fini,
  une tortue en fait le tour et une raie manta le traverse sous les bouées. **Bernard-l'ermite** à la noix de coco devant le bar
  (`World/CoconutHermit`) : il rentre sous sa noix quand on approche.
  **Sur la Grande Barrière** (`Editor/ReefVillageSetup`, répliques dans `ReefVillageSetup.Profiles.cs`, dessins
  `Editor/ReefVillageArt`) : Tilly la soigneuse près du ponton, Lachlan le sauveteur au pied de sa tour (bonnet rouge et jaune, crème
  sur le nez, `NpcExtras.SurfCap`), le vieux Barnaby, grand-père de Tilly, au bord de la crique (chapeau à bouchons,
  `NpcExtras.BushHat`). Le soir, Lachlan disparaît à sa tour
  (`_doorstep`), Tilly et Barnaby rentrent dans la **maison sur pilotis**, où l'on entre (17e maison d'habitant,
  `ReefVillageSetup.BuildQueenslander`, pièce `HomeArt.Queenslander`, `Editor/HomeArt.Queensland` : clinique de Tilly, bébé kangourou
  dans son sac, souvenirs de Barnaby, kangourou dehors le jour, roussettes devant la lune la nuit, `MapSetup.NightLayer`). **Tortue
  Crêpe** (`Story/TurtleCare`, testé, gardé dans `VillagerMemory`) : chaque commande servie à l'un des trois la guérit d'une étape dans
  son bassin (filet, pansement et parasol, salades de mer, elle nage, bassin vide ; `World/TurtlePool`, l'ardoise coche les étapes) ;
  relâchée, elle va et vient devant la plage. **Crocodile** de la crique (`World/CreekCrocodile`) : il s'enfonce et ne montre plus que
  ses yeux quand on approche ; Barnaby jure qu'il n'y en a plus. **Kookaburra** sur la tour (`World/LaughingBird`) : il rit de temps en
  temps et chaque fois que Lachlan parle, se tait la nuit ; muet pour l'instant.
  **Dans la baie d'Izu** (`Editor/JapanVillageSetup`, répliques dans `JapanVillageSetup.Profiles.cs`, dessins `Editor/JapanVillageArt`),
  autour de Chiyo : Hana la gardienne du sanctuaire, au bord de l'allée (elle balaie les pétales, `World/PetalBroom` : balai visible
  seulement à sa place, arrêté quand elle parle), Genzo le vieux pêcheur sur la plage (bandeau torsadé `NpcExtras.Hachimaki`,
  séchoir à poissons et son chat Sashimi) et sa femme Fumiko, patronne de l'onsen. Le soir, Hana rentre au sanctuaire
  (`_doorstep`), Genzo et Fumiko dans leur **maison au toit de paille**, où l'on entre (18e maison d'habitant,
  `JapanVillageSetup.BuildHearthHouse`, pièce `HomeArt.HearthHouse`, `Editor/HomeArt.Izu` : foyer creusé et bouilloire, empreinte de
  poisson, petit macaque dans le panier à serviettes, jardin et mont Fuji ; lucioles et lanternes la nuit). Sashimi suit Genzo
  (`World/HouseCat`) : sous le séchoir quand il est dehors, sur son coussin quand il est rentré. **Bassin aux carpes** (`Story/KoiBasin`, testé, gardé
  dans `VillagerMemory`) : chaque commande servie à l'un des trois ramène une carpe koï (eau claire ; nénuphars et bambou à bascule ;
  fleurs ; lotus et lanterne allumée ; `World/KoiPond`, carpes entre l'eau et les nénuphars dans un groupe de tri). **Macaques** dans
  l'onsen (`World/BathMonkeys`) : ils tournent le dos dès que Fumiko parle. Genzo glisse un seul indice sur l'âge de Chiyo.
  **La nuit tombée** (lampadaires tout allumés, `VillagerSchedule.IsDark`, de 19 h 30 à l'aube), personne ne sort et
  celui qui n'est pas encore rentré rentre d'un coup chez lui (sauf en pleine conversation). Ils glissent le long des
  obstacles et sautent au but s'ils restent bloqués 1,5 s. Ils s'arrêtent et se tournent vers
  le joueur quand il est tout près. **Dialogues** (`UI/DialogueBox`, objet « Partie », canvas ordre 14), portrait de celui qui parle à gauche et texte qui s'écrit lettre par lettre (E ou Espace : toute la réplique d'un coup) : près d'un
  habitant (dehors, ou chez lui quand on est dans sa maison), « E : parler à … » ; E ouvre une boîte en bas de l'écran
  (cadre de la charte, bandeau au nom), E / Espace : suite, Échap : fermer, joueur immobile. Répliques
  (`VillagerLines`, choisies par `VillagerDialogue`, testé) : la présentation au premier échange (rencontres retenues
  par `VillagerMemory`, sauvegardées dans `SaveData.MetVillagers`), puis une réplique de tous les jours, de pluie, de
  nuit ou sur l'aquarium (« {0} » = espèces exposées). Le sac ne s'ouvre pas avec E quand un habitant est à portée.
  **Commandes** (`VillagerRequest`, règles `RequestRules` testées, état de tous dans `VillagerRequests`, sauvegardé
  dans `SaveData.VillagerRequests`) : chacun demande une espèce à la fois, tirée dans ses zones préférées
  (`VillagerProfile._zones` : Tavita Mahana et Maldives, Hinano le lac, Manu Grande Barrière et Amazonie, Mamie Rose la
  baie japonaise ; communes 3, peu communes 2, rares 1, jamais d'épique ni de légendaire). Bulle « ! » au-dessus de sa
  tête (`BubbleArt.Exclamation`, `Art/UI/Bulle_Commande.png`) tant qu'il ne l'a pas demandée ; une fois demandée, bulle
  avec la petite image du poisson (`BubbleArt.Wide` + `FishSpecies.MiniSprite`) quand on l'a dans le sac. En lui
  parlant : il demande (`Lines.Ask`), prend le plus petit exemplaire et paie 2 × prix de base + 5 / 15 / 40 selon la
  rareté (`Lines.Thanks` + « (+N pièces) »), refuse le seul exemplaire d'une espèce pas encore exposée (`Lines.KeepIt`),
  ou rappelle sa commande une fois sur deux (`Lines.Waiting`). Servi : la commande suivante arrive le lendemain matin,
  quand il ressort de chez lui (`DoneToday`).
  **Suivre une quête** (`UI/QuestTracker`, testé ; `SaveData.FollowedQuest`) : dans le journal, Espace, bouton A ou le bouton « Suivre » /
  « Ne plus suivre » de la fiche ; une épingle marque la ligne suivie. L'étape en cours (`QuestEntry.Current`, `UI/TrackedObjective`)
  s'affiche alors dans le même panneau que l'introduction (`UI/IntroGuide`), avec sa barre si elle se compte (`QuestEntry.Counted`),
  « Étape réussie ! » / « Quête terminée ! », et un repère doré quand il y a où aller sur cette île (`QuestEntry.Target`, `Person` ou
  `Place`, aussi sur la minimap par `QuestTracker.Spot` ; une quête suivie sans destination n'y montre rien, à part un rocher ou un gisement dégagé par l'orage). Sans choix : « Visite de l'île » tant qu'elle est ouverte, puis rien (c'est au joueur de choisir) ; une quête finie, ou une commande de la veille, rend la place à celle suivie juste avant. Pendant l'introduction, pas de choix.
  Nouvelle quête : écrire ses étapes comptées avec `Counted`, et donner sa destination quand il y en a une.
  **Journal de quêtes** (`UI/QuestJournal`, à part du sac : icône parchemin `UiArt.JournalIcon` à droite du sac,
  touche J ou clic, stick gauche enfoncé à la manette ; Gauche / Droite : onglet, Haut / Bas ou clic : quête, J ou Échap :
  fermer ; `QuestJournal.Open(onglet)` pour les tests ; au-delà de 8 quêtes la liste défile, molette ou Haut / Bas, `ListWindow` testé ; le sac ne s'ouvre pas par-dessus, `QuestJournal.Busy`). Trois
  onglets, chacun listant à gauche **seulement les quêtes récupérées** (en cours d'abord, terminées ensuite) et à droite
  la fiche de celle choisie (image, étapes cochées en or, « ??? » pour celles pas encore atteintes, note) ; modèle commun
  `UI/QuestEntry`, listes dans `UI/QuestCatalog` : **principales** = « Introduction » dès qu'on a rencontré le conservateur (`Story/IntroQuest` : rapporter 3 espèces différentes, acheter le deuxième appât de la vitrine, « Appât frais », avec l'argent des doublons, retourner voir le conservateur, puis
pêcher un mérou paon (`IntroQuest.NightFish`) et le lui rapporter : il ne sort que la nuit, et elle tombe aussitôt ; il renvoie aussi au carnet
(page de Mahana, son numéro par `FishIndex.NumberOf`, son nom y apparaît avant la prise : `IntroQuest.Named`) ; puis il
envoie chez Mamie Rose (`Villager.GrannyLines`), qui demande un perroquet commun (`IntroQuest.GrannyFish` ; le premier de
l'espèce reste pour l'aquarium, comme une commande ; pas d'autre commande pour elle pendant ce temps), le prend contre
des pièces, offre la besace de son mari (`PlayerProgress.ReceiveBag`, 4 places) et renvoie au conservateur, qui explique les
commandes de tous les jours ; première commande chez Hinano (`IntroQuest.FirstCustomer`, `FirstOrderFish`, prime de 25 pièces), puis
la « Canne légère » (80 pièces) au marchand, essayée sur un poisson nerveux (`IntroQuest.Caught`) ; alors il donne la clé du phare et envoie
la nuit voir les baleines (`IntroQuest.LighthouseAsked`, épingle de la minimap sur le phare) ; dans la longue-vue,
Tuna dévore une baleine ; de retour, on le lui raconte et il dit la légende de Tuna, gardien du lagon, et de l'Idole de corail
brisée (`Villager.TellLegend`, `IntroQuest.LegendTold`), et envoie au laboratoire ; la Dr Hina Teva (`LabBuilding.IntroLines`) confie la première légende (Tuna, Idole de corail : la quête
« Les légendes de la mer » apparaît dès lors, même sans fragment) et termine l'Introduction (`IntroQuest.MarkDone`) ; de retour, le conservateur donne la clé de la maison (`IntroQuest.HouseKeyGiven`), la nuit tombe, on dort chez soi (`IntroQuest.Slept`, marqué par `HouseBuilding.Sleep`), et au matin il lance « Remplir l'aquarium » (`IntroQuest.AquariumGiven`, fin de l'introduction : toute l'île ouvre) ; étapes gardées dans `VillagerMemory` ; pas de fragment d'artefact tant qu'elle est en cours ; à l'étape de l'appât, « Acheter » s'ouvre directement sur lui), puis « Remplir l'aquarium » (une étape par salle, « Salle n : zone   n / m », la suivante dévoilée quand la précédente est complète, en une colonne qui défile au-delà de 5 étapes, molette ou stick droit, ouverte sur la première étape pas faite : `QuestJournal.PlaceStep`, `ScrollSteps`), puis « Les légendes de la mer » (`UI/LegendQuest`, testé : **une seule grande quête pour toutes les idoles**,
  une étape par idole qui dit ce qu'il reste à faire, vaincues en or d'abord, puis en cours de la plus avancée à la moins avancée, puis « ??? » ; l'image et la note suivent la plus avancée) ; **secondaires** = « Les perles de Chiyo » dès qu'on l'a rencontrée (5
  étapes et la rangée des 10 perles) et « Les trésors du cartographe » dès qu'il a donné sa pelle (pelle, cartes n / 10, trésors n / 10, les lui montrer) ; **quotidiennes** = les commandes des
  habitants dès qu'on les a écoutées (poisson et zone, l'apporter, récompense ; servie : la suivante le lendemain).
- **Chasse au trésor du cartographe** (`Collection/TreasureHunt`, `TreasureLore`, `TreasureRules`, testés ;
  `World/TreasureDig`, posé par `Editor/TreasureSetup` sur « Partie » ; dessins `Editor/TreasureArt`, `Art/UI/Tresors/`) :
  « Le cartographe », habitant sans maison (toujours dehors, au ponton de Mahana), donne sa **pelle** à la première
  conversation (`VillagerLines.ShovelGift`). Pelle en poche, une **bouteille à la mer** sur trois contient la **carte au
  trésor** de la zone (une par zone, 10 zones, pas la grotte), avec sa carte (`Fishing/TreasureCard`). La carte
  (`UI/TreasureMapArt`) est tracée au runtime d'après la vraie côte : parchemin, terre hachurée, ponton, rose des vents,
  croix rouge. **L'endroit du coffre** est tiré au runtime par `TreasureDig.FindSpot` : terre ferme accessible à pied
  depuis le ponton (parcours case par case), à plus de 10 cases de l'arrivée, de préférence à 2 à 4 cases d'une rive,
  jamais sur la glace de la banquise ; graine = la zone (toujours le même pour une même carte). **Croix rouge au sol** :
  carte de la zone en poche (trésor pas encore déterré), une grande croix rouge de pirate est peinte par terre à
  l'endroit du coffre (`TreasureArt.TreasureMark`, `Croix_Tresor.png`, champ `_markSprite`, montrée par
  `TreasureDig.Update`). **Creuser** : on ne creuse **que sur la croix** (≤ 1,3 case, `TreasureRules.CanDig`) ;
  l'aide « E : creuser » s'affiche (`InventoryHud.UpdatePrompt`, avant la caresse de l'animal et le sac) et E lance
  **3 s de pelletage** (`TreasureRules.DigSeconds`) : le pêcheur alterne pelle enfoncée et pelle levée avec sa motte
  (`FishingPose.DigPush` / `DigLift`, dessinées par `CharacterPainter.DrawDigFront` / `DrawDigSide` dans les 4
  directions, posées par `PlayerAnimator.ActionPose` qui passe avant les poses de pêche), un coup toutes les 0,75 s, et
  le trou se creuse d'un cran à chaque coup ; puis le coffre sort (fermé puis ouvert) et le trésor rejoint la
  collection (`AnnounceTreasure` → carte « Trésor déterré ! »). Plus de coup de pelle à l'aveugle ni d'indice
  « la terre sonne creux ».
  Les **10 trésors** (un par zone) : pendentif tiki en or (Mahana), pièce française en argent (Annecy), écaille de Yara
  (Amazone), oeuf de Jorogumo (Izu), corail préhistorique (Grande Barrière), poudre d'or (Maldives), crâne de monstre
  (Squelettes), violon Hardanger de Fossegrim (Fjords), queue du dragon (Ha Long), fossile gelé (Banquise). Onglet
  **« Trésors »** du sac (`UI/TreasurePage`) : une **carte au trésor du monde** (`UI/TreasureChartArt`, dessinée au
  lancement, 280×130 ×4 : les continents de `WorldChart` à la plume sur un vieux parchemin, terre hachurée, mer aux
  vaguelettes, bords brûlés, rose des vents en bas à droite) dans un cadre doré. Les 10 zones à leur vraie place
  (`TreasureDig.MapPositionOf`), reliées d'ouest en est par une route rouge en pointillés (`UI/TreasureChartLayout`,
  testé). Trésor déterré : son dessin dans un médaillon doré en volume ; carte trouvée : la croix rouge du sol
  (`TreasureDig.MarkSprite`), qui bat ; inconnu : un « ? » à l'encre. Sous chaque repère, le nom de la zone sur une
  étiquette de papier, posée dessous, dessus ou sur le côté pour ne rien couvrir (`TreasureChartLayout.LabelSides` :
  Norvège passe au-dessus d'Annecy). Anneau doré qui respire sous la zone choisie (souris, ou Haut / Bas le long de la
  route). À droite, un **billet** de parchemin un peu de travers, cacheté de cire rouge : l'objet et sa note
  (« Zone  •  déterré »), ou la carte de la zone en grand (« carte en poche ») et comment creuser, ou « ??? ». Les dix rapportés, le cartographe donne le **leurre de
  légende** (`Bait.Universal` : tout mord, sans condition de leurre ni d'hameçon ; jamais vendu, `BaitSetup`).
  Sauvegarde : `HasShovel`, `TreasureMaps`, `TreasuresDug`, `TreasureReward`.
- **Quête des fossiles, « Le secret de Marco »** (`Collection/FossilHunt`, étapes `FossilStep`, testé ; `PlayerProgress.Fossils`,
  sauvegardé dans `SaveData.Fossil*`). 1) `World/FossilSite` (objet « Partie ») : dans la maison de Marco, E devant son
  **coffre bleu « M. R. »** (bulle « ! » tant qu'il est fermé, épingle de la minimap sur la maison, signalé par le conservateur) donne son
  **marteau de géologue**. 2) La « Visite de l'île » finie (`IslandVisit.Over`), au moins un jour de jeu après le marteau ou dès le réveil de la nuit qui finit la visite (`IslandVisit.Rested`), dès qu'on est dehors à Mahana, `WeatherSystem.StartStorm` force un orage qui dégage un **rocher à spirale** près du rivage (`TreasureDig.ShoreSpot`,
  toujours le même endroit, épingle dorée de la minimap) ; E le frappe et détache un bloc. Le rocher **reste là tant
  qu'on ne l'a pas frappé**. 3) Au bureau du labo,
  la Dr Teva reconnaît un fossile et donne son **pinceau** (`LabBuilding.Talk`), puis la fouille s'ouvre ; on peut la
  quitter et la reprendre en lui reparlant (le bloc entamé n'est pas sauvegardé). Premier fossile : l'ammonite, en un morceau.
  **La fouille** (`UI/FossilDigGame`, dessin `UI/FossilDigArt`, règles `Collection/FossilBlock`, testées) : marteau pour la
  roche dure (un coup par appui), pinceau pour la roche friable et la poussière (frotter). Le fossile se fend seulement si la pointe
  du marteau vise le fossile à nu ; à 3 fissures le marteau est rangé et tout devient friable : jamais d'échec. Dessins du rocher et du coffre :
  `Editor/FossilArt` ; mise en scène : `Editor/FossilSetup` (menu **Prototype → Installer les fossiles** pour la
  scène ouverte). 
- **Gisements** (`FossilHunt.Deposits` / `Stones`, testés ; `SaveData.FossilDeposits` / `FossilStones`) : une fois l'ammonite dégagée,
  **chaque orage dégage un gisement dans la zone où l'on est** (`WeatherSystem.StormCount`, compté à l'éclatement ; les tempêtes des
  boss ne comptent pas). Il **reste tant qu'on ne l'a pas ouvert**, plusieurs peuvent attendre dans la même zone. Un gisement est désigné
  par le morceau qu'il renferme (`PieceKey`), choisi dès l'orage : d'abord ceux d'un fossile déjà commencé de la zone ; plus rien à
  trouver, plus de gisement. Son endroit (`FossilSite.DepositSpot`) dépend du morceau, donc ne bouge jamais. Repères : épingle de la
  minimap sur le plus proche, « Gisement de fossile » sous la région dans la carte du monde, quête secondaire « Les gisements de
  fossiles ». Frappé, il donne un bloc ; la Dr Teva ouvre la fouille du plus ancien (un par conversation), avec le dessin du morceau
  réduit à la taille du bloc (`FossilDigArt.Fitted` ; textures des morceaux lisibles, `PrehistoricSetup.Readable`).
- **Nurserie** (`Collection/Nursery`, testé ; `PlayerProgress.Nursery`, `SaveData.Nursery*`) : salle du laboratoire, porte dans le mur de
  gauche (`LabBuilding.NurseryDoor`, pousser vers la gauche), fermée à clé tant que l'ammonite n'est pas dégagée. **Cuve** : E ranime le
  premier fossile complet (`FossilHunt.Revive` puis `Nursery.Welcome`). **Trois bassins**, un petit par bassin, un repas par jour pris
  dans le sac : 3 repas pour devenir jeune, 3 autres pour devenir adulte ; le plat préféré (`Diet`, `DietRules`, colonne « Gout »)
  compte double et reste noté une fois trouvé. Un petit oublié attend, il ne meurt pas. Adulte : prime de 300 à 1500 pièces selon la taille ;
  Espace le **relâche** (`Nursery.Release`, `IsReleased` : adulte élevé qui n'est plus dans un bassin) ; s'il manque une place pour un nouveau petit, il part de lui-même. Salle : `World/NurseryRoom` ; écrans :
  `UI/NurseryView` (sur « Partie ») ; mise en scène `Editor/NurserySetup`, dessins `Editor/NurseryArt`. Menu **Prototype → Installer la nurserie** pour refaire la salle sans régénérer la carte.
- **Observation des bêtes relâchées** (`UI/ObservationView`) : la longue-vue sous-marine de la nurserie (`LabBuilding.AtScope`, E) montre en plein écran
  une bête à la fois dans son **milieu naturel** (`Collection/Habitat`, fiches `Data/Milieux/`, dessins `Editor/HabitatArt`, créés par `Editor/HabitatSetup`) ;
  Gauche / Droite pour en changer. Elle nage ou marche au fond (colonne « Allure »), charge un banc, file d'un trait ou fouille le sable ;
  lumière de l'heure du jeu. Un milieu sert à plusieurs espèces (colonne « Milieu » : mer, froide, fleuve, lagune, aube, coquillages) : un nouveau fossile n'a qu'à choisir le sien.
  Bêtes animées pièce par pièce, ici comme dans le gros plan des bassins (`UI/BeastImage`, voir art-et-especes.md) : elles ouvrent grand la gueule en
  chargeant le banc ou en fonçant sur leur repas.
- **Animalerie** (`World/PetShopBuilding`, objet « Animalerie », façade `Editor/PetShopFacadeArt`, intérieur `Editor/PetShopArt`, style en
  volume 32 px par case) : au sud-ouest de l'île, entre la maison et la plage, loin du laboratoire (`MapSetup`, site cherché depuis
  centre + (-16, -12)), petite cour pavée et chemin vers le chemin principal (`TownLayout.DecoratePetShop` : massifs,
  buisson, un lampadaire). Façade 160×144 px : bardage crème, toit de tuiles corail à deux pans avec une lucarne d'où regarde un
  chiot, enseigne en os suspendue au-dessus de la porte (perruche posée dessus), long auvent rayé vert d'eau, vitrines (chiot ; chat
  roux, bocal et cage à canari), porte vert d'eau, niche avec un chien qui dort, gamelle, os, paillasson à pattes. Intérieur 11×8 cases (hors de l'île, au-dessus
  de celui du laboratoire) : papier peint à pattes et lambris, parquet éclairé, horloge, rayon de croquettes, perroquet en cage, colliers et laisses,
  arbre à chat, clapier et étagère au bocal de poisson rouge, panier du chien, gros sacs de croquettes et panier de balles,
  jouets au sol, aquarium sur son meuble ; animaux animés par deux calques `SpriteLoop` (« Animation - Aquarium » :
  `PetShopArt.Animation`, poissons et bulles ; « Animation - Animaux » : `PetShopArt.Animals`, 12 images à 0,3 s, perroquet
  qui hoche la tête et bat des ailes, chat gris à la queue qui se balance, lapin au nez qui frémit, chiot qui respire et remue
  la queue) ; comptoir animé (`PetShopArt.Counter(n)`, `Animalerie_Comptoir_{n}.png` : le chat roux respire et ouvre un oeil) et vendeuse rousse au tablier
  vert d'eau (`PetHuntSetup.Seller`). Obstacles : `PetShopBuilding.Counter` / `Shelf` / `CatTree` / `Hutch` /
  `DogBed` / `Aquarium` / `Sacks`. Icône sur la minimap.
  **Animaux de compagnie** (`Scripts/Pets`, données `PetDefinition` / `PetCatalog` dans `Data/Animaux/`, images
  `Editor/PetArt` dans `Art/Animaux/` : 3 directions × 3 images, la gauche en miroir ; générés et posés par
  `Editor/PetSetup`) : **prix à jour dans `PetSetup`** (les 400 et plus relevés le 28 décembre 2026 : 600 à 1500 ; les prix cités ici sont les anciens). **chat** roux tigré (300 pièces, les poissons mordent un peu plus vite : attente × 0,85),
  **bouledogue** français fauve (300 pièces, trouve parfois 5 à 15 pièces en marchant : une chance sur 75 par seconde
  de marche, bulle avec une pièce `BubbleArt.Coin`), **perroquet** vert qui vole à hauteur d'épaule (450 pièces, rares
  et plus × 1,35 ; `PetMath.RarityFactor`), **manchot** qui se dandine (450 pièces, le marchand paie × 1,2 :
  `PetDefinition.SellFactor`, `PlayerProgress.SellFactor` passé à `FishShop.PriceOf` / `Sell` / `SellAll`, prix montré
  sur la carte de prise et chez le marchand), **crocodile** (500 pièces, prises plus grosses : `PetMath.SizeRoll`, tirage
  de taille penché vers le haut, `SizeBias` 1,8), **grosse araignée** mygale aux genoux orange (400 pièces, zone de
  réussite du QTE × 1,2 sans dépasser 60 % : `PetMath.ZoneWidth`, pas contre les légendes), **tortue** (350 pièces, curseur du combat × 0,8 : `PetDefinition.CursorFactor`), **chauve-souris** qui vole (400 pièces, la nuit rares et plus × 2 : `NightRareMultiplier`), **toucan** qui vole (450 pièces, bouteilles et fragments × 1,6 : `SurpriseFactor`, dans `FishingController.RollSurprise`), **poule** rousse (250 pièces, trouve 2 à 4 appâts de la boutique en marchant, une chance sur 60 par seconde, bulle `BubbleArt.Worm` : `BaitChancePerSecond`, `PetFollower.FindBait`).
  Puis 13 autres, dessinés par `Editor/PetArtExotic` (même format) : **taupe** (350, creuse : en marche on ne voit
  qu'une butte de terre qui avance ; 1 chance sur 90 par seconde de déterrer 10 à 30 pièces), **mante religieuse**
  (400, zone du QTE × 1,25), **escargot** (250, sous la pluie ou l'orage rares × 2 : `RainRareMultiplier`),
  **caméléon** (450, attente × 0,9 et rares × 1,15 ; prend la couleur du sol sous ses pattes : herbe, sable, roche
  ou neige, plancher pour l'intérieur et les pontons ; `PetMath.ChameleonSkin` d'après le nom de la tuile de `Land`,
  images de chaque couleur dans `PetDefinition.Skins` / `PetSkin`), **colibri** qui vole (400, le jour rares × 1,6 :
  `DayRareMultiplier`), **poulpe** coiffé d'un bocal d'eau (550, rattrape 1 fois sur 3 un poisson qui s'échappe quand
  le fil se détend, jamais ligne cassée ni légende : `EscapeSaveChance`, `PetMath.SavesEscape`, carte « Ton compagnon
  l'a rattrapée de justesse ! »), **rat** (250, 1 chance sur 40 de 2 à 6 pièces), **grenouille verte** qui avance par
  bonds (300, appâts 1 chance sur 40), **axolotl** dans un bocal rond qui roule (600, espèces jamais pêchées × 1,5 —
  ni à l'aquarium ni au carnet de prises : `NewSpeciesMultiplier`), **ornithorynque** (500, attente × 0,75),
  **scorpion** (450, bouteilles et fragments × 1,4), **kakapo** qui ne vole pas (500, la nuit rares × 1,5, attente
  × 0,9) et **scarabée rhinocéros** (450, taille × 1,5, curseur × 0,9). Bonus des rares selon le moment :
  `PetMath.RareBoost` (nuit, jour, pluie). Chaque animal a sa phrase de déplacement (`PetDefinition.MoveText`, montrée
  sur la fiche). Achat chez la vendeuse
  (`UI/PetShopMenu`, objet « Partie », canvas ordre 13) : devant le comptoir « E : parler à la vendeuse ». Fenêtre en
  deux parties, les pièces du joueur en bandeau en haut à droite : **à gauche, la liste** des animaux puis « Aucun
  animal » (icône, nom, prix en or, en rouge si trop cher, ou « À toi » / « Avec toi » ; empreinte
  `InventoryHud.PetPaw` pour « Aucun » ; 11 lignes visibles, la liste défile pour garder la ligne choisie en vue,
  barre de défilement dorée à droite) ; **à droite, la fiche** de l'animal choisi : grand portrait **animé** sur fond
  d'eau (pose et geste `Idle`, puis quelques pas de face `Down`, 0,35 s par image), nom, badge d'état (« À vendre »,
  « Trop cher », « À toi », « Avec toi »), bonus, une phrase (vole ou marche) et un bouton bandeau (« Acheter : N
  pièces », « Il te manque N pièces » grisé, « Prendre avec toi », « Avec toi en ce moment »). Haut / Bas ou molette :
  choisir ; souris : survol mis en valeur, clic sur une ligne pour la choisir, sur le bouton pour acheter ou prendre ;
  E, Espace : acheter (il accompagne aussitôt le joueur) ou reprendre un animal déjà à soi ; Échap ou clic à côté de
  la fenêtre : fermer. Un seul animal à la fois (`PetCollection`, testée : achat, choix, rechargement), gardé
  dans `PlayerProgress.Pets` et sauvegardé (`SaveData.Pets`, `EquippedPet`). Il suit le joueur (`Pets/PetFollower`,
  objet « Animal de compagnie ») le long de son chemin à une case derrière lui (`PetMath.FollowPoint`), s'arrête avec
  lui et le rejoint d'un coup après une porte ou un voyage (plus de 5 cases d'écart). **Pendant la pêche**, il vient
  s'asseoir à côté du joueur, sur son flanc gauche sinon droit, sur la terre ferme (`PetMath.SitPoint`), et regarde l'eau
  avec lui. **À chaque prise** il saute de joie à sa façon (`PetMath.ReactionOffset`, 1,2 s : le chat fait un grand bond, le
  chien frétille en sautillant, le perroquet s'envole un peu, le manchot se dandine, le crocodile se cabre, l'araignée
  trépigne), avec une **bulle cœur** (`BubbleArt.Heart` → `Art/UI/Bulle_Coeur.png`) pour une belle prise
  (`PetMath.HeartFor` : rare et plus, nouvelle espèce) et pour une légende vaincue. **Caresser** : tourné vers lui, à
  moins d'une case et demie (`PetMath.CanPet`), « E : caresser ton compagnon » ; il saute de joie avec un cœur. C'est
  `InventoryHud` qui reçoit E et le passe à l'animal (`PetFollower.Pet`), pour garder les priorités de la touche ; dos
  tourné, E ouvre toujours le sac. Bonus appliqués par
  `FishingController` (tirage des espèces et attente de la touche). L'emplacement « ANIMAL » de l'inventaire montre son
  portrait et son nom.
  **Attente** (`Player/IdleMath`, testé) : joueur et animal immobiles 4 s, l'animal prend sa pose de face
  (`PetDefinition.Idle`, `PetArt.DrawIdle`, 2 images : la pose puis le geste qui revient) : le chat s'assoit et se lèche
  la patte, le bouledogue se couche et bâille, le manchot bat des ailerons le bec au ciel, le crocodile ouvre grand la
  gueule, l'araignée se frotte les pattes avant, et le **perroquet vient se poser sur le chapeau du pêcheur** (perché,
  il passe devant lui : ordre 11) ; il redécolle dès qu'on bouge.
- **Boutique de vêtements « Le Fil à l'eau »** (`World/ClothesShopBuilding`, objet « Boutique de vêtements », façade
  `Editor/ClothesShopFacadeArt`, intérieur `Editor/ClothesShopArt`, style en volume) : au bord de la rue du port, entre l'animalerie
  et l'allée centrale (`MapSetup.clothesCell`), icône sur la minicarte. Façade animée (4 images : linge, enseigne, lavande). Intérieur
  11×8 au-dessus de celui du magasin de cartes : portant, étagère à chapeaux, casier de tissus, miroir, cabine, deux mannequins,
  table à couture, machine à capsules (sprite à part, ampoules animées) ; calque animé « Animation - Atelier » (rideau, machine à coudre) ; couturière animée (`ClothesShopArt.Keeper`,
  voix `Talk.Dressmaker`). Pas d'animal dans la pièce (choix du propriétaire).
  - **Tenues** (`Player/Outfit`, 40, **purement cosmétiques, aucun bonus**) : noms, raretés et descriptions dans
    `Data/Tenues/Tenues.asset` (`OutfitCatalog`, écrit par `Editor/OutfitSetup`). Dix d'entre elles représentent une zone
    (`CharacterPainter.ZoneOutfits.cs`) ; les suivantes sont dans
    `CharacterPainter.MoreOutfits.cs` (rôdeur, ronin, cyber...) et `CharacterPainter.PartyOutfits.cs` (pompier, centurion...), où le dessin
    peut suivre le pas (`step` : écharpes et capes qui bougent en marchant). Dessinées par-dessus le pêcheur
    (`CharacterPainter.Outfits.cs`) dans toutes les poses ; visage, peau et cheveux restent ceux du joueur, son chapeau et son haut
    sont cachés. **Nouvelle zone : prévoir sa tenue.** Nouvelle tenue = une valeur à la fin de l'énumération, sa couleur dans
    `ShirtOf`, son dessin, sa ligne dans `OutfitSetup`.
  - **Machine à capsules** (`UI/CapsuleMenu`, règles pures `Player/CapsuleMachine`, dessins `Editor/CapsuleMachineArt`, décor
    `DressingRoomArt.Stage`), contre le mur du fond entre le portant et le comptoir : seule façon d'obtenir les tenues, en pièces du
    jeu. 1000 pièces le lancer (voulu cher) ; chances affichées : commune 38 %, peu commune 28 %, rare 18 %, épique 11 %,
    légendaire 5 %. Un doublon devient un ticket. En moyenne 85 lancers pour les 40 tenues, tickets compris.
    Tirage **en plein écran, joué par le joueur** : les pièces volent, il tourne la manivelle (E plusieurs fois, ou maintenu), la capsule
    roule vers lui et s'ouvre en trois coups, sa couleur montant jusqu'à la vraie rareté ; le pêcheur bondit dans la tenue (R : enfiler).
    La tenue est acquise et enregistrée dès la pièce mise ; Échap passe l'animation. Bruitages déjà dans le jeu (cartes, prise),
    branchés dans `SoundDirector`.
  - **Dressing** (`UI/DressingRoom`, pièce 13×8 `Editor/DressingRoomArt`, à droite de la boutique ; `ClothesShopBuilding.GoToDressing`) :
    on y entre par le rideau de la cabine (transition `UI/CurtainWipe`). Pièce volontairement **peu remplie** : quatre mannequins
    montrent les dernières tenues gagnées (`Wardrobe.Latest`, E : enfiler ou reposer). Pour choisir parmi toutes, on monte sur
    l'**estrade** devant le miroir (E) : la caméra s'approche (`CameraFollow.Focus`), le pêcheur porte la tenue montrée, tourne sur
    lui-même et se reflète. Gauche / Droite (maintenu : défile), Haut / Bas : rareté suivante (`Player/OutfitChoice`, testé), E :
    garder, ou échanger ses tickets (2, 3, 4, 6 ou 8 selon la rareté), Échap ou B : descendre avec la tenue vraiment portée. Bande du bas :
    `UI/OutfitStrip` (ombre et « ? » pour une tenue pas encore gagnée). Aucune limite de places : une nouvelle tenue y apparaît toute
    seule. La couturière n'a plus de menu, elle explique seulement.
  - **Sauvegarde** : tenues et tickets dans `PlayerProgress.Wardrobe` (`Player/Wardrobe`, `SaveData.Outfits` par nom,
    `OutfitTickets`), tenue portée dans `CharacterLook.Outfit` (`SaveManager.Wear`).
- **Magasin de cartes** (`World/CardShopBuilding`, objet « Magasin de cartes », dessins `Editor/CardShopArt`, style en
  volume) : **en haut de l'île**, à droite de la tour de l'aquarium (`MapSetup` : site cherché autour du centre + (10, 19),
  après les maisons d'habitants, à 8 cases des autres bâtiments et jamais dans la colonne de la tour, qui monte à 20
  cases au-dessus de sa porte et le cacherait ; chemin, cour pavée, deux lampadaires et massifs par `TownLayout`),
  icône sur la minicarte. Façade bleu nuit à filets dorés, toit d'ardoise prune, enseigne en éventail de trois cartes
  entourée d'étoiles dorées, vitrines de cartes épinglées, guirlandes de fanions aux couleurs des raretés, pot de lavande. Intérieur 11×8 (au-dessus de la grotte de Chiyo, hors de l'île) : rayon de classeurs,
  mur de cartes encadrées sous deux spots, affiche de booster, lambris prune mouluré à cimaise dorée, guirlande d'ampoules,
  présentoir à boosters, plante, tapis à bordure dorée, vitrine des cartes rares et de la coupe du tournoi, table de jeu à
  tapis vert (obstacles `CardShopBuilding.Boosters` / `Plant` / `Showcase` en plus) ; ampoules qui clignotent et éclat sur
  les cartes rares (`CardShopArt.Animation`, calque « Animation - Guirlande ») ; comptoir vitré plein de boosters et vendeuse
  (`CardDuelSetup.Seller` : chignon noir, sweat prune marqué d'une carte dorée) en sprites à part. Fermé jusqu'au défi de la
  vendeuse (voir « Visite de l'île »).
  - **Cartes** (`Collection/CardCatalog`, généré par `Editor/CardSetup` dans `Data/Cartes/Catalogue_Cartes.asset`) : une
    carte par espèce de chaque zone (canne et épuisette, grotte de Chiyo comprise), les dix légendes et les bêtes préhistoriques (`Data/Prehistoire.csv`). Rareté de la
    carte (`CardRarity`) = celle de l'espèce, au-dessus **Légende** pour les dix boss, et à part **Préhistorique** (cadre de roche ébréchée à l'ammonite et aux gouttes d'ambre, `Editor/FossilCardArt` ; « Époque  •  taille » en bas ; pas de booster à elles, choix du propriétaire). Toutes sont dans les boosters
    dès le début, même les espèces jamais pêchées. Carte 72×100 px (`CardLayout`, dessins `Editor/CardArt`) : cadre de la
    couleur de la rareté (gris, vert, bleu, violet, or ; noir à griffes dorées et abysses rougeoyants pour une légende),
    pierres de rareté en bas, nom en haut, grande plaque du bas (25 px de haut, fenêtre du dessin réduite à 40 px) sur
    deux lignes séparées d'un filet : nom scientifique (genre de bête pour une légende), puis « Zone  •  10 à 20 cm ».
    Dos bleu nuit à losanges dorés.
  - **Boosters** (`Collection/CardRules.Boosters`, testé) : trois sortes de 3 cartes, plus chères et plus généreuses
    (dessins `CardArt.Booster(kind)`, `Art/UI/Cartes/Booster_Lagon` / `_Profondeurs` / `_Abysses`). Chances par carte
    (Commun / Peu commun / Rare / Épique / Légendaire / Légende / Préhistorique ; brillante) :
    - **Booster du lagon** (bleu, poisson doré), 25 pièces : 50 / 26 / 13 / 6,5 / 2,2 / 0,3 / 2 % ; brillante 5 %.
    - **Booster des profondeurs** (violet étoilé, poisson argenté), 150 pièces : 13 / 28 / 30 / 16 / 6 / 1 / 6 % ; 8 %.
    - **Booster des abysses** (noir et rouge, braises, bords dorés), 600 pièces : 0 / 6 / 26 / 32 / 19 / 5 / 12 % ; 12 %.
    Sans carte de la rareté tirée : la plus proche en dessous. Brillante : reflet arc-en-ciel qui glisse dessus
    (`CardView.Tick`).
  - **Vitrine** : devant le comptoir, « E : choisir un booster ». Les trois boosters côte à côte, chacun avec un
    panneau (nom, prix, « Rare ou mieux : X % par carte », « Préhistorique : X %  •  Légende : X % », « Brillante : X % ») ; celui choisi
    rebondit sous un halo. Gauche / Droite ou souris pour choisir, E, Espace ou clic pour acheter, Échap pour sortir.
  - **Ouverture** (`UI/CardShopMenu`, canvas ordre 14, cartes ×5) : titre au nom du booster acheté. Les
    cartes sont tirées et rangées dans l'album **dès l'achat** (fermer ne fait rien perdre). Le booster arrive en
    rebondissant et se balance ; clic ou Espace : il tremble, sa bande du haut s'arrache et s'envole (deux `Image`
    remplies du même dessin), éclair blanc ; trois cartes face cachée jaillissent et se posent. Clic sur une carte (Espace
    ou E : la suivante) : elle se soulève, s'aplatit, change de face et s'élargit ; halo de la couleur de sa rareté,
    étincelles à partir de Rare (et pour une brillante), éclair doré pour une Légendaire, rouge et tremblement pour une
    légende ; « Nouvelle ! » / « Brillante ! » au-dessus. Ensuite : clic ou Espace range les cartes (elles filent vers
    le bas), E rachète un booster de la même sorte. Échap retourne tout d'un coup. Il manque des pièces : la vendeuse le dit.
  - **Album** : onglet « Cartes » du sac (`UI/CardAlbumPage`) : zones, légendes et préhistoire à gauche, chacune avec son compte et
    une barre de progression dorée, la zone choisie sous un liseré doré (Haut / Bas ou clic ; les noms longs
    rapetissent pour tenir sur une ligne). Au-dessus des cartes, des **pastilles de filtre** (`Collection/CardFilter`,
    testé) : Tout, Manquantes, Brillantes, puis une par rareté (Commun à Légendaire, seulement les cartes déjà
    obtenues : une manquante ne trahit pas sa rareté) ; clic, ou gâchettes à la manette ; un filtre vide dit
    « Aucune carte… ». Au milieu, **10 cartes par page** (5 × 2, ×1,7) avec, dessous, leur nom en grand (sur deux lignes
    s'il le faut) et leur rareté en couleur (« Rare  •  x2 ») ; manquantes en silhouette sous un cadre terne, « ??? ».
    Molette ou « Page suivante » (cachées s'il n'y a qu'une page). À droite, une **fiche sur parchemin**
    (`_roundTag` du sac) : la carte survolée en grand, à côté son nom, son nom scientifique, ses pierres de rareté (une
    par cran, couleur de la rareté), sa rareté et ses exemplaires (dont brillants) ; sous un filet, « Zone  •  taille »
    et la description de l'espèce. Les textes de la fiche s'empilent à leur hauteur réelle. Les doubles s'empilent,
    sans autre usage. Sauvegarde : `SaveData.CardIds` / `CardCounts` / `CardShiny`.
- **Aquarium** (`AquariumBuilding`, objet « Aquarium ») : un des plus grands bâtiments du jeu, **une tour**. Façade
  en volume `VolumeTownArt.AquariumTower` (384×640 px à 32 px par case, pivot `AquariumPivot`) : en bas le pavillon d'entrée
  (perron, colonnes, rosace, enseigne au poisson, porte vitrée en arc) et ses ailes à 4 vitrines en arc (eau, algues, poissons),
  au-dessus une tour **d'un seul tenant, sans étages visibles** (choix du propriétaire : des étages marqués font un
  bâtiment trop long) : de chaque côté de la gaine d'ascenseur vitrée et de sa cabine éclairée, une grande baie cintrée monte
  du pied jusqu'au dôme comme une colonne d'eau (algues, poissons, raie, bulles), une seule corniche sous le dôme, et le dôme de verre à nervures, sa lanterne et sa girouette en poisson au sommet. Emprise au sol 11,2×5,2,
  site cherché autour du centre de l'île avec 9 cases de marge, la boutique à ≥ 14 cases.
  **Un étage par zone** (`AquariumBuilding.Floors`, ordre des zones dans `_floorZones`) : rez-de-chaussée = grand hall en **grande vitre**, l'île Mahana
  (voir plus bas ; `HallTank`, porte au milieu, conservateur à côté, deux bancs en fer forgé), étage 1 = lac d'Annecy en **grande vitre** (`LakeTank`), étage 2 =
  Amazonie en **grande vitre** (voir plus bas ; `AmazonTank`), étage 3 = Japon en **grande vitre** (`JapanTank`), étage 4 = Grande Barrière en **grande vitre** (`ReefTank`), étage 5 = Maldives en **grande vitre** (voir plus bas), … étage 9 = baie d'Ha Long, étage 10 = Banquise en grande vitre.
  Dans la scène, les salles restent côte à côte (intérieur 346 cases de large) sans passage entre elles
  (sols marchables salle par salle) et la caméra est bornée à l'étage courant
  (`InteriorBuilding.CameraRect`). **Ascenseur** à chaque étage, dans le mur du bas qu'on ne voit
  pas : seul un **tapis** contre ce mur l'indique, comme un paillasson (`ElevatorSpots` = milieu du tapis : hall à
  droite du paillasson de sortie, autres salles au milieu de l'étage, pour aller autant à gauche qu'à droite ; dessin `ElevatorArt.Mat`, velours bordeaux, cadre de laiton,
  losange aux deux triangles, ordre -5 au sol). Marcher vers le bas sur le tapis (ou **E** dessus) ouvre
  `UI/ElevatorMenu` (étages du haut vers le bas, « RDC » / « Étage N », nom de la zone, espèces exposées / total,
  Haut / Bas, E ou Espace pour y aller, Échap pour fermer), fondu au noir, `AquariumBuilding.GoToFloor` (arrivée un pas au-dessus du tapis), bandeau
  « Étage N — Zone ». Ajouter une zone = une salle de plus, un `Floors` / `ElevatorSpots` et sa zone dans `_floorZones`.
  Le paillasson de sortie n'est qu'au rez-de-chaussée (entrée au milieu du hall, `InteriorBuilding.EntranceX`).
  Un `AquariumTank` par bassin (`_zone`, `_area` = `HallTank` / `LakeTank`) : chaque bassin montre les espèces de sa zone,
  à leur taille réelle (échelle de `FishDisplayScale`). **Vie des bassins** (`World/TankLife`, dessins `AquariumLifeArt`) :
  plantes qui ondulent (laminaires, herbiers / potamots, élodées ; derrière et devant les poissons), bulles, rayons de
  lumière, petits bancs. Ordres : fond -6,
  plantes du fond et reflets -5, poissons -4, plantes de devant, bulles, rayons -3, vitre -2, paillasson -5, bancs 10.
  **Coraux en volume** (`Editor/VolumeAquariumTankArt`) : coraux branchus, tables, éponges, anémones, gorgones, cerveaux
  et étoiles de mer dessinés sur un `VolumeCanvas`, posés dans les grandes vitres. **Plus de mobilier** dans les étages :
  les bancs en fer ne restent que dans le grand hall (`AquariumBuilding.Benches`).
  **Étages en grande vitre** (grand hall, Maldives, lac, Amazonie, Japon, Grande Barrière, Ha Long, Côte des Squelettes, fjords et Banquise : tous les étages, chacun avec son voyage ; `AquariumBuilding.IsWindowFloor`) : une seule vitre
  vue de face, 60 cases de long, qui défile quand on la longe. **On n'y voit que l'eau, jamais le ciel** : chaque décor se
  dessine en entier puis `AquariumPanoramaArt.Frame` coupe ses 60 px du haut (`Lift`) ; la vitre fait 6,75 cases d'eau
  (`WindowWater`) au-dessus d'un sol de 4,125 cases (`WindowBase` : rebord puis parquet où l'on se déplace librement,
  `AquariumBuilding.WindowRoomHeight` 11,25, `WindowFloorTop` 3,2 ; tapis de l'ascenseur au début, pas de
  mobilier, petite carte cachée par `HidesMinimap`). Maldives : **récif** peu profond, **tombant**, **grand bleu**. Décor, vitre
  (montants de laiton, reflets, cadre) et rayons : `Editor/AquariumPanoramaArt` (1920×360 px). Chaque espèce reste dans
  **son milieu** : `World/AquariumHabitats` (asset `Data/Aquarium/Milieux_Maldives`, branché sur `AquariumTank._habitats`),
  créé par `Editor/AquariumHabitatSetup` depuis **`Data/Milieux_Aquarium.csv`** (une ligne par espèce : milieu, `nage` /
  `fond` / `trou` / `escorte`, nombre du banc, grandeur, hauteurs basse et haute, plan). « grandeur » vide = la miniature ;
  sinon échelle du grand dessin (requin-tigre et manta × 2, images dans `Art/Fish/Geants`, contours doublés au Scale2x).
  On nage au-dessus du relief (hauteurs relevées sur le décor) ; chaque espèce a son coin dans son milieu
  (`AquariumMath.Territory`) pour ne pas s'attrouper, jamais plus étroit que sa longueur plus 4 cases (sinon elle buterait
  aux deux bords et ferait demi-tour en boucle) ; un demi-tour finit sa lancée, jamais à reculons, ; dans un banc, chacun flotte un peu autour de sa
  place (bruit de Perlin) et le demi-tour passe en vague, du premier à ses voisins (`AquariumMath.SchoolTurnDelay`) ; une
  copie qui n'a pas encore tourné attend au lieu de reculer ; **curieux** : arrêté 1,5 s devant une grande vitre, le joueur attire
  un ou deux nageurs du voisinage (seuls ou en tête de banc ; ni géants, ni allure `croisiere`, ni bêtes du fond) qui viennent
  en face de lui à hauteur du regard, un peu plus grands et nets, devant les autres ; ils repartent au bout de 5 à 10 s (puis
  se reposent 15 à 30 s) ou dès qu'il bouge, et regagnent leur coin à la nage ; chacun ralentit à l'approche du bord (`AquariumGait.EdgeBrake`) et
  change un peu de hauteur en repartant. **Allure** (11e colonne facultative `allure` de la table, `SwimGait`, réglages dans
  `AquariumGait`) : vide = normale (va-et-vient, coups de queue) ; `croisiere` (thons, carangues, requins : réguliers, rares
  demi-tours) ; `picore` (papillons, chirurgiens, balistes : petites étapes et arrêts devant le décor) ; `affut` (mérous,
  rascasses, brochet : lents, longues pauses) ; `flane` (poissons-ballons, môle, lompe : lents et dandinants) ; les bancs gardent leur forme (`AquariumMath.SchoolSlot`),
  la murène respire dans son trou, le rémora suit le requin-tigre, la pastenague glisse sur le sable. Une espèce absente de
  la table va au récif, au tombant ou au large selon sa taille (`AquariumMath.DefaultHabitat`). Ordres : poissons -5 (loin),
  -4, -3 (près). Vue de près : on voit un morceau de vitre (5,8 cases de haut), les flèches montent et descendent aussi,
  Échap ou E reviennent. La caméra y cadre juste la salle (`CameraSize`), les aides se mettent à droite du pêcheur
  (`WindowPromptSpot`).
  **Amazonie** (`Editor/AquariumPanoramaAmazonArt`, `AquariumHabitatSetup.Amazon`, asset `Milieux_FleuveAmazone`) :
  **ruisseau** de forêt clair, **forêt inondée** à l'eau couleur thé, rencontre des deux eaux, **grand fleuve** ocre aux
  nénuphars géants et son banc de sable. La surface est le haut de la vitre : `AquariumHabitats.Surface` (6,75
  cases) borne la nage. Deux comportements de plus dans la table : `surface` (à fleur d'eau,
  les quatre-yeux, tous sur la même ligne, `AquariumMath.LineSlot`) et `pose` (le pléco sur son tronc, « x,y » dans
  `detail`) ; `nage` et `fond` acceptent un coin « début,fin » dans `detail` (en cases depuis le bord gauche) : la raie motoro
  sur son banc, les géants et la forêt répartis pour ne pas s'entasser ; vide, le coin vient de `Territory`.
  **Côte des Squelettes** (`Editor/AquariumPanoramaSkeletonArt`, `AquariumHabitatSetup.Skeleton`, asset
  `Milieux_CoteDesSquelettes`) : plage qui descend dans l'eau, **forêt de kelp** du Cap sur des rochers aux moules et
  oursins, **épave** d'un cargo rouillé posé sur le sable, cassé à l'arrière (passerelle, cheminée, hublots, mât qui sort
  dans la brume ; la lingue dans le trou de la coque, `HoleSpot`), **large** bleu sombre avec un squelette de baleine sur
  le fond. Rayon commun aux vitres à surface : `Rayon_SousSurface`.
  **Banquise** (`Editor/AquariumPanoramaIceArt`, `AquariumHabitatSetup.Ice`, asset `Milieux_Banquise`) : vue sous la
  glace, dont on voit le dessous en haut de la vitre (glaçons, algues de glace) ; **estuaire** gelé aux galets de rivière
  et sa berge, la ligne d'un trou de pêche qui descend ; **dessous de la banquise** avec sa crête de pression, une fissure
  d'où tombe la lumière, laminaires, étoiles de mer, concombres de mer et ophiures ; **grand fond** sous la quille
  turquoise d'un iceberg. **Pas trop chargé** : bancs de 5 au plus (sauf les néons, 7, et les fusiliers, 6), un banc par
  espèce ; c'est la règle pour les étages suivants aussi.
  **Japon** (`Editor/AquariumPanoramaJapanArt`, `AquariumHabitatSetup.Japan`, asset `Milieux_BaieJaponaise`) : le
  **bassin d'un jardin** (galets, lanterne de pierre allumée, dessous des nénuphars ; koïs, poissons rouges, ranchu,
  anguille) fermé par un mur de pierres sèches, la **côte rocheuse** (kombu, oursins, torii vermillon planté dans l'eau,
  la murène dans le trou du gros rocher, `HoleSpot`), le **large** (thon rouge, bonites, sérioles, balaous) et les
  **abysses** au bout (falaise noire, calmars lucioles qui brillent ; poisson-ruban, requin-lutin, béryx, poissons-pommes
  de pin), pour que le bout de la vitre ne soit pas vide.
  **Grande Barrière** (`Editor/AquariumPanoramaReefArt`, `AquariumHabitatSetup.Reef`, asset `Milieux_GrandeBarriere`) :
  la **mangrove** (racines-échasses couvertes d'huîtres, vase, herbier ; barramundi, poisson-scie, hippocampes), le
  **jardin de corail** serré sur ses pâtés roses (coraux de `VolumeAquariumTankArt`, l'anémone des poissons-clowns, posés
  dessus avec `pose` sur `AnemoneSpot`), la **passe** de sable blanc (carangues, raie-guitare, poisson-crocodile) et, au
  bout, l'**épave d'un hydravion** couverte de gorgones sur un fond sombre (thons à dents de chien, blobfish).
  **Lac d'Annecy** (`Editor/AquariumPanoramaLakeArt`, `AquariumHabitatSetup.Lake`, asset `Milieux_LacAnnecy`) : le
  **torrent** (galets ronds, blocs moussus ; vairons, truite, chabot, loche), la **roselière** (roseaux et nénuphars,
  souche du brochet, anodontes des bouvières), les **pieux du village sur pilotis** couverts de moules zébrées, le
  **tombant** et son pré de characées (perches, lavarets, omble, sandre) et, au bout, le **Boubioz**, le gouffre du
  lac, avec une barque coulée sur son bord (lotte, anguille, silure). Seuls les 23 poissons y nagent.
  **Baie d'Ha Long**, 9e étage (`Editor/AquariumPanoramaHaLongArt`, `AquariumHabitatSetup.HaLong`, asset
  `Milieux_BaieHaLong`) : la **vasière** des palétuviers (talus où se posent les périophtalmes, poisson-archer à fleur
  d'eau), le **dessous du village flottant** (radeaux, bidons bleus, cordes, une cage d'élevage en filet où tourne le
  mérou), le **pied d'un piton calcaire** percé d'une arche (mérou de Grace Kelly dans l'arche, poisson-pierre, boule de
  poissons-chats rayés) et le **large** sur son herbier, avec l'ancre de bois et de pierre d'une jonque (requin-baleine,
  anchois). Les bêtes de la grotte de Chiyo n'y sont pas : elles ne sont pas de la zone.
  **Fjords de Norvège**, 8e étage (`Editor/AquariumPanoramaFjordArt`, `AquariumHabitatSetup.Fjord`, asset
  `Milieux_FjordsNorvege`) : le **quai** du village (pilotis couverts de moules et d'anémones blanches, casier à homards ;
  harengs, maquereaux, orphie, vieilles, lompe, lieu noir), la **forêt de laminaires** sur ses blocs aux algues roses
  (saumon, morue, églefin ; plie, raie bouclée, grondin et roussette au fond), la **paroi** du fjord et ses coraux d'eau
  froide (sébaste, lingue, baudroie, loup de mer qui sort la tête de sa crevasse, `HoleSpot`) et le **grand fond** dans la
  neige marine, sur un champ de plumes de mer (requin pèlerin, requin du Groenland, chimère, flétan). Crabes, coquillages,
  calmars et méduses restent hors du bassin.
  **Grand hall, île Mahana**, rez-de-chaussée (`Editor/AquariumPanoramaMahanaArt`, `AquariumHabitatSetup.Mahana`, asset
  `Milieux_IleMahana`) : le **lagon** du village (sable blanc ridé, herbier, holothuries, porcelaines, étoile de mer bleue ;
  sergents-majors, chirurgiens, rouget, banane de mer, poisson-ballon), **sous le ponton** des voyages (pieux aux éponges,
  corps-mort, chaîne et bouée ; vivaneaux, poissons-flûte et trompette, mérou paon, rascasse feuille), les **patates de
  corail** (balistes, papillon, perroquet, poisson-lion, poisson-grenouille, nason) et le **tombant de la passe** (marlin,
  voilier, requin-marteau, raie léopard, carangues, barracuda, coryphène). C'est aussi l'entrée : paillasson de sortie
  au milieu du parquet (`VolumeAquariumHallArt.Doormat`), le conservateur à côté, le tapis de l'ascenseur à droite, deux bancs.
  **Visiteurs mis de côté** pour l'instant : `World/AquariumVisitors` et `MapSetup.BuildVisitors` (pêcheur recoloré,
  promenade devant les bassins, +1 toutes les 6 espèces) existent mais ne sont plus appelés. La faune de la zone
  (`AmbientLife`) se cache à l'intérieur des bâtiments. Obstacles : les bancs du hall (`AquariumBuilding.Benches`). **Le conservateur** (habitant en costume, `NpcExtras.Jacket`, dans le grand hall, `Villager._aquarium`) prend le sac quand on lui parle (`Villager.CuratorLines` → `AquariumBuilding.Deposit`, nouvelles espèces annoncées, total `AquariumBuilding.TotalProgress` ; **la quête d'abord** : tant que l'Introduction est en cours ou que la clé n'est pas donnée, il parle de la quête, puis du sac, sauf pour les 3 premières espèces, qui sont la quête) ; devant les bassins, plus de dépôt, seulement E : regarder de près (`AquariumCollection.Deposit`, testé) : le plus
  gros de chaque nouvelle espèce entre ; **la taille ne compte pas ensuite** : une espèce déjà exposée n'est jamais
  remplacée, même par un plus gros, et tous ses exemplaires restent dans le sac pour le marchand (`FishShop` les achète).
  Les poissons nagent dans le bassin (`AquariumTank`) avec leur **miniature animée** (`FishSpecies.MiniFrames`, 4 images,
  `MiniSprite` = la première), entre le fond (ordre -5) et la vitre (`Aquarium_Vitre.png`, ordre -3). Miniatures faites
  par `FishArt.GenerateMiniFrames` → `Art/Fish/Mini/<id>.png` et `<id>_1..3.png` : **32 px par case** (comme le décor),
  déjà à leur taille d'affichage (longueur de 24 à 104 px selon la taille typique de l'espèce, échelle de
  `FishDisplayScale`), donc plus aucune échelle fractionnaire qui déforme les pixels ; réduction fine du grand dessin
  rogné (`PixelArt.Resize`, moyenne pondérée des pixels recouverts ; seuil bas pour les bêtes du fond, ce qui garde les
  pattes fines du crabe-araignée), contour léger. Animation : les poissons **battent de la queue** (colonnes de l'arrière
  qui montent et descendent, `TailBeat`), les bêtes du fond **marchent** (bandes de pattes qui avancent et reculent,
  corps qui se soulève, `Scuttle`). Dans le bassin : **demi-tours en douceur** (le dessin se rétrécit, se retourne,
  s'élargit), **coups de queue** (accélération qui retombe), **bancs** de 3 ou 5 pour les petites espèces
  (`AquariumMath.SchoolSize`, les copies suivent le premier), **trois plans** (`AquariumMath.PlaneTint` / `PlaneSpeed` /
  `DepthInPlane` : le fond plus sombre, plus bleu, plus lent et plus haut, le devant vif et plus bas), position calée
  à 32 px par case. **Vue de près** (`UI/AquariumCloseUp`, canvas ordre 16, sur « Partie ») : devant la vitre, l'aide
  ajoute « E : regarder de près » ; E (ou X / Carré) zoome (marcher vers le haut ne suffit plus ; devant une vitre, E n'ouvre pas le sac, et un habitant à qui parler passe avant) la caméra sur le bassin en 0,45 s
  (`AquariumMath.CloseUpSize` : le bassin remplit l'écran en hauteur), Gauche / Droite longent la vitre, la souris ou
  Espace (poisson suivant, la vue le suit) choisissent un pensionnaire : coins dorés autour de lui et fiche en bas à
  gauche (nom à la couleur de sa rareté, nom savant et nature, rareté et taille, description). Échap, Bas ou E reviennent.
  Le pêcheur est immobile pendant ce temps. L'index des poissons indique les espèces exposées.
- `UI/InventoryHud` (canvas ordre 11) : **icône de sac** en bas à gauche (compteur « 2/3 », `UiArt.BagIcon`), **E** ouvre la
  **grande fenêtre d'inventaire** au centre, le jeu assombri derrière (voile), les onglets posés au-dessus du cadre comme des intercalaires (bandeau de titre seulement pour le choix « sac plein ») (joueur `Locked`, E/Échap ferme) : à gauche la **vitrine « Mon matériel »** (fond de feutre :
  la **canne entière** en grand, `GearLevel.Illustration` = `GearArt.RodLarge` 96×160 affiché ×3, son fil qui finit au pixel
  (86, 62) où pendent l'**hameçon** et l'**appât** accroché, le sac en bas et, à côté, l'**emplacement « ANIMAL »**
  (`InventoryHud.BuildPetSlot` : portrait et nom de l'animal qui accompagne le joueur, sinon empreinte `PetShopArt.PawIcon` et « Aucun » ; achat à
  l'animalerie) ; étiquettes nom, effet, niveau en pierres), à
  droite **« Mes poissons »** : le **sac ouvert vu de dessus**, rempli de glace pilée (`UI/BagTray`, placement `UI/BagLayout` testé,
  dessins `Editor/OpenBagArt` dans `Art/UI/SacOuvert/`), chaque prise couchée sur la glace avec son étiquette en papier (numéro, nom,
  taille, trait de rareté), une empreinte dans la glace pour une place libre. Le sac change d'allure avec son niveau : Sacoche (3 places),
  Besace (4), Glacière (5), Grande glacière (6), **Malle du capitaine (8, 1800 pièces)**. Une icône 32×32 par objet (`GearArt`, `Art/UI/Materiel/`, posée par `GearSetup` via
  `GearLevel.WithIcon`). Devant le comptoir, E parle au marchand à la place. Sac plein après une prise : la carte de
  prise passe à gauche (×0,82) et la fenêtre s'ouvre à droite avec le seul sac ouvert, étiquettes qui clignotent (clic ou numéro : relâcher). Pièces en haut à droite.
  **Souris** (`InventoryHud.HandleMouse`, sans EventSystem) : clic sur l'icône pour ouvrir, sur un onglet, à côté de la
  fenêtre pour fermer ; clic sur la canne, l'hameçon ou l'appât (dessin ou étiquette, qui grossit au survol) ouvre le
  **sélecteur** (`UI/GearPicker`, par-dessus la grille des poissons) : une carte par canne ou hameçon (ceux pas encore
  achetés voilés, prix dans le bandeau) ou par appât possédé, celle en main bordée d'or « En main », atouts des cannes en
  pierres (`Gear/GearStats` : zone, solidité, portée, touches), bandeau du bas = effet de l'objet survolé, 8 cartes par
  page (molette, plaques Précédent / Suivant) ; clic sur un objet à soi = le prendre en main, Échap ou E = retour. R, F, Q
  font toujours défiler ; sac plein, clic sur une case = relâcher ce poisson. `FishingInput.PointerOnInterface` empêche ces clics de
  lancer la ligne.
  Icônes de la boutique et de l'aquarium sur la minimap (`Minimap._landmarks`).
- **Onglet « Licences » du sac** (`UI/LicencePage`, 6e onglet) : carnet de cuir ouvert, un tampon par zone rangé par chapitre, le prix ou un
  cadenas dans les cercles vides, et le voilier dans son état du moment. Sauvegarde : `Licences`, `VoyageChapter` (0 = ancienne partie :
  les zones déjà visitées gardent leur licence, `SaveManager.VisitedZones` puis `Voyage.AdoptOldGame`).
- **Onglet « Outils » du sac** (`UI/ToolPage`, 5e onglet après « Cartes » ; Tab ou Gauche / Droite pour y aller, souris ou
  Haut / Bas pour choisir un outil) : un **mur à outils** en volume (`Editor/ToolRackArt` : planches de bois, cadre,
  crochets forgés ; ×4 comme la charte, `Art/UI/Outils/`, branché par `ToolRackArt.Wire` depuis `PrototypeSetup`) où
  pendent l'**épuisette** de Chiyo (`PlayerProgress.HasNet`), la **pelle** du cartographe (`TreasureHunt.HasShovel`), le
  **marteau** et le **pinceau** de fouille (reçus dans la quête des fossiles), la **lanterne à lucioles** (voir `jour-nuit-et-minimap.md`). Un outil
  pas encore reçu n'est qu'une **silhouette peinte** sur le mur ; l'outil choisi se balance sur son crochet dans un liseré
  doré. À droite, une **fiche sur parchemin** : grand dessin, nom, qui l'a offert, à quoi il sert, et un compteur
  (« Bestioles ramassées : n / m », espèces de l'épuisette de toutes les zones et de la grotte, via
  `FishIndex.ZonesAndCave` ; « Trésors déterrés : n / 10 ») ; « ??? » et un indice tant qu'on ne l'a pas. Les outils
  restent automatiques en jeu : rien à mettre en main.
- **Index des espèces = carnet du pêcheur** (`UI/FishIndex`, objet « Partie », canvas ordre 12) : icône de livre à
  droite du sac (compteur « 12/29 », `UiArt.BookIcon`), **Tab** (ou Y manette, `IndexInput`) ouvre un carnet sur deux pages
  (dessins `BookArt` : cuir cousu, papier, cases encrées, onglets, pli, tampon, soleil/lune/pièce ; `Art/UI/Carnet/`).
  **Colonne des zones** à gauche du carnet (le carnet est réduit à ×0,86 et décalé à droite pour lui laisser la place) :
  étui de cuir, feuille, bandeau « Zones », un marque-page par zone (nom + « découvertes / total », « Complet » en or),
  la zone choisie en couleur, plus large et entourée d'un halo doré. Vue masquée qui **défile** dès qu'il y a plus de
  7 zones (`ZoneListScroll`, testé : la zone choisie reste toujours visible avec un peu de marge, glissement doux),
  repères « Plus haut » / « Plus bas » et « Zone 3 / 6 ». **Navigation** : à l'ouverture la colonne a la main
  (Haut / Bas = changer de zone, halo qui pulse) ; Droite, Entrée ou A manette passent à la grille ; Gauche depuis la
  première colonne de la grille revient à la liste (`FishIndex.FocusZoneList`) ; Q/E (A/E en AZERTY) et les gâchettes
  hautes changent de zone partout. **Souris** (`FishIndex.HandleMouse`, `Mouse.current`, sans EventSystem) : clic sur
  l'icône du livre pour ouvrir ; clic sur une zone (nom en or au survol) ou sur une case (éclaircie au survol) ; molette
  sur la colonne = faire défiler la liste, sur le carnet = page d'espèces suivante / précédente, comme les deux flèches
  à l'encre autour de « Page 1 / 2 » en bas de la page de gauche (`FishIndex.StepPage` : cliquables, plus grosses au
  survol, pâles au bout, cachées s'il n'y a qu'une page) ; clic à côté du carnet
  = fermer. Page de gauche : nom et pays de la
  zone, barre de progression avec **paliers 25/50/100 %** (`CollectionRewards`, testé : 50/150/400 pièces, encaissés
  automatiquement dès qu'ils sont atteints, bandeau « Carnet — … +N pièces » même carnet fermé, clés « zone:palier »
  dans `PlayerProgress.ClaimedRewards` et `SaveData.Rewards`), tampon « COMPLET » à 100 %, grille 4×3 (dessins à
  l'échelle, silhouettes « ??? »). Page de droite : grand dessin, rareté, heure (soleil/lune), zone, **description
  réelle** (`FishSpecies.Description`, colonne Description de la table des espèces), prises / record / taille, aquarium ;
  pour une espèce inconnue, un **indice** (heure, rareté, taille). « Découverte » = déjà pêchée une fois (`CatchLog`).
  **Page qui tourne** (`FishIndex.TurnPage`) quand on change de zone ou de page d'espèces : une feuille de papier pivote
  autour du pli (0,45 s), s'assombrit par la tranche et projette une ombre ; comme dans un vrai livre, la page que la feuille découvre se met à jour tout de suite, celle sur laquelle elle se rabat seulement à la fin (`RefreshOrWait`, `Refresh(left, right)`).
  Logique dans `SpeciesIndex` et `CollectionRewards` (testées). La police n'a ni œ ni ā : les éviter dans les textes.
  **Page Épuisette** : deux onglets au-dessus de la page de gauche, « Poissons » et « Épuisette » (clic, touche physique R
  ou X / Carré, `FishIndex.SetNetMode`). Même carnet, mêmes zones, mais les listes viennent de `FishingZone.NetSpecies`
  (compteurs de la colonne compris) ; chaque espèce y a son vrai dessin, à l'échelle de sa taille (la bestiole `_netCritter` ne sert
  qu'à défaut). Pas de paliers de pièces sur cette page (les
  récompenses restent celles des poissons) ; indice « Ramasse-la à l'épuisette dans les bulles ! », « Sort la nuit » au
  lieu de « Mord la nuit », et « À rapporter à la Dr Hina Teva » ou « Étudiée par la Dr Hina Teva » au lieu de l'aquarium. Le compteur de l'icône reste celui des poissons.
  **Page Préhistoire** (`UI/PrehistoryPage`, onglet `IndexTab.Prehistory`, touche R pour faire défiler les onglets) : visible dès que
  le marteau de Marco est trouvé. Deux ou trois bêtes par zone (lignes plus basses à partir de trois) : silhouette puis dessin une fois ranimée, morceaux trouvés posés sur
  l'empreinte du fossile ; fiche à droite (texte et taille cachés avant de ranimer) et frise des époques (`GeologicTime`).
  Les morceaux et les bêtes ranimées sont suivis par `FossilHunt` (`AddPiece`, `Revive`, testés ; `SaveData.Fossils` et
  `RevivedFossils`). Toutes les bêtes se trouvent en jeu, par les gisements des orages. Une fois ranimée, l'état devient Bébé, Jeune, Adulte puis Relâché (voir Nurserie).
- Le bouton Play lance toujours `FishingPrototype` (`PlayModeStartScene`), même si une autre scène est ouverte.
- **Ne pas lancer les tests pendant que l'éditeur entre ou sort du Play mode** : le lanceur de tests plante et
  laisse une scène vide ouverte.
- **Sauvegarde automatique** (`Scripts/Save`) : `SaveManager` (objet « Partie », champs `_progress`, `_fishing`,
  `_zones`) charge au démarrage et réécrit 1 s après chaque changement (`PlayerProgress.Changed`, `CatchLog.Changed`)
  et en quittant. Fichier `sauvegarde.json` dans `Application.persistentDataPath`
  (`%USERPROFILE%/AppData/LocalLow/FishAndChill/FishAndChill`), écrit via un `.tmp`. Contenu (`SaveData`, `Version`) :
  pièces, sac, aquarium, niveaux de matériel, journal des prises ; espèces par `Id` (une espèce disparue est ignorée).
  Logique dans `SaveSerializer` (testée). **3 emplacements** (`SaveSlots`, testé) : `sauvegarde.json` (emplacement 1,
  ancien nom gardé), `sauvegarde2.json`, `sauvegarde3.json` ; `SaveData` garde aussi `PlaySeconds` et `SavedAtTicks`.
  `SaveManager.ActiveSlot` (statique, -1 = écran titre, remis à -1 au lancement car le rechargement du domaine est
  désactivé) : sans emplacement choisi, rien n'est chargé ni écrit. `PlaySlot` / `ReturnToTitle` rechargent la scène.
  Menu **FishAndChill → Sauvegarde → Effacer la sauvegarde** pour repartir de zéro.
- **Arrivée sur Mahana** (`Story/IntroScene` sur « Partie », chemin `Story/IntroPath`) : au début d'une nouvelle partie
  (pas de sauvegarde chargée), le noir se dissipe sur un coin isolé de la plage (la case du bord de mer la plus éloignée
  de l'aquarium, à moins de 60 pas de sa porte), le pêcheur gît sur le ventre, la tête vers la mer et tout le corps sur le
  sable (le sprite de dos tourné d'un quart de tour), deux bernard-l'hermite trottinent autour. Fondu de 6 s. Pendant
  toute la scène : pas de pêche (Espace ne lance rien, la canne n'est pas encore donnée) et pas d'interface (sac, carte,
  journal, index, infos du prototype masqués et leurs touches coupées, rendus par `Finish`), aucune porte ne s'ouvre sauf
celle de l'aquarium, pas de voyage au ponton. Mené par la scène, le conservateur marche à 3,8 cases/s. Le conservateur part hors champ
  (une demi-largeur d'écran + 4 cases) : on le voit arriver par le chemin (`Villager.BeginScript` / `ScriptWalk` / `EndScript`), les crabes filent, il le réveille (scène
  `DialogueBox.OpenScene` : un orateur et un portrait par réplique, orateur vide = pensée du pêcheur sans bandeau), puis
  l'emmène jusqu'à l'aquarium en s'arrêtant quand le joueur est à plus de 4,5 cases ; il entre le premier, et dans le hall
  il présente ses bassins vides (les pêcheurs ont quitté l'île quand les filets sont revenus vides, et il a rendu ses poissons à la mer) et donne sa vieille canne, un sac (prises et matériel) et une carte de l'île. Ensuite le conservateur est « rencontré » (quête « Remplir l'aquarium »). Répliques
  provisoires du premier jet validé.
- **Écran titre** (`UI/TitleScreen`, objet « Partie », canvas ordre 30) : posé sur l'île vivante au lancement, masque
  les autres interfaces et bloque le jeu. Logo « Fish & Chill » qui flotte, 3 cartes « Partie 1/2/3 » (zone, espèces
  x / total, pièces, temps de jeu, date), « Quitter le jeu » dessous. ←/→ choisir, Bas/Haut, Espace jouer (nouvelle
  partie si vide), Suppr/Retour arrière/X effacer (deux fois). Curseur dans `TitleScreenLogic` (testé).
  **Vivant** : décor = zone et heure de la partie jouée le plus récemment (`SetBackdrop`, `ZoneTravel.TravelTo` sans
  sauvegarde puisque `ActiveSlot` = -1), « Dernière escale : … » sous le logo, poissons de cette zone qui sautent en arc
  de derrière les emplacements devant le logo, bulles qui montent.
  Par script : `TitleScreen.Play(slot)` (sinon le prototype reste sur l'écran titre). Nouvelle zone = l'ajouter au champ `_zones` du `SaveManager`, sinon ses prises ne se rechargent pas.
- **Création du pêcheur** (`UI/CharacterCreator`, ouvert par `TitleScreen` sur un emplacement vide) : prénom tapé au
  clavier (14 caractères, `Keyboard.onTextInput`), teint, coiffure (courte, hérissée, mi-longue, longue, queue de cheval,
  chignon, rasée), couleur des cheveux, chapeau (aucun, paille, casquette, bob, bandana), haut (chemise à fleurs, t-shirt,
  débardeur, marinière) et couleurs du haut et du short ; « Au hasard », « C'est parti ! ». Haut/Bas, ←/→, Entrée, Échap ;
  les lettres servent au prénom. Grand aperçu qui marche et se retourne. Choix et prénom dans `Player/CharacterOptions`
  (testé), apparence `Player/CharacterLook` (valeurs par défaut = pêcheur d'origine), sauvegardée (`SaveData.Look`).
  Le pêcheur est **dessiné en jeu** (`Player/CharacterPainter`, `CharacterSprites`, outils `PixelShading`) et appliqué par
  `SaveManager` (`PlayerAnimator.SetLook`) ; `CharacterArt` (éditeur) s'en sert pour les PNG par défaut. **Attente** :
  immobile et libre 6 s (ni menu ni pêche), le pêcheur se tourne vers nous et regarde à gauche, à droite, tape du pied,
  puis s'étire en bâillant (bras levés devant le chapeau, yeux fermés), toutes les 12 s (`IdleMath.PlayerPose`,
  poses `CharacterPainter.Idle` → `CharacterSprites.Idle`). Le prénom
  remplace « Partie N » sur la carte de l'écran titre. Par script : `TitleScreen.OpenCreator(slot)` ;
  `TitleScreen.Play(slot)` garde le pêcheur par défaut.
- **Menu pause** (`UI/PauseMenu`, objet « Partie », canvas ordre 20) : **Échap** ou Start, seulement si aucun autre
  menu n'était ouvert à l'image précédente (Échap ferme d'abord sac, livre, marchand, grande carte). Fige le jeu
  (`Time.timeScale = 0`, `FishingController` et `Minimap` désactivés, joueur `Locked`), reprise une image plus tard.
  Lignes : Reprendre, Volume et Musique (←/→, `AudioListener.volume` et `SoundOptions`), Plein écran, Retour au titre (sauvegarde puis
  `SaveManager.ReturnToTitle`), Quitter. La police n'a ni ↑ ↓ ni ▼ : écrire « Haut / Bas ». Options dans `PlayerPrefs`. Calculs dans
  `PauseMenuLogic` (testés), touches dans `PauseInput`.


## Les menus sont des objets reçus

`Story/MenuAccess` (pur, testé ; gardé dans `VillagerMemory`) dit quels menus et quels onglets le joueur a. Rien n'est ouvert d'office :

- **Sac, carte, journal** : remis par le conservateur à la fin de l'arrivée (`IntroScene.Give`). L'interface, cachée pendant la scène, revient objet par objet.
- **Carnet** : promis quand les trois premières espèces sont rendues (`MenuAccess.NotebookDue`), donné dès que la conversation se ferme. Avant : ni icône, ni
  touche, ni récompense de zone (elles tombent toutes à ce moment-là, `FishIndex.ClaimRewards`).
- **L'objet en grand** (`UI/KeepsakeGift`, sur « Partie ») : il surgit au milieu de l'écran avec ses rayons, attend un clic ou Espace, tourbillonne jusqu'à la place
  de son icône, qui rebondit (la carte se déplie). Icônes de gauche à droite : sac, journal, carnet. Dessins `Editor/KeepsakeArt` (`Art/UI/Objets/`), pose par
  `Editor/KeepsakeSetup` ; menu **Prototype → Installer les objets reçus**.
- **Onglets du sac** : « Sac et matériel » seul au début ; Outils avec le premier outil, Reliques une fois la légende de Tuna confiée (`IntroQuest.Done`), Cartes avec la première carte,
  Trésors avec la pelle, Licences au premier voilier réparé ou à la première licence hors du lagon.
- **Carnet** : page de l'épuisette avec l'épuisette, Préhistoire avec le premier fossile dégagé. **Journal** : Quotidiennes quand les commandes sont expliquées,
  Secondaires avec la première quête secondaire.
- Un onglet du sac ou du journal pas encore regardé grossit et rapetisse doucement (`MenuAccess.IsNew`, `UiFactory.NewTabScale`). Une partie déjà commencée garde ses onglets sans les
  signaler comme nouveaux (`MenuAccess.Settle`). Nouvel onglet : lui donner sa condition dans `MenuAccess`.

## Guide de l'introduction

- **Objectif** (`Story/IntroObjective`, logique pure testée) : l'étape du moment (0 à 16), son titre, son détail, son compte et sa
  destination, d'après la partie seule. Affiché par `UI/IntroGuide` (objet « Partie », posé par `Editor/IntroGuideSetup`) en haut à
  droite sous les pièces ; quand l'étape monte : coche verte, bandeau « Objectif réussi ! », son `Catch`, puis l'objectif suivant glisse.
  Le bandeau attend que la ligne soit rangée. L'aide du haut de l'écran descend d'un cran (`IntroGuide.PanelOpen`).
- **Repère doré** au-dessus de la destination (la même que la minimap, `Minimap.SpotOf`), flèche au bord de l'écran quand elle est
  dehors ; dans une pièce, sur celui qui attend, sinon sur le paillasson. Caché près de l'eau pendant une étape de pêche.
- **Portes** : `InteriorBuilding.ClosedReason` (null = ouverte) et `DoorName` ; cadenas sur la porte, écriteau quand on pousse
  (`DoorRefused`). Boutique après les trois espèces, chaumière de Mamie Rose quand on y est envoyé, phare et laboratoire à leur étape,
  tout le reste (animalerie, vêtements, cartes, autres maisons) quand l'aquarium est confié, au matin de la première nuit chez soi (`IntroQuest.IslandOpen`) ; la maison, elle, ouvre dès la clé. L'animalerie, le magasin de cartes et la boutique de vêtements, eux, attendent leur étape de la « Visite de l'île ».
- **Boutique** : appâts seuls (les deux premiers), puis les cannes (les deux premières) après la première commande, puis tout
  (`IntroQuest.RodsOnSale`, `EverythingOnSale`) ; le marchand l'annonce une fois (`TakeShelvesNews`).
- **Commandes** : aucun « ! » avant l'explication du conservateur, puis Hinano seule, puis tout le monde (`IntroQuest.OrdersOpen`).
  La chasse au trésor attend elle aussi la fin de l'introduction.
- Une partie déjà au phare ou plus loin saute les nouvelles étapes ; une partie qui a fini l'introduction ne change pas.

## Visite de l'île (les trois fugitifs, la carte volée, la machine folle)

Quête principale lancée juste après « Remplir l'aquarium », donc le lendemain de la clé (`Story/IslandVisit`, étapes dans `VillagerMemory`, testée). Suivie d'office
(`QuestTracker`) ; après elle, plus aucune quête n'est suivie d'office. Premier point : l'animalerie ; deuxième : le magasin de cartes ; troisième : la
boutique de vêtements ; puis une nuit chez soi finit la quête.

- **Arrivée** (`Story/PetSeller`) : dans le hall, dès que le joueur est libre et écarté du paillasson, la vendeuse déboule (porte qui claque),
  raconte que son chat, sa poule et sa tortue se sont enfuis, puis file. Elle attend devant l'animalerie, fermée jusqu'au retour des trois ;
  E : lui parler, elle redonne l'indice du premier qui manque. Dans le hall, la fenêtre de dialogue passe en haut (`DialogueBox.OnTop`).
- **Cachettes** (`Pets/PetHunt`, une classe par cachette dérivée de `Pets/Hideout`, règles pures dans `Pets/HideRules`), dans n'importe quel
  ordre, de jour comme de nuit ; E passe par `InventoryHud`, comme pour creuser :
  - `BarrelCat` : un tonneau à pattes de chat se promène devant la boutique et se fige dès qu'on approche ;
  - `WeathervaneHen` : la poule fait la girouette chez Mamie Rose, pond sur la tête du pêcheur, puis descend pour un ver (gratuit) ;
    la girouette reste sur le toit toute la partie ;
  - `RockTurtle` : sur la plage du phare, un rocher avance dans le dos du pêcheur et s'arrête quand on le regarde.
- Les animaux retrouvés suivent à la queue leu leu (`Pets/RunawayTrail`), même après avoir rechargé la partie.
- **Retour** : devant la vendeuse, on en choisit un, offert (`UI/PetChoiceMenu`, `PetCollection.Adopt`) ; les autres rentrent et
  l'animalerie ouvre. Une partie qui a déjà un animal saute la quête.
- **La carte volée** : la poule porte une carte dans le bec tant qu'elle suit le pêcheur (`RunawayTrail.Carry`). Au retour, la vendeuse
  la remarque et la confie au joueur, en grand (`UI/CardGift`) ; `IslandVisit.LostCard` = le Baliste clown. Animaux déjà rendus avant
  que cette suite existe (`IslandVisit.CardDue`) : elle guette le joueur devant l'animalerie et la lui donne (`PetSeller.CatchUp`).
- **La vendeuse de cartes** (`Story/CardSeller`, marche partagée avec `PetSeller` dans `Story/StoryActor`) : elle attend devant sa boutique
  fermée, fait entrer le pêcheur et s'installe à la table de jeu. Son image fixe derrière le comptoir est cachée pendant ce temps.
- **Le défi « Plus gros ou plus petit ? »** (`Story/CardDuel`, testé ; écran `UI/CardDuelMenu`) : une carte connue, une carte dont la taille
  est cachée, tirées parmi les bêtes de Mahana avec leur vraie taille maximale. Deux tailles voisines (moins d'un quart d'écart) ne
  tombent jamais ensemble, et la bonne réponse est équilibrée. Ensuite les deux bêtes s'affichent à la même échelle. Trois bonnes
  réponses de suite : gagné ; une erreur remet les étoiles à zéro, rien d'autre. Échap : arrêter ; la porte reste ouverte, rien n'est en
  vente, et E à la table relance le défi.
- **Récompense** : la carte va dans l'album, un booster du lagon est offert (`CardShopMenu.OpenGift`), la vendeuse retourne au comptoir et
  le magasin ouvre (`IslandVisit.CardShopOpen`). Une partie qui a déjà des cartes garde sa boutique ouverte et saute cette suite.
- **La machine folle** (`Story/CrazyMachine`, `IslandVisit.ClothesDue` : les deux autres boutiques ouvertes, pas celle-ci) : dehors, un grand
  boum ; la boutique fume et crache des capsules par la porte ; dedans, la machine saute sur place et la couturière se cache derrière son
  comptoir, une casserole sur la tête. Rien n'est en vente et le rideau du dressing est fermé jusqu'à la fin.
- **Le jeu du panier** (`Story/BasketGame`, pur et testé ; à l'écran `Story/CapsuleRush`) : courir de gauche à droite pour rattraper dix
  capsules ; l'ombre au sol montre où ça tombe. Trois ratées (elles sonnent la casserole) : on recommence, rien n'est perdu. Une
  chaussette ou un bouton attrapé étourdit une seconde ; ils tombent hors du chemin entre deux capsules. Le rythme monte, mais la
  capsule suivante reste toujours à portée. Échap : arrêter ; E au comptoir reprend le panier.
- **Récompense** : une capsule offerte, vraies chances de la machine (`CapsuleMenu.OpenGift`), la tenue est enfilée et le pêcheur se retrouve au
  dressing (`DressingRoom.Arrive`) ; la boutique ouvre (`IslandVisit.ClothesShopOpen`). Une partie qui a déjà des tenues saute cette suite.
- **La nuit qui finit la visite** (`IslandVisit.SleepDue`) : « Rentrer dormir chez toi », repère sur la maison puis sur le lit ; à n'importe quelle heure on dort
  jusqu'au matin (`SleepRules.WakeFor`), `HouseBuilding.Sleep` marque `IslandVisit.Rested`. Si le marteau de Marco est pris, l'orage dégage le
  rocher au fossile dès qu'on sort (`FossilSite`) ; jamais avant, pour ne pas couper la visite.
- Pendant qu'on parle, la vue monte (`CameraFollow.Focus`, `free`) pour laisser la pièce sous la fenêtre de dialogue. Un personnage de quête
  à qui l'on parle avec E passe par `Story/IStoryTalker`.
- Dessins `Editor/RunawayArt` (`Art/Animaux/Fuite/`), et `Editor/CardDuelArt` (`Art/UI/Cartes/Defi/`), `Editor/CrazyMachineArt` (`Art/UI/Capsules/Folle/`), pose par `Editor/PetHuntSetup`, `Editor/CardDuelSetup` et `Editor/CrazyMachineSetup` ; menu **Prototype → Installer la visite de l'île**.
