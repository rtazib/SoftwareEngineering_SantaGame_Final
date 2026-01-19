using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace SoftwareEngineering_test
{
    /// <summary>
    /// Animation system - manages sprite frames for animated objects
    /// Used by Hero and Enemy classes
    /// Handles frame timing and looping
    /// </summary>
    class Animation
    {
        public AnimationFrame CurrentFrame { get; set; }
        private List<AnimationFrame> frames;
        private int counter = 0;           // Current frame index
        private double secondCounter = 0;  // Timer for frame delay

        public Animation()
        {
            frames = new List<AnimationFrame>();
            CurrentFrame = new AnimationFrame(new Rectangle(0, 0, 0, 0));
        }

        /// <summary>
        /// Load animation frames from spritesheet row
        /// Creates rectangles for each frame
        /// frameWidth/Height = size of each frame
        /// numberOfFrames = how many frames in row
        /// startY = which row in spritesheet
        /// </summary>
        public void GetFramesFromTextureRow(int frameWidth, int frameHeight, int numberOfFrames, int startY)
        {
            frames.Clear();

            // Create frame rectangles
            for (int i = 0; i < numberOfFrames; i++)
            {
                int x = i * frameWidth;
                frames.Add(new AnimationFrame(
                    new Rectangle(x, startY, frameWidth, frameHeight)));
            }

            if (frames.Count > 0)
                CurrentFrame = frames[0];
        }

        /// <summary>
        /// Update animation - advance frame based on time
        /// 10 FPS animation speed
        /// </summary>
        public void Update(GameTime gameTime)
        {
            if (frames.Count == 0) return;

            CurrentFrame = frames[counter];
            secondCounter += gameTime.ElapsedGameTime.TotalSeconds;

            // Change frame at 10 FPS
            int fps = 10;
            if (secondCounter >= 1d / fps)
            {
                counter++;
                secondCounter = 0;
            }

            // Loop back to start
            if (counter >= frames.Count)
                counter = 0;
        }
    }
}