using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SoftwareEngineering_test.Interfaces;
using System.Collections.Generic;

namespace SoftwareEngineering_test.Enemies
{
    /// <summary>
    /// Abstract base class voor alle enemy types
    /// Template Method pattern: Update() call UpdateMovement() (abstract)
    /// Subclasses implementeren eigen movimento logica
    /// </summary>
    internal abstract class Enemy : IGameObject
    {
        protected Texture2D texture;
        protected Vector2 position;
        protected Rectangle boundingBox;
        protected Color color;

        // Stats
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Damage { get; set; }
        public float Speed { get; set; }
        public Rectangle BoundingBox => boundingBox;

        protected bool hasHitHero = false;  // Prevent continuous damage

        // Animation fields
        protected int currentFrame = 0;
        protected int frameCounter = 0;
        protected int frameDelay = 10;
        protected int totalFrames = 8;
        protected int frameWidth = 32;
        protected int frameHeight = 32;
        protected int spriteRow = 0;

        /// <summary>
        /// Constructor - alle enemies starten met base stats
        /// Subclasses override deze voor eigen stats
        /// </summary>
        public Enemy(int x, int y, Texture2D enemyTexture, GraphicsDevice graphics)
        {
            position = new Vector2(x, y);
            texture = enemyTexture;
            boundingBox = new Rectangle(x, y, 32, 32);
            color = Color.White;

            // Default stats
            Health = 100;
            MaxHealth = 100;
            Damage = 10;
            Speed = 2f;

            // Fallback texture
            if (texture == null)
            {
                texture = new Texture2D(graphics, 1, 1);
                texture.SetData(new[] { Color.White });
            }
        }

        /// <summary>
        /// Main update - TEMPLATE METHOD PATTERN
        /// Stap 1: UpdateMovement() - subclass specifiek
        /// Stap 2: UpdateAnimation() - standaard
        /// Stap 3: Sync bounding box
        /// </summary>
        public virtual void Update(GameTime gameTime, List<Obstacle> obstacles)
        {
            UpdateMovement(gameTime, obstacles);  // Subclass implementeert dit
            UpdateAnimation();
            boundingBox = new Rectangle((int)position.X, (int)position.Y, 32, 32);
        }

        /// <summary>
        /// Abstract method - elke subclass implementeert eigen movimento
        /// WalkerEnemy: loopt heen en weer
        /// FlyerEnemy: vliegt in rechthoek
        /// JumperEnemy: springt
        /// </summary>
        protected abstract void UpdateMovement(GameTime gameTime, List<Obstacle> obstacles);

        /// <summary>
        /// Standard animation update - frame loopen
        /// </summary>
        protected virtual void UpdateAnimation()
        {
            frameCounter++;

            if (frameCounter >= frameDelay)
            {
                frameCounter = 0;
                currentFrame++;

                if (currentFrame >= totalFrames)
                {
                    currentFrame = 0;  // Loop terug
                }
            }
        }

        /// <summary>
        /// Draw enemy met animation frame selectie
        /// </summary>
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            Rectangle sourceRectangle = new Rectangle(
                currentFrame * frameWidth,   // Welke frame
                spriteRow * frameHeight,     // Welke rij
                frameWidth,
                frameHeight
            );

            spriteBatch.Draw(
                texture,
                new Rectangle((int)position.X - 30, (int)position.Y - 30, 32 + 30, 32 + 30),
                sourceRectangle,
                Color.White
            );
        }

        /// <summary>
        /// Check collision met hero - damage 1x
        /// </summary>
        public virtual void CheckCollisionWithHero(Hero hero)
        {
            if (BoundingBox.Intersects(hero.HitBox))
            {
                if (!hasHitHero)
                {
                    hero.TakeDamage(Damage);
                    hasHitHero = true;
                    System.Diagnostics.Debug.WriteLine($"💥 Enemy hit hero! Damage: {Damage}");
                }
            }
            else
            {
                hasHitHero = false;
            }
        }

        public virtual void TakeDamage(int damage)
        {
            Health -= damage;
            System.Diagnostics.Debug.WriteLine($"Enemy took {damage} damage! Health: {Health}");
        }

        public bool IsAlive => Health > 0;
    }
}