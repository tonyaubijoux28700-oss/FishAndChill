using FishAndChill.World;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class AquariumMathTests
    {
        [Test]
        public void Schools_OnlyForSmallSwimmers()
        {
            Assert.That(AquariumMath.SchoolSize(0.7f, false), Is.EqualTo(5), "tout petits : banc de 5");
            Assert.That(AquariumMath.SchoolSize(1.2f, false), Is.EqualTo(3));
            Assert.That(AquariumMath.SchoolSize(2.5f, false), Is.EqualTo(1), "gros : seul");
            Assert.That(AquariumMath.SchoolSize(0.5f, true), Is.EqualTo(1), "bêtes du fond : seules");
        }

        [Test]
        public void FarPlane_IsDarkerAndSlower_FrontStaysVivid()
        {
            var water = new Color(0.1f, 0.3f, 0.44f);
            Color far = AquariumMath.PlaneTint(0, water), front = AquariumMath.PlaneTint(2, water);
            Assert.That(front, Is.EqualTo(Color.white));
            Assert.That(far.r, Is.LessThan(front.r));
            Assert.That(far.b, Is.GreaterThan(far.r), "plus bleu");
            Assert.That(AquariumMath.PlaneSpeed(0), Is.LessThan(AquariumMath.PlaneSpeed(2)));
        }

        [Test]
        public void Depths_SpreadOverTheWholeTank()
        {
            Assert.That(AquariumMath.DepthInPlane(0, 0f), Is.GreaterThan(AquariumMath.DepthInPlane(2, 0f)), "le fond nage plus haut");
            Assert.That(AquariumMath.DepthInPlane(2, 0f), Is.EqualTo(0f));
            Assert.That(AquariumMath.DepthInPlane(0, 1f), Is.EqualTo(1f));
            Assert.That(AquariumMath.DepthInPlane(1, 2f), Is.LessThanOrEqualTo(1f));
        }

        [Test]
        public void CloseUp_FitsTheTankHeight()
        {
            var tank = new Rect(0f, 0f, 25f, 4.4f);
            float size = AquariumMath.CloseUpSize(tank, 100f, 0.5f);
            Assert.That(size, Is.EqualTo(2.7f).Within(1e-4f), "demi-hauteur du bassin + marge");
            Assert.That(AquariumMath.CloseUpSize(tank, 1f, 0.5f), Is.GreaterThan(12f), "écran carré : la largeur l'emporte");
        }

        [Test]
        public void SchoolSlots_NeverOverlap_AndSurroundTheLeader()
        {
            var fish = new Vector2(1f, 0.5f);
            foreach (int count in new[] { 2, 3, 5, 7, 14 })
            {
                var slots = new System.Collections.Generic.List<Vector2>();
                for (int i = 0; i < count; i++) slots.Add(AquariumMath.SchoolSlot(i, count, fish));
                Assert.That(slots[0], Is.EqualTo(Vector2.zero));
                for (int a = 0; a < count; a++)
                {
                    for (int b = a + 1; b < count; b++)
                    {
                        Vector2 d = slots[a] - slots[b];
                        Assert.That(Mathf.Abs(d.x) >= fish.x || Mathf.Abs(d.y) >= fish.y, $"banc de {count} : {a} et {b} se cachent");
                    }
                }
            }
        }

        [Test]
        public void UnknownSpecies_GetAHabitatFromTheirSize()
        {
            Assert.That(AquariumMath.DefaultHabitat(0.8f, false, 3), Is.EqualTo(0), "petit : le récif");
            Assert.That(AquariumMath.DefaultHabitat(2f, false, 3), Is.EqualTo(1));
            Assert.That(AquariumMath.DefaultHabitat(3.2f, false, 3), Is.EqualTo(2), "géant : le large");
            Assert.That(AquariumMath.DefaultHabitat(3.2f, true, 3), Is.EqualTo(0), "bête du fond : sur le sable");
        }

        [Test]
        public void Ground_IsReadBetweenTwoPoints()
        {
            float[] heights = { 1f, 3f, 0f };
            Assert.That(AquariumMath.GroundAt(heights, 0.5f), Is.EqualTo(2f).Within(1e-4f));
            Assert.That(AquariumMath.GroundAt(heights, 9f), Is.EqualTo(0f), "au-delà : le dernier relevé");
            Assert.That(AquariumMath.GroundAt(new float[0], 4f), Is.EqualTo(0f));
        }

        [Test]
        public void HabitatTable_ReadsRows_AndReportsMistakes()
        {
            var errors = new System.Collections.Generic.List<string>();
            var rows = AquariumHabitatTable.Parse("entete\nMaldives;requin;bleu;nage;1;1.5;0.1;0.5;2;\nMaldives;murene;recif;trou;1;;0;0;2;23.06,1.16\nMaldives;x;bleu;vole;1;;0;1;1;", errors);
            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[0].Size, Is.EqualTo(1.5f));
            Assert.That(rows[1].Behaviour, Is.EqualTo(TankBehaviour.Hole));
            Assert.That(AquariumHabitatTable.Pair(rows[1].Detail, out float x, out float y), Is.True);
            Assert.That(x, Is.EqualTo(23.06f).Within(1e-4f));
            Assert.That(y, Is.EqualTo(1.16f).Within(1e-4f));
            Assert.That(errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void ProjectTable_PlacesEachSpeciesOnce()
        {
            var errors = new System.Collections.Generic.List<string>();
            var rows = AquariumHabitatTable.Parse(System.IO.File.ReadAllText("Assets/_Project/Data/Milieux_Aquarium.csv"), errors);
            Assert.That(errors, Is.Empty);
            Assert.That(rows.ConvertAll(r => r.Zone + "/" + r.Species), Is.Unique);
            Assert.That(rows.FindAll(r => r.Zone == "Maldives").Count, Is.GreaterThanOrEqualTo(27));
            Assert.That(rows.FindAll(r => r.Zone == "FleuveAmazone").Count, Is.GreaterThanOrEqualTo(25));
            Assert.That(rows.FindAll(r => r.Zone == "CoteDesSquelettes").Count, Is.GreaterThanOrEqualTo(23));
            Assert.That(rows.FindAll(r => r.Zone == "Banquise").Count, Is.GreaterThanOrEqualTo(23));
            Assert.That(rows.FindAll(r => r.Zone == "BaieJaponaise").Count, Is.GreaterThanOrEqualTo(26));
            Assert.That(rows.FindAll(r => r.Zone == "GrandeBarriere").Count, Is.GreaterThanOrEqualTo(26));
            Assert.That(rows.FindAll(r => r.Zone == "LacAnnecy").Count, Is.GreaterThanOrEqualTo(23));
            Assert.That(rows.FindAll(r => r.Zone == "BaieHaLong").Count, Is.GreaterThanOrEqualTo(21));
            Assert.That(rows.FindAll(r => r.Zone == "FjordsNorvege").Count, Is.GreaterThanOrEqualTo(22));
            Assert.That(rows.FindAll(r => r.Zone == "IleMahana").Count, Is.GreaterThanOrEqualTo(25));
        }

        [Test]
        public void HabitatTable_ReadsGait_OptionalAndChecked()
        {
            var errors = new System.Collections.Generic.List<string>();
            var rows = AquariumHabitatTable.Parse("entete\nA;thon;bleu;nage;1;;0.2;0.8;1;;croisiere\nA;merou;recif;nage;1;;0;0.3;2;\nA;x;recif;nage;1;;0;0.3;2;;vole", errors);
            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[0].Gait, Is.EqualTo(SwimGait.Cruise));
            Assert.That(rows[1].Gait, Is.EqualTo(SwimGait.Normal), "colonne absente : nage normale");
            Assert.That(errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void Gaits_DifferAsExpected()
        {
            Assert.That(AquariumGait.For(SwimGait.Cruise).Pauses, Is.False);
            Assert.That(AquariumGait.For(SwimGait.Pick).Pauses, Is.True);
            Assert.That(AquariumGait.For(SwimGait.Ambush).Speed, Is.LessThan(AquariumGait.For(SwimGait.Normal).Speed));
            Assert.That(AquariumGait.For(SwimGait.Cruise).TurnMin, Is.GreaterThan(AquariumGait.For(SwimGait.Normal).TurnMax));
            Assert.That(AquariumGait.For(SwimGait.Wander).Wobble, Is.GreaterThan(AquariumGait.For(SwimGait.Normal).Wobble));
        }

        [Test]
        public void SchoolTurn_SpreadsAsAWave()
        {
            float near = AquariumMath.SchoolTurnDelay(1.1f, 1f), far = AquariumMath.SchoolTurnDelay(-3.3f, 1f);
            Assert.That(AquariumMath.SchoolTurnDelay(0f, 1f), Is.LessThan(near));
            Assert.That(far, Is.GreaterThan(near), "plus loin du premier : plus tard");
            Assert.That(AquariumMath.SchoolTurnDelay(40f, 1f), Is.EqualTo(0.6f).Within(1e-4f));
        }

        [Test]
        public void EdgeBrake_SlowsSmoothlyNearTheGlass()
        {
            Assert.That(AquariumGait.EdgeBrake(5f, 1.6f), Is.EqualTo(1f));
            Assert.That(AquariumGait.EdgeBrake(0f, 1.6f), Is.EqualTo(0.2f).Within(1e-4f));
            float half = AquariumGait.EdgeBrake(0.8f, 1.6f);
            Assert.That(half, Is.GreaterThan(0.2f).And.LessThan(1f));
            Assert.That(AquariumGait.EdgeBrake(1.2f, 1.6f), Is.GreaterThan(half));
            Assert.That(AquariumGait.EdgeBrake(1f, 0f), Is.EqualTo(1f));
        }

        [Test]
        public void HabitatTable_ReadsSurfaceAndPerch()
        {
            var errors = new System.Collections.Generic.List<string>();
            var rows = AquariumHabitatTable.Parse("entete\nA;quatre-yeux;ruisseau;surface;3;;1;1;2;\nA;pleco;ruisseau;pose;1;;0;0;2;10.6,2.16", errors);
            Assert.That(errors, Is.Empty);
            Assert.That(rows[0].Behaviour, Is.EqualTo(TankBehaviour.Surface));
            Assert.That(rows[1].Behaviour, Is.EqualTo(TankBehaviour.Perch));
        }

        [Test]
        public void SurfaceSchool_StaysOnOneLine_WithoutOverlap()
        {
            var xs = new System.Collections.Generic.List<float> { 0f };
            for (int i = 1; i < 5; i++)
            {
                Vector2 slot = AquariumMath.LineSlot(i, 1.7f);
                Assert.That(slot.y, Is.EqualTo(0f));
                xs.Add(slot.x);
            }

            xs.Sort();
            for (int i = 1; i < xs.Count; i++) Assert.That(xs[i] - xs[i - 1], Is.GreaterThan(1.7f));
        }

        [Test]
        public void WindowFloors_AreTheGrandWindows()
        {
            Assert.That(AquariumBuilding.IsWindowFloor(2), Is.True, "Amazonie");
            Assert.That(AquariumBuilding.IsWindowFloor(5), Is.True, "Maldives");
            Assert.That(AquariumBuilding.IsWindowFloor(6), Is.True, "Côte des Squelettes");
            Assert.That(AquariumBuilding.IsWindowFloor(9), Is.True, "Banquise");
            Assert.That(AquariumBuilding.IsWindowFloor(3), Is.True, "Japon");
            Assert.That(AquariumBuilding.IsWindowFloor(1), Is.True, "lac");
            Assert.That(AquariumBuilding.IsWindowFloor(4), Is.True, "Grande Barrière");
            Assert.That(AquariumBuilding.IsWindowFloor(0), Is.True, "hall");
            Assert.That(AquariumBuilding.IsWindowFloor(7), Is.True, "fjords");
            Assert.That(AquariumBuilding.IsWindowFloor(8), Is.True, "Ha Long");
            Assert.That(AquariumBuilding.IsWindowFloor(-1), Is.False);
            Assert.That(AquariumBuilding.FloorTopOf(2), Is.EqualTo(AquariumBuilding.WindowFloorTop));
        }

        [Test]
        public void Territory_LeavesAGiantRoomToSwim()
        {
            Vector2 t = AquariumMath.Territory(new Vector2(0f, 20f), 2, 0f, 8f);
            Assert.That(t.y - t.x, Is.EqualTo(12f).Within(1e-3f));
        }

        [Test]
        public void EachElevatorSpot_IsOnItsOwnFloor()
        {
            for (int i = 0; i < AquariumBuilding.Floors.Length; i++)
            {
                Rect floor = AquariumBuilding.Floors[i];
                Assert.That(AquariumBuilding.ElevatorSpots[i].x, Is.InRange(floor.xMin + 1.3f, floor.xMax - 1.3f), $"étage {i}");
                Assert.That(AquariumBuilding.FloorTopOf(i), Is.LessThan(floor.yMax));
                if (i > 0) Assert.That(floor.xMin, Is.GreaterThan(AquariumBuilding.Floors[i - 1].xMax), $"étage {i}");
            }
        }

        [Test]
        public void Territories_StayInTheHabitat_AndSpreadOut()
        {
            var span = new Vector2(33f, 60f);
            var centers = new System.Collections.Generic.List<float>();
            for (int rank = 0; rank < 8; rank++)
            {
                Vector2 t = AquariumMath.Territory(span, rank, 2f);
                Assert.That(t.x, Is.GreaterThanOrEqualTo(span.x - 1e-3f));
                Assert.That(t.y, Is.LessThanOrEqualTo(span.y + 1e-3f));
                centers.Add((t.x + t.y) * 0.5f);
            }

            centers.Sort();
            for (int i = 1; i < centers.Count; i++) Assert.That(centers[i] - centers[i - 1], Is.InRange(0.5f, 5f), "pas deux espèces au même endroit, pas de grand vide");
            Assert.That(AquariumMath.Territory(new Vector2(0f, 5f), 3, 9f), Is.EqualTo(new Vector2(0f, 5f)), "banc plus long que le milieu");
        }
    }
}
