# Son

Premier lot posé le 16 décembre 2026, à l'essai. De **vrais sons** en CC0, jamais de bruitages fabriqués par code.
Provenance et licences : `Assets/_Project/Audio/LICENCES.md` (à compléter pour chaque son ajouté).

- **`Sound/SoundDirector`** (sur l'objet de la partie) écoute le jeu et joue tout ; les autres systèmes ne le
  connaissent pas. Nouveau bruitage : une valeur à la fin de `SoundId`, une ligne dans `Editor/SoundSetup`, un `Play`.
- **`Data/Sons.asset`** (`SoundBank`) : clips, volumes, hauteurs et ambiance de chaque zone. Écrit par `Editor/SoundSetup` :
  changer les chiffres là, puis **FishAndChill → Prototype → Installer seulement les sons** (quelques secondes, pas de
  régénération de carte). Remplacer un son : même nom de fichier dans `Audio/`. Nouvelle zone : sa ligne `ZoneAmbience`.
- **Pêche** : fil au lancer et moulinet pendant le combat (même boucle), plouf, titillement, touche, coup réussi ou raté,
  prise, prise rare (nouvelle espèce, record, bouteille, fragment, oeuf, trésor, légende), poisson perdu.
- **Épuisette et cartes** : plouf de l'épuisette qui plonge dans la flaque et bruit de sacoche quand une bête part dans
  le sac (`TidePoolGame.Scooped` / `CritterBagged`) ; à la boutique de cartes, booster déchiré, cartes posées, carte
  retournée (`CardShopMenu.PackTorn` / `CardsDealt` / `CardFlipped`). Le `SoundDirector` trouve ces deux écrans tout seul.
- **Voix des habitants** (parler inventé) : 18 syllabes d'une vraie voix d'homme (`Audio/Voix`), une par groupe de voyelles
  pendant que la réplique s'écrit (`UI/Talk`, calcul pur `Sound/SpeechMath`). Chaque habitant a sa hauteur, son rythme
  et son volume : table `VillagerVoice` dans `Editor/SoundSetup`, au nom du bandeau (**nouvel habitant : sa ligne**, un test le
  vérifie). La voix monte avant un « ? » ; les répliques entre parenthèses et les pensées sont muettes. Pendant un dialogue,
  mer, vent et musique baissent (`SoundDirector.TalkDuck`) : au premier essai, les voix étaient noyées dessous.
  **Tout écran où quelqu'un parle passe par `UI/Talk`** : `Type` si le texte s'écrit (dialogues, Dr Hina Teva), `Say` s'il
  s'affiche d'un coup (marchand, animalerie, boutique de vêtements, cartes, conseils de la fouille ; seul ce qui est entre « » est dit).
- **Fouille d'un fossile** (`FossilDigGame.Struck` / `Brushed` / `Freed`) : vrais coups d'un tailleur de pierre (ceux du pack
  de casse ont été refusés), pinceau tant qu'on frotte, craquement quand le fossile se fend, son de prise rare une fois dégagé.
- **Voyage** (`TravelMenu.Departed` / `Arrived`) : la toile claque et le bois grince (`SoundDirector.SailPlan`), l'étrave fend l'eau pendant la traversée (mer et
  musique baissées ; **l'eau doit rester basse** : trop forte au premier essai, on n'entendait que des vagues), la coque touche le ponton à l'arrivée. Pas de moteur : c'est un voilier.
- **Tonnerre** 0,5 à 1,8 s après l'éclair, un seul à la fois ; **plouf** quand on dépose de nouvelles espèces à l'aquarium.
- **Pas** tous les 1,45 case, selon le sol (`Ground`) : sable, herbe, neige (Banquise), pierre (pavés, grotte,
  laboratoire, aquarium, phare), bois (pontons, maisons). Pas sourds et discrets : `Doux` (sol mou) et `Net` (sol dur) ;
  une première série plus aiguë (froissement) a été refusée. La pluie doit rester basse (trop forte au premier essai).
- **Ambiance** : quatre vagues mêlées au hasard, plus fortes près de l'eau ; pluie selon la météo ; grillons de 19 h 30 à
  6 h 30, sauf sous la pluie. **Vent** et **oiseaux** (le jour, pas sous la pluie) selon la zone (`ZoneAmbience.Wind` /
  `Birds`) : vent fort sur la Banquise, la Côte des Squelettes et les fjords ; oiseaux à Annecy, en Amazonie (en attendant
  un vrai son de jungle CC0), un peu à Ha Long, au Japon, à Mahana. Salles à part : la **grotte de Chiyo** (souffle sourd et
  gouttes) et l'**aquarium** (deux boucles de bulles) ; le dehors s'y tait. Tout est étouffé à l'intérieur.
  Mouettes essayées puis refusées (Solo Seagull Sound Effects).
- **Musique** : une seule, de plage ; écran titre, Mahana, Grande Barrière et Maldives. 40 s de silence entre deux passages,
  coupée pendant un combat de légende. Réglage « Musique » du menu pause (`SoundOptions`), en plus du volume général.
- Calculs purs dans `SoundMath`, testés (`SoundTests` vérifie aussi que chaque son et chaque zone sont remplis).
- Pas encore de son : animaux, petits objets (tambour de Yassir, kookaburra, bambou d'Izu : remis à plus tard), musiques des autres zones, vraie jungle pour l'Amazonie.
