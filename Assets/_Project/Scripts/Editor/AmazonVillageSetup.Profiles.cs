using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit au bord du fleuve Amazone : apparence, journée et répliques.</summary>
    public static partial class AmazonVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = 0, Top = top, TopColor = topColor, Bottom = bottom };

        private static CharacterLook Hatted(CharacterLook look, int hat)
        {
            look.Hat = hat;
            return look;
        }

        public static VillagerProfile[] Profiles()
        {
            var river = new[] { "FleuveAmazone" };
            VillagerProfile iara = VillagerSetup.Save("iara", "Iara", Look(4, 3, 1, 2, 2, 4),
                new NpcExtras { Skirt = new Color(0.18f, 0.52f, 0.50f), HairFlower = new Color(0.92f, 0.30f, 0.36f) },
                6f, 18.5f, 0.5f, 0.5f, 5f, 12f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Oh, bonjour ! Fais attention en marchant sur la berge, elle glisse. Moi, c'est Iara.",
                        "Tu vois ce radeau ? C'est mon potager. Sur le fleuve, la terre part avec les crues, alors je fais flotter mon jardin.",
                        "Pour l'instant, il n'y pousse pas grand-chose. Mais si tu m'aides un peu, tu verras ce qu'il deviendra !",
                    },
                    Daily = new[]
                    {
                        "Quand le fleuve monte, mon potager monte avec lui. Il n'a jamais eu les pieds mouillés.",
                        "Les tortues viennent parfois goûter mes feuilles. Je les laisse faire : elles étaient là avant moi.",
                        "Le manioc, ça se plante avec un simple bout de tige. On le pose, on attend, et un jour on a à manger pour toute la famille.",
                        "Mon grand-père dit que le fleuve donne tout, mais jamais deux fois la même chose. Il a raison, comme d'habitude.",
                        "Le matin, l'eau est si calme qu'on dirait que le radeau flotte dans le ciel.",
                    },
                    Rain = new[]
                    {
                        "La pluie ? Parfait, je n'aurai pas à arroser ! Enfin... je n'arrose jamais, je suis sur un fleuve.",
                        "Écoute la pluie sur les grandes feuilles. On dirait que la forêt applaudit.",
                    },
                    Night = new[] { "Le soir, la forêt se met à chanter. Les grenouilles d'abord, puis tout le reste." },
                    Aquarium = new[] { "{0} espèces ? Le fleuve en cache encore plein, tu sais. Il y a plus de poissons ici que d'étoiles là-haut." },
                });
            VillagerSetup.Requests(iara, river,
                new[] { "Si tu me pêches ceci : {0}, je pourrai l'échanger au marché contre des boutures. Mon potager compte sur toi !", "Un voisin me donne des graines en échange de ce poisson : {0}. Tu crois que tu peux l'attraper ?" },
                new[] { "Toujours pas de poisson ({0}) ? Mes boutures attendent, mais elles ne savent pas attendre longtemps.", "Le marché ferme bientôt... Tu as trouvé ({0}) ?" },
                new[] { "Merci ! Tiens, pour ta peine. Et viens voir le radeau tout à l'heure.", "Il est magnifique ! Avec ça, mon potager va pousser plus vite que la forêt." },
                new[] { "C'est ton seul ({0}) ? Alors non, garde-le pour ton aquarium. Mes plantes peuvent attendre un peu." });

            VillagerProfile raimundo = VillagerSetup.Save("raimundo", "Seu Raimundo", Hatted(Look(3, 0, 5, 0, 3, 2), 1),
                new NpcExtras { Beard = new Color(0.86f, 0.86f, 0.84f), Pants = new Color(0.70f, 0.62f, 0.46f) },
                6.5f, 19f, 1.8f, 0.6f, 6f, 14f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Tiens, de la visite. Je suis Raimundo, mais tout le monde m'appelle Seu Raimundo. Même les perroquets.",
                        "J'ai pêché soixante ans sur ce fleuve. Maintenant, je regarde ma petite-fille jardiner sur l'eau. C'est plus reposant.",
                        "Si tu pêches par ici, méfie-toi des piranhas. Pas parce qu'ils sont méchants : parce qu'ils sont gourmands.",
                    },
                    Daily = new[]
                    {
                        "Un jour, j'ai pêché un pirarucu plus long que ma pirogue. Enfin, presque. Bon, à peu près aussi long.",
                        "Les dauphins roses passent le soir devant la maison. Ils viennent voir si je suis toujours là.",
                        "Cauã me pose cent questions par jour. J'en connais les réponses à quatre-vingts. Pour le reste, j'invente.",
                        "Le fleuve monte de plusieurs mètres à la saison des pluies. C'est pour ça que nos maisons ont des jambes.",
                        "Iara a la main verte. Sa grand-mère aussi l'avait. Moi, j'ai la main qui sent le poisson.",
                    },
                    Rain = new[]
                    {
                        "Il pleut ? Ici, on appelle ça mardi. Et mercredi. Et jeudi aussi.",
                        "Viens sous l'auvent, on regarde tomber la pluie. C'est le meilleur spectacle du fleuve.",
                    },
                    Night = new[] { "La nuit, on entend les caïmans claquer des mâchoires. Ne t'approche pas trop du bord, hein." },
                    Aquarium = new[] { "{0} espèces ? De mon temps, on les mangeait. Maintenant, on les regarde. Les temps changent." },
                });
            VillagerSetup.Requests(raimundo, river,
                new[] { "Mes vieux bras n'arrivent plus à le sortir de l'eau : {0}. Tu me le pêches ? On le vendra pour le potager d'Iara.", "Ce soir, je voudrais cuisiner comme autrefois. Il me faut ce poisson : {0}." },
                new[] { "Alors, ce poisson ({0}) ? Moi, à ton âge, je l'aurais déjà sorti. Enfin, peut-être.", "J'attends toujours ({0}). À mon âge, attendre, c'est un métier." },
                new[] { "Ah, en voilà un beau ! Tu pêches presque aussi bien que moi. Presque.", "Merci, petit. Iara va être contente, et moi aussi." },
                new[] { "Ton seul exemplaire ({0}) ? Non, non. Un pêcheur ne donne jamais son plus beau souvenir." });

            VillagerProfile caua = VillagerSetup.Save("caua", "Cauã", Look(4, 1, 1, 1, 1, 1),
                new NpcExtras { Child = true },
                8f, 18f, 1.3f, 1.5f, 3f, 8f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Salut ! Moi c'est Cauã. Tu sais qu'un colibri, ça bat des ailes plus vite que tu clignes des yeux ?",
                        "Iara, c'est ma grande soeur. Le radeau, c'est son potager. Moi, je l'aide. Surtout pour manger.",
                    },
                    Daily = new[]
                    {
                        "J'ai vu un paresseux ce matin ! Enfin, je crois. Il n'a pas bougé de la journée.",
                        "Grand-père dit qu'il a pêché un poisson géant. Chaque fois qu'il le raconte, le poisson grandit.",
                        "Quand le potager sera fini, les colibris viendront. Iara l'a promis !",
                        "Je sais imiter le singe hurleur. Tu veux entendre ? Non ? Tant pis, c'était très bien.",
                    },
                    Rain = new[] { "Quand il pleut, je mets une grande feuille sur ma tête. C'est mon parapluie de la forêt !" },
                    Night = new[] { "Le soir, les lucioles sortent. Je les compte jusqu'à ce que je m'endorme." },
                    Aquarium = new[] { "{0} espèces ! Tu as un piranha ? Il mord ? Je peux le voir ?" },
                });
            return new[] { iara, raimundo, caua };
        }
    }
}
