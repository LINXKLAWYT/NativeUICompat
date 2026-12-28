using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using GTA;
using GTA.Native;
using GTA.UI;
using Control = GTA.Control;
using Font = GTA.UI.Font;

namespace NativeUI.Internal
{
    internal sealed class GameBackend : IBackend
    {
        // Resolution and safe zone hardly ever change: ask four times per second, not on every call.
        private int _nextRefresh;
        private bool _fresh;
        private float _width = 1920f;
        private PointF _safezone;

        private readonly Dictionary<string, float> _widths = new Dictionary<string, float>();
        private readonly Dictionary<string, int> _lines = new Dictionary<string, int>();
        private readonly Dictionary<string, CustomSprite> _images = new Dictionary<string, CustomSprite>();
        private Movie _buttons;

        private void Refresh()
        {
            int now = Environment.TickCount;
            if (_fresh && unchecked(now - _nextRefresh) < 0)
                return;
            _nextRefresh = unchecked(now + 250);
            _fresh = true;

            float width = 1080f * Function.Call<float>(Hash.GET_ASPECT_RATIO, false);
            if (Math.Abs(width - _width) > 0.5f)
            {
                _widths.Clear();
                _lines.Clear();
            }
            _width = width;
            float margin = (1f - Function.Call<float>(Hash.GET_SAFE_ZONE_SIZE)) * 0.5f;
            _safezone = new PointF(margin * width, margin * 1080f);
        }

        public float ScreenWidth { get { Refresh(); return _width; } }
        public PointF Safezone { get { Refresh(); return _safezone; } }
        public int Time => Environment.TickCount;
        public bool UsingGamepad => !Function.Call<bool>(Hash.IS_USING_KEYBOARD_AND_MOUSE, 2);

        public PointF Cursor => new PointF(
            Function.Call<float>(Hash.GET_DISABLED_CONTROL_NORMAL, 2, (int)Control.CursorX) * ScreenWidth,
            Function.Call<float>(Hash.GET_DISABLED_CONTROL_NORMAL, 2, (int)Control.CursorY) * 1080f);

        // ---------------------------------------------------------------- drawing

        public void Rect(float x, float y, float w, float h, Color c)
        {
            float sw = ScreenWidth;
            Function.Call(Hash.DRAW_RECT, (x + w / 2f) / sw, (y + h / 2f) / 1080f, w / sw, h / 1080f, c.R, c.G, c.B, c.A, false);
        }

        public void Sprite(string dict, string name, float x, float y, float w, float h, float heading, Color c)
        {
            if (string.IsNullOrEmpty(dict) || string.IsNullOrEmpty(name) || !Ready(dict))
                return;
            float sw = ScreenWidth;
            Function.Call(Hash.DRAW_SPRITE, dict, name, (x + w / 2f) / sw, (y + h / 2f) / 1080f, w / sw, h / 1080f, heading,
                c.R, c.G, c.B, c.A, false, 0);
        }

        // The game may unload a texture dictionary at any time, so it has to be checked on every use.
        private bool Ready(string dict)
        {
            if (Function.Call<bool>(Hash.HAS_STREAMED_TEXTURE_DICT_LOADED, dict))
                return true;
            Function.Call(Hash.REQUEST_STREAMED_TEXTURE_DICT, dict, true);
            return false;
        }

        public void Image(string path, float x, float y, float w, float h, Color c)
        {
            if (!_images.TryGetValue(path, out CustomSprite sprite))
            {
                sprite = File.Exists(path) ? new CustomSprite(Path.GetFullPath(path), new SizeF(1f, 1f), PointF.Empty) : null;
                _images[path] = sprite;
            }
            if (sprite == null)
                return;
            // CustomSprite works with a 1280x720 screen.
            float sx = 1280f / ScreenWidth, sy = 720f / 1080f;
            sprite.Position = new PointF(x * sx, y * sy);
            sprite.Size = new SizeF(w * sx, h * sy);
            sprite.Color = c;
            sprite.Draw();
        }

