using Microsoft.Xna.Framework.Graphics;
using SoftwareEngineering_test.Enemies;
using System.Collections.Generic;
using static SoftwareEngineering_test.Enums.EnemyTypeContainer;

namespace SoftwareEngineering_test.Factories
{
    /// <summary>
    /// Factory pattern - centraliseer enemy creatie
    /// Texturen en GraphicsDevice passed via constructor (Dependency Injection)
    /// CreateEnemiesForLevel() haalt level config en maakt alle enemies aan
    /// </summary>
    internal class EnemyFactory
    {
        private GraphicsDevice graphics;
        private Texture2D walkerTex;
        private Texture2D jumperTex;
        private Texture2D flyerTex;


        /// <summary>
        /// Constructor - store texturen en graphics device
        /// Dit zorgt dat we ze niet elke frame opnieuw hoeven laden
        /// </summary>
        public EnemyFactory(GraphicsDevice g, Texture2D walker, Texture2D jumper, Texture2D flyer)
        {
            graphics = g;
            walkerTex = walker;
            jumperTex = jumper;
            flyerTex = flyer;
        }

        /// <summary>
        /// Main method - create alle enemies voor een level
        /// Haalt config, loopt door, en maakt enemies aan
        /// Retourneert list van alle enemies
        /// </summary>
        public List<Enemy> CreateEnemiesForLevel(int levelNumber)
        {
            var enemies = new List<Enemy>();
            var config = GetLevelConfig(levelNumber);

            // Loop door config en create enemies
            foreach (var spawn in config)
            {
                var enemy = CreateEnemy(spawn);
                if (enemy != null)
                    enemies.Add(enemy);
            }
            return enemies;
        }

        /// <summary>
        /// Private method - create single enemy op basis van EnemySpawnConfig
        /// Switch expression bepaalt type en geeft juiste constructor
        /// </summary>
        private Enemy CreateEnemy(EnemySpawnConfig spawn)
        {
            return spawn.Type switch
            {
                // Walker: loopt heen en weer tussen LeftBound en RightBound
                EnemyType.Walker => new WalkerEnemy(
                    spawn.X, spawn.Y,
                    spawn.LeftBound, spawn.RightBound,
                    walkerTex, graphics),

                // Jumper: springt op plaats (geen bounds nodig)
                EnemyType.Jumper => new JumperEnemy(
                    spawn.X, spawn.Y,
                    jumperTex, graphics),

                // Flyer: vliegt in rechthoek (alle 4 bounds)
                EnemyType.Flyer => new FlyerEnemy(
                    spawn.X, spawn.Y,
                    spawn.LeftBound, spawn.RightBound,
                    spawn.TopBound, spawn.BottomBound,
                    flyerTex, graphics),

                // Onbekend type
                _ => null
            };
        }

        /// <summary>
        /// Level configuration - bepaalt waar enemies spawnen
        /// Data-driven design: level data los van logic
        /// Voeg nieuwe levels toe met eigen config
        /// </summary>
        private List<EnemySpawnConfig> GetLevelConfig(int levelNumber)
        {
            return levelNumber switch
            {
                // Level 1 - 3 enemies
                1 => new()
                {
                    new() { Type = EnemyType.Walker, X = 200, Y = 420, LeftBound = 250, RightBound = 500 },
                                        new() { Type = EnemyType.Walker, X = 300, Y = 250, LeftBound = 250, RightBound = 380 },

                    new() { Type = EnemyType.Jumper, X = 500, Y = 200 },
                    new() { Type = EnemyType.Flyer, X = 150, Y = 150, LeftBound = 100, RightBound = 500, TopBound = 100, BottomBound = 250 },
                },

                // Level 2 - 4 enemies (moeilijker)
                2 => new()
                {
                    new() { Type = EnemyType.Walker, X = 200, Y = 420, LeftBound = 0, RightBound = 400 },
                    new() { Type = EnemyType.Walker, X = 200, Y = 420, LeftBound = 400, RightBound = 760 },
                    new() { Type = EnemyType.Jumper, X = 300, Y = 250 },
                    new() { Type = EnemyType.Flyer, X = 200, Y = 100, LeftBound = 100, RightBound = 700, TopBound = 80, BottomBound = 300 },
                },

                // Default - geen enemies
                _ => new()
            };
        }
    }
}


