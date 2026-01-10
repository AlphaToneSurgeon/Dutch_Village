 namespace DutchVillageRPG.Engine
{
    // Énumérations
    public enum TileType { Grass, Water, Path, Flower, Building, Tree, Bridge }
    public enum Direction { North, South, East, West }
    public enum ItemType { Flower, Potion, Key, Treasure }
    public enum MonsterType { Wolf, Bandit, Ghost }
    public enum FlowerType { Tulip, Rose, Daisy, Rare }

    // Value Objects
    public record Position(int X, int Y);
    
    public class GameState
    {
        public bool IsRunning { get; set; } = true;
        public int Score { get; set; }
        public float ElapsedTime { get; set; }
    }

    public class PlayerStats
    {
        public int Level { get; set; } = 1;
        public int Experience { get; set; }
        public int AttackPower { get; set; } = 10;
        public int Defense { get; set; } = 5;
    }

 public class GameEngine
{
    public World CurrentWorld { get; private set; }
    public Player Player { get; private set; }
    public GameState State { get; private set; }
    private CollisionSystem collisionSystem;
    private CameraController camera;

    public GameEngine(int worldWidth, int worldHeight)
    {
        CurrentWorld = new World(worldWidth, worldHeight);
        Player = new Player(worldWidth / 2, worldHeight / 2);
        CurrentWorld.AddEntity(Player);
        State = new GameState();
        collisionSystem = new CollisionSystem();
        camera = new CameraController(20, 15, Player);
    }

    public void Initialize()
    {
        State.IsRunning = true;
    }


    // ✅ ANCIENNE VERSION - Avec Direction
    public void ProcessInput(Direction direction)
    {
        Player.Move(direction, CurrentWorld);
    }

    // ✅ NOUVELLE VERSION - Avec InputAction
    public void ProcessInput(InputAction action)
    {
        var direction = InputSystem.GetDirectionFromAction(action);
        
        if (direction.HasValue)
        {
            Player.Move(direction.Value, CurrentWorld);
        }
        else if (action == InputAction.Action)
        {
            PerformAction();
        }
        else if (action == InputAction.Pickup)
        {
            PickupItem();
        }
    }

    private void PerformAction()
    {
        int targetX = Player.X;
        int targetY = Player.Y;

        switch (Player.Facing)
        {
            case Direction.North: targetY--; break;
            case Direction.South: targetY++; break;
            case Direction.East: targetX++; break;
            case Direction.West: targetX--; break;
        }

        var entitiesAtTarget = CurrentWorld.GetEntitiesAt(targetX, targetY);

        foreach (var entity in entitiesAtTarget)
        {
            if (entity is NPC npc)
            {
                string dialogue = npc.Interact();
                Console.WriteLine(dialogue);
            }
            else if (entity is Treasure treasure && !treasure.IsOpened)
            {
                treasure.Open(Player);
            }
        }
    }

    private void PickupItem()
    {
        var entitiesAtPlayer = CurrentWorld.GetEntitiesAt(Player.X, Player.Y);

        foreach (var entity in entitiesAtPlayer)
        {
            if (entity is Flower flower && !flower.IsCollected)
            {
                flower.Collect(Player);
            }
            else if (entity is Item item && item is not Flower)
            {
                if (Player.Inventory.AddItem(item))
                {
                    CurrentWorld.RemoveEntity(item);
                }
            }
        }
    }

    // ✅ CETTE MÉTHODE DOIT ÊTRE PUBLIQUE !
    public CameraController GetCamera() => camera;

    public void Update(float deltaTime)
    {
        if (!State.IsRunning) return;

        State.ElapsedTime += deltaTime;
        State.Score = Player.FlowersCollected * 100 + Player.Stats.Level * 50;

        foreach (var entity in CurrentWorld.Entities.ToList())
        {
            entity.Update(deltaTime);
            
            var colliding = collisionSystem.GetCollidingEntities(entity, CurrentWorld);
            foreach (var other in colliding)
            {
                collisionSystem.ResolveCollision(entity, other);
            }
        }

        // ✅ MODIFIER : Retirer aussi les fleurs collectées
        CurrentWorld.Entities.RemoveAll(e => 
            (e is Character c && !c.IsAlive()) ||
            (e is Flower f && f.IsCollected)
        );

        camera.FollowPlayer();

        if (!Player.IsAlive())
        {
            State.IsRunning = false;
        }
    }
    }
}   