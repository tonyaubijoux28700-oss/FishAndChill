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
- **Pas** tous les 1,45 case, selon le sol (`Ground`) : sable, herbe, neige (Banquise), pierre (pavés, grotte,
  laboratoire, aquarium, phare), bois (pontons, maisons). Pas sourds et discrets : `Doux` (sol mou) et `Net` (sol dur) ;
  une première série plus aiguë (froissement) a été refusée. La pluie doit rester basse (trop forte au premier essai).
- **Ambiance** : quatre vagues mêlées au hasard, plus fortes près de l'eau ; pluie selon la météo ; grillons de 19 h 30 à
  6 h 30, sauf sous la pluie. Tout est étouffé à l'intérieur.
- **Musique** : une seule, de plage ; écran titre, Mahana, Grande Barrière et Maldives. 40 s de silence entre deux passages,
  coupée pendant un combat de légende. Réglage « Musique » du menu pause (`SoundOptions`), en plus du volume général.
- Calculs purs dans `SoundMath`, testés (`SoundTests` vérifie aussi que chaque son et chaque zone sont remplis).
- Pas encore de son : tonnerre, animaux, habitants, musiques des autres zones.
