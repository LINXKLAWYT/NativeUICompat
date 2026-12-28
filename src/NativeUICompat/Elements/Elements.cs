using System.Drawing;
using NativeUI.Internal;
using Font = GTA.UI.Font;

namespace NativeUI
{
    /// <summary>A texture of the game.</summary>
    public class Sprite
    {
        public Point Position;
        public Size Size;
        public Color Color;
        public bool Visible = true;
        public float Heading;
        public string TextureDict { get; set; }
        public string TextureName;

        public Sprite(string textureDict, string textureName, Point position, Size size)
            : this(textureDict, textureName, position, size, 0f, Color.White) { }

        public Sprite(string textureDict, string textureName, Point position, Size size, float heading, Color color)
        {
            TextureDict = textureDict;
            TextureName = textureName;
            Position = position;
            Size = size;
            Heading = heading;
            Color = color;
        }

        public void Draw()
        {
            if (Visible)
                Draw(TextureDict, TextureName, Position.X, Position.Y, Size.Width, Size.Height, Heading, Color);
        }

        public static void Draw(string dict, string name, int xpos, int ypos, int boxWidth, int boxHeight, float rotation, Color color) =>
            Backend.Current.Sprite(dict, name, xpos, ypos, boxWidth, boxHeight, rotation, color);

        /// <summary>Draws an image file. Call it every frame.</summary>
        public static void DrawTexture(string path, Point position, Size size) =>
            Backend.Current.Image(path, position.X, position.Y, size.Width, size.Height, Color.White);
    }

    /// <summary>A plain rectangle.</summary>
    public class UIResRectangle
    {
        public Point Position { get; set; }
        public Size Size { get; set; }
        public Color Color { get; set; } = Color.Black;

        public UIResRectangle() { }
        public UIResRectangle(Point pos, Size size) : this(pos, size, Color.Black) { }
        public UIResRectangle(Point pos, Size size, Color color)
        {
            Position = pos;
            Size = size;
            Color = color;
        }

        public void Draw() => Draw(Position.X, Position.Y, Size.Width, Size.Height, Color);

        public static void Draw(int xPos, int yPos, int boxWidth, int boxHeight, Color color) =>
            Backend.Current.Rect(xPos, yPos, boxWidth, boxHeight, color);
    }

    /// <summary>A text.</summary>
    public class UIResText
    {
        public enum Alignment { Left, Centered, Right }

        public string Caption { get; set; }
        public Point Position { get; set; }
        public float Scale { get; set; }
        public Color Color { get; set; }
        public Font Font { get; set; }
        public Alignment TextAlignment { get; set; }
        public bool DropShadow { get; set; }
        public bool Outline { get; set; }

        /// <summary>Maximum width before going on to another line. 0 = no limit.</summary>
        public int Wrap { get; set; }

        public UIResText(string caption, Point position, float scale) : this(caption, position, scale, Color.White) { }
        public UIResText(string caption, Point position, float scale, Color color) : this(caption, position, scale, color, Font.ChaletLondon, Alignment.Left) { }
        public UIResText(string caption, Point position, float scale, Color color, Font font, Alignment justify)
        {
            Caption = caption;
            Position = position;
            Scale = scale;
            Color = color;
            Font = font;
            TextAlignment = justify;
        }

        public void Draw() => Draw(Caption, Position.X, Position.Y, Font, Scale, Color, TextAlignment, DropShadow, Outline, Wrap);

        public static void Draw(string caption, int xPos, int yPos, Font font, float scale, Color color, Alignment alignment, bool dropShadow, bool outline, int wordWrap) =>
            Backend.Current.Text(caption, xPos, yPos, font, scale, color, alignment, dropShadow, outline, wordWrap);

        public static float MeasureStringWidth(string str, Font font, float scale) => Backend.Current.TextWidth(str, font, scale);
    }
}
