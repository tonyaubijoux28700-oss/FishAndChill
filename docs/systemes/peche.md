# Pêche

> Détail du projet, sorti de CLAUDE.md pour l'alléger. À lire quand on travaille sur ce domaine.


- Scène : `Assets/_Project/Scenes/FishingPrototype.unity` (Espace / clic / bouton A = action unique).
- Déplacement : ZQSD (lu par position physique `Key.W/A/S/D`, donc ZQSD en AZERTY et WASD en QWERTY),
  flèches ou stick gauche ; bloqué tant que la ligne est à l'eau (`PlayerMovement`).
- Données (zones et espèces) et scène régénérables via le menu
  **FishAndChill → Prototype → Générer données et scène de pêche** (`PrototypeSetup.cs`, relançable).
- L'affichage (`FishingPrototypeView`) est provisoire et construit par le code ; la logique est dans
  `FishingController` (états) et `Fishing/Core` (QTE pur, testé).
- Déroulé : `Idle` → **`Casting`** (le bouchon vole en arc, durée selon la distance) → `Waiting` avec **1 à 3
  titillements** (`NibblePlanner`, testé ; événement `Nibbled`, ferrer dessus = trop tôt) → `Bite` (le bouchon coule)
  → `Reeling` (QTE). Rendu (`FishingPrototypeView`) : canne et fil dessinés pixel par pixel (`PixelPolyline`), la canne
  arme puis fouette au lancer, le fil pend plus ou moins, ronds dans l'eau (plouf, titillements, touche,
  éclaboussures du combat). **Eau vivante** (`Fishing/WaterSplashes`, grains d'un pixel) : au plouf, gerbe de gouttes et
  bouchon qui s'enfonce puis rebondit ; posé, il flotte à moitié sous une ligne d'eau claire ; à la touche, il plonge
  d'un coup avec bulles et éclaboussure ; au combat, sillage d'écume en V, petites gerbes, canne qui plie en arc et fil
  qui vibre (`PixelPolyline.DrawCurve`, `vibration`), plus fort et rougissant avec la tension d'un poisson lourd. Le pêcheur prend des poses de pêche (voir `art-et-especes.md`). Jauge du QTE avec la charte (cadre, bandeau « Ferre-le ! », barre d'eau, zone verte,
  aiguille, pastilles réussites/ratés, flash et secousse), placée du côté opposé au bouchon.
- **Première pêche guidée** (quête « Introduction », `Story/IntroQuest.Guiding` : sac et aquarium vides, rien encore
  pêché) : un cadre en bas de l'écran, entre les icônes et la minimap (`FishingPrototypeView.BuildGuide` / `UpdateGuide`),
  donne les pensées du pêcheur à chaque moment (lancer, titillements, touche, jauge, raté) ; la touche dure 2,5 fois plus
  longtemps, la jauge est plus lente (× 0,75), la zone verte plus large (× 1,5) et 2 ratés de plus sont permis ; pas de
  bouteille. À la première prise (`IntroQuest.MarkFirstCatch`), une dernière pensée une fois la carte de prise refermée.
- **Poisson demandé par l'introduction** : il mord 9 fois plus souvent pendant son étape (`IntroQuest.BiteFactor` : mérou paon, perroquet
  commun, rouget-barbet d'Hinano, puis tous les nerveux pour essayer la canne légère), soit environ une prise sur deux ou trois.
