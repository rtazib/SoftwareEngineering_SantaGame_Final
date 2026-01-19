using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Enemies
{
    /// <summary>
    /// Loopende vijand - Patrouille heen en weer tussen bounds
    /// Direction 1 = rechts, -1 = links
    /// ApplyGravity zorgt dat het op grond blijft
    /// </summary>
    class WalkerEnemy : Enemy
    {
        private int patrolLeftBound;
        private int patrolRightBound;
        private int direction = 1;  // 1 = right, -1 = left

        public WalkerEnemy(int x, int y, int leftBound, int rightBound,
                          Texture2D texture, GraphicsDevice graphics)
            : base(x, y, texture, graphics)
        {
            patrolLeftBound = leftBound;
            patrolRightBound = rightBound;

            // Walker specifieke stats
            Health = 50;
            MaxHealth = 50;
            Damage = 15;
            Speed = 1.5f;

            // Animation setup
            totalFrames = 12;
            frameDelay = 8;
            frameWidth = 32;
            frameHeight = 32;
            spriteRow = 1;
        }

        /// <summary>
        /// Update movimento - loop heen en weer
        /// Check grenzen en draai om als nodig
        /// </summary>
        protected override void UpdateMovement(GameTime gameTime, List<Obstacle> obstacles)
        {
            // Beweeg in direction
            position.X += direction * Speed;

            // Check grenzen
            if (position.X <= patrolLeftBound)
            {
                direction = 1;
                position.X = patrolLeftBound;
            }
            else if (position.X >= patrolRightBound)
            {
                direction = -1;
                position.X = patrolRightBound;
            }

            ApplyGravity(obstacles);
        }

        /// <summary>
        /// Gravity logic - zorg dat enemy op grond blijft
        /// </summary>
        private void ApplyGravity(List<Obstacle> obstacles)
        {
            float gravity = 0.3f;
            position.Y += gravity;

            // Check onder enemy voor obstacles
            Rectangle checkBox = new Rectangle(
                (int)position.X,
                (int)position.Y + 32,
                32,
                5);

            foreach (var obstacle in obstacles)
            {
                if (checkBox.Intersects(obstacle.BoundingBox))
                {
                    position.Y = obstacle.BoundingBox.Top - 32;
                    break;
                }
            }
        }
    }
}