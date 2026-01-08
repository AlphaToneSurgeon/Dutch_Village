namespace DutchVillageRPG.Engine{
 public abstract class Entity
    {
        public string Id { get; protected set; }
        public int X { get; protected set; }
        public int Y { get; protected set; }
        public string Sprite { get; protected set; }

        protected Entity(int x, int y, string sprite)
        {
            Id = Guid.NewGuid().ToString();
            X = x;
            Y = y;
            Sprite = sprite;
        }

        public Position GetPosition() => new(X, Y);

        public void SetPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public abstract void Update(float deltaTime);
        public abstract void OnCollision(Entity other);
    }
}