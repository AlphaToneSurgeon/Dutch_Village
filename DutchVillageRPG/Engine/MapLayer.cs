// Engine/MapLayer.cs
namespace DutchVillageRPG.Engine
{
    public enum LayerType
    {
        Terrain,      // Sol de base (herbe, eau, chemin)
        Structures,   // Bâtiments, arbres, ponts
        Objects       // Fleurs, trésors, items
    }

    public class MapLayer
    {
        public LayerType Type { get; private set; }
        public Tile?[,] Tiles { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }

        public MapLayer(int width, int height, LayerType type)
        {
            Width = width;
            Height = height;
            Type = type;
            Tiles = new Tile?[width, height];
        }

        public void SetTile(int x, int y, Tile? tile)
        {
            if (IsValidPosition(x, y))
            {
                Tiles[x, y] = tile;
            }
        }

        public Tile? GetTile(int x, int y)
        {
            if (IsValidPosition(x, y))
                return Tiles[x, y];
            return null;
        }

        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }
    }
}