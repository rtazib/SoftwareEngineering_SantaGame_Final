using static SoftwareEngineering_test.Enums.EnemyTypeContainer;

namespace SoftwareEngineering_test
{
    /// <summary>
    /// Data class - bevat informatie voor enemy spawn
    /// Used by EnemyFactory om enemies aan te maken
    /// Separates level data van factory logic
    /// </summary>
    class EnemySpawnConfig
    {
        public EnemyType Type { get; set; }        // Walker, Jumper, Flyer
        public int X { get; set; }                 // Start X positie
        public int Y { get; set; }                 // Start Y positie
        public int LeftBound { get; set; }         // Walker/Flyer: min X
        public int RightBound { get; set; }        // Walker/Flyer: max X
        public int TopBound { get; set; }          // Flyer: min Y
        public int BottomBound { get; set; }       // Flyer: max Y
    }
}