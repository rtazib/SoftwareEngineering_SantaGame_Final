using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SoftwareEngineering_test
{
    /// <summary>
    /// Obstacle class - represents colliders (platforms, etc)
    /// Used for collision detection in game world
    /// Simple data class with collision and drawing methods
    /// </summary>
    internal class Obstacle
    {
        public Rectangle BoundingBox { get; set; }
        private Color color;

        /// <summary>
        /// Constructor - create obstacle at position with dimensions
        /// </summary>
        public Obstacle(int x, int y, int width, int height, Color color)
        {
            BoundingBox = new Rectangle(x, y, width, height);
            this.color = color;
        }

        /// <summary>
        /// Draw obstacle as colored rectangle
        /// pixelTexture = 1x1 white pixel texture (stretched to size)
        /// </summary>
        public void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            spriteBatch.Draw(pixelTexture, BoundingBox, color);
        }

        /// <summary>
        /// Check collision with another rectangle
        /// Used for collision detection checks
        /// </summary>
        public bool Intersects(Rectangle other)
        {
            return BoundingBox.Intersects(other);
        }
    }
}