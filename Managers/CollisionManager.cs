using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Managers
{
    /// <summary>
    /// Collision manager - low level collision detection
    /// Checks Rectangle collisions against obstacles
    /// Used by movement and enemy AI systems
    /// </summary>
    class CollisionManager
    {
        /// <summary>
        /// Check if rectangle collides with ANY obstacle
        /// Returns true/false - doesn't care which obstacle
        /// Used for quick collision checks (can move here?)
        /// </summary>
        public bool HasCollision(Rectangle box, List<Obstacle> obstacles)
        {
            foreach (var obstacle in obstacles)
            {
                if (box.Intersects(obstacle.BoundingBox))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Get the specific obstacle that's colliding
        /// Returns the Obstacle object, or null if no collision
        /// Used when you need to know WHICH obstacle was hit
        /// </summary>
        public Obstacle GetCollidingObstacle(Rectangle box, List<Obstacle> obstacles)
        {
            foreach (var obstacle in obstacles)
            {
                if (box.Intersects(obstacle.BoundingBox))
                {
                    return obstacle;
                }
            }
            return null;
        }
    }
}