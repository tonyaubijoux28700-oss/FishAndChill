using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit aux Maldives : apparence, journée et répliques.</summary>
    public static partial class MaldivesVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int hat, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = hat, Top = top, TopColor = topColor, Bottom = bottom };

        public static VillagerProfile[] Profiles()
        {
            var atoll = new[] { "Maldives" };
            VillagerProfile aicha = VillagerSetup.Save("aicha", "Aïcha", Look(4, 3, 1, 0, 2, 0, 1),
                new NpcExtras { Mask = new Color(1f, 0.56f, 0.16f), Skirt = new Color(0.98f, 0.46f, 0.40f), Hem = new Color(1f, 0.86f, 0.60f) },
                6.5f, 19f, 1.4f, 0.7f, 5f, 12f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Salut ! Fais attention où tu nages, il y a des bébés dans le lagon. Des bébés coraux, je veux dire. Moi, c'est Aïcha.",
                        "Une année, l'eau est devenue trop chaude, et une partie du récif a blanchi. Alors j'en replante, bouture après bouture, sur des cadres en métal.",
                        "Il me faut du matériel, et le matériel coûte cher. Si tu pêches pour nous, chaque poisson livré fera grandir le jardin.",
                    },
                    Daily = new[]
                    {
                        "Le corail, on dirait une plante, ça a l'air d'un caillou, et c'est un animal. Il a bien le droit d'hésiter.",
                        "Certains coraux poussent d'un centimètre par an. Avec eux, on apprend la patience. Ou on change de métier.",
                        "J'ai compté : j'ai passé plus de temps sous l'eau que sur un vélo. En même temps, l'île fait trois minutes à vélo.",
                        "Un poisson-clown m'a mordu le doigt ce matin. Il défend sa maison, je le comprends. Mais c'est moi qui l'ai plantée, sa maison !",
                        "Mon petit frère Yassir joue du tambour toute la journée. Heureusement, sous l'eau, on n'entend presque rien.",
                    },
                    Rain = new[]
                    {
                        "La pluie rafraîchit le lagon. Les coraux adorent. Moi aussi, je suis déjà mouillée de toute façon.",
                        "Sous l'eau, la pluie fait un bruit de friture. Va écouter, un jour.",
                    },
                    Night = new[] { "La nuit, les coraux sortent leurs petits bras pour manger. Le jour, ils font semblant d'être des cailloux." },
                    Aquarium = new[] { "{0} espèces ? Et elles vont bien ? Elles ont de la place ? Bon. Alors bravo, c'est du beau travail." },
                });
            VillagerSetup.Requests(aicha, atoll,
                new[] { "Le magasin de plongée veut ce poisson pour son menu du soir : {0}. En échange, il me donne des attaches pour mes boutures. Tu m'aides ?", "J'échange ce poisson contre un nouveau cadre en métal : {0}. Tu crois que tu peux me l'attraper ?" },
                new[] { "Toujours pas ({0}) ? Pas grave. Le corail m'a appris à attendre.", "Mes boutures attendent leur cadre. Il me faut ce poisson : {0}." },
                new[] { "Tu es génial ! Tiens, c'est pour toi. Et regarde bien le lagon.", "Parfait ! Je file accrocher de nouvelles boutures avant la marée." },
                new[] { "C'est ton seul exemplaire ({0}) ? Ah non, garde-le précieusement." });

            VillagerProfile ibrahim = VillagerSetup.Save("ibrahim", "Ibrahim", Look(4, 0, 5, 0, 3, 4, 7),
                new NpcExtras
                {
                    Beard = new Color(0.92f, 0.92f, 0.90f), Cap = new Color(0.97f, 0.96f, 0.92f),
                    Skirt = new Color(0.20f, 0.46f, 0.40f), Hem = new Color(0.92f, 0.92f, 0.90f),
                },
                6f, 19f, 1f, 0.5f, 6f, 14f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Approche, approche. Tu vois ce dhoni ? Cinquante ans qu'il me porte. Moi, je m'appelle Ibrahim, et lui, il préfère qu'on ne dise pas son âge.",
                        "Avant, on naviguait avec les étoiles, les courants et le vol des oiseaux. Maintenant, il y a un petit écran. Il tombe en panne. Pas les étoiles.",
                        "La petite Aïcha soigne le récif. Sans récif, plus de lagon, et sans lagon, plus d'île. Alors je l'aide. Toi aussi, peut-être ?",
                    },
                    Daily = new[]
                    {
                        "Quand les oiseaux blancs tournent bas au large, le thon est dessous. C'est vieux comme le monde, et ça marche mieux que l'écran.",
                        "La proue de mon dhoni monte haut, comme un cou d'oiseau. C'est pour voir loin. Et pour être beau. Surtout pour être beau.",
                        "On pêche le thon à la canne, un par un. Jamais plus que ce qu'on mange. La mer sait compter, tu sais.",
                        "Mon grand-père me disait : le sable se promène. Une plage ici cette année, là-bas l'an prochain. Il ne faut pas le vexer.",
                        "Je me repose. Oui, encore. À mon âge, c'est un métier.",
                    },
                    Rain = new[]
                    {
                        "La mousson. Le bateau se lave tout seul, c'est toujours ça de fait.",
                        "Vingt-sept petites saisons dans une année, voilà ce que disaient les anciens. Celle-ci s'appelle « prends ton parapluie ».",
                    },
                    Night = new[] { "Par une nuit sans lune, j'ai vu la mer briller comme le ciel. On ne savait plus dans quel sens naviguer." },
                    Aquarium = new[] { "{0} espèces ? J'en ai croisé autant, mais elles ne sont pas restées pour la photo." },
                });
            VillagerSetup.Requests(ibrahim, atoll,
                new[] { "Mes vieux bras ne suivent plus. Tu m'apporterais ce poisson : {0} ? Ce qu'il rapporte ira au jardin de la petite.", "Voilà longtemps que je n'ai pas mangé ce poisson : {0}. Au lait de coco, tu verrais ça..." },
                new[] { "Pas encore ({0}) ? La marée revient toujours. Toi aussi.", "J'attends ({0}). Assis. C'est la meilleure façon d'attendre." },
                new[] { "Voilà un vrai pêcheur. Tiens, tu l'as mérité.", "Beau poisson, belle prise. Le dhoni te salue." },
                new[] { "Le seul que tu as ({0}) ? Range-moi ça. On ne prend pas le dernier, jamais." });

            VillagerProfile yassir = VillagerSetup.Save("yassir", "Yassir", Look(5, 0, 1, 4, 2, 2, 1),
                new NpcExtras(),
                8f, 19.3f, 0f, 0.9f, 20f, 40f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Bienvenue au bar de la plage ! Jus de coco, eau de coco, coco. La carte est courte. Moi, c'est Yassir !",
                        "Ça, c'est mon bodu beru, « grand tambour » dans ma langue. On commence tout doucement, et à la fin tout le monde danse. C'est mathématique.",
                        "Ma soeur Aïcha fait pousser un jardin sous l'eau. Aide-la, sinon elle va me demander de plonger, et j'ai horreur d'avoir les cheveux mouillés.",
                    },
                    Daily = new[]
                    {
                        "Le secret du rythme, c'est les silences. Le secret du jus de coco, c'est la coco.",
                        "Tu as vu le bernard-l'ermite ? Il a volé une demi-noix de coco au bar. Maintenant, c'est sa maison. Je n'ai pas osé la reprendre.",
                        "Mon meilleur client, c'est Ibrahim. Il ne boit rien, mais il reste longtemps.",
                        "Un jour, une raie manta est venue juste devant la plage pendant que je jouais. Depuis, je joue tous les jours. On ne sait jamais.",
                        "J'ai appris le tambour tout petit. Les voisins aussi, du coup.",
                    },
                    Rain = new[]
                    {
                        "Quand il pleut, le toit du bar fait la batterie. On joue à deux !",
                        "Viens t'abriter ! Ici, on n'est mouillé que d'un côté.",
                    },
                    Night = new[] { "La nuit, le sable est encore chaud. Le tambour aussi." },
                    Aquarium = new[] { "{0} espèces ! Tu m'en laisses une pour danser ? Non ? Dommage, le poisson-coffre a l'air d'avoir le sens du rythme." },
                });
            VillagerSetup.Requests(yassir, atoll,
                new[] { "Ce soir, grillades au bar ! Il ne me manque que ce poisson : {0}. La moitié de la recette ira au jardin de ma soeur.", "Un client me réclame ce poisson : {0}. J'ai dit « bien sûr ! ». Je n'aurais pas dû. Aide-moi." },
                new[] { "Et mon poisson ({0}) ? Le client en est à sa quatrième coco.", "Toujours pas ({0}) ? Je vais jouer plus fort, ça l'attirera peut-être." },
                new[] { "Ouais ! Celle-là, je te la joue au tambour !", "Tu me sauves la soirée ! Tiens, et la prochaine coco est pour moi." },
                new[] { "Attends, c'est ton seul ({0}) ? Garde-le, je servirai du coco grillé." });
            return new[] { aicha, ibrahim, yassir };
        }
    }
}
