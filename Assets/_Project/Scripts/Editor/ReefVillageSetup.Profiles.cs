using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit sur la Grande Barrière : apparence, journée et répliques.</summary>
    public static partial class ReefVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int hat, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = hat, Top = top, TopColor = topColor, Bottom = bottom };

        public static VillagerProfile[] Profiles()
        {
            var reef = new[] { "GrandeBarriere" };
            VillagerProfile tilly = VillagerSetup.Save("tilly", "Tilly", Look(1, 4, 3, 0, 1, 3, 2),
                new NpcExtras { Pants = new Color(0.72f, 0.62f, 0.42f) },
                6.3f, 19f, 0.35f, 0.7f, 6f, 14f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Chut, pas trop fort, j'ai une patiente. Moi, c'est Tilly, je soigne les animaux marins. Et elle, dans le bassin, c'est Crêpe.",
                        "Crêpe, parce que je l'ai trouvée toute plate sur le sable, emmêlée dans un vieux filet. Elle a au moins quarante ans, et déjà son petit caractère.",
                        "Les soins, ça coûte cher. Si tu pêches pour nous, chaque poisson livré l'aidera à retrouver la mer. Regarde l'ardoise, je coche les étapes !",
                    },
                    Daily = new[]
                    {
                        "Une tortue verte, ça peut vivre plus de soixante-dix ans. Et ça ne connaît même pas la définition du mot « pressé ».",
                        "Les tortues reviennent pondre sur la plage où elles sont nées. Moi, je me perds en revenant de la boulangerie.",
                        "Tu vois un filet qui traîne ? Tu le ramasses. Tu vois un sac en plastique ? Pareil. Pour une tortue, ça ressemble à une méduse.",
                        "Ma dernière patiente était une raie. Très polie. Elle m'a piquée, mais poliment.",
                        "Papi Barnaby dit qu'il a élevé un crocodile au biberon. Il dit beaucoup de choses, papi.",
                    },
                    Rain = new[]
                    {
                        "Il pleut ! Crêpe est ravie. Elle est déjà dans l'eau, tu me diras.",
                        "La pluie des tropiques, c'est comme une douche, mais tu n'as pas choisi l'heure.",
                    },
                    Night = new[] { "La nuit, les bébés tortues suivent la lune jusqu'à la mer. Alors ici, on éteint les lampes de la plage." },
                    Aquarium = new[] { "{0} espèces à l'aquarium ? J'espère que tu leur parles. Moi, je leur parle." },
                });
            VillagerSetup.Requests(tilly, reef,
                new[] { "Le vétérinaire de la ville adore ce poisson : {0}. En échange, il me donne des pansements étanches pour Crêpe. Tu m'aides ?", "J'ai un marché avec le cuisinier du bateau de plongée. Ce poisson : {0}, contre des vitamines. Tu veux bien ?" },
                new[] { "Pas encore de poisson ({0}) ? Crêpe a tout son temps. C'est moi qui n'en ai pas.", "Il me faut toujours ce poisson : {0}. Le vétérinaire m'a rappelée deux fois." },
                new[] { "Merci ! Crêpe te remercie aussi. Enfin, elle a cligné de l'oeil.", "Génial ! Tiens, c'est pour toi. Je file m'occuper de ma patiente." },
                new[] { "C'est le seul que tu as ({0}) ? Non, non, garde-le." });

            VillagerProfile lachlan = VillagerSetup.Save("lachlan", "Lachlan", Look(2, 0, 2, 0, 1, 2, 3),
                new NpcExtras { SurfCap = new Color(1f, 0.84f, 0.20f) },
                7f, 19.3f, 0.6f, 0.9f, 5f, 12f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Salut ! Lachlan, sauveteur de cette plage. Deux ans de service, zéro noyade. Bon, il ne vient jamais personne. Mais zéro !",
                        "Nage toujours entre les drapeaux rouge et jaune. C'est la zone que je surveille. Et c'est aussi mon meilleur profil.",
                        "Tilly soigne une tortue juste à côté. Officiellement, je garde la plage. En vrai, je garde la tortue. Ne lui dis pas.",
                    },
                    Daily = new[]
                    {
                        "La crème blanche sur le nez, c'est contre le soleil. Et ça me donne un air mystérieux. Non ?",
                        "L'oiseau sur mon toit rit chaque fois que je parle. Pure coïncidence.",
                        "Hier, j'ai sauvé une glace qui tombait. Réflexe. On naît sauveteur, on ne le devient pas.",
                        "Si le courant t'emporte, ne nage pas contre lui : pars sur le côté, tranquillement. Là, je suis sérieux.",
                        "En été, les méduses arrivent. On met une combinaison. Moi, je mets une combinaison et je reste sur la plage.",
                    },
                    Rain = new[]
                    {
                        "Sous la pluie, je surveille depuis la tour. C'est exactement pareil, mais avec un sandwich.",
                        "Un vrai sauveteur n'a pas peur de l'eau. Par contre, mes cheveux...",
                    },
                    Night = new[] { "La plage est fermée. Bon, c'est une plage. Mais elle est fermée." },
                    Aquarium = new[] { "{0} espèces ? Pas mal. Et combien tu en as sauvé de la noyade ?" },
                });
            VillagerSetup.Requests(lachlan, reef,
                new[] { "J'ai parié avec un collègue que j'attraperais ce poisson : {0}. J'ai peut-être exagéré. Tu peux m'aider, discrètement ?", "Barbecue des sauveteurs ce soir ! Il manque ce poisson : {0}. La recette ira aux soins de Crêpe." },
                new[] { "Et ce poisson ({0}) ? Le barbecue refroidit. Et moi, je transpire.", "Toujours rien ({0}) ? Pas de panique. Je suis formé pour ne pas paniquer." },
                new[] { "Oui ! Je dirai que je l'ai attrapé à mains nues. Tiens, pour ton silence.", "Mission accomplie ! Par moi. Et un peu par toi. Tiens !" },
                new[] { "Attends, c'est ton seul exemplaire ({0}) ? Un sauveteur ne prend pas ça. Garde-le." });

            VillagerProfile barnaby = VillagerSetup.Save("barnaby", "Barnaby", Look(3, 0, 5, 0, 1, 8, 2),
                new NpcExtras
                {
                    Beard = new Color(0.86f, 0.85f, 0.82f), BushHat = new Color(0.56f, 0.38f, 0.22f),
                    Pants = new Color(0.46f, 0.40f, 0.30f), Jacket = new Color(0.62f, 0.52f, 0.34f),
                },
                6f, 18.8f, 0.7f, 0.5f, 7f, 16f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Tiens, de la visite. Barnaby. Soixante ans de brousse, trois serpents dans les bottes, et j'ai toujours les bottes.",
                        "Le panneau là-bas dit « attention, crocodiles ». Il est vieux, le panneau. Il n'y en a plus un seul dans cette crique. Je le saurais.",
                        "La petite Tilly, c'est ma petite-fille. Elle s'est mis en tête de sauver une tortue. Donne-lui un coup de main, et je te raconterai la fois où j'ai boxé un kangourou.",
                    },
                    Daily = new[]
                    {
                        "Le crocodile de 1974 faisait douze mètres. Quinze, avec le chapeau. Oui, il portait mon chapeau.",
                        "Les bouchons sur mon chapeau, c'est pour les mouches. Elles s'y cognent et elles réfléchissent à leur vie.",
                        "Je te le dis : pas un crocodile dans cette crique. Pourquoi tu regardes derrière moi comme ça ?",
                        "Les grandes tours rouges dans l'herbe, ce sont des termitières. Des millions d'ouvrières, et pas une qui se plaint. Enfin, je n'entends pas bien.",
                        "J'ai boxé un kangourou, une fois. Match nul. Il a demandé une revanche, j'ai déménagé.",
                    },
                    Rain = new[]
                    {
                        "Bah, une averse. En 1988, il a plu si fort que les poissons traversaient sur la piste.",
                        "Quand il pleut, la crique monte. Et avec elle, ce qu'il y a dedans. C'est-à-dire rien. Rien du tout.",
                    },
                    Night = new[] { "La nuit, tu verras peut-être deux petites lumières jaunes sur la crique. Des lucioles. Sûrement des lucioles." },
                    Aquarium = new[] { "{0} espèces ? J'en ai pêché le double. Mais personne n'était là pour voir." },
                });
            VillagerSetup.Requests(barnaby, reef,
                new[] { "J'ai promis ce poisson à la petite pour sa tortue : {0}. Mais mon dos dit non. Tu irais pour moi ?", "En 1962, j'ai pêché ce poisson avec un lacet : {0}. Aujourd'hui, je n'ai plus que des scratchs. Tu m'en rapportes un ?" },
                new[] { "Alors, ce poisson ({0}) ? En 1962, ça m'a pris quatre minutes.", "Pas encore ({0}) ? Prends ton temps. Mais reste loin de la crique. Pour rien. Comme ça." },
                new[] { "Ha ! Il est presque aussi gros que le mien. Presque. Tiens, tu l'as mérité.", "Beau travail. Je raconterai qu'il faisait deux mètres, ça te va ?" },
                new[] { "C'est ton seul ({0}) ? Alors garde-le. Une belle histoire, ça commence toujours par un seul poisson." });
            return new[] { tilly, lachlan, barnaby };
        }
    }
}
