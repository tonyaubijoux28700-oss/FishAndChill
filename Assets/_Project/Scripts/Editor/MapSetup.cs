using System.Collections.Generic;
using System.Linq;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Construit l'île de départ : tuiles pixel art détaillées (même taille de pixel que les poissons des
    /// cartes), lagon peu profond, variantes, cocotiers, point d'apparition, caméra et minimap.
    /// Une fois générée, l'île peut être retouchée à la main (Tile Palette).
    /// </summary>
    public static partial class MapSetup
    {
        private const string TilesFolder = "Assets/_Project/Art/Tiles";
        private const string Renderer2DPath = "Assets/Settings/Renderer2D.asset";

        /// <summary>
        /// Taille de caméra pour qu'un pixel du monde ait la même taille à l'écran qu'un pixel de poisson
        /// sur la carte de prise : 1080 / (2 × 6 × 16) ≈ 5,6 pixels d'écran, comme 540 / 96 sur la carte.
        /// </summary>
        public const float CameraSize = 6f;

        /// <summary>Le lagon clair s'étend jusqu'à cette distance de la côte (en cases).</summary>
        private const int ShallowDistance = 3;
        /// <summary>Largeur (en cases) de l'eau intermédiaire au-delà du lagon.</summary>
        private const int MidWaterReach = 2;

        private static readonly IslandGenerator.Settings IslandSettings = new IslandGenerator.Settings
        {
            Width = 96,
            Height = 72,
            Seed = 1234,
        };

        private sealed class TileSet
        {
            // Tuiles « logiques » (une par case) : servent aux collisions et à la minimap.
            public Tile[] Deep;
            public Tile[] Shallow;
            public Tile[] Sand;
            public Tile[] Grass;
            public Tile Palm;
            public Tile[] Reeds;
            public Tile[] Lilies;
            public Tile[] Rocks;

            // Tuiles de rendu en double grille : [masque 0..15], plus des variantes pour le masque plein (15).
            public Tile[] LagoonEdges;
            public Tile[] SandEdges;
            public Tile[] GrassEdges;
            public Tile[] LagoonFull;
            public Tile[] SandFull;
            public Tile[] GrassFull;

            // Pavés des parvis et chemins (double grille), et décor posé autour des bâtiments.
            public Tile[] PavingEdges;
            public Tile[] PavingFull;
            // Eau intermédiaire (île principale seulement) : prolonge le lagon de deux cases vers le large, à demi transparente.
            public Tile[] MidWaterEdges;
            public Tile[] MidWaterFull;
            public readonly Dictionary<TownLayout.DecorKind, Tile[]> Decor = new Dictionary<TownLayout.DecorKind, Tile[]>();
            public Tile SignpostLeft;
            public Tile SignpostRight;
        }

        /// <summary>Les bâtiments posés sur l'île, et les zones (régions de la grille) avec leur ponton.</summary>
        public sealed class Buildings
        {
            public ShopBuilding Shop;
            public AquariumBuilding Aquarium;
            public LabBuilding Lab;
            public Rect IslandRegion;
            public DockInfo IslandDock;
            public Rect LakeRegion;
            public DockInfo LakeDock;
            public Rect AmazonRegion;
            public DockInfo AmazonDock;
            public Rect JapanRegion;
            public DockInfo JapanDock;
            public Rect ReefRegion;
            public DockInfo ReefDock;
            public Rect AtollRegion;
            public DockInfo AtollDock;
            public Rect SkeletonRegion;
            public DockInfo SkeletonDock;
            public Rect FjordRegion;
            public DockInfo FjordDock;
            public Rect HaLongRegion;
            public DockInfo HaLongDock;
            public Rect IceRegion;
            public DockInfo IceDock;
        }

        /// <summary>Un ponton : sol praticable au-dessus de l'eau, point d'arrivée au bout, regard vers le large.</summary>
        public sealed class DockInfo
        {
            public Rect Area;
            public Vector2 Arrival;
            public Vector2 Facing;
            public Transform Marker;
        }

        /// <summary>Le lac d'Annecy : une île retournée, loin à l'est de l'île sur la même grille.</summary>
        private static readonly IslandGenerator.Settings LakeSettings = new IslandGenerator.Settings
        {
            Width = 80,
            Height = 60,
            Seed = 4242,
        };

        /// <summary>Écart (en cases) entre le bord est de l'île et le lac : la place des intérieurs de bâtiments.</summary>
        private const int LakeGap = 220;

        /// <summary>Le fleuve amazonien : un tronçon de fleuve qui serpente dans la jungle, à l'est du lac.</summary>
        private static readonly IslandGenerator.Settings RiverSettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 7070,
        };

        /// <summary>Écart (en cases) entre le bord est du lac et le fleuve.</summary>
        private const int AmazonGap = 20;

        /// <summary>La baie japonaise : la mer au sud qui s'enfonce dans des collines boisées, à l'est du fleuve.</summary>
        private static readonly IslandGenerator.Settings BaySettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 8080,
        };

        private const int JapanGap = 20;

        /// <summary>La côte de la Grande Barrière : plage et brousse au nord, récif corallien au large, à l'est de la baie.</summary>
        private static readonly IslandGenerator.Settings ReefSettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 9090,
        };

        private const int ReefGap = 20;

        /// <summary>L'atoll des Maldives : anneau d'îlots autour d'un lagon, à l'est de la Grande Barrière.</summary>
        private static readonly IslandGenerator.Settings AtollSettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 7373,
        };

        private const int AtollGap = 20;

        /// <summary>La Côte des Squelettes (Namibie) : océan froid, plage, désert et épaves, à l'est de l'atoll.</summary>
        private static readonly IslandGenerator.Settings SkeletonSettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 6161,
        };

        private const int SkeletonGap = 20;

        /// <summary>Les fjords de Norvège : fjord sombre, falaises enneigées, village de pêcheurs, à l'est de la Côte des Squelettes.</summary>
        private static readonly IslandGenerator.Settings FjordSettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 8484,
        };

        private const int FjordGap = 20;

        /// <summary>La baie d'Ha Long : eau émeraude semée de pitons calcaires, village flottant, à l'est des fjords.</summary>
        private static readonly IslandGenerator.Settings HaLongSettings = new IslandGenerator.Settings
        {
            Width = 90,
            Height = 64,
            Seed = 9292,
        };

        private const int HaLongGap = 20;

        private const int DockLength = 5;

        /// <summary>Construit (ou reconstruit) l'île dans la scène ouverte et y branche joueur, pêche et caméra.</summary>
        public static Buildings BuildIsland(GameObject player, FishingController controller)
        {
            TileSet tiles = CreateTiles();
            ConfigureDepthSorting();

            GameObject mapObject = GameObject.Find("Carte");
            if (mapObject == null)
            {
                mapObject = new GameObject("Carte", typeof(Grid));
            }

            Tilemap waterMap = EnsureTilemap(mapObject.transform, "Eau", -20, TilemapRenderer.Mode.Chunk);
            // Couche logique (collisions, minimap) : non affichée, le rendu passe par les transitions arrondies.
            Tilemap landMap = EnsureTilemap(mapObject.transform, "Terre", -10, TilemapRenderer.Mode.Chunk);
            landMap.GetComponent<TilemapRenderer>().enabled = false;
            // Eau intermédiaire entre le large et le lagon : le dégradé s'étale sur plusieurs cases.
            Tilemap midWaterLayer = EnsureTilemap(mapObject.transform, "Rendu - Eau moyenne", -19, TilemapRenderer.Mode.Chunk);
            Tilemap lagoonLayer = EnsureTilemap(mapObject.transform, "Rendu - Lagon", -18, TilemapRenderer.Mode.Chunk);
            Tilemap sandLayer = EnsureTilemap(mapObject.transform, "Rendu - Sable", -15, TilemapRenderer.Mode.Chunk);
            Tilemap grassLayer = EnsureTilemap(mapObject.transform, "Rendu - Herbe", -12, TilemapRenderer.Mode.Chunk);
            // Pavés des parvis et des chemins, par-dessus l'herbe, avec les mêmes bords arrondis.
            Tilemap pavingLayer = EnsureTilemap(mapObject.transform, "Rendu - Pavés", -11, TilemapRenderer.Mode.Chunk);
            // Même ordre que le joueur, tri individuel : on passe derrière un cocotier quand on est au nord.
            Tilemap decorMap = EnsureTilemap(mapObject.transform, "Décor", 10, TilemapRenderer.Mode.Individual);

            TerrainType[,] terrain = IslandGenerator.Generate(IslandSettings);
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            var bounds = new BoundsInt(-width / 2, -height / 2, 0, width, height, 1);
            int seed = IslandSettings.Seed;

            var waterTiles = new TileBase[width * height];
            var landTiles = new TileBase[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = x + y * width;
                    float hash = IslandGenerator.CellHash(x, y, seed);
                    Tile[] water = distance[x, y] <= ShallowDistance ? tiles.Shallow : tiles.Deep;
                    waterTiles[index] = water[hash < 0.5f ? 0 : 1];

                    switch (terrain[x, y])
                    {
                        case TerrainType.Sand:
                            // Surtout du sable uni, parfois un coquillage ou une étoile de mer.
                            landTiles[index] = tiles.Sand[hash < 0.88f ? 0 : hash < 0.95f ? 1 : 2];
                            break;
                        case TerrainType.Grass:
                            // Herbe surtout unie, quelques fleurs isolées.
                            landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                            break;
                    }
                }
            }

            waterMap.ClearAllTiles();
            landMap.ClearAllTiles();
            decorMap.ClearAllTiles();
            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);

            // Rendu arrondi en double grille : lagon (près des côtes, sous le sable), sable (toute la terre), herbe.
            int[,] farDistance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + MidWaterReach + 1);
            FillDualLayer(midWaterLayer, bounds, width, height, (x, y) => farDistance[x, y] <= ShallowDistance + MidWaterReach, tiles.MidWaterEdges, tiles.MidWaterFull, seed + 1);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4);

            // Le joueur apparaît sur la plage sud, face à la mer.
            Vector2Int spawn = FindSouthSpawn(terrain);

            // L'aquarium, grand (12 cases de large, dôme compris), au milieu de l'île, avec beaucoup de terre autour.
            Vector2Int center = TownLayout.LandCentroid(terrain);
            // La porte juste sous le centre de l'île : le bâtiment (façade + dôme) est bien au milieu de la carte.
            Vector2Int aquariumCell = FindBuildingSite(terrain, center + Vector2Int.down, null, 0, halfWidth: 9, front: 8, back: 10, anyDirection: true);

            // La boutique : dans les terres, près du point de départ, loin de l'aquarium.
            Vector2Int shopCell = FindBuildingSite(terrain, spawn, aquariumCell, 14);

            // La maison du joueur : dans la grande prairie de l'ouest, au calme, loin de l'aquarium.
            Vector2Int houseCell = FindBuildingSite(terrain, center + new Vector2Int(-24, 2), aquariumCell, 16, halfWidth: 5, front: 6, back: 7, anyDirection: true);

            // Le phare : sur la pointe nord de l'île, face au large.
            Vector2Int lighthouseCell = FindLighthouseSite(terrain);

            // Le laboratoire de la scientifique : dans les terres de l'est, à l'écart des autres bâtiments.
            Vector2Int labCell = FindBuildingSite(terrain, center + new Vector2Int(22, 2), aquariumCell, 16, halfWidth: 7, front: 6, back: 7, anyDirection: true,
                alsoAvoid: new[] { shopCell, houseCell });

            // L'animalerie : au sud-ouest, entre la maison et la plage, loin du laboratoire (à l'est).
            Vector2Int petShopCell = FindBuildingSite(terrain, center + new Vector2Int(-16, -12), aquariumCell, 14, halfWidth: 5, front: 6, back: 7, anyDirection: true,
                alsoAvoid: new[] { shopCell, houseCell, labCell });

            // Trois maisons d'habitants, éparpillées aux trois coins libres de l'île (nord-ouest, nord-est, sud-est),
            // à 12 cases au moins des autres bâtiments, 14 de l'aquarium et 22 entre elles.
            var villagerCells = new List<Vector2Int>();
            var taken = new List<Vector2Int> { shopCell, houseCell, labCell, petShopCell, lighthouseCell, spawn };
            foreach (Vector2Int start in new[] { new Vector2Int(-18, 16), new Vector2Int(18, 16), new Vector2Int(20, -14) })
            {
                Vector2Int? site = FindVillagerSite(terrain, center + start, aquariumCell, taken, villagerCells);
                if (!site.HasValue) continue;
                villagerCells.Add(site.Value);
                taken.Add(site.Value);
            }

            // Le magasin de cartes : en haut de l'île, à droite de la tour de l'aquarium (elle monte jusqu'à 20 cases au-dessus
            // de sa porte : jamais derrière elle), avant la maison d'habitant du nord-est, à 8 cases au moins des autres.
            Vector2Int aquariumFoot = aquariumCell;
            Vector2Int cardShopCell = FindBuildingSite(terrain, center + new Vector2Int(10, 19), null, 0, halfWidth: 3, front: 4, back: 5, anyDirection: true,
                alsoAvoid: taken.ToArray(), spacing: 8,
                allowed: (x, y) => !(Mathf.Abs(x - aquariumFoot.x) <= 9 && y >= aquariumFoot.y - 9 && y <= aquariumFoot.y + 24));

            // Parvis, chemins pavés et décor autour des bâtiments.
            TownLayout.Result town = TownLayout.Build(terrain, spawn, shopCell, aquariumCell, houseCell, labCell, petShopCell, cardShopCell, villagerCells, seed);
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => town.Paved[x, y], tiles.PavingEdges, tiles.PavingFull, seed + 5);
            // Pied de chaque élément de décor et tronc de chaque cocotier : infranchissables.
            var staticObstacles = new List<Rect>();
            PlaceDecor(decorMap, bounds, town, tiles, staticObstacles);

            // Cocotiers sur l'herbe, espacés, jamais sur le point d'apparition, les bâtiments, les chemins ni le décor.
            var palms = new List<Vector2Int>();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool nearSpawn = Mathf.Abs(x - spawn.x) <= 3 && Mathf.Abs(y - spawn.y) <= 3;
                    bool nearShop = Mathf.Abs(x - shopCell.x) <= 5 && y >= shopCell.y - 4 && y <= shopCell.y + 5;
                    bool nearAquarium = Mathf.Abs(x - aquariumCell.x) <= 8 && y >= aquariumCell.y - 7 && y <= aquariumCell.y + 11;
                    bool nearHouse = Mathf.Abs(x - houseCell.x) <= 5 && y >= houseCell.y - 4 && y <= houseCell.y + 6
                        || Mathf.Abs(x - labCell.x) <= 5 && y >= labCell.y - 4 && y <= labCell.y + 6
                        || Mathf.Abs(x - petShopCell.x) <= 5 && y >= petShopCell.y - 4 && y <= petShopCell.y + 6
                        || Mathf.Abs(x - cardShopCell.x) <= 5 && y >= cardShopCell.y - 4 && y <= cardShopCell.y + 6;
                    bool nearLighthouse = Mathf.Abs(x - lighthouseCell.x) <= 3 && Mathf.Abs(y - lighthouseCell.y) <= 3;
                    if (terrain[x, y] != TerrainType.Grass || nearSpawn || nearShop || nearAquarium || nearHouse || nearLighthouse || town.Reserved[x, y]
                        || IslandGenerator.CellHash(x, y, seed + 1) > 0.045f)
                    {
                        continue;
                    }

                    if (palms.Exists(other => Mathf.Abs(other.x - x) < 3 && Mathf.Abs(other.y - y) < 3))
                    {
                        continue;
                    }

                    palms.Add(new Vector2Int(x, y));
                    staticObstacles.Add(TownLayout.PalmFootprint(new Vector2(bounds.xMin + x + 0.5f, bounds.yMin + y + 0.5f)));
                    decorMap.SetTile(new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0), tiles.Palm);
                }
            }

            // Pied du phare : infranchissable.
            var lighthousePosition = new Vector3(bounds.xMin + lighthouseCell.x + 0.5f, bounds.yMin + lighthouseCell.y, 0f);
            staticObstacles.Add(new Rect(lighthousePosition.x - 0.95f, lighthousePosition.y - 0.1f, 1.9f, 0.9f));

            // Ponton de l'île : sur la plage sud, à côté du point de départ, vers le large.
            DockInfo islandDock = BuildDock(mapObject.transform, "Ponton - Île Mahana", terrain, bounds, spawn, Vector2Int.down);

            // Le lac d'Annecy, loin à l'est (au-delà des intérieurs des bâtiments), avec son propre ponton.
            MinimapBlocks.Clear();
            TileSet lakeTiles = CreateLakeTiles();
            var lakeBounds = new BoundsInt(bounds.xMax + LakeGap, -LakeSettings.Height / 2, 0, LakeSettings.Width, LakeSettings.Height, 1);
            DockInfo lakeDock = BuildLake(mapObject.transform, lakeBounds, lakeTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // Le fleuve amazonien, encore plus à l'est, avec son ponton.
            TileSet amazonTiles = CreateAmazonTiles();
            var amazonBounds = new BoundsInt(lakeBounds.xMax + AmazonGap, -RiverSettings.Height / 2, 0, RiverSettings.Width, RiverSettings.Height, 1);
            DockInfo amazonDock = BuildAmazon(mapObject.transform, amazonBounds, amazonTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // La baie japonaise, à l'est du fleuve.
            TileSet japanTiles = CreateJapanTiles();
            var japanBounds = new BoundsInt(amazonBounds.xMax + JapanGap, -BaySettings.Height / 2, 0, BaySettings.Width, BaySettings.Height, 1);
            DockInfo japanDock = BuildJapan(mapObject.transform, japanBounds, japanTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // La côte de la Grande Barrière, à l'est de la baie.
            TileSet reefTiles = CreateReefTiles();
            var reefBounds = new BoundsInt(japanBounds.xMax + ReefGap, -ReefSettings.Height / 2, 0, ReefSettings.Width, ReefSettings.Height, 1);
            DockInfo reefDock = BuildReef(mapObject.transform, reefBounds, reefTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // L'atoll des Maldives, à l'est de la Grande Barrière.
            TileSet atollTiles = CreateAtollTiles(tiles, reefTiles);
            var atollBounds = new BoundsInt(reefBounds.xMax + AtollGap, -AtollSettings.Height / 2, 0, AtollSettings.Width, AtollSettings.Height, 1);
            DockInfo atollDock = BuildAtoll(mapObject.transform, atollBounds, atollTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // La Côte des Squelettes, à l'est de l'atoll.
            TileSet skeletonTiles = CreateSkeletonTiles();
            var skeletonBounds = new BoundsInt(atollBounds.xMax + SkeletonGap, -SkeletonSettings.Height / 2, 0, SkeletonSettings.Width, SkeletonSettings.Height, 1);
            DockInfo skeletonDock = BuildSkeleton(mapObject.transform, skeletonBounds, skeletonTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // Les fjords de Norvège, à l'est de la Côte des Squelettes.
            TileSet fjordTiles = CreateFjordTiles();
            var fjordBounds = new BoundsInt(skeletonBounds.xMax + FjordGap, -FjordSettings.Height / 2, 0, FjordSettings.Width, FjordSettings.Height, 1);
            DockInfo fjordDock = BuildFjord(mapObject.transform, fjordBounds, fjordTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // La baie d'Ha Long, à l'est des fjords.
            TileSet haLongTiles = CreateHaLongTiles();
            var haLongBounds = new BoundsInt(fjordBounds.xMax + HaLongGap, -HaLongSettings.Height / 2, 0, HaLongSettings.Width, HaLongSettings.Height, 1);
            DockInfo haLongDock = BuildHaLong(mapObject.transform, haLongBounds, haLongTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            // La banquise du Grand Nord, à l'est de la baie d'Ha Long.
            TileSet iceTiles = CreateIceTiles();
            var iceBounds = new BoundsInt(haLongBounds.xMax + IceGap, -IceSettings.Height / 2, 0, IceSettings.Width, IceSettings.Height, 1);
            DockInfo iceDock = BuildIce(mapObject.transform, iceBounds, iceTiles, waterMap, landMap, lagoonLayer, sandLayer, grassLayer, pavingLayer, decorMap, staticObstacles);

            var worldMap = mapObject.GetComponent<WorldMap>();
            if (worldMap == null)
            {
                worldMap = mapObject.AddComponent<WorldMap>();
            }

            SetReference(worldMap, "_land", landMap);
            SetReference(worldMap, "_water", waterMap);
            worldMap.SetStaticObstacles(staticObstacles);
            var islandRegion = new Rect(bounds.xMin, bounds.yMin, width, height);
            var lakeRegion = new Rect(lakeBounds.xMin, lakeBounds.yMin, lakeBounds.size.x, lakeBounds.size.y);
            var amazonRegion = new Rect(amazonBounds.xMin, amazonBounds.yMin, amazonBounds.size.x, amazonBounds.size.y);
            var japanRegion = new Rect(japanBounds.xMin, japanBounds.yMin, japanBounds.size.x, japanBounds.size.y);
            var reefRegion = new Rect(reefBounds.xMin, reefBounds.yMin, reefBounds.size.x, reefBounds.size.y);
            var atollRegion = new Rect(atollBounds.xMin, atollBounds.yMin, atollBounds.size.x, atollBounds.size.y);
            var skeletonRegion = new Rect(skeletonBounds.xMin, skeletonBounds.yMin, skeletonBounds.size.x, skeletonBounds.size.y);
            var fjordRegion = new Rect(fjordBounds.xMin, fjordBounds.yMin, fjordBounds.size.x, fjordBounds.size.y);
            var haLongRegion = new Rect(haLongBounds.xMin, haLongBounds.yMin, haLongBounds.size.x, haLongBounds.size.y);
            var iceRegion = new Rect(iceBounds.xMin, iceBounds.yMin, iceBounds.size.x, iceBounds.size.y);
            worldMap.SetRegions(new[] { islandRegion, lakeRegion, amazonRegion, japanRegion, reefRegion, atollRegion, skeletonRegion, fjordRegion, haLongRegion, iceRegion },
                new[] { islandDock.Area, lakeDock.Area, amazonDock.Area, japanDock.Area, reefDock.Area, atollDock.Area, skeletonDock.Area, fjordDock.Area, haLongDock.Area, iceDock.Area, LakeBridgeArea, AmazonBridgeArea, JapanBridgeArea, ReefBridgeArea, FjordBridgeArea, IceBridgeArea }.Concat(AtollJetty).Concat(HaLongWalkways));
            BuildSkeletonLife(mapObject.transform, worldMap, player.transform, skeletonDock.Area);
            BuildFjordLife(mapObject.transform, worldMap, player.transform, fjordDock.Area);
            BuildHaLongLife(mapObject.transform, worldMap, player.transform, haLongDock.Area);
            BuildIceLife(mapObject.transform, worldMap, player.transform, iceDock.Area, 9);
            BuildIceHoles(mapObject.transform, controller, player.GetComponent<PlayerMovement>(), worldMap, new Vector2(iceBounds.xMin, iceBounds.yMin), 9);
            BuildAtollLife(mapObject.transform, worldMap, player.transform, atollDock.Area);
            BuildReefLife(mapObject.transform, worldMap, player.transform, reefDock.Area);
            BuildJapanLife(mapObject.transform, worldMap, player.transform, japanDock.Area);
            BuildAmazonLife(mapObject.transform, worldMap, player.transform, amazonDock.Area);
            BuildLakeLife(mapObject.transform, worldMap, player.transform, lakeDock.Area);
            BuildIslandLife(mapObject.transform, worldMap, player.transform, islandDock.Area);

            // Coins à bulles de chaque zone (pour l'épuisette, à venir).
            FishingSpots islandSpots = BuildSpots(mapObject.transform, "Coins de pêche de l'île", worldMap, 0, islandDock.Area);
            FishingSpots lakeSpots = BuildSpots(mapObject.transform, "Coins de pêche du lac", worldMap, 1, lakeDock.Area);
            var spotsSo = new SerializedObject(controller);
            SerializedProperty spotList = spotsSo.FindProperty("_spots");
            FishingSpots amazonSpots = BuildSpots(mapObject.transform, "Coins de pêche du fleuve", worldMap, 2, amazonDock.Area);
            FishingSpots japanSpots = BuildSpots(mapObject.transform, "Coins de pêche de la baie", worldMap, 3, japanDock.Area);
            FishingSpots reefSpots = BuildSpots(mapObject.transform, "Coins de pêche du récif", worldMap, 4, reefDock.Area);
            FishingSpots atollSpots = BuildSpots(mapObject.transform, "Coins de pêche de l'atoll", worldMap, 5, atollDock.Area);
            FishingSpots skeletonSpots = BuildSpots(mapObject.transform, "Coins de pêche de la Côte des Squelettes", worldMap, 6, skeletonDock.Area);
            FishingSpots fjordSpots = BuildSpots(mapObject.transform, "Coins de pêche du fjord", worldMap, 7, fjordDock.Area);
            FishingSpots haLongSpots = BuildSpots(mapObject.transform, "Coins de pêche de la baie d'Ha Long", worldMap, 8, haLongDock.Area);
            FishingSpots iceSpots = BuildSpots(mapObject.transform, "Coins de pêche de la banquise", worldMap, 9, iceDock.Area);
            // Remous légendaires (un par zone) : visibles une fois la légende
            // réveillée au laboratoire.
            BuildLegendSpot(mapObject.transform, "Remous légendaire de l'île", worldMap, 0, islandDock.Area);
            BuildLegendSpot(mapObject.transform, "Remous légendaire du lac", worldMap, 1, lakeDock.Area);   // Bramafan
            BuildLegendSpot(mapObject.transform, "Remous légendaire du fleuve", worldMap, 2, amazonDock.Area);   // Ipupiara
            BuildLegendSpot(mapObject.transform, "Remous légendaire de la baie", worldMap, 3, japanDock.Area);   // Isonade
            BuildLegendSpot(mapObject.transform, "Remous légendaire de l'atoll", worldMap, 5, atollDock.Area);   // Rannamaari
            BuildLegendSpot(mapObject.transform, "Remous légendaire du récif", worldMap, 4, reefDock.Area);   // Moha-moha
            BuildLegendSpot(mapObject.transform, "Remous légendaire de la Côte des Squelettes", worldMap, 6, skeletonDock.Area);   // Spectre des épaves
            BuildLegendSpot(mapObject.transform, "Remous légendaire du fjord", worldMap, 7, fjordDock.Area);   // Kraken
            BuildLegendSpot(mapObject.transform, "Remous légendaire de la baie d'Ha Long", worldMap, 8, haLongDock.Area);   // Long Vuong
            BuildLegendSpot(mapObject.transform, "Remous légendaire de la banquise", worldMap, 9, iceDock.Area);   // Dunkleosteus des glaces
            spotList.arraySize = 10;
            spotList.GetArrayElementAtIndex(9).objectReferenceValue = iceSpots;
            spotList.GetArrayElementAtIndex(8).objectReferenceValue = haLongSpots;
            spotList.GetArrayElementAtIndex(7).objectReferenceValue = fjordSpots;
            spotList.GetArrayElementAtIndex(5).objectReferenceValue = atollSpots;
            spotList.GetArrayElementAtIndex(6).objectReferenceValue = skeletonSpots;
            spotList.GetArrayElementAtIndex(0).objectReferenceValue = islandSpots;
            spotList.GetArrayElementAtIndex(1).objectReferenceValue = lakeSpots;
            spotList.GetArrayElementAtIndex(2).objectReferenceValue = amazonSpots;
            spotList.GetArrayElementAtIndex(3).objectReferenceValue = japanSpots;
            spotList.GetArrayElementAtIndex(4).objectReferenceValue = reefSpots;
            spotsSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(worldMap);

            // Position du joueur = ses pieds, au centre de la case.
            player.transform.position = new Vector3(bounds.xMin + spawn.x + 0.5f, bounds.yMin + spawn.y + 0.5f, 0f);

            SetReference(player.GetComponent<PlayerMovement>(), "_map", worldMap);
            SetReference(controller, "_angler", player.GetComponent<PlayerMovement>());
            SetReference(controller, "_map", worldMap);

            CameraFollow follow = null;
            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.orthographicSize = CameraSize;
                follow = camera.GetComponent<CameraFollow>();
                if (follow == null)
                {
                    follow = camera.gameObject.AddComponent<CameraFollow>();
                }

                SetReference(follow, "_target", player.transform);
                SetReference(follow, "_map", worldMap);
                camera.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, camera.transform.position.z);
            }

            // Boutique : pivot au sol, au milieu de la façade (bas de la case choisie) ; intérieur hors de l'île.
            var shopPosition = new Vector3(bounds.xMin + shopCell.x + 0.5f, bounds.yMin + shopCell.y, 0f);
            var interiorOrigin = new Vector2(bounds.xMax + 20f, bounds.yMin);
            ShopBuilding shop = BuildShop(shopPosition, interiorOrigin, worldMap, player.GetComponent<PlayerMovement>(), follow);

            // Aquarium : intérieur à côté de celui de la boutique, hors de l'île lui aussi.
            var aquariumPosition = new Vector3(bounds.xMin + aquariumCell.x + 0.5f, bounds.yMin + aquariumCell.y, 0f);
            // 40 cases sous l'île : sa longue rangée de salles (une par zone) ne déborde plus sur le lac.
            var aquariumInterior = new Vector2(bounds.xMax + 40f, bounds.yMin - 40f);
            AquariumBuilding aquarium = BuildAquarium(aquariumPosition, aquariumInterior, worldMap, player.GetComponent<PlayerMovement>(), follow, controller);

            // Maison du joueur : intérieur après celui de l'aquarium (qui s'arrête 174 cases après l'île), avant le lac.
            var housePosition = new Vector3(bounds.xMin + houseCell.x + 0.5f, bounds.yMin + houseCell.y, 0f);
            var houseInterior = new Vector2(bounds.xMax + 20f, bounds.yMin + 10f);   // au-dessus de celui de la boutique
            HouseBuilding house = BuildHouse(housePosition, houseInterior, worldMap, player.GetComponent<PlayerMovement>(), follow);
            Lighthouse lighthouse = BuildLighthouse(lighthousePosition);
            // Haut du phare : galerie où l'on marche jusqu'à la longue-vue, à côté des intérieurs de la boutique et de la maison.
            LookoutSetup.BuildTop(lighthouse.gameObject, new Vector2(bounds.xMax + 40f, bounds.yMin + 10f), worldMap, player.GetComponent<PlayerMovement>(), follow);

            // Laboratoire : intérieur au-dessus de celui de la maison.
            var labPosition = new Vector3(bounds.xMin + labCell.x + 0.5f, bounds.yMin + labCell.y, 0f);
            var labInterior = new Vector2(bounds.xMax + 20f, bounds.yMin + 20f);
            LabBuilding lab = BuildLab(labPosition, labInterior, worldMap, player.GetComponent<PlayerMovement>(), follow);

            // Animalerie : intérieur au-dessus de celui du laboratoire.
            var petShopPosition = new Vector3(bounds.xMin + petShopCell.x + 0.5f, bounds.yMin + petShopCell.y, 0f);
            var petShopInterior = new Vector2(bounds.xMax + 20f, bounds.yMin + 30f);
            PetShopBuilding petShop = BuildPetShop(petShopPosition, petShopInterior, worldMap, player.GetComponent<PlayerMovement>(), follow);

            // Maisons des habitants : on y entre ; intérieurs au-dessus de celui de l'animalerie, bien espacés (la caméra
            // voit plus haut que ces petites pièces).
            for (int i = 0; i < villagerCells.Count; i++)
            {
                var foot = new Vector3(bounds.xMin + villagerCells[i].x + 0.5f, bounds.yMin + villagerCells[i].y, 0f);
                BuildVillagerHouse(i, foot, new Vector2(bounds.xMax + 20f, bounds.yMin + 44f + i * 14f), worldMap, player.GetComponent<PlayerMovement>(), follow);
            }

            // Cabane de Chiyo, à Izu : 9e maison d'habitant, intérieur au-dessus des autres.
            BuildVillagerHouse(8, ChiyoDoor, new Vector2(bounds.xMax + 20f, bounds.yMin + 44f + 8 * 14f), worldMap, player.GetComponent<PlayerMovement>(), follow,
                HomeArt.AmaHut, PixelArt.Save("Assets/_Project/Art/Buildings/Baie_Maison_Chiyo.png", JapanLandmarkArt.House(0), VolumeCanvas.PixelsPerUnit,
                    new Vector2(0.5f + ChiyoDoorShift * VolumeCanvas.PixelsPerUnit / JapanLandmarkArt.HouseWidth, JapanLandmarkArt.HousePivot.y)),
                new Vector2(3.5f, 1.9f), -ChiyoDoorShift);

            // La grotte de Chiyo, à Ha Long : intérieur au-dessus de la cabane de Chiyo.
            BuildCave(CaveDoor, new Vector2(bounds.xMax + 20f, bounds.yMin + 44f + 9 * 14f), worldMap, player.GetComponent<PlayerMovement>(), follow);

            // Magasin de cartes, en haut de l'île : intérieur au-dessus de la grotte de Chiyo.
            var cardShopPosition = new Vector3(bounds.xMin + cardShopCell.x + 0.5f, bounds.yMin + cardShopCell.y, 0f);
            CardShopBuilding cardShop = BuildCardShop(cardShopPosition, new Vector2(bounds.xMax + 20f, bounds.yMin + 44f + 11 * 14f), worldMap, player.GetComponent<PlayerMovement>(), follow);

            for (int i = villagerCells.Count; i < 8; i++)
            {
                foreach (string name in new[] { $"Maison d'habitant {i + 1}", $"Maison d'habitant {i + 1} - Intérieur" })
                {
                    GameObject old = GameObject.Find(name);
                    if (old != null) Object.DestroyImmediate(old);
                }
            }

            BuildMinimap(worldMap, decorMap, player.transform, tiles, lakeTiles, amazonTiles, japanTiles, reefTiles, atollTiles, skeletonTiles, fjordTiles, haLongTiles, shop, aquarium, house.transform, lighthouse.transform, lab.transform, petShop.transform, cardShop.transform, new[] { islandDock.Marker, lakeDock.Marker, amazonDock.Marker, japanDock.Marker, reefDock.Marker, atollDock.Marker, skeletonDock.Marker, fjordDock.Marker, haLongDock.Marker, iceDock.Marker });
            return new Buildings
            {
                Shop = shop, Aquarium = aquarium, Lab = lab,
                IslandRegion = islandRegion, IslandDock = islandDock,
                LakeRegion = lakeRegion, LakeDock = lakeDock,
                AmazonRegion = amazonRegion, AmazonDock = amazonDock,
                JapanRegion = japanRegion, JapanDock = japanDock,
                ReefRegion = reefRegion, ReefDock = reefDock,
                AtollRegion = atollRegion, AtollDock = atollDock,
                SkeletonRegion = skeletonRegion, SkeletonDock = skeletonDock,
                FjordRegion = fjordRegion, FjordDock = fjordDock,
                HaLongRegion = haLongRegion, HaLongDock = haLongDock,
                IceRegion = iceRegion, IceDock = iceDock,
            };
        }

        // ---------- Lac d'Annecy et pontons ----------

        /// <summary>Tuiles du lac en volume (32 px) : eau calme, hauts-fonds, galets, pré alpin, sapins, roseaux, nénuphars, rochers.</summary>
        private static TileSet CreateLakeTiles()
        {
            // Sol en volume à 32 px (VolumeLakeArt) : eau calme, galets, pré alpin, sapins.
            int ppu = VolumeLakeArt.Size;
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Lac_Eau_{i}", f => VolumeLakeArt.Water(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Lac_Galets_{i}", VolumeLakeArt.Gravel(i), Vector2.one * 0.5f, ppu);
                set.Grass[i] = SaveTile($"Lac_Pre_{i}", VolumeLakeArt.Meadow(0), Vector2.one * 0.5f, ppu);
            }

            set.Palm = SaveTile("Sapin", VolumeLakeArt.Pine(), VolumeLakeArt.TreePivot, ppu);

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeLakeArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // les hauts-fonds s'effacent en transparence dans l'eau profonde
            };
            var gravel = new TransitionArt.Style
            {
                Fill = VolumeLakeArt.Gravel(0),
                InnerBand = 0.07f, InnerColor = new Color(0.38f, 0.39f, 0.38f), InnerBlend = 1f,      // galets mouillés
                OuterBand = 0.07f, OuterColor = new Color(0.78f, 0.88f, 0.88f), DitherOuter = false,  // clapot
            };
            var meadow = new TransitionArt.Style
            {
                Fill = VolumeLakeArt.Meadow(0),
                InnerBand = 0.06f, InnerColor = LakeArt.Meadow(new Color(0.24f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = LakeArt.Meadow(new Color(0.40f, 0.68f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("LacEau", shallow);
            set.SandEdges = SaveEdges("LacGalets", gravel);
            set.GrassEdges = SaveEdges("LacPre", meadow);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/LacEau_15b", VolumeLakeArt.Shallow(1), Vector2.one * 0.5f, ppu) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/LacGalets_15b", VolumeLakeArt.Gravel(1), Vector2.one * 0.5f, ppu),
                SaveTile("Bords/LacGalets_15c", VolumeLakeArt.Gravel(2), Vector2.one * 0.5f, ppu),
            };
            set.GrassFull = new[]
            {
                set.GrassEdges[15],
                SaveTile("Bords/LacPre_15b", VolumeLakeArt.Meadow(1), Vector2.one * 0.5f, ppu), // gentianes
                SaveTile("Bords/LacPre_15c", VolumeLakeArt.Meadow(2), Vector2.one * 0.5f, ppu), // marguerites
            };

            // Décor du lac : roseaux au bord de l'eau, nénuphars, rochers.
            set.Reeds = new[] { SaveTile("Decor/Roseaux_0", VolumeLakeArt.Reeds(0), new Vector2(0.5f, 8f / 48f), ppu), SaveTile("Decor/Roseaux_1", VolumeLakeArt.Reeds(1), new Vector2(0.5f, 8f / 48f), ppu) };
            set.Lilies = new[] { SaveTile("Decor/Nenuphar_0", VolumeLakeArt.Lily(0), Vector2.one * 0.5f, ppu), SaveTile("Decor/Nenuphar_1", VolumeLakeArt.Lily(1), Vector2.one * 0.5f, ppu), SaveTile("Decor/Nenuphar_2", VolumeLakeArt.Lily(2), Vector2.one * 0.5f, ppu) };
            Vector2 rockPivot = new Vector2(0.5f, 0.4f / (VolumeIslandArt.RockHeight / (float)ppu));
            set.Rocks = new[] { SaveTile("Decor/Lac_Rocher_0", LakeArt.Gravel(VolumeIslandArt.Rock(0)), rockPivot, ppu), SaveTile("Decor/Lac_Rocher_1", VolumeIslandArt.Rock(1), rockPivot, ppu) };
            return set;
        }

        /// <summary>
        /// La vie de l'Île Mahana : raies sous l'eau du lagon, bernard-l'ermite sur la plage, papillons, poissons
        /// volants, frégate qui traverse le ciel et ombres de nuages.
        /// </summary>
        private static void BuildIslandLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] Volume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Mahana_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie de l'île", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null)
            {
                life = go.AddComponent<AmbientLife>();
            }

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 0;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("Raie", 2, VolumeIslandLifeArt.Ray), 4, 0.45f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17; // sous l'eau
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 1;
            SetSwimmer(walkers.GetArrayElementAtIndex(0), Volume("BernardLermite", 2, VolumeIslandLifeArt.HermitCrab), 7, 0.35f);
            SetSprites(so.FindProperty("_dragonfly"), Volume("Papillon", 2, VolumeIslandLifeArt.Butterfly));
            so.FindProperty("_dragonflies").intValue = 2;
            SetSprites(so.FindProperty("_jumpingFish"), Volume("PoissonVolant", 3, VolumeIslandLifeArt.FlyingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            so.FindProperty("_jumpLength").floatValue = 3f;   // le poisson volant plane loin
            so.FindProperty("_jumpHeight").floatValue = 0.9f;
            so.FindProperty("_jumpSeconds").floatValue = 1.1f;
            SetSprites(so.FindProperty("_passer"), Volume("Fregate", 2, VolumeIslandLifeArt.Frigatebird));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Mahana_Fregate_Ombre.png", VolumeIslandLifeArt.FrigatebirdShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 5;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>La faune du lac (cygnes, canards, libellules, poissons qui sautent, ombres de nuages), animée en jeu.</summary>
        private static void BuildLakeLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] Volume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Lac_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie du lac", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null)
            {
                life = go.AddComponent<AmbientLife>();
            }

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 1;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 2;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("Cygne", 2, VolumeLakeLifeArt.Swan), 3, 0.35f);
            SetSwimmer(swimmers.GetArrayElementAtIndex(1), Volume("Canard", 2, VolumeLakeLifeArt.Duck), 6, 0.6f);
            SetSprites(so.FindProperty("_dragonfly"), Volume("Libellule", 2, VolumeLakeLifeArt.Dragonfly));
            SetSprites(so.FindProperty("_jumpingFish"), Volume("PoissonSaute", 3, VolumeLakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>La nuit : lucioles qui clignotent et reflet de la lune, en matériau non éclairé (ils brillent dans le noir).</summary>
        private static void SetNightLife(SerializedObject so, System.Func<string, int, System.Func<int, Color[,]>, Sprite[]> frames)
        {
            SetSprites(so.FindProperty("_glint"), frames("Reflet", 3, LakeLifeArt.Glint));
            SetSprites(so.FindProperty("_firefly"), frames("Luciole", 2, NightLifeArt.Firefly));
            so.FindProperty("_fireflies").intValue = 6;
            SetSprites(so.FindProperty("_moonGlint"), frames("RefletLune", 3, NightLifeArt.MoonGlint));
            so.FindProperty("_glowMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        }

        private static FishingSpots BuildSpots(Transform root, string name, WorldMap map, int region, Rect dock)
        {
            const string folder = "Assets/_Project/Art/Ambient";
            Sprite[] Frames(string file, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/{file}_{i}.png", draw(i), TileArt.Size, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject(name, root);
            var spots = go.GetComponent<FishingSpots>();
            if (spots == null)
            {
                spots = go.AddComponent<FishingSpots>();
            }

            var so = new SerializedObject(spots);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = region;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 3f, dock.yMin - 3f, dock.width + 6f, dock.height + 6f);
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            so.FindProperty("_bubble").objectReferenceValue = PixelArt.Save($"{folder}/BulleSurface.png", AquariumLifeArt.Bubble(), TileArt.Size, Vector2.one * 0.5f);
            so.ApplyModifiedPropertiesWithoutUndo();
            return spots;
        }

        /// <summary>Le remous d'une légende ; sa légende et la progression sont reliées par le menu du prototype.</summary>
        private static LegendSpot BuildLegendSpot(Transform root, string name, WorldMap map, int region, Rect dock)
        {
            GameObject go = EnsureObject(name, root);
            var spot = go.GetComponent<LegendSpot>();
            if (spot == null)
            {
                spot = go.AddComponent<LegendSpot>();
            }

            // Remous et ondes dessinés à la taille du jeu (16 px par case) : nets, jamais agrandis.
            const string folder = "Assets/_Project/Art/Ambient";
            var center = new Vector2(0.5f, 0.5f);
            var eddy = new Sprite[LegendSpotArt.EddyFrames];
            for (int i = 0; i < eddy.Length; i++)
            {
                eddy[i] = PixelArt.Save($"{folder}/Remous_{i}.png", LegendSpotArt.Eddy(i), LegendSpotArt.PixelsPerUnit, center);
            }

            var waves = new Sprite[LegendSpotArt.WaveFrames];
            for (int i = 0; i < waves.Length; i++)
            {
                waves[i] = PixelArt.Save($"{folder}/Remous_Onde_{i}.png", LegendSpotArt.Wave(i), LegendSpotArt.PixelsPerUnit, center);
            }

            var so = new SerializedObject(spot);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = region;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 5f, dock.yMin - 5f, dock.width + 10f, dock.height + 10f);
            SetSprites(so.FindProperty("_eddyFrames"), eddy);
            SetSprites(so.FindProperty("_waveFrames"), waves);
            so.ApplyModifiedPropertiesWithoutUndo();
            return spot;
        }

        private static void SetSwimmer(SerializedProperty entry, Sprite[] frames, int count, float speed)
        {
            SetSprites(entry.FindPropertyRelative("Frames"), frames);
            entry.FindPropertyRelative("Count").intValue = count;
            entry.FindPropertyRelative("Speed").floatValue = speed;
        }

        private static void SetSprites(SerializedProperty array, Sprite[] sprites)
        {
            array.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            }
        }

        /// <summary>
        /// Dessine le lac d'après son plan (<see cref="LakePlan"/>) dans les couches de la carte, sans effacer l'île :
        /// eau, galets et prés, chemin de terre, falaise et cascade au pied des montagnes, prairie fleurie, forêts,
        /// roseaux, nénuphars, rochers, herbes hautes, îlot, passerelle, chalet et montagnes enneigées ; puis le ponton.
        /// </summary>
        private static DockInfo BuildLake(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            LakePlan plan = LakePlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = LakeSettings.Seed;
            Vector3Int Cell(int x, int y) => new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
            Vector3 World(float x, float y) => new Vector3(bounds.xMin + x, bounds.yMin + y, 0f);

            var waterTiles = new TileBase[width * height];
            var landTiles = new TileBase[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = x + y * width;
                    float hash = IslandGenerator.CellHash(x, y, seed);
                    waterTiles[index] = tiles.Deep[hash < 0.5f ? 0 : 1];
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.88f ? 0 : hash < 0.95f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[0];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            // Hauts-fonds étroits (2 cases) : le lac est petit, le bleu profond garde une forme ronde.
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= 2, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            // Herbe unie partout ; les fleurs ne poussent que dans la prairie et autour du chalet.
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, new[] { tiles.GrassFull[0], tiles.GrassFull[0] }, seed + 4, false);
            bool Flower(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && plan.Flowers[x, y];
            for (int x = 0; x < width - 1; x++)
            {
                for (int y = 0; y < height - 1; y++)
                {
                    if (Flower(x, y) && Flower(x + 1, y) && Flower(x, y + 1) && Flower(x + 1, y + 1))
                    {
                        grassLayer.SetTile(Cell(x, y), tiles.GrassFull[IslandGenerator.CellHash(x, y, seed + 9) < 0.5f ? 1 : 2]);
                    }
                }
            }

            // Chemin de terre battue (double grille, sur la couche des pavés de l'île).
            var dirt = new TransitionArt.Style
            {
                Fill = VolumeLakeArt.Dirt(0),
                InnerBand = 0.06f, InnerColor = new Color(0.50f, 0.37f, 0.24f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = LakeArt.Meadow(new Color(0.30f, 0.52f, 0.26f)), DitherOuter = true,
            };
            Tile[] dirtEdges = SaveEdges("LacChemin", dirt);
            Tile[] dirtFull = { dirtEdges[15], SaveTile("Bords/LacChemin_15b", VolumeLakeArt.Dirt(1), Vector2.one * 0.5f, VolumeLakeArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Path[x, y], dirtEdges, dirtFull, seed + 5, false);

            // Falaise au pied des montagnes (couche « Rendu - Falaises », au-dessus du sol) et cascade animée.
            Tilemap cliffLayer = EnsureTilemap(mapRoot, "Rendu - Falaises", -10, TilemapRenderer.Mode.Chunk);
            cliffLayer.ClearAllTiles();
            cliffLayer.transform.localPosition = Vector3.zero;
            var cliffTop = SaveTile("Lac_Falaise_Haut", VolumeLakeArt.CliffTop(), Vector2.one * 0.5f, VolumeLakeArt.Size);
            var faces = new Tile[3];
            var bases = new Tile[3];
            for (int i = 0; i < 3; i++)
            {
                faces[i] = SaveTile($"Lac_Falaise_Paroi_{i}", VolumeLakeArt.CliffFace(i), Vector2.one * 0.5f, VolumeLakeArt.Size);
                bases[i] = SaveTile($"Lac_Falaise_Pied_{i}", VolumeLakeArt.CliffBase(i), Vector2.one * 0.5f, VolumeLakeArt.Size);
            }

            var waterfall = new Tile[3, 3];
            for (int c = 0; c < 3; c++)
            {
                for (int r = 0; r < 3; r++)
                {
                    int column = c, row = r;
                    waterfall[c, r] = SaveAnimatedWater($"Lac_Cascade_{c}_{r}", f => VolumeLakeArt.Waterfall(column, row, f));
                }
            }

            for (int x = 0; x < width; x++)
            {
                int ridge = plan.Ridge[x];
                int variant = Mathf.FloorToInt(IslandGenerator.CellHash(x, 0, seed + 11) * 3f) % 3;
                int fall = x - (plan.Waterfall.x - 1);
                if (fall >= 0 && fall < 3)
                {
                    for (int r = 0; r < 3; r++) cliffLayer.SetTile(Cell(x, ridge - 2 + r), waterfall[fall, r]);
                }
                else
                {
                    if (ridge < height) cliffLayer.SetTile(Cell(x, ridge), cliffTop);
                    cliffLayer.SetTile(Cell(x, ridge - 1), faces[variant]);
                    cliffLayer.SetTile(Cell(x, ridge - 2), bases[variant]);
                }

                // Plateau et falaise : infranchissables (un rectangle par colonne).
                obstacles.Add(new Rect(bounds.xMin + x, bounds.yMin + ridge - 2, 1f, height - ridge + 2));
            }

            // Ponton sur la rive sud, au bout du petit chemin, vers le nord.
            DockInfo dock = BuildDock(mapRoot, "Ponton - Lac d'Annecy", terrain, bounds, plan.DockFoot, Vector2Int.up);
            Vector2 dockCell = dock.Area.center - new Vector2(bounds.xMin, bounds.yMin);
            var taken = new bool[width, height];
            bool NearDock(int x, int y, int margin) => Mathf.Abs(x - dockCell.x) <= 3 + margin && Mathf.Abs(y - dockCell.y) <= 5 + margin;
            void Put(int x, int y, Tile tile)
            {
                taken[x, y] = true;
                decorMap.SetTile(Cell(x, y), tile);
            }

            // Passerelle sur le torrent : on y marche comme sur le ponton.
            if (plan.Bridge.width > 0)
            {
                Sprite bridge = PixelArt.Save($"{TilesFolder}/Lac_Passerelle.png", VolumeLakeArt.Bridge(plan.Bridge.width, plan.Bridge.height), VolumeLakeArt.Size, new Vector2(0f, 4f / (plan.Bridge.height * VolumeLakeArt.Size + 8)));
                GameObject bridgeObject = EnsureObject("Passerelle du lac", mapRoot);
                bridgeObject.transform.position = World(plan.Bridge.xMin, plan.Bridge.yMin);
                SetSprite(bridgeObject, bridge, -9).spriteSortPoint = SpriteSortPoint.Center;
                LakeBridgeArea = new Rect(bounds.xMin + plan.Bridge.xMin - 0.2f, bounds.yMin + plan.Bridge.yMin, plan.Bridge.width + 0.4f, plan.Bridge.height);
                for (int x = plan.Bridge.xMin; x < plan.Bridge.xMax; x++)
                {
                    for (int y = plan.Bridge.yMin; y < plan.Bridge.yMax; y++) taken[x, y] = true;
                }
            }

            // Chalet savoyard au bout de la presqu'île.
            Sprite chalet = PixelArt.Save("Assets/_Project/Art/Buildings/Lac_Chalet.png", LakeLandmarkArt.Chalet(), VolumeCanvas.PixelsPerUnit, LakeLandmarkArt.ChaletPivot);
            GameObject chaletObject = EnsureObject("Chalet du lac", mapRoot);
            chaletObject.transform.position = World(plan.Chalet.x + 0.5f, plan.Chalet.y);
            SetSprite(chaletObject, chalet, 10);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Chalet.x + 0.5f - 2f, bounds.yMin + plan.Chalet.y, 4f, 3f), new Color(0.56f, 0.36f, 0.20f), false));
            obstacles.Add(new Rect(bounds.xMin + plan.Chalet.x + 0.5f - 1.8f, bounds.yMin + plan.Chalet.y - 0.1f, 3.6f, 2.4f));
            for (int x = plan.Chalet.x - 2; x <= plan.Chalet.x + 2; x++)
            {
                for (int y = plan.Chalet.y; y <= plan.Chalet.y + 3; y++) taken[x, y] = true;
            }

            // Montagnes enneigées au fond, sur le plateau.
            for (int i = 0; i < 3; i++)
            {
                Sprite mountain = PixelArt.Save($"{TilesFolder}/Lac_Montagne_{i % 2}.png", LakeLandmarkArt.Mountain(i % 2), VolumeCanvas.PixelsPerUnit, LakeLandmarkArt.MountainPivot);
                GameObject mountainObject = EnsureObject($"Montagne du lac {i + 1}", mapRoot);
                mountainObject.transform.position = World(13f + i * 27f, height - 7f + (i == 1 ? 1f : 0f));
                SetSprite(mountainObject, mountain, 10);
                Vector3 foot = mountainObject.transform.position;
                MinimapBlocks.Add((new Rect(foot.x - 5f, foot.y, 10f, 6f), new Color(0.52f, 0.54f, 0.60f), true));
            }

            Tile[] flowerClumps = { SaveTile("Lac_Fleurs_0", VolumeLakeArt.FlowerClump(0), new Vector2(0.5f, 2f / 32f), VolumeLakeArt.Size),
                SaveTile("Lac_Fleurs_1", VolumeLakeArt.FlowerClump(1), new Vector2(0.5f, 2f / 32f), VolumeLakeArt.Size),
                SaveTile("Lac_Fleurs_2", VolumeLakeArt.FlowerClump(2), new Vector2(0.5f, 2f / 32f), VolumeLakeArt.Size) };
            Tile[] broadleaves = { SaveTile("Lac_Hetre", VolumeLakeArt.Broadleaf(0), VolumeLakeArt.TreePivot, VolumeLakeArt.Size),
                SaveTile("Lac_Bouleau", VolumeLakeArt.Broadleaf(1), VolumeLakeArt.TreePivot, VolumeLakeArt.Size) };
            Tile[] tallGrass = { SaveTile("Lac_HerbesHautes_0", VolumeLakeArt.TallGrass(0), new Vector2(0.5f, 2f / 32f), VolumeLakeArt.Size),
                SaveTile("Lac_HerbesHautes_1", VolumeLakeArt.TallGrass(1), new Vector2(0.5f, 2f / 32f), VolumeLakeArt.Size) };
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    if (taken[x, y] || plan.Path[x, y] || plan.Plateau[x, y] || plan.Cliff[x, y]) continue;
                    float hash = IslandGenerator.CellHash(x, y, seed + 7);
                    bool besideWater = terrain[x + 1, y] == TerrainType.Water || terrain[x - 1, y] == TerrainType.Water
                        || terrain[x, y + 1] == TerrainType.Water || terrain[x, y - 1] == TerrainType.Water;
                    if (terrain[x, y] == TerrainType.Sand && besideWater && hash < 0.22f && !NearDock(x, y, 1))
                    {
                        Put(x, y, tiles.Reeds[hash < 0.11f ? 0 : 1]);   // roseaux au ras de l'eau
                    }
                    else if (terrain[x, y] == TerrainType.Water && distance[x, y] >= 2 && distance[x, y] <= 4 && hash < 0.07f && !NearDock(x, y, 3))
                    {
                        Put(x, y, tiles.Lilies[Mathf.FloorToInt(hash / 0.07f * 3f) % 3]);   // nénuphars en eau calme
                    }
                    else if (terrain[x, y] == TerrainType.Grass && y + 1 < height && plan.Cliff[x, y + 1] && hash < 0.18f)
                    {
                        // Éboulis au pied de la falaise.
                        Put(x, y, tiles.Rocks[hash < 0.09f ? 1 : 0]);
                        obstacles.Add(new Rect(bounds.xMin + x + 0.1f, bounds.yMin + y + 0.15f, 0.8f, 0.45f));
                    }
                    else if (plan.Flowers[x, y] && hash < 0.45f)
                    {
                        Put(x, y, flowerClumps[Mathf.FloorToInt(hash / 0.45f * 3f) % 3]);   // touffes de fleurs de la prairie
                    }
                    else if (terrain[x, y] == TerrainType.Grass && !plan.Flowers[x, y] && plan.Forest[x, y] < 0.3f && hash > 0.93f)
                    {
                        Put(x, y, tallGrass[hash > 0.965f ? 1 : 0]);   // herbes hautes (on passe à travers)
                    }
                }
            }

            foreach (Vector2Int rock in plan.WaterRocks)
            {
                Put(rock.x, rock.y, tiles.Rocks[(rock.x + rock.y) % 2]);
            }

            // Forêts : sapins selon la densité du plan (un sapin au moins tous les deux pas), l'îlot et son arbre.
            var pines = new List<Vector2Int> { plan.IsletTree };
            decorMap.SetTile(Cell(plan.IsletTree.x, plan.IsletTree.y), tiles.Palm);
            obstacles.Add(TownLayout.PalmFootprint(World(plan.IsletTree.x + 0.5f, plan.IsletTree.y + 0.5f)));
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float density = plan.Forest[x, y];
                    if (density <= 0f || taken[x, y] || NearDock(x, y, 1) || IslandGenerator.CellHash(x, y, seed + 1) > density) continue;
                    if (pines.Exists(other => Mathf.Abs(other.x - x) < 2 && Mathf.Abs(other.y - y) < 2)) continue;
                    pines.Add(new Vector2Int(x, y));
                    if (!plan.Plateau[x, y]) obstacles.Add(TownLayout.PalmFootprint(World(x + 0.5f, y + 0.5f)));
                    // Sapins en montagne ; en bas, un tiers de feuillus (hêtres, bouleaux) mêlés aux sapins.
                    float kind = IslandGenerator.CellHash(x, y, seed + 21);
                    decorMap.SetTile(Cell(x, y), plan.Plateau[x, y] || kind > 0.35f ? tiles.Palm : broadleaves[kind < 0.15f ? 1 : 0]);
                }
            }

            return dock;
        }

        /// <summary>La passerelle du lac (on y marche comme sur un ponton) ; posée par <see cref="BuildLake"/>.</summary>
        private static Rect LakeBridgeArea;

        /// <summary>Grands repères des zones (bâtiments, montagnes) à dessiner sur la minimap ; remplis pendant la génération.</summary>
        private static readonly List<(Rect Area, Color Color, bool Mountain)> MinimapBlocks = new List<(Rect, Color, bool)>();

        /// <summary>Tuiles du fleuve : celles de l'île recolorées (eau brune, vase, jungle), grands arbres et décor.</summary>
        private static TileSet CreateAmazonTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Fleuve_Eau_{i}", f => VolumeAmazonArt.Water(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Fleuve_Vase_{i}", VolumeAmazonArt.Mud(0), Vector2.one * 0.5f, VolumeAmazonArt.Size);
                set.Grass[i] = SaveTile($"Fleuve_Jungle_{i}", VolumeAmazonArt.Jungle(0), Vector2.one * 0.5f, VolumeAmazonArt.Size);
            }

            set.Palm = SaveTile("ArbreJungle_0", AmazonArt.Tree(0), AmazonArt.TreePivot, TileArt.Size);
            // Deuxième arbre (autre vert), rangé dans Rocks pour le poser comme le premier.
            set.Rocks = new[] { SaveTile("ArbreJungle_1", AmazonArt.Tree(1), AmazonArt.TreePivot, TileArt.Size) };

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeAmazonArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // les hauts-fonds s'effacent en transparence dans le courant
            };
            var mud = new TransitionArt.Style
            {
                Fill = VolumeAmazonArt.Mud(0),
                InnerBand = 0.07f, InnerColor = new Color(0.24f, 0.14f, 0.10f), InnerBlend = 1f,     // vase mouillée
                OuterBand = 0.07f, OuterColor = new Color(0.78f, 0.70f, 0.52f), DitherOuter = false, // écume brune
            };
            var jungle = new TransitionArt.Style
            {
                Fill = VolumeAmazonArt.Jungle(0),
                InnerBand = 0.06f, InnerColor = AmazonArt.Jungle(new Color(0.24f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = AmazonArt.Jungle(new Color(0.40f, 0.68f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("FleuveEau", shallow);
            set.SandEdges = SaveEdges("FleuveVase", mud);
            set.GrassEdges = SaveEdges("FleuveJungle", jungle);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/FleuveEau_15b", VolumeAmazonArt.Shallow(1), Vector2.one * 0.5f, VolumeAmazonArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/FleuveVase_15b", VolumeAmazonArt.Mud(1), Vector2.one * 0.5f, VolumeAmazonArt.Size),
                SaveTile("Bords/FleuveVase_15c", VolumeAmazonArt.Mud(0), Vector2.one * 0.5f, VolumeAmazonArt.Size),
            };
            set.GrassFull = new[]
            {
                set.GrassEdges[15],
                SaveTile("Bords/FleuveJungle_15b", VolumeAmazonArt.Jungle(1), Vector2.one * 0.5f, VolumeAmazonArt.Size), // héliconias
                SaveTile("Bords/FleuveJungle_15c", VolumeAmazonArt.Jungle(2), Vector2.one * 0.5f, VolumeAmazonArt.Size), // orchidées
            };

            set.Reeds = new[] { SaveTile("Decor/Fougere_0", VolumeAmazonArt.Fern(0), new Vector2(0.5f, 2f / 40f), VolumeAmazonArt.Size), SaveTile("Decor/Fougere_1", VolumeAmazonArt.Fern(1), new Vector2(0.5f, 2f / 40f), VolumeAmazonArt.Size) };
            set.Lilies = new[] { SaveTile("Decor/Victoria_0", VolumeAmazonArt.GiantLily(0), Vector2.one * 0.5f, VolumeAmazonArt.Size), SaveTile("Decor/Victoria_1", VolumeAmazonArt.GiantLily(1), Vector2.one * 0.5f, VolumeAmazonArt.Size), SaveTile("Decor/Victoria_2", VolumeAmazonArt.GiantLily(2), Vector2.one * 0.5f, VolumeAmazonArt.Size) };
            return set;
        }

        /// <summary>
        /// Dessine le fleuve d'après son plan (<see cref="AmazonPlan"/>) dans les couches de la carte, sans effacer le
        /// reste : eau, vase, jungle, banc de sable pâle, chemin de terre rouge, passerelle sur l'igarapé, village sur
        /// pilotis et sa pirogue, fromager géant, forêt inondée, grands arbres, açaí, bananiers, sous-bois, troncs couchés,
        /// fougères et nénuphars géants ; puis le ponton.
        /// </summary>
        private static DockInfo BuildAmazon(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            AmazonPlan plan = AmazonPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = RiverSettings.Seed;
            Vector3Int Cell(int x, int y) => new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
            Vector3 World(float x, float y) => new Vector3(bounds.xMin + x, bounds.yMin + y, 0f);

            var waterTiles = new TileBase[width * height];
            var landTiles = new TileBase[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = x + y * width;
                    float hash = IslandGenerator.CellHash(x, y, seed);
                    waterTiles[index] = tiles.Deep[hash < 0.5f ? 0 : 1];
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.88f ? 0 : hash < 0.95f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Banc de sable pâle puis chemin de terre rouge (double grille, sur la couche des pavés de l'île).
            var beach = new TransitionArt.Style
            {
                Fill = VolumeAmazonArt.Beach(0),
                InnerBand = 0.06f, InnerColor = new Color(0.80f, 0.70f, 0.50f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = AmazonArt.Mud(new Color(0.86f, 0.74f, 0.52f)), DitherOuter = true,
            };
            Tile[] beachEdges = SaveEdges("FleuveBanc", beach);
            Tile[] beachFull = { beachEdges[15], SaveTile("Bords/FleuveBanc_15b", VolumeAmazonArt.Beach(1), Vector2.one * 0.5f, VolumeAmazonArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Beach[x, y], beachEdges, beachFull, seed + 5, false);
            var dirt = new TransitionArt.Style
            {
                Fill = VolumeAmazonArt.Dirt(0),
                InnerBand = 0.06f, InnerColor = new Color(0.54f, 0.25f, 0.15f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = AmazonArt.Jungle(new Color(0.30f, 0.52f, 0.26f)), DitherOuter = true,
            };
            Tile[] dirtEdges = SaveEdges("FleuveChemin", dirt);
            Tile[] dirtFull = { dirtEdges[15], SaveTile("Bords/FleuveChemin_15b", VolumeAmazonArt.Dirt(1), Vector2.one * 0.5f, VolumeAmazonArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Path[x, y], dirtEdges, dirtFull, seed + 6, false);

            // Ponton du village, vers le nord (le fleuve).
            // BuildDock essaie d'abord 3 cases à droite du point donné : on le décale pour qu'il tombe au bout du chemin.
            DockInfo dock = BuildDock(mapRoot, "Ponton - Fleuve Amazone", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.up);

            // Passerelle sur l'igarapé : on y marche comme sur le ponton.
            if (plan.Bridge.width > 0)
            {
                Sprite bridge = PixelArt.Save($"{TilesFolder}/Fleuve_Passerelle.png", VolumeLakeArt.Bridge(plan.Bridge.width, plan.Bridge.height), VolumeLakeArt.Size, new Vector2(0f, 4f / (plan.Bridge.height * VolumeLakeArt.Size + 8)));
                GameObject bridgeObject = EnsureObject("Passerelle de l'igarapé", mapRoot);
                bridgeObject.transform.position = World(plan.Bridge.xMin, plan.Bridge.yMin);
                SetSprite(bridgeObject, bridge, -9).spriteSortPoint = SpriteSortPoint.Center;
                AmazonBridgeArea = new Rect(bounds.xMin + plan.Bridge.xMin - 0.2f, bounds.yMin + plan.Bridge.yMin, plan.Bridge.width + 0.4f, plan.Bridge.height);
            }

            // Village riverain : maisons sur pilotis (pieds solides), pirogue amarrée.
            for (int i = 0; i < plan.Houses.Count; i++)
            {
                Vector2Int house = plan.Houses[i];
                Sprite sprite = PixelArt.Save($"Assets/_Project/Art/Buildings/Fleuve_Palafita_{i % 2}.png", AmazonLandmarkArt.StiltHouse(i % 2), VolumeCanvas.PixelsPerUnit, AmazonLandmarkArt.HousePivot);
                GameObject houseObject = EnsureObject($"Maison sur pilotis {i + 1}", mapRoot);
                houseObject.transform.position = World(house.x + 0.5f, house.y);
                SetSprite(houseObject, sprite, 10);
                obstacles.Add(new Rect(bounds.xMin + house.x + 0.5f - 1.9f, bounds.yMin + house.y - 0.1f, 3.8f, 1.6f));
                MinimapBlocks.Add((new Rect(bounds.xMin + house.x + 0.5f - 2f, bounds.yMin + house.y, 4f, 3f), i % 2 == 0 ? new Color(0.30f, 0.66f, 0.68f) : new Color(0.94f, 0.78f, 0.34f), false));
            }

            Sprite canoe = PixelArt.Save($"{TilesFolder}/Fleuve_Pirogue.png", AmazonLandmarkArt.Canoe(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            GameObject canoeObject = EnsureObject("Pirogue du village", mapRoot);
            canoeObject.transform.position = World(plan.Canoe.x + 0.5f, plan.Canoe.y + 0.5f);
            SetSprite(canoeObject, canoe, -9).spriteSortPoint = SpriteSortPoint.Center;

            // Fromager géant dans sa clairière : contreforts et tronc solides.
            Sprite kapok = PixelArt.Save("Assets/_Project/Art/Buildings/Fleuve_Fromager.png", AmazonLandmarkArt.Kapok(), VolumeCanvas.PixelsPerUnit, AmazonLandmarkArt.KapokPivot);
            GameObject kapokObject = EnsureObject("Fromager géant", mapRoot);
            kapokObject.transform.position = World(plan.Kapok.x + 0.5f, plan.Kapok.y);
            SetSprite(kapokObject, kapok, 10);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Kapok.x + 0.5f - 3f, bounds.yMin + plan.Kapok.y + 1f, 6f, 4f), new Color(0.16f, 0.36f, 0.18f), false));
            obstacles.Add(new Rect(bounds.xMin + plan.Kapok.x + 0.5f - 1.2f, bounds.yMin + plan.Kapok.y - 0.3f, 2.4f, 2.2f));
            obstacles.Add(new Rect(bounds.xMin + plan.Kapok.x + 0.5f - 3.2f, bounds.yMin + plan.Kapok.y - 0.4f, 6.4f, 0.8f));

            // Végétation (tuiles de la couche « Décor », triées comme le joueur).
            Tile[] jungleTrees = new Tile[3];
            for (int i = 0; i < 3; i++) jungleTrees[i] = SaveTile($"Fleuve_Arbre_{i}", AmazonTerrainArt.JungleTree(i, false, 2), AmazonTerrainArt.TreePivot, VolumeCanvas.PixelsPerUnit);
            Tile[] floodedTrees = { SaveTile("Fleuve_ArbreInonde_0", AmazonTerrainArt.JungleTree(0, true, 2), AmazonTerrainArt.TreePivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Fleuve_ArbreInonde_1", AmazonTerrainArt.JungleTree(2, true, 2), AmazonTerrainArt.TreePivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] acai = { SaveTile("Fleuve_Acai_0", AmazonTerrainArt.AcaiPalm(0, 2), AmazonTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Fleuve_Acai_1", AmazonTerrainArt.AcaiPalm(1, 2), AmazonTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit) };
            Tile banana = SaveTile("Fleuve_Bananier", AmazonTerrainArt.Banana(2), AmazonTerrainArt.BananaPivot, VolumeCanvas.PixelsPerUnit);
            Tile log = SaveTile("Fleuve_TroncCouche", AmazonTerrainArt.FallenLog(2), AmazonTerrainArt.LogPivot, VolumeCanvas.PixelsPerUnit);
            Tile[] heliconias = { SaveTile("Decor/Heliconia_0", AmazonTerrainArt.Heliconia(0, 2), new Vector2(0.5f, 1.5f / 24f), VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Heliconia_1", AmazonTerrainArt.Heliconia(1, 2), new Vector2(0.5f, 1.5f / 24f), VolumeCanvas.PixelsPerUnit) };
            Tile[] bigLeaves = { SaveTile("Decor/GrandesFeuilles_0", AmazonTerrainArt.GiantLeaves(0, 2), Vector2.one * 0.5f, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/GrandesFeuilles_1", AmazonTerrainArt.GiantLeaves(1, 2), Vector2.one * 0.5f, VolumeCanvas.PixelsPerUnit) };

            foreach ((Vector2Int cell, AmazonPlan.Plant kind, int variant) in plan.Plants)
            {
                switch (kind)
                {
                    case AmazonPlan.Plant.JungleTree:
                        decorMap.SetTile(Cell(cell.x, cell.y), jungleTrees[variant]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case AmazonPlan.Plant.Acai:
                        decorMap.SetTile(Cell(cell.x, cell.y), acai[variant]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case AmazonPlan.Plant.Heliconia: decorMap.SetTile(Cell(cell.x, cell.y), heliconias[variant]); break;
                    case AmazonPlan.Plant.Leaves: decorMap.SetTile(Cell(cell.x, cell.y), bigLeaves[variant]); break;
                    case AmazonPlan.Plant.Fern: decorMap.SetTile(Cell(cell.x, cell.y), tiles.Reeds[variant]); break;
                    case AmazonPlan.Plant.Lily: decorMap.SetTile(Cell(cell.x, cell.y), tiles.Lilies[variant]); break;
                }
            }

            // Forêt inondée : arbres debout dans l'eau (l'eau est déjà infranchissable).
            for (int i = 0; i < plan.FloodedTrees.Count; i++)
            {
                Vector2Int tree = plan.FloodedTrees[i];
                decorMap.SetTile(Cell(tree.x, tree.y), floodedTrees[i % 2]);
            }

            foreach (Vector2Int b in plan.Bananas)
            {
                decorMap.SetTile(Cell(b.x, b.y), banana);
                obstacles.Add(TownLayout.PalmFootprint(World(b.x + 0.5f, b.y + 0.5f)));
            }

            foreach (Vector2Int l in plan.Logs)
            {
                decorMap.SetTile(Cell(l.x, l.y), log);
                obstacles.Add(new Rect(bounds.xMin + l.x + 0.1f, bounds.yMin + l.y + 0.15f, 2.3f, 0.55f));
            }

            return dock;
        }

        /// <summary>La passerelle de l'igarapé (on y marche comme sur un ponton) ; posée par <see cref="BuildAmazon"/>.</summary>
        private static Rect AmazonBridgeArea;

        /// <summary>Tuiles de la baie : celles de l'île recolorées (mer profonde, sable gris, mousse), arbres et décor japonais.</summary>
        private static TileSet CreateJapanTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Baie_Eau_{i}", f => VolumeJapanArt.Water(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Baie_Sable_{i}", VolumeJapanArt.Sand(0), Vector2.one * 0.5f, VolumeJapanArt.Size);
                set.Grass[i] = SaveTile($"Baie_Mousse_{i}", VolumeJapanArt.Moss(0), Vector2.one * 0.5f, VolumeJapanArt.Size);
            }

            set.Palm = SaveTile("Sakura", JapanArt.Sakura(), JapanArt.TreePivot, TileArt.Size);
            set.Rocks = new[]
            {
                SaveTile("PinNoir", JapanArt.Pine(), JapanArt.TreePivot, TileArt.Size),
                SaveTile("Decor/Bambous", JapanArt.Bamboo(), new Vector2(0.5f, 2.5f / 40f), TileArt.Size),
            };
            // Lanterne de pierre : son nom contient « Lampadaire », elle s'allume la nuit (DayNightCycle).
            set.Reeds = new[] { SaveTile("Decor/Lampadaire_Toro", JapanArt.StoneLantern(), new Vector2(0.5f, 2f / 28f), TileArt.Size) };
            set.Lilies = new[] { SaveTile("Decor/Torii", JapanArt.Torii(), new Vector2(0.5f, 2f / 48f), TileArt.Size) };

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeJapanArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // l'eau peu profonde s'efface en transparence dans la mer
            };
            var sand = new TransitionArt.Style
            {
                Fill = VolumeJapanArt.Sand(0),
                InnerBand = 0.07f, InnerColor = new Color(0.40f, 0.40f, 0.40f), InnerBlend = 1f,      // sable mouillé
                OuterBand = 0.07f, OuterColor = new Color(0.90f, 0.94f, 0.96f), DitherOuter = false,  // écume
            };
            var moss = new TransitionArt.Style
            {
                Fill = VolumeJapanArt.Moss(0),
                InnerBand = 0.06f, InnerColor = JapanArt.Moss(new Color(0.24f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = JapanArt.Moss(new Color(0.40f, 0.68f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("BaieEau", shallow);
            set.SandEdges = SaveEdges("BaieSable", sand);
            set.GrassEdges = SaveEdges("BaieMousse", moss);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/BaieEau_15b", VolumeJapanArt.Shallow(1), Vector2.one * 0.5f, VolumeJapanArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/BaieSable_15b", VolumeJapanArt.Sand(1), Vector2.one * 0.5f, VolumeJapanArt.Size), // galets noirs
                SaveTile("Bords/BaieSable_15c", VolumeJapanArt.Sand(2), Vector2.one * 0.5f, VolumeJapanArt.Size), // algue séchée
            };
            set.GrassFull = new[]
            {
                set.GrassEdges[15],
                SaveTile("Bords/BaieMousse_15b", VolumeJapanArt.Moss(1), Vector2.one * 0.5f, VolumeJapanArt.Size), // pétales tombés
                SaveTile("Bords/BaieMousse_15c", VolumeJapanArt.Moss(2), Vector2.one * 0.5f, VolumeJapanArt.Size),
            };
            return set;
        }

        /// <summary>
        /// Dessine la baie d'après son plan (<see cref="BayPlan"/>) dans les couches de la carte, sans effacer le reste :
        /// mer, plage, mousse, allée de dalles et chemin côtier, falaise et cascade, mont Fuji, sanctuaire, torii (sur
        /// l'allée et dans l'eau), lanternes, pont rouge, maisons de pêcheurs et barque, onsen, rochers mariés, rochers de
        /// la côte, cerisiers, pins, érables, bambous et fleurs ; puis le ponton.
        /// </summary>
        private static DockInfo BuildJapan(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            BayPlan plan = BayPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = BaySettings.Seed;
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
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.9f ? 0 : hash < 0.96f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Chemin côtier de terre claire, puis allée et parvis de dalles (double grille, couche des pavés).
            var earth = new TransitionArt.Style
            {
                Fill = VolumeJapanArt.Earth(0),
                InnerBand = 0.06f, InnerColor = new Color(0.58f, 0.50f, 0.40f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = JapanArt.Moss(new Color(0.30f, 0.52f, 0.26f)), DitherOuter = true,
            };
            Tile[] earthEdges = SaveEdges("BaieChemin", earth);
            Tile[] earthFull = { earthEdges[15], SaveTile("Bords/BaieChemin_15b", VolumeJapanArt.Earth(1), Vector2.one * 0.5f, VolumeJapanArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Path[x, y], earthEdges, earthFull, seed + 5, false);
            var slabs = new TransitionArt.Style
            {
                Fill = VolumeJapanArt.Stone(0),
                InnerBand = 0.07f, InnerColor = new Color(0.44f, 0.44f, 0.44f), InnerBlend = 1f,
                OuterBand = 0.05f, OuterColor = JapanArt.Moss(new Color(0.30f, 0.52f, 0.26f)), DitherOuter = true,
            };
            Tile[] slabEdges = SaveEdges("BaieDalles", slabs);
            Tile[] slabFull = { slabEdges[15], SaveTile("Bords/BaieDalles_15b", VolumeJapanArt.Stone(1), Vector2.one * 0.5f, VolumeJapanArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Stone[x, y], slabEdges, slabFull, seed + 6, false);

            // Ponton au bout du petit chemin, vers le sud (BuildDock essaie d'abord 3 cases à droite du point donné).
            DockInfo dock = BuildDock(mapRoot, "Ponton - Baie japonaise", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.down);

            // Pont rouge sur le ruisseau : on y marche comme sur le ponton.
            if (plan.Bridge.width > 0)
            {
                Sprite bridge = PixelArt.Save($"{TilesFolder}/Baie_PontRouge.png", VolumeJapanArt.RedBridge(plan.Bridge.width, plan.Bridge.height), VolumeJapanArt.Size,
                    new Vector2(6f / (plan.Bridge.width * VolumeJapanArt.Size + 12), 8f / (plan.Bridge.height * VolumeJapanArt.Size + 16)));
                GameObject bridgeObject = EnsureObject("Pont rouge de la baie", mapRoot);
                bridgeObject.transform.position = World(plan.Bridge.xMin, plan.Bridge.yMin);
                SetSprite(bridgeObject, bridge, -9).spriteSortPoint = SpriteSortPoint.Center;
                JapanBridgeArea = new Rect(bounds.xMin + plan.Bridge.xMin - 0.2f, bounds.yMin + plan.Bridge.yMin, plan.Bridge.width + 0.4f, plan.Bridge.height);
            }

            // Grands repères en volume (32 px par case), triés comme le joueur.
            GameObject Landmark(string name, string file, Color[,] pixels, Vector2 pivot, float x, float y, int order = 10)
            {
                Sprite sprite = PixelArt.Save(file, pixels, VolumeCanvas.PixelsPerUnit, pivot);
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            const string buildings = "Assets/_Project/Art/Buildings";
            // Fuji dressé juste derrière le sanctuaire (qui cache son pied), au bord de la forêt de pins ; ses collines sont solides.
            Landmark("Mont Fuji", $"{TilesFolder}/Baie_Fuji.png", JapanLandmarkArt.Fuji(), JapanLandmarkArt.FujiPivot, plan.Fuji.x + 0.5f, plan.Fuji.y);
            Solid(plan.Fuji.x + 0.5f, plan.Fuji.y - 0.1f, 12.6f, 1.6f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Fuji.x + 0.5f - 6.5f, bounds.yMin + plan.Fuji.y, 13f, 4.8f), new Color(0.46f, 0.52f, 0.66f), true));
            Landmark("Sanctuaire de la baie", $"{buildings}/Baie_Sanctuaire.png", JapanLandmarkArt.Shrine(), JapanLandmarkArt.ShrinePivot, plan.Shrine.x + 0.5f, plan.Shrine.y);
            Solid(plan.Shrine.x + 0.5f, plan.Shrine.y + 0.2f, 4.8f, 2.6f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Shrine.x + 0.5f - 3f, bounds.yMin + plan.Shrine.y, 6f, 4f), new Color(0.86f, 0.24f, 0.16f), false));
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.GateTorii.x + 0.5f - 2.2f, bounds.yMin + plan.GateTorii.y, 4.4f, 0.7f), new Color(0.86f, 0.24f, 0.16f), false));
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.SeaTorii.x + 0.5f - 2.2f, bounds.yMin + plan.SeaTorii.y, 4.4f, 0.7f), new Color(0.86f, 0.24f, 0.16f), false));
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Onsen.x + 0.5f - 2.5f, bounds.yMin + plan.Onsen.y, 5f, 3f), new Color(0.62f, 0.86f, 0.86f), false));
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Boat.x + 0.5f - 1.5f, bounds.yMin + plan.Boat.y + 0.1f, 3f, 0.8f), new Color(0.56f, 0.42f, 0.28f), false));
            foreach (Vector2Int house in plan.Houses)
            {
                MinimapBlocks.Add((new Rect(bounds.xMin + house.x + 0.5f - 2f, bounds.yMin + house.y, 4f, 3f), new Color(0.40f, 0.44f, 0.50f), false));
            }
            Solid(plan.Shrine.x + 0.5f - 2.75f, plan.Shrine.y - 0.1f, 0.6f, 0.5f);   // chiens-lions
            Solid(plan.Shrine.x + 0.5f + 2.75f, plan.Shrine.y - 0.1f, 0.6f, 0.5f);
            Landmark("Torii de l'allée", $"{TilesFolder}/Baie_Torii.png", JapanLandmarkArt.Torii(false), JapanLandmarkArt.ToriiPivot, plan.GateTorii.x + 0.5f, plan.GateTorii.y);
            Solid(plan.GateTorii.x + 0.5f - 1.31f, plan.GateTorii.y - 0.05f, 0.6f, 0.4f);   // piliers
            Solid(plan.GateTorii.x + 0.5f + 1.31f, plan.GateTorii.y - 0.05f, 0.6f, 0.4f);
            Landmark("Torii dans l'eau", $"{TilesFolder}/Baie_ToriiEau.png", JapanLandmarkArt.Torii(true), JapanLandmarkArt.ToriiPivot, plan.SeaTorii.x + 0.5f, plan.SeaTorii.y);
            for (int i = 0; i < plan.Houses.Count; i++)
            {
                Vector2Int house = plan.Houses[i];
                if (i == 0)
                {
                    // La première est la cabane de Chiyo, la vieille ama : on y entre (posée avec les maisons d'habitants,
                    // une fois le joueur créé). Porte coulissante à 24 px à droite du milieu de la façade.
                    Transform old = mapRoot.Find("Maison de pêcheur 1");
                    if (old != null) Object.DestroyImmediate(old.gameObject);
                    ChiyoDoor = World(house.x + 0.5f + ChiyoDoorShift, house.y);
                    continue;
                }

                Landmark($"Maison de pêcheur {i + 1}", $"{buildings}/Baie_Maison_{i % 2}.png", JapanLandmarkArt.House(i % 2), JapanLandmarkArt.HousePivot, house.x + 0.5f, house.y);
                Solid(house.x + 0.5f, house.y - 0.1f, 3.5f, 1.9f);
            }

            Landmark("Onsen", $"{buildings}/Baie_Onsen.png", JapanLandmarkArt.Onsen(), JapanLandmarkArt.OnsenPivot, plan.Onsen.x + 0.5f, plan.Onsen.y);
            Solid(plan.Onsen.x + 0.5f, plan.Onsen.y - 0.1f, 5.2f, 2.6f);
            GameObject boat = Landmark("Barque de pêcheur", $"{TilesFolder}/Baie_Barque.png", JapanLandmarkArt.Boat(), Vector2.one * 0.5f, plan.Boat.x + 0.5f, plan.Boat.y + 0.5f);
            boat.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            Solid(plan.Boat.x + 0.5f, plan.Boat.y + 0.15f, 3.2f, 0.7f);
            Landmark("Rochers mariés", $"{TilesFolder}/Baie_RochersMaries.png", JapanLandmarkArt.WeddedRocks(), new Vector2(0.5f, 0.1f), plan.WeddedRocks.x + 0.5f, plan.WeddedRocks.y);

            // Lanternes de pierre (le nom contient « Lampadaire » : elles s'allument la nuit), rochers, fleurs, arbres.
            // Décor et arbres de JapanTerrainArt rendus à 32 px par case (échelle 2).
            const int ppu = VolumeCanvas.PixelsPerUnit;
            Tile lantern = SaveTile("Decor/Lampadaire_ToroPierre", JapanTerrainArt.StoneLantern(2), JapanTerrainArt.LanternPivot, ppu);
            foreach (Vector2Int l in plan.Lanterns)
            {
                decorMap.SetTile(Cell(l.x, l.y), lantern);
                Solid(l.x + 0.5f, l.y + 0.1f, 0.7f, 0.4f);
            }

            Tile[] rocks = { SaveTile("Decor/Baie_Rocher_0", JapanTerrainArt.CoastRock(0, 2), Vector2.one * 0.5f, ppu),
                SaveTile("Decor/Baie_Rocher_1", JapanTerrainArt.CoastRock(1, 2), Vector2.one * 0.5f, ppu) };
            foreach (Vector2Int r in plan.Rocks)
            {
                decorMap.SetTile(Cell(r.x, r.y), rocks[(r.x + r.y) % 2]);
                if (terrain[r.x, r.y] != TerrainType.Water) Solid(r.x + 0.5f, r.y + 0.15f, 0.8f, 0.5f);
            }

            Tile[] flowers = { SaveTile("Decor/Iris", JapanTerrainArt.Flowers(0, 2), Vector2.one * 0.5f, ppu),
                SaveTile("Decor/Camelias", JapanTerrainArt.Flowers(1, 2), Vector2.one * 0.5f, ppu) };
            foreach (Vector2Int f in plan.Flowers) decorMap.SetTile(Cell(f.x, f.y), flowers[(f.x + f.y) % 2]);

            Tile sakura = SaveTile("Baie_Cerisier", JapanTerrainArt.Sakura(2), JapanTerrainArt.TreePivot, ppu);
            Tile maple = SaveTile("Baie_Erable", JapanTerrainArt.Maple(2), JapanTerrainArt.TreePivot, ppu);
            Tile[] pines = { SaveTile("Baie_PinNoir_0", JapanTerrainArt.BlackPine(0, 2), JapanTerrainArt.TreePivot, ppu),
                SaveTile("Baie_PinNoir_1", JapanTerrainArt.BlackPine(1, 2), JapanTerrainArt.TreePivot, ppu) };
            Tile[] bamboo = { SaveTile("Baie_Bambous_0", JapanTerrainArt.Bamboo(0, 2), JapanTerrainArt.BambooPivot, ppu),
                SaveTile("Baie_Bambous_1", JapanTerrainArt.Bamboo(1, 2), JapanTerrainArt.BambooPivot, ppu) };
            foreach ((Vector2Int cell, BayPlan.Plant kind) in plan.Trees)
            {
                Tile tile = kind == BayPlan.Plant.Sakura ? sakura : kind == BayPlan.Plant.Maple ? maple
                    : kind == BayPlan.Plant.Pine ? pines[(cell.x + cell.y) % 2] : bamboo[cell.x % 2];
                decorMap.SetTile(Cell(cell.x, cell.y), tile);
                obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
            }

            return dock;
        }

        /// <summary>Le pont rouge de la baie (on y marche comme sur un ponton) ; posé par <see cref="BuildJapan"/>.</summary>
        private static Rect JapanBridgeArea;

        /// <summary>Tuiles du récif : celles de l'île recolorées (mer de corail, sable blanc, brousse), eucalyptus, pandanus, palétuvier (en volume) et coraux.</summary>
        private static TileSet CreateReefTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Recif_Eau_{i}", f => VolumeReefArt.Water(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Recif_Sable_{i}", VolumeReefArt.Sand(0), Vector2.one * 0.5f, VolumeReefArt.Size);
                set.Grass[i] = SaveTile($"Recif_Brousse_{i}", VolumeReefArt.Bush(i), Vector2.one * 0.5f, VolumeReefArt.Size);
            }

            set.Palm = SaveTile("Eucalyptus", ReefTerrainArt.Eucalyptus(0), ReefTerrainArt.EucalyptusPivot, VolumeCanvas.PixelsPerUnit);
            set.Rocks = new[]
            {
                SaveTile("Pandanus", ReefTerrainArt.Pandanus(0), ReefTerrainArt.PandanusPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Paletuvier", ReefTerrainArt.Mangrove(0), ReefTerrainArt.MangrovePivot, VolumeCanvas.PixelsPerUnit),
            };
            set.Lilies = new[]
            {
                SaveTile("Decor/Recif_Corail_0", VolumeReefArt.Coral(0), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Recif_Corail_1", VolumeReefArt.Coral(1), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Recif_Corail_2", VolumeReefArt.Coral(2), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Recif_Corail_3", VolumeReefArt.Coral(3), Vector2.one * 0.5f, VolumeReefArt.Size),
            };

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeReefArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // l'eau claire du récif s'efface en transparence dans la mer
            };
            var sand = new TransitionArt.Style
            {
                Fill = VolumeReefArt.Sand(0),
                InnerBand = 0.07f, InnerColor = new Color(0.80f, 0.80f, 0.76f), InnerBlend = 1f,     // sable mouillé
                OuterBand = 0.07f, OuterColor = new Color(0.94f, 0.98f, 1.00f), DitherOuter = false, // écume
            };
            var bush = new TransitionArt.Style
            {
                Fill = VolumeReefArt.Bush(0),
                InnerBand = 0.06f, InnerColor = ReefArt.Bush(new Color(0.24f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = ReefArt.Bush(new Color(0.40f, 0.68f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("RecifEau", shallow);
            set.SandEdges = SaveEdges("RecifSable", sand);
            set.GrassEdges = SaveEdges("RecifBrousse", bush);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/RecifEau_15b", VolumeReefArt.Shallow(1), Vector2.one * 0.5f, VolumeReefArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/RecifSable_15b", VolumeReefArt.Sand(1), Vector2.one * 0.5f, VolumeReefArt.Size), // coquillage
                SaveTile("Bords/RecifSable_15c", VolumeReefArt.Sand(2), Vector2.one * 0.5f, VolumeReefArt.Size), // étoile de mer
            };
            set.GrassFull = new[] { set.GrassEdges[15], set.GrassEdges[15], set.GrassEdges[15] };
            return set;
        }

        /// <summary>
        /// Dessine la côte de la Grande Barrière d'après son plan (<see cref="ReefPlan"/>) : mer de Corail, récif et îlot,
        /// plage de sable blanc, estuaire aux tourbillons de sable, crique de mangrove et sa passerelle, brousse
        /// d'eucalyptus et de termitières, forêt tropicale, cap de granit, piste de terre rouge, maison Queenslander, tour
        /// des sauveteurs, barque en alu, plateforme de plongée ; puis le ponton.
        /// </summary>
        private static DockInfo BuildReef(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            ReefPlan plan = ReefPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = ReefSettings.Seed;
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
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.9f ? 0 : hash < 0.96f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            // Eau claire près des côtes, dans l'estuaire, la crique et sur le platier du récif.
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance || plan.Lagoon[x, y], tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Piste de terre rouge (double grille, couche des pavés).
            var redEarth = new TransitionArt.Style
            {
                Fill = VolumeReefArt.Track(0),
                InnerBand = 0.06f, InnerColor = new Color(0.56f, 0.26f, 0.14f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = ReefArt.Bush(new Color(0.40f, 0.68f, 0.34f)), DitherOuter = true,
            };
            Tile[] trackEdges = SaveEdges("RecifPiste", redEarth);
            Tile[] trackFull = { trackEdges[15], SaveTile("Bords/RecifPiste_15b", VolumeReefArt.Track(1), Vector2.one * 0.5f, VolumeReefArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Track[x, y], trackEdges, trackFull, seed + 5, false);

            // Ponton au bout de la piste, vers le sud (BuildDock essaie d'abord 3 cases à droite du point donné).
            DockInfo dock = BuildDock(mapRoot, "Ponton - Grande Barrière", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.down);

            // Passerelle de planches sur la crique de mangrove : on y marche comme sur le ponton.
            RectInt b = plan.Bridge;
            Sprite boardwalk = PixelArt.Save($"{TilesFolder}/Recif_Passerelle.png", VolumeReefArt.Boardwalk(b.width, b.height), VolumeReefArt.Size, new Vector2(0f, 12f / (b.height * VolumeReefArt.Size + 12)));
            GameObject bridgeObject = EnsureObject("Passerelle de la mangrove", mapRoot);
            bridgeObject.transform.position = World(b.xMin, b.yMin);
            SetSprite(bridgeObject, boardwalk, -9).spriteSortPoint = SpriteSortPoint.Center;
            ReefBridgeArea = new Rect(bounds.xMin + b.xMin - 0.2f, bounds.yMin + b.yMin, b.width + 0.4f, b.height);
            MinimapBlocks.Add((new Rect(bounds.xMin + b.xMin, bounds.yMin + b.yMin, b.width, b.height), new Color(0.62f, 0.44f, 0.28f), false));

            // Grands repères en volume (32 px par case), triés comme le joueur.
            GameObject Landmark(string name, string file, Color[,] pixels, Vector2 pivot, float x, float y, int order = 10)
            {
                Sprite sprite = PixelArt.Save(file, pixels, VolumeCanvas.PixelsPerUnit, pivot);
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            const string buildings = "Assets/_Project/Art/Buildings";
            Landmark("Maison Queenslander", $"{buildings}/Recif_Maison.png", ReefLandmarkArt.House(), ReefLandmarkArt.HousePivot, plan.House.x + 0.5f, plan.House.y);
            Solid(plan.House.x + 0.5f - 0.25f, plan.House.y - 0.1f, 6f, 1.6f);         // pilotis et escalier
            Solid(plan.House.x + 0.5f + 3.2f, plan.House.y - 0.1f, 1.2f, 1.4f);        // citerne
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.House.x + 0.5f - 3.3f, bounds.yMin + plan.House.y, 6.6f, 4f), new Color(0.66f, 0.22f, 0.18f), false));
            Landmark("Tour des sauveteurs", $"{buildings}/Recif_TourSauveteurs.png", ReefLandmarkArt.Tower(), ReefLandmarkArt.TowerPivot, plan.Tower.x + 0.5f, plan.Tower.y);
            Solid(plan.Tower.x + 0.5f, plan.Tower.y - 0.1f, 2.4f, 0.8f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Tower.x + 0.5f - 1.2f, bounds.yMin + plan.Tower.y, 2.4f, 2f), new Color(0.98f, 0.80f, 0.18f), false));
            Landmark("Barque en alu", $"{TilesFolder}/Recif_Barque.png", ReefLandmarkArt.Tinnie(), ReefLandmarkArt.TinniePivot, plan.Tinnie.x + 0.5f, plan.Tinnie.y);
            Solid(plan.Tinnie.x + 0.5f, plan.Tinnie.y - 0.1f, 3f, 0.9f);
            GameObject pontoon = Landmark("Plateforme de plongée", $"{TilesFolder}/Recif_Plateforme.png", ReefLandmarkArt.Pontoon(), Vector2.one * 0.5f, plan.Pontoon.x + 0.5f, plan.Pontoon.y + 0.5f, -8);
            pontoon.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Pontoon.x + 0.5f - 4f, bounds.yMin + plan.Pontoon.y, 8f, 1.6f), new Color(0.82f, 0.82f, 0.80f), false));

            Tile sign = SaveTile("Decor/Recif_PanneauCrocodiles", ReefTerrainArt.CrocSign(), ReefTerrainArt.SignPivot, VolumeCanvas.PixelsPerUnit);
            decorMap.SetTile(Cell(plan.Sign.x, plan.Sign.y), sign);
            Solid(plan.Sign.x + 0.5f, plan.Sign.y + 0.1f, 0.4f, 0.3f);

            // Coraux sur le platier, vus à travers l'eau (jamais près du ponton).
            var dockCell = new Vector2(dock.Area.center.x - bounds.xMin, dock.Area.center.y - bounds.yMin);
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    float hash = IslandGenerator.CellHash(x, y, seed + 7);
                    bool clear = Mathf.Abs(x - dockCell.x) <= 4 && Mathf.Abs(y - dockCell.y) <= 5;
                    if (plan.Reef[x, y] && !clear && hash < 0.2f) decorMap.SetTile(Cell(x, y), tiles.Lilies[Mathf.FloorToInt(hash / 0.2f * 4f) % 4]);
                }
            }

            // Granit rose du cap.
            Tile[] rocks = { SaveTile("Decor/Recif_Granit_0", ReefTerrainArt.Rock(0), ReefTerrainArt.RockPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Recif_Granit_1", ReefTerrainArt.Rock(1), ReefTerrainArt.RockPivot, VolumeCanvas.PixelsPerUnit) };
            foreach (Vector2Int r in plan.Rocks)
            {
                decorMap.SetTile(Cell(r.x, r.y), rocks[(r.x + r.y) % 2]);
                if (terrain[r.x, r.y] != TerrainType.Water) Solid(r.x + 0.5f, r.y + 0.15f, 1.1f, 0.5f);
            }

            // Végétation : tout est solide sauf les acacias.
            Tile[] eucalyptus = { tiles.Palm, SaveTile("Recif_Eucalyptus_1", ReefTerrainArt.Eucalyptus(1), ReefTerrainArt.EucalyptusPivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] pandanus = { tiles.Rocks[0], SaveTile("Recif_Pandanus_1", ReefTerrainArt.Pandanus(1), ReefTerrainArt.PandanusPivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] mangroves = { tiles.Rocks[1], SaveTile("Recif_Paletuvier_1", ReefTerrainArt.Mangrove(1), ReefTerrainArt.MangrovePivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] palms = { SaveTile("Recif_Cocotier_0", AtollTerrainArt.Palm(-1, 0), AtollTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Recif_Cocotier_1", AtollTerrainArt.Palm(1, 1), AtollTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] rainTrees = { SaveTile("Recif_ArbreForet_0", ReefTerrainArt.RainTree(0), ReefTerrainArt.RainTreePivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Recif_ArbreForet_1", ReefTerrainArt.RainTree(1), ReefTerrainArt.RainTreePivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] ferns = { SaveTile("Recif_Fougere_0", ReefTerrainArt.TreeFern(0), ReefTerrainArt.TreeFernPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Recif_Fougere_1", ReefTerrainArt.TreeFern(1), ReefTerrainArt.TreeFernPivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] termites = { SaveTile("Recif_Termitiere_0", ReefTerrainArt.Termite(0), ReefTerrainArt.TermitePivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Recif_Termitiere_1", ReefTerrainArt.Termite(1), ReefTerrainArt.TermitePivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] wattles = { SaveTile("Decor/Recif_Acacia_0", ReefTerrainArt.Wattle(0), ReefTerrainArt.WattlePivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Recif_Acacia_1", ReefTerrainArt.Wattle(1), ReefTerrainArt.WattlePivot, VolumeCanvas.PixelsPerUnit) };
            foreach ((Vector2Int cell, ReefPlan.Plant kind, int variant) in plan.Plants)
            {
                Tile tile = kind switch
                {
                    ReefPlan.Plant.Eucalyptus => eucalyptus[variant],
                    ReefPlan.Plant.Pandanus => pandanus[variant],
                    ReefPlan.Plant.Palm => palms[variant],
                    ReefPlan.Plant.Mangrove => mangroves[variant],
                    ReefPlan.Plant.RainTree => rainTrees[variant],
                    ReefPlan.Plant.TreeFern => ferns[variant],
                    ReefPlan.Plant.Termite => termites[variant],
                    _ => wattles[variant],
                };
                decorMap.SetTile(Cell(cell.x, cell.y), tile);
                if (kind == ReefPlan.Plant.Termite) Solid(cell.x + 0.5f, cell.y + 0.1f, 1.2f, 0.6f);
                else if (kind != ReefPlan.Plant.Wattle) obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
            }

            Tile[] flowers = { SaveTile("Decor/Recif_Immortelles", VolumeReefArt.Flowers(0), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Recif_PatteDeKangourou", VolumeReefArt.Flowers(1), Vector2.one * 0.5f, VolumeReefArt.Size) };
            foreach (Vector2Int f in plan.Flowers) decorMap.SetTile(Cell(f.x, f.y), flowers[(f.x + f.y) % 2]);
            Tile[] shells = { SaveTile("Decor/Recif_Coquillages", VolumeReefArt.Shells(0), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Recif_CorailBlanchi", VolumeReefArt.Shells(1), Vector2.one * 0.5f, VolumeReefArt.Size) };
            foreach (Vector2Int s in plan.Shells) decorMap.SetTile(Cell(s.x, s.y), shells[(s.x + s.y) % 2]);

            return dock;
        }

        /// <summary>La passerelle de la mangrove (on y marche comme sur un ponton) ; posée par <see cref="BuildReef"/>.</summary>
        private static Rect ReefBridgeArea;

        /// <summary>La vie du récif : tortues sous l'eau, kangourous sur la plage, papillons Ulysse, pélicans.</summary>
        private static void BuildReefLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] Volume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Recif_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie du récif", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null) life = go.AddComponent<AmbientLife>();

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 4;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("TortueDeMer", 2, VolumeReefLifeArt.SeaTurtle), 4, 0.4f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17; // sous l'eau
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 1;
            SetSwimmer(walkers.GetArrayElementAtIndex(0), Volume("Kangourou", 2, VolumeReefLifeArt.Kangaroo), 3, 0.6f);
            SetSprites(so.FindProperty("_dragonfly"), Volume("Ulysse", 2, VolumeAmazonLifeArt.Morpho)); // papillon Ulysse, bleu comme le morpho
            so.FindProperty("_dragonflies").intValue = 2;
            SetSprites(so.FindProperty("_jumpingFish"), Frames("PoissonSaute", 3, LakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Volume("Pelican", 2, VolumeReefLifeArt.Pelican));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Recif_Pelican_Ombre.png", VolumeReefLifeArt.PelicanShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 4;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- Atoll des Maldives ----------

        /// <summary>Tuiles de l'atoll : celles de l'île recolorées (océan, lagon, sable de corail, végétation) ; coraux du récif.</summary>
        private static TileSet CreateAtollTiles(TileSet island, TileSet reef)
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Atoll_Eau_{i}", f => VolumeAtollArt.Ocean(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Atoll_Sable_{i}", VolumeAtollArt.Sand(0), Vector2.one * 0.5f, VolumeAtollArt.Size);
                set.Grass[i] = SaveTile($"Atoll_Herbe_{i}", VolumeAtollArt.Green(i), Vector2.one * 0.5f, VolumeAtollArt.Size);
            }

            set.Palm = island.Palm;
            // Coraux en volume, les mêmes dessins que le récif (fichiers à part).
            set.Lilies = new[]
            {
                SaveTile("Decor/Corail_0", VolumeReefArt.Coral(0), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Corail_1", VolumeReefArt.Coral(1), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Corail_2", VolumeReefArt.Coral(2), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Corail_3", VolumeReefArt.Coral(3), Vector2.one * 0.5f, VolumeReefArt.Size),
            };

            var lagoon = new TransitionArt.Style
            {
                Fill = VolumeAtollArt.Lagoon(0),
                Fade = 0.48f, InnerFade = 0.15f, // le lagon s'efface en transparence dans l'océan
            };
            var sand = new TransitionArt.Style
            {
                Fill = VolumeAtollArt.Sand(0),
                InnerBand = 0.07f, InnerColor = new Color(0.84f, 0.84f, 0.80f), InnerBlend = 1f,      // sable mouillé
                OuterBand = 0.07f, OuterColor = new Color(0.96f, 0.99f, 1.00f), DitherOuter = false,  // écume
            };
            var green = new TransitionArt.Style
            {
                Fill = VolumeAtollArt.Green(0),
                InnerBand = 0.06f, InnerColor = AtollArt.Green(new Color(0.22f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = AtollArt.Green(new Color(0.40f, 0.70f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("AtollLagon", lagoon);
            set.SandEdges = SaveEdges("AtollSable", sand);
            set.GrassEdges = SaveEdges("AtollHerbe", green);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/AtollLagon_15b", VolumeAtollArt.Lagoon(1), Vector2.one * 0.5f, VolumeAtollArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/AtollSable_15b", VolumeAtollArt.Sand(1), Vector2.one * 0.5f, VolumeAtollArt.Size), // coquillage
                SaveTile("Bords/AtollSable_15c", VolumeAtollArt.Sand(2), Vector2.one * 0.5f, VolumeAtollArt.Size), // étoile de mer
            };
            set.GrassFull = new[] { set.GrassEdges[15], set.GrassEdges[15], set.GrassEdges[15] };
            return set;
        }

        /// <summary>
        /// Dessine l'atoll d'après son plan (<see cref="AtollPlan"/>) : océan profond, lagon et platier turquoise (coraux à
        /// travers l'eau), îles de sable blanc et cocoteraie, chemin de sable corallien, passerelle sur pilotis en T et ses
        /// villas sur l'eau, maisons en pierre de corail, bar de plage, torches, dhoni, banc de sable ; puis le
        /// ponton des voyages.
        /// </summary>
        private static DockInfo BuildAtoll(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            AtollPlan plan = AtollPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = AtollSettings.Seed;
            Vector3Int Cell(int x, int y) => new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
            Vector3 World(float x, float y) => new Vector3(bounds.xMin + x, bounds.yMin + y, 0f);

            var waterTiles = new TileBase[width * height];
            var landTiles = new TileBase[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = x + y * width;
                    float hash = IslandGenerator.CellHash(x, y, seed);
                    waterTiles[index] = tiles.Deep[hash < 0.5f ? 0 : 1];
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.9f ? 0 : hash < 0.96f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            // Tout le lagon est clair, comme le platier ; l'océan profond n'entre que par les passes.
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance || plan.Lagoon[x, y], tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Chemin de sable corallien à travers la cocoteraie (double grille, couche des pavés).
            var coralSand = new TransitionArt.Style
            {
                Fill = VolumeAtollArt.Path(0),
                InnerBand = 0.06f, InnerColor = new Color(0.84f, 0.80f, 0.70f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = AtollArt.Green(new Color(0.40f, 0.66f, 0.32f)), DitherOuter = true,
            };
            Tile[] pathEdges = SaveEdges("AtollChemin", coralSand);
            Tile[] pathFull = { pathEdges[15], SaveTile("Bords/AtollChemin_15b", VolumeAtollArt.Path(1), Vector2.one * 0.5f, VolumeAtollArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Path[x, y], pathEdges, pathFull, seed + 5, false);

            // Ponton des voyages au bout du chemin, vers le sud (BuildDock essaie d'abord 3 cases à droite du point donné).
            DockInfo dock = BuildDock(mapRoot, "Ponton - Atoll des Maldives", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.down);

            // Passerelle sur pilotis : on y marche (et on y pêche) comme sur le ponton.
            AtollJetty.Clear();
            void Boardwalk(string name, string file, RectInt r)
            {
                Sprite sprite = PixelArt.Save($"{TilesFolder}/{file}.png", VolumeReefArt.Boardwalk(r.width, r.height), VolumeReefArt.Size, new Vector2(0f, 12f / (r.height * VolumeReefArt.Size + 12)));
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(r.xMin, r.yMin);
                SetSprite(go, sprite, -9).spriteSortPoint = SpriteSortPoint.Center;
                AtollJetty.Add(new Rect(bounds.xMin + r.xMin, bounds.yMin + r.yMin, r.width, r.height));
                MinimapBlocks.Add((new Rect(bounds.xMin + r.xMin, bounds.yMin + r.yMin, r.width, r.height), new Color(0.62f, 0.44f, 0.28f), false));
            }

            Boardwalk("Passerelle de l'atoll", "Atoll_Passerelle", plan.JettyStem);
            Boardwalk("Passerelle des villas", "Atoll_PasserelleVillas", plan.JettyArm);

            // Grands repères en volume (32 px par case), triés comme le joueur.
            GameObject Landmark(string name, string file, Color[,] pixels, Vector2 pivot, float x, float y, int order = 10)
            {
                Sprite sprite = PixelArt.Save(file, pixels, VolumeCanvas.PixelsPerUnit, pivot);
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            const string buildings = "Assets/_Project/Art/Buildings";
            for (int i = 0; i < plan.Villas.Count; i++)
            {
                Vector2Int villa = plan.Villas[i];
                Landmark($"Villa sur l'eau {i + 1}", $"{buildings}/Atoll_Villa_{i % 2}.png", AtollLandmarkArt.Villa(i % 2), AtollLandmarkArt.VillaPivot, villa.x + 0.5f, villa.y);
                MinimapBlocks.Add((new Rect(bounds.xMin + villa.x + 0.5f - 2.5f, bounds.yMin + villa.y, 5f, 4f), new Color(0.84f, 0.70f, 0.44f), false));
            }

            for (int i = 0; i < plan.Houses.Count; i++)
            {
                Vector2Int house = plan.Houses[i];
                Landmark($"Maison en corail {i + 1}", $"{buildings}/Atoll_Maison_{i % 2}.png", AtollLandmarkArt.House(i % 2), AtollLandmarkArt.HousePivot, house.x + 0.5f, house.y);
                obstacles.Add(new Rect(bounds.xMin + house.x + 0.5f - 2f, bounds.yMin + house.y - 0.1f, 4f, 2.4f));
                obstacles.Add(new Rect(bounds.xMin + house.x + 0.5f - 2.5f, bounds.yMin + house.y + 0.1f, 5f, 0.7f));   // murets et joali
                MinimapBlocks.Add((new Rect(bounds.xMin + house.x + 0.5f - 2.1f, bounds.yMin + house.y, 4.2f, 3f), i % 2 == 0 ? new Color(0.70f, 0.60f, 0.44f) : new Color(0.78f, 0.24f, 0.18f), false));
            }

            Landmark("Bar de plage", $"{buildings}/Atoll_Bar.png", AtollLandmarkArt.Bar(), AtollLandmarkArt.BarPivot, plan.Bar.x + 0.5f, plan.Bar.y);
            obstacles.Add(new Rect(bounds.xMin + plan.Bar.x + 0.5f - 2.4f, bounds.yMin + plan.Bar.y - 0.1f, 4.8f, 1.6f));
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Bar.x + 0.5f - 2.5f, bounds.yMin + plan.Bar.y, 5f, 2.5f), new Color(0.80f, 0.66f, 0.40f), false));

            GameObject dhoni = Landmark("Dhoni", $"{TilesFolder}/Atoll_Dhoni.png", AtollLandmarkArt.Dhoni(), Vector2.one * 0.5f, plan.Dhoni.x + 0.5f, plan.Dhoni.y + 0.5f, -8);
            dhoni.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Dhoni.x + 0.5f - 2f, bounds.yMin + plan.Dhoni.y + 0.1f, 4f, 0.8f), new Color(0.62f, 0.42f, 0.26f), false));

            // Torches de bambou (le nom contient « Lampadaire » : elles s'allument la nuit).
            Tile torch = SaveTile("Decor/Lampadaire_TorcheAtoll", VolumeAtollArt.Torch(), VolumeAtollArt.TorchPivot, VolumeCanvas.PixelsPerUnit);
            foreach (Vector2Int t in plan.Torches)
            {
                decorMap.SetTile(Cell(t.x, t.y), torch);
                obstacles.Add(new Rect(bounds.xMin + t.x + 0.3f, bounds.yMin + t.y + 0.3f, 0.4f, 0.3f));
            }

            // Coraux sur le platier et les pâtés du lagon, vus à travers l'eau (jamais sous la passerelle ni près du ponton).
            var dockCell = new Vector2(dock.Area.center.x - bounds.xMin, dock.Area.center.y - bounds.yMin);
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    float hash = IslandGenerator.CellHash(x, y, seed + 7);
                    var here = new Vector2Int(x, y);
                    bool clear = plan.JettyStem.Contains(here) || plan.JettyArm.Contains(here) || (Mathf.Abs(x - dockCell.x) <= 4 && Mathf.Abs(y - dockCell.y) <= 5);
                    if (plan.Reef[x, y] && !clear && hash < 0.2f) decorMap.SetTile(Cell(x, y), tiles.Lilies[Mathf.FloorToInt(hash / 0.2f * 4f) % 4]);
                }
            }

            // Végétation : cocotiers droits et penchés, frangipaniers (solides), buissons de veloutier, fleurs, coquillages.
            Tile[] palms = { SaveTile("Atoll_Cocotier_0", AtollTerrainArt.Palm(0, 0), AtollTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Atoll_Cocotier_1", AtollTerrainArt.Palm(0, 1), AtollTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit) };
            Tile[] leaning = { SaveTile("Atoll_CocotierPenche_0", AtollTerrainArt.Palm(-1, 0), AtollTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Atoll_CocotierPenche_1", AtollTerrainArt.Palm(1, 1), AtollTerrainArt.PalmPivot, VolumeCanvas.PixelsPerUnit) };
            Tile frangipani = SaveTile("Atoll_Frangipanier", AtollTerrainArt.Frangipani(), AtollTerrainArt.FrangipaniPivot, VolumeCanvas.PixelsPerUnit);
            Tile[] bushes = { SaveTile("Decor/Atoll_Veloutier_0", AtollTerrainArt.Bush(0), AtollTerrainArt.BushPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Atoll_Veloutier_1", AtollTerrainArt.Bush(1), AtollTerrainArt.BushPivot, VolumeCanvas.PixelsPerUnit) };
            foreach ((Vector2Int cell, AtollPlan.Plant kind, int variant) in plan.Plants)
            {
                switch (kind)
                {
                    case AtollPlan.Plant.Palm: decorMap.SetTile(Cell(cell.x, cell.y), palms[variant]); break;
                    case AtollPlan.Plant.LeaningPalm: decorMap.SetTile(Cell(cell.x, cell.y), leaning[variant]); break;
                    case AtollPlan.Plant.Frangipani: decorMap.SetTile(Cell(cell.x, cell.y), frangipani); break;
                    case AtollPlan.Plant.Bush: decorMap.SetTile(Cell(cell.x, cell.y), bushes[variant]); break;
                }

                if (kind != AtollPlan.Plant.Bush) obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
            }

            Tile[] flowers = { SaveTile("Decor/Hibiscus", VolumeAtollArt.Flowers(0), Vector2.one * 0.5f, VolumeAtollArt.Size),
                SaveTile("Decor/Ipomee", VolumeAtollArt.Flowers(1), Vector2.one * 0.5f, VolumeAtollArt.Size) };
            foreach (Vector2Int f in plan.Flowers) decorMap.SetTile(Cell(f.x, f.y), flowers[(f.x + f.y) % 2]);
            Tile[] shells = { SaveTile("Decor/Atoll_Coquillages", VolumeReefArt.Shells(0), Vector2.one * 0.5f, VolumeReefArt.Size),
                SaveTile("Decor/Atoll_CorailBlanchi", VolumeReefArt.Shells(1), Vector2.one * 0.5f, VolumeReefArt.Size) };
            foreach (Vector2Int s in plan.Shells) decorMap.SetTile(Cell(s.x, s.y), shells[(s.x + s.y) % 2]);

            return dock;
        }

        /// <summary>Planches de la passerelle des villas (on y marche comme sur un ponton) ; posées par <see cref="BuildAtoll"/>.</summary>
        private static readonly List<Rect> AtollJetty = new List<Rect>();

        // ---------- Côte des Squelettes ----------

        /// <summary>Tuiles de la Côte des Squelettes : celles de l'île recolorées (Atlantique froid, sable pâle, graviers du désert).</summary>
        private static TileSet CreateSkeletonTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Squelettes_Eau_{i}", f => VolumeSkeletonArt.Ocean(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Squelettes_Sable_{i}", VolumeSkeletonArt.Sand(0), Vector2.one * 0.5f, VolumeSkeletonArt.Size);
                set.Grass[i] = SaveTile($"Squelettes_Graviers_{i}", VolumeSkeletonArt.Gravel(i == 2 ? 1 : 0), Vector2.one * 0.5f, VolumeSkeletonArt.Size);
            }

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeSkeletonArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // l'eau laiteuse s'efface en transparence dans l'océan
            };
            var sand = new TransitionArt.Style
            {
                Fill = VolumeSkeletonArt.Sand(0),
                InnerBand = 0.07f, InnerColor = new Color(0.58f, 0.56f, 0.50f), InnerBlend = 1f,      // sable mouillé
                OuterBand = 0.07f, OuterColor = new Color(0.84f, 0.88f, 0.86f), DitherOuter = false,  // écume grise
            };
            var gravel = new TransitionArt.Style
            {
                Fill = VolumeSkeletonArt.Gravel(0),
                InnerBand = 0.06f, InnerColor = SkeletonArt.Gravel(new Color(0.22f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = SkeletonArt.Gravel(new Color(0.40f, 0.70f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("SquelettesEau", shallow);
            set.SandEdges = SaveEdges("SquelettesSable", sand);
            set.GrassEdges = SaveEdges("SquelettesGraviers", gravel);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/SquelettesEau_15b", VolumeSkeletonArt.Shallow(1), Vector2.one * 0.5f, VolumeSkeletonArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/SquelettesSable_15b", VolumeSkeletonArt.Sand(1), Vector2.one * 0.5f, VolumeSkeletonArt.Size),
                SaveTile("Bords/SquelettesSable_15c", VolumeSkeletonArt.Sand(2), Vector2.one * 0.5f, VolumeSkeletonArt.Size),
            };
            set.GrassFull = new[] { set.GrassEdges[15], set.GrassEdges[15], set.GrassEdges[15] };
            return set;
        }

        /// <summary>
        /// Dessine la Côte des Squelettes d'après son plan (<see cref="SkeletonPlan"/>) : Atlantique froid, plage pâle, plaine
        /// de graviers, lagune salée, lit de rivière à sec, piste de 4x4, dunes, cargo échoué, chalutier dans les vagues,
        /// squelette de baleine, cabane du prospecteur, fûts et ancre, rochers du cap, arbres morts, welwitschias, os ; puis le
        /// ponton.
        /// </summary>
        private static DockInfo BuildSkeleton(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            SkeletonPlan plan = SkeletonPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = SkeletonSettings.Seed;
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
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.9f ? 0 : hash < 0.96f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Lit de rivière à sec puis piste de 4x4 (double grille, couche des pavés).
            var riverbed = new TransitionArt.Style
            {
                Fill = VolumeSkeletonArt.Riverbed(0),
                InnerBand = 0.06f, InnerColor = new Color(0.56f, 0.54f, 0.50f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = SkeletonArt.Gravel(new Color(0.40f, 0.66f, 0.32f)), DitherOuter = true,
            };
            Tile[] bedEdges = SaveEdges("SquelettesLitSec", riverbed);
            Tile[] bedFull = { bedEdges[15], SaveTile("Bords/SquelettesLitSec_15b", VolumeSkeletonArt.Riverbed(1), Vector2.one * 0.5f, VolumeSkeletonArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Riverbed[x, y], bedEdges, bedFull, seed + 5, false);
            var track = new TransitionArt.Style
            {
                Fill = VolumeSkeletonArt.Track(0),
                InnerBand = 0.06f, InnerColor = new Color(0.40f, 0.36f, 0.30f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = SkeletonArt.Gravel(new Color(0.40f, 0.66f, 0.32f)), DitherOuter = true,
            };
            Tile[] trackEdges = SaveEdges("SquelettesPiste", track);
            Tile[] trackFull = { trackEdges[15], SaveTile("Bords/SquelettesPiste_15b", VolumeSkeletonArt.Track(1), Vector2.one * 0.5f, VolumeSkeletonArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Track[x, y], trackEdges, trackFull, seed + 6, false);

            // Ponton au bout de la piste, vers le sud (BuildDock essaie d'abord 3 cases à droite du point donné).
            DockInfo dock = BuildDock(mapRoot, "Ponton - Côte des Squelettes", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.down);

            // Grands repères en volume (32 px par case), triés comme le joueur.
            GameObject Landmark(string name, string file, Color[,] pixels, Vector2 pivot, float x, float y, int order = 10)
            {
                Sprite sprite = PixelArt.Save(file, pixels, VolumeCanvas.PixelsPerUnit, pivot);
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            Color rust = new Color(0.56f, 0.28f, 0.16f);
            Landmark("Cargo échoué", $"{TilesFolder}/Squelettes_Cargo.png", SkeletonLandmarkArt.Wreck(), SkeletonLandmarkArt.WreckPivot, plan.Wreck.x + 0.5f, plan.Wreck.y);
            Solid(plan.Wreck.x + 0.5f, plan.Wreck.y - 0.1f, 9.4f, 2.6f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Wreck.x + 0.5f - 4.8f, bounds.yMin + plan.Wreck.y, 9.6f, 3f), rust, false));
            GameObject trawler = Landmark("Chalutier échoué", $"{TilesFolder}/Squelettes_Chalutier.png", SkeletonLandmarkArt.Trawler(), Vector2.one * 0.5f, plan.Trawler.x + 0.5f, plan.Trawler.y + 0.5f, -8);
            trawler.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Trawler.x + 0.5f - 2.5f, bounds.yMin + plan.Trawler.y, 5f, 1.4f), rust, false));
            Landmark("Squelette de baleine", $"{TilesFolder}/Squelettes_Baleine.png", SkeletonLandmarkArt.Whale(), SkeletonLandmarkArt.WhalePivot, plan.Whale.x + 0.5f, plan.Whale.y);
            Solid(plan.Whale.x + 0.5f - 2f, plan.Whale.y - 0.1f, 2.6f, 1f);    // crâne
            Solid(plan.Whale.x + 0.5f + 1f, plan.Whale.y + 0.1f, 4.4f, 0.6f);  // colonne
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Whale.x + 0.5f - 3.4f, bounds.yMin + plan.Whale.y, 6.8f, 1f), new Color(0.90f, 0.88f, 0.80f), false));
            Landmark("Cabane du prospecteur", $"{TilesFolder}/Squelettes_Cabane.png", SkeletonLandmarkArt.Shack(), SkeletonLandmarkArt.ShackPivot, plan.Shack.x + 0.5f, plan.Shack.y);
            Solid(plan.Shack.x + 0.5f - 0.3f, plan.Shack.y - 0.1f, 3.8f, 2.1f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Shack.x + 0.5f - 2f, bounds.yMin + plan.Shack.y, 4f, 2.5f), new Color(0.50f, 0.40f, 0.34f), false));
            for (int i = 0; i < plan.Dunes.Count; i++)
            {
                Vector2Int d = plan.Dunes[i];
                Landmark($"Dune {i + 1}", $"{TilesFolder}/Squelettes_Dune_{i % 2}.png", SkeletonLandmarkArt.Dune(i % 2), SkeletonLandmarkArt.DunePivot, d.x + 0.5f, d.y);
                Solid(d.x + 0.5f, d.y - 0.1f, 9.6f, 2.2f);
                MinimapBlocks.Add((new Rect(bounds.xMin + d.x + 0.5f - 5.2f, bounds.yMin + d.y, 10.4f, 4.4f), new Color(0.84f, 0.52f, 0.32f), true));
            }

            // Fûts rouillés et ancre (le 4e débris), rochers noirs du cap.
            Tile drum = SaveTile("Decor/Squelettes_Fut", SkeletonTerrainArt.Drum(), SkeletonTerrainArt.DrumPivot, VolumeCanvas.PixelsPerUnit);
            Tile anchor = SaveTile("Decor/Squelettes_Ancre", SkeletonTerrainArt.Anchor(), SkeletonTerrainArt.AnchorPivot, VolumeCanvas.PixelsPerUnit);
            for (int i = 0; i < plan.Debris.Count; i++)
            {
                Vector2Int d = plan.Debris[i];
                bool isAnchor = i == 3;
                decorMap.SetTile(Cell(d.x, d.y), isAnchor ? anchor : drum);
                Solid(d.x + 0.5f, d.y + 0.15f, isAnchor ? 1.8f : 0.8f, 0.5f);
            }

            Tile[] rocks = { SaveTile("Decor/Squelettes_Rocher_0", SkeletonTerrainArt.Rock(0), SkeletonTerrainArt.RockPivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Squelettes_Rocher_1", SkeletonTerrainArt.Rock(1), SkeletonTerrainArt.RockPivot, VolumeCanvas.PixelsPerUnit) };
            foreach (Vector2Int r in plan.Rocks)
            {
                decorMap.SetTile(Cell(r.x, r.y), rocks[(r.x + r.y) % 2]);
                if (terrain[r.x, r.y] != TerrainType.Water) Solid(r.x + 0.5f, r.y + 0.15f, 1f, 0.5f);
            }

            // Végétation du désert, os blanchis.
            Tile[] deadTrees = { SaveTile("Squelettes_ArbreMort_0", SkeletonTerrainArt.DeadTree(0), SkeletonTerrainArt.TreePivot, VolumeCanvas.PixelsPerUnit),
                SaveTile("Squelettes_ArbreMort_1", SkeletonTerrainArt.DeadTree(1), SkeletonTerrainArt.TreePivot, VolumeCanvas.PixelsPerUnit) };
            Tile welwitschia = SaveTile("Decor/Welwitschia", SkeletonTerrainArt.Welwitschia(), SkeletonTerrainArt.WelwitschiaPivot, VolumeCanvas.PixelsPerUnit);
            Tile[] tufts = { SaveTile("Decor/Squelettes_Touffe_0", VolumeSkeletonArt.Tuft(0), Vector2.one * 0.5f, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Squelettes_Touffe_1", VolumeSkeletonArt.Tuft(1), Vector2.one * 0.5f, VolumeCanvas.PixelsPerUnit) };
            foreach ((Vector2Int cell, SkeletonPlan.Plant kind, int variant) in plan.Plants)
            {
                switch (kind)
                {
                    case SkeletonPlan.Plant.DeadTree:
                        decorMap.SetTile(Cell(cell.x, cell.y), deadTrees[variant]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case SkeletonPlan.Plant.Welwitschia: decorMap.SetTile(Cell(cell.x, cell.y), welwitschia); break;
                    case SkeletonPlan.Plant.Tuft: decorMap.SetTile(Cell(cell.x, cell.y), tufts[variant]); break;
                }
            }

            Tile[] bones = { SaveTile("Decor/Squelettes_Crane", VolumeSkeletonArt.Bones(0), Vector2.one * 0.5f, VolumeCanvas.PixelsPerUnit),
                SaveTile("Decor/Squelettes_Os", VolumeSkeletonArt.Bones(1), Vector2.one * 0.5f, VolumeCanvas.PixelsPerUnit) };
            foreach (Vector2Int b in plan.Bones) decorMap.SetTile(Cell(b.x, b.y), bones[(b.x + b.y) % 2]);

            return dock;
        }

        /// <summary>La vie de la Côte des Squelettes : otaries sur la plage et sous l'eau, vautours, pas de papillons.</summary>
        private static void BuildSkeletonLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] SkeletonVolume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Squelettes_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie de la Côte des Squelettes", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null) life = go.AddComponent<AmbientLife>();

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 6;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), SkeletonVolume("OtarieSousLEau", 2, VolumeSkeletonLifeArt.SealSwimming), 4, 0.6f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17; // sous l'eau
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 1;
            SetSwimmer(walkers.GetArrayElementAtIndex(0), SkeletonVolume("Otarie", 2, VolumeSkeletonLifeArt.Seal), 6, 0.25f);
            SetSprites(so.FindProperty("_dragonfly"), new Sprite[0]);
            so.FindProperty("_dragonflies").intValue = 0;
            SetSprites(so.FindProperty("_jumpingFish"), Frames("PoissonSaute", 3, LakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), SkeletonVolume("Vautour", 2, VolumeSkeletonLifeArt.Vulture));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Squelettes_Vautour_Ombre.png", VolumeSkeletonLifeArt.VultureShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 6;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>La vie de l'atoll : raies et tortues sous l'eau du lagon, bernard-l'ermite, papillons, poissons volants, frégate.</summary>
        private static void BuildAtollLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            // Dessins en volume, partagés avec l'île (Mahana_*) et le récif (Recif_*) : mêmes fichiers, redessinés à l'identique.
            Sprite[] Volume(string file, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/{file}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie de l'atoll", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null) life = go.AddComponent<AmbientLife>();

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 5;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 2;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("Mahana_Raie", 2, VolumeIslandLifeArt.Ray), 4, 0.45f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17; // sous l'eau
            SetSwimmer(swimmers.GetArrayElementAtIndex(1), Volume("Recif_TortueDeMer", 2, VolumeReefLifeArt.SeaTurtle), 3, 0.4f);
            swimmers.GetArrayElementAtIndex(1).FindPropertyRelative("Order").intValue = -17;
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 1;
            SetSwimmer(walkers.GetArrayElementAtIndex(0), Volume("Mahana_BernardLermite", 2, VolumeIslandLifeArt.HermitCrab), 4, 0.3f);
            SetSprites(so.FindProperty("_dragonfly"), Volume("Mahana_Papillon", 2, VolumeIslandLifeArt.Butterfly));
            so.FindProperty("_dragonflies").intValue = 3;
            SetSprites(so.FindProperty("_jumpingFish"), Volume("Mahana_PoissonVolant", 3, VolumeIslandLifeArt.FlyingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Volume("Mahana_Fregate", 2, VolumeIslandLifeArt.Frigatebird));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Mahana_Fregate_Ombre.png", VolumeIslandLifeArt.FrigatebirdShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 3;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>La vie de la baie : canards mandarins, pétales de cerisier, poissons qui sautent, grues dans le ciel.</summary>
        private static void BuildJapanLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] Volume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Baie_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie de la baie", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null)
            {
                life = go.AddComponent<AmbientLife>();
            }

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 3;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("CanardMandarin", 2, VolumeJapanLifeArt.MandarinDuck), 5, 0.5f);
            so.FindProperty("_walkers").arraySize = 0;
            SetSprites(so.FindProperty("_dragonfly"), Volume("PetaleSakura", 2, VolumeJapanLifeArt.Petal));
            so.FindProperty("_dragonflies").intValue = 5;
            SetSprites(so.FindProperty("_jumpingFish"), Frames("PoissonSaute", 3, LakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Volume("Grue", 2, VolumeJapanLifeArt.Crane));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Baie_Grue_Ombre.png", VolumeJapanLifeArt.CraneShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 5;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>La faune du fleuve : dauphins roses, caïmans, morphos, poissons qui sautent, aras et nuages.</summary>
        private static void BuildAmazonLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] Volume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Fleuve_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie du fleuve", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null)
            {
                life = go.AddComponent<AmbientLife>();
            }

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 2;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 2;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("DauphinRose", 2, VolumeAmazonLifeArt.RiverDolphin), 3, 0.7f);
            SetSwimmer(swimmers.GetArrayElementAtIndex(1), Volume("Caiman", 2, VolumeAmazonLifeArt.Caiman), 4, 0.25f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -16;
            swimmers.GetArrayElementAtIndex(1).FindPropertyRelative("Order").intValue = -16;
            so.FindProperty("_walkers").arraySize = 0;
            SetSprites(so.FindProperty("_dragonfly"), Volume("Morpho", 2, VolumeAmazonLifeArt.Morpho));
            so.FindProperty("_dragonflies").intValue = 3;
            SetSprites(so.FindProperty("_jumpingFish"), Frames("PoissonSaute", 3, LakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Volume("Ara", 2, VolumeAmazonLifeArt.Macaw));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Fleuve_Ara_Ombre.png", VolumeAmazonLifeArt.MacawShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 4;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- Fjords de Norvège ----------

        /// <summary>Passerelle de bois au fond du fjord (praticable au-dessus de l'eau), en coordonnées du monde.</summary>
        private static Rect FjordBridgeArea;

        /// <summary>Tuiles des fjords : celles de l'île recolorées (eau sombre du fjord, galets gris, toundra éteinte).</summary>
        private static TileSet CreateFjordTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"Fjord_Eau_{i}", f => VolumeFjordArt.Deep(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Fjord_Galets_{i}", VolumeFjordArt.Pebbles(0), Vector2.one * 0.5f, VolumeFjordArt.Size);
                set.Grass[i] = SaveTile($"Fjord_Toundra_{i}", VolumeFjordArt.Tundra(i), Vector2.one * 0.5f, VolumeFjordArt.Size);
            }

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeFjordArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // l'eau peu profonde s'efface en transparence dans le fjord
            };
            var pebbles = new TransitionArt.Style
            {
                Fill = VolumeFjordArt.Pebbles(0),
                InnerBand = 0.07f, InnerColor = new Color(0.40f, 0.42f, 0.42f), InnerBlend = 1f,     // galets mouillés
                OuterBand = 0.07f, OuterColor = new Color(0.86f, 0.90f, 0.92f), DitherOuter = false, // écume
            };
            var tundra = new TransitionArt.Style
            {
                Fill = VolumeFjordArt.Tundra(0),
                InnerBand = 0.06f, InnerColor = FjordArt.Tundra(new Color(0.22f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = FjordArt.Tundra(new Color(0.40f, 0.70f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("FjordEau", shallow);
            set.SandEdges = SaveEdges("FjordGalets", pebbles);
            set.GrassEdges = SaveEdges("FjordToundra", tundra);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/FjordEau_15b", VolumeFjordArt.Shallow(1), Vector2.one * 0.5f, VolumeFjordArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/FjordGalets_15b", VolumeFjordArt.Pebbles(1), Vector2.one * 0.5f, VolumeFjordArt.Size), // algue échouée
                SaveTile("Bords/FjordGalets_15c", VolumeFjordArt.Pebbles(2), Vector2.one * 0.5f, VolumeFjordArt.Size), // coquille de moule
            };
            set.GrassFull = new[] { set.GrassEdges[15], set.GrassEdges[15], set.GrassEdges[15] };
            return set;
        }

        /// <summary>
        /// Dessine les fjords de Norvège d'après leur plan (<see cref="FjordPlan"/>) : fjord sombre, anse du village, rives de
        /// galets, toundra, chemin de gravier, falaises enneigées et cascade animée au fond, rorbuer sur pilotis, église,
        /// séchoir à morue, grenier au toit d'herbe, passerelle praticable, barques, forêt de sapins et de bouleaux, blocs de
        /// granit, bruyère, plaques de neige ; puis le ponton.
        /// </summary>
        private static DockInfo BuildFjord(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            FjordPlan plan = FjordPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = FjordSettings.Seed;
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
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.9f ? 0 : hash < 0.96f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Chemin de gravier du village (double grille, couche des pavés).
            var path = new TransitionArt.Style
            {
                Fill = VolumeFjordArt.Path(0),
                InnerBand = 0.06f, InnerColor = new Color(0.42f, 0.40f, 0.36f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = FjordArt.Tundra(new Color(0.40f, 0.66f, 0.32f)), DitherOuter = true,
            };
            Tile[] pathEdges = SaveEdges("FjordChemin", path);
            Tile[] pathFull = { pathEdges[15], SaveTile("Bords/FjordChemin_15b", VolumeFjordArt.Path(1), Vector2.one * 0.5f, VolumeFjordArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Path[x, y], pathEdges, pathFull, seed + 6, false);

            // Ponton dans l'anse, vers le sud (BuildDock essaie d'abord 3 cases à droite du point donné).
            DockInfo dock = BuildDock(mapRoot, "Ponton - Fjords de Norvège", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.down);

            GameObject Landmark(string name, string file, Color[,] pixels, Vector2 pivot, float x, float y, int order = 10)
            {
                Sprite sprite = PixelArt.Save(file, pixels, ppu, pivot);
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            // Falaises enneigées tout le long du nord, et la cascade qui tombe au fond du fjord, devant elles.
            Color[][,] cliffArt = { FjordLandmarkArt.Cliff(0), FjordLandmarkArt.Cliff(1) };
            for (int i = 0; i < plan.Cliffs.Count; i++)
            {
                Vector2Int c = plan.Cliffs[i];
                Landmark($"Falaise {i + 1}", $"{TilesFolder}/Fjord_Falaise_{i % 2}.png", cliffArt[i % 2], FjordLandmarkArt.CliffPivot, c.x + 0.5f, c.y);
                Solid(c.x + 0.5f, c.y - 0.1f, 8f, 7f);
                MinimapBlocks.Add((new Rect(bounds.xMin + c.x + 0.5f - 4f, bounds.yMin + c.y, 8f, height - c.y), new Color(0.56f, 0.58f, 0.62f), true));
            }

            var fallFrames = new Sprite[FjordLandmarkArt.FallFrames];
            for (int f = 0; f < fallFrames.Length; f++)
            {
                fallFrames[f] = PixelArt.Save($"{TilesFolder}/Fjord_Cascade_f{f}.png", FjordLandmarkArt.Waterfall(f), ppu, FjordLandmarkArt.FallPivot);
            }

            string fallPath = $"{TilesFolder}/Fjord_Cascade.asset";
            var fall = AssetDatabase.LoadAssetAtPath<AnimatedWaterTile>(fallPath);
            if (fall == null)
            {
                fall = ScriptableObject.CreateInstance<AnimatedWaterTile>();
                AssetDatabase.CreateAsset(fall, fallPath);
            }

            fall.Setup(fallFrames, 8f);
            fall.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(fall);
            decorMap.SetTile(Cell(plan.Waterfall.x, plan.Waterfall.y), fall);

            // Le village : rorbuer sur pilotis, église, séchoir à morue ; le grenier sur la rive ouest.
            Color red = new Color(0.62f, 0.16f, 0.12f);
            Sprite rorbu = PixelArt.Save($"{TilesFolder}/Fjord_Rorbu.png", FjordLandmarkArt.Rorbu(), ppu, FjordLandmarkArt.RorbuPivot);
            for (int i = 0; i < plan.Rorbuer.Count; i++)
            {
                Vector2Int r = plan.Rorbuer[i];
                GameObject go = EnsureObject($"Rorbu {i + 1}", mapRoot);
                go.transform.position = World(r.x + 0.5f, r.y + 0.2f);
                SetSprite(go, rorbu, 10);
                Solid(r.x + 0.5f, r.y + 0.2f, 3.6f, 1.6f);
                MinimapBlocks.Add((new Rect(bounds.xMin + r.x + 0.5f - 1.8f, bounds.yMin + r.y + 0.2f, 3.6f, 3f), red, false));
            }

            Landmark("Église en bois", $"{TilesFolder}/Fjord_Eglise.png", FjordLandmarkArt.Church(), FjordLandmarkArt.ChurchPivot, plan.Church.x + 0.5f, plan.Church.y);
            Solid(plan.Church.x + 0.5f, plan.Church.y - 0.1f, 4.2f, 2.4f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Church.x + 0.5f - 2.2f, bounds.yMin + plan.Church.y, 4.4f, 3.4f), new Color(0.92f, 0.90f, 0.84f), false));
            Landmark("Séchoir à morue", $"{TilesFolder}/Fjord_Sechoir.png", FjordLandmarkArt.Rack(), FjordLandmarkArt.RackPivot, plan.Rack.x + 0.5f, plan.Rack.y);
            Solid(plan.Rack.x + 0.5f, plan.Rack.y - 0.1f, 5.8f, 0.6f);
            Landmark("Grenier au toit d'herbe", $"{TilesFolder}/Fjord_Grenier.png", FjordLandmarkArt.Storehouse(), FjordLandmarkArt.StorehousePivot, plan.Storehouse.x + 0.5f, plan.Storehouse.y);
            Solid(plan.Storehouse.x + 0.5f, plan.Storehouse.y - 0.1f, 3f, 1.8f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Storehouse.x + 0.5f - 1.6f, bounds.yMin + plan.Storehouse.y, 3.2f, 2.6f), new Color(0.40f, 0.28f, 0.18f), false));

            // La passerelle de bois au fond du fjord, praticable.
            int bridgeCells = plan.BridgeEast - plan.BridgeWest + 1;
            GameObject bridge = Landmark("Passerelle du fjord", $"{TilesFolder}/Fjord_Passerelle.png", FjordLandmarkArt.Bridge(bridgeCells), new Vector2(0.5f, 0.5f),
                plan.BridgeWest + bridgeCells * 0.5f, FjordPlan.BridgeRow + 1f, -9);
            bridge.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            FjordBridgeArea = new Rect(bounds.xMin + plan.BridgeWest, bounds.yMin + FjordPlan.BridgeRow, bridgeCells, 2f);
            MinimapBlocks.Add((FjordBridgeArea, new Color(0.50f, 0.36f, 0.22f), false));

            // Barques dans le fjord et dans l'anse.
            Sprite boat = PixelArt.Save($"{TilesFolder}/Fjord_Barque.png", FjordLandmarkArt.Boat(), ppu, FjordLandmarkArt.BoatPivot);
            for (int i = 0; i < plan.Boats.Count; i++)
            {
                GameObject go = EnsureObject($"Barque du fjord {i + 1}", mapRoot);
                go.transform.position = World(plan.Boats[i].x + 0.5f, plan.Boats[i].y + 0.5f);
                SetSprite(go, boat, -8).spriteSortPoint = SpriteSortPoint.Center;
            }

            // Forêt, bouleaux, blocs de granit, bruyère, plaques de neige.
            Tile[] pines = { SaveTile("Fjord_Sapin_0", FjordTerrainArt.Pine(0), FjordTerrainArt.PinePivot, ppu),
                SaveTile("Fjord_Sapin_1", FjordTerrainArt.Pine(1), FjordTerrainArt.PinePivot, ppu),
                SaveTile("Fjord_Sapin_2", FjordTerrainArt.Pine(2), FjordTerrainArt.PinePivot, ppu) };
            Tile[] birches = { SaveTile("Fjord_Bouleau_0", FjordTerrainArt.Birch(0), FjordTerrainArt.BirchPivot, ppu),
                SaveTile("Fjord_Bouleau_1", FjordTerrainArt.Birch(1), FjordTerrainArt.BirchPivot, ppu) };
            Tile[] boulders = { SaveTile("Decor/Fjord_Bloc_0", FjordTerrainArt.Boulder(0), FjordTerrainArt.BoulderPivot, ppu),
                SaveTile("Decor/Fjord_Bloc_1", FjordTerrainArt.Boulder(1), FjordTerrainArt.BoulderPivot, ppu) };
            Tile[] heather = { SaveTile("Decor/Fjord_Bruyere_0", FjordTerrainArt.Heather(0), FjordTerrainArt.HeatherPivot, ppu),
                SaveTile("Decor/Fjord_Bruyere_1", FjordTerrainArt.Heather(1), FjordTerrainArt.HeatherPivot, ppu) };
            Sprite[] snow = { PixelArt.Save($"{TilesFolder}/Fjord_Neige_0.png", FjordTerrainArt.SnowPatch(0), ppu, Vector2.one * 0.5f),
                PixelArt.Save($"{TilesFolder}/Fjord_Neige_1.png", FjordTerrainArt.SnowPatch(1), ppu, Vector2.one * 0.5f) };
            int snowCount = 0;
            foreach ((Vector2Int cell, FjordPlan.Plant kind, int variant) in plan.Plants)
            {
                switch (kind)
                {
                    case FjordPlan.Plant.Pine:
                        decorMap.SetTile(Cell(cell.x, cell.y), pines[variant % 3]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case FjordPlan.Plant.Birch:
                        decorMap.SetTile(Cell(cell.x, cell.y), birches[variant % 2]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case FjordPlan.Plant.Boulder:
                        decorMap.SetTile(Cell(cell.x, cell.y), boulders[variant % 2]);
                        Solid(cell.x + 0.5f, cell.y + 0.1f, 1.4f, 0.6f);
                        break;
                    case FjordPlan.Plant.Heather:
                        decorMap.SetTile(Cell(cell.x, cell.y), heather[variant % 2]);
                        break;
                    case FjordPlan.Plant.Snow:
                        GameObject patch = EnsureObject($"Neige {++snowCount}", mapRoot);
                        patch.transform.position = World(cell.x + 0.5f, cell.y + 0.5f);
                        SetSprite(patch, snow[variant % 2], -9).spriteSortPoint = SpriteSortPoint.Center;
                        break;
                }
            }

            return dock;
        }

        /// <summary>La vie des fjords : phoques dans l'eau, macareux sur les galets, pygargue qui plane au-dessus du fjord.</summary>
        private static void BuildFjordLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            Sprite[] Volume(string name, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Fjord_{name}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie des fjords", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null) life = go.AddComponent<AmbientLife>();

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 7;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("Phoque", 2, VolumeFjordLifeArt.Seal), 3, 0.6f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17; // sous l'eau
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 1;
            SetSwimmer(walkers.GetArrayElementAtIndex(0), Volume("Macareux", 2, VolumeFjordLifeArt.Puffin), 8, 0.3f);
            SetSprites(so.FindProperty("_dragonfly"), new Sprite[0]);
            so.FindProperty("_dragonflies").intValue = 0;
            SetSprites(so.FindProperty("_jumpingFish"), Frames("PoissonSaute", 3, LakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Volume("Pygargue", 2, VolumeFjordLifeArt.Eagle));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Fjord_Pygargue_Ombre.png", VolumeFjordLifeArt.EagleShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 5;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- Baie d'Ha Long ----------

        /// <summary>Plate-forme du village flottant et sa passerelle (praticables au-dessus de l'eau), en coordonnées du monde.</summary>
        private static readonly List<Rect> HaLongWalkways = new List<Rect>();

        /// <summary>Tuiles de la baie d'Ha Long, en volume à 32 px : eau émeraude, eau jade du bord, sable doré, végétation profonde.</summary>
        private static TileSet CreateHaLongTiles()
        {
            var set = new TileSet { Deep = new Tile[2], Shallow = new Tile[2], Sand = new Tile[3], Grass = new Tile[3] };
            for (int i = 0; i < 2; i++)
            {
                int variant = i;
                set.Deep[i] = SaveAnimatedWater($"HaLong_Eau_{i}", f => VolumeHaLongArt.Bay(variant, f));
                set.Shallow[i] = set.Deep[i];
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"HaLong_Sable_{i}", VolumeHaLongArt.Sand(0), Vector2.one * 0.5f, VolumeHaLongArt.Size);
                set.Grass[i] = SaveTile($"HaLong_Herbe_{i}", VolumeHaLongArt.Green(0), Vector2.one * 0.5f, VolumeHaLongArt.Size);
            }

            var shallow = new TransitionArt.Style
            {
                Fill = VolumeHaLongArt.Shallow(0),
                Fade = 0.48f, InnerFade = 0.15f, // l'eau jade s'efface en transparence dans la baie
            };
            var sand = new TransitionArt.Style
            {
                Fill = VolumeHaLongArt.Sand(0),
                InnerBand = 0.07f, InnerColor = HaLongArt.Sand(new Color(0.78f, 0.66f, 0.46f)), InnerBlend = 1f,   // sable mouillé
                OuterBand = 0.07f, OuterColor = new Color(0.90f, 0.96f, 0.92f), DitherOuter = false,                // écume
            };
            var green = new TransitionArt.Style
            {
                Fill = VolumeHaLongArt.Green(0),
                InnerBand = 0.06f, InnerColor = HaLongArt.Green(new Color(0.22f, 0.50f, 0.24f)), InnerBlend = 1f,
                OuterBand = 0.06f, OuterColor = HaLongArt.Green(new Color(0.40f, 0.70f, 0.34f)), DitherOuter = true,
            };

            set.LagoonEdges = SaveEdges("HaLongEau", shallow);
            set.SandEdges = SaveEdges("HaLongSable", sand);
            set.GrassEdges = SaveEdges("HaLongHerbe", green);
            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/HaLongEau_15b", VolumeHaLongArt.Shallow(1), Vector2.one * 0.5f, VolumeHaLongArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/HaLongSable_15b", VolumeHaLongArt.Sand(1), Vector2.one * 0.5f, VolumeHaLongArt.Size),
                SaveTile("Bords/HaLongSable_15c", VolumeHaLongArt.Sand(2), Vector2.one * 0.5f, VolumeHaLongArt.Size),
            };
            set.GrassFull = new[] { set.GrassEdges[15], set.GrassEdges[15], set.GrassEdges[15] };
            return set;
        }

        /// <summary>
        /// Dessine la baie d'Ha Long d'après son plan (<see cref="HaLongPlan"/>) : eau émeraude, plage, végétation, chemin de
        /// terre, montagnes de calcaire et grotte au nord, pitons dans la baie, jonques, bateaux-paniers, village flottant
        /// (plate-forme et passerelle praticables, maisons sur radeaux, cages à poissons), temple et maisons du village,
        /// banians, arbres, bambous, bananiers, rochers, buissons, fleurs ; puis le ponton.
        /// </summary>
        private static DockInfo BuildHaLong(Transform mapRoot, BoundsInt bounds, TileSet tiles, Tilemap waterMap, Tilemap landMap,
            Tilemap lagoonLayer, Tilemap sandLayer, Tilemap grassLayer, Tilemap pavingLayer, Tilemap decorMap, List<Rect> obstacles)
        {
            HaLongPlan plan = HaLongPlan.Build();
            TerrainType[,] terrain = plan.Terrain;
            int[,] distance = IslandGenerator.DistanceToLand(terrain, ShallowDistance + 1);
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int seed = HaLongSettings.Seed;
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
                    if (terrain[x, y] == TerrainType.Sand) landTiles[index] = tiles.Sand[hash < 0.9f ? 0 : hash < 0.96f ? 1 : 2];
                    else if (terrain[x, y] == TerrainType.Grass) landTiles[index] = tiles.Grass[hash < 0.91f ? 0 : hash < 0.96f ? 1 : 2];
                }
            }

            waterMap.SetTilesBlock(bounds, waterTiles);
            landMap.SetTilesBlock(bounds, landTiles);
            FillDualLayer(lagoonLayer, bounds, width, height, (x, y) => distance[x, y] <= ShallowDistance, tiles.LagoonEdges, tiles.LagoonFull, seed + 2, false);
            FillDualLayer(sandLayer, bounds, width, height, (x, y) => terrain[x, y] != TerrainType.Water, tiles.SandEdges, tiles.SandFull, seed + 3, false);
            FillDualLayer(grassLayer, bounds, width, height, (x, y) => terrain[x, y] == TerrainType.Grass, tiles.GrassEdges, tiles.GrassFull, seed + 4, false);

            // Chemin de terre du village (double grille, couche des pavés).
            var path = new TransitionArt.Style
            {
                Fill = VolumeHaLongArt.Path(0),
                InnerBand = 0.06f, InnerColor = new Color(0.50f, 0.27f, 0.18f), InnerBlend = 0.7f,
                OuterBand = 0.06f, OuterColor = HaLongArt.Green(new Color(0.40f, 0.66f, 0.32f)), DitherOuter = true,
            };
            Tile[] pathEdges = SaveEdges("HaLongChemin", path);
            Tile[] pathFull = { pathEdges[15], SaveTile("Bords/HaLongChemin_15b", VolumeHaLongArt.Path(1), Vector2.one * 0.5f, VolumeHaLongArt.Size) };
            FillDualLayer(pavingLayer, bounds, width, height, (x, y) => plan.Path[x, y], pathEdges, pathFull, seed + 6, false);

            // Ponton des voyages sous le village, vers le sud (BuildDock essaie d'abord 3 cases à droite du point donné).
            DockInfo dock = BuildDock(mapRoot, "Ponton - Baie d'Ha Long", terrain, bounds, plan.DockFoot - new Vector2Int(3, 0), Vector2Int.down);

            GameObject Landmark(string name, Sprite sprite, float x, float y, int order = 10)
            {
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(x, y);
                SetSprite(go, sprite, order);
                return go;
            }

            // Montagnes de calcaire tout le long du nord ; l'une s'ouvre sur la grotte.
            Sprite[] ranges = { PixelArt.Save($"{TilesFolder}/HaLong_Montagne_0.png", HaLongLandmarkArt.KarstRange(0), ppu, HaLongLandmarkArt.KarstPivot),
                PixelArt.Save($"{TilesFolder}/HaLong_Montagne_1.png", HaLongLandmarkArt.KarstRange(1), ppu, HaLongLandmarkArt.KarstPivot) };
            Sprite caveSprite = PixelArt.Save($"{TilesFolder}/HaLong_Grotte.png", HaLongLandmarkArt.KarstRange(2, true), ppu, HaLongLandmarkArt.KarstPivot);
            Color limestone = new Color(0.62f, 0.62f, 0.56f);
            for (int i = 0; i < plan.Karsts.Count; i++)
            {
                Vector2Int c = plan.Karsts[i];
                if (i == plan.CaveIndex)
                {
                    // La grotte de Chiyo : on y entre (posée avec les maisons d'habitants, une fois le joueur créé) ;
                    // lanternes éteintes tant que le collier n'est pas complet.
                    Transform old = mapRoot.Find("Grotte");
                    if (old != null) Object.DestroyImmediate(old.gameObject);
                    CaveDoor = World(c.x + 0.5f, c.y);
                    CaveLit = caveSprite;
                    CaveDark = PixelArt.Save($"{TilesFolder}/HaLong_Grotte_Eteinte.png", HaLongLandmarkArt.KarstRange(2, true, false), ppu, HaLongLandmarkArt.KarstPivot);
                }
                else
                {
                    Landmark($"Montagne de calcaire {i + 1}", ranges[i % 2], c.x + 0.5f, c.y);
                    Solid(c.x + 0.5f, c.y - 0.1f, 8f, 7f);
                }

                MinimapBlocks.Add((new Rect(bounds.xMin + c.x + 0.5f - 4f, bounds.yMin + c.y, 8f, height - c.y), new Color(0.36f, 0.50f, 0.30f), true));
            }

            // Pitons calcaires dans la baie.
            Sprite[] pitons = new Sprite[3];
            for (int v = 0; v < 3; v++) pitons[v] = PixelArt.Save($"{TilesFolder}/HaLong_Piton_{v}.png", HaLongLandmarkArt.Piton(v), ppu, HaLongLandmarkArt.PitonPivot);
            for (int i = 0; i < plan.Pitons.Count; i++)
            {
                (Vector2Int c, int v) = plan.Pitons[i];
                Landmark($"Piton calcaire {i + 1}", pitons[v], c.x + 0.5f, c.y);
                Solid(c.x + 0.5f, c.y - 0.2f, 5f, 2f);
                MinimapBlocks.Add((new Rect(bounds.xMin + c.x + 0.5f - 2.5f, bounds.yMin + c.y, 5f, 3f), limestone, false));
            }

            // Jonques et bateaux-paniers.
            Sprite junk = PixelArt.Save($"{TilesFolder}/HaLong_Jonque.png", HaLongLandmarkArt.Junk(), ppu, HaLongLandmarkArt.JunkPivot);
            for (int i = 0; i < plan.Junks.Count; i++)
            {
                Landmark($"Jonque {i + 1}", junk, plan.Junks[i].x + 0.5f, plan.Junks[i].y + 0.5f);
                Solid(plan.Junks[i].x + 0.5f, plan.Junks[i].y + 0.3f, 6f, 1.2f);
            }

            Sprite basket = PixelArt.Save($"{TilesFolder}/HaLong_BateauPanier.png", HaLongLandmarkArt.BasketBoat(), ppu, Vector2.one * 0.5f);
            for (int i = 0; i < plan.BasketBoats.Count; i++)
            {
                Landmark($"Bateau-panier {i + 1}", basket, plan.BasketBoats[i].x + 0.5f, plan.BasketBoats[i].y + 0.5f, -8).GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            }

            // Le village flottant : plate-forme et passerelle où l'on marche (et pêche), maisons sur radeaux, cages.
            HaLongWalkways.Clear();
            void Boardwalk(string name, string file, RectInt r)
            {
                Sprite sprite = PixelArt.Save($"{TilesFolder}/{file}.png", VolumeReefArt.Boardwalk(r.width, r.height), VolumeReefArt.Size, new Vector2(0f, 12f / (r.height * VolumeReefArt.Size + 12)));
                GameObject go = EnsureObject(name, mapRoot);
                go.transform.position = World(r.xMin, r.yMin);
                SetSprite(go, sprite, -9).spriteSortPoint = SpriteSortPoint.Center;
                HaLongWalkways.Add(new Rect(bounds.xMin + r.xMin, bounds.yMin + r.yMin, r.width, r.height));
                MinimapBlocks.Add((new Rect(bounds.xMin + r.xMin, bounds.yMin + r.yMin, r.width, r.height), new Color(0.62f, 0.44f, 0.28f), false));
            }

            Boardwalk("Passerelle du village flottant", "HaLong_Passerelle", plan.Walkway);
            Boardwalk("Plate-forme du village flottant", "HaLong_PlateForme", plan.Platform);
            Sprite cage = PixelArt.Save($"{TilesFolder}/HaLong_Cage.png", HaLongLandmarkArt.Cage(), ppu, Vector2.one * 0.5f);
            for (int i = 0; i < plan.Cages.Count; i++)
            {
                Landmark($"Cage à poissons {i + 1}", cage, plan.Cages[i].x + 0.5f, plan.Cages[i].y + 0.5f, -9).GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
            }

            for (int i = 0; i < plan.FloatingHouses.Count; i++)
            {
                Vector2Int h = plan.FloatingHouses[i];
                Sprite sprite = PixelArt.Save($"{TilesFolder}/HaLong_MaisonFlottante_{i % 2}.png", HaLongLandmarkArt.FloatingHouse(i % 2), ppu, HaLongLandmarkArt.FloatingPivot);
                Landmark($"Maison flottante {i + 1}", sprite, h.x + 0.5f, h.y);
                Solid(h.x + 0.5f, h.y - 0.1f, 3.4f, 1.2f);
                MinimapBlocks.Add((new Rect(bounds.xMin + h.x + 0.5f - 1.7f, bounds.yMin + h.y, 3.4f, 2f), new Color(0.36f, 0.56f, 0.66f), false));
            }

            // Le temple et les maisons du village.
            Landmark("Temple du village", PixelArt.Save($"{TilesFolder}/HaLong_Temple.png", HaLongLandmarkArt.Temple(), ppu, HaLongLandmarkArt.TemplePivot), plan.Temple.x + 0.5f, plan.Temple.y);
            Solid(plan.Temple.x + 0.5f, plan.Temple.y - 0.1f, 6.4f, 2.2f);
            MinimapBlocks.Add((new Rect(bounds.xMin + plan.Temple.x + 0.5f - 3.3f, bounds.yMin + plan.Temple.y, 6.6f, 4f), new Color(0.62f, 0.14f, 0.10f), false));
            for (int i = 0; i < plan.Houses.Count; i++)
            {
                Vector2Int h = plan.Houses[i];
                Sprite sprite = PixelArt.Save($"{TilesFolder}/HaLong_Maison_{i % 2}.png", HaLongLandmarkArt.VillageHouse(i % 2), ppu, HaLongLandmarkArt.HousePivot);
                Landmark($"Maison du village {i + 1}", sprite, h.x + 0.5f, h.y);
                Solid(h.x + 0.5f, h.y - 0.1f, 4.4f, 2.2f);
                MinimapBlocks.Add((new Rect(bounds.xMin + h.x + 0.5f - 2.3f, bounds.yMin + h.y, 4.6f, 3.4f), new Color(0.56f, 0.24f, 0.16f), false));
            }

            // Végétation et rochers.
            Tile[] banyans = { SaveTile("HaLong_Banian_0", HaLongTerrainArt.Banyan(0), HaLongTerrainArt.BanyanPivot, ppu),
                SaveTile("HaLong_Banian_1", HaLongTerrainArt.Banyan(1), HaLongTerrainArt.BanyanPivot, ppu) };
            Tile[] trees = new Tile[3];
            for (int i = 0; i < 3; i++) trees[i] = SaveTile($"HaLong_Arbre_{i}", AmazonTerrainArt.JungleTree(i, false, 2), AmazonTerrainArt.TreePivot, ppu);
            Tile[] bamboo = { SaveTile("HaLong_Bambous_0", JapanTerrainArt.Bamboo(0, 2), JapanTerrainArt.BambooPivot, ppu),
                SaveTile("HaLong_Bambous_1", JapanTerrainArt.Bamboo(1, 2), JapanTerrainArt.BambooPivot, ppu) };
            Tile banana = SaveTile("HaLong_Bananier", AmazonTerrainArt.Banana(2), AmazonTerrainArt.BananaPivot, ppu);
            Tile[] rocks = { SaveTile("Decor/HaLong_Rocher_0", LakeArt.Tint(ReefTerrainArt.Rock(0), 0.05f, 0.2f, 1.15f), ReefTerrainArt.RockPivot, ppu),
                SaveTile("Decor/HaLong_Rocher_1", LakeArt.Tint(ReefTerrainArt.Rock(1), 0.05f, 0.2f, 1.15f), ReefTerrainArt.RockPivot, ppu) };
            Tile[] bushes = { SaveTile("Decor/HaLong_Buisson_0", AtollTerrainArt.Bush(0), AtollTerrainArt.BushPivot, ppu),
                SaveTile("Decor/HaLong_Buisson_1", AtollTerrainArt.Bush(1), AtollTerrainArt.BushPivot, ppu) };
            Tile[] flowers = { SaveTile("Decor/HaLong_Fleurs_0", VolumeHaLongArt.Flowers(0), Vector2.one * 0.5f, VolumeHaLongArt.Size),
                SaveTile("Decor/HaLong_Fleurs_1", VolumeHaLongArt.Flowers(1), Vector2.one * 0.5f, VolumeHaLongArt.Size) };
            foreach ((Vector2Int cell, HaLongPlan.Plant kind, int variant) in plan.Plants)
            {
                Vector3Int at = Cell(cell.x, cell.y);
                switch (kind)
                {
                    case HaLongPlan.Plant.Banyan:
                        decorMap.SetTile(at, banyans[variant % 2]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case HaLongPlan.Plant.Tree:
                        decorMap.SetTile(at, trees[variant % 3]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case HaLongPlan.Plant.Bamboo:
                        decorMap.SetTile(at, bamboo[variant % 2]);
                        obstacles.Add(TownLayout.PalmFootprint(World(cell.x + 0.5f, cell.y + 0.5f)));
                        break;
                    case HaLongPlan.Plant.Banana:
                        decorMap.SetTile(at, banana);
                        break;
                    case HaLongPlan.Plant.Rock:
                        decorMap.SetTile(at, rocks[variant % 2]);
                        Solid(cell.x + 0.5f, cell.y + 0.1f, 1.2f, 0.5f);
                        break;
                    case HaLongPlan.Plant.Bush:
                        decorMap.SetTile(at, bushes[variant % 2]);
                        break;
                    case HaLongPlan.Plant.Flowers:
                        decorMap.SetTile(at, flowers[variant % 2]);
                        break;
                }
            }

            return dock;
        }

        /// <summary>La vie de la baie : tortues de mer sous l'eau, bernard-l'ermite sur la plage, papillons, frégate qui plane.</summary>
        private static void BuildHaLongLife(Transform root, WorldMap map, Transform player, Rect dock)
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

            // Dessins en volume, partagés avec le récif (Recif_*), l'île (Mahana_*) et le lac (Lac_*) : mêmes fichiers, redessinés à l'identique.
            Sprite[] Volume(string file, int count, System.Func<int, Color[,]> draw)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/{file}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
                }

                return sprites;
            }

            GameObject go = EnsureObject("Vie de la baie d'Ha Long", root);
            var life = go.GetComponent<AmbientLife>();
            if (life == null) life = go.AddComponent<AmbientLife>();

            var so = new SerializedObject(life);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = 8;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_avoid").rectValue = new Rect(dock.xMin - 1.5f, dock.yMin - 1f, dock.width + 4f, dock.height + 2f);
            SerializedProperty swimmers = so.FindProperty("_swimmers");
            swimmers.arraySize = 1;
            SetSwimmer(swimmers.GetArrayElementAtIndex(0), Volume("Recif_TortueDeMer", 2, VolumeReefLifeArt.SeaTurtle), 3, 0.4f);
            swimmers.GetArrayElementAtIndex(0).FindPropertyRelative("Order").intValue = -17; // sous l'eau
            SerializedProperty walkers = so.FindProperty("_walkers");
            walkers.arraySize = 1;
            SetSwimmer(walkers.GetArrayElementAtIndex(0), Volume("Mahana_BernardLermite", 2, VolumeIslandLifeArt.HermitCrab), 5, 0.25f);
            SetSprites(so.FindProperty("_dragonfly"), Volume("Mahana_Papillon", 2, VolumeIslandLifeArt.Butterfly));
            so.FindProperty("_dragonflies").intValue = 2;
            SetSprites(so.FindProperty("_jumpingFish"), Volume("Lac_PoissonSaute", 3, VolumeLakeLifeArt.JumpingFish));
            SetSprites(so.FindProperty("_ring"), Frames("Rond", 3, LakeLifeArt.Ring));
            SetSprites(so.FindProperty("_passer"), Volume("Mahana_Fregate", 2, VolumeIslandLifeArt.Frigatebird));
            so.FindProperty("_passerShadow").objectReferenceValue = PixelArt.Save($"{folder}/Mahana_Fregate_Ombre.png", VolumeIslandLifeArt.FrigatebirdShadow(), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            so.FindProperty("_cloud").objectReferenceValue = PixelArt.Save($"{folder}/OmbreNuage.png", LakeLifeArt.CloudShadow(), TileArt.Size, Vector2.one * 0.5f);
            so.FindProperty("_clouds").intValue = 4;
            SetNightLife(so, Frames);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Pose un ponton de 2 cases de large qui part de la terre (depuis <paramref name="from"/>, en allant vers
        /// <paramref name="direction"/>) et avance de <see cref="DockLength"/> cases dans l'eau, avec une barque amarrée.
        /// </summary>
        private static DockInfo BuildDock(Transform mapRoot, string name, TerrainType[,] terrain, BoundsInt bounds, Vector2Int from, Vector2Int direction)
        {
            // Le ponton ne part que vers le haut ou le bas : vers le côté, la recherche de l'eau ne finirait jamais.
            if (direction.y == 0) throw new System.ArgumentException($"Ponton « {name} » : il ne peut partir que vers le haut ou le bas.", nameof(direction));

            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            bool Water(int x, int y) => x >= 1 && y >= 1 && x < width - 1 && y < height - 1 && terrain[x, y] == TerrainType.Water;

            int column = from.x;
            int shore = from.y;
            foreach (int offset in new[] { 3, 4, 5, 2, 6, 7, -3, -4, -5, 8, -6 })
            {
                int x = from.x + offset;
                int y = from.y;
                while (y > 0 && y < height - 1 && !(Water(x, y) && Water(x + 1, y)))
                {
                    y += direction.y;
                }

                bool ok = true;
                for (int k = 0; k < DockLength + 2 && ok; k++)
                {
                    ok = Water(x, y + k * direction.y) && Water(x + 1, y + k * direction.y);
                }

                if (ok)
                {
                    column = x;
                    shore = y - direction.y;
                    break;
                }
            }

            int end = shore + DockLength * direction.y;
            int yMin = Mathf.Min(shore, end);
            int yMax = Mathf.Max(shore, end) + 1;
            var area = new Rect(bounds.xMin + column, bounds.yMin + yMin, 2f, yMax - yMin);

            GameObject dock = EnsureObject(name, mapRoot);
            dock.transform.position = new Vector3(area.center.x, area.center.y, 0f);
            // Le ponton des voyages, le même partout : dessiné bout vers le bas, retourné s'il part vers le haut.
            int ppu = VolumeCanvas.PixelsPerUnit;
            bool up = direction.y > 0;
            Sprite planks = PixelArt.Save($"{TilesFolder}/{(up ? "Ponton_VersLeHaut" : "Ponton")}.png", DockArt.Dock(yMax - yMin, up), ppu, Vector2.one * 0.5f);
            SetSprite(dock, planks, -9);

            // Le voilier des voyages (celui de la carte du monde), amarré le long du bout du ponton, côté est.
            GameObject boat = EnsureObject("Barque", dock.transform);
            float boatLength = DockArt.BoatHeight / (float)ppu;
            float endY = bounds.yMin + end + 0.5f - direction.y * (boatLength * 0.5f + 0.2f);
            boat.transform.position = new Vector3(area.xMax + 0.35f + DockArt.BoatWidth / (2f * ppu), endY, 0f);
            Sprite boatSprite = PixelArt.Save($"{TilesFolder}/Voilier.png", DockArt.Boat(), ppu, Vector2.one * 0.5f);
            SetSprite(boat, boatSprite, -8);

            return new DockInfo
            {
                Area = area,
                Arrival = new Vector2(area.center.x, bounds.yMin + end + 0.5f - direction.y * 0.4f),
                Facing = new Vector2(direction.x, direction.y),
                Marker = dock.transform,
            };
        }

        /// <summary>
        /// Cherche une case pour la façade d'un bâtiment (jusqu'à 6 cases de large, 3 de profondeur), entourée de
        /// terre sur 7 cases de côté et 8 devant : bien à l'intérieur des terres, le plus près possible du départ,
        /// et au moins à <paramref name="minDistance"/> cases d'un autre bâtiment (<paramref name="avoid"/>).
        /// </summary>
        private static Vector2Int FindBuildingSite(TerrainType[,] terrain, Vector2Int spawn, Vector2Int? avoid, int minDistance, int halfWidth = 7, int front = 8, int back = 8, bool anyDirection = false,
            Vector2Int[] alsoAvoid = null, int spacing = 12, System.Func<int, int, bool> allowed = null)
        {
            bool Land(int x, int y) => !IslandGenerator.IsWater(terrain, x, y);
            bool FarFromOthers(int x, int y)
            {
                // Les autres bâtiments (plus petits que l'aquarium) : au moins 12 cases (ou spacing).
                if (allowed != null && !allowed(x, y)) return false;
                foreach (Vector2Int other in alsoAvoid ?? new Vector2Int[0])
                {
                    if (Mathf.Max(Mathf.Abs(x - other.x), Mathf.Abs(y - other.y)) < spacing) return false;
                }

                return true;
            }

            bool FarEnough(int x, int y) => FarFromOthers(x, y) && (!avoid.HasValue
                || Mathf.Max(Mathf.Abs(x - avoid.Value.x), Mathf.Abs(y - avoid.Value.y)) >= minDistance);

            // Recherche en anneaux autour du point de départ (vers le nord seulement, sauf anyDirection).
            for (int radius = anyDirection ? 0 : 4; radius <= 45; radius++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = anyDirection ? -radius : 0; dy <= radius; dy++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != radius)
                        {
                            continue;
                        }

                        int cx = spawn.x + dx;
                        int cy = spawn.y + dy;
                        bool fits = FarEnough(cx, cy);
                        for (int x = cx - halfWidth; x <= cx + halfWidth && fits; x++)
                        {
                            for (int y = cy - front; y <= cy + back && fits; y++)
                            {
                                fits = Land(x, y);
                            }
                        }

                        if (fits)
                        {
                            return new Vector2Int(cx, cy);
                        }
                    }
                }
            }

            Debug.LogWarning("[FishAndChill] Pas de place idéale pour un bâtiment : il est posé au nord du point de départ.");
            return spawn + Vector2Int.up * 6;
        }

        /// <summary>
        /// Case d'une maison d'habitant (pied de la façade), cherchée en anneaux autour de <paramref name="start"/> : sur la
        /// terre ferme avec sa petite cour, à 14 cases au moins de l'aquarium et 12 des autres bâtiments. Null s'il n'y a
        /// pas la place.
        /// </summary>
        private static Vector2Int? FindVillagerSite(TerrainType[,] terrain, Vector2Int start, Vector2Int aquarium, List<Vector2Int> taken, List<Vector2Int> villagers)
        {
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            bool Land(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && !IslandGenerator.IsWater(terrain, x, y);
            for (int radius = 0; radius <= 14; radius++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != radius) continue;
                        var home = new Vector2Int(start.x + dx, start.y + dy);
                        bool fits = Mathf.Max(Mathf.Abs(home.x - aquarium.x), Mathf.Abs(home.y - aquarium.y)) >= 14;
                        foreach (Vector2Int other in taken)
                        {
                            fits &= Mathf.Max(Mathf.Abs(home.x - other.x), Mathf.Abs(home.y - other.y)) >= 12;
                        }

                        foreach (Vector2Int other in villagers)
                        {
                            fits &= Mathf.Max(Mathf.Abs(home.x - other.x), Mathf.Abs(home.y - other.y)) >= 22;   // bien éparpillées
                        }

                        for (int x = home.x - 4; x <= home.x + 4 && fits; x++)
                        {
                            for (int y = home.y - 5; y <= home.y + 6 && fits; y++)
                            {
                                fits = Land(x, y);
                            }
                        }

                        if (fits) return home;
                    }
                }
            }

            return null;
        }
        /// <summary>
        /// Case du phare : la terre la plus au nord, avec un peu de terre autour (2 cases de large) pour son socle.
        /// </summary>
        private static Vector2Int FindLighthouseSite(TerrainType[,] terrain)
        {
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            bool Land(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && !IslandGenerator.IsWater(terrain, x, y);
            for (int y = height - 1; y >= 0; y--)
            {
                Vector2Int? best = null;
                for (int x = 1; x < width - 1; x++)
                {
                    if (Land(x - 1, y) && Land(x, y) && Land(x + 1, y) && Land(x - 1, y - 1) && Land(x, y - 1) && Land(x + 1, y - 1) && Land(x, y - 2))
                    {
                        // Le plus au milieu de la pointe.
                        if (!best.HasValue || Mathf.Abs(x - width / 2) < Mathf.Abs(best.Value.x - width / 2))
                        {
                            best = new Vector2Int(x, y - 1);
                        }
                    }
                }

                if (best.HasValue)
                {
                    return best.Value;
                }
            }

            return new Vector2Int(width / 2, height / 2);
        }

        /// <summary>La maison du joueur : façade sur l'île, pièce intérieure (lit, table, coffre) hors de l'île.</summary>
        private static HouseBuilding BuildHouse(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            Sprite exterior = PixelArt.Save($"{folder}/Maison.png", VolumeTownArt.PlayerHouse(), VolumeCanvas.PixelsPerUnit, VolumeTownArt.HousePivot);
            Sprite interior = PixelArt.Save($"{folder}/Maison_Interieur.png", VolumeHouseArt.Interior(), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite blanket = PixelArt.Save($"{folder}/Maison_Couette.png", VolumeHouseArt.SleeperBlanket(), VolumeCanvas.PixelsPerUnit, Vector2.zero);

            GameObject go = EnsureObject("Maison", null);
            go.transform.position = position;
            SetSprite(go, exterior, 10);
            var house = go.GetComponent<HouseBuilding>();
            if (house == null)
            {
                house = go.AddComponent<HouseBuilding>();
            }

            var so = new SerializedObject(house);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.FindProperty("_footprint").vector2Value = new Vector2(5f, 2.6f);
            so.FindProperty("_sleeperBlanket").objectReferenceValue = blanket;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject("Maison - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;
            HomeTankSetup.BuildCabinet(house, room.transform);
            return house;
        }

        /// <summary>
        /// Le laboratoire : façade sur l'île ; pièce intérieure (aquarium d'étude, étagères, bureau, socle, plante) hors de
        /// l'île, avec la scientifique derrière son bureau.
        /// </summary>
        private static LabBuilding BuildLab(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            int ppu = VolumeCanvas.PixelsPerUnit;
            Sprite exterior = PixelArt.Save($"{folder}/Laboratoire.png", LabFacadeArt.Exterior(), ppu, LabFacadeArt.Pivot);
            Sprite interior = PixelArt.Save($"{folder}/Laboratoire_Interieur.png", LabArt.Interior(), ppu, Vector2.zero);
            Sprite desk = PixelArt.Save($"{folder}/Laboratoire_Bureau.png", LabArt.DeskArt(), ppu, LabArt.DeskPivot);
            Sprite pedestal = PixelArt.Save($"{folder}/Laboratoire_Socle.png", LabArt.PedestalArt(), ppu, LabArt.PedestalPivot);
            Sprite plant = PixelArt.Save($"{folder}/Laboratoire_Plante.png", LabArt.PlantArt(), ppu, LabArt.PlantPivot);
            Sprite scientist = PixelArt.Save("Assets/_Project/Art/Characters/Scientifique.png", CharacterArt.Scientist(), TileArt.Size, CharacterArt.Pivot);

            GameObject go = EnsureObject("Laboratoire", null);
            go.transform.position = position;
            SetSprite(go, exterior, 10);
            var lab = go.GetComponent<LabBuilding>();
            if (lab == null)
            {
                lab = go.AddComponent<LabBuilding>();
            }

            var so = new SerializedObject(lab);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            // Bâtiment principal (5 cases) et aile des spécimens à droite (3 cases) : emprise de 8 cases décalée à droite.
            so.FindProperty("_footprint").vector2Value = new Vector2(7.8f, 2.6f);
            so.FindProperty("_footprintShift").floatValue = 1.5f;
            so.FindProperty("_skin").objectReferenceValue = UiSkinSetup.CreateOrUpdate();
            // Décor de l'atelier des artefacts, à l'échelle de l'interface (1 pixel = 4 unités, comme la charte).
            const string workshopFolder = "Assets/_Project/Art/UI/Atelier";
            PixelArt.EnsureFolder(workshopFolder);
            Sprite Ui(string file, Color[,] pixels) => PixelArt.Save($"{workshopFolder}/{file}.png", pixels, UiSkinArt.PixelsPerUnit, Vector2.one * 0.5f);
            SerializedProperty workshopLook = so.FindProperty("_workshopLook");
            workshopLook.FindPropertyRelative("Bench").objectReferenceValue = Ui("Etabli", WorkshopArt.Bench());
            workshopLook.FindPropertyRelative("Slab").objectReferenceValue = Ui("Dalle", WorkshopArt.Slab());
            workshopLook.FindPropertyRelative("Compartment").objectReferenceValue = Ui("Case_Velours", WorkshopArt.Compartment());
            workshopLook.FindPropertyRelative("Card").objectReferenceValue = Ui("Fiche", WorkshopArt.Card());
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject("Laboratoire - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;

            void Prop(string name, Vector2 spot, Sprite sprite)
            {
                GameObject prop = EnsureObject(name, room.transform);
                prop.transform.position = spot;
                SetSprite(prop, sprite, 10);
            }

            Prop("Bureau", lab.DeskSpot, desk);
            LabJarSetup.Build(lab, room.transform);
            Prop("Scientifique", lab.ScientistSpot, scientist);
            Prop("Socle", lab.PedestalSpot, pedestal);
            Prop("Plante", lab.PlantSpot, plant);

            // Vie du laboratoire : poissons, algues et bulles de l'aquarium d'étude, lueur du socle, scientifique.
            const string lifeFolder = "Assets/_Project/Art/Buildings/Laboratoire";
            PixelArt.EnsureFolder(lifeFolder);
            Sprite[] Fish(string name, Color body, Color fin, float length) => new[]
            {
                PixelArt.Save($"{lifeFolder}/{name}_0.png", LabArt.TankFish(body, fin, 0, length), ppu, Vector2.one * 0.5f),
                PixelArt.Save($"{lifeFolder}/{name}_1.png", LabArt.TankFish(body, fin, 1, length), ppu, Vector2.one * 0.5f),
            };

            var weed = new Sprite[3];
            for (int i = 0; i < 3; i++)
            {
                weed[i] = PixelArt.Save($"{lifeFolder}/Algue_{i}.png", LabArt.Seaweed(i), ppu, new Vector2(0.5f, 2f / LabArt.SeaweedHeight));
            }

            GameObject glowObject = EnsureObject("Lueur du socle", room.transform);
            glowObject.transform.position = lab.PedestalSpot + new Vector2(0f, 49f / ppu);
            SpriteRenderer glow = SetSprite(glowObject, PixelArt.Save($"{lifeFolder}/Lueur_Socle.png", LabArt.PedestalGlow(), ppu, new Vector2(0.5f, 4f / 14f)), 11);

            GameObject lifeObject = EnsureObject("Vie du laboratoire", room.transform);
            var life = lifeObject.GetComponent<LabLife>();
            if (life == null)
            {
                life = lifeObject.AddComponent<LabLife>();
            }

            var lifeSo = new SerializedObject(life);
            lifeSo.FindProperty("_lab").objectReferenceValue = lab;
            SerializedProperty looks = lifeSo.FindProperty("_fish");
            (Sprite[] frames, int count, Vector2 speed)[] fish =
            {
                (Fish("Poisson_Jaune", new Color(1f, 0.84f, 0.22f), new Color(0.96f, 0.66f, 0.14f), 16f), 1, new Vector2(0.35f, 0.5f)),
                (Fish("Poisson_Violet", new Color(0.44f, 0.34f, 0.84f), new Color(1f, 0.62f, 0.22f), 12f), 1, new Vector2(0.4f, 0.6f)),
                (Fish("Neon", new Color(0.30f, 0.72f, 0.96f), new Color(0.92f, 0.30f, 0.30f), 8f), 4, new Vector2(0.6f, 0.9f)),
            };
            looks.arraySize = fish.Length;
            for (int i = 0; i < fish.Length; i++)
            {
                SerializedProperty look = looks.GetArrayElementAtIndex(i);
                SerializedProperty frames = look.FindPropertyRelative("Frames");
                frames.arraySize = 2;
                frames.GetArrayElementAtIndex(0).objectReferenceValue = fish[i].frames[0];
                frames.GetArrayElementAtIndex(1).objectReferenceValue = fish[i].frames[1];
                look.FindPropertyRelative("Count").intValue = fish[i].count;
                look.FindPropertyRelative("Speed").vector2Value = fish[i].speed;
            }

            lifeSo.FindProperty("_weeds").intValue = 3;
            SerializedProperty weedFrames = lifeSo.FindProperty("_weed");
            weedFrames.arraySize = weed.Length;
            for (int i = 0; i < weed.Length; i++)
            {
                weedFrames.GetArrayElementAtIndex(i).objectReferenceValue = weed[i];
            }

            lifeSo.FindProperty("_bubble").objectReferenceValue = PixelArt.Save($"{lifeFolder}/Bulle.png", LabArt.Bubble(), ppu, Vector2.one * 0.5f);
            lifeSo.FindProperty("_glow").objectReferenceValue = glow;
            lifeSo.FindProperty("_scientist").objectReferenceValue = room.transform.Find("Scientifique");
            lifeSo.ApplyModifiedPropertiesWithoutUndo();

            BuildSpecimenRoom(lab, lifeFolder, AssetDatabase.LoadAssetAtPath<Sprite>($"{lifeFolder}/Bulle.png"));
            return lab;
        }

        /// <summary>
        /// La salle des spécimens du laboratoire, derrière la porte blindée : sol et murs, 7 tubes (fond, spécimen, verre,
        /// regroupés pour passer devant ou derrière le joueur), voyants qui clignotent et écrans qui défilent.
        /// Les légendes et leurs spécimens sont posés dans les tubes par le menu du prototype.
        /// </summary>
        private static void BuildSpecimenRoom(LabBuilding lab, string lifeFolder, Sprite bubble)
        {
            int ppu = VolumeCanvas.PixelsPerUnit;
            Sprite roomSprite = PixelArt.Save("Assets/_Project/Art/Buildings/Laboratoire_Specimens.png", SpecimenLabArt.Room(), ppu, Vector2.zero);
            Sprite back = PixelArt.Save($"{lifeFolder}/Tube_Fond.png", SpecimenLabArt.TubeBack(), ppu, SpecimenLabArt.TubePivot);
            Sprite front = PixelArt.Save($"{lifeFolder}/Tube_Verre.png", SpecimenLabArt.TubeFront(), ppu, SpecimenLabArt.TubePivot);

            var lampPixels = new Color[3, 3];
            var screenPixels = new Color[12, 1];
            for (int x = 0; x < 3; x++) for (int y = 0; y < 3; y++) lampPixels[x, y] = x == 1 || y == 1 ? Color.white : new Color(1f, 1f, 1f, 0.45f);
            for (int x = 0; x < 12; x++) screenPixels[x, 0] = new Color(0.70f, 1f, 0.84f, 0.85f);
            Sprite lamp = PixelArt.Save($"{lifeFolder}/Voyant.png", lampPixels, ppu, Vector2.one * 0.5f);
            Sprite scan = PixelArt.Save($"{lifeFolder}/Ecran_Ligne.png", screenPixels, ppu, Vector2.one * 0.5f);

            GameObject room = EnsureObject("Laboratoire - Salle des spécimens", null);
            Vector2 origin = lab.SpecimenOrigin;
            room.transform.position = origin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, roomSprite, -5).spriteSortPoint = SpriteSortPoint.Center;

            Sprite floorGlow = PixelArt.Save($"{lifeFolder}/Tube_Lueur.png", SpecimenLabArt.Glow(96, 30, new Color(0.45f, 1f, 0.70f), 0.55f), ppu, Vector2.one * 0.5f);
            float inner = (SpecimenLabArt.TubeHeight - SpecimenLabArt.Inner.center.y - SpecimenLabArt.TubePivot.y * SpecimenLabArt.TubeHeight) / ppu;
            for (int i = 0; i < SpecimenLabArt.Slots; i++)
            {
                GameObject tubeObject = EnsureObject($"Tube {i + 1}", room.transform);
                tubeObject.transform.position = origin + new Vector2(SpecimenLabArt.SlotX(i), LabBuilding.TubeFootY);
                var group = tubeObject.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (group == null) group = tubeObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
                group.sortingOrder = 10;

                GameObject backObject = EnsureObject("Cuve", tubeObject.transform);
                backObject.transform.localPosition = Vector3.zero;
                SpriteRenderer backRenderer = SetSprite(backObject, back, 0);
                GameObject specimenObject = EnsureObject("Spécimen", tubeObject.transform);
                specimenObject.transform.localPosition = new Vector3(0f, inner, 0f);
                SpriteRenderer specimen = SetSprite(specimenObject, null, 2);
                specimen.spriteSortPoint = SpriteSortPoint.Center;
                GameObject glassObject = EnsureObject("Verre", tubeObject.transform);
                glassObject.transform.localPosition = Vector3.zero;
                SetSprite(glassObject, front, 4);

                var tube = tubeObject.GetComponent<SpecimenTube>();
                if (tube == null) tube = tubeObject.AddComponent<SpecimenTube>();
                var tubeSo = new SerializedObject(tube);
                tubeSo.FindProperty("_slot").intValue = i;
                tubeSo.FindProperty("_back").objectReferenceValue = backRenderer;
                tubeSo.FindProperty("_specimen").objectReferenceValue = specimen;
                tubeSo.FindProperty("_bubble").objectReferenceValue = bubble;
                GameObject glowObject = EnsureObject($"Lueur au sol {i + 1}", room.transform);
                glowObject.transform.position = origin + new Vector2(SpecimenLabArt.SlotX(i), LabBuilding.TubeFootY - 0.45f);
                tubeSo.FindProperty("_floorGlow").objectReferenceValue = SetSprite(glowObject, floorGlow, -4);
                tubeSo.FindProperty("_innerCenter").vector2Value = new Vector2(0f, inner);
                tubeSo.FindProperty("_innerHalf").vector2Value = new Vector2(SpecimenLabArt.Inner.width * 0.5f / ppu, SpecimenLabArt.Inner.height * 0.5f / ppu);
                tubeSo.ApplyModifiedPropertiesWithoutUndo();
            }

            // Voyants (3 par tableau) et lignes des petits écrans, posés sur le dessin du mur.
            var lamps = new List<SpriteRenderer>();
            var screens = new List<SpriteRenderer>();
            Color[] lampColors = { new Color(0.50f, 1f, 0.66f), new Color(1f, 0.80f, 0.30f), new Color(1f, 0.40f, 0.34f) };
            Vector2 Wall(float px, float pyFromTop) => origin + new Vector2(px / ppu, (SpecimenLabArt.RoomHeight - pyFromTop) / ppu);
            for (int i = 0; i < SpecimenLabArt.Slots + 1; i++)
            {
                float cx = (SpecimenLabArt.SlotX(i) - 2f) * ppu;
                for (int k = 0; k < 3; k++)
                {
                    GameObject l = EnsureObject($"Voyant {i + 1}-{k + 1}", room.transform);
                    l.transform.position = Wall(cx - 5f + k * 5f + 0.5f, 89.5f);
                    SpriteRenderer r = SetSprite(l, lamp, -4);
                    r.color = lampColors[k];
                    lamps.Add(r);
                }

                GameObject anchor = EnsureObject($"Écran {i + 1}", room.transform);
                anchor.transform.position = Wall(cx, 97.5f);
                GameObject line = EnsureObject("Ligne", anchor.transform);
                screens.Add(SetSprite(line, scan, -4));
            }

            // Mobilier : table de dissection, console d'analyse, chariot d'échantillons, caisses, bassin de quarantaine.
            const string folder = "Assets/_Project/Art/Buildings/Laboratoire";
            SpriteRenderer Furniture(string name, string file, Color[,] art, Vector2 pivot, Vector2 foot)
            {
                GameObject go = EnsureObject(name, room.transform);
                go.transform.position = origin + foot;
                return SetSprite(go, PixelArt.Save($"{folder}/{file}.png", art, ppu, pivot), 10);
            }

            Furniture("Table de dissection", "Salle_Table", SpecimenLabArt.DissectionTable(), SpecimenLabArt.TablePivot, LabBuilding.TableFoot);
            SpriteRenderer console = Furniture("Console d'analyse", "Salle_Console", SpecimenLabArt.AnalysisConsole(), SpecimenLabArt.ConsolePivot, LabBuilding.ConsoleFoot);
            Furniture("Chariot d'échantillons", "Salle_Chariot", SpecimenLabArt.SampleCart(), SpecimenLabArt.CartPivot, LabBuilding.CartFoot);
            Furniture("Caisses", "Salle_Caisses", SpecimenLabArt.Crates(), SpecimenLabArt.CratesPivot, LabBuilding.CratesFoot);
            SpriteRenderer pool = Furniture("Bassin de quarantaine", "Salle_Bassin", SpecimenLabArt.QuarantinePool(), SpecimenLabArt.PoolPivot, LabBuilding.PoolFoot);

            // Les deux écrans de la console, au-dessus du bureau (même groupe de tri que la console).
            var consoleScreens = new List<SpriteRenderer>();
            var waveFrames = new Sprite[8];
            var sonarFrames = new Sprite[8];
            for (int f = 0; f < 8; f++)
            {
                waveFrames[f] = PixelArt.Save($"{folder}/Salle_Ecran_Courbe_{f}.png", SpecimenLabArt.ScreenFrame(f, false), ppu, Vector2.one * 0.5f);
                sonarFrames[f] = PixelArt.Save($"{folder}/Salle_Ecran_Sonar_{f}.png", SpecimenLabArt.ScreenFrame(f, true), ppu, Vector2.one * 0.5f);
            }

            for (int s = 0; s < SpecimenLabArt.ConsoleScreens.Length; s++)
            {
                Rect r = SpecimenLabArt.ConsoleScreens[s];
                GameObject screen = EnsureObject($"Écran {s + 1}", console.transform);
                float pivotY = SpecimenLabArt.ConsolePivot.y * SpecimenLabArt.ConsoleHeight;
                screen.transform.localPosition = new Vector3((r.center.x - SpecimenLabArt.ConsoleWidth * 0.5f) / ppu, (SpecimenLabArt.ConsoleHeight - r.center.y - pivotY) / ppu, 0f);
                SpriteRenderer sr = SetSprite(screen, s == 0 ? waveFrames[0] : sonarFrames[0], 10);
                sr.spriteSortPoint = SpriteSortPoint.Pivot;
                consoleScreens.Add(sr);
            }

            var group2 = console.GetComponent<UnityEngine.Rendering.SortingGroup>();
            if (group2 == null) group2 = console.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            group2.sortingOrder = 10;
            foreach (SpriteRenderer sr in consoleScreens) sr.sortingOrder = 1;
            console.sortingOrder = 0;

            // Le petit poisson du bassin, au ras de l'eau.
            Sprite poolFishSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{lifeFolder}/Poisson_Jaune_0.png");
            float poolWaterY = (SpecimenLabArt.PoolHeight - 28f - SpecimenLabArt.PoolPivot.y * SpecimenLabArt.PoolHeight) / ppu;
            Vector2 poolCenter = origin + LabBuilding.PoolFoot + new Vector2(0f, poolWaterY);
            GameObject poolFishObject = EnsureObject("Poisson du bassin", pool.transform);
            poolFishObject.transform.position = poolCenter;
            SpriteRenderer poolFish = SetSprite(poolFishObject, poolFishSprite, 1);
            var group3 = pool.GetComponent<UnityEngine.Rendering.SortingGroup>();
            if (group3 == null) group3 = pool.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            group3.sortingOrder = 10;
            pool.sortingOrder = 0;

            // Bouches d'aération et leur vapeur, flaques de liquide renversé.
            Sprite vent = PixelArt.Save($"{folder}/Salle_Aeration.png", SpecimenLabArt.FloorVent(), ppu, Vector2.one * 0.5f);
            Sprite steamSprite = PixelArt.Save($"{folder}/Salle_Vapeur.png", SpecimenLabArt.Steam(), ppu, Vector2.one * 0.5f);
            Sprite puddle = PixelArt.Save($"{folder}/Salle_Flaque.png", SpecimenLabArt.Glow(56, 20, new Color(0.40f, 0.90f, 0.64f), 0.5f), ppu, Vector2.one * 0.5f);
            var steam = new List<SpriteRenderer>();
            for (int v = 0; v < LabBuilding.VentSpots.Length; v++)
            {
                GameObject ventObject = EnsureObject($"Aération {v + 1}", room.transform);
                ventObject.transform.position = origin + LabBuilding.VentSpots[v];
                SetSprite(ventObject, vent, -4);
                for (int k = 0; k < 3; k++)
                {
                    GameObject puff = EnsureObject($"Vapeur {v + 1}-{k + 1}", room.transform);
                    puff.transform.position = origin + LabBuilding.VentSpots[v];
                    SpriteRenderer sr = SetSprite(puff, steamSprite, 30);
                    steam.Add(sr);
                }
            }

            Vector2[] puddles = { new Vector2(13.8f, 4.4f), new Vector2(7.2f, 4.6f), new Vector2(23.6f, 4.5f) };
            for (int p = 0; p < puddles.Length; p++)
            {
                GameObject puddleObject = EnsureObject($"Flaque {p + 1}", room.transform);
                puddleObject.transform.position = origin + puddles[p];
                SetSprite(puddleObject, puddle, -4);
            }

            var roomLife = room.GetComponent<SpecimenRoomLife>();
            if (roomLife == null) roomLife = room.AddComponent<SpecimenRoomLife>();
            var roomSo = new SerializedObject(roomLife);
            SerializedProperty consoleList = roomSo.FindProperty("_consoleScreens");
            consoleList.arraySize = consoleScreens.Count;
            for (int i = 0; i < consoleScreens.Count; i++) consoleList.GetArrayElementAtIndex(i).objectReferenceValue = consoleScreens[i];
            SerializedProperty waveList = roomSo.FindProperty("_waveFrames");
            SerializedProperty sonarList = roomSo.FindProperty("_sonarFrames");
            waveList.arraySize = waveFrames.Length;
            sonarList.arraySize = sonarFrames.Length;
            for (int i = 0; i < waveFrames.Length; i++)
            {
                waveList.GetArrayElementAtIndex(i).objectReferenceValue = waveFrames[i];
                sonarList.GetArrayElementAtIndex(i).objectReferenceValue = sonarFrames[i];
            }

            SerializedProperty steamList = roomSo.FindProperty("_steam");
            steamList.arraySize = steam.Count;
            for (int i = 0; i < steam.Count; i++) steamList.GetArrayElementAtIndex(i).objectReferenceValue = steam[i];
            roomSo.FindProperty("_poolFish").objectReferenceValue = poolFish;
            roomSo.FindProperty("_poolCenter").vector2Value = poolCenter;
            roomSo.FindProperty("_poolRadius").vector2Value = new Vector2(0.75f, 0.22f);
            SerializedProperty lampList = roomSo.FindProperty("_lamps");
            lampList.arraySize = lamps.Count;
            for (int i = 0; i < lamps.Count; i++) lampList.GetArrayElementAtIndex(i).objectReferenceValue = lamps[i];
            SerializedProperty screenList = roomSo.FindProperty("_screens");
            screenList.arraySize = screens.Count;
            for (int i = 0; i < screens.Count; i++) screenList.GetArrayElementAtIndex(i).objectReferenceValue = screens[i];
            roomSo.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Le magasin de cartes : façade en haut de l'île ; pièce intérieure (classeurs, mur de cartes, table de jeu) hors
        /// de l'île ; comptoir vitré et vendeuse en sprites à part pour passer devant ou derrière le joueur.
        /// </summary>
        private static CardShopBuilding BuildCardShop(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            int ppu = VolumeCanvas.PixelsPerUnit;
            Sprite exterior = PixelArt.Save($"{folder}/Magasin_Cartes.png", CardShopArt.Exterior(), ppu, CardShopArt.ExteriorPivot);
            Sprite interior = PixelArt.Save($"{folder}/Magasin_Cartes_Interieur.png", CardShopArt.Interior(), ppu, Vector2.zero);
            Sprite counter = PixelArt.Save($"{folder}/Magasin_Cartes_Comptoir.png", CardShopArt.Counter(), ppu, CardShopArt.CounterPivot);
            Sprite keeper = PixelArt.Save("Assets/_Project/Art/Characters/Vendeuse_Cartes.png", CharacterArt.CardKeeper(), TileArt.Size, CharacterArt.Pivot);

            GameObject go = EnsureObject("Magasin de cartes", null);
            go.transform.position = position;
            SetSprite(go, exterior, 10);
            var shop = go.GetComponent<CardShopBuilding>();
            if (shop == null) shop = go.AddComponent<CardShopBuilding>();

            var so = new SerializedObject(shop);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_footprint").vector2Value = new Vector2(4.8f, 2.6f);
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject("Magasin de cartes - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;
            LoopLayer(room.transform, "Guirlande", $"{folder}/Magasin_Cartes_Guirlande", CardShopArt.AnimationFrames, CardShopArt.AnimationFrameTime, CardShopArt.Animation);

            GameObject counterObject = EnsureObject("Comptoir", room.transform);
            counterObject.transform.position = shop.CounterSpot;
            SetSprite(counterObject, counter, 10);
            GameObject keeperObject = EnsureObject("Vendeuse", room.transform);
            keeperObject.transform.position = shop.KeeperSpot;
            SetSprite(keeperObject, keeper, 10);
            return shop;
        }

        /// <summary>
        /// L'animalerie : façade sur l'île ; pièce intérieure (rayon de croquettes, perroquet, colliers, arbre à chat,
        /// clapier, panier du chien) hors de l'île, avec le vendeur derrière son comptoir.
        /// </summary>
        private static PetShopBuilding BuildPetShop(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            int ppu = VolumeCanvas.PixelsPerUnit;
            Sprite exterior = PixelArt.Save($"{folder}/Animalerie.png", PetShopFacadeArt.Exterior(), ppu, PetShopFacadeArt.Pivot);
            Sprite interior = PixelArt.Save($"{folder}/Animalerie_Interieur.png", PetShopArt.Interior(), ppu, Vector2.zero);
            Sprite counter = PixelArt.Save($"{folder}/Animalerie_Comptoir.png", PetShopArt.Counter(), ppu, PetShopArt.CounterPivot);
            Sprite keeper = PixelArt.Save("Assets/_Project/Art/Characters/Vendeur_Animalerie.png", CharacterArt.PetKeeper(), TileArt.Size, CharacterArt.Pivot);

            GameObject go = EnsureObject("Animalerie", null);
            go.transform.position = position;
            SetSprite(go, exterior, 10);
            var petShop = go.GetComponent<PetShopBuilding>();
            if (petShop == null)
            {
                petShop = go.AddComponent<PetShopBuilding>();
            }

            var so = new SerializedObject(petShop);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_footprint").vector2Value = new Vector2(4.8f, 2.6f);
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject("Animalerie - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;
            LoopLayer(room.transform, "Aquarium", $"{folder}/Animalerie_Aquarium", PetShopArt.AnimationFrames, PetShopArt.AnimationFrameTime, PetShopArt.Animation);
            LoopLayer(room.transform, "Animaux", $"{folder}/Animalerie_Animaux", PetShopArt.AnimalFrames, PetShopArt.AnimalFrameTime, PetShopArt.Animals);

            GameObject counterObject = EnsureObject("Comptoir", room.transform);
            counterObject.transform.position = petShop.CounterSpot;
            SetSprite(counterObject, counter, 10);
            // Le chat roux couché sur le comptoir respire et ouvre un oeil : le comptoir tourne en boucle sur ses images.
            var counterFrames = new Sprite[PetShopArt.CounterFrames];
            for (int f = 0; f < counterFrames.Length; f++)
            {
                counterFrames[f] = f == 0 ? counter : PixelArt.Save($"{folder}/Animalerie_Comptoir_{f}.png", PetShopArt.Counter(f), ppu, PetShopArt.CounterPivot);
            }

            var counterLoop = counterObject.GetComponent<SpriteLoop>();
            if (counterLoop == null) counterLoop = counterObject.AddComponent<SpriteLoop>();
            var counterSo = new SerializedObject(counterLoop);
            SerializedProperty counterList = counterSo.FindProperty("_frames");
            counterList.arraySize = counterFrames.Length;
            for (int f = 0; f < counterFrames.Length; f++) counterList.GetArrayElementAtIndex(f).objectReferenceValue = counterFrames[f];
            counterSo.FindProperty("_frameTime").floatValue = PetShopArt.CounterFrameTime;
            counterSo.ApplyModifiedPropertiesWithoutUndo();
            GameObject keeperObject = EnsureObject("Vendeur", room.transform);
            keeperObject.transform.position = petShop.KeeperSpot;
            SetSprite(keeperObject, keeper, 10);
            return petShop;
        }

        /// <summary>Entrée de la grotte de Chiyo à Ha Long et la montagne, lanternes allumées ou éteintes (posées par <c>BuildHaLong</c>).</summary>
        private static Vector3 CaveDoor;
        private static Sprite CaveLit;
        private static Sprite CaveDark;

        /// <summary>
        /// La grotte de Chiyo : la montagne vue de dehors (<see cref="CaveBuilding"/>, fermée tant que le collier n'est pas
        /// complet) et sa salle hors de l'île (<see cref="CaveArt"/>), avec la flaque et les stalagmites infranchissables.
        /// </summary>
        private static void BuildCave(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            Sprite interior = PixelArt.Save("Assets/_Project/Art/Buildings/Grotte_Interieur.png", CaveArt.Interior(), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject go = EnsureObject("Grotte de Chiyo", null);
            go.transform.position = position;
            SetSprite(go, CaveDark, 10);
            var cave = go.GetComponent<CaveBuilding>();
            if (cave == null) cave = go.AddComponent<CaveBuilding>();

            var so = new SerializedObject(cave);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.FindProperty("_footprint").vector2Value = new Vector2(8f, 7f);
            so.FindProperty("_lit").objectReferenceValue = CaveLit;
            so.FindProperty("_dark").objectReferenceValue = CaveDark;
            so.FindProperty("_zone").objectReferenceValue = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/GrotteHaLong.asset");
            so.FindProperty("_poolCenter").vector2Value = CaveArt.PoolCenter;
            so.FindProperty("_poolRadii").vector2Value = CaveArt.PoolRadii;
            Rect[] obstacles = CaveArt.Obstacles();
            SerializedProperty list = so.FindProperty("_obstacles");
            list.arraySize = obstacles.Length;
            for (int i = 0; i < obstacles.Length; i++) list.GetArrayElementAtIndex(i).rectValue = obstacles[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject("Grotte de Chiyo - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et parois", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;
        }

        /// <summary>Porte de la cabane de Chiyo à Izu (posée par <c>BuildJapan</c>, utilisée avec les maisons d'habitants).</summary>
        private static Vector3 ChiyoDoor;

        /// <summary>La porte coulissante de la maison d'Izu est à 24 px (0,75 case) à droite du milieu de la façade.</summary>
        private const float ChiyoDoorShift = 0.75f;

        /// <summary>Modèle de façade de chaque maison d'habitant (cabane du pêcheur, maison pastel, chaumière).</summary>
        private static readonly int[] VillagerLooks = { 0, 1, 3 };

        /// <summary>
        /// Une maison d'habitant : façade sur l'île (<see cref="VillageFacadeArt"/>), pièce hors de l'île (<see cref="HomeArt"/>)
        /// avec ses habitants debout ; meubles et habitants infranchissables.
        /// </summary>
        private static void BuildVillagerHouse(int index, Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow,
            int lookOverride = -1, Sprite facadeOverride = null, Vector2? footprint = null, float footprintShift = 0f)
        {
            const string folder = "Assets/_Project/Art/Buildings/Hameau";
            PixelArt.EnsureFolder(folder);
            int ppu = VolumeCanvas.PixelsPerUnit;
            int look = lookOverride >= 0 ? lookOverride : VillagerLooks[index % VillagerLooks.Length];
            Sprite facade = facadeOverride != null ? facadeOverride : PixelArt.Save($"{folder}/Maison_{look}_0.png", VillageFacadeArt.House(look), ppu, VillageFacadeArt.Pivot);
            Sprite interior = PixelArt.Save($"{folder}/Maison_{look}_Interieur.png", HomeArt.Interior(look), ppu, Vector2.zero);

            GameObject go = EnsureObject($"Maison d'habitant {index + 1}", null);
            go.transform.position = position;
            SetSprite(go, facade, 10);
            var house = go.GetComponent<VillagerHouseBuilding>();
            if (house == null)
            {
                house = go.AddComponent<VillagerHouseBuilding>();
            }

            var so = new SerializedObject(house);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.FindProperty("_footprint").vector2Value = footprint ?? new Vector2(3.8f, 2.4f);
            so.FindProperty("_footprintShift").floatValue = footprintShift;
            Rect[] furniture = HomeArt.Obstacles(look);
            SerializedProperty furnitureList = so.FindProperty("_furniture");
            furnitureList.arraySize = furniture.Length;
            for (int i = 0; i < furniture.Length; i++) furnitureList.GetArrayElementAtIndex(i).rectValue = furniture[i];
            (string Name, Vector2 Feet)[] residents = HomeArt.Residents(look);
            SerializedProperty residentList = so.FindProperty("_residents");
            residentList.arraySize = residents.Length;
            for (int i = 0; i < residents.Length; i++) residentList.GetArrayElementAtIndex(i).vector2Value = residents[i].Feet;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject($"Maison d'habitant {index + 1} - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;
            // Ce qui bouge dans la pièce (feux, vapeur, bougies ; le chat qui dort) : deux calques qui tournent en boucle.
            foreach ((bool slow, string name, int count, float frameTime) in new[] { (false, "Feux", HomeArt.FastFrames, HomeArt.FastFrameTime), (true, "Chat", HomeArt.SlowFrames, HomeArt.SlowFrameTime) })
            {
                if (HomeArt.Animation(look, slow, 0) == null)
                {
                    Transform oldLayer = room.transform.Find($"Animation - {name}");
                    if (oldLayer != null) Object.DestroyImmediate(oldLayer.gameObject);
                    continue;
                }

                LoopLayer(room.transform, name, $"{folder}/Maison_{look}_{name}", count, frameTime, f => HomeArt.Animation(look, slow, f));
            }

            // Les habitants debout chez eux (« Habitant id ») : leur portrait et leur vie sont posés par VillagerSetup.
            for (int i = 0; i < 4; i++)
            {
                Transform old = room.transform.Find($"Habitant {i + 1}");
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }

            for (int i = 0; i < residents.Length; i++)
            {
                GameObject resident = EnsureObject($"Habitant {VillagerSetup.IdOfRole(residents[i].Name)}", room.transform);
                resident.transform.position = interiorOrigin + residents[i].Feet;
                SetSprite(resident, null, 10);
            }
        }

        /// <summary>Le phare, au pied de sa case : la nuit, sa lanterne s'allume et un faisceau balaie la mer.</summary>
        private static Lighthouse BuildLighthouse(Vector3 position)
        {
            Sprite sprite = PixelArt.Save("Assets/_Project/Art/Buildings/Phare.png", LighthouseFacadeArt.Exterior(), VolumeCanvas.PixelsPerUnit, LighthouseFacadeArt.Pivot);
            GameObject go = EnsureObject("Phare", null);
            go.transform.position = position;
            SetSprite(go, sprite, 10);
            var lighthouse = go.GetComponent<Lighthouse>();
            if (lighthouse == null)
            {
                lighthouse = go.AddComponent<Lighthouse>();
            }

            var so = new SerializedObject(lighthouse);
            so.FindProperty("_lanternOffset").vector2Value = LighthouseFacadeArt.LanternOffset;
            so.FindProperty("_glowMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
            so.ApplyModifiedPropertiesWithoutUndo();
            return lighthouse;
        }

        private static ShopBuilding BuildShop(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            Sprite exterior = PixelArt.Save($"{folder}/Boutique.png", VolumeIslandArt.ShopExterior(), VolumeCanvas.PixelsPerUnit, VolumeIslandArt.ShopPivot);
            Sprite interior = PixelArt.Save($"{folder}/Boutique_Interieur.png", VolumeShopArt.Interior(), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite counter = PixelArt.Save($"{folder}/Boutique_Comptoir.png", VolumeShopArt.Counter(), VolumeCanvas.PixelsPerUnit, VolumeShopArt.CounterPivot);
            Sprite merchant = PixelArt.Save("Assets/_Project/Art/Characters/Marchand.png", ShopArt.Merchant(), TileArt.Size, CharacterArt.Pivot);

            GameObject go = EnsureObject("Boutique", null);
            go.transform.position = position;
            SetSprite(go, exterior, 10);

            var shop = go.GetComponent<ShopBuilding>();
            if (shop == null)
            {
                shop = go.AddComponent<ShopBuilding>();
            }

            var so = new SerializedObject(shop);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.ApplyModifiedPropertiesWithoutUndo();

            // Intérieur : sol et murs, comptoir, marchand (positions calculées par ShopBuilding).
            GameObject room = EnsureObject("Boutique - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol et murs", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -5).spriteSortPoint = SpriteSortPoint.Center;
            LoopLayer(room.transform, "Vivier", $"{folder}/Boutique_Vivier", VolumeShopArt.AnimationFrames, VolumeShopArt.AnimationFrameTime, VolumeShopArt.Animation);

            GameObject counterObject = EnsureObject("Comptoir", room.transform);
            counterObject.transform.position = shop.CounterSpot;
            SetSprite(counterObject, counter, 10);

            GameObject merchantObject = EnsureObject("Marchand", room.transform);
            merchantObject.transform.position = shop.MerchantSpot;
            SetSprite(merchantObject, merchant, 10);

            return shop;
        }

        /// <summary>
        /// L'aquarium : façade au dôme de verre sur l'île, pièce intérieure hors de l'île avec le bassin
        /// (fond, poissons qui nagent, vitre par-dessus).
        /// </summary>
        private static AquariumBuilding BuildAquarium(Vector3 position, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow, FishingController controller)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            Sprite exterior = PixelArt.Save($"{folder}/Aquarium.png", VolumeTownArt.AquariumTower(), VolumeCanvas.PixelsPerUnit, VolumeTownArt.AquariumPivot);   // la tour des bassins
            Sprite interior = PixelArt.Save($"{folder}/Aquarium_Interieur.png", VolumeAquariumHallArt.Interior(), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite glass = PixelArt.Save($"{folder}/Aquarium_Vitre.png", VolumeAquariumHallArt.TankGlass(), VolumeCanvas.PixelsPerUnit, Vector2.zero);

            GameObject go = EnsureObject("Aquarium", null);
            go.transform.position = position;
            SetSprite(go, exterior, 10);

            var aquarium = go.GetComponent<AquariumBuilding>();
            if (aquarium == null)
            {
                aquarium = go.AddComponent<AquariumBuilding>();
            }

            var so = new SerializedObject(aquarium);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_fishing").objectReferenceValue = controller;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.FindProperty("_footprint").vector2Value = new Vector2(11.2f, 5.2f);
            so.FindProperty("_interiorBackground").colorValue = new Color(0.04f, 0.07f, 0.10f);
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject room = EnsureObject("Aquarium - Intérieur", null);
            room.transform.position = interiorOrigin;
            GameObject floor = EnsureObject("Sol, murs et bassin", room.transform);
            floor.transform.localPosition = Vector3.zero;
            SetSprite(floor, interior, -6).spriteSortPoint = SpriteSortPoint.Center;

            // Les poissons nagent entre le fond (-6, plantes du fond -5) et la vitre (-2, plantes de devant et bulles -3).
            GameObject glassObject = EnsureObject("Vitre du bassin", room.transform);
            glassObject.transform.localPosition = Vector3.zero;
            SetSprite(glassObject, glass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle du lac, à droite du grand hall par un passage voûté.
            Color[,] lakeRoomPixels = AquariumLifeArt.LakeRoom();
            AquariumAmazonArt.CloseLeftPassage(lakeRoomPixels); // plus de passage : on change d'étage par l'ascenseur
            Sprite lakeRoom = PixelArt.Save($"{folder}/Aquarium_SalleDuLac.png", VolumeAquariumTankArt.Lake(lakeRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite lakeGlass = PixelArt.Save($"{folder}/Aquarium_SalleDuLac_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumLifeArt.LakeTankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject lakeObject = EnsureObject("Salle du lac", room.transform);
            lakeObject.transform.localPosition = new Vector3(AquariumBuilding.HallWidth, 0f, 0f);
            SetSprite(lakeObject, lakeRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject lakeGlassObject = EnsureObject("Vitre du bassin du lac", room.transform);
            lakeGlassObject.transform.localPosition = new Vector3(AquariumBuilding.HallWidth, 0f, 0f);
            SetSprite(lakeGlassObject, lakeGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle Amazonie, au bout de la salle du lac par un second passage.
            float amazonX = AquariumBuilding.AmazonRoomX - AquariumBuilding.PassageWidth;
            Color[,] amazonRoomPixels = AquariumAmazonArt.AmazonRoom();
            AquariumAmazonArt.CloseLeftPassage(amazonRoomPixels);
            Sprite amazonRoom = PixelArt.Save($"{folder}/Aquarium_SalleAmazonie.png", VolumeAquariumTankArt.Amazon(amazonRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite amazonGlass = PixelArt.Save($"{folder}/Aquarium_SalleAmazonie_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumAmazonArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject amazonObject = EnsureObject("Salle Amazonie", room.transform);
            amazonObject.transform.localPosition = new Vector3(amazonX, 0f, 0f);
            SetSprite(amazonObject, amazonRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject amazonGlassObject = EnsureObject("Vitre du bassin Amazonie", room.transform);
            amazonGlassObject.transform.localPosition = new Vector3(amazonX, 0f, 0f);
            SetSprite(amazonGlassObject, amazonGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle Japon, au bout de la salle Amazonie par un troisième passage.
            float japanX = AquariumBuilding.JapanRoomX - AquariumBuilding.PassageWidth;
            Color[,] japanRoomPixels = AquariumJapanArt.JapanRoom();
            AquariumAmazonArt.CloseLeftPassage(japanRoomPixels);
            Sprite japanRoom = PixelArt.Save($"{folder}/Aquarium_SalleJapon.png", VolumeAquariumTankArt.Japan(japanRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite japanGlass = PixelArt.Save($"{folder}/Aquarium_SalleJapon_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumJapanArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject japanObject = EnsureObject("Salle Japon", room.transform);
            japanObject.transform.localPosition = new Vector3(japanX, 0f, 0f);
            SetSprite(japanObject, japanRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject japanGlassObject = EnsureObject("Vitre du bassin Japon", room.transform);
            japanGlassObject.transform.localPosition = new Vector3(japanX, 0f, 0f);
            SetSprite(japanGlassObject, japanGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle Grande Barrière, au bout de la salle Japon.
            float reefX = AquariumBuilding.ReefRoomX - AquariumBuilding.PassageWidth;
            Color[,] reefRoomPixels = AquariumReefArt.ReefRoom();
            AquariumAmazonArt.CloseLeftPassage(reefRoomPixels);
            Sprite reefRoom = PixelArt.Save($"{folder}/Aquarium_SalleRecif.png", VolumeAquariumTankArt.Reef(reefRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite reefGlass = PixelArt.Save($"{folder}/Aquarium_SalleRecif_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumReefArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject reefObject = EnsureObject("Salle Grande Barrière", room.transform);
            reefObject.transform.localPosition = new Vector3(reefX, 0f, 0f);
            SetSprite(reefObject, reefRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject reefGlassObject = EnsureObject("Vitre du bassin Grande Barrière", room.transform);
            reefGlassObject.transform.localPosition = new Vector3(reefX, 0f, 0f);
            SetSprite(reefGlassObject, reefGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle Maldives, au bout de la salle Grande Barrière.
            float atollX = AquariumBuilding.AtollRoomX - AquariumBuilding.PassageWidth;
            Color[,] atollRoomPixels = AquariumAtollArt.AtollRoom();
            AquariumAmazonArt.CloseLeftPassage(atollRoomPixels);
            Sprite atollRoom = PixelArt.Save($"{folder}/Aquarium_SalleMaldives.png", VolumeAquariumTankArt.Atoll(atollRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite atollGlass = PixelArt.Save($"{folder}/Aquarium_SalleMaldives_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumAtollArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject atollObject = EnsureObject("Salle Maldives", room.transform);
            atollObject.transform.localPosition = new Vector3(atollX, 0f, 0f);
            SetSprite(atollObject, atollRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject atollGlassObject = EnsureObject("Vitre du bassin Maldives", room.transform);
            atollGlassObject.transform.localPosition = new Vector3(atollX, 0f, 0f);
            SetSprite(atollGlassObject, atollGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle Côte des Squelettes, au bout de la salle Maldives.
            float skeletonX = AquariumBuilding.SkeletonRoomX - AquariumBuilding.PassageWidth;
            Color[,] skeletonRoomPixels = AquariumSkeletonArt.SkeletonRoom();
            AquariumAmazonArt.CloseLeftPassage(skeletonRoomPixels);
            Sprite skeletonRoom = PixelArt.Save($"{folder}/Aquarium_SalleSquelettes.png", VolumeAquariumTankArt.Skeleton(skeletonRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite skeletonGlass = PixelArt.Save($"{folder}/Aquarium_SalleSquelettes_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumSkeletonArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject skeletonObject = EnsureObject("Salle Côte des Squelettes", room.transform);
            skeletonObject.transform.localPosition = new Vector3(skeletonX, 0f, 0f);
            SetSprite(skeletonObject, skeletonRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject skeletonGlassObject = EnsureObject("Vitre du bassin Côte des Squelettes", room.transform);
            skeletonGlassObject.transform.localPosition = new Vector3(skeletonX, 0f, 0f);
            SetSprite(skeletonGlassObject, skeletonGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle des fjords de Norvège, au bout de la salle Côte des Squelettes.
            float fjordX = AquariumBuilding.FjordRoomX - AquariumBuilding.PassageWidth;
            Color[,] fjordRoomPixels = AquariumFjordArt.FjordRoom();
            AquariumAmazonArt.CloseLeftPassage(fjordRoomPixels);
            Sprite fjordRoom = PixelArt.Save($"{folder}/Aquarium_SalleFjords.png", VolumeAquariumTankArt.Fjord(fjordRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite fjordGlass = PixelArt.Save($"{folder}/Aquarium_SalleFjords_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumFjordArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject fjordObject = EnsureObject("Salle des fjords", room.transform);
            fjordObject.transform.localPosition = new Vector3(fjordX, 0f, 0f);
            SetSprite(fjordObject, fjordRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject fjordGlassObject = EnsureObject("Vitre du bassin des fjords", room.transform);
            fjordGlassObject.transform.localPosition = new Vector3(fjordX, 0f, 0f);
            SetSprite(fjordGlassObject, fjordGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle de la baie d'Ha Long, au bout de la salle des fjords.
            float haLongX = AquariumBuilding.HaLongRoomX - AquariumBuilding.PassageWidth;
            Color[,] haLongRoomPixels = AquariumHaLongArt.HaLongRoom();
            AquariumAmazonArt.CloseLeftPassage(haLongRoomPixels);
            Sprite haLongRoom = PixelArt.Save($"{folder}/Aquarium_SalleHaLong.png", VolumeAquariumTankArt.HaLong(haLongRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite haLongGlass = PixelArt.Save($"{folder}/Aquarium_SalleHaLong_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumHaLongArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject haLongObject = EnsureObject("Salle de la baie d'Ha Long", room.transform);
            haLongObject.transform.localPosition = new Vector3(haLongX, 0f, 0f);
            SetSprite(haLongObject, haLongRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject haLongGlassObject = EnsureObject("Vitre du bassin de la baie d'Ha Long", room.transform);
            haLongGlassObject.transform.localPosition = new Vector3(haLongX, 0f, 0f);
            SetSprite(haLongGlassObject, haLongGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // Salle de la banquise, au bout de celle de la baie d'Ha Long.
            float iceX = AquariumBuilding.IceRoomX - AquariumBuilding.PassageWidth;
            Color[,] iceRoomPixels = AquariumIceArt.IceRoom();
            AquariumAmazonArt.CloseLeftPassage(iceRoomPixels);
            Sprite iceRoom = PixelArt.Save($"{folder}/Aquarium_SalleBanquise.png", VolumeAquariumTankArt.Ice(iceRoomPixels), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            Sprite iceGlass = PixelArt.Save($"{folder}/Aquarium_SalleBanquise_Vitre.png", VolumeAquariumTankArt.Upscale(AquariumIceArt.TankGlass()), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            GameObject iceObject = EnsureObject("Salle de la banquise", room.transform);
            iceObject.transform.localPosition = new Vector3(iceX, 0f, 0f);
            SetSprite(iceObject, iceRoom, -6).spriteSortPoint = SpriteSortPoint.Center;
            GameObject iceGlassObject = EnsureObject("Vitre du bassin de la banquise", room.transform);
            iceGlassObject.transform.localPosition = new Vector3(iceX, 0f, 0f);
            SetSprite(iceGlassObject, iceGlass, -2).spriteSortPoint = SpriteSortPoint.Center;

            // L'ascenseur de chaque étage est dans le mur du bas, qu'on ne voit pas : un tapis contre ce mur indique sa
            // porte, comme le paillasson de sortie (la 2e colonne à méduses du hall a disparu).
            Transform oldColumn = room.transform.Find("Colonne à méduses 2");
            if (oldColumn != null)
            {
                Object.DestroyImmediate(oldColumn.gameObject);
            }

            Sprite liftMat = PixelArt.Save($"{folder}/Aquarium_Tapis_Ascenseur.png", ElevatorArt.Mat(), TileArt.Size, new Vector2(0.5f, 0f));
            for (int i = 0; i < AquariumBuilding.ElevatorSpots.Length; i++)
            {
                GameObject lift = EnsureObject($"Ascenseur {i}", room.transform);
                lift.transform.position = interiorOrigin + AquariumBuilding.ElevatorSpots[i];
                SetSprite(lift, liftMat, -5).spriteSortPoint = SpriteSortPoint.Pivot;
            }

            // Mobilier de la salle (triés par les pieds, comme le joueur) : colonnes à méduses et bancs.
            Sprite column = PixelArt.Save($"{folder}/Aquarium_Colonne_Meduses.png", AquariumArt.JellyfishColumnV2(), TileArt.Size, new Vector2(0.5f, 0f));
            Sprite columnGlass = PixelArt.Save($"{folder}/Aquarium_Colonne_Meduses_Vitre.png", AquariumArt.JellyfishColumnGlass(), TileArt.Size, new Vector2(0.5f, 0f));
            Sprite bench = PixelArt.Save($"{folder}/Aquarium_Banc.png", VolumeAquariumHallArt.Bench(), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0f));
            for (int i = 0; i < AquariumBuilding.JellyfishColumns.Length; i++)
            {
                GameObject item = EnsureObject($"Colonne à méduses {i + 1}", room.transform);
                item.transform.position = interiorOrigin + AquariumBuilding.JellyfishColumns[i];
                // Groupe de tri : colonne (0), méduses et bulles (1), vitre (2), triés ensemble avec le joueur par le pied.
                SetSprite(item, column, 0);
                var group = item.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (group == null)
                {
                    group = item.AddComponent<UnityEngine.Rendering.SortingGroup>();
                }

                group.sortingOrder = 10;
                GameObject glassFront = EnsureObject("Vitre", item.transform);
                glassFront.transform.localPosition = Vector3.zero;
                SetSprite(glassFront, columnGlass, 2);
            }

            for (int i = 0; i < AquariumBuilding.Benches.Length; i++)
            {
                GameObject item = EnsureObject($"Banc {i + 1}", room.transform);
                item.transform.position = interiorOrigin + AquariumBuilding.Benches[i];
                SetSprite(item, bench, 10);
            }

            // Mobilier propre à chaque salle (barque et rondins au lac, pirogue et plantes en Amazonie, jardin zen au Japon).
            var furniture = new List<Rect>();
            Transform roomTransform = room.transform;
            void Furnish(string roomName, AquariumRoomLayout.Prop[] props, float roomX)
            {
                for (int i = 0; i < props.Length; i++)
                {
                    AquariumRoomLayout.Prop prop = props[i];
                    string file = $"{folder}/Aquarium/Meuble_{roomName}_{i + 1}.png";
                    Sprite sprite = PixelArt.Save(file, prop.Draw(), TileArt.Size, new Vector2(0.5f, 0f));
                    GameObject item = EnsureObject($"{prop.Name} ({roomName} {i + 1})", roomTransform);
                    item.transform.position = interiorOrigin + new Vector2(roomX, 0f) + prop.Foot;
                    SetSprite(item, sprite, 10);
                    furniture.Add(new Rect(roomX + prop.Foot.x - prop.Size.x * 0.5f, prop.Foot.y - 0.1f, prop.Size.x, prop.Size.y));
                }
            }

            Furnish("Lac", AquariumRoomLayout.Lake, AquariumBuilding.LakeRoomX);
            Furnish("Amazonie", AquariumRoomLayout.Amazon, AquariumBuilding.AmazonRoomX);
            Furnish("Japon", AquariumRoomLayout.Japan, AquariumBuilding.JapanRoomX);
            Furnish("Recif", AquariumRoomLayout.Reef, AquariumBuilding.ReefRoomX);
            Furnish("Maldives", AquariumRoomLayout.Atoll, AquariumBuilding.AtollRoomX);
            Furnish("Squelettes", AquariumRoomLayout.Skeleton, AquariumBuilding.SkeletonRoomX);
            Furnish("Fjords", AquariumRoomLayout.Fjord, AquariumBuilding.FjordRoomX);
            Furnish("HaLong", AquariumRoomLayout.HaLong, AquariumBuilding.HaLongRoomX);
            Furnish("Banquise", AquariumRoomLayout.Ice, AquariumBuilding.IceRoomX);
            var furnitureSo = new SerializedObject(aquarium);
            SerializedProperty furnitureList = furnitureSo.FindProperty("_furniture");
            furnitureList.arraySize = furniture.Count;
            for (int i = 0; i < furniture.Count; i++)
            {
                furnitureList.GetArrayElementAtIndex(i).rectValue = furniture[i];
            }

            furnitureSo.ApplyModifiedPropertiesWithoutUndo();
            // Les anciens bancs des autres salles (il n'en reste que dans le grand hall).
            for (int i = AquariumBuilding.Benches.Length; i < 8; i++)
            {
                Transform old = room.transform.Find($"Banc {i + 1}");
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }

            // Un bassin par zone : les espèces du lagon dans le grand hall, celles du lac dans la salle du lac.
            var mahana = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/IleMahana.asset");
            var annecy = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/LacAnnecy.asset");
            BuildTank(room.transform, "Poissons du bassin", aquarium, mahana, AquariumBuilding.HallTank);
            BuildTank(room.transform, "Poissons du bassin du lac", aquarium, annecy, AquariumBuilding.LakeTank);
            var amazon = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/FleuveAmazone.asset");
            BuildTank(room.transform, "Poissons du bassin Amazonie", aquarium, amazon, AquariumBuilding.AmazonTank);
            var japan = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/BaieJaponaise.asset");
            BuildTank(room.transform, "Poissons du bassin Japon", aquarium, japan, AquariumBuilding.JapanTank);
            var reefZone = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/GrandeBarriere.asset");
            BuildTank(room.transform, "Poissons du bassin Grande Barrière", aquarium, reefZone, AquariumBuilding.ReefTank);
            var atollZone = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/Maldives.asset");
            BuildTank(room.transform, "Poissons du bassin Maldives", aquarium, atollZone, AquariumBuilding.AtollTank);
            var skeletonZone = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/CoteDesSquelettes.asset");
            BuildTank(room.transform, "Poissons du bassin Côte des Squelettes", aquarium, skeletonZone, AquariumBuilding.SkeletonTank);
            var fjordZone = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/FjordsNorvege.asset");
            BuildTank(room.transform, "Poissons du bassin des fjords", aquarium, fjordZone, AquariumBuilding.FjordTank);
            var haLongZone = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/BaieHaLong.asset");
            BuildTank(room.transform, "Poissons du bassin de la baie d'Ha Long", aquarium, haLongZone, AquariumBuilding.HaLongTank);
            var iceZone = AssetDatabase.LoadAssetAtPath<FishingZone>("Assets/_Project/Data/Zones/Banquise.asset");
            BuildTank(room.transform, "Poissons du bassin de la banquise", aquarium, iceZone, AquariumBuilding.IceTank);

            BuildTankLife(room.transform, aquarium, folder);
            // Visiteurs mis de côté pour l'instant (AquariumVisitors et BuildVisitors restent prêts à resservir).
            Transform oldVisitors = room.transform.Find("Visiteurs");
            if (oldVisitors != null)
            {
                Object.DestroyImmediate(oldVisitors.gameObject);
            }
            return aquarium;
        }

        private static void BuildTank(Transform room, string name, AquariumBuilding aquarium, FishingZone zone, Rect area)
        {
            GameObject fishObject = EnsureObject(name, room);
            fishObject.transform.localPosition = Vector3.zero;
            var tank = fishObject.GetComponent<AquariumTank>();
            if (tank == null)
            {
                tank = fishObject.AddComponent<AquariumTank>();
            }

            var tankSo = new SerializedObject(tank);
            tankSo.FindProperty("_building").objectReferenceValue = aquarium;
            tankSo.FindProperty("_zone").objectReferenceValue = zone;
            tankSo.FindProperty("_area").rectValue = area;
            tankSo.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Vie des deux bassins : plantes qui ondulent, bulles, rayons, bancs de petits poissons, reflets, méduses.</summary>
        private static void BuildTankLife(Transform room, AquariumBuilding aquarium, string folder)
        {
            Sprite[] Frames(string name, int count, System.Func<int, Color[,]> draw, Vector2 pivot)
            {
                var sprites = new Sprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = PixelArt.Save($"{folder}/Aquarium/{name}_{i}.png", draw(i), TileArt.Size, pivot);
                }

                return sprites;
            }

            var bottom = new Vector2(0.5f, 0f);
            var center = new Vector2(0.5f, 0.5f);
            Sprite bubble = PixelArt.Save($"{folder}/Aquarium/Bulle.png", AquariumLifeArt.Bubble(), TileArt.Size, center);
            Sprite ray = PixelArt.Save($"{folder}/Aquarium/Rayon.png", AquariumLifeArt.LightRay(), TileArt.Size, center);

            // Lagon : laminaires dorées, herbiers verts devant, anthias orange en bancs, reflets turquoise, méduses.
            Sprite[] kelp = Frames("Laminaire", 3, f => AquariumLifeArt.Plant(f, 16, 46, 2, new Color(0.56f, 0.60f, 0.22f), new Color(0.40f, 0.44f, 0.16f), new Color(0.74f, 0.74f, 0.36f), true, 3), bottom);
            Sprite[] seagrass = Frames("Herbier", 3, f => AquariumLifeArt.Plant(f, 18, 20, 5, new Color(0.30f, 0.72f, 0.42f), new Color(0.18f, 0.52f, 0.30f), new Color(0.56f, 0.86f, 0.56f), false, 7), bottom);
            Sprite[] anthias = Frames("Anthias", 2, f => AquariumLifeArt.TinyFish(f, new Color(1f, 0.52f, 0.30f), new Color(1f, 0.78f, 0.62f), new Color(0.96f, 0.36f, 0.50f)), center);
            Sprite[] lagoonCaustics = Frames("Reflets_Lagon", 3, f => AquariumLifeArt.Caustics(f, new Color(0.70f, 0.95f, 1f)), center);
            var columns = new Transform[AquariumBuilding.JellyfishColumns.Length];
            for (int i = 0; i < columns.Length; i++)
            {
                columns[i] = room.Find($"Colonne à méduses {i + 1}");
            }

            Sprite[][] jelly =
            {
                Frames("Meduse_Aurelie", 3, f => AquariumLifeArt.JellyDetailed(f, 0), center),
                Frames("Meduse_Pelagie", 3, f => AquariumLifeArt.JellyDetailed(f, 1), center),
                Frames("Meduse_Mauve", 3, f => AquariumLifeArt.JellyDetailed(f, 2), center),
            };
            BuildLife(room, "Vie du bassin", aquarium, AquariumBuilding.HallTank, 11, new[] { (kelp, 7, false), (seagrass, 6, true) },
                bubble, 4, ray, 4, anthias, 2, 8, lagoonCaustics, jelly, columns);

            // Lac : potamots, élodées devant, vairons argentés, reflets verts.
            Sprite[] pondweed = Frames("Potamot", 3, f => AquariumLifeArt.Plant(f, 16, 44, 2, new Color(0.36f, 0.54f, 0.24f), new Color(0.24f, 0.38f, 0.16f), new Color(0.52f, 0.68f, 0.32f), true, 11), bottom);
            Sprite[] elodea = Frames("Elodee", 3, f => AquariumLifeArt.Plant(f, 18, 24, 4, new Color(0.20f, 0.46f, 0.24f), new Color(0.12f, 0.32f, 0.16f), new Color(0.36f, 0.62f, 0.34f), false, 13), bottom);
            Sprite[] minnow = Frames("Vairon", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.56f, 0.58f, 0.46f), new Color(0.86f, 0.86f, 0.80f), new Color(0.80f, 0.40f, 0.30f)), center);
            Sprite[] lakeCaustics = Frames("Reflets_Lac", 3, f => AquariumLifeArt.Caustics(f, new Color(0.75f, 1f, 0.82f)), center);
            BuildLife(room, "Vie du bassin du lac", aquarium, AquariumBuilding.LakeTank, 23, new[] { (pondweed, 6, false), (elodea, 5, true) },
                bubble, 3, ray, 3, minnow, 2, 9, lakeCaustics, new Sprite[0][], new Transform[0]);

            // Amazonie : plantes épées, cabombas devant, bancs de néons cardinaux (rouge et bleu), reflets dorés.
            Sprite[] sword = Frames("PlanteEpee", 3, f => AquariumLifeArt.Plant(f, 18, 34, 4, new Color(0.30f, 0.54f, 0.22f), new Color(0.18f, 0.36f, 0.14f), new Color(0.46f, 0.68f, 0.30f), true, 17), bottom);
            Sprite[] cabomba = Frames("Cabomba", 3, f => AquariumLifeArt.Plant(f, 16, 26, 4, new Color(0.40f, 0.60f, 0.20f), new Color(0.26f, 0.42f, 0.12f), new Color(0.60f, 0.76f, 0.30f), false, 19), bottom);
            Sprite[] tetra = Frames("NeonCardinal", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.20f, 0.70f, 0.96f), new Color(0.92f, 0.20f, 0.16f), new Color(0.80f, 0.86f, 0.90f)), center);
            Sprite[] amazonCaustics = Frames("Reflets_Amazonie", 3, f => AquariumLifeArt.Caustics(f, new Color(1f, 0.86f, 0.56f)), center);
            BuildLife(room, "Vie du bassin Amazonie", aquarium, AquariumBuilding.AmazonTank, 37, new[] { (sword, 6, false), (cabomba, 5, true) },
                bubble, 3, ray, 3, tetra, 3, 10, amazonCaustics, new Sprite[0][], new Transform[0]);

            // Japon : laminaires brunes, ulves vertes devant, bancs de petits chinchards argentés, reflets bleus.
            Sprite[] kombu = Frames("Kombu", 3, f => AquariumLifeArt.Plant(f, 16, 46, 2, new Color(0.50f, 0.40f, 0.16f), new Color(0.34f, 0.26f, 0.10f), new Color(0.64f, 0.54f, 0.24f), true, 23), bottom);
            Sprite[] ulva = Frames("Ulve", 3, f => AquariumLifeArt.Plant(f, 18, 20, 4, new Color(0.40f, 0.70f, 0.30f), new Color(0.26f, 0.50f, 0.20f), new Color(0.60f, 0.84f, 0.44f), true, 29), bottom);
            Sprite[] sardine = Frames("Sardine", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.40f, 0.56f, 0.70f), new Color(0.90f, 0.92f, 0.94f), new Color(0.60f, 0.70f, 0.76f)), center);
            Sprite[] japanCaustics = Frames("Reflets_Japon", 3, f => AquariumLifeArt.Caustics(f, new Color(0.70f, 0.88f, 1f)), center);
            BuildLife(room, "Vie du bassin Japon", aquarium, AquariumBuilding.JapanTank, 41, new[] { (kombu, 6, false), (ulva, 5, true) },
                bubble, 4, ray, 4, sardine, 3, 12, japanCaustics, new Sprite[0][], new Transform[0]);

            // Grande Barrière : coraux mous roses, herbiers devant, bancs de demoiselles bleues, reflets turquoise.
            Sprite[] softCoral = Frames("CorailMou", 3, f => AquariumLifeArt.Plant(f, 16, 30, 5, new Color(0.94f, 0.56f, 0.70f), new Color(0.74f, 0.36f, 0.52f), new Color(1f, 0.80f, 0.88f), false, 31), bottom);
            Sprite[] reefGrass = Frames("HerbierRecif", 3, f => AquariumLifeArt.Plant(f, 18, 18, 5, new Color(0.40f, 0.76f, 0.46f), new Color(0.24f, 0.56f, 0.32f), new Color(0.62f, 0.90f, 0.62f), false, 37), bottom);
            Sprite[] chromis = Frames("Demoiselle", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.24f, 0.52f, 0.96f), new Color(0.56f, 0.80f, 1f), new Color(0.18f, 0.36f, 0.80f)), center);
            Sprite[] reefCaustics = Frames("Reflets_Recif", 3, f => AquariumLifeArt.Caustics(f, new Color(0.70f, 1f, 1f)), center);
            BuildLife(room, "Vie du bassin Grande Barrière", aquarium, AquariumBuilding.ReefTank, 47, new[] { (softCoral, 6, false), (reefGrass, 5, true) },
                bubble, 4, ray, 5, chromis, 3, 12, reefCaustics, new Sprite[0][], new Transform[0]);

            // Maldives : gorgones orange en éventail, herbiers devant, bancs d'anthias orange, reflets bleu vif.
            Sprite[] seaFan = Frames("Gorgone", 3, f => AquariumLifeArt.Plant(f, 18, 34, 4, new Color(0.96f, 0.52f, 0.24f), new Color(0.74f, 0.32f, 0.14f), new Color(1f, 0.76f, 0.46f), false, 43), bottom);
            Sprite[] atollGrass = Frames("HerbierAtoll", 3, f => AquariumLifeArt.Plant(f, 18, 16, 5, new Color(0.36f, 0.72f, 0.50f), new Color(0.22f, 0.52f, 0.36f), new Color(0.58f, 0.88f, 0.66f), false, 53), bottom);
            Sprite[] orangeAnthias = Frames("Anthias_Maldives", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.98f, 0.52f, 0.30f), new Color(1f, 0.80f, 0.60f), new Color(0.86f, 0.36f, 0.50f)), center);
            Sprite[] atollCaustics = Frames("Reflets_Maldives", 3, f => AquariumLifeArt.Caustics(f, new Color(0.62f, 0.90f, 1f)), center);
            BuildLife(room, "Vie du bassin Maldives", aquarium, AquariumBuilding.AtollTank, 59, new[] { (seaFan, 6, false), (atollGrass, 5, true) },
                bubble, 4, ray, 5, orangeAnthias, 3, 12, atollCaustics, new Sprite[0][], new Transform[0]);

            // Côte des Squelettes : kelp brun qui ondule, algues rouges devant, bancs de pilchards argentés, reflets pâles.
            Sprite[] kelpBrown = Frames("KelpSquelettes", 3, f => AquariumLifeArt.Plant(f, 18, 40, 4, new Color(0.40f, 0.34f, 0.16f), new Color(0.26f, 0.22f, 0.10f), new Color(0.56f, 0.48f, 0.24f), false, 61), bottom);
            Sprite[] redWeed = Frames("AlgueRougeSquelettes", 3, f => AquariumLifeArt.Plant(f, 18, 14, 5, new Color(0.52f, 0.20f, 0.18f), new Color(0.34f, 0.12f, 0.12f), new Color(0.70f, 0.32f, 0.28f), false, 67), bottom);
            Sprite[] pilchards = Frames("Pilchards_Squelettes", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.62f, 0.70f, 0.76f), new Color(0.88f, 0.92f, 0.94f), new Color(0.30f, 0.40f, 0.48f)), center);
            Sprite[] paleCaustics = Frames("Reflets_Squelettes", 3, f => AquariumLifeArt.Caustics(f, new Color(0.62f, 0.70f, 0.68f)), center);
            BuildLife(room, "Vie du bassin Côte des Squelettes", aquarium, AquariumBuilding.SkeletonTank, 71, new[] { (kelpBrown, 6, false), (redWeed, 5, true) },
                bubble, 3, ray, 2, pilchards, 4, 14, paleCaustics, new Sprite[0][], new Transform[0]);
            Sprite[] herring = Frames("Harengs_Fjords", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.56f, 0.66f, 0.76f), new Color(0.90f, 0.94f, 0.96f), new Color(0.24f, 0.36f, 0.48f)), center);
            Sprite[] coldCaustics = Frames("Reflets_Fjords", 3, f => AquariumLifeArt.Caustics(f, new Color(0.56f, 0.70f, 0.76f)), center);
            BuildLife(room, "Vie du bassin des fjords", aquarium, AquariumBuilding.FjordTank, 83, new[] { (kelpBrown, 7, false), (redWeed, 4, true) },
                bubble, 3, ray, 2, herring, 4, 16, coldCaustics, new Sprite[0][], new Transform[0]);

            // Baie d'Ha Long : herbiers verts, bancs d'anchois argentés, reflets émeraude.
            Sprite[] bayGrass = Frames("HerbierHaLong", 3, f => AquariumLifeArt.Plant(f, 18, 22, 5, new Color(0.34f, 0.60f, 0.30f), new Color(0.20f, 0.42f, 0.20f), new Color(0.56f, 0.80f, 0.46f), false, 89), bottom);
            Sprite[] anchovies = Frames("Anchois_HaLong", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.70f, 0.78f, 0.76f), new Color(0.92f, 0.96f, 0.94f), new Color(0.30f, 0.46f, 0.44f)), center);
            Sprite[] emeraldCaustics = Frames("Reflets_HaLong", 3, f => AquariumLifeArt.Caustics(f, new Color(0.56f, 0.92f, 0.78f)), center);
            BuildLife(room, "Vie du bassin de la baie d'Ha Long", aquarium, AquariumBuilding.HaLongTank, 97, new[] { (bayGrass, 6, false), (redWeed, 3, true) },
                bubble, 3, ray, 3, anchovies, 4, 14, emeraldCaustics, new Sprite[0][], new Transform[0]);

            // Banquise : laminaires brunes, petits capelans argentés, reflets froids sous la glace.
            Sprite[] capelins = Frames("Capelans_Banquise", 2, f => AquariumLifeArt.TinyFish(f, new Color(0.40f, 0.56f, 0.50f), new Color(0.88f, 0.92f, 0.94f), new Color(0.22f, 0.34f, 0.32f)), center);
            Sprite[] iceCaustics = Frames("Reflets_Banquise", 3, f => AquariumLifeArt.Caustics(f, new Color(0.70f, 0.84f, 0.96f)), center);
            BuildLife(room, "Vie du bassin de la banquise", aquarium, AquariumBuilding.IceTank, 101, new[] { (kelpBrown, 6, false), (redWeed, 2, true) },
                bubble, 3, ray, 1, capelins, 4, 14, iceCaustics, new Sprite[0][], new Transform[0]);
        }

        private static void BuildLife(Transform room, string name, AquariumBuilding aquarium, Rect area, int seed,
            (Sprite[] frames, int count, bool front)[] plants, Sprite bubble, int bubbleSources, Sprite ray, int rays,
            Sprite[] school, int schools, int schoolSize, Sprite[] caustics, Sprite[][] jellyLooks, Transform[] jellyColumns)
        {
            GameObject go = EnsureObject(name, room);
            go.transform.localPosition = Vector3.zero;
            var life = go.GetComponent<TankLife>();
            if (life == null)
            {
                life = go.AddComponent<TankLife>();
            }

            var so = new SerializedObject(life);
            so.FindProperty("_building").objectReferenceValue = aquarium;
            so.FindProperty("_area").rectValue = area;
            so.FindProperty("_seed").intValue = seed;
            SerializedProperty plantList = so.FindProperty("_plants");
            plantList.arraySize = plants.Length;
            for (int i = 0; i < plants.Length; i++)
            {
                SerializedProperty entry = plantList.GetArrayElementAtIndex(i);
                SetSprites(entry.FindPropertyRelative("Frames"), plants[i].frames);
                entry.FindPropertyRelative("Count").intValue = plants[i].count;
                entry.FindPropertyRelative("Front").boolValue = plants[i].front;
            }

            so.FindProperty("_bubble").objectReferenceValue = bubble;
            so.FindProperty("_bubbleSources").intValue = bubbleSources;
            so.FindProperty("_ray").objectReferenceValue = ray;
            so.FindProperty("_rays").intValue = rays;
            SetSprites(so.FindProperty("_school"), school);
            so.FindProperty("_schools").intValue = schools;
            so.FindProperty("_schoolSize").intValue = schoolSize;
            SetSprites(so.FindProperty("_caustics"), caustics);
            SerializedProperty looks = so.FindProperty("_jellyLooks");
            looks.arraySize = jellyLooks.Length;
            for (int i = 0; i < jellyLooks.Length; i++)
            {
                SetSprites(looks.GetArrayElementAtIndex(i).FindPropertyRelative("Frames"), jellyLooks[i]);
            }

            SerializedProperty columnList = so.FindProperty("_jellyColumns");
            columnList.arraySize = jellyColumns.Length;
            for (int i = 0; i < jellyColumns.Length; i++)
            {
                columnList.GetArrayElementAtIndex(i).objectReferenceValue = jellyColumns[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Visiteurs : le pêcheur recoloré en trois tenues, qui se promènent devant les deux bassins.</summary>
        private static void BuildVisitors(Transform room, AquariumBuilding aquarium)
        {
            const string characters = "Assets/_Project/Art/Characters";
            (float shirt, float shorts, float sat, float value)[] outfits =
            {
                (0.98f, 0.62f, 0.6f, 0.5f),   // chemise rouge, short bleu marine
                (0.14f, 0.33f, 0.7f, 0.8f),   // chemise jaune, short vert
                (0.78f, 0.10f, 0.35f, 1.0f),  // chemise violette, short beige
            };
            string[] directions = { "Bas", "Haut", "Gauche", "Droite" };
            string[] fields = { "Down", "Up", "Left", "Right" };

            GameObject go = EnsureObject("Visiteurs", room);
            go.transform.localPosition = Vector3.zero;
            var visitors = go.GetComponent<AquariumVisitors>();
            if (visitors == null)
            {
                visitors = go.AddComponent<AquariumVisitors>();
            }

            var so = new SerializedObject(visitors);
            so.FindProperty("_building").objectReferenceValue = aquarium;
            SerializedProperty looks = so.FindProperty("_looks");
            looks.arraySize = outfits.Length;
            for (int o = 0; o < outfits.Length; o++)
            {
                SerializedProperty look = looks.GetArrayElementAtIndex(o);
                for (int d = 0; d < directions.Length; d++)
                {
                    var sprites = new Sprite[3];
                    for (int f = 0; f < 3; f++)
                    {
                        Color[,] pixels = AquariumLifeArt.Visitor($"{characters}/Pecheur_{directions[d]}_{f}.png", outfits[o].shirt, outfits[o].shorts, outfits[o].sat, outfits[o].value);
                        sprites[f] = PixelArt.Save($"{characters}/Visiteur{o + 1}_{directions[d]}_{f}.png", pixels, TileArt.Size, CharacterArt.Pivot);
                    }

                    SetSprites(look.FindPropertyRelative(fields[d]), sprites);
                }
            }

            SerializedProperty rooms = so.FindProperty("_rooms");
            rooms.arraySize = 2;
            rooms.GetArrayElementAtIndex(0).FindPropertyRelative("Span").vector2Value = new Vector2(3.5f, AquariumBuilding.HallWidth - 3.5f);
            rooms.GetArrayElementAtIndex(1).FindPropertyRelative("Span").vector2Value = new Vector2(AquariumBuilding.LakeRoomX + 3f, AquariumBuilding.InteriorWidth - 3f);
            rooms.GetArrayElementAtIndex(0).FindPropertyRelative("Lane").floatValue = 8.9f;
            rooms.GetArrayElementAtIndex(1).FindPropertyRelative("Lane").floatValue = 8.9f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Calque animé d'une pièce (« Animation - <paramref name="name"/> », de la taille de la pièce, posé juste au-dessus
        /// du sol) : ses <paramref name="count"/> images, dessinées par <paramref name="draw"/>, sont enregistrées en
        /// <c>{pathPrefix}_{n}.png</c> et défilent en boucle (<see cref="SpriteLoop"/>).
        /// </summary>
        private static void LoopLayer(Transform room, string name, string pathPrefix, int count, float frameTime, System.Func<int, Color[,]> draw)
        {
            var frames = new Sprite[count];
            for (int f = 0; f < count; f++)
            {
                frames[f] = PixelArt.Save($"{pathPrefix}_{f}.png", draw(f), VolumeCanvas.PixelsPerUnit, Vector2.zero);
            }

            GameObject layer = EnsureObject($"Animation - {name}", room);
            layer.transform.localPosition = Vector3.zero;
            SetSprite(layer, frames[0], -4).spriteSortPoint = SpriteSortPoint.Center;
            var loop = layer.GetComponent<SpriteLoop>();
            if (loop == null) loop = layer.AddComponent<SpriteLoop>();
            var loopSo = new SerializedObject(loop);
            SerializedProperty loopFrames = loopSo.FindProperty("_frames");
            loopFrames.arraySize = count;
            for (int f = 0; f < count; f++) loopFrames.GetArrayElementAtIndex(f).objectReferenceValue = frames[f];
            loopSo.FindProperty("_frameTime").floatValue = frameTime;
            loopSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject EnsureObject(string name, Transform parent)
        {
            Transform existing = parent != null ? parent.Find(name) : GameObject.Find(name)?.transform;
            if (existing != null)
            {
                return existing.gameObject;
            }

            var go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }

            return go;
        }

        private static SpriteRenderer SetSprite(GameObject go, Sprite sprite, int sortingOrder)
        {
            var renderer = go.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = go.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return renderer;
        }

        private static TileSet CreateTiles()
        {
            var set = new TileSet
            {
                Deep = new Tile[2],
                Shallow = new Tile[2],
                Sand = new Tile[3],
                Grass = new Tile[3],
            };

            for (int i = 0; i < 2; i++)
            {
                set.Deep[i] = SaveAnimatedWater($"Eau_{i}", f => VolumeGroundArt.DeepWater(i, f));
                // Le lagon est dessiné par les transitions : sa tuile logique a l'aspect du large en dessous.
                set.Shallow[i] = SaveAnimatedWater($"Lagon_{i}", f => VolumeGroundArt.DeepWater(i, f)); // tuile distincte : couleur du lagon sur la minimap
            }

            for (int i = 0; i < 3; i++)
            {
                set.Sand[i] = SaveTile($"Sable_{i}", VolumeGroundArt.Sand(i), Vector2.one * 0.5f, VolumeGroundArt.Size);
                set.Grass[i] = SaveTile($"Herbe_{i}", VolumeGroundArt.Grass(i), Vector2.one * 0.5f, VolumeGroundArt.Size);
            }

            set.Palm = SaveTile("Cocotier", VolumeIslandArt.Palm(), VolumeIslandArt.PalmPivot, VolumeCanvas.PixelsPerUnit);

            // Transitions arrondies (sol en volume, 32 px par case : VolumeGroundArt).
            var lagoon = new TransitionArt.Style
            {
                Fill = VolumeGroundArt.Lagoon(0),
                Fade = 0.48f, InnerFade = 0.15f, // le lagon s'efface en transparence dans l'eau intermédiaire
            };
            var sand = new TransitionArt.Style
            {
                Fill = VolumeGroundArt.Sand(0),
                InnerBand = 0.07f, InnerColor = new Color(0.84f, 0.74f, 0.54f), InnerBlend = 1f, // sable mouillé
                OuterBand = 0.07f, OuterColor = new Color(0.95f, 0.99f, 0.99f), DitherOuter = false,  // écume
            };
            var grass = new TransitionArt.Style
            {
                Fill = VolumeGroundArt.Grass(0),
                InnerBand = 0.06f, InnerColor = new Color(0.24f, 0.50f, 0.24f), InnerBlend = 1f,      // lisière
                OuterBand = 0.06f, OuterColor = new Color(0.40f, 0.68f, 0.34f), DitherOuter = true,   // brins
            };

            // Eau intermédiaire : teinte du lagon tirée vers le large, à demi transparente, qui s'efface sur une case.
            var midWater = new TransitionArt.Style { Fill = VolumeGroundArt.MidWater(), Fade = 0.48f, InnerFade = 0.48f, MaxAlpha = 0.6f };
            set.MidWaterEdges = SaveEdges("EauMoyenne", midWater);
            set.MidWaterFull = new[] { set.MidWaterEdges[15], set.MidWaterEdges[15] };
            set.LagoonEdges = SaveEdges("Lagon", lagoon);
            set.SandEdges = SaveEdges("Sable", sand);
            set.GrassEdges = SaveEdges("Herbe", grass);

            set.LagoonFull = new[] { set.LagoonEdges[15], SaveTile("Bords/Lagon_15b", VolumeGroundArt.Lagoon(1), Vector2.one * 0.5f, VolumeGroundArt.Size) };
            set.SandFull = new[]
            {
                set.SandEdges[15],
                SaveTile("Bords/Sable_15b", VolumeGroundArt.Sand(1), Vector2.one * 0.5f, VolumeGroundArt.Size),
                SaveTile("Bords/Sable_15c", VolumeGroundArt.Sand(2), Vector2.one * 0.5f, VolumeGroundArt.Size),
            };
            set.GrassFull = new[]
            {
                set.GrassEdges[15],
                SaveTile("Bords/Herbe_15b", VolumeGroundArt.Grass(1), Vector2.one * 0.5f, VolumeGroundArt.Size),
                SaveTile("Bords/Herbe_15c", VolumeGroundArt.Grass(2), Vector2.one * 0.5f, VolumeGroundArt.Size),
            };

            var paving = new TransitionArt.Style
            {
                Fill = VolumeGroundArt.Paving(0),
                InnerBand = 0.07f, InnerColor = new Color(0.58f, 0.54f, 0.47f), InnerBlend = 1f,         // bordure de pierres
                OuterBand = 0.06f, OuterColor = new Color(0.36f, 0.56f, 0.28f), DitherOuter = true,    // herbe foulée
            };
            set.PavingEdges = SaveEdges("Paves", paving);
            // Pavés propres presque partout ; quelques brins d'herbe entre les pierres, rarement (5 %).
            Tile pavingGrassy = SaveTile("Bords/Paves_15b", VolumeGroundArt.Paving(1), Vector2.one * 0.5f, VolumeGroundArt.Size);
            set.PavingFull = new[] { set.PavingEdges[15], set.PavingEdges[15], pavingGrassy };

            CreateDecorTiles(set);
            return set;
        }

        /// <summary>Les 16 tuiles de transition d'une matière (masque 0 = vide, pas de tuile).</summary>
        private static Tile[] SaveEdges(string name, TransitionArt.Style style)
        {
            var tiles = new Tile[16];
            for (int mask = 1; mask < 16; mask++)
            {
                tiles[mask] = SaveTile($"Bords/{name}_{mask:00}", TransitionArt.Build(mask, style), Vector2.one * 0.5f, style.Fill.GetLength(0));
            }

            return tiles;
        }

        /// <summary>
        /// Remplit une couche en double grille : la tuile (x, y) couvre les centres des cases (x, y) à (x+1, y+1).
        /// La Tilemap est décalée d'une demi-case pour que ses coins tombent sur les centres des cases logiques.
        /// </summary>
        private static void FillDualLayer(Tilemap layer, BoundsInt bounds, int width, int height,
            System.Func<int, int, bool> isSet, Tile[] edges, Tile[] fullVariants, int seed, bool clear = true)
        {
            if (clear)
            {
                layer.ClearAllTiles();
            }

            layer.transform.localPosition = new Vector3(0.5f, 0.5f, 0f);

            bool At(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && isSet(x, y);

            for (int x = -1; x < width; x++)
            {
                for (int y = -1; y < height; y++)
                {
                    int mask = SmoothTerrain.Mask(At(x, y), At(x + 1, y), At(x, y + 1), At(x + 1, y + 1));
                    if (mask == 0)
                    {
                        continue;
                    }

                    Tile tile = edges[mask];
                    if (mask == 15)
                    {
                        float hash = IslandGenerator.CellHash(x, y, seed);
                        int variant = fullVariants.Length == 3
                            ? (hash < 0.9f ? 0 : hash < 0.95f ? 1 : 2)
                            : (hash < 0.5f ? 0 : 1);
                        tile = fullVariants[variant];
                    }

                    layer.SetTile(new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0), tile);
                }
            }
        }

        /// <summary>Crée la tuile et (re)dessine son image (provisoire : régénérée à chaque lancement).</summary>
        /// <summary>
        /// Tuiles de décor (Tilemap « Décor », tri individuel comme le joueur). Le pivot place le pied de l'objet
        /// dans la case : haies, tonneaux et caisses sont remontés contre le mur du bâtiment juste derrière.
        /// </summary>
        private static void CreateDecorTiles(TileSet set)
        {
            // Décor en volume (32 px par case) : même taille à l'écran que les anciens dessins à 16 px ; le bas du dessin est à
            // « baseFromCenter » cases sous (+) ou au-dessus (-) du centre de la case.
            Tile Volume(string name, Color[,] pixels, float baseFromCenter)
            {
                float heightInCells = pixels.GetLength(1) / (float)VolumeCanvas.PixelsPerUnit;
                return SaveTile($"Decor/{name}", pixels, new Vector2(0.5f, baseFromCenter / heightInCells), VolumeCanvas.PixelsPerUnit);
            }

            PixelArt.EnsureFolder($"{TilesFolder}/Decor");
            set.Decor[TownLayout.DecorKind.Hedge] = new[] { Volume("Haie_0", VolumeDecorArt.Hedge(false, 3), -0.3f), Volume("Haie_1", VolumeDecorArt.Hedge(false, 8), -0.3f) };
            set.Decor[TownLayout.DecorKind.HedgeFlowers] = new[] { Volume("Haie_Fleurs_0", VolumeDecorArt.Hedge(true, 5), -0.3f), Volume("Haie_Fleurs_1", VolumeDecorArt.Hedge(true, 6), -0.3f) };
            set.Decor[TownLayout.DecorKind.Bush] = new[] { Volume("Buisson_0", VolumeDecorArt.Bush(0), 0.4f) };
            set.Decor[TownLayout.DecorKind.BushFlowers] = new[] { Volume("Buisson_1", VolumeDecorArt.Bush(1), 0.4f), Volume("Buisson_2", VolumeDecorArt.Bush(2), 0.4f), Volume("Buisson_3", VolumeDecorArt.Bush(3), 0.4f) };
            set.Decor[TownLayout.DecorKind.FlowerBed] = new[] { Volume("Massif_0", VolumeDecorArt.FlowerBed(21), 0.6f) };
            set.Decor[TownLayout.DecorKind.Lamp] = new[] { Volume("Lampadaire", VolumeDecorArt.Lamp(), 0.3f) };
            set.Decor[TownLayout.DecorKind.Barrel] = new[] { Volume("Tonneau", VolumeDecorArt.Barrel(), -0.2f) };
            set.Decor[TownLayout.DecorKind.Crates] = new[] { Volume("Caisses", VolumeDecorArt.Crates(), -0.2f) };
            // Rochers en volume (32 px par case) : même taille que les anciens 16×12, pied au même endroit.
            Vector2 rockPivot = new Vector2(0.5f, 0.4f / (VolumeIslandArt.RockHeight / (float)VolumeCanvas.PixelsPerUnit));
            set.Decor[TownLayout.DecorKind.Rock] = new[] { SaveTile("Decor/Rocher_0", VolumeIslandArt.Rock(0), rockPivot, VolumeCanvas.PixelsPerUnit), SaveTile("Decor/Rocher_1", VolumeIslandArt.Rock(1), rockPivot, VolumeCanvas.PixelsPerUnit) };
            set.SignpostLeft = Volume("Panneau_Gauche", VolumeDecorArt.Signpost(false), 0.3f);
            set.SignpostRight = Volume("Panneau_Droite", VolumeDecorArt.Signpost(true), 0.3f);
        }

        private static void PlaceDecor(Tilemap decorMap, BoundsInt bounds, TownLayout.Result town, TileSet tiles, List<Rect> obstacles)
        {
            foreach (TownLayout.Placement placement in town.Decor)
            {
                Tile tile;
                if (placement.Kind == TownLayout.DecorKind.Signpost)
                {
                    tile = town.AquariumToTheRightOfSign ? tiles.SignpostRight : tiles.SignpostLeft;
                }
                else
                {
                    // Variante imposée (décor en miroir de part et d'autre d'une porte), sinon au hasard de la case.
                    Tile[] variants = tiles.Decor[placement.Kind];
                    float hash = IslandGenerator.CellHash(placement.Cell.x, placement.Cell.y, 77);
                    int index = placement.Variant >= 0 ? placement.Variant % variants.Length : (int)(hash * variants.Length);
                    tile = variants[Mathf.Min(variants.Length - 1, index)];
                }

                decorMap.SetTile(new Vector3Int(bounds.xMin + placement.Cell.x, bounds.yMin + placement.Cell.y, 0), tile);
                var center = new Vector2(bounds.xMin + placement.Cell.x + 0.5f, bounds.yMin + placement.Cell.y + 0.5f);
                obstacles.Add(TownLayout.Footprint(placement.Kind, center));
            }
        }

        /// <summary>Tuile d'eau animée (4 images de houle), qui reste une Tile pour la logique et la minimap.</summary>
        private static Tile SaveAnimatedWater(string tileName, System.Func<int, Color[,]> frame)
        {
            var sprites = new Sprite[4];
            for (int f = 0; f < sprites.Length; f++)
            {
                Color[,] pixels = frame(f);
                sprites[f] = PixelArt.Save($"{TilesFolder}/{tileName}_f{f}.png", pixels, pixels.GetLength(0), Vector2.one * 0.5f); // 16 px, ou 32 px (île principale)
            }

            string tilePath = $"{TilesFolder}/{tileName}.asset";
            var tile = AssetDatabase.LoadAssetAtPath<AnimatedWaterTile>(tilePath);
            if (tile == null)
            {
                AssetDatabase.DeleteAsset(tilePath); // ancienne tuile fixe
                tile = ScriptableObject.CreateInstance<AnimatedWaterTile>();
                AssetDatabase.CreateAsset(tile, tilePath);
            }

            tile.Setup(sprites, 2.5f);
            tile.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        private static Tile SaveTile(string tileName, Color[,] pixels, Vector2 pivot, int pixelsPerUnit)
        {
            Sprite sprite = PixelArt.Save($"{TilesFolder}/{tileName}.png", pixels, pixelsPerUnit, pivot);
            string tilePath = $"{TilesFolder}/{tileName}.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, tilePath);
            }

            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        /// <summary>
        /// Tri par profondeur en vue de dessus : ce qui est plus au nord (y plus grand) est dessiné derrière.
        /// Réglé sur le Renderer 2D de l'URP (Transparency Sort Mode = Custom Axis (0, 1, 0)).
        /// </summary>
        private static void ConfigureDepthSorting()
        {
            var renderer = AssetDatabase.LoadMainAssetAtPath(Renderer2DPath);
            if (renderer == null)
            {
                Debug.LogWarning($"[FishAndChill] {Renderer2DPath} introuvable : tri par profondeur non réglé.");
                return;
            }

            var so = new SerializedObject(renderer);
            SerializedProperty mode = so.FindProperty("m_TransparencySortMode");
            SerializedProperty axis = so.FindProperty("m_TransparencySortAxis");
            if (mode == null || axis == null)
            {
                Debug.LogWarning("[FishAndChill] Réglages de tri introuvables sur le Renderer 2D.");
                return;
            }

            mode.intValue = (int)TransparencySortMode.CustomAxis;
            axis.vector3Value = new Vector3(0f, 1f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
        }

        /// <summary>Petite carte (coin) et grande carte (M) : couleurs par tuile, point du joueur.</summary>
        private static void BuildMinimap(WorldMap worldMap, Tilemap decorMap, Transform player, TileSet tiles, TileSet lakeTiles, TileSet amazonTiles, TileSet japanTiles, TileSet reefTiles, TileSet atollTiles, TileSet skeletonTiles, TileSet fjordTiles, TileSet haLongTiles, ShopBuilding shop, AquariumBuilding aquarium, Transform house, Transform lighthouse, Transform lab, Transform petShop, Transform cardShop, Transform[] docks)
        {
            Sprite shopIcon = PixelArt.Save("Assets/_Project/Art/UI/IconeBoutique.png", ShopArt.Icon(), TileArt.Size, Vector2.one * 0.5f);
            Sprite aquariumIcon = PixelArt.Save("Assets/_Project/Art/UI/IconeAquarium.png", AquariumArt.Icon(), TileArt.Size, Vector2.one * 0.5f);
            GameObject go = GameObject.Find("Minimap");
            if (go == null)
            {
                go = new GameObject("Minimap");
            }

            var minimap = go.GetComponent<UI.Minimap>();
            if (minimap == null)
            {
                minimap = go.AddComponent<UI.Minimap>();
            }

            var entries = new List<(Tile tile, Color color)>();
            foreach (Tile t in tiles.Deep) entries.Add((t, new Color(0.14f, 0.54f, 0.67f)));
            foreach (Tile t in tiles.Shallow) entries.Add((t, new Color(0.36f, 0.80f, 0.82f)));
            foreach (Tile t in tiles.Sand) entries.Add((t, new Color(0.96f, 0.88f, 0.67f)));
            foreach (Tile t in tiles.Grass) entries.Add((t, new Color(0.33f, 0.65f, 0.32f)));
            entries.Add((tiles.Palm, new Color(0.12f, 0.42f, 0.18f)));
            foreach (Tile t in lakeTiles.Deep) entries.Add((t, new Color(0.13f, 0.40f, 0.50f)));
            foreach (Tile t in lakeTiles.Sand) entries.Add((t, new Color(0.66f, 0.66f, 0.64f)));
            foreach (Tile t in lakeTiles.Grass) entries.Add((t, new Color(0.30f, 0.56f, 0.30f)));
            entries.Add((lakeTiles.Palm, new Color(0.10f, 0.30f, 0.20f)));
            foreach (Tile t in amazonTiles.Deep) entries.Add((t, new Color(0.46f, 0.36f, 0.20f)));
            foreach (Tile t in amazonTiles.Sand) entries.Add((t, new Color(0.62f, 0.40f, 0.24f)));
            foreach (Tile t in amazonTiles.Grass) entries.Add((t, new Color(0.16f, 0.40f, 0.16f)));
            entries.Add((amazonTiles.Palm, new Color(0.08f, 0.26f, 0.08f)));
            entries.Add((amazonTiles.Rocks[0], new Color(0.08f, 0.26f, 0.08f)));
            foreach (Tile t in japanTiles.Deep) entries.Add((t, new Color(0.10f, 0.36f, 0.56f)));
            foreach (Tile t in japanTiles.Sand) entries.Add((t, new Color(0.70f, 0.68f, 0.62f)));
            foreach (Tile t in japanTiles.Grass) entries.Add((t, new Color(0.36f, 0.56f, 0.30f)));
            entries.Add((japanTiles.Palm, new Color(0.92f, 0.66f, 0.76f)));
            entries.Add((japanTiles.Rocks[0], new Color(0.14f, 0.30f, 0.18f)));
            entries.Add((japanTiles.Rocks[1], new Color(0.30f, 0.50f, 0.22f)));
            entries.Add((japanTiles.Lilies[0], new Color(0.86f, 0.22f, 0.14f)));
            foreach (Tile t in reefTiles.Deep) entries.Add((t, new Color(0.10f, 0.40f, 0.66f)));
            foreach (Tile t in reefTiles.Sand) entries.Add((t, new Color(0.96f, 0.95f, 0.90f)));
            foreach (Tile t in reefTiles.Grass) entries.Add((t, new Color(0.56f, 0.60f, 0.34f)));
            entries.Add((reefTiles.Palm, new Color(0.44f, 0.56f, 0.44f)));
            entries.Add((reefTiles.Rocks[0], new Color(0.34f, 0.54f, 0.28f)));
            entries.Add((reefTiles.Rocks[1], new Color(0.16f, 0.36f, 0.20f)));
            foreach (Tile t in reefTiles.Lilies) entries.Add((t, new Color(0.90f, 0.56f, 0.56f)));
            foreach (Tile t in atollTiles.Deep) entries.Add((t, new Color(0.08f, 0.34f, 0.66f)));
            foreach (Tile t in atollTiles.Sand) entries.Add((t, new Color(0.98f, 0.97f, 0.92f)));
            foreach (Tile t in atollTiles.Grass) entries.Add((t, new Color(0.30f, 0.62f, 0.30f)));
            foreach (Tile t in atollTiles.Lilies) entries.Add((t, new Color(0.90f, 0.56f, 0.56f)));
            foreach (Tile t in skeletonTiles.Deep) entries.Add((t, new Color(0.16f, 0.24f, 0.26f)));
            foreach (Tile t in skeletonTiles.Sand) entries.Add((t, new Color(0.76f, 0.72f, 0.64f)));
            foreach (Tile t in skeletonTiles.Grass) entries.Add((t, new Color(0.58f, 0.46f, 0.34f)));
            foreach (Tile t in fjordTiles.Deep) entries.Add((t, new Color(0.08f, 0.18f, 0.22f)));
            foreach (Tile t in fjordTiles.Sand) entries.Add((t, new Color(0.62f, 0.62f, 0.60f)));
            foreach (Tile t in fjordTiles.Grass) entries.Add((t, new Color(0.36f, 0.46f, 0.30f)));
            foreach (Tile t in haLongTiles.Deep) entries.Add((t, new Color(0.10f, 0.38f, 0.34f)));
            foreach (Tile t in haLongTiles.Sand) entries.Add((t, new Color(0.86f, 0.78f, 0.56f)));
            foreach (Tile t in haLongTiles.Grass) entries.Add((t, new Color(0.26f, 0.48f, 0.20f)));

            // Arbres et décor des zones redessinées (tuiles créées pendant la construction des zones).
            void Named(string tileName, Color color)
            {
                var tile = AssetDatabase.LoadAssetAtPath<Tile>($"{TilesFolder}/{tileName}.asset");
                if (tile != null) entries.Add((tile, color));
            }

            // Banquise : eau libre, glace, neige.
            for (int i = 0; i < 2; i++) Named($"Banquise_Eau_{i}", new Color(0.06f, 0.14f, 0.24f));
            for (int i = 0; i < 3; i++) Named($"Banquise_Glace_{i}", new Color(0.66f, 0.80f, 0.92f));
            for (int i = 0; i < 3; i++) Named($"Banquise_Neige_{i}", new Color(0.94f, 0.96f, 1f));

            Named("Lac_Hetre", new Color(0.18f, 0.40f, 0.18f));
            Named("Lac_Bouleau", new Color(0.36f, 0.56f, 0.26f));
            for (int i = 0; i < 3; i++) Named($"Fleuve_Arbre_{i}", new Color(0.08f, 0.28f, 0.10f));
            for (int i = 0; i < 2; i++)
            {
                Named($"Fleuve_ArbreInonde_{i}", new Color(0.10f, 0.30f, 0.12f));
                Named($"Fleuve_Acai_{i}", new Color(0.20f, 0.42f, 0.16f));
                Named($"Baie_PinNoir_{i}", new Color(0.12f, 0.28f, 0.20f));
                Named($"Baie_Bambous_{i}", new Color(0.46f, 0.64f, 0.28f));
                Named($"Decor/Baie_Rocher_{i}", new Color(0.36f, 0.34f, 0.36f));
            }

            Named("Fleuve_Bananier", new Color(0.36f, 0.62f, 0.22f));
            Named("Fleuve_TroncCouche", new Color(0.50f, 0.42f, 0.32f));
            Named("Baie_Cerisier", new Color(0.96f, 0.72f, 0.80f));
            Named("Baie_Erable", new Color(0.84f, 0.22f, 0.14f));
            Named("Decor/Lampadaire_ToroPierre", new Color(0.70f, 0.70f, 0.66f));
            for (int i = 0; i < 2; i++)
            {
                Named($"Atoll_Cocotier_{i}", new Color(0.18f, 0.48f, 0.20f));
                Named($"Atoll_CocotierPenche_{i}", new Color(0.18f, 0.48f, 0.20f));
                Named($"Decor/Atoll_Veloutier_{i}", new Color(0.42f, 0.66f, 0.32f));
            }

            Named("Atoll_Frangipanier", new Color(0.96f, 0.92f, 0.80f));
            Named("Decor/Lampadaire_TorcheAtoll", new Color(0.96f, 0.62f, 0.20f));
            Named("Squelettes_ArbreMort_0", new Color(0.30f, 0.28f, 0.26f));
            Named("Squelettes_ArbreMort_1", new Color(0.30f, 0.28f, 0.26f));
            Named("Decor/Squelettes_Rocher_0", new Color(0.16f, 0.16f, 0.18f));
            Named("Decor/Squelettes_Rocher_1", new Color(0.16f, 0.16f, 0.18f));
            Named("Decor/Squelettes_Fut", new Color(0.56f, 0.28f, 0.16f));
            Named("Decor/Squelettes_Ancre", new Color(0.40f, 0.26f, 0.18f));
            Named("Decor/Welwitschia", new Color(0.36f, 0.42f, 0.22f));
            for (int i = 0; i < 2; i++)
            {
                Named($"Recif_ArbreForet_{i}", new Color(0.10f, 0.30f, 0.14f));
                Named($"Recif_Fougere_{i}", new Color(0.26f, 0.52f, 0.22f));
                Named($"Recif_Termitiere_{i}", new Color(0.72f, 0.42f, 0.24f));
                Named($"Recif_Cocotier_{i}", new Color(0.18f, 0.48f, 0.20f));
                Named($"Decor/Recif_Acacia_{i}", new Color(0.90f, 0.78f, 0.20f));
                Named($"Decor/Recif_Granit_{i}", new Color(0.80f, 0.62f, 0.56f));
            }

            Named("Recif_Eucalyptus_1", new Color(0.44f, 0.56f, 0.44f));
            Named("Recif_Pandanus_1", new Color(0.34f, 0.54f, 0.28f));
            Named("Recif_Paletuvier_1", new Color(0.16f, 0.36f, 0.20f));
            Sprite dockIcon = PixelArt.Save("Assets/_Project/Art/UI/IconePonton.png", LakeArt.BoatIcon(), TileArt.Size, Vector2.one * 0.5f);

            var so = new SerializedObject(minimap);
            so.FindProperty("_map").objectReferenceValue = worldMap;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_decor").objectReferenceValue = decorMap;
            Transform paving = decorMap.transform.parent.Find("Rendu - Pavés");
            so.FindProperty("_paving").objectReferenceValue = paving != null ? paving.GetComponent<Tilemap>() : null;
            Transform lagoon = decorMap.transform.parent.Find("Rendu - Lagon");
            so.FindProperty("_lagoon").objectReferenceValue = lagoon != null ? lagoon.GetComponent<Tilemap>() : null;
            Transform cliffs = decorMap.transform.parent.Find("Rendu - Falaises");
            so.FindProperty("_cliffs").objectReferenceValue = cliffs != null ? cliffs.GetComponent<Tilemap>() : null;
            SerializedProperty blocks = so.FindProperty("_blocks");
            blocks.arraySize = MinimapBlocks.Count;
            for (int i = 0; i < MinimapBlocks.Count; i++)
            {
                SerializedProperty block = blocks.GetArrayElementAtIndex(i);
                block.FindPropertyRelative("Area").rectValue = MinimapBlocks[i].Area;
                block.FindPropertyRelative("Color").colorValue = MinimapBlocks[i].Color;
                block.FindPropertyRelative("Mountain").boolValue = MinimapBlocks[i].Mountain;
            }
            SerializedProperty landmarks = so.FindProperty("_landmarks");
            landmarks.arraySize = 7 + docks.Length;
            SetLandmark(landmarks.GetArrayElementAtIndex(0), "Boutique", shop.transform, shopIcon);
            SetLandmark(landmarks.GetArrayElementAtIndex(1), "Aquarium", aquarium.transform, aquariumIcon);
            SetLandmark(landmarks.GetArrayElementAtIndex(2), "Maison", house, PixelArt.Save("Assets/_Project/Art/UI/IconeMaison.png", HouseArt.Icon(), TileArt.Size, Vector2.one * 0.5f));
            SetLandmark(landmarks.GetArrayElementAtIndex(3), "Phare", lighthouse, PixelArt.Save("Assets/_Project/Art/UI/IconePhare.png", LighthouseArt.Icon(), TileArt.Size, Vector2.one * 0.5f));
            for (int i = 0; i < docks.Length; i++)
            {
                SetLandmark(landmarks.GetArrayElementAtIndex(4 + i), "Ponton", docks[i], dockIcon);
            }

            SetLandmark(landmarks.GetArrayElementAtIndex(4 + docks.Length), "Laboratoire", lab,
                PixelArt.Save("Assets/_Project/Art/UI/IconeLaboratoire.png", LabArt.Icon(), TileArt.Size, Vector2.one * 0.5f));
            SetLandmark(landmarks.GetArrayElementAtIndex(5 + docks.Length), "Animalerie", petShop,
                PixelArt.Save("Assets/_Project/Art/UI/IconeAnimalerie.png", PetShopArt.Icon(), TileArt.Size, Vector2.one * 0.5f));
            SetLandmark(landmarks.GetArrayElementAtIndex(6 + docks.Length), "Magasin de cartes", cardShop,
                PixelArt.Save("Assets/_Project/Art/UI/IconeCartes.png", CardShopArt.Icon(), TileArt.Size, Vector2.one * 0.5f));
            so.FindProperty("_waterColor").colorValue = new Color(0.14f, 0.54f, 0.67f);
            so.FindProperty("_pixelsPerCell").intValue = 6;

            SerializedProperty palette = so.FindProperty("_palette");
            palette.arraySize = entries.Count;
            for (int i = 0; i < entries.Count; i++)
            {
                SerializedProperty entry = palette.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("Tile").objectReferenceValue = entries[i].tile;
                entry.FindPropertyRelative("Color").colorValue = entries[i].color;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetLandmark(SerializedProperty entry, string name, Transform target, Sprite icon)
        {
            entry.FindPropertyRelative("Name").stringValue = name;
            entry.FindPropertyRelative("Target").objectReferenceValue = target;
            entry.FindPropertyRelative("Icon").objectReferenceValue = icon;
        }

        private static Vector2Int FindSouthSpawn(TerrainType[,] terrain)
        {
            int width = terrain.GetLength(0);
            int height = terrain.GetLength(1);
            int x = width / 2;
            int y = height / 2;
            while (y > 1 && !IslandGenerator.IsWater(terrain, x, y - 1))
            {
                y--;
            }

            // Deux cases à l'intérieur des terres, pour ne pas naître les pieds dans l'eau.
            return new Vector2Int(x, Mathf.Min(y + 2, height / 2));
        }

        private static Tilemap EnsureTilemap(Transform parent, string objectName, int sortingOrder, TilemapRenderer.Mode mode)
        {
            Transform child = parent.Find(objectName);
            if (child == null)
            {
                var go = new GameObject(objectName, typeof(Tilemap), typeof(TilemapRenderer));
                go.transform.SetParent(parent, false);
                child = go.transform;
            }

            var renderer = child.GetComponent<TilemapRenderer>();
            renderer.sortingOrder = sortingOrder;
            renderer.mode = mode;
            return child.GetComponent<Tilemap>();
        }

        private static void SetReference(Object target, string property, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(property).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
