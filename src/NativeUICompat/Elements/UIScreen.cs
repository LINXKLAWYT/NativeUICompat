using System;
using System.Drawing;
using NativeUI.Internal;
using Font = GTA.UI.Font;

namespace NativeUI
{
    /// <summary>
    /// Screen measurements in pixels of a 1080-high screen.
    /// In NativeUI this class was called Screen; the name changed so that it does not collide with GTA.UI.Screen.
    /// </summary>
    public static class UIScreen
    {
        /// <summary>1080 high and as wide as the aspect ratio of the game asks for.</summary>
        public static SizeF ResolutionMaintainRatio => new SizeF(Backend.Current.ScreenWidth, 1080f);

        /// <summary>Margin that the player chose in the display settings.</summary>
        public static Point SafezoneBounds
        {
            get
            {
                PointF p = Backend.Current.Safezone;
                return new Point((int)Math.Round(p.X), (int)Math.Round(p.Y));
            }
        }

        public static bool IsMouseInBounds(Point topLeft, Size boxSize)
        {
            PointF c = Backend.Current.Cursor;
            return c.X >= topLeft.X && c.X <= topLeft.X + boxSize.Width && c.Y >= topLeft.Y && c.Y <= topLeft.Y + boxSize.Height;
        }

        public static float GetTextWidth(string text, Font font, float scale) => Backend.Current.TextWidth(text, font, scale);

        public static int GetLineCount(string text, Font font, float scale, int wrap) => Backend.Current.LineCount(text, font, scale, wrap);
    }
}
