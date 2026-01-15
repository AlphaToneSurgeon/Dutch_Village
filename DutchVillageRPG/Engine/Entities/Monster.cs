 namespace DutchVillageRPG.Engine{
 public class Monster : Character
    {
        public int Damage { get; private set; }
        public MonsterType Type { get; private set; }
         public MonsterStats Stats { get; private set; }
        private Random random = new();
        private float moveTimer;

        public Monster(int x, int y, MonsterType type) 
            : base(x, y, GetSpriteForType(type), 50, 3)
        {
            Type = type;
            Damage = type switch
            {
                MonsterType.Wolf => 15,
                MonsterType.Bandit => 20,
                MonsterType.Ghost => 25,
                _ => 10
            };
            Stats = new MonsterStats
        {
            Defense = type switch
            {
                MonsterType.Wolf => 3,
                MonsterType.Bandit => 5,
                MonsterType.Ghost => 2,
                _ => 2
            }
        };
        }

        private static string GetSpriteForType(MonsterType type)
        {
            return type switch
            {
                MonsterType.Wolf => "🐺",
                MonsterType.Bandit => "🥷",
                MonsterType.Ghost => "👻",
                _ => "👾"
            };
        }

        public void Attack(Character target)
        {
            target.TakeDamage(Damage);
        }
        public class MonsterStats
        {
            public int Defense { get; set; }
        }
        public override void Update(float deltaTime)
        {
            moveTimer += deltaTime;
            if (moveTimer > 1f)
            {
                moveTimer = 0;
                // Simple IA: mouvement aléatoire
                Direction dir = (Direction)random.Next(4);
                // Move est appelé depuis le GameEngine avec référence au world
            }
        }

        public override void OnCollision(Entity other)
        {
            if (other is Player player)
            {
                Attack(player);
            }
        }
    }
}