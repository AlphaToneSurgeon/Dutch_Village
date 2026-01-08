namespace DutchVillageRPG.Engine{
public class Tile
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public TileType Type { get; private set; }
        public bool IsWalkable { get; private set; }

        public Tile(int x, int y, TileType type)
        {
            X = x;
            Y = y;
            Type = type;
            IsWalkable = type != TileType.Water && type != TileType.Building && type != TileType.Tree;
        }

        public string GetSprite()
        {
            return Type switch
            {
                TileType.Grass => "🟩",
                TileType.Water => "🟦",
                TileType.Path => "⬜",
                TileType.Flower => "🌸",
                TileType.Building => "🏠",
                TileType.Tree => "🌲",
                TileType.Bridge => "🟫",
                _ => "⬛"
            };
        }
    }
}