        public void Text(string text, float x, float y, Font font, float scale, Color c, UIResText.Alignment alignment, bool shadow, bool outline, float wrap)
        {
            if (string.IsNullOrEmpty(text))
                return;
            float sw = ScreenWidth;
            Function.Call(Hash.SET_TEXT_FONT, (int)font);
            Function.Call(Hash.SET_TEXT_SCALE, 1f, scale);
            Function.Call(Hash.SET_TEXT_COLOUR, c.R, c.G, c.B, c.A);
            if (shadow)
                Function.Call(Hash.SET_TEXT_DROP_SHADOW);
            if (outline)
                Function.Call(Hash.SET_TEXT_OUTLINE);
            // Always set, or the wrap of the previous text would be used.
            float left = 0f, right = 1f;
            if (alignment == UIResText.Alignment.Centered)
                Function.Call(Hash.SET_TEXT_JUSTIFICATION, 0);
            else if (alignment == UIResText.Alignment.Right)
            {
                Function.Call(Hash.SET_TEXT_JUSTIFICATION, 2);
                right = x / sw;
            }
            else
            {
                Function.Call(Hash.SET_TEXT_JUSTIFICATION, 1);
                if (wrap > 0f)
                {
                    left = x / sw;
                    right = (x + wrap) / sw;
                }
            }
            Function.Call(Hash.SET_TEXT_WRAP, left, right);
            Function.Call(Hash.BEGIN_TEXT_COMMAND_DISPLAY_TEXT, TextTools.LongLabel);
            Push(text);
            Function.Call(Hash.END_TEXT_COMMAND_DISPLAY_TEXT, x / sw, y / 1080f, 0);
        }

        internal static void Push(string text)
        {
            foreach (string part in TextTools.Split(text))
                Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, part);
        }

        public float TextWidth(string text, Font font, float scale)
        {
            if (string.IsNullOrEmpty(text))
                return 0f;
            float sw = ScreenWidth;
            string key = (int)font + "|" + scale + "|" + text;
            if (_widths.TryGetValue(key, out float width))
                return width;
            Function.Call(Hash.SET_TEXT_FONT, (int)font);
            Function.Call(Hash.SET_TEXT_SCALE, 1f, scale);
            Function.Call(Hash.BEGIN_TEXT_COMMAND_GET_SCREEN_WIDTH_OF_DISPLAY_TEXT, TextTools.LongLabel);
            Push(text);
            width = Function.Call<float>(Hash.END_TEXT_COMMAND_GET_SCREEN_WIDTH_OF_DISPLAY_TEXT, true) * sw;
            if (_widths.Count > 1000)
                _widths.Clear();
            _widths[key] = width;
            return width;
        }

        public int LineCount(string text, Font font, float scale, float wrap)
        {
            if (string.IsNullOrEmpty(text))
                return 0;
            float sw = ScreenWidth;
            string key = (int)font + "|" + scale + "|" + wrap + "|" + text;
            if (_lines.TryGetValue(key, out int lines))
                return lines;
            Function.Call(Hash.SET_TEXT_FONT, (int)font);
            Function.Call(Hash.SET_TEXT_SCALE, 1f, scale);
            Function.Call(Hash.SET_TEXT_JUSTIFICATION, 1);
            Function.Call(Hash.SET_TEXT_WRAP, 0f, wrap / sw);
            Function.Call(Hash.BEGIN_TEXT_COMMAND_GET_NUMBER_OF_LINES_FOR_STRING, TextTools.LongLabel);
            Push(text);
            lines = Math.Max(1, Function.Call<int>(Hash.END_TEXT_COMMAND_GET_NUMBER_OF_LINES_FOR_STRING, 0f, 0f));
            if (_lines.Count > 500)
                _lines.Clear();
            _lines[key] = lines;
            return lines;
        }

        // ---------------------------------------------------------------- input

        public bool JustPressed(Control control) => Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, 2, (int)control);
        public bool Pressed(Control control) => Function.Call<bool>(Hash.IS_DISABLED_CONTROL_PRESSED, 2, (int)control);
        public void DisableControls() => Controls.Toggle(false);

        public void BlockPhone() => Function.Call(Hash.DISABLE_CONTROL_ACTION, 0, (int)Control.Phone, true);

        public void ShowCursor()
        {
            Function.Call(Hash.SET_MOUSE_CURSOR_THIS_FRAME);
            foreach (Control c in new[] { Control.LookLeftRight, Control.LookUpDown, Control.Aim, Control.Attack, Control.Attack2, Control.VehicleAttack, Control.VehicleAim })
                Function.Call(Hash.DISABLE_CONTROL_ACTION, 0, (int)c, true);
        }

        public void TurnCamera(float degrees) =>
            Function.Call(Hash.SET_GAMEPLAY_CAM_RELATIVE_HEADING, Function.Call<float>(Hash.GET_GAMEPLAY_CAM_RELATIVE_HEADING) + degrees);

        public void Sound(string name, string set) => Function.Call(Hash.PLAY_SOUND_FRONTEND, -1, name, set, false);

        // ---------------------------------------------------------------- button hints

        public string ButtonIcon(Control control) => Function.Call<string>(Hash.GET_CONTROL_INSTRUCTIONAL_BUTTONS_STRING, 2, (int)control, true);

        public string Localized(string label) => Game.GetLocalizedString(label);

        public void DrawButtons(List<ButtonHint> buttons, bool changed)
        {
            if (_buttons == null)
            {
                _buttons = new Movie("instructional_buttons");
                changed = true;
            }
            if (!_buttons.Loaded)
            {
                _buttonsPending = true;
                return;
            }
            if (changed || _buttonsPending)
            {
                _buttonsPending = false;
                _buttons.Call("CLEAR_ALL");
                _buttons.Call("TOGGLE_MOUSE_BUTTONS", false);
                _buttons.Call("CREATE_CONTAINER");
                for (int i = 0; i < buttons.Count; i++)
                    _buttons.Call("SET_DATA_SLOT", i, buttons[i].Icon, buttons[i].Text);
                _buttons.Call("DRAW_INSTRUCTIONAL_BUTTONS", -1);
            }
            _buttons.Draw();
        }
        private bool _buttonsPending;
    }

    /// <summary>A scaleform movie drawn over the whole screen.</summary>
    internal sealed class Movie : IDisposable
    {
        private int _handle;

        public Movie(string name) => _handle = Function.Call<int>(Hash.REQUEST_SCALEFORM_MOVIE, name);

        public bool Loaded => _handle != 0 && Function.Call<bool>(Hash.HAS_SCALEFORM_MOVIE_LOADED, _handle);

        public void Call(string method, params object[] arguments)
        {
            Function.Call(Hash.BEGIN_SCALEFORM_MOVIE_METHOD, _handle, method);
            foreach (object a in arguments)
            {
                if (a is int i)
                    Function.Call(Hash.SCALEFORM_MOVIE_METHOD_ADD_PARAM_INT, i);
                else if (a is bool b)
                    Function.Call(Hash.SCALEFORM_MOVIE_METHOD_ADD_PARAM_BOOL, b);
                else if (a is float || a is double)
                    Function.Call(Hash.SCALEFORM_MOVIE_METHOD_ADD_PARAM_FLOAT, Convert.ToSingle(a));
                else if (a is Enum)
                    Function.Call(Hash.SCALEFORM_MOVIE_METHOD_ADD_PARAM_INT, unchecked((int)Convert.ToInt64(a)));
                else
                {
                    Function.Call(Hash.BEGIN_TEXT_COMMAND_SCALEFORM_STRING, TextTools.LongLabel);
                    GameBackend.Push(a?.ToString() ?? "");
                    Function.Call(Hash.END_TEXT_COMMAND_SCALEFORM_STRING);
                }
            }
            Function.Call(Hash.END_SCALEFORM_MOVIE_METHOD);
        }

        public void Draw() => Function.Call(Hash.DRAW_SCALEFORM_MOVIE_FULLSCREEN, _handle, 255, 255, 255, 255, 0);

        public void Dispose()
        {
            if (_handle == 0)
                return;
            // The native takes a pointer. OutputArgument cannot be given an initial int in every version of SHVDN.
            IntPtr pointer = Marshal.AllocHGlobal(8);
            Marshal.WriteInt64(pointer, _handle);
            Function.Call(Hash.SET_SCALEFORM_MOVIE_AS_NO_LONGER_NEEDED, new InputArgument(pointer));
            Marshal.FreeHGlobal(pointer);
            _handle = 0;
        }
    }
}
