using System.Collections.Generic;
using System.Drawing;
using GTA;
using Font = GTA.UI.Font;

namespace NativeUI.Internal
{
    internal struct ButtonHint
    {
        public string Icon;
        public string Text;
    }

    /// <summary>
    /// Everything the menus need from the game. Coordinates are pixels of a 1080-high screen.
    /// Keeping it apart allows testing the menus without running the game.
    /// </summary>
    internal interface IBackend
    {
        float ScreenWidth { get; }
        PointF Safezone { get; }
        int Time { get; }
        bool UsingGamepad { get; }
        PointF Cursor { get; }

        void Rect(float x, float y, float w, float h, Color color);
        void Sprite(string dict, string name, float x, float y, float w, float h, float heading, Color color);
        void Image(string path, float x, float y, float w, float h, Color color);
        void Text(string text, float x, float y, Font font, float scale, Color color, UIResText.Alignment alignment, bool shadow, bool outline, float wrap);
        float TextWidth(string text, Font font, float scale);
        int LineCount(string text, Font font, float scale, float wrap);

        bool JustPressed(Control control);
        bool Pressed(Control control);
        void DisableControls();
        void BlockPhone();
        void ShowCursor();
        void TurnCamera(float degrees);
        void Sound(string name, string set);

        string ButtonIcon(Control control);
        string Localized(string label);
        void DrawButtons(List<ButtonHint> buttons, bool changed);
    }

    internal static class Backend
    {
        private static IBackend _current;

        public static IBackend Current
        {
            get => _current ?? (_current = new GameBackend());
            set => _current = value;
        }
    }
}
