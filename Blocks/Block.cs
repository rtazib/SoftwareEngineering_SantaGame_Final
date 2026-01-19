using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SoftwareEngineering_test.Interfaces;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Blocks
{
    /// <summary>
    /// Base class voor alle block types (platforms, goal, trap, etc)
    /// Implementeert IGameObject - zorgt voor consistent interface
    /// </summary>
    class Block : IGameObject
    {
        // Collision detection - gebruikt door game loop
        public Rectangle BoundingBox { get; set; }

        // Bepaalt of held er doorheen kan gaan (goal/trap blocks kunnen passable zijn)
        public bool Passable { get; set; }

        // Rendering properties
        public Color Color { get; set; }
        public Texture2D Texture { get; set; }

        // Tile positie in de spritesheet (welke tile uit tileset gebruiken)
        protected int tileIndexX = 0;
        protected int tileIndexY = 0;

        // Tile grootte (16x16 per tile in tileset)
        protected int tileWidth = 16;
        protected int tileHeight = 16;

        /// <summary>
        /// Constructor - initialiseert een standaard platform block
        /// Gebruikt groen gras tile (7, 0) uit tileset
        /// </summary>
        public Block(int x, int y, GraphicsDevice graphics)
        {
            BoundingBox = new Rectangle(x, y, 32, 32);
            Passable = false;  // Default: solid platform
            Color = Color.White;

            // spritesheet iceblock locatie
            tileIndexX = 7;
            tileIndexY = 0;

            // Fallback texture als texture niet geladen
            if (Texture == null)
            {
                Texture = new Texture2D(graphics, 1, 1);
                Texture.SetData(new[] { Color.White });
            }
        }

        /// <summary>
        /// Set welke tile uit tileset moet getekend worden
        /// </summary>
        public virtual void SetTileIndex(int indexX, int indexY)
        {
            tileIndexX = indexX;
            tileIndexY = indexY;
        }

        // Update logica - override in subclasses (bijv GoalBlock heeft animatie)
        public virtual void Update(GameTime gameTime, List<Obstacle> obstacles) { }

        /// <summary>
        /// Draw de block op basis van tile index
        /// Berekent welke deel van tileset texture moet getekend
        /// </summary>
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            // Berekeen welke deel van tileset moet getekend
            Rectangle sourceRectangle = new Rectangle(
                tileIndexX * tileWidth,    // X: welke kolom in tileset
                tileIndexY * tileHeight,   // Y: welke rij in tileset
                tileWidth,
                tileHeight
            );

            spriteBatch.Draw(Texture, BoundingBox, sourceRectangle, Color);
        }
    }
}