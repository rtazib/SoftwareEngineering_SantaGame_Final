using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SoftwareEngineering_test.Interfaces;

namespace SoftwareEngineering_test.Input
{
    /// <summary>
    /// Read mouse input - muis positie op scherm
    /// Implements IInputReader interface
    /// ReadInput() retourneert Vector2 met X,Y positie van muis
    /// </summary>
    internal class MouseReader : IInputReader
    {
        // Property - muis geeft absolute positie, niet direction
        public bool IsDestinationalInput => true;

        /// <summary>
        /// Read mouse state en return positie als Vector2
        /// X = horizontal position op scherm
        /// Y = vertical position op scherm
        /// </summary>
        Vector2 IInputReader.ReadInput()
        {
            MouseState state = Mouse.GetState();
            Vector2 mousePosition = new Vector2(state.X, state.Y);
            return mousePosition;
        }
    }
}