using System;
using System.Drawing;
using NativeUI.Internal;

namespace NativeUI
{
    /// <summary>An item with a bar that goes from 0 to Maximum.</summary>
    public class UIMenuSliderItem : UIMenuItem
    {
        private int _value, _maximum = 100, _multiplier = 5;

        /// <summary>Called when the player moves it.</summary>
        public event ItemSliderEvent OnSliderChanged;

        public UIMenuSliderItem(string text) : this(text, "", false) { }
        public UIMenuSliderItem(string text, string description) : this(text, description, false) { }
        public UIMenuSliderItem(string text, string description, bool divider) : base(text, description) => Divider = divider;

        /// <summary>Whether there is a mark in the middle.</summary>
        public bool Divider { get; set; }
        public Color BarColor { get; set; } = Color.FromArgb(57, 116, 200);
        public Color BarBackgroundColor { get; set; } = Color.FromArgb(4, 32, 57);

        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = Math.Max(1, value);
                Value = _value;
            }
        }

        public int Value
        {
            get => _value;
            set => _value = Math.Max(0, Math.Min(_maximum, value));
        }

        /// <summary>How much it changes with every press.</summary>
        public int Multiplier
        {
            get => _multiplier;
            set => _multiplier = Math.Max(1, value);
        }

        internal override bool HasArrows => true;

        internal override bool Move(UIMenu menu, int direction)
        {
            int before = _value;
            Value += direction * _multiplier;
            if (before == _value)
                return false;
            menu.RaiseSliderChange(this, _value);
            OnSliderChanged?.Invoke(this, _value);
            return true;
        }

        internal override float DrawValue(Area a, float right, float left)
        {
            IBackend g = Backend.Current;
            const float width = 150f, height = 9f;
            float x = right - width - 18f, y = a.Y + 15f;
            g.Rect(x, y, width, height, BarBackgroundColor);
            if (_value > 0)
                g.Rect(x, y, width * _value / _maximum, height, BarColor);
            if (Divider)
                g.Rect(x + width / 2f - 1f, y - 5f, 2f, 19f, Color.WhiteSmoke);
            if (Selected)
            {
                g.Sprite("commonmenutu", "arrowleft", x - 17f, a.Y + 12f, 15f, 15f, 0f, CurrentTextColor);
                g.Sprite("commonmenutu", "arrowright", right - 16f, a.Y + 12f, 15f, 15f, 0f, CurrentTextColor);
            }
            return x - 17f;
        }
    }
}
