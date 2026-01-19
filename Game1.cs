using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SoftwareEngineering_test.Blocks;
using SoftwareEngineering_test.Enemies;
using SoftwareEngineering_test.Enums;
using SoftwareEngineering_test.Factories;
using SoftwareEngineering_test.Input;
using SoftwareEngineering_test.Interfaces;
using SoftwareEngineering_test.Managers;
using System.Collections.Generic;

namespace SoftwareEngineering_test
{
    public class Game1 : Game
    {
        private EnemyFactory enemyFactory;

        // Audio 
        private SoundEffect jumpSound;

        private CollisionHandler collisionHandler = new();
        private SceneManager sceneManager;

        // Graphics & Rendering
        private Texture2D pixelTexture;
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont font;

        // Game State
        private GameState gameState;
        private LevelManager levelManager;
        private UIManager uiManager;

        // Background
        private Texture2D backgroundTexture;
        private Texture2D background1Texture;
        private Texture2D background2Texture;

        // Tile 
        private Texture2D tilesetTexture;
        private Texture2D coinTexture;
        private Texture2D slimeTexture;


        // Hero & Input
        private Hero hero;
        private Texture2D _heroTexture;
        private MovementManager movementManager;
        private CollisionManager collisionManager;

        // Enemy textures
        private Texture2D enemyWalkerTexture;
        private Texture2D enemyJumperTexture;
        private Texture2D enemyFlyerTexture;

        // Level Management
        private List<Obstacle> obstacles;
        private int[,] gameboard;
        private List<Block> blocks;

        // ✅ ENEMIES
        private List<Enemy> enemies;

        // Input tracking (to prevent multiple key presses)
        private KeyboardState previousKeyState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {

            // ✅ Initialize game state
            sceneManager = new SceneManager();
            sceneManager.TransitionTo(GameState.Playing);

            previousKeyState = Keyboard.GetState();

            // ✅ Initialize managers
            movementManager = new MovementManager(865, 510);
            collisionManager = new CollisionManager();
            levelManager = new LevelManager();

            // ✅ Initialize lists
            obstacles = new List<Obstacle>();
            blocks = new List<Block>();
            enemies = new List<Enemy>();  // ✅ ENEMIES LIJST

            // ✅ UIManager will be initialized in LoadContent (needs font)
            base.Initialize();

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _heroTexture = Content.Load<Texture2D>("SpriteHero");
            font = Content.Load<SpriteFont>("Arial");

            jumpSound = Content.Load<SoundEffect>("jump");


            background1Texture = Content.Load<Texture2D>("background_level1");
            background2Texture = Content.Load<Texture2D>("background_level2");

            tilesetTexture = Content.Load<Texture2D>("world_tileset");
            coinTexture = Content.Load<Texture2D>("goalBlock");
            slimeTexture = Content.Load<Texture2D>("trapBlock");

            enemyWalkerTexture = Content.Load<Texture2D>("enemy_walker");
            enemyJumperTexture = Content.Load<Texture2D>("enemy_jumper");
            enemyFlyerTexture = Content.Load<Texture2D>("enemy_flyer");

            pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            pixelTexture.SetData(new[] { Color.White });

            uiManager = new UIManager(font);
            uiManager.Initialize(GraphicsDevice);
            enemyFactory = new EnemyFactory(GraphicsDevice, enemyWalkerTexture, enemyJumperTexture, enemyFlyerTexture);

            LoadLevel(1);
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState currentKeyState = Keyboard.GetState();

            // ✅ Always allow escape to exit
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                currentKeyState.IsKeyDown(Keys.Escape))
                Exit();

            // ✅ Game state machine
            switch (gameState)
            {
                case GameState.Start:
                    UpdateStartScreen(currentKeyState);
                    break;

                case GameState.Playing:
                    UpdateGameplay(gameTime, currentKeyState);
                    break;

                case GameState.Victory:
                    UpdateVictoryScreen(currentKeyState);
                    break;

                case GameState.GameOver:
                    UpdateGameOverScreen(currentKeyState);
                    break;

                case GameState.EndGame:
                    UpdateEndGameScreen(currentKeyState);
                    break;
            }

