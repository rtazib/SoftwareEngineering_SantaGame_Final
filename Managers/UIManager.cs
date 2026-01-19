using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SoftwareEngineering_test.Managers
{
    /// <summary>
    /// UI manager - handles all screen rendering (menus, HUD, overlays)
    /// Called from Game1.Draw() for different game states
    /// Draws: Start menu, Game over, Victory, HUD (in-game)
    /// </summary>
    class UIManager
    {
        private SpriteFont font;
        private Texture2D blackTexture;
        private Texture2D greenTexture;

        public UIManager(SpriteFont spriteFont)
        {
            font = spriteFont;
        }

        /// <summary>
        /// Initialize textures - create 1x1 colored pixels for backgrounds
        /// </summary>
        public void Initialize(GraphicsDevice graphics)
        {
            blackTexture = new Texture2D(graphics, 1, 1);
            blackTexture.SetData(new[] { Color.Black });

            greenTexture = new Texture2D(graphics, 1, 1);
            greenTexture.SetData(new[] { Color.DarkGreen });
        }

        /// <summary>
        /// Draw start/menu screen
        /// Shows title, controls, and "Press SPACE" prompt
        /// </summary>
        public void DrawStartScreen(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            // Black background
            spriteBatch.Draw(blackTexture, new Rectangle(0, 0, screenWidth, screenHeight), Color.Black);

            // Title
            Vector2 titlePos = new Vector2(screenWidth / 2 - 200, screenHeight / 2 - 150);
            spriteBatch.DrawString(font, " SANTA'S ADVENTURE ", titlePos, Color.Yellow);

            // Instructions
            Vector2 instructionsPos = new Vector2(screenWidth / 2 - 200, screenHeight / 2);
            spriteBatch.DrawString(font, "Reach the yellow goal blocks!", instructionsPos, Color.White);

            // Controls
            Vector2 controlsPos = new Vector2(screenWidth / 2 - 200, screenHeight / 2 + 50);
            spriteBatch.DrawString(font, "Arrow Keys = Move | Space = Jump", controlsPos, Color.White);

            // Start prompt
            Vector2 startPos = new Vector2(screenWidth / 2 - 150, screenHeight / 2 + 150);
            spriteBatch.DrawString(font, "Press SPACE to Start", startPos, Color.Lime);
        }

        /// <summary>
        /// Draw game over screen - show with dark overlay
        /// </summary>
        public void DrawGameOverScreen(SpriteBatch spriteBatch, int screenWidth, int screenHeight, int health)
        {
            // Semi-transparent black overlay
            spriteBatch.Draw(blackTexture, new Rectangle(0, 0, screenWidth, screenHeight), Color.Black * 0.7f);

            // Game Over text
            Vector2 gameoverPos = new Vector2(screenWidth / 2 - 150, screenHeight / 2 - 100);
            spriteBatch.DrawString(font, " GAME OVER ", gameoverPos, Color.Red);

            // Health display
            Vector2 healthPos = new Vector2(screenWidth / 2 - 100, screenHeight / 2);
            spriteBatch.DrawString(font, $"Health: {health}", healthPos, Color.White);

            // Restart prompt
            Vector2 retryPos = new Vector2(screenWidth / 2 - 150, screenHeight / 2 + 100);
            spriteBatch.DrawString(font, "Press SPACE to Restart", retryPos, Color.Lime);
        }

        /// <summary>
        /// Draw victory/level complete screen
        /// </summary>
        public void DrawVictoryScreen(SpriteBatch spriteBatch, int screenWidth, int screenHeight, int currentLevel)
        {
            // Semi-transparent green overlay
            spriteBatch.Draw(greenTexture, new Rectangle(0, 0, screenWidth, screenHeight), Color.DarkGreen * 0.7f);

            // Victory text
            Vector2 victoryPos = new Vector2(screenWidth / 2 - 200, screenHeight / 2 - 100);
            spriteBatch.DrawString(font, " LEVEL COMPLETE! ", victoryPos, Color.Yellow);

            // Level info
            Vector2 levelPos = new Vector2(screenWidth / 2 - 100, screenHeight / 2);
            spriteBatch.DrawString(font, $"Level: {currentLevel}", levelPos, Color.White);

            // Next level prompt
            Vector2 nextPos = new Vector2(screenWidth / 2 - 200, screenHeight / 2 + 100);
            if (currentLevel >= 2)
            {
                spriteBatch.DrawString(font, "Press SPACE to Return to Start", nextPos, Color.Lime);
            }
            else
            {
                spriteBatch.DrawString(font, "Press SPACE for Next Level", nextPos, Color.Lime);
            }
        }

        /// <summary>
        /// Draw HUD (heads-up display) during gameplay
        /// Shows health and current level
        /// </summary>
        public void DrawHUD(SpriteBatch spriteBatch, int health, int level)
        {
            // Health display
            spriteBatch.DrawString(font, $" Health: {health}/100", new Vector2(10, 10), Color.Red);

            // Level display
            spriteBatch.DrawString(font, $" Level: {level}", new Vector2(10, 40), Color.White);
        }

        /// <summary>
        /// Draw game complete/end screen - all levels beaten!
        /// </summary>
        public void DrawEndGameScreen(SpriteBatch spriteBatch, int screenWidth, int screenHeight)
        {
            // Gold background
            spriteBatch.Draw(greenTexture, new Rectangle(0, 0, screenWidth, screenHeight), Color.Gold);

            // Victory text
            Vector2 victoryPos = new Vector2(screenWidth / 2 - 250, screenHeight / 2 - 150);
            spriteBatch.DrawString(font, " GAME COMPLETE! ", victoryPos, Color.Yellow);

            // Congratulations
            Vector2 congratsPos = new Vector2(screenWidth / 2 - 200, screenHeight / 2);
            spriteBatch.DrawString(font, "Congratulations! You Beat All Levels!", congratsPos, Color.White);

            // Return to start prompt
            Vector2 restartPos = new Vector2(screenWidth / 2 - 150, screenHeight / 2 + 100);
            spriteBatch.DrawString(font, "Press SPACE to Return to Start", restartPos, Color.Lime);
        }
    }
}