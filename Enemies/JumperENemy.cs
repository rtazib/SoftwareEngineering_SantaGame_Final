using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Enemies
{
    /// <summary>
    /// Springende vijand - Springt elke jumpInterval seconden
    /// Gravity effect - valt omlaag na springen
    /// velocityY track verticale snelheid (voor fysica)
    /// </summary>
    class JumperEnemy : Enemy
    {
        private float jumpTimer = 0f;
        private float jumpInterval = 1.5f;  // Spring elke 1.5 seconden
        private float jumpForce = -8f;      // Initiale upward velocity
        private float velocityY = 0f;       // Verticale snelheid

        public JumperEnemy(int x, int y, Texture2D texture, GraphicsDevice graphics)
            : base(x, y, texture, graphics)
        {
            // Jumper specifieke stats
            Health = 40;
            MaxHealth = 40;
            Damage = 12;
            Speed = 0f;  // Geen horizontale beweging

            // Animation setup
            totalFrames = 5;
            frameDelay = 10;
            frameWidth = 16;
            frameHeight = 20;
            spriteRow = 1;
        }

        /// <summary>
        /// Update movimento - spring met interval
        /// Timer telt af, als het 0 bereikt, spring
        /// </summary>
        protected override void UpdateMovement(GameTime gameTime, List<Obstacle> obstacles)
        {
            // Update timer
            jumpTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Time to jump?
            if (jumpTimer >= jumpInterval)
            {
                velocityY = jumpForce;  // Set upward velocity
                jumpTimer = 0f;
                System.Diagnostics.Debug.WriteLine("🦘 Jumper springt!");
            }

            // Apply gravity
            float gravity = 0.3f;
            velocityY += gravity;
            position.Y += velocityY;

            // Check collision onder enemy
            Rectangle checkBox = new Rectangle(
                (int)position.X,
                (int)position.Y + 32,
                32,
                5);

            bool onGround = false;
            foreach (var obstacle in obstacles)
            {
                if (checkBox.Intersects(obstacle.BoundingBox))
                {
                    position.Y = obstacle.BoundingBox.Top - 32;
                    velocityY = 0f;  // Stop verticale beweging
                    onGround = true;
                    break;
                }
            }

            // Screen boundary check
            if (!onGround && position.Y > 500)
            {
                position.Y = 500;
                velocityY = 0f;
            }
        }
    }
}