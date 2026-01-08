namespace DutchVillageRPG.Engine{
public abstract class Item : Entity
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; } = "No description available.";
        public ItemType Type { get; protected set; }

        protected Item(int x, int y, string sprite, string name, ItemType type) 
            : base(x, y, sprite)
        {
            Name = name;
            Type = type;
        }

        public abstract void Use(Player player);
    }
}