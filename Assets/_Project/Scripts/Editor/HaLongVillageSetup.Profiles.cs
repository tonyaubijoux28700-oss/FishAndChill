using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit dans la baie d'Ha Long : apparence, journée et répliques.</summary>
    public static partial class HaLongVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = 0, Top = top, TopColor = topColor, Bottom = bottom };

        public static VillagerProfile[] Profiles()
        {
            var bay = new[] { "BaieHaLong" };
            var straw = new Color(0.93f, 0.84f, 0.58f);
            VillagerProfile mai = VillagerSetup.Save("mai", "Mai", Look(2, 5, 1, 1, 5, 7),
                new NpcExtras { ConicalHat = straw, Pants = new Color(0.18f, 0.17f, 0.22f) },
                6.5f, 18.5f, 5.6f, 0.7f, 4f, 10f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Mangues, fruits du dragon, citrons verts ! Ah, un nouveau visage. Moi, c'est Mai.",
                        "Ma boutique flotte, alors c'est elle qui vient à toi. Pratique, non ? Sauf quand il y a du courant.",
                        "Mes clients me paient souvent en poisson. Si tu en as un beau, on fera affaire !",
                    },
                    Daily = new[]
                    {
                        "Une barque ronde, ça tourne sur elle-même. Il faut vingt ans pour aller tout droit. Moi, j'en ai mis dix-neuf.",
                        "Le fruit du dragon, c'est beau dehors, c'est beau dedans, et ça ne goûte presque rien. Mais qu'est-ce que c'est beau !",
                        "Nam m'a pris deux mangues ce matin. Il dit que c'était le cerf-volant.",
                        "Les jonques, c'est joli, mais essaie donc de leur vendre un citron pendant qu'elles passent.",
                        "Tu vois ces pitons ? On dit qu'il y en a près de deux mille. J'ai arrêté de compter quand j'ai perdu une rame.",
                    },
                    Rain = new[]
                    {
                        "Mon chapeau est fait pour le soleil et pour la pluie. C'est le seul ici qui ne se plaint jamais.",
                        "Il pleut dans ma barque ! Bah, les fruits seront lavés.",
                    },
                    Night = new[] { "Le soir, je rentre avec la marée. Ce qui n'est pas vendu, on le mange." },
                    Aquarium = new[] { "{0} espèces dans ton aquarium ? Et pas une qui mange des mangues, je parie." },
                });
            VillagerSetup.Requests(mai, bay,
                new[] { "Une cliente me réclame ceci : {0}. Tu me le pêches, et je te paie mieux qu'en mangues.", "Ce soir, je fais une soupe aigre. Il me manque juste le poisson : {0} !" },
                new[] { "Et mon poisson ({0}) ? Ma cliente rame vite, tu sais.", "Toujours rien ({0}) ? La soupe est déjà aigre, ne la fais pas attendre." },
                new[] { "Oh, le beau morceau ! Tiens, pour toi. Et je garde la tête pour le bouillon.", "Affaire conclue ! Avec toi, c'est plus simple qu'avec les jonques." },
                new[] { "C'est ton seul ({0}) ? Alors non. On ne vend jamais le dernier de l'étal." });

            VillagerProfile bao = VillagerSetup.Save("bao", "Bao", Look(2, 6, 5, 1, 8, 7),
                new NpcExtras { Robe = new Color(0.56f, 0.36f, 0.22f), Beard = new Color(0.92f, 0.92f, 0.90f) },
                6f, 19f, 1.6f, 0.6f, 6f, 14f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Entre, entre. Enfin, reste dehors, mais entre quand même. Je suis Bao, je garde ce temple.",
                        "Trois bâtons d'encens chaque matin : un pour la mer, un pour les anciens, un pour les pêcheurs.",
                        "Le troisième, c'est donc un peu pour toi. Tu me diras s'il fonctionne.",
                    },
                    Daily = new[]
                    {
                        "J'ai balayé les marches. Le banian a attendu que je finisse, puis il a perdu ses feuilles.",
                        "On me demande souvent le secret de la patience. Je réponds toujours le lendemain.",
                        "Les buffles viennent regarder le temple. Ils ne disent rien. Ce sont mes meilleurs visiteurs.",
                        "La montagne du bout a une bouche et des dents de pierre. Elle ne mord pas, elle bâille.",
                        "La fumée monte droit ? Bonne pêche. Elle part de travers ? Bonne pêche aussi, mais avec du vent.",
                    },
                    Rain = new[]
                    {
                        "La pluie éteint mes bâtons d'encens. Alors je les rallume. Nous jouons à cela depuis quarante ans.",
                        "Écoute les tuiles. C'est la seule musique que je n'ai jamais eu besoin de répéter.",
                    },
                    Night = new[] { "Le soir vient. Je ferme la porte, mais doucement : les anciens dorment déjà." },
                    Aquarium = new[] { "{0} espèces, et toutes différentes ? La mer a plus d'imagination que moi." },
                });
            VillagerSetup.Requests(bao, bay,
                new[] { "Pour le repas du temple, les anciens aimaient ceci : {0}. M'en apporterais-tu ?", "J'ai rêvé d'un poisson : {0}. À mon âge, on écoute ses rêves, surtout ceux qui se mangent." },
                new[] { "Le poisson ({0}) viendra quand il viendra. Mais s'il venait avant midi...", "J'attends ({0}). Je fais cela très bien." },
                new[] { "Merci. Je garderai une place pour toi à la table du temple.", "Qu'il est beau. Tu vois : le troisième bâton fonctionne." },
                new[] { "Le seul que tu aies ({0}) ? Garde-le. Offrir n'est pas se priver." });

            VillagerProfile nam = VillagerSetup.Save("nam", "Nam", Look(2, 0, 1, 2, 1, 5),
                new NpcExtras { Child = true, ConicalHat = straw },
                8f, 18f, 1.3f, 1.5f, 3f, 8f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Attention à la ficelle ! C'est mon dragon. Je l'ai peint moi-même, sauf les yeux, c'est Linh.",
                        "Moi c'est Nam. J'habite là, sur l'eau. Ma chambre bouge quand un bateau passe !",
                    },
                    Daily = new[]
                    {
                        "Si je lâche la ficelle, il va jusqu'à la lune. Alors je ne lâche pas.",
                        "Un jour, il s'est accroché à une jonque. Il a voyagé plus loin que moi !",
                        "Mon record, c'est une heure sans toucher l'eau. Le cerf-volant, pas moi.",
                        "Mai dit que je lui vole des mangues. C'est le dragon. Il a faim, c'est normal.",
                    },
                    Rain = new[] { "Le dragon n'aime pas la pluie, ses couleurs coulent. Il dort sous mon lit." },
                    Night = new[] { "Encore cinq minutes... Les dragons, ça vole très bien le soir !" },
                    Aquarium = new[] { "{0} espèces ? Et tu as un dragon ? Non ? Alors j'en ai un de plus que toi." },
                });

            VillagerProfile linh = VillagerSetup.Save("linh", "Linh", Look(2, 4, 1, 1, 2, 1),
                new NpcExtras { Child = true, Pants = new Color(0.20f, 0.36f, 0.50f) },
                8f, 18f, 1.5f, 1.8f, 1f, 3f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Bonjour ! Moi c'est Linh. Nam dit que c'est son cerf-volant, mais c'est moi qui ai peint les yeux.",
                        "Tu pêches ? Nous, on a des cages pleines de poissons à côté de la maison. Je leur ai donné des noms, alors on ne peut plus les manger.",
                    },
                    Daily = new[]
                    {
                        "Le gros, dans la cage, c'est Monsieur Nouille. Il me reconnaît.",
                        "Je sais nager depuis toujours. Chez nous, si tu rates la porte, tu nages.",
                        "Quand je serai grande, je ferai le tour de tous les pitons. J'en ai déjà fait trois !",
                        "Bao m'a appris à rester immobile comme lui. J'ai tenu jusqu'à ce que je rigole.",
                    },
                    Rain = new[] { "Regarde, la mer fait des bulles ! C'est la pluie qui frappe à la porte." },
                    Night = new[] { "Le soir, on entend les poissons sous le plancher. Ils se disent bonne nuit." },
                    Aquarium = new[] { "{0} espèces ! Tu leur as toutes donné un nom ? Tu veux que je t'aide ?" },
                });
            VillagerSetup.Requests(linh, bay,
                new[] { "J'ai promis à Nam de lui montrer ce poisson : {0}. Mais je ne sais pas le pêcher... Tu m'aides ?", "Pour le dîner, j'ai le droit de choisir ! Je choisis : {0}. S'il te plaît !" },
                new[] { "Tu l'as trouvé ({0}) ? Non ? J'attends, j'attends !", "Nam dit que tu ne l'attraperas jamais ({0}). Moi, je dis que si." },
                new[] { "Ouah, il est énorme ! Tiens, c'est l'argent de ma cagnotte.", "Merci, merci ! Nam va être vert !" },
                new[] { "C'est ton seul ({0}) ? Alors il faut le garder, sinon ton aquarium sera triste." });
            return new[] { mai, bao, nam, linh };
        }
    }
}
