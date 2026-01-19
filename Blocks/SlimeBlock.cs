using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Blocks
{
    /// <summary>
    /// Slime block - Healing block! Geeft health aan hero als geraakt
    /// </summary>
    class SlimeBlock : Block
    {
        public int Damage { get; set; }
        private bool hasHitHero = false;  // Prevent continuous damage

        public int HealAmount { get; }

        // Animation velden - slime wiggle
        private int currentFrame = 0;
        private int frameCounter = 0;
        private int frameDelay = 10;
        private int totalFrames = 12;    // 3x4 grid of frames
        private int animFrameWidth = 24;
        private int animFrameHeight = 25;
        private int framesPerRow = 4;    // 4 frames per row
        private bool hasHealed;

        public SlimeBlock(int x, int y, GraphicsDevice graphics) : base(x, y, graphics)
        {
            BoundingBox = new Rectangle(x - 5, y - 10, 50, 50);
            Passable = true;
            Color = Color.White;
            HealAmount = 25;  // Hoeveel health terug
            currentFrame = 0;
            frameCounter = 0;
        }

        /// <summary>
        /// Check collision met hero - HEAL hero
        /// </summary>
        public void CheckCollisionWithHero(Hero hero)
        {
            if (BoundingBox.Intersects(hero.HitBox))
            {
                if (!hasHealed)
                {
                    hero.Health += HealAmount;

                    // ✅ CAP op MaxHealth
                    if (hero.Health > hero.MaxHealth)
                        hero.Health = hero.MaxHealth;

                    hasHealed = true;
                    System.Diagnostics.Debug.WriteLine($"💚 HEALED! +{HealAmount} health");
                }
            }
            else
            {
                hasHealed = false;  // Reset voor volgende keer
            }
        }

        public void Reset()
        {
            hasHealed = false;
            currentFrame = 0;
            frameCounter = 0;
        }

        /// <summary>
        /// Update animatie
        /// </summary>
        public override void Update(GameTime gameTime, List<Obstacle> obstacles)
        {
            base.Update(gameTime, obstacles);

            frameCounter++;
            if (frameCounter >= frameDelay)
            {
                frameCounter = 0;
                currentFrame++;

                if (currentFrame >= totalFrames)
                {
                    currentFrame = 0;
                }
            }
        }

        /// <summary>
        /// Draw slime met animatie
        /// Spritesheet is 4 frames wide (framesPerRow = 4)
        /// Dit zorgt dat we correct grid kunnen berekenen
        /// </summary>
        public override void Draw(SpriteBatch spriteBatch)
        {
            // Convert frame number naar x,y in grid
            int frameX = currentFrame % framesPerRow;   // Kolom (0-3)
            int frameY = currentFrame / framesPerRow;   // Rij (0-2)

            Rectangle sourceRectangle = new Rectangle(
                frameX * animFrameWidth,   // X position in spritesheet
                frameY * animFrameHeight,  // Y position in spritesheet
                animFrameWidth,
                animFrameHeight
            );

            spriteBatch.Draw(Texture, BoundingBox, sourceRectangle, Color);
        }
    }
}