            previousKeyState = currentKeyState;
            base.Update(gameTime);
        }

        private void UpdateStartScreen(KeyboardState currentKeyState)
        {
            // ✅ Start game on SPACE (only once per press)
            if (currentKeyState.IsKeyDown(Keys.Space) && previousKeyState.IsKeyUp(Keys.Space))
            {
                StartNewGame();
            }
        }

        private void UpdateGameplay(GameTime gameTime, KeyboardState currentKeyState)
        {
            // ✅ Update blocks
            foreach (var block in blocks)
                block.Update(gameTime, obstacles);

            // ✅ Update hero
            hero.Update(gameTime, obstacles);

            // ✅ UPDATE ENEMIES
            foreach (var enemy in enemies)
                enemy.Update(gameTime, obstacles);

            // ✅ Check trap collisions (damage)
            CheckTrapCollisions();
            CheckGoalCollision();
            CheckSlimeCollisions();
            CheckEnemyCollisions();
            collisionHandler.CheckAllCollisions(hero, enemies, blocks);

            // ✅ Check if hero died
            if (hero.Health <= 0)
            {
                gameState = GameState.GameOver;
            }
        }

        private void UpdateVictoryScreen(KeyboardState currentKeyState)
        {
            // ✅ Continue to next level on SPACE
            if (currentKeyState.IsKeyDown(Keys.Space) && previousKeyState.IsKeyUp(Keys.Space))
            {
                NextLevel();
            }
        }

        private void UpdateGameOverScreen(KeyboardState currentKeyState)
        {
            // ✅ Restart game on SPACE
            if (currentKeyState.IsKeyDown(Keys.Space) && previousKeyState.IsKeyUp(Keys.Space))
            {
                StartNewGame();
            }
        }

        private void UpdateEndGameScreen(KeyboardState currentKeyState)
        {
            // ✅ Return to start on SPACE
            if (currentKeyState.IsKeyDown(Keys.Space) && previousKeyState.IsKeyUp(Keys.Space))
            {
                StartNewGame();
            }
        }

        private void CheckTrapCollisions()
        {
            foreach (var block in blocks)
            {
                if (block is TrapBlock trap)
                {
                    trap.CheckCollisionWithHero(hero);
                }
            }
        }
        private void CheckSlimeCollisions()
        {
            foreach (var block in blocks)
            {
                if (block is SlimeBlock slime)
                {
                    slime.CheckCollisionWithHero(hero);
                }
            }
        }

        private void CheckGoalCollision()
        {
            foreach (var block in blocks)
            {
                if (block is GoalBlock goal)
                {
                    goal.CheckCollisionWithHero(hero);
                    if (goal.ReachedGoal)
                    {
                        gameState = GameState.Victory;
                    }
                }
            }
        }

        // ✅ NEW: Check collisions met enemies
        private void CheckEnemyCollisions()
        {
            foreach (var enemy in enemies)
            {
                enemy.CheckCollisionWithHero(hero);
            }
        }

        private void StartNewGame()
        {
            gameState = GameState.Playing;
            levelManager.CurrentLevel = 1;
            LoadLevel(1);
        }

        private void NextLevel()
        {
            levelManager.CurrentLevel++;

            // ✅ Loop back to level 1 if beat level 2
            if (levelManager.CurrentLevel > 2)
            {
                gameState = GameState.EndGame;
                return;
            }

            LoadLevel(levelManager.CurrentLevel);
            gameState = GameState.Playing;
        }

