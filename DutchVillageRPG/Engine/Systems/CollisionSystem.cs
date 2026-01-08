namespace DutchVillageRPG.Engine{
public class CollisionSystem
    {
        public bool CheckCollision(Entity entity, World world)
        {
            var entitiesAtPos = world.GetEntitiesAt(entity.X, entity.Y);
            return entitiesAtPos.Any(e => e.Id != entity.Id);
        }

        public List<Entity> GetCollidingEntities(Entity entity, World world)
        {
            return world.GetEntitiesAt(entity.X, entity.Y)
                       .Where(e => e.Id != entity.Id)
                       .ToList();
        }

        public void ResolveCollision(Entity entity1, Entity entity2)
        {
            entity1.OnCollision(entity2);
            entity2.OnCollision(entity1);
        }
    }
}