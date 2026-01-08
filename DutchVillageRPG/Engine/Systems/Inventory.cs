namespace DutchVillageRPG.Engine{
public class Inventory
    {
        private List<Item> items;
        public int Capacity { get; private set; }
        public int Count => items.Count;

        public Inventory(int capacity)
        {
            Capacity = capacity;
            items = new List<Item>();
        }

        public bool AddItem(Item item)
        {
            if (items.Count < Capacity)
            {
                items.Add(item);
                return true;
            }
            return false;
        }

        public bool RemoveItem(Item item)
        {
            return items.Remove(item);
        }

        public bool HasItem(string itemName)
        {
            return items.Any(i => i.Name == itemName);
        }

        public List<Item> GetItems() => new List<Item>(items);
    }
}