        private void LoadLevel(int levelNumber)
        {
            // ✅ Clear previous level
            blocks.Clear();
            obstacles.Clear();
            enemies.Clear();

            // ✅ Get gameboard for level
            gameboard = levelManager.GetLevel(levelNumber);

            // ✅ Create blocks from gameboard
            CreateBlocks();
            enemies = enemyFactory.CreateEnemiesForLevel(levelNumber);  // ← ENIGE enemy line

            // ✅ Create obstacles from non-passable blocks
            foreach (var block in blocks)
            {
                if (!block.Passable)
                {
                    obstacles.Add(new Obstacle(
                        block.BoundingBox.X,
                        block.BoundingBox.Y,
                        block.BoundingBox.Width,
                        block.BoundingBox.Height,
                        block.Color));
                }
            }

            // ✅ Select background per level
            if (levelNumber == 1)
            {
                backgroundTexture = background1Texture;
            }
            else if (levelNumber == 2)
            {
                backgroundTexture = background2Texture;
            }

            // ✅ Reset hero
            IInputReader input = new KeyboardReader();
            hero = new Hero(_heroTexture, input, movementManager, jumpSound);
            hero.Health = hero.MaxHealth;
        }
        private void CreateBlocks()
        {
            for (int row = 0; row < gameboard.GetLength(0); row++)
            {
                for (int col = 0; col < gameboard.GetLength(1); col++)
                {
                    int blockType = gameboard[row, col];
                    int x = col * 32;
                    int y = row * 32;

                    Block block = BlockFactory.CreateBlock(blockType, x, y, GraphicsDevice);

                    if (block != null)
                    {
                        if (block is TrapBlock)
                        {
                            block.Texture = slimeTexture;
                        }
                        else if (block is SlimeBlock) 
                        {
                            block.Texture = slimeTexture; 
                        }
                        else if (block is GoalBlock)
                        {
                            block.Texture = coinTexture;
                        }
                        else
                        {
                            block.Texture = tilesetTexture;
                            block.Color = Color.White;
                        }

                        blocks.Add(block);
                    }
                }
            }
        }



        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();

            switch (gameState)
            {
                case GameState.Start:
                    DrawStartScreen();
                    break;

                case GameState.Playing:
                    DrawGameplay();
                    break;

                case GameState.Victory:
                    DrawVictoryScreen();
                    break;

                case GameState.GameOver:
                    DrawGameOverScreen();
                    break;

                case GameState.EndGame:
                    DrawEndGameScreen();
                    break;
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawStartScreen()
        {
            uiManager.DrawStartScreen(_spriteBatch, 865, 510);
        }

        private void DrawGameplay()
        {
            // ✅ VOEG TOE BOVENAAN - Draw background EERST!
            _spriteBatch.Draw(
                backgroundTexture,
                new Rectangle(0, 0, 865, 510),
                Color.White);

            // ✅ DAN tekenen de rest erop
            foreach (var block in blocks)
                block.Draw(_spriteBatch);

            foreach (var enemy in enemies)
                enemy.Draw(_spriteBatch);

            hero.Draw(_spriteBatch);

           

            // ✅ HUD
            uiManager.DrawHUD(_spriteBatch, hero.Health, levelManager.CurrentLevel);
        }

        private void DrawVictoryScreen()
        {
            // ✅ Draw previous level in background (semi-transparent)
            foreach (var block in blocks)
                block.Draw(_spriteBatch);

            foreach (var enemy in enemies)
                enemy.Draw(_spriteBatch);

            hero.Draw(_spriteBatch);

            // ✅ Draw victory UI on top
            uiManager.DrawVictoryScreen(_spriteBatch, 865, 510, levelManager.CurrentLevel);
        }

        private void DrawGameOverScreen()
        {
            // ✅ Draw previous level in background (semi-transparent)
            foreach (var block in blocks)
                block.Draw(_spriteBatch);

            foreach (var enemy in enemies)
                enemy.Draw(_spriteBatch);

            hero.Draw(_spriteBatch);

            // ✅ Draw game over UI on top
            uiManager.DrawGameOverScreen(_spriteBatch, 865, 510, hero.Health);
        }

        private void DrawEndGameScreen()
        {
            uiManager.DrawEndGameScreen(_spriteBatch, 865, 510);
        }
    }
}