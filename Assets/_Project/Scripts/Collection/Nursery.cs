using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// La nurserie du laboratoire (logique pure, testée) : trois bassins, un petit par bassin, un repas par jour. Trois repas
    /// pour devenir jeune, trois autres pour devenir adulte ; le plat préféré compte double et ses goûts sont retenus. Un petit
    /// oublié attend, il ne meurt jamais. Un adulte attend qu'on le relâche ; s'il manque
    /// une place pour un nouveau venu, il part de lui-même vers son milieu naturel.
    /// </summary>
    public sealed class Nursery
    {
        public const int TankCount = 3;
        public const int MealsPerStage = 3;
        public const int AdultMeals = MealsPerStage * 2;

        private sealed class Tank
        {
            public string SpeciesId;
            public int Meals;
            public int LastFedDay = -1;
        }

        private readonly Tank[] _tanks = { new Tank(), new Tank(), new Tank() };
        private readonly HashSet<string> _grown = new HashSet<string>();
        private readonly HashSet<string> _tastes = new HashSet<string>();

        public event Action Changed;

        /// <summary>Espèces élevées jusqu'à l'âge adulte.</summary>
        public IReadOnlyCollection<string> Grown => _grown;

        /// <summary>Espèces dont on connaît le plat préféré.</summary>
        public IReadOnlyCollection<string> Tastes => _tastes;

        /// <summary>L'espèce du bassin (null : libre).</summary>
        public string SpeciesIn(int tank) => _tanks[tank].SpeciesId;

        /// <summary>Crans de croissance, de 0 à <see cref="AdultMeals"/>.</summary>
        public int Meals(int tank) => _tanks[tank].Meals;

        public int LastFedDay(int tank) => _tanks[tank].LastFedDay;

        public AgeStage Stage(int tank) => StageOf(_tanks[tank].Meals);

        public static AgeStage StageOf(int meals) => meals >= AdultMeals ? AgeStage.Adult : meals >= MealsPerStage ? AgeStage.Young : AgeStage.Baby;

        /// <summary>L'âge d'une espèce ranimée, où qu'elle soit (null : jamais passée par la nurserie).</summary>
        public AgeStage? StageOf(string speciesId)
        {
            if (_grown.Contains(speciesId)) return AgeStage.Adult;
            for (int i = 0; i < TankCount; i++) if (_tanks[i].SpeciesId == speciesId) return Stage(i);
            return null;
        }

        /// <summary>Adulte et plus à la nurserie : la bête vit dans son milieu naturel.</summary>
        public bool IsReleased(string speciesId) => _grown.Contains(speciesId) && !Array.Exists(_tanks, t => t.SpeciesId == speciesId);

        /// <summary>Relâche l'adulte d'un bassin, qui redevient libre. Faux si le bassin est vide ou si le petit n'a pas fini de grandir.</summary>
        public bool Release(int tank)
        {
            if (_tanks[tank].SpeciesId == null || Stage(tank) != AgeStage.Adult) return false;
            _tanks[tank].SpeciesId = null;
            _tanks[tank].Meals = 0;
            _tanks[tank].LastFedDay = -1;
            Changed?.Invoke();
            return true;
        }

        public bool KnowsTaste(string speciesId) => _tastes.Contains(speciesId);

        /// <summary>Où ira le prochain petit : un bassin libre, sinon celui d'un adulte ; -1 si tous élèvent encore.</summary>
        public int NextTank()
        {
            int tank = Array.FindIndex(_tanks, t => t.SpeciesId == null);
            return tank >= 0 ? tank : Array.FindIndex(_tanks, t => t.Meals >= AdultMeals);
        }

        /// <summary>Installe un petit tout juste ranimé. Rend son bassin, ou -1 s'il n'y a pas de place ou s'il est déjà là.</summary>
        public int Welcome(string speciesId)
        {
            int tank = NextTank();
            if (tank < 0 || string.IsNullOrEmpty(speciesId) || StageOf(speciesId) != null) return -1;
            _tanks[tank].SpeciesId = speciesId;
            _tanks[tank].Meals = 0;
            _tanks[tank].LastFedDay = -1;
            Changed?.Invoke();
            return tank;
        }

        public bool Hungry(int tank, int day) => _tanks[tank].SpeciesId != null && _tanks[tank].Meals < AdultMeals && _tanks[tank].LastFedDay != day;

        /// <summary>Le repas du jour. Faux s'il n'a pas faim.</summary>
        public bool Feed(int tank, int day, bool favorite)
        {
            if (!Hungry(tank, day)) return false;
            Tank t = _tanks[tank];
            t.LastFedDay = day;
            t.Meals = Math.Min(AdultMeals, t.Meals + (favorite ? 2 : 1));
            if (favorite) _tastes.Add(t.SpeciesId);
            if (t.Meals >= AdultMeals) _grown.Add(t.SpeciesId);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Prime du laboratoire pour une bête devenue adulte : plus elle est grande, plus c'est un exploit.</summary>
        public static int AdultReward(float maxSizeCm) => maxSizeCm < 100f ? 300 : maxSizeCm < 400f ? 600 : maxSizeCm < 1000f ? 1000 : 1500;

        /// <summary>Chargement d'une partie.</summary>
        public void Restore(IList<string> species, IList<int> meals, IList<int> fedDays, IEnumerable<string> grown, IEnumerable<string> tastes)
        {
            for (int i = 0; i < TankCount; i++)
            {
                string id = species != null && i < species.Count ? species[i] : null;
                _tanks[i].SpeciesId = string.IsNullOrEmpty(id) ? null : id;
                _tanks[i].Meals = _tanks[i].SpeciesId != null && meals != null && i < meals.Count ? Math.Max(0, Math.Min(AdultMeals, meals[i])) : 0;
                _tanks[i].LastFedDay = _tanks[i].SpeciesId != null && fedDays != null && i < fedDays.Count ? fedDays[i] : -1;
            }

            _grown.Clear();
            if (grown != null) _grown.UnionWith(grown);
            _tastes.Clear();
            if (tastes != null) _tastes.UnionWith(tastes);
            Changed?.Invoke();
        }
    }
}
