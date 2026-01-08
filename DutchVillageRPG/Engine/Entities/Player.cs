namespace DutchVillageRPG.Engine{
public class Player : Character
    {
        public Inventory Inventory { get; private set; }
        public int FlowersCollected { get; private set; }
        public PlayerStats Stats { get; private set; }

        public Player(int x, int y) : base(x, y, "👧", 100, 5)
        {
            Inventory = new Inventory(20);
            Stats = new PlayerStats();
        }

    // ✅ MODIFIER : Ne plus ramasser automatiquement
        public override void OnCollision(Entity other)
        {
            // Retirer la collecte automatique des fleurs
            if (other is Monster monster)
            {
                TakeDamage(monster.Damage);
            }
            else if (other is Treasure treasure && !treasure.IsOpened)
            {
                // Les trésors s'ouvrent toujours au contact
                treasure.Open(this);
            }
        }

    // ✅ Méthode publique pour collecter (appelée manuellement)
        public void CollectFlower(Flower flower)
        {
            if (Inventory.AddItem(flower))
            {
                FlowersCollected++;
                Stats.Experience += flower.Rarity * 10;
                CheckLevelUp();
            }
        }
        public void UseItem(Item item)
        {
            item.Use(this);
            Inventory.RemoveItem(item);
        }

        private void CheckLevelUp()
        {
            int requiredXP = Stats.Level * 100;
            if (Stats.Experience >= requiredXP)
            {
                Stats.Level++;
                Stats.AttackPower += 5;
                Stats.Defense += 2;
                MaxHealth += 20;
                Health = MaxHealth;
                Stats.Experience -= requiredXP;
            }
        }

        public override void Update(float deltaTime) { }

        
    }
}