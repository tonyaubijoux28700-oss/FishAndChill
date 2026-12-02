using System.Collections.Generic;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FishAndChill.Editor
{
    /// <summary>La banquise du Grand Nord (dixième zone) : tuiles, plan, décor et vie. Voir <see cref="IcePlan"/>.</summary>
    public static partial class MapSetup
    {
        private static readonly IslandGenerator.Settings IceSettings = new IslandGenerator.Settings
        {
            Width = IcePlan.Width,
            Height = IcePlan.Height,
            Seed = 9191,
        };

        private const int IceGap = 20;

        /// <summary>Passerelle de la crevasse (praticable au-dessus de l'eau), en coordonnées du monde.</summary>
        private static Rect IceBridgeArea;

        /// <summary>Tuiles de la banquise : eau libre bleu nuit, eau froide au bord de la glace, glace bleu pâle, neige.</summary>
        private static TileSet CreateIceTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                set.Deep[i] = SaveAnimatedWater($"Banquise_Eau_{i}", f => IceArt.Map(TileArt.DeepWater(i, f), IceArt.Deep));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Banquise_Glace_{i}", IceArt.IceTile(TileArt.Sand(i), i), Vector2.one * 0.5f, TileArt.Size);
                set.Grass[i] = SaveTile($"Banquise_Neige_{i}", IceArt.Map(TileArt.Grass(i), IceArt.Snow), Vector2.one * 0.5f, TileArt.Size);
            }

            var shallow = new TransitionArt.Style
            {
                Fill = IceArt.Map(TileArt.ShallowWater(0), IceArt.Shallow),
                InnerBand = 0.06f, InnerColor = IceArt.Shallow(new Color(0.46f, 0.88f, 0.86f)), InnerBlend = 0.6f,
                OuterBand = 0.07f, OuterColor = IceArt.Shallow(new Color(0.24f, 0.70f, 0.80f)), DitherOuter = true,
            };
            var ice = new TransitionArt.Style
            {
                Fill = IceArt.IceTile(TileArt.Sand(0), 0),
                InnerBand = 0.08f, InnerColor = new Color(0.40f, 0.58f, 0.76f), InnerBlend = 1f,     // tranche de la glace
                OuterBand = 0.06f, OuterColor = new Color(0.88f, 0.95f, 1f), DitherOuter = true,      // bouillie de glace
            };
            var snow = new TransitionArt.Style
            {
                Fill = IceArt.Map(TileArt.Grass(0), IceArt.Snow),
                InnerBand = 0.06f, InnerColor = new Color(0.86f, 0.90f, 0.96f), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = new Color(0.96f, 0.98f, 1f), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("BanquiseEau", shallow);
            set.SandEdges = SaveEdges("BanquiseGlace", ice);
            set.GrassEdges = SaveEdges("BanquiseNeige", snow);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/BanquiseEau_15b", IceArt.Map(TileArt.ShallowWater(1), IceArt.Shallow), Vector2.one * 0.5f, TileArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/BanquiseGlace_15b", IceArt.IceTile(TileArt.Sand(1), 1), Vector2.one * 0.5f, TileArt.Size),
                SaveTile("Bords/BanquiseGlace_15c", IceArt.IceTile(TileArt.Sand(2), 2), Vector2.one * 0.5f, TileArt.Size),
            };
            set.GrassFull = new[] { set.GrassEdges[15], set.GrassEdges[15], set.GrassEdges[15] };
            return set;
        }

        /// <summary>
        /// Dessine la banquise d'après son plan (<see cref="IcePlan"/>) : côte enneigée au sud (cabane du pêcheur,
        /// inukshuk, rochers, arbustes), banquise (crêtes de pression, cabane de pêche, traîneau), eau libre au nord et à
        /// l'est avec ses icebergs, ponton au sud-est.
        /// </summary>
        private static DockInfo BuildIce(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            IcePlan plan = IcePlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = IceSettings.Seed;
            int ppu = VolumeCanvas.PixelsPerUnit;
            Vector3Int Cell(int x, int y) => new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
            Vector3 World(float x, float y) => new Vector3(bounds.xMin + x, bounds.yMin + y, 0f);
            void Solid(float cx, float y, float w, float h) => obstacles.Add(new Rect(bounds.xMin + cx - w * 0.5f, bounds.yMin + y, w, h));

            var waterTiles = new TileBase[width * height];
            var landTiles = new TileBase[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = x + y * width;
                    float hash = IslandGenerator.CellHash(x, y, seed);
                    waterTiles[index] = tiles.Deep[hash < 0.5f ? 0 : 1];
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.8f ? 0 : hash < 0.9f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            DockInfo dock = BuildDock(mapRoot, "Ponton - Banquise", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.up);

            GameObject Landmark(string name, string file, Color[,] pixels, Vector2 pivot, float x, float y, int order = 10)
            {
                Sprite sprite = PixelArt.Save(file, pixels, ppu, pivot);
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            Landmark("Cabane du pêcheur", $"{TilesFolder}/Banquise_Cabane.png", IceArt.Cabin(), IceArt.CabinPivot, plan.Cabin.x + 0.5f, plan.Cabin.y);
            Solid(plan.Cabin.x + 0.5f, plan.Cabin.y - 0.1f, 4.4f, 1.6f);
            for (int i = 0; i < plan.Shacks.Count; i++)
            {
                (Vector2Int foot, int color) = plan.Shacks[i];
                Landmark($"Cabane de pêche {i + 1}", $"{TilesFolder}/Banquise_CabaneDePeche_{color}.png", IceArt.Shack(color), IceArt.ShackPivot, foot.x + 0.5f, foot.y);
                Solid(foot.x + 0.5f, foot.y - 0.1f, 2f, 1.1f);
            }

            Landmark("Séchoir à poissons", $"{TilesFolder}/Banquise_Sechoir.png", IceCampArt.Rack(), IceCampArt.RackPivot, plan.Rack.x + 0.5f, plan.Rack.y);
            Solid(plan.Rack.x + 0.5f, plan.Rack.y - 0.1f, 2.8f, 0.5f);
            Landmark("Feu de camp", $"{TilesFolder}/Banquise_Feu.png", IceCampArt.Fire(), IceCampArt.FirePivot, plan.Fire.x + 0.5f, plan.Fire.y);
            Solid(plan.Fire.x + 0.5f, plan.Fire.y - 0.1f, 1.2f, 0.5f);
            Landmark("Traîneau et chiens", $"{TilesFolder}/Banquise_Chiens.png", IceCampArt.DogSled(), IceCampArt.DogSledPivot, plan.Sled.x + 0.5f, plan.Sled.y);
            Solid(plan.Sled.x + 0.5f, plan.Sled.y - 0.1f, 3.8f, 0.6f);
            Landmark("Épave prise dans la glace", $"{TilesFolder}/Banquise_Epave.png", IceCampArt.Wreck(), IceCampArt.WreckPivot, plan.Wreck.x + 0.5f, plan.Wreck.y);
            Solid(plan.Wreck.x + 0.5f, plan.Wreck.y - 0.2f, 5.4f, 1.8f);

            // Passerelle de planches sur la crevasse (praticable).
            int bridgeCells = plan.BridgeTop - plan.BridgeBottom + 3;
            GameObject bridge = Landmark("Passerelle de la crevasse", $"{TilesFolder}/Banquise_Passerelle.png", IceCampArt.Bridge(bridgeCells), new Vector2(0.5f, 0.5f),
                IcePlan.BridgeX + 1f, plan.BridgeBottom - 1f + bridgeCells * 0.5f, -9);
            bridge.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            IceBridgeArea = new Rect(bounds.xMin + IcePlan.BridgeX, bounds.yMin + plan.BridgeBottom - 1f, 2f, bridgeCells);
            MinimapBlocks.Add((IceBridgeArea, new Color(0.50f, 0.36f, 0.22f), false));

            // Traces dans la neige (double grille, couche des pavés).
            var track = new TransitionArt.Style
            {
                Fill = IceCampArt.TrackFill(0),
                InnerBand = 0.06f, InnerColor = new Color(0.74f, 0.80f, 0.88f), InnerBlend = 0.6f,
                OuterBand = 0.06f, OuterColor = new Color(0.92f, 0.95f, 1f), DitherOuter = true,
            };
            Tile[] trackEdges = SaveEdges("BanquiseTraces", track);
            Tile[] trackFull = { trackEdges[15], SaveTile("Bords/BanquiseTraces_15b", IceCampArt.TrackFill(1), Vector2.one * 0.5f, TileArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Tracks[x, y], trackEdges, trackFull, seed + 6, false);
            Landmark("Inukshuk", $"{TilesFolder}/Banquise_Inukshuk.png", IceArt.Inukshuk(), IceArt.InukshukPivot, plan.Inukshuk.x + 0.5f, plan.Inukshuk.y);
            Solid(plan.Inukshuk.x + 0.5f, plan.Inukshuk.y - 0.1f, 1.2f, 0.5f);

            Tile[] rocks = { SaveTile("Decor/Banquise_Rocher_0", IceArt.Rock(0), IceArt.RockPivot, ppu), SaveTile("Decor/Banquise_Rocher_1", IceArt.Rock(1), IceArt.RockPivot, ppu) };
            Tile[] shrubs = { SaveTile("Decor/Banquise_Arbuste_0", IceArt.Shrub(0), IceArt.ShrubPivot, ppu), SaveTile("Decor/Banquise_Arbuste_1", IceArt.Shrub(1), IceArt.ShrubPivot, ppu) };
            Tile[] ridges =
            {
                SaveTile("Decor/Banquise_Crete_0", IceArt.Ridge(0), IceArt.RidgePivot, ppu),
                SaveTile("Decor/Banquise_Crete_1", IceArt.Ridge(1), IceArt.RidgePivot, ppu),
                SaveTile("Decor/Banquise_Crete_2", IceArt.Ridge(2), IceArt.RidgePivot, ppu),
            };
            Tile crate = SaveTile("Decor/Banquise_Caisse", IceCampArt.Crate(), IceCampArt.CratePivot, ppu);
            Tile barrel = SaveTile("Decor/Banquise_Tonneau", IceCampArt.Barrel(), IceCampArt.BarrelPivot, ppu);
            var bergs = new Sprite[3];
            for (int i = 0; i < 3; i++) bergs[i] = PixelArt.Save($"{TilesFolder}/Banquise_Iceberg_{i}.png", IceArt.Iceberg(i), ppu, IceArt.IcebergPivot);
            int bergCount = 0;
            foreach ((Vector2Int cell, IcePlan.Prop kind, int variant) in plan.Props)
            {
                switch (kind)
                {
                    case IcePlan.Prop.Rock:
                        decorMap.SetTile(Cell(cell.x, cell.y), rocks[variant % 2]);
                        Solid(cell.x + 0.5f, cell.y + 0.1f, 1.1f, 0.5f);
                        break;
                    case IcePlan.Prop.Shrub:
                        decorMap.SetTile(Cell(cell.x, cell.y), shrubs[variant % 2]);
                        break;
                    case IcePlan.Prop.Ridge:
                        decorMap.SetTile(Cell(cell.x, cell.y), ridges[variant % 3]);
                        Solid(cell.x + 0.5f, cell.y + 0.05f, 1.6f, 0.8f);
                        break;
                    case IcePlan.Prop.Crate:
                        decorMap.SetTile(Cell(cell.x, cell.y), crate);
                        Solid(cell.x + 0.5f, cell.y + 0.05f, 0.9f, 0.5f);
                        break;
                    case IcePlan.Prop.Barrel:
                        decorMap.SetTile(Cell(cell.x, cell.y), barrel);
                        Solid(cell.x + 0.5f, cell.y + 0.05f, 0.8f, 0.5f);
                        break;
                    case IcePlan.Prop.Iceberg:
                        GameObject berg = EnsureObject($"Iceberg {++bergCount}", mapRoot);
                        berg.transform.position = World(cell.x + 0.5f, cell.y + 0.5f);
                        SetSprite(berg, bergs[variant % 3], 10);
                        break;
                }
            }

            return dock;
        }

        /// <summary>Les trous percés dans la glace (<see cref="IceHoles"/>), sur l'objet « Trous de la banquise ».</summary>
        private static void BuildIceHoles(Transform root, FishAndChill.Fishing.FishingController controller, PlayerMovement player, WorldMap map, Vector2 origin, int region)
        {
            int ppu = VolumeCanvas.PixelsPerUnit;
            var frames = new Sprite[4];
            for (int f = 0; f < 4; f++) frames[f] = PixelArt.Save($"{TilesFolder}/Banquise_Trou_{f}.png", IceArt.Hole(f), ppu, Vector2.one * 0.5f);
            GameObject go = EnsureObject("Trous de la banquise", root);
            var holes = go.GetComponent<IceHoles>();
            if (holes == null) holes = go.AddComponent<IceHoles>();
            var so = new SerializedObject(holes);
            so.FindProperty("_fishing").objectReferenceValue = controller;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = region;
            so.FindProperty("_origin").vector2Value = origin;
            SetSprites(so.FindProperty("_frames"), frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>La vie de la banquise : phoques dans l'eau libre, mouettes sur la glace, goéland qui plane.</summary>
        private static void BuildIceLife(Transform root, WorldMap map, Transform player, Rect dock, int region)
        {
            const string folder = "Assets/_Project/Art/Ambient";
            PixelArt.EnsureFolder(folder);
            Sprite[] Frames(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/{name}_{i}.png", draw(i), TileArt.Size, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie de la banquise", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null) life = go.AddComponent<AmbientLife>();

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = region;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Frames("OtarieSousLEau", 2, SkeletonLifeArt.SealSwimming), 4, 0.6f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17;
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 0;
            SetSprites(so.FindProperty("_dragonfly"), new Sprite[0]);
            so.FindProperty("_dragonflies").intValue = 0;
            SetSprites(so.FindProperty("_jumpingFish"), Frames("PoissonSaute", 3, LakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Frames("Pygargue", 2, FjordLifeArt.Eagle));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Pygargue_Ombre.png", FjordLifeArt.EagleShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 4;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
