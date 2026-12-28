using System;
using System.Drawing;
using NativeUI.Internal;
using Font = GTA.UI.Font;

namespace NativeUI
{
    /// <summary>A plain menu item. The other types derive from it.</summary>
    public class UIMenuItem
    {
        internal const float TextScale = 0.35f;
        internal const Font TextFont = Font.ChaletLondon;
        internal static readonly Color DisabledColor = Color.FromArgb(163, 159, 148);

        /// <summary>Called when the player selects this item.</summary>
        public event ItemActivatedEvent Activated;

        public UIMenuItem(string text) : this(text, "") { }

        public UIMenuItem(string text, string description)
        {
            Text = text;
            Description = description;
        }

        public string Text { get; set; }
        public virtual string Description { get; set; }

        /// <summary>Disabled items can be highlighted, but not used.</summary>
        public virtual bool Enabled { get; set; } = true;

        /// <summary>Whether this is the highlighted item of its menu.</summary>
        public virtual bool Selected { get; set; }

        /// <summary>Whether the mouse is over it.</summary>
        public virtual bool Hovered { get; set; }

        public virtual string RightLabel { get; private set; } = "";
        public virtual BadgeStyle LeftBadge { get; private set; }
        public virtual BadgeStyle RightBadge { get; private set; }
        public UIMenu Parent { get; set; }

        /// <summary>Free space for the mod to keep whatever it needs.</summary>
        public object Tag { get; set; }

        public virtual void SetLeftBadge(BadgeStyle badge) => LeftBadge = badge;
        public virtual void SetRightBadge(BadgeStyle badge) => RightBadge = badge;
        public virtual void SetRightLabel(string text) => RightLabel = text ?? "";

        /// <summary>False if the highlight has to jump over it, as with separators.</summary>
        public virtual bool Selectable => true;

        // ---------------------------------------------------------------- behaviour

        internal virtual bool Move(UIMenu menu, int direction) => false;
        internal virtual bool HasArrows => false;
        internal void Activate(UIMenu menu) => Activated?.Invoke(menu, this);

        // ---------------------------------------------------------------- drawing

        internal struct Area
        {
            public float X, Y, Width;
            public const float Height = 38f;
            public float Right => X + Width;
        }

        protected virtual Color CurrentTextColor => !Enabled ? DisabledColor : Selected ? Color.Black : Color.WhiteSmoke;

        /// <summary>Space already used on the right by badges.</summary>
        internal float RightMargin => RightBadge == BadgeStyle.None ? 8f : 44f;

        internal virtual void DrawBackground(Area a)
        {
            IBackend g = Backend.Current;
            if (Selected)
                g.Sprite("commonmenu", "gradient_nav", a.X, a.Y, a.Width, Area.Height, 0f, Color.White);
            else if (Hovered)
                g.Rect(a.X, a.Y, a.Width, Area.Height, Color.FromArgb(20, 255, 255, 255));
        }

        internal virtual void Draw(Area a)
        {
            IBackend g = Backend.Current;
            DrawBackground(a);
            float x = a.X + 8f;
            if (LeftBadge != BadgeStyle.None)
            {
                DrawBadge(LeftBadge, a.X, a.Y);
                x = a.X + 46f;
            }
            if (RightBadge != BadgeStyle.None)
                DrawBadge(RightBadge, a.Right - 40f, a.Y);

            float right = DrawValue(a, a.Right - RightMargin, x);
            g.Text(TextTools.Fit(Text, TextFont, TextScale, right - x - 8f), x, a.Y + 3f, TextFont, TextScale, CurrentTextColor, UIResText.Alignment.Left, false, false, 0);
        }

        /// <summary>Draws what goes on the right and returns where it starts.</summary>
        internal virtual float DrawValue(Area a, float right, float left)
        {
            if (string.IsNullOrEmpty(RightLabel))
                return right;
            return DrawRightText(RightLabel, a, right, left);
        }

        // The label keeps at least 45 % of the row, so that a long value cannot cover it.
        internal float DrawRightText(string value, Area a, float right, float left)
        {
            IBackend g = Backend.Current;
            float label = Math.Min(g.TextWidth(Text, TextFont, TextScale) + 16f, (right - left) * 0.45f);
            value = TextTools.Fit(value, TextFont, TextScale, right - left - label);
            g.Text(value, right, a.Y + 3f, TextFont, TextScale, CurrentTextColor, UIResText.Alignment.Right, false, false, 0);
            return right - g.TextWidth(value, TextFont, TextScale);
        }

        private void DrawBadge(BadgeStyle badge, float x, float y)
        {
            bool dark = Selected && Badges.IsWhite(badge);
            // The silver medal is the only texture without a margin.
            float size = badge == BadgeStyle.SilverMedal ? 22f : 40f, margin = (40f - size) / 2f;
            Backend.Current.Sprite(Badges.Dictionary(badge), Badges.Texture(badge, Selected), x + margin, y - 1f + margin, size, size, 0f, dark ? Color.Black : Color.White);
        }

        public enum BadgeStyle
        {
            None, BronzeMedal, GoldMedal, SilverMedal, Alert, Crown, Ammo, Armour, Barber, Clothes, Franklin, Bike, Car, Gun, Heart,
            Makeup, Mask, Michael, Star, Tatoo, Trevor, Lock, Tick, Sale, ArrowLeft, ArrowRight, Audio1, Audio2, Audio3, AudioInactive, AudioMute
        }
    }
}
