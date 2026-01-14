namespace DutchVillageRPG.Engine{
public class World
{
    // ✅ NOUVEAU : Système de layers
    public MapLayer TerrainLayer { get; private set; }
    public MapLayer StructureLayer { get; private set; }
    public MapLayer ObjectLayer { get; private set; }
    
    // Ancien système (garder pour compatibilité)
    private Tile[,] map;
    
    public int Width { get; private set; }
    public int Height { get; private set; }
    public List<Entity> Entities { get; private set; }

    public World(int width, int height, bool useProceduralGeneration = true)
    {
        Width = width;
        Height = height;
        map = new Tile[width, height];
        Entities = new List<Entity>();
        
        TerrainLayer = new MapLayer(width, height, LayerType.Terrain);
        StructureLayer = new MapLayer(width, height, LayerType.Structures);
        ObjectLayer = new MapLayer(width, height, LayerType.Objects);
        
        if (useProceduralGeneration)
        {
            LoadMap(); // Génération procédurale
        }
        else
        {
            // Initialiser avec de l'herbe par défaut
            InitializeEmptyMap();
        }
    }
    private void InitializeEmptyMap()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var grassTile = new Tile(x, y, TileType.Grass);
                TerrainLayer.SetTile(x, y, grassTile);
                map[x, y] = grassTile;
            }
        }
    }


    public void LoadMap()
    {
        Random rand = new Random();
        
        // ✅ LAYER 1 : TERRAIN (sol de base)
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                TileType terrainType = TileType.Grass;  // Par défaut : herbe
                
                // Chemins réguliers
                if (x % 20 == 0 || y % 20 == 0)
                {
                    terrainType = rand.Next(10) < 7 ? TileType.Path : TileType.Grass;
                }
                // Eau occasionnelle
                else if (rand.Next(100) < 5)
                {
                    terrainType = TileType.Water;
                }
                
                var terrainTile = new Tile(x, y, terrainType);
                TerrainLayer.SetTile(x, y, terrainTile);
                map[x, y] = terrainTile;  // Compatibilité
            }
        }
        
        // ✅ LAYER 2 : STRUCTURES (arbres, bâtiments)
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var terrainTile = TerrainLayer.GetTile(x, y);
                
                // Ne placer des structures que sur terrain marchable
                if (terrainTile != null && terrainTile.IsWalkable)
                {
                    TileType? structureType = null;
                    
                    // Arbres
                    if (rand.Next(100) < 8)
                    {
                        structureType = TileType.Tree;
                    }
                    // Bâtiments
                    else if (rand.Next(200) < 2)
                    {
                        structureType = TileType.Building;
                    }
                    
                    if (structureType.HasValue)
                    {
                        var structureTile = new Tile(x, y, structureType.Value);
                        StructureLayer.SetTile(x, y, structureTile);
                    }
                }
            }
        }
        
        // ✅ LAYER 3 : OBJETS (fleurs, items)
        // Ajouter des fleurs
        for (int i = 0; i < 50; i++)
        {
            int x = rand.Next(Width);
            int y = rand.Next(Height);
            
            if (IsWalkableAt(x, y))
            {
                FlowerType type = (FlowerType)rand.Next(4);
                var flowerTile = new Tile(x, y, TileType.Flower);
                ObjectLayer.SetTile(x, y, flowerTile);
                AddEntity(new Flower(x, y, type));
            }
        }

        // Ajouter des monstres
        for (int i = 0; i < 20; i++)
        {
            int x = rand.Next(Width);
            int y = rand.Next(Height);
            if (IsWalkableAt(x, y))
            {
                MonsterType type = (MonsterType)rand.Next(3);
                AddEntity(new Monster(x, y, type));
            }
        }

        // Ajouter des trésors
        for (int i = 0; i < 10; i++)
        {
            int x = rand.Next(Width);
            int y = rand.Next(Height);
            if (IsWalkableAt(x, y))
            {
                AddEntity(new Treasure(x, y));
            }
        }

        // Ajouter des NPCs
        for (int i = 0; i < 5; i++)
        {
            int x = rand.Next(Width);
            int y = rand.Next(Height);
            if (IsWalkableAt(x, y))
            {
                AddEntity(new NPC(x, y, $"Villageois {i + 1}"));
            }
        }
    }

    // ✅ NOUVEAU : Vérifier si une position est marchable (toutes layers)
    public bool IsWalkableAt(int x, int y)
    {
        if (!IsValidPosition(x, y)) return false;
        
        // Vérifier terrain
        var terrainTile = TerrainLayer.GetTile(x, y);
        if (terrainTile == null || !terrainTile.IsWalkable) return false;
        
        // Vérifier structures
        var structureTile = StructureLayer.GetTile(x, y);
        if (structureTile != null && !structureTile.IsWalkable) return false;
        
        return true;
    }

    // Ancienne méthode (compatibilité)
    public Tile? GetTile(int x, int y)
    {
        if (IsValidPosition(x, y))
            return map[x, y];
        return null;
    }

    // ✅ NOUVEAU : Obtenir toutes les tuiles visibles à une position
    public List<Tile> GetVisibleTiles(int x, int y)
    {
        var tiles = new List<Tile>();
        
        var terrain = TerrainLayer.GetTile(x, y);
        if (terrain != null) tiles.Add(terrain);
        
        var structure = StructureLayer.GetTile(x, y);
        if (structure != null) tiles.Add(structure);
        
        var obj = ObjectLayer.GetTile(x, y);
        if (obj != null) tiles.Add(obj);
        
        return tiles;
    }

    public bool IsValidPosition(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public void AddEntity(Entity entity)
    {
        Entities.Add(entity);
    }

    public void RemoveEntity(Entity entity)
    {
        Entities.Remove(entity);
    }

    public List<Entity> GetEntitiesAt(int x, int y)
    {
        return Entities.Where(e => e.X == x && e.Y == y).ToList();
    }
}}