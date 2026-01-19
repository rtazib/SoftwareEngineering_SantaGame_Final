using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SoftwareEngineering_test.Interfaces;
using SoftwareEngineering_test.Managers;
using System.Collections.Generic;

namespace SoftwareEngineering_test
{




    /// <summary>
    /// Hero class - the player character
    /// Implements IGameObject (Update, Draw) and IMovable (movement properties)
    /// Handles gravity, jumping, animation, health, and collision
    /// </summary>
    class Hero : IGameObject, IMovable
    {
        private Texture2D texture;
        private Animation animation;
        private Vector2 positie;
        private Vector2 snelheid;
        private IInputReader inputReader;
        private SpriteEffects currentSpriteEffect = SpriteEffects.None;
        private MovementManager movementManager;
        private SoundEffect jumpSound;

        // Physics
        private Vector2 velocity = Vector2.Zero;      // Vertical motion (gravity)
        private bool isGrounded = false;
        private const float gravity = 0.5f;
        private const float jumpForce = -12f;

        // Stats
        public int Health { get; set; }
        public int MaxHealth { get; set; }

        /// <summary>
        /// Visual bounding box - matches sprite size
        /// </summary>
        public Rectangle BoundingBox
        {
            get => new Rectangle((int)positie.X, (int)positie.Y, FrameWidth, FrameHeight);
        }

        /// <summary>
        /// Collision hitbox - smaller than visual (for gameplay feel)
        /// Adjusted offset to match sprite hitbox properly
        /// </summary>
        public Rectangle HitBox
        {
            get
            {
                int hitboxX = (int)positie.X + 0;
                int hitboxY = (int)positie.Y + 32;
                int hitboxWidth = 32;
                int hitboxHeight = 32;
                return new Rectangle(hitboxX, hitboxY, hitboxWidth, hitboxHeight);
            }
        }

        // IMovable implementation
        public Vector2 Position { get => positie; set => positie = value; }
        public Vector2 Speed { get => snelheid; set => snelheid = value; }
        public IInputReader InputReader { get => inputReader; set => inputReader = value; }
        public SpriteEffects CurrentSpriteEffect { get => currentSpriteEffect; set => currentSpriteEffect = value; }
        public int FrameWidth => 96;
        public int FrameHeight => 96;

        /// <summary>
        /// Constructor - initialize hero with texture and input reader
        /// Sets up animation frames from spritesheet
        /// </summary>
        public Hero(Texture2D texture, IInputReader inputReader, MovementManager movementManager, SoundEffect sound = null)
        {
            this.texture = texture;
            this.inputReader = inputReader;
            this.movementManager = movementManager;

            animation = new Animation();
            jumpSound = sound;

            // Load animation frames (8 frames of 96x96 pixels at row 96)
            animation.GetFramesFromTextureRow(
                frameWidth: 96,
                frameHeight: 96,
                numberOfFrames: 8,
                startY: 96
            );

            // Initial values
            positie = new Vector2(0, 200);
            snelheid = new Vector2(3, 3);
            Health = 100;
            MaxHealth = 100;
        }

        /// <summary>
        /// Main update - handle gravity, jumping, collisions, and animation
        /// </summary>
        public void Update(GameTime gameTime, List<Obstacle> obstacles)
        {
            // Apply gravity
            velocity.Y += gravity;
            isGrounded = CheckGrounded(obstacles);

            // Jump when SPACE pressed and on ground
            KeyboardState state = Keyboard.GetState();
            if (state.IsKeyDown(Keys.Space) && isGrounded)
            {
                velocity.Y = jumpForce;
                isGrounded = false;
                if (jumpSound != null)
                    jumpSound.Play();
            }

            // Gravity collision - check if we'll hit obstacle below
            Vector2 toekomstigePosisie = positie + velocity;
            Rectangle futureBox = new Rectangle(
                (int)toekomstigePosisie.X + 0,
                (int)toekomstigePosisie.Y + 32,
                32,
                33);

            bool hasGravityCollision = false;
            foreach (var obstacle in obstacles)
            {
                if (futureBox.Intersects(obstacle.BoundingBox))
                {
                    hasGravityCollision = true;
                    velocity.Y = 0;
                    isGrounded = true;
                    break;
                }
            }

            if (!hasGravityCollision)
                positie += velocity;

            // Horizontal movement (separate from gravity)
            movementManager.Move(this, obstacles);

            animation.Update(gameTime);
        }

        /// <summary>
        /// Draw hero with current animation frame
        /// </summary>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (animation.CurrentFrame == null) return;

            spriteBatch.Draw(texture, positie,
                animation.CurrentFrame.SourceRectangle,
                Color.White, 0, Vector2.Zero, 1,
                currentSpriteEffect, 0);
        }

        /// <summary>
        /// Check if hero is touching ground - can jump if true
        /// </summary>
        private bool CheckGrounded(List<Obstacle> obstacles)
        {
            Rectangle checkBox = new Rectangle(
                (int)positie.X + 0,
                (int)positie.Y + 20 + 40 + 1,
                30,
                5);

            foreach (var obstacle in obstacles)
            {
                if (checkBox.Intersects(obstacle.BoundingBox))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Take damage from traps/enemies
        /// </summary>
        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health <= 0)
                Health = 0;
        }
    }
}