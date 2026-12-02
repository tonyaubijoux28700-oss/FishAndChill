using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Les dix trésors enterrés, un par zone : leur nom, ce qu'en dit la fiche, et l'ordre de la collection (celui des
    /// zones). Les clés sont les identifiants des zones (noms de leurs assets).
    /// </summary>
    public static class TreasureLore
    {
        public struct Treasure
        {
            public string ZoneId;
            public string Name;
            public string Note;
        }

        private static readonly Treasure[] All =
        {
            new Treasure { ZoneId = "IleMahana", Name = "Pendentif tiki en or",
                Note = "Un petit dieu aux grands yeux, les mains sur le ventre. On le portait pour revenir vivant de la haute mer." },
            new Treasure { ZoneId = "LacAnnecy", Name = "Pièce française en argent",
                Note = "Un écu frappé d'un coq, usé par des milliers de doigts. Le passeur du lac se faisait payer avec, autrefois." },
            new Treasure { ZoneId = "FleuveAmazone", Name = "Écaille de Yara",
                Note = "Une écaille grande comme une main, qui change de couleur dans la lumière. Yara, la sirène du fleuve, en perd une par siècle." },
            new Treasure { ZoneId = "BaieJaponaise", Name = "Oeuf de Jorogumo",
                Note = "Un cocon de soie dorée, encore tiède. La Jorogumo, femme-araignée des cascades d'Izu, ne pond qu'un oeuf par vie." },
            new Treasure { ZoneId = "GrandeBarriere", Name = "Corail préhistorique",
                Note = "Une branche de corail changée en pierre, plus vieille que les dinosaures. Le récif d'avant le récif." },
            new Treasure { ZoneId = "Maldives", Name = "Poudre d'or",
                Note = "Une fiole bouchée de cire, pleine d'or fin comme du sable. Un sultan la gardait pour les jours de famine." },
            new Treasure { ZoneId = "CoteDesSquelettes", Name = "Crâne de monstre",
                Note = "Ni baleine, ni requin, ni rien de connu. Les crocs sont plus longs qu'un doigt. La côte n'a pas fini de garder ses secrets." },
            new Treasure { ZoneId = "FjordsNorvege", Name = "Violon Hardanger de Fossegrim",
                Note = "Le violon du Fossegrim, l'esprit des chutes. Ses cordes cachées vibrent toutes seules quand l'eau tombe tout près." },
            new Treasure { ZoneId = "BaieHaLong", Name = "Queue du dragon",
                Note = "Le bout de la queue du dragon qui, dit-on, a creusé la baie en plongeant dans la mer. Ses écailles sont encore humides." },
            new Treasure { ZoneId = "Banquise", Name = "Fossile gelé",
                Note = "Une ammonite prise dans un bloc de glace qui ne fond jamais. Elle nageait ici quand la banquise était une mer chaude." },
        };

        /// <summary>Nombre de trésors (un par zone).</summary>
        public static int Count => All.Length;

        /// <summary>Les zones à trésor, dans l'ordre de la collection.</summary>
        public static IEnumerable<string> ZoneIds
        {
            get
            {
                foreach (Treasure t in All) yield return t.ZoneId;
            }
        }

        public static int IndexOf(string zoneId)
        {
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].ZoneId == zoneId) return i;
            }

            return -1;
        }

        public static bool Has(string zoneId) => IndexOf(zoneId) >= 0;

        public static Treasure At(int index) => All[index];

        public static string NameOf(string zoneId)
        {
            int i = IndexOf(zoneId);
            return i >= 0 ? All[i].Name : string.Empty;
        }
    }
}
