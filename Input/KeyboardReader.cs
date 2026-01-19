using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SoftwareEngineering_test.Interfaces;

namespace SoftwareEngineering_test.Input
{
    /// <summary>
    /// Read keyboard input - arrow keys voor movement
    /// Implements IInputReader interface
    /// ReadInput() retourneert Vector2 met direction (-1, 0, 1)
    /// </summary>
    internal class KeyboardReader : IInputReader
    {
        // Property - dit is continuous input, niet discrete (1 press)
        public bool IsDestinationalInput => false;

        /// <summary>
        /// Read keyboard state en convert naar direction vector
        /// Left/Right = X axis (-1 or 1)
        /// Up/Down = Y axis (-1 or 1)
        /// Multiple keys kan ingedrukt zijn tegelijk
        /// </summary>
        public Vector2 ReadInput()
        {
            KeyboardState state = Keyboard.GetState();
            Vector2 direction = Vector2.Zero;

            // Check directional keys
            if (state.IsKeyDown(Keys.Left))
                direction.X -= 1;

            if (state.IsKeyDown(Keys.Right))
                direction.X += 1;

            if (state.IsKeyDown(Keys.Up))
                direction.Y -= 1;

            if (state.IsKeyDown(Keys.Down))
                direction.Y += 1;

            return direction;
        }
    }
}