using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SoftwareEngineering_test.Blocks;

namespace SoftwareEngineering_test.Factories
{
    /// <summary>
    /// Factory pattern - centraliseer block creatie
    /// Switch statement bepaalt welk block type aangemaakt wordt
    /// Game1 roept dit aan ipv rechtstreeks new Block() te doen
    /// </summary>
    internal class BlockFactory
    {
        /// <summary>
        /// Create block op basis van blockType integer
        /// 0 = empty, 1 = normal, 2 = goal, 3 = trap, 4 = slime
        /// Static method - kan direct aangeroepen zonder instance
        /// </summary>
        public static Block CreateBlock(int blockType, int x, int y, GraphicsDevice graphics)
        {
            Block newBlock = null;

            switch (blockType)
            {
                case 0:
                    // Empty tile - geen block
                    return null;

                case 1:
                    // Normal platform block
                    newBlock = new Block(x, y, graphics);
                    newBlock.Color = Color.Gray;
                    newBlock.Passable = false;
                    break;

                case 2:
                    // Goal block - win condition
                    newBlock = new GoalBlock(x, y, graphics);
                    break;

                case 3:
                    // Trap block - damage on touch
                    newBlock = new TrapBlock(x, y, graphics);
                    break;

                case 4:
                    // Slime block - slow on touch
                    newBlock = new SlimeBlock(x, y, graphics);
                    break;
            }

            return newBlock;
        }
    }
}