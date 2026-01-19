using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SoftwareEngineering_test.Interfaces
{
    /// <summary>
    /// Interface for movable objects - hero, enemies that can move
    /// SOLID: Interface Segregation - only movement-related properties
    /// Separates "can move" from "is a game object"
    /// </summary>
    internal interface IMovable
    {
        /// <summary>
        /// World position - X, Y coordinates
        /// </summary>
        Vector2 Position { get; set; }

        /// <summary>
        /// Movement speed - how fast object moves
        /// </summary>
        Vector2 Speed { get; set; }

        /// <summary>
        /// Input reader - keyboard, mouse, controller, etc
        /// Determines how object receives input
        /// </summary>
        IInputReader InputReader { get; set; }

        /// <summary>
        /// Sprite effect - flip/rotate/mirror sprite
        /// Used for facing direction (left/right)
        /// </summary>
        SpriteEffects CurrentSpriteEffect { get; set; }

        /// <summary>
        /// Sprite dimensions - width and height of animation frame
        /// </summary>
        int FrameWidth { get; }
        int FrameHeight { get; }
    }
}