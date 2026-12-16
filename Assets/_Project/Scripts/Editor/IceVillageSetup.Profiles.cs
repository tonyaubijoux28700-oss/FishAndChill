using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit sur la banquise : apparence, journée et répliques.</summary>
    public static partial class IceVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = 0, Top = top, TopColor = topColor, Bottom = bottom };

        public static VillagerProfile[] Profiles()
        {
            var ice = new[] { "Banquise" };
            VillagerProfile anik = VillagerSetup.Save("anik", "Anik", Look(2, 5, 5, 1, 8, 7),
                new NpcExtras { Parka = new Color(0.62f, 0.20f, 0.24f), Pants = new Color(0.30f, 0.24f, 0.24f), Braids = new Color(0.80f, 0.80f, 0.82f) },
                7f, 18.5f, 0.15f, 1.1f, 8f, 20f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Chut. Il y en a un dessous, je l'entends réfléchir.",
                        "Moi, c'est Anik. Je pêche dans ce trou depuis ce matin. Dans celui d'à côté, depuis soixante ans.",
                        "Ici, pas besoin de lancer loin : tu perces la glace devant toi, et tu attends que le poisson s'ennuie.",
                    },
                    Daily = new[]
                    {
                        "La glace parle, la nuit. Elle craque, elle chante. C'est quand elle se tait qu'il faut marcher doucement.",
                        "Ma thermos a trente ans. Le thé aussi, dit Siku. Je ne lui en donne plus.",
                        "Le renard m'a encore pris un poisson sur le séchoir. Je les compte le soir, et lui le matin.",
                        "Un bon trou, ça se referme tout seul. Un bon souvenir, jamais.",
                        "Tu as froid aux mains ? Alors bouge-les. Tu as froid aux pieds ? Alors rentre.",
                    },
                    Rain = new[] { "De la pluie, ici ! Ma mère n'en avait jamais vu. La glace n'aime pas ça, et moi non plus." },
                    Night = new[] { "Regarde bien le ciel, la nuit. Les anciens disent que l'aurore, ce sont des gens qui jouent au ballon là-haut." },
                    Aquarium = new[] { "{0} espèces dans ton aquarium ? Et combien de trous as-tu percés pour ça ?" },
                });
            VillagerSetup.Requests(anik, ice,
                new[] { "Soixante ans que je pêche, et celui-là se moque encore de moi : {0}. Va me le chercher, tu as les genoux pour.", "Pour la soupe de ce soir, il me faudrait ceci : {0}. Moi, je garde le trou." },
                new[] { "Pas encore de poisson ({0}) ? Prends ton temps. La glace ne fond pas avant l'été.", "La marmite attend ({0}). Elle est patiente, elle est en fonte." },
                new[] { "Ah, te voilà, toi ! Je parle au poisson. Merci, tu as la main du froid.", "Beau travail. Tiens, et prends un peu de thé. Non ? Tu as parlé à Siku, toi." },
                new[] { "C'est ton seul ({0}) ? Remets-le dans ton sac. Le premier, on ne le mange pas, on le montre." });

            VillagerProfile siku = VillagerSetup.Save("siku", "Siku", Look(2, 5, 1, 1, 5, 7),
                new NpcExtras { Parka = new Color(0.16f, 0.46f, 0.60f), Pants = new Color(0.22f, 0.20f, 0.28f) },
                7.5f, 18.5f, 0.3f, 1.4f, 4f, 10f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Holà, les chiens ! Pardon, ils veulent toujours dire bonjour les premiers. Moi, c'est Siku.",
                        "Je porte le courrier, le bois, le poisson... Tout ce qui tient sur un traîneau. Et parfois ce qui n'y tient pas.",
                        "Ne reste pas devant l'attelage. Ils s'arrêteraient, mais ils te lécheraient jusqu'au dégel.",
                    },
                    Daily = new[]
                    {
                        "Le gris devant, c'est le chef. Du moins, c'est ce qu'il croit. C'est la noire, derrière, qui décide.",
                        "Un chien de traîneau, ça ne s'arrête pas parce que c'est fatigué. Ça s'arrête parce que ça a senti un renard.",
                        "La crevasse bouge un peu chaque semaine. Je refais ma piste, et les chiens font semblant de la connaître.",
                        "Le vieux, près du feu, a tiré ce traîneau pendant dix ans. Maintenant, il surveille les braises.",
                    },
                    Rain = new[] { "La glace est mouillée, on va glisser jusqu'à l'épave. Les chiens adorent, pas moi." },
                    Night = new[] { "Les chiens dorment dehors, en boule, la queue sur le nez. Ils trouvent ma cabane trop chaude !" },
                    Aquarium = new[] { "{0} espèces ? Le jour où il faudra les déplacer en traîneau, ne m'appelle pas." },
                });
            VillagerSetup.Requests(siku, ice,
                new[] { "Quatre chiens, ça mange comme dix. Tu me trouverais ceci : {0} ?", "On m'a commandé ceci, de l'autre côté de la baie : {0}. Je le livre, si tu le pêches." },
                new[] { "Alors, ce poisson ({0}) ? La noire me regarde de travers.", "Le traîneau est prêt, il ne manque que la cargaison ({0})." },
                new[] { "Parfait ! Je pars avec, et les chiens ont déjà compris qui leur a donné à manger.", "Superbe ! Accroche-toi, ils vont tous vouloir te remercier en même temps." },
                new[] { "Le seul que tu aies ({0}) ? Garde-le, les chiens feront comme si de rien n'était." });

            VillagerProfile nuka = VillagerSetup.Save("nuka", "Nuka", Look(2, 0, 1, 1, 2, 1),
                new NpcExtras { Child = true, Parka = new Color(0.92f, 0.62f, 0.20f), Pants = new Color(0.28f, 0.26f, 0.36f) },
                8f, 18.5f, 0.9f, 1.5f, 3f, 8f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Attention, tu marches sur mon toit ! Enfin, sur la neige qui sera mon toit.",
                        "Moi, c'est Nuka. Je construis un igloo, un vrai. Grand-mère Anik dit qu'on commence toujours par le bas.",
                        "Si tu apportes du poisson au camp, j'aurai la force de porter les blocs. C'est de la science.",
                    },
                    Daily = new[]
                    {
                        "Il faut couper la neige qui couine sous la botte. Celle qui ne couine pas, elle triche.",
                        "Une porte, une lampe, et une place pour le vieux chien. Les grands devront se baisser.",
                        "Le renard m'a regardé travailler toute la matinée. Il n'a pas aidé.",
                        "Siku dit qu'un igloo, ça se fait en une heure. Moi, je fais un igloo qui dure.",
                    },
                    Rain = new[] { "Non, pas la pluie ! Mon mur va devenir une flaque !" },
                    Night = new[] { "Dans un igloo, une seule lampe suffit pour avoir chaud. Et pour faire des ombres de phoque sur le mur." },
                    Aquarium = new[] { "{0} espèces ? Moi j'ai {0} blocs. Non, j'ai mal compté." },
                });
            VillagerSetup.Requests(nuka, ice,
                new[] { "Sur un chantier, on a toujours faim ! Il me faudrait ceci : {0}. S'il te plaît !", "Grand-mère n'arrive pas à attraper ce poisson : {0}. Si je lui en apporte un, elle va tomber de son tabouret !" },
                new[] { "Tu l'as ({0}) ? Parce que mon bloc, là, il est lourd.", "Toujours pas ({0}) ? Je taille la neige en attendant." },
                new[] { "Ouais ! Tiens, c'est toutes mes pièces. Enfin, presque toutes.", "Trop fort ! Je vais le dire à tout le camp. Ça fait trois personnes, mais quand même." },
                new[] { "C'est ton seul ({0}) ? Garde-le, va. Je mangerai de la neige. Je plaisante !" });
            return new[] { anik, siku, nuka };
        }
    }
}
