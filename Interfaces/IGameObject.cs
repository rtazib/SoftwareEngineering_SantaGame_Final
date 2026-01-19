using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Interfaces
{
    /// <summary>
    /// Interface for all game objects (enemies, blocks, hero, etc)
    /// SOLID: Interface Segregation - minimal required methods
    /// Guarantees Update() and Draw() methods exist
    /// </summary>
    internal interface IGameObject
    {
        /// <summary>
        /// Update game logic - called every frame
        /// gameTime = time since last frame (for smooth animations)
        /// obstacles = collision list
        /// </summary>
        void Update(GameTime gameTime, List<Obstacle> obstacles);

        /// <summary>
        /// Draw the object on screen
        /// spriteBatch = drawing context
        /// </summary>
        void Draw(SpriteBatch spriteBatch);
    }
}
