using Microsoft.Xna.Framework;

namespace SoftwareEngineering_test
{
    /// <summary>
    /// AnimationFrame - data class representing one frame
    /// SourceRectangle = which part of spritesheet to draw
    /// X, Y = position in spritesheet
    /// Width, Height = frame dimensions
    /// </summary>
    internal class AnimationFrame
    {
        public Rectangle SourceRectangle { get; set; }

        public AnimationFrame(Rectangle sourceRectangle)
        {
            SourceRectangle = sourceRectangle;
        }
    }
}