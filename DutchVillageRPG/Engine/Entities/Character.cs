namespace DutchVillageRPG.Engine{
public abstract class Character : Entity
    {
        public int Health { get; protected set; }
        public int MaxHealth { get; protected set; }
        public int Speed { get; protected set; }
        public Direction Facing { get; protected set; }

        protected Character(int x, int y, string sprite, int maxHealth, int speed) 
            : base(x, y, sprite)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
            Speed = speed;
            Facing = Direction.South;
        }

        public bool Move(Direction direction, World world)
        {
            if (world == null) return false;
            
            Facing = direction;
            int newX = X, newY = Y;

            switch (direction)
            {
                case Direction.North: newY--; break;
                case Direction.South: newY++; break;
                case Direction.East: newX++; break;
                case Direction.West: newX--; break;
            }

            if (world.IsValidPosition(newX, newY)){
                var tile = world.GetTile(newX, newY);
                if (tile != null && tile.IsWalkable)
                {
                    SetPosition(newX, newY);
                    return true;
                }
            }
            return false;
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
        }

        public void Heal(int amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }

        public bool IsAlive() => Health > 0;
    }
}