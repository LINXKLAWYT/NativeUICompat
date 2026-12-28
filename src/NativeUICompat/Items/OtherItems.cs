using System.Drawing;
using NativeUI.Internal;

namespace NativeUI
{
    /// <summary>An item with its own colours.</summary>
    public class UIMenuColoredItem : UIMenuItem
    {
        public Color MainColor { get; set; }
        public Color HighlightColor { get; set; }
        public Color TextColor { get; set; } = Color.White;
        public Color HighlightedTextColor { get; set; } = Color.Black;

        public UIMenuColoredItem(string label, Color color, Color highlightColor) : this(label, "", color, highlightColor) { }

        public UIMenuColoredItem(string label, string description, Color color, Color highlightColor) : base(label, description)
        {
            MainColor = color;
            HighlightColor = highlightColor;
        }

        protected override Color CurrentTextColor => !Enabled ? DisabledColor : Selected ? HighlightedTextColor : TextColor;

        internal override void DrawBackground(Area a) =>
            Backend.Current.Rect(a.X, a.Y, a.Width, Area.Height, Selected ? HighlightColor : MainColor);
    }

    /// <summary>A line, with or without a title, to group items. It cannot be selected.</summary>
    public class UIMenuSeparatorItem : UIMenuItem
    {
        public UIMenuSeparatorItem() : this("") { }
        public UIMenuSeparatorItem(string text) : base(text, "") { }

        public override bool Selectable => false;

        internal override void Draw(Area a)
        {
            IBackend g = Backend.Current;
            float middle = a.Y + Area.Height / 2f, center = a.X + a.Width / 2f;
            Color line = Color.FromArgb(120, 255, 255, 255);
            if (string.IsNullOrEmpty(Text))
            {
                g.Rect(a.X + 8f, middle - 1f, a.Width - 16f, 2f, line);
                return;
            }
            string text = TextTools.Fit(Text, TextFont, TextScale, a.Width - 80f);
            float half = g.TextWidth(text, TextFont, TextScale) / 2f + 10f;
            g.Rect(a.X + 8f, middle - 1f, center - half - a.X - 8f, 2f, line);
            g.Rect(center + half, middle - 1f, a.Right - 8f - center - half, 2f, line);
            g.Text(text, center, a.Y + 3f, TextFont, TextScale, Color.FromArgb(200, 200, 200), UIResText.Alignment.Centered, false, false, 0);
        }
    }
}
