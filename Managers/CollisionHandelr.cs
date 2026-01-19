using SoftwareEngineering_test.Blocks;
using SoftwareEngineering_test.Enemies;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Managers
{
    /// <summary>
    /// Collision handler - check collisions between hero and game objects
    /// Called every frame in Game1.Update()
    /// Delegates to specific methods for each collision type
    /// </summary>
    class CollisionHandler
    {
        private CollisionManager collisionManager = new CollisionManager();

        /// <summary>
        /// Main method - check all collisions
        /// Loops through traps, goal, and enemies
        /// </summary>
        public void CheckAllCollisions(Hero hero, List<Enemy> enemies, List<Block> blocks)
        {
            CheckTrapCollisions(hero, blocks);
            CheckGoalCollision(hero, blocks);
            CheckEnemyCollisions(hero, enemies);
        }

        /// <summary>
        /// Check if hero touches trap blocks - calls TrapBlock.CheckCollisionWithHero()
        /// TrapBlock handles damage internally
        /// </summary>
        private void CheckTrapCollisions(Hero hero, List<Block> blocks)
        {
            foreach (var block in blocks)
            {
                if (block is TrapBlock trap)
                    trap.CheckCollisionWithHero(hero);
            }
        }

        /// <summary>
        /// Check if hero reaches goal block - calls GoalBlock.CheckCollisionWithHero()
        /// GoalBlock sets ReachedGoal flag
        /// </summary>
        private void CheckGoalCollision(Hero hero, List<Block> blocks)
        {
            foreach (var block in blocks)
            {
                if (block is GoalBlock goal)
                {
                    goal.CheckCollisionWithHero(hero);
                }
            }
        }

        /// <summary>
        /// Check if enemy touches hero - calls Enemy.CheckCollisionWithHero()
        /// Enemy handles damage internally
        /// </summary>
        private void CheckEnemyCollisions(Hero hero, List<Enemy> enemies)
        {
            foreach (var enemy in enemies)
                enemy.CheckCollisionWithHero(hero);
        }
    }
}