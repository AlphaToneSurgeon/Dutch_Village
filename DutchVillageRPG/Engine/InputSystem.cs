// Engine/InputSystem.cs
namespace DutchVillageRPG.Engine
{
    public enum InputAction
    {
        MoveNorth,
        MoveSouth,
        MoveEast,
        MoveWest,
        Action,      // Interagir avec NPC, ouvrir coffre
        Pickup       // Ramasser explicitement
    }

    public class InputSystem
    {
        // Mapper les touches aux actions
        public static InputAction? GetActionFromKey(string key)
        {
            return key.ToLower() switch
            {
                // Déplacement Nord
                "arrowup" or "w" or "z" => InputAction.MoveNorth,
                
                // Déplacement Sud
                "arrowdown" or "s" => InputAction.MoveSouth,
                
                // Déplacement Est
                "arrowright" or "d" => InputAction.MoveEast,
                
                // Déplacement Ouest
                "arrowleft" or "a" or "q" => InputAction.MoveWest,
                
                // Action / Interaction
                " " or "e" or "enter" => InputAction.Action,
                
                // Ramasser
                "f" or "r" => InputAction.Pickup,
                
                _ => null
            };
        }

        // Convertir action en direction
        public static Direction? GetDirectionFromAction(InputAction action)
        {
            return action switch
            {
                InputAction.MoveNorth => Direction.North,
                InputAction.MoveSouth => Direction.South,
                InputAction.MoveEast => Direction.East,
                InputAction.MoveWest => Direction.West,
                _ => null
            };
        }
    }
}
