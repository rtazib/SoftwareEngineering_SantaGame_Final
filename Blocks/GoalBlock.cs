using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Blocks
{
    /// <summary>
    /// Goal block - Win condition. Hero moet dit bereiken om level te winnen
    /// Heeft animatie (spinning coin effect)
    /// </summary>
    class GoalBlock : Block
    {
        public bool ReachedGoal { get; set; }

        // Animation velden - zorgen voor spinning coin effect
        private int currentFrame = 0;
        private int frameCounter = 0;
        private int frameDelay = 8;      // Frames tussen animatie stap
        private int totalFrames = 12;    // Totaal frames in coin.png
        private int animFrameWidth = 16;
        private int animFrameHeight = 16;
        private int spriteRow = 0;

        public GoalBlock(int x, int y, GraphicsDevice graphics) : base(x, y, graphics)
        {
            BoundingBox = new Rectangle(x, y, 32, 32);
            Passable = true;  // Hero kan doorheen gaan
            Color = Color.White;
            ReachedGoal = false;

            currentFrame = 0;
            frameCounter = 0;
        }

        /// <summary>
        /// Check of held de goal bereikt - zet ReachedGoal flag
        /// Game1 controleert deze flag om level te winnen
        /// </summary>
        public void CheckCollisionWithHero(Hero hero)
        {
            if (BoundingBox.Intersects(hero.HitBox))
            {
                ReachedGoal = true;
                System.Diagnostics.Debug.WriteLine("🎉 GOAL REACHED!");
            }
        }

        // Reset block voor volgende level
        public void Reset()
        {
            ReachedGoal = false;
            currentFrame = 0;
            frameCounter = 0;
        }

        /// <summary>
        /// Update animatie - loopt door coin frames
        /// </summary>
        public override void Update(GameTime gameTime, List<Obstacle> obstacles)
        {
            base.Update(gameTime, obstacles);

            // Animation timer
            frameCounter++;
            if (frameCounter >= frameDelay)
            {
                frameCounter = 0;
                currentFrame++;

                // Loop terug naar begin
                if (currentFrame >= totalFrames)
                {
                    currentFrame = 0;
                }
            }
        }

        /// <summary>
        /// Draw coin met animatie
        /// </summary>
        public override void Draw(SpriteBatch spriteBatch)
        {
            // Selecteer welke frame uit coin.png
            Rectangle sourceRectangle = new Rectangle(
                currentFrame * animFrameWidth,   // X: welke frame
                spriteRow * animFrameHeight,     // Y: enkel rij 0
                animFrameWidth,
                animFrameHeight
            );

            spriteBatch.Draw(Texture, BoundingBox, sourceRectangle, Color);
        }
    }
}