- Une partie d'avant l'introduction (aucune de ses étapes, mais des fragments de légende ou au moins 20 espèces à l'aquarium, `IntroQuest.IsOldSave`) la saute au chargement (`SkipForOldSave` : terminée, clé donnée).
- **Oeuf de poisson** (`FishingController.RollSurprise`, surprise `Egg`, 3,5 % une fois la maison ouverte, s'il n'y a d'oeuf ni
  dans le sac ni dans le petit aquarium) : il va dans le sac pour le petit aquarium de la maison (voir
  `batiments-et-progression.md`). Sac plein : même choix que pour un poisson (1 à 3 relâche une prise pour garder l'oeuf, Espace rend l'oeuf à l'eau).
- **Coins à bulles** (`World/FishingSpots`, un par zone, règles dans `Fishing/Core/FishingSpotRules`, testées) : visibles seulement une fois l'épuisette reçue de Chiyo (Izu) ; une seule
  sorte de coin, des bulles qui remontent du fond, réservées à la future **épuisette** (pêche à pied des invertébrés).
  **La canne n'y gagne rien** : plus de bancs ni de chasses, plus de bonus d'espèces ou de touche, plus de visée
  automatique vers les coins (elle reste pour le remous des légendes, `FishingSpotRules.Assist`). 3 coins à la fois,
  chacun face à une rive qu'on rejoint à pied depuis le ponton (`FishingSpotRules.Reachable` via `World/ShoreReach`),
  durée 70-140 s, puis il réapparaît ailleurs. Remous permanent qui pulse ; repère blanc bleuté sur la minimap.
- **Combats par espèce** (`FishSpecies.FightStyle`, `Fishing/Core/FightStyle`, logique dans `QteChallenge`, testée) :
  `Calm` (jauge simple), `Nervous` (curseur entre 0,5 et 1,5× sa vitesse, `TimingGauge.SpeedMultiplier`), `Drifting`
  (la zone glisse, `DriftSpeed`), `Rusher` (la zone saute loin toutes les 1,6-3 s, annoncée 0,45 s avant : zone qui
  clignote en rouge, puis secousse), `Heavy` (tension +0,12/s, -0,3 par réussite, +0,22 par raté × racine du facteur de tension de la canne ; pleine = ligne
  cassée, `QteFailReason.LineBroke` ; la canne ralentit la tension). Titre de la jauge selon le style (« Il est lourd ! »),
  conseil au début (`FishingController.FightHint`), barre « Tension » entre les pastilles. Styles réglés dans la colonne Combat de la table des espèces d'après le vrai comportement (barracuda, brochet, crustacés : rushs ; carpe, tanche,
  carangue géante, mérou, crabe, tortue : lourds ; truites, banane de mer : fuyants ; petits poissons : nerveux).
- **Espèces longtemps cherchées** (`Fishing/Core/SearchPatience`, testé, tenu par `FishingController.Patience`, sauvegardé dans
  `SaveData.Searched`) : chaque lancer où une espèce jamais pêchée aurait pu mordre (leurre, hameçon, heure et temps bons) compte ; après 15,
  elle mord de plus en plus (+1 fois tous les 8 lancers, jusqu'à ×10). Un poisson qui s'échappe garde son compte. Rien n'est affiché.
- **Équilibre mesuré le 28 décembre 2026** (parties simulées, joueur qui va toujours au meilleur endroit : un vrai joueur est plus lent) :
  50 % des 241 espèces à la canne en 2 h 30, 90 % en 7 à 8 h, 100 % en 13 à 17 h (avant : 24 à plus de 30 h). Lourds épiques et
  légendaires : 72 % de réussite à la canne lourde, 44 % à la canne de compétition. Climats : orages 16 partout (sauf Amazonie 15), brouillard
  relevé en Banquise, fjords et Ha Long, beau temps 20 sur la Côte des Squelettes (le poisson-lune en a besoin).
- **Touche rare** (`Fishing/RareBiteEffect`, sur l'objet du `FishingController`) : quand une espèce rare ou mieux mord,
  étincelles de la couleur de la rareté qui jaillissent du bouchon (7 / 14 / 18, deux gerbes pour une légendaire) ;
  épique et légendaire : bandeau en haut (« Quelque chose de gros a mordu ! », « Une prise LÉGENDAIRE a mordu ! »),
  effacé dès que le combat commence ; flash doré pour une légendaire. L'espèce reste secrète jusqu'à la prise.
- Le poisson sous l'eau : silhouette vue de dessus (`FishShadowSprites` : fuseau au museau pointu, pectorales en ailes,
  pelviennes, queue en croissant, dos plus sombre, bords et nageoires estompés, tout le corps qui ondule), dessinée
  d'avance en 16 directions × 3 images × 4 tailles (18/26/36 px, 72 px pour les légendes), jamais tournée. Chaque
  légende a sa forme (`LegendFish.ShadowShape`) : `BodyShape.Moray` pour Tuna (long corps qui ondule tout entier, tête
  massive à la gueule ouverte, yeux qui luisent), `BodyShape.Monster` en réserve (tête à crocs, épines, barbillons,
  queue déchirée). **La position suivie est la gueule** (`FishingPrototypeView.BodyCenter`) : le poisson attend juste devant
  l'appât, museau tourné vers lui, avance jusqu'à l'hameçon à chaque titillement ; il arrive de biais (une légende
  presque de côté). Pendant la pêche, la caméra glisse vers le bouchon (`CameraFollow.LookAhead`).
- **On ne pêche pas que des poissons** : `FishSpecies` (nom de classe gardé) a un `Kind` (`CreatureKind` : poisson,
  crustacé, reptile, amphibien, céphalopode) et une `BodyShape` (silhouette sous l'eau : poisson, crabe, langouste, tortue,
  grenouille, poulpe (bras en éventail qui ondulent), calmar (seiches aussi), raie (ailes qui battent, longue queue),
  toutes dans `FishShadowSprites`, chacune animée). Dans l'aquarium, poissons et céphalopodes nagent : les
  autres (`LivesOnBottom`) coulent au fond, marchent lentement sur le sable et font des pauses (`AquariumTank`).
  Dessins des non-poissons dans `CreatureArt` (crabe, langouste, tortue ; poulpes, seiche et calmars dans `CephalopodArt`),
  même style que `DetailedFish`. Crustacés, céphalopodes, reptiles et amphibiens sont mis de côté pour la plongée (`CreatureKind.SetAside`) : fiches gardées, hors des zones.
  Messages et index écrits pour toutes les espèces (« ta prise », « Index des espèces »).
  Il reste **entièrement dans l'eau** : `FishingController.IsWater` + `FitsInWater` (museau, queue, flancs) ; point
  sous le bouchon et point de départ choisis dans l'eau, et il s'arrête plutôt que d'avancer sur le sable.
- `FishingController.PressAction()` et `Tick()` sont publics : on peut jouer le prototype par
  `unity command script eval` pour le tester sans clavier.
- Tests : `unity command test run --mode EditMode --filter FishAndChill --filter-type assembly --project-path .`

