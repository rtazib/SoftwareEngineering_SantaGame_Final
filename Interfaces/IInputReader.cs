using Microsoft.Xna.Framework;

namespace SoftwareEngineering_test.Interfaces
{
    /// <summary>
    /// Interface for input readers - keyboard, mouse, controller, etc
    /// SOLID: Interface Segregation - alleen wat nodig is
    /// Allows swapping between different input types
    /// </summary>
    interface IInputReader
    {
        /// <summary>
        /// Read input en return als Vector2
        /// Keyboard: direction (-1, 0, 1)
        /// Mouse: absolute position (X, Y)
        /// </summary>
        Vector2 ReadInput();

        /// <summary>
        /// Property - bepaalt input type
        /// false = continuous (keyboard direction)
        /// true = destinational (mouse position)
        /// </summary>
        bool IsDestinationalInput { get; }
    }
}