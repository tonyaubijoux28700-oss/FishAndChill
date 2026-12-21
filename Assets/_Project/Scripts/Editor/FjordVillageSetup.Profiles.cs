using FishAndChill.Player;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Qui vit dans les fjords de Norvège : apparence, journée et répliques.</summary>
    public static partial class FjordVillageSetup
    {
        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = 0, Top = top, TopColor = topColor, Bottom = bottom };

        public static VillagerProfile[] Profiles()
        {
            var fjord = new[] { "FjordsNorvege" };
            VillagerProfile ingrid = VillagerSetup.Save("ingrid", "Ingrid", Look(0, 2, 5, 3, 4, 0),
                new NpcExtras
                {
                    Beanie = new Color(0.80f, 0.22f, 0.20f), Jacket = new Color(0.96f, 0.76f, 0.20f),
                    Braids = new Color(0.84f, 0.84f, 0.82f), Pants = new Color(0.18f, 0.22f, 0.32f),
                },
                6f, 19f, 1.2f, 0.6f, 5f, 12f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Hei ! Attention aux copeaux, ils piquent. Je suis Ingrid. Quarante ans de pêche sur ce fjord, et toujours aussi froide, l'eau.",
                        "Ce que tu vois sur les tréteaux, c'est la quille de la barque de mon père. La vieille a pourri l'hiver dernier, alors je la rebâtis.",
                        "Il me manque du bois, des clous, du goudron... Si tu pêches pour moi, chaque poisson vendu fera avancer le chantier.",
                    },
                    Daily = new[]
                    {
                        "Mon père disait : une barque, c'est un arbre qui a appris à nager. Il ne disait pas grand-chose, mais il le disait bien.",
                        "Le goudron de pin, ça protège le bois et ça parfume tout le village. Le pasteur dit que ça sent l'enfer. Moi, ça sent l'été.",
                        "Sander veut que je peigne un dragon sur la proue. Je lui ai dit qu'on verrait. Ça veut dire non, mais il ne le sait pas encore.",
                        "La morue sèche sur le séchoir tout l'hiver. Le vent fait le travail, nous on attend. C'est un bon métier, attendre.",
                        "En été, le soleil ne se couche presque pas. Les poissons ne savent plus quand dormir. Moi non plus.",
                    },
                    Rain = new[]
                    {
                        "De la pluie ? Ici, c'est juste le fjord qui monte voir comment on va.",
                        "Un vrai ciré, ça ne craint rien. Mon chapeau, par contre, il est en laine. Il sent le mouton mouillé.",
                    },
                    Night = new[] { "La nuit tombe. Je range les outils, sinon les trolls viennent les emprunter. C'est ce qu'on raconte, en tout cas." },
                    Aquarium = new[] { "{0} espèces ? Mon père n'en connaissait que trois : la morue, le hareng, et celle qui s'est échappée." },
                });
            VillagerSetup.Requests(ingrid, fjord,
                new[] { "Le marchand du port me paie bien pour ce poisson : {0}. Avec ça, j'achète des planches de chêne. Tu me le pêches ?", "Il me faut ce poisson : {0}. Le forgeron l'échange contre une boîte de clous." },
                new[] { "Toujours pas de poisson ({0}) ? Ma barque attend, et elle a de la patience. Plus que moi.", "Le chantier ne bouge pas sans ({0}). Les tréteaux commencent à s'ennuyer." },
                new[] { "Takk ! Merci ! Tiens, pour ta peine. Et viens voir le chantier demain.", "Un bien beau poisson. Mon père l'aurait accroché au mur, moi je l'échange contre du bois." },
                new[] { "C'est le seul que tu as ({0}) ? Non, garde-le. Un pêcheur ne vend pas sa première prise." });

            VillagerProfile halvor = VillagerSetup.Save("halvor", "Halvor", Look(1, 0, 5, 1, 8, 0),
                new NpcExtras { Robe = new Color(0.13f, 0.13f, 0.17f), Glasses = true },
                7f, 19.5f, 1.6f, 0.55f, 6f, 14f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Bienvenue, voyageur. Je suis Halvor, le pasteur de ce petit village. Petite église, petit village, mais grands hivers.",
                        "Si tu cherches le calme, tu es au bon endroit. Si tu cherches autre chose... il y a du poisson. Beaucoup de poisson.",
                        "Tu as vu Ingrid ? Elle rebâtit la barque de son père. Je l'aide comme je peux, c'est-à-dire en lui portant du café.",
                    },
                    Daily = new[]
                    {
                        "Le clocher grince quand le vent vient du nord. Je lui ai demandé d'arrêter. Il n'écoute pas, comme mes paroissiens.",
                        "Le dimanche, je prêche devant douze personnes, trois mouettes et un chat. Le chat est le plus attentif.",
                        "La cascade, au fond du fjord, ne s'arrête jamais. Même en hiver, elle chante sous la glace.",
                        "J'ai les lunettes embuées six mois par an. Les six autres, je les perds.",
                        "On dit qu'un poisson géant vit au fond du fjord. Je ne l'ai jamais vu. Mais je ne l'ai jamais cherché non plus.",
                    },
                    Rain = new[]
                    {
                        "Ah, la pluie. Elle lave les toits, remplit les tonneaux et fait taire les mauvaises langues. Un vrai miracle quotidien.",
                        "Entre un instant sous le porche. On voit le fjord d'ici, et on reste au sec.",
                    },
                    Night = new[] { "Il se fait tard. Je vais allumer une bougie à la fenêtre, pour ceux qui sont encore en mer." },
                    Aquarium = new[] { "{0} espèces ? Toute une création dans un seul bâtiment. Je suis impressionné, et un peu jaloux." },
                });
            VillagerSetup.Requests(halvor, fjord,
                new[] { "Pour le repas des anciens, après l'office, il me faudrait ce poisson : {0}. Ce qu'il en reste ira au chantier d'Ingrid.", "Une vieille dame du village rêve de ce poisson : {0}. Tu me ferais une grande joie." },
                new[] { "Le poisson ({0}) viendra, j'en suis sûr. La foi, c'est mon métier.", "J'attends toujours ({0}). Sans impatience. Enfin, presque sans." },
                new[] { "Merci, mon enfant. Prends ceci, et passe donc à l'église, il y a toujours du café.", "Magnifique ! Les anciens vont en parler tout l'hiver." },
                new[] { "Ton seul exemplaire ({0}) ? Garde-le. Je ne voudrais pas qu'un don te prive." });

            VillagerProfile sander = VillagerSetup.Save("sander", "Sander", Look(0, 1, 2, 1, 0, 1),
                new NpcExtras { Child = true, Beanie = new Color(0.24f, 0.44f, 0.74f) },
                8f, 18.5f, 1.3f, 1.5f, 3f, 8f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Salut ! Moi c'est Sander. Tu as vu la barque ? Quand elle sera finie, mormor m'apprendra à la barrer !",
                        "Mormor, ça veut dire grand-mère. La mère de ma mère. C'est Ingrid. Elle sait tout faire, sauf les crêpes.",
                    },
                    Daily = new[]
                    {
                        "J'ai vu un aigle pêcher un poisson plus gros que lui ! Enfin, presque aussi gros.",
                        "Je voudrais un dragon sur la proue, comme les Vikings. Mormor dit « on verra ». Ça veut dire oui, je crois.",
                        "En hiver, il fait nuit toute la journée. On va à l'école avec une lampe sur le front.",
                        "Le pasteur m'a dit qu'il y a un monstre au fond du fjord. Je vais le pêcher. Mais pas aujourd'hui.",
                    },
                    Rain = new[] { "Quand il pleut, je saute dans toutes les flaques. Mormor dit que je suis plus mouillé que le fjord." },
                    Night = new[] { "Le soir, on boit du chocolat chaud et mormor raconte des histoires de trolls. J'ai pas peur. Un peu." },
                    Aquarium = new[] { "{0} espèces ! Tu as un poisson-dragon ? Non ? Alors moi j'en dessinerai un sur la barque." },
                });
            return new[] { ingrid, halvor, sander };
        }
    }
}
