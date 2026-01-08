namespace DutchVillageRPG.Engine{
public class Treasure : Entity
    {
        public int Value { get; private set; }
        public List<Item> Contents { get; private set; }
        public bool IsOpened { get; private set; }

        public Treasure(int x, int y) : base(x, y, "💎")
        {
            Value = new Random().Next(50, 200);
            Contents = new List<Item>();
        }

        public void Open(Player player)
        {
            if (!IsOpened)
            {
                foreach (var item in Contents)
                {
                    player.Inventory.AddItem(item);
                }
                player.Stats.Experience += Value;
                IsOpened = true;
                Sprite = "📦";
            }
        }

        public override void Update(float deltaTime) { }
        public override void OnCollision(Entity other)
        {
            if (other is Player player)
            {
                Open(player);
            }
        }
    }
}