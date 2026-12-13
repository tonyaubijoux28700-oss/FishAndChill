using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Les zones où l'on pêche à l'épuisette : une par salle de l'aquarium, plus la grotte de Chiyo.</summary>
    public static class NetZones
    {
        public static List<FishingZone> All()
        {
            var zones = new List<FishingZone>();
            AquariumBuilding aquarium = Object.FindAnyObjectByType<AquariumBuilding>();
            for (int floor = 0; aquarium != null && floor < aquarium.FloorCount; floor++) Add(zones, aquarium.FloorZone(floor));
            if (CaveBuilding.Current != null) Add(zones, CaveBuilding.Current.Zone);
            return zones;
        }

        public static List<string> SpeciesIds(FishingZone zone)
        {
            var ids = new List<string>();
            foreach (FishingZone.SpeciesEntry entry in zone.NetSpecies)
            {
                if (entry.Species != null) ids.Add(entry.Species.Id);
            }

            return ids;
        }

        private static void Add(List<FishingZone> zones, FishingZone zone)
        {
            if (zone != null && zone.NetSpecies.Count > 0 && !zones.Contains(zone)) zones.Add(zone);
        }
    }
}
