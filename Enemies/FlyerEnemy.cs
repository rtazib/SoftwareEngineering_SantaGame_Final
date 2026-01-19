using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Enemies
{
    /// <summary>
    /// Vliegende vijand - Patrouille in rechthoek patroon
    /// Beweegt in X en Y richting, bounced bij grenzen
    /// Geen gravity - vliegt vrij
    /// </summary>
    class FlyerEnemy : Enemy
    {
        private int patrolLeftBound;
        private int patrolRightBound;
        private int patrolTopBound;
        private int patrolBottomBound;
        private int directionX = 1;
        private int directionY = 1;

        public FlyerEnemy(int x, int y, int leftBound, int rightBound,
                         int topBound, int bottomBound,
                         Texture2D texture, GraphicsDevice graphics)
            : base(x, y, texture, graphics)
        {
            patrolLeftBound = leftBound;
            patrolRightBound = rightBound;
            patrolTopBound = topBound;
            patrolBottomBound = bottomBound;

            // Flyer specifieke stats
            Health = 60;
            MaxHealth = 60;
            Damage = 20;
            Speed = 2.5f;

            // Animation setup
            totalFrames = 4;
            frameDelay = 12;
            frameWidth = 32;
            frameHeight = 32;
            spriteRow = 1;
        }

        /// <summary>
        /// Update movimento - vliegen in rechthoek
        /// X en Y bouncer apart bij grenzen
        /// </summary>
        protected override void UpdateMovement(GameTime gameTime, List<Obstacle> obstacles)
        {
            // Beweeg in beide richtingen
            position.X += directionX * Speed;
            position.Y += directionY * (Speed * 0.5f);  // Y is langzamer

            // Check X grenzen
            if (position.X <= patrolLeftBound)
            {
                directionX = 1;
                position.X = patrolLeftBound;
            }
            else if (position.X >= patrolRightBound)
            {
                directionX = -1;
                position.X = patrolRightBound;
            }

            // Check Y grenzen
            if (position.Y <= patrolTopBound)
            {
                directionY = 1;
                position.Y = patrolTopBound;
            }
            else if (position.Y >= patrolBottomBound)
            {
                directionY = -1;
                position.Y = patrolBottomBound;
            }
        }
    }
}