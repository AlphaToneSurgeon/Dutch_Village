namespace DutchVillageRPG.Engine{
public class CameraController
    {
        public int ViewportWidth { get; private set; }
        public int ViewportHeight { get; private set; }
        public Player Target { get; private set; }
        public int CameraX { get; private set; }
        public int CameraY { get; private set; }

        public CameraController(int viewportWidth, int viewportHeight, Player target)
        {
            ViewportWidth = viewportWidth;
            ViewportHeight = viewportHeight;
            Target = target;
        }

        public void FollowPlayer()
        {
            CameraX = Target.X - ViewportWidth / 2;
            CameraY = Target.Y - ViewportHeight / 2;
        }

        public (int screenX, int screenY) WorldToScreen(int worldX, int worldY)
        {
            return (worldX - CameraX, worldY - CameraY);
        }

        public bool IsInViewport(int worldX, int worldY)
        {
            return worldX >= CameraX && worldX < CameraX + ViewportWidth &&
                   worldY >= CameraY && worldY < CameraY + ViewportHeight;
        }
    }
}