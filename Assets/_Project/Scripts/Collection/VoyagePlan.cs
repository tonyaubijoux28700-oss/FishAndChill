using System;
using System.Collections.Generic;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Le déroulé du jeu : les chapitres, du lagon aux mers dangereuses. Chacun a son voilier, ce qu'il faut pour le réparer
    /// (espèces à l'aquarium, une légende vaincue dans le chapitre d'avant), ses zones et le prix de leur licence. Généré
    /// par <c>Editor/VoyageSetup</c> dans <c>Data/Voyage.asset</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "FishAndChill/Déroulé du voyage", fileName = "Voyage")]
    public sealed class VoyagePlan : ScriptableObject
    {
        [Serializable]
        public sealed class Stage
        {
            public string Name;
            [Tooltip("La réparation du voilier, avec son article : « une voile neuve ».")] public string Repair;
            [Tooltip("Le voilier à quai pendant ce chapitre.")] public Sprite Boat;
            [Min(0)] public int Species;
            [Min(0)] public int Price;
            public Licence[] Licences = new Licence[0];
        }

        [Serializable]
        public sealed class Licence
        {
            public FishingZone Zone;
            public Sprite Stamp;
        }

        [SerializeField] private Stage[] _stages = new Stage[0];
        [SerializeField, Tooltip("Le carnet ouvert, vide.")] private Sprite _book;
        [SerializeField, Tooltip("L'emplacement d'un tampon pas encore obtenu.")] private Sprite _emptyStamp;
        [SerializeField, Tooltip("Cadenas doré (licence à vendre).")] private Sprite _openLock;
        [SerializeField, Tooltip("Cadenas gris (trop loin pour le voilier).")] private Sprite _farLock;
        [SerializeField, Tooltip("Brume posée sur les zones trop lointaines.")] private Sprite _mist;

        public IReadOnlyList<Stage> Stages => _stages;
        public Sprite Book => _book;
        public Sprite EmptyStamp => _emptyStamp;
        public Sprite OpenLock => _openLock;
        public Sprite FarLock => _farLock;
        public Sprite Mist => _mist;

        /// <summary>Le nombre de licences, toutes zones confondues.</summary>
        public int LicenceCount
        {
            get
            {
                int count = 0;
                foreach (Stage stage in _stages) count += stage.Licences.Length;
                return count;
            }
        }

        /// <summary>Un chapitre, compté à partir de 1 (null hors du jeu).</summary>
        public Stage At(int chapter) => chapter >= 1 && chapter <= _stages.Length ? _stages[chapter - 1] : null;

        /// <summary>Le chapitre d'une zone (0 : pas une zone à licence).</summary>
        public int ChapterOf(string zoneId)
        {
            for (int i = 0; i < _stages.Length; i++)
            {
                foreach (Licence licence in _stages[i].Licences)
                {
                    if (licence.Zone != null && licence.Zone.Id == zoneId) return i + 1;
                }
            }

            return 0;
        }

        public Licence Find(string zoneId)
        {
            foreach (Stage stage in _stages)
            {
                foreach (Licence licence in stage.Licences)
                {
                    if (licence.Zone != null && licence.Zone.Id == zoneId) return licence;
                }
            }

            return null;
        }

        /// <summary>
        /// Le voilier peut-il passer au chapitre suivant ? Assez d'espèces à l'aquarium, et une légende vaincue dans une zone
        /// du chapitre où l'on est.
        /// </summary>
        public bool ReadyFor(int next, int species, ICollection<string> beatenZones)
        {
            Stage stage = At(next);
            return stage != null && species >= stage.Species && LegendBeaten(next, beatenZones);
        }

        /// <summary>Une légende du chapitre d'avant <paramref name="next"/> a-t-elle été vaincue ?</summary>
        public bool LegendBeaten(int next, ICollection<string> beatenZones)
        {
            Stage before = At(next - 1);
            if (before == null) return true;
            foreach (Licence licence in before.Licences)
            {
                if (licence.Zone != null && beatenZones.Contains(licence.Zone.Id)) return true;
            }

            return false;
        }

        /// <summary>Reprise d'une ancienne partie : le chapitre le plus lointain parmi les zones déjà visitées.</summary>
        public int FarthestOf(IEnumerable<string> zoneIds)
        {
            int farthest = 1;
            foreach (string id in zoneIds) farthest = Math.Max(farthest, ChapterOf(id));
            return farthest;
        }

        /// <summary>Les noms des zones d'un chapitre : « Lac d'Annecy, Fleuve Amazone ou Baie d'Izu ».</summary>
        public string ZoneNames(int chapter, string last)
        {
            Stage stage = At(chapter);
            if (stage == null) return string.Empty;
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < stage.Licences.Length; i++)
            {
                if (i > 0) text.Append(i == stage.Licences.Length - 1 ? $" {last} " : ", ");
                text.Append(stage.Licences[i].Zone != null ? stage.Licences[i].Zone.DisplayName : "?");
            }

            return text.ToString();
        }

#if UNITY_EDITOR
        public void Configure(Stage[] stages, Sprite book, Sprite emptyStamp, Sprite openLock, Sprite farLock, Sprite mist)
        {
            _stages = stages;
            _book = book;
            _emptyStamp = emptyStamp;
            _openLock = openLock;
            _farLock = farLock;
            _mist = mist;
        }
#endif
    }
}
