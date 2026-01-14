// Engine/MapLoader.cs
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DutchVillageRPG.Engine
{
    public class MapData
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("width")]
        public int Width { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }

        [JsonPropertyName("terrain")]
        public List<string> Terrain { get; set; } = new();

        [JsonPropertyName("structures")]
        public List<string> Structures { get; set; } = new();

        [JsonPropertyName("objects")]
        public List<string> Objects { get; set; } = new();

        [JsonPropertyName("entities")]
        public List<EntityData> Entities { get; set; } = new();

        [JsonPropertyName("playerStart")]
        public PositionData PlayerStart { get; set; } = new();
    }

    public class EntityData
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "";

        [JsonPropertyName("monsterType")]
        public string? MonsterType { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("x")]
        public int X { get; set; }

        [JsonPropertyName("y")]
        public int Y { get; set; }
    }

    public class PositionData
    {
        [JsonPropertyName("x")]
        public int X { get; set; }

        [JsonPropertyName("y")]
        public int Y { get; set; }
    }

    public class MapLoader
    {
        private readonly HttpClient httpClient;

        public MapLoader(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<MapData?> LoadMapAsync(string mapName)
        {
            try
            {
                var response = await httpClient.GetStringAsync($"maps/{mapName}.json");
                return JsonSerializer.Deserialize<MapData>(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement de la carte : {ex.Message}");
                return null;
            }
        }

        public World CreateWorldFromMap(MapData mapData)
        {
            var world = new World(mapData.Width, mapData.Height, useProceduralGeneration: false);

            // Layer 1 : Terrain
            for (int y = 0; y < mapData.Height && y < mapData.Terrain.Count; y++)
            {
                string row = mapData.Terrain[y];
                for (int x = 0; x < mapData.Width && x < row.Length; x++)
                {
                    TileType tileType = CharToTileType(row[x], isStructure: false);
                    var tile = new Tile(x, y, tileType);
                    world.TerrainLayer.SetTile(x, y, tile);
                }
            }

            // Layer 2 : Structures
            for (int y = 0; y < mapData.Height && y < mapData.Structures.Count; y++)
            {
                string row = mapData.Structures[y];
                for (int x = 0; x < mapData.Width && x < row.Length; x++)
                {
                    if (row[x] != '.')
                    {
                        TileType tileType = CharToTileType(row[x], isStructure: true);
                        var tile = new Tile(x, y, tileType);
                        world.StructureLayer.SetTile(x, y, tile);
                    }
                }
            }

            // Layer 3 : Objets
            for (int y = 0; y < mapData.Height && y < mapData.Objects.Count; y++)
            {
                string row = mapData.Objects[y];
                for (int x = 0; x < mapData.Width && x < row.Length; x++)
                {
                    if (row[x] == 'F')
                    {
                        var flowerTile = new Tile(x, y, TileType.Flower);
                        world.ObjectLayer.SetTile(x, y, flowerTile);
                        
                        // Ajouter l'entité fleur
                        Random rand = new Random();
                        FlowerType type = (FlowerType)rand.Next(4);
                        world.AddEntity(new Flower(x, y, type));
                    }
                }
            }

            // Ajouter les entités
            foreach (var entityData in mapData.Entities)
            {
                Entity? entity = entityData.Type switch
                {
                    "Monster" => CreateMonster(entityData),
                    "NPC" => new NPC(entityData.X, entityData.Y, entityData.Name ?? "PNJ"),
                    "Treasure" => new Treasure(entityData.X, entityData.Y),
                    _ => null
                };

                if (entity != null)
                {
                    world.AddEntity(entity);
                }
            }

            return world;
        }

        private Monster? CreateMonster(EntityData data)
        {
            if (string.IsNullOrEmpty(data.MonsterType)) return null;

            MonsterType type = data.MonsterType switch
            {
                "Wolf" => MonsterType.Wolf,
                "Bandit" => MonsterType.Bandit,
                "Ghost" => MonsterType.Ghost,
                _ => MonsterType.Wolf
            };

            return new Monster(data.X, data.Y, type);
        }

        private TileType CharToTileType(char c, bool isStructure)
        {
            if (isStructure)
            {
                return c switch
                {
                    'T' => TileType.Tree,
                    'B' => TileType.Building,
                    'b' => TileType.Bridge,
                    _ => TileType.Grass
                };
            }
            else
            {
                return c switch
                {
                    'G' => TileType.Grass,
                    'W' => TileType.Water,
                    'P' => TileType.Path,
                    'F' => TileType.Flower,
                    _ => TileType.Grass
                };
            }
        }
    }
}