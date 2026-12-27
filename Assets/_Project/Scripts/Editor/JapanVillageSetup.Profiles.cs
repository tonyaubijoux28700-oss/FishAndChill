using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit dans la baie d'Izu, en plus de Chiyo : apparence, journée et répliques.</summary>
    public static partial class JapanVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int hat, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = hat, Top = top, TopColor = topColor, Bottom = bottom };

        public static VillagerProfile[] Profiles()
        {
            var bay = new[] { "BaieJaponaise" };
            VillagerProfile hana = VillagerSetup.Save("hana", "Hana", Look(0, 4, 1, 0, 1, 8, 3),
                new NpcExtras { Skirt = new Color(0.86f, 0.20f, 0.16f), HairFlower = new Color(1f, 0.94f, 0.96f) },
                6f, 19f, 0.05f, 0.7f, 8f, 16f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Bonjour ! Je suis Hana, la gardienne du sanctuaire. Attention, tu marches sur mon tas. Ce n'est rien, il était raté.",
                        "Je balaie les pétales. J'ai commencé il y a trois ans. Je sens que j'y suis presque.",
                        "Tu vois le bassin, juste là ? Avant, il était plein de carpes de toutes les couleurs. Si tu pêches pour nous, on pourra le remettre en état. Une carpe après l'autre !",
                    },
                    Daily = new[]
                    {
                        "Les cerisiers fleurissent une dizaine de jours par an. Sauf ici. Personne ne sait pourquoi. Mon balai non plus.",
                        "Le grand portail rouge s'appelle un torii. Quand tu passes dessous, tu entres chez les esprits. Essuie tes pieds, s'il te plaît.",
                        "Une carpe koï peut vivre plus de cinquante ans. Elle reconnaît celui qui la nourrit. Et elle fait semblant de ne pas voir les autres.",
                        "J'ai demandé un petit miracle au sanctuaire : moins de vent. J'ai reçu plus de pétales.",
                        "Genzo me garde toujours un poisson séché. Son chat me le reprend toujours.",
                    },
                    Rain = new[]
                    {
                        "Les pétales mouillés collent au balai. Et au sol. Et à moi.",
                        "Quand il pleut, les carpes montent à la surface. Elles croient qu'on leur lance à manger.",
                    },
                    Night = new[] { "La nuit, les lanternes s'allument le long de l'allée. Les esprits rentrent chez eux. Moi aussi." },
                    Aquarium = new[] { "{0} espèces ! Il te faudrait un sanctuaire. Et quelqu'un pour balayer devant." },
                });
            VillagerSetup.Requests(hana, bay,
                new[] { "Pour la fête du sanctuaire, il nous faut une offrande : ce poisson, {0}. Le vieux vendeur de carpes l'adore, il nous fera un prix. Tu m'aides ?", "J'ai promis ce poisson au jardinier : {0}. En échange, il s'occupe du bassin avec nous. Tu veux bien ?" },
                new[] { "Pas encore de poisson ({0}) ? Pas de souci. Moi non plus, je n'ai pas fini.", "J'attends toujours ce poisson : {0}. J'ai fait un tas exprès pour patienter." },
                new[] { "Merci ! Les esprits sont contents. Ils ont soufflé sur mon tas, ça veut dire oui.", "Magnifique ! Tiens, c'est pour toi. Et ne marche pas sur le tas en partant." },
                new[] { "C'est le seul que tu as ({0}) ? Alors garde-le. Les esprits comprendront." });

            VillagerProfile genzo = VillagerSetup.Save("genzo", "Genzo", Look(3, 6, 5, 0, 1, 8, 1),
                new NpcExtras
                {
                    Hachimaki = new Color(0.96f, 0.96f, 0.94f), Beard = new Color(0.82f, 0.82f, 0.80f),
                    Jacket = new Color(0.20f, 0.30f, 0.52f), Pants = new Color(0.30f, 0.30f, 0.34f),
                },
                5.3f, 18.6f, 0.35f, 0.5f, 7f, 15f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Hm. Un pêcheur. Genzo, pareil. Ma barque et moi, on a le même âge. Elle fuit moins que moi.",
                        "Le chat, c'est Sashimi. Je ne l'ai pas choisi. Il a choisi mes poissons, et je suis venu avec.",
                        "La petite Hana veut ramener des carpes dans le bassin. Rends-nous service avec ta canne, et on lui fait la surprise. Enfin, une carpe à la fois.",
                    },
                    Daily = new[]
                    {
                        "Un poisson séché au soleil, c'est meilleur le lendemain. Encore faut-il qu'il y ait un lendemain. Sashimi, descends de là !",
                        "Ce matin, j'avais quatre poissons sur la corde. Ce soir, j'en aurai trois et un chat qui dort.",
                        "Chiyo ? Elle était déjà vieille quand j'étais gamin. Bon. Tu n'aurais pas vu mon chat ?",
                        "Les deux rochers dans la mer, attachés par une corde, on dit que c'est un couple marié. Comme Fumiko et moi. Sauf qu'eux, ils ne parlent pas de singes.",
                        "Si la mer est trop calme, méfie-toi. Si elle est agitée, méfie-toi aussi. C'est tout ce que je sais, et j'ai mis soixante ans.",
                    },
                    Rain = new[]
                    {
                        "Il pleut sur mes poissons secs. Ce sont redevenus des poissons.",
                        "Sashimi déteste la pluie. Il est sous ma barque. Il fait comme si c'était son idée.",
                    },
                    Night = new[] { "La nuit, les calmars montent vers la lumière. Les vieux pêcheurs, eux, montent se coucher." },
                    Aquarium = new[] { "{0} espèces, et aucune à sécher ? Quel gâchis. Enfin, c'est joli." },
                });
            VillagerSetup.Requests(genzo, bay,
                new[] { "Je voulais pêcher ce poisson : {0}. Mais Sashimi a mangé l'appât, puis le bouchon. Tu y vas pour moi ?", "L'éleveur de carpes est un vieux copain. Il échange contre ce poisson : {0}. Tu m'en rapportes un ?" },
                new[] { "Alors, ce poisson ({0}) ? Prends ton temps. Le chat, lui, il attend.", "Toujours pas ({0}) ? La mer n'est pas une boutique. C'est dommage, d'ailleurs." },
                new[] { "Hm. Belle bête. Venant de moi, c'est un très grand compliment. Tiens.", "Parfait. Cache-le vite, il nous regarde. Pas le poisson. Le chat." },
                new[] { "Tu n'en as qu'un ({0}) ? Garde-le. Et surtout, garde-le loin du chat." });

            VillagerProfile fumiko = VillagerSetup.Save("fumiko", "Fumiko", Look(1, 5, 1, 0, 1, 5, 1),
                new NpcExtras { Robe = new Color(0.56f, 0.34f, 0.62f), Apron = new Color(0.96f, 0.92f, 0.86f) },
                5.6f, 18.4f, 0.25f, 0.8f, 7f, 14f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Bienvenue au bain chaud de la baie ! Je suis Fumiko, la patronne. C'est complet. Oui, encore.",
                        "Ils sont arrivés un matin d'hiver, pour cinq minutes. C'était il y a deux ans. Le gros m'a même pris une serviette.",
                        "Mon mari, c'est Genzo, sur la plage. Il pêche, moi je négocie avec des singes. Aide-nous pour le bassin de Hana : au moins, les carpes, ça ne pique pas les savons.",
                    },
                    Daily = new[]
                    {
                        "Tu as vu ? Dès que je parle, ils se tournent. Quatre dos. Quatre !",
                        "L'eau vient du volcan. Elle est bien chaude, elle détend, elle rend la peau douce. Regarde-les. Ils ont une peau de bébé.",
                        "On se lave avant d'entrer dans le bain, c'est la règle. Eux aussi, ils le font. Je ne peux même pas les mettre dehors pour ça.",
                        "J'ai mis un panneau « interdit aux singes ». Ils s'en servent pour poser leurs affaires.",
                        "Le petit m'a offert une noisette, hier. Ce n'est pas un loyer. Mais c'est un début.",
                    },
                    Rain = new[]
                    {
                        "Un bain chaud sous la pluie, il n'y a rien de meilleur. Enfin, c'est ce qu'ils ont l'air de penser.",
                        "Avec la pluie, le bain déborde. Les singes, eux, ne bougent pas d'un poil.",
                    },
                    Night = new[] { "Le soir, le bain ferme. Je le dis bien fort. Personne ne sort." },
                    Aquarium = new[] { "{0} espèces, et elles restent toutes dans leur bassin ? Il faudra m'expliquer comment tu fais." },
                });
            VillagerSetup.Requests(fumiko, bay,
                new[] { "J'ai de vrais clients demain. Avec des tickets ! Je voudrais leur servir ce poisson : {0}. Tu me le trouves ?", "Le marchand de carpes vient prendre un bain. Il aime ce poisson : {0}. S'il est content, il fera un geste pour le bassin. Tu m'aides ?" },
                new[] { "Et ce poisson ({0}) ? Mes clients attendent. Ceux qui paient, je veux dire.", "Pas encore ({0}) ? Respire. Prends un bain. Ah non, c'est vrai, c'est complet." },
                new[] { "Merci mille fois ! Tiens, voilà pour toi. Et une serviette gratuite, si j'en retrouve une.", "Quel beau poisson ! Vite, à la cuisine, avant que le gros ne le voie." },
                new[] { "C'est ton seul ({0}) ? Garde-le, voyons. Ici, on sait ce que c'est, de ne plus rien avoir à soi." });
            return new[] { hana, genzo, fumiko };
        }
    }
}
