using SoftwareEngineering_test.Enums;

namespace SoftwareEngineering_test.Managers
{
    /// <summary>
    /// Scene manager - simple state machine for game states
    /// Tracks current state (Start, Playing, GameOver, Victory, etc)
    /// Game1 checks CurrentState to determine what to draw/update
    /// </summary>
    class SceneManager
    {
        public GameState CurrentState { get; set; }

        /// <summary>
        /// Constructor - start at Start menu
        /// </summary>
        public SceneManager()
        {
            CurrentState = GameState.Start;
        }

        /// <summary>
        /// Transition to new state
        /// Called when state changes (menu → playing, playing → gameover, etc)
        /// </summary>
        public void TransitionTo(GameState newState)
        {
            CurrentState = newState;
        }
    }
}