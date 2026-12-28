using System.Collections.Generic;
using System.Drawing;
using GTA.Native;
using NativeUI.Internal;
using Font = GTA.UI.Font;

namespace NativeUI
{
    /// <summary>Base of the small bars at the bottom right of the screen.</summary>
    public abstract class TimerBarBase
    {
        public string Label { get; set; }

        protected TimerBarBase(string label) => Label = label;

        /// <param name="interval">Height above the bottom, in units of 4 pixels.</param>
        public virtual void Draw(int interval)
        {
            IBackend g = Backend.Current;
            float right = g.ScreenWidth - g.Safezone.X, bottom = 1080f - g.Safezone.Y;
            g.Sprite("timerbars", "all_black_bg", right - 298, bottom - (40 + 4 * interval), 300, 37, 0f, Color.FromArgb(180, 255, 255, 255));
            g.Text(Label, right - 180, bottom - (30 + 4 * interval), Font.ChaletLondon, 0.3f, Color.White, UIResText.Alignment.Right, false, false, 0);
        }
    }

    public class TextTimerBar : TimerBarBase
    {
        public string Text { get; set; }

        public TextTimerBar(string label, string text) : base(label) => Text = text;

        public override void Draw(int interval)
        {
            base.Draw(interval);
            IBackend g = Backend.Current;
            g.Text(Text, g.ScreenWidth - g.Safezone.X - 10, 1080f - g.Safezone.Y - (42 + 4 * interval), Font.ChaletLondon, 0.5f, Color.White,
                UIResText.Alignment.Right, false, false, 0);
        }
    }

    public class BarTimerBar : TimerBarBase
    {
        /// <summary>From 0 to 1.</summary>
        public float Percentage { get; set; }
        public Color BackgroundColor { get; set; } = Color.DarkRed;
        public Color ForegroundColor { get; set; } = Color.Red;

        public BarTimerBar(string label) : base(label) { }

        public override void Draw(int interval)
        {
            base.Draw(interval);
            IBackend g = Backend.Current;
            float x = g.ScreenWidth - g.Safezone.X - 160, y = 1080f - g.Safezone.Y - (28 + 4 * interval);
            float filled = Percentage > 0f ? (Percentage < 1f ? Percentage : 1f) : 0f;
            g.Rect(x, y, 150, 15, BackgroundColor);
            if (filled > 0f)
                g.Rect(x, y, 150 * filled, 15, ForegroundColor);
        }
    }

    /// <summary>Stacks several bars. Each pool has its own list (in NativeUI every pool shared the same one).</summary>
    public class TimerBarPool
    {
        private readonly List<TimerBarBase> _bars = new List<TimerBarBase>();

        public List<TimerBarBase> ToList() => _bars;
        public void Add(TimerBarBase timer) => _bars.Add(timer);
        public void Remove(TimerBarBase timer) => _bars.Remove(timer);

        /// <summary>Call it every frame.</summary>
        public void Draw()
        {
            if (_bars.Count == 0)
                return;
            foreach (int hud in new[] { 6, 7, 8, 9 })          // vehicle, area, class and street names use the same corner
                Function.Call(Hash.HIDE_HUD_COMPONENT_THIS_FRAME, hud);
            // Above the button hints while a menu shows them.
            int bottom = UIMenu.HintsVisible ? 12 : 0;
            TimerBarBase[] bars = _bars.ToArray();
            for (int i = 0; i < bars.Length; i++)
                bars[i].Draw(bottom + i * 10);
        }
    }
}
