using Microsoft.Xna.Framework;
using SoftwareEngineering_test.Interfaces;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Managers
{
    /// <summary>
    /// Movement manager - handles movement with collision detection
    /// Checks if new position is valid before moving
    /// Also checks screen boundaries
    /// </summary>
    class MovementManager
    {
        private int screenWidth;
        private int screenHeight;
        private CollisionManager collisionManager;

        public MovementManager(int screenWidth, int screenHeight)
        {
            this.screenWidth = screenWidth;
            this.screenHeight = screenHeight;
            collisionManager = new CollisionManager();
        }

        /// <summary>
        /// Move object - read input, apply speed, check collisions
        /// Updates IMovable.Position if move is valid
        /// futureBox checks potential collision before moving
        /// </summary>
        public void Move(IMovable movable, List<Obstacle> obstacles)
        {
            // Get input direction from keyboard/mouse
            var direction = movable.InputReader.ReadInput();

            // Convert absolute position (mouse) to direction
            if (movable.InputReader.IsDestinationalInput)
            {
                direction -= movable.Position;
                if (direction != Vector2.Zero)
                    direction.Normalize();
            }

            // Apply speed to direction
            direction *= movable.Speed;
            Vector2 nieuwePositie = movable.Position + direction;

            // Create hitbox for collision check (must match visual hitbox!)
            Rectangle futureBox = new Rectangle(
                (int)nieuwePositie.X + 0,
                (int)nieuwePositie.Y + 32,
                32,
                32);

            // Only move if no collision AND within screen bounds
            if (!collisionManager.HasCollision(futureBox, obstacles) &&
                IsPositionValid(nieuwePositie, movable.FrameWidth, movable.FrameHeight))
            {
                movable.Position = nieuwePositie;
            }
        }

        /// <summary>
        /// Check if position is within screen boundaries
        /// </summary>
        private bool IsPositionValid(Vector2 position, int width, int height)
        {
            return position.X >= 0 &&
                   position.X + width <= screenWidth &&
                   position.Y >= 0 &&
                   position.Y + height <= screenHeight;
        }
    }
}