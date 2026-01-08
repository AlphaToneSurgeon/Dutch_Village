namespace DutchVillageRPG.Engine{
public class Flower : Item
{
    public FlowerType FlowerType { get; private set; }
    public int Rarity { get; private set; }
    public bool IsCollected { get; private set; } = false;  // ✅ NOUVEAU

    public Flower(int x, int y, FlowerType type) 
        : base(x, y, GetSpriteForType(type), GetNameForType(type), ItemType.Flower)
    {
        FlowerType = type;
        Rarity = type switch
        {
            FlowerType.Rare => 5,
            FlowerType.Daisy => 4,
            FlowerType.Tulip => 3,
            _ => (int)type + 1
        };
    }

    private static string GetSpriteForType(FlowerType type)
    {
        return type switch
        {
            FlowerType.Tulip => "🌷",
            FlowerType.Rose => "🌹",
            FlowerType.Daisy => "🌼",
            FlowerType.Rare => "💐",
            _ => "🌸"
        };
    }

    private static string GetNameForType(FlowerType type)
    {
        return type switch
        {
            FlowerType.Tulip => "Tulipe",
            FlowerType.Rose => "Rose",
            FlowerType.Daisy => "Marguerite",
            FlowerType.Rare => "Fleur Rare",
            _ => "Fleur"
        };
    }

    // ✅ MODIFIER : Marquer comme collectée
    public void Collect(Player player)
    {
        if (!IsCollected)
        {
            IsCollected = true;
            player.CollectFlower(this);
        }
    }

    public override void Use(Player player)
    {
        // Les fleurs ne s'utilisent pas directement
    }

    public override void Update(float deltaTime) { }
    
    public override void OnCollision(Entity other)
    {
        if (other is Player player && !IsCollected)  // ✅ MODIFIER
        {
            Collect(player);
        }
    }
}
}