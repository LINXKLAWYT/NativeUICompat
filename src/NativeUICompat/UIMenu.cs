using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NativeUI.Internal;
using Control = GTA.Control;
using Font = GTA.UI.Font;

namespace NativeUI
{
    /// <summary>A menu. Add it to a <see cref="MenuPool"/> and call MenuPool.ProcessMenus on every tick.</summary>
    public class UIMenu
    {
        private const float BaseWidth = 431f, BannerHeight = 107f, SubtitleHeight = 37f, RowHeight = 38f;

        public enum MenuControls { Up, Down, Left, Right, Select, Back }

        #region Settings

        public string AUDIO_LIBRARY = "HUD_FRONTEND_DEFAULT_SOUNDSET";
        public string AUDIO_UPDOWN = "NAV_UP_DOWN";
        public string AUDIO_LEFTRIGHT = "NAV_LEFT_RIGHT";
        public string AUDIO_SELECT = "SELECT";
        public string AUDIO_BACK = "BACK";
        public string AUDIO_ERROR = "ERROR";

        public List<UIMenuItem> MenuItems = new List<UIMenuItem>();

        /// <summary>Turn the camera when the mouse reaches the side of the screen.</summary>
        public bool MouseEdgeEnabled = true;
        /// <summary>Block shooting, the phone and so on while the menu is open.</summary>
        public bool ControlDisablingEnabled = true;
        /// <summary>Go back to the first item every time the menu is opened from outside.</summary>
        public bool ResetIndexOnOpen = false;
        /// <summary>Kept for compatibility: the game does not need it any more.</summary>
        public bool ResetCursorOnOpen = true;
        /// <summary>Kept for compatibility: long descriptions are always split into lines.</summary>
        public bool FormatDescriptions = true;
        public bool MouseControlsEnabled = true;
        public bool ScaleWithSafezone = true;

        /// <summary>How many items are visible at once.</summary>
        public int MaxItemsOnScreen
        {
            get => _maxItems;
            set => _maxItems = Math.Max(1, value);
        }
        private int _maxItems = 10;

        /// <summary>Same as <see cref="MouseControlsEnabled"/>.</summary>
        public bool UseCursor
        {
            get => MouseControlsEnabled;
            set => MouseControlsEnabled = value;
        }

        #endregion

        #region Events

        /// <summary>The highlighted item changed.</summary>
        public event IndexChangedEvent OnIndexChange;
        /// <summary>The value of a list changed.</summary>
        public event ListChangedEvent OnListChange;
        /// <summary>A checkbox changed.</summary>
        public event CheckboxChangeEvent OnCheckboxChange;
        /// <summary>An item that is not a checkbox was selected.</summary>
        public event ItemSelectEvent OnItemSelect;
        /// <summary>A slider moved.</summary>
        public event SliderChangedEvent OnSliderChange;
        /// <summary>The menu became visible.</summary>
        public event MenuOpenEvent OnMenuOpen;
        /// <summary>The player closed the menu or went back.</summary>
        public event MenuCloseEvent OnMenuClose;
        /// <summary>The player entered a submenu or went back to the previous one.</summary>
        public event MenuChangeEvent OnMenuChange;

        internal void RaiseListChange(UIMenuListItem item, int index) => OnListChange?.Invoke(this, item, index);
        internal void RaiseSliderChange(UIMenuSliderItem item, int value) => OnSliderChange?.Invoke(this, item, value);

        #endregion

        #region Creation

        public UIMenu(string title, string subtitle) : this(title, subtitle, Point.Empty) { }

        public UIMenu(string title, string subtitle, Point offset) : this(title, subtitle, offset, "commonmenu", "interaction_bgd") { }

        /// <param name="title">Text of the banner.</param>
        /// <param name="subtitle">Text of the black bar.</param>
        /// <param name="offset">Moves the whole menu.</param>
        /// <param name="customBanner">Path of an image for the banner.</param>
        public UIMenu(string title, string subtitle, Point offset, string customBanner) : this(title, subtitle, offset) => BannerTexture = customBanner;

        /// <param name="title">Text of the banner.</param>
        /// <param name="subtitle">Text of the black bar. Empty to remove it.</param>
        /// <param name="offset">Moves the whole menu.</param>
        /// <param name="spriteLibrary">Texture dictionary of the banner.</param>
        /// <param name="spriteName">Texture of the banner.</param>
        public UIMenu(string title, string subtitle, Point offset, string spriteLibrary, string spriteName)
        {
            Offset = offset;
            Title = new UIResText(title ?? "", new Point(215, 20), 1.15f, Color.White, Font.HouseScript, UIResText.Alignment.Centered);
            Subtitle = new UIResText(subtitle ?? "", new Point(8, 110), 0.35f, Color.WhiteSmoke, Font.ChaletLondon, UIResText.Alignment.Left);
            if (subtitle != null && subtitle.StartsWith("~") && subtitle.IndexOf('~', 1) is int end && end > 0)
                CounterPretext = subtitle.Substring(0, end + 1);
            BannerSprite = new Sprite(spriteLibrary, spriteName, Point.Empty, new Size(431, 107));

            SetKey(MenuControls.Up, Control.PhoneUp);
            SetKey(MenuControls.Up, Control.CursorScrollUp);
            SetKey(MenuControls.Down, Control.PhoneDown);
            SetKey(MenuControls.Down, Control.CursorScrollDown);
            SetKey(MenuControls.Left, Control.PhoneLeft);
            SetKey(MenuControls.Right, Control.PhoneRight);
            SetKey(MenuControls.Select, Control.FrontendAccept);
            SetKey(MenuControls.Back, Control.PhoneCancel);
            SetKey(MenuControls.Back, Control.FrontendPause);
        }

        public Point Offset { get; set; }

        /// <summary>Text of the banner. Its Position is relative to the menu.</summary>
        public UIResText Title { get; }
        /// <summary>Text of the black bar. Without a caption the bar is not drawn.</summary>
        public UIResText Subtitle { get; }
        /// <summary>Colour code written before the "1 / 10" counter, such as "~b~".</summary>
        public string CounterPretext { get; set; }

        public Sprite BannerSprite { get; private set; }
        public UIResRectangle BannerRectangle { get; private set; }
        public string BannerTexture { get; private set; }

        /// <summary>Extra width over the 431 pixels of a normal menu.</summary>
        public int WidthOffset { get; private set; }
        public void SetMenuWidthOffset(int widthOffset) => WidthOffset = Math.Max(-200, widthOffset);

        public void SetBannerType(Sprite spriteBanner)
        {
            BannerSprite = spriteBanner;
            BannerRectangle = null;
            BannerTexture = null;
        }
        public void SetBannerType(UIResRectangle rectangle)
        {
            BannerRectangle = rectangle;
            BannerSprite = null;
            BannerTexture = null;
        }
        /// <summary>Uses an image file. Empty goes back to the previous banner.</summary>
        public void SetBannerType(string pathToCustomSprite) => BannerTexture = pathToCustomSprite;

        internal void CopyBanner(UIMenu other)
        {
            BannerSprite = other.BannerSprite;
            BannerRectangle = other.BannerRectangle;
            BannerTexture = other.BannerTexture;
        }

        #endregion

        #region Items

        public int Size => MenuItems.Count;

        public void AddItem(UIMenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            item.Parent = this;
            MenuItems.Add(item);
        }

        public void InsertItem(int index, UIMenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            UIMenuItem selected = SelectedItem;
            item.Parent = this;
            MenuItems.Insert(index, item);
            KeepSelection(selected);
        }

        public void RemoveItemAt(int index)
        {
            UIMenuItem selected = SelectedItem;
            Release(MenuItems[index]);
            MenuItems.RemoveAt(index);
            KeepSelection(selected);
        }

        public void Remove(Func<UIMenuItem, bool> predicate)
        {
            UIMenuItem selected = SelectedItem;
            foreach (UIMenuItem item in MenuItems.Where(predicate).ToList())
            {
                Release(item);
                MenuItems.Remove(item);
            }
            KeepSelection(selected);
        }

        public void Clear()
        {
            foreach (UIMenuItem item in MenuItems)
                Release(item);
            MenuItems.Clear();
            _index = _top = 0;
        }

        private void Release(UIMenuItem item)
        {
            ReleaseMenuFromItem(item);
            item.Parent = null;
            item.Selected = item.Hovered = false;
        }

        // Adding or removing other items must not change the highlighted one.
        private void KeepSelection(UIMenuItem item)
        {
            int index = item == null ? -1 : MenuItems.IndexOf(item);
            if (index >= 0)
                _index = index;
        }

        #endregion

        #region Submenus

        public UIMenu ParentMenu { get; set; }
        public UIMenuItem ParentItem { get; set; }
        public Dictionary<UIMenuItem, UIMenu> Children { get; } = new Dictionary<UIMenuItem, UIMenu>();

        /// <summary>Selecting the item will open the menu, and going back will return here.</summary>
        public void BindMenuToItem(UIMenu menuToBind, UIMenuItem itemToBindTo)
        {
            menuToBind.ParentMenu = this;
            menuToBind.ParentItem = itemToBindTo;
            Children[itemToBindTo] = menuToBind;
        }

        public bool ReleaseMenuFromItem(UIMenuItem releaseFrom)
        {
            if (!Children.TryGetValue(releaseFrom, out UIMenu child))
                return false;
            child.ParentItem = null;
            child.ParentMenu = null;
            return Children.Remove(releaseFrom);
        }

        #endregion

        #region Selection

        private int _index, _top;
        private bool _visible;

        /// <summary>The highlighted item, or null if the menu is empty.</summary>
        public UIMenuItem SelectedItem => _index >= 0 && _index < MenuItems.Count ? MenuItems[_index] : null;

        /// <summary>Position of the highlighted item. Values out of range are adjusted.</summary>
        public int CurrentSelection
        {
            get => MenuItems.Count == 0 ? 0 : Math.Max(0, Math.Min(_index, MenuItems.Count - 1));
            set
            {
                _index = MenuItems.Count == 0 ? 0 : Math.Max(0, Math.Min(value, MenuItems.Count - 1));
                Normalize();
            }
        }

        /// <summary>Highlights the first item.</summary>
        public void RefreshIndex()
        {
            _top = 0;
            CurrentSelection = 0;
        }

        // The list is public and mods change it freely, so everything is checked again on every use.
        private void Normalize()
        {
            int count = MenuItems.Count;
            if (count == 0)
            {
                _index = _top = 0;
                return;
            }
            _index = Math.Max(0, Math.Min(_index, count - 1));
            if (!MenuItems[_index].Selectable)
            {
                int next = MenuItems.FindIndex(_index, i => i.Selectable);
                if (next < 0)
                    next = MenuItems.FindLastIndex(_index, i => i.Selectable);
                if (next >= 0)
                    _index = next;
            }
            // Show also the separators right above the first item.
            int first = _index;
            while (first > 0 && !MenuItems[first - 1].Selectable && _index - first + 1 < _maxItems)
                first--;
            if (first < _top)
                _top = first;
            if (_index >= _top + _maxItems)
                _top = _index - _maxItems + 1;
            _top = Math.Max(0, Math.Min(_top, count - _maxItems));
            for (int i = 0; i < count; i++)
                MenuItems[i].Selected = i == _index && MenuItems[i].Selectable;
        }

        private void MoveSelection(int direction)
        {
            Normalize();
            int count = MenuItems.Count, next = _index;
            for (int i = 0; i < count; i++)
            {
                next = (next + direction + count) % count;
                if (MenuItems[next].Selectable)
                    break;
            }
            if (count == 0 || next == _index || !MenuItems[next].Selectable)
                return;
            _index = next;
            Normalize();
            Play(AUDIO_UPDOWN);
            OnIndexChange?.Invoke(this, _index);
        }

        public void GoUp() => MoveSelection(-1);
        public void GoDown() => MoveSelection(1);
        public void GoUpOverflow() => MoveSelection(-1);
        public void GoDownOverflow() => MoveSelection(1);
        public void GoLeft() => ChangeValue(-1);
        public void GoRight() => ChangeValue(1);

        private void ChangeValue(int direction)
        {
            Normalize();
            UIMenuItem item = SelectedItem;
            if (item == null || !item.HasArrows)
                return;
            if (!item.Enabled)
                Play(AUDIO_ERROR);
            else if (item.Move(this, direction))
                Play(AUDIO_LEFTRIGHT);
        }

        public void SelectItem()
        {
            Normalize();
            UIMenuItem item = SelectedItem;
            if (item == null || !item.Selectable)
                return;
            if (!item.Enabled)
            {
                Play(AUDIO_ERROR);
                return;
            }
            Play(AUDIO_SELECT);
            if (item is UIMenuCheckboxItem checkbox)
            {
                checkbox.Checked = !checkbox.Checked;
                OnCheckboxChange?.Invoke(this, checkbox, checkbox.Checked);
                checkbox.CheckboxEventTrigger();
                return;
            }
            OnItemSelect?.Invoke(this, item, _index);
            item.Activate(this);
            // The mod may have closed this menu or removed the item in its events.
            if (!Visible || !Children.TryGetValue(item, out UIMenu child))
                return;
            Visible = false;
            child.Visible = true;
            OnMenuChange?.Invoke(this, child, true);
        }

        public void GoBack()
        {
            Play(AUDIO_BACK);
            Visible = false;
            UIMenu parent = ParentMenu;
            if (parent != null)
            {
                parent._returning = true;
                parent.Visible = true;
                parent._returning = false;
                OnMenuChange?.Invoke(this, parent, false);
            }
            OnMenuClose?.Invoke(this);
        }

        public bool Visible
        {
            get => _visible;
            set
            {
                if (_visible == value)
                    return;
                _visible = value;
                if (!value)
                    return;
                // The key that opened the menu may still be held: wait until it is released.
                _waitRelease = true;
                _held = null;
                _cursorKnown = false;
                _hintsDirty = true;
                if (ResetIndexOnOpen && !_returning)
                    RefreshIndex();
                Normalize();
                OnMenuOpen?.Invoke(this);
            }
        }
        private bool _returning;

        private void Play(string sound)
        {
            if (!string.IsNullOrEmpty(sound))
                Backend.Current.Sound(sound, AUDIO_LIBRARY);
        }

        #endregion

        #region Keys

        private readonly Dictionary<MenuControls, List<Keys>> _keys = new Dictionary<MenuControls, List<Keys>>();
        private readonly Dictionary<MenuControls, List<Control>> _controls = new Dictionary<MenuControls, List<Control>>();
        private static readonly MenuControls[] AllControls = (MenuControls[])Enum.GetValues(typeof(MenuControls));
        private MenuControls? _held;
        private int _heldSince, _nextRepeat;
        private bool _waitRelease;

        private static List<T> ListOf<T>(Dictionary<MenuControls, List<T>> all, MenuControls control)
        {
            if (!all.TryGetValue(control, out List<T> list))
                all[control] = list = new List<T>();
            return list;
        }

        /// <summary>Adds a keyboard key. It needs MenuPool.ProcessKey in the KeyDown event of the script.</summary>
        public void SetKey(MenuControls control, Keys keyToSet) => ListOf(_keys, control).Add(keyToSet);

        /// <summary>Adds a control of the game, which works with keyboard and gamepad.</summary>
        public void SetKey(MenuControls control, Control gtaControl) => ListOf(_controls, control).Add(gtaControl);

        /// <summary>Kept for compatibility: the control group does not matter any more.</summary>
        public void SetKey(MenuControls control, Control gtaControl, int controlIndex) => SetKey(control, gtaControl);

        /// <summary>Removes every key and control of an action.</summary>
        public void ResetKey(MenuControls control)
        {
            ListOf(_keys, control).Clear();
            ListOf(_controls, control).Clear();
        }

        public bool HasControlJustBeenPressed(MenuControls control, Keys key = Keys.None) =>
            key != Keys.None ? ListOf(_keys, control).Contains(key) : ListOf(_controls, control).Any(Backend.Current.JustPressed);

        public bool IsControlBeingPressed(MenuControls control, Keys key = Keys.None) =>
            key != Keys.None ? ListOf(_keys, control).Contains(key) : ListOf(_controls, control).Any(Backend.Current.Pressed);

        private void Run(MenuControls control)
        {
            switch (control)
            {
                case MenuControls.Up: GoUp(); break;
                case MenuControls.Down: GoDown(); break;
                case MenuControls.Left: GoLeft(); break;
                case MenuControls.Right: GoRight(); break;
                case MenuControls.Select: SelectItem(); break;
                case MenuControls.Back: GoBack(); break;
            }
        }

        /// <summary>Handles a key of the KeyDown event.</summary>
        public void ProcessKey(Keys key)
        {
            if (!Visible || key == Keys.None)
                return;
            foreach (MenuControls control in AllControls)
                if (ListOf(_keys, control).Contains(key))
                {
                    Run(control);
                    return;
                }
        }

        /// <summary>Reads the controls. MenuPool.ProcessMenus already does it.</summary>
        public void ProcessControl(Keys key = Keys.None)
        {
            if (!Visible)
                return;
            if (key != Keys.None)
            {
                ProcessKey(key);
                return;
            }
            if (_waitRelease)
            {
                if (IsControlBeingPressed(MenuControls.Select) || IsControlBeingPressed(MenuControls.Back))
                    return;
                _waitRelease = false;
            }
            int now = Backend.Current.Time;
            foreach (MenuControls control in AllControls)
            {
                if (!HasControlJustBeenPressed(control))
                    continue;
                bool repeats = control != MenuControls.Select && control != MenuControls.Back;
                _held = repeats ? control : (MenuControls?)null;
                _heldSince = now;
                _nextRepeat = unchecked(now + 400);
                Run(control);
                return;
            }
            if (_held == null)
                return;
            if (!IsControlBeingPressed(_held.Value))
            {
                _held = null;
                return;
            }
            if (unchecked(now - _nextRepeat) < 0)
                return;
            // Holding the key moves faster after a while.
            _nextRepeat = unchecked(now + (now - _heldSince > 2000 ? 50 : 120));
            // When going through the list by holding the key, stop at the ends.
            if (_held == MenuControls.Up && !MenuItems.Take(_index).Any(i => i.Selectable)
                || _held == MenuControls.Down && !MenuItems.Skip(_index + 1).Any(i => i.Selectable))
                return;
            Run(_held.Value);
        }

        #endregion

        #region Mouse

        private PointF _lastCursor;
        private bool _cursorKnown, _cursorShown;

        /// <summary>Reads the mouse. MenuPool.ProcessMenus already does it.</summary>
        public void ProcessMouse()
        {
            IBackend g = Backend.Current;
            _cursorShown = Visible && MouseControlsEnabled && !g.UsingGamepad;
            if (!_cursorShown)
            {
                foreach (UIMenuItem item in MenuItems)
                    item.Hovered = false;
                return;
            }
            PointF cursor = g.Cursor;
            Normalize();

            if (MouseEdgeEnabled)
            {
                if (cursor.X > g.ScreenWidth - 30f)
                    g.TurnCamera(-5f);
                else if (cursor.X < 30f)
                    g.TurnCamera(5f);
            }

            PointF origin = Origin();
            float x = origin.X, y = origin.Y + HeaderHeight, width = BaseWidth + WidthOffset;
            bool click = !_waitRelease && g.JustPressed(Control.CursorAccept);
            int last = Math.Min(MenuItems.Count, _top + _maxItems), over = -1;
            for (int i = 0; i < MenuItems.Count; i++)
            {
                float top = y + (i - _top) * RowHeight;
                bool inside = i >= _top && i < last && cursor.X >= x && cursor.X < x + width && cursor.Y >= top && cursor.Y < top + RowHeight;
                MenuItems[i].Hovered = inside && MenuItems[i].Selectable;
                if (MenuItems[i].Hovered)
                    over = i;
            }
            // A menu that opens under a still mouse must not lose its selection.
            bool moved = _cursorKnown && Math.Abs(cursor.X - _lastCursor.X) + Math.Abs(cursor.Y - _lastCursor.Y) > 1f;
            _lastCursor = cursor;
            _cursorKnown = true;

            if (over < 0)
            {
                // The two halves of the arrow bar under a long list.
                float bar = y + (last - _top) * RowHeight;
                if (click && MenuItems.Count > _maxItems && cursor.X >= x && cursor.X < x + width && cursor.Y >= bar && cursor.Y < bar + 37f)
                {
                    if (cursor.Y < bar + 18f) GoUp(); else GoDown();
                }
                return;
            }
            if (over != _index && (moved || click))
            {
                _index = over;
                Normalize();
                Play(AUDIO_UPDOWN);
                OnIndexChange?.Invoke(this, _index);
            }
            if (!click || over >= MenuItems.Count)
                return;
            // On a list or slider, the right half changes the value instead of selecting.
            if (MenuItems[over].HasArrows && cursor.X > x + width * 0.55f)
            {
                if (cursor.X > x + width * 0.8f) GoRight(); else GoLeft();
            }
            else
                SelectItem();
        }

        #endregion

        #region Drawing

        private readonly List<InstructionalButton> _extraButtons = new List<InstructionalButton>();
        private readonly List<ButtonHint> _hints = new List<ButtonHint>();
        private bool _buttonsEnabled = true, _hintsDirty = true, _hintsGamepad;
        private UIMenuItem _hintsItem;
        private int _hintsNext;
        private static bool _hintsDrawn;
        private static int _hintsDrawnAt;

        /// <summary>The hints use the bottom right corner, like the timer bars.</summary>
        internal static bool HintsVisible => _hintsDrawn && unchecked(Backend.Current.Time - _hintsDrawnAt) < 100;

        public void DisableInstructionalButtons(bool disable) => _buttonsEnabled = !disable;

        public void AddInstructionalButton(InstructionalButton button)
        {
            _extraButtons.Add(button);
            _hintsDirty = true;
        }

        public void RemoveInstructionalButton(InstructionalButton button)
        {
            _extraButtons.Remove(button);
            _hintsDirty = true;
        }

        /// <summary>Text of the select hint. Null, the default, uses the language of the game.</summary>
        public static string SelectButtonText { get; set; }
        /// <summary>Text of the back hint. Null, the default, uses the language of the game.</summary>
        public static string BackButtonText { get; set; }

        /// <summary>Call it after changing the text of a button hint.</summary>
        public void UpdateScaleform() => _hintsDirty = true;

        private float HeaderHeight => BannerHeight + (string.IsNullOrWhiteSpace(Subtitle.Caption) ? 0f : SubtitleHeight);

        private PointF Origin()
        {
            PointF safe = ScaleWithSafezone ? Backend.Current.Safezone : PointF.Empty;
            return new PointF(safe.X + Offset.X, safe.Y + Offset.Y);
        }

        /// <summary>Draws the menu. MenuPool.ProcessMenus already does it.</summary>
        public void Draw()
        {
            if (!Visible)
                return;
            IBackend g = Backend.Current;
            if (ControlDisablingEnabled)
                g.DisableControls();
            else
                g.BlockPhone();
            // After the line above, which enables the camera again.
            if (_cursorShown)
                g.ShowCursor();
            Normalize();

            PointF origin = Origin();
            float x = origin.X, y = origin.Y, width = BaseWidth + WidthOffset;
            DrawHeader(g, x, y, width);
            y += HeaderHeight;

            int count = Math.Min(MenuItems.Count - _top, _maxItems);
            if (count > 0)
                g.Sprite("commonmenu", "gradient_bgd", x, y, width, count * RowHeight, 0f, Color.White);
            for (int i = 0; i < count; i++)
            {
                UIMenuItem item = MenuItems[_top + i];
                item.Parent = this;
                item.Draw(new UIMenuItem.Area { X = x, Y = y + i * RowHeight, Width = width });
            }
            y += Math.Max(0, count) * RowHeight;

            if (MenuItems.Count > _maxItems)
            {
                g.Rect(x, y, width, 37f, Color.FromArgb(200, 0, 0, 0));
                g.Sprite("commonmenu", "shop_arrows_upanddown", x + width / 2f - 25f, y - 6f, 50f, 50f, 0f, Color.White);
                y += 37f;
            }
            DrawDescription(g, x, y + 2f, width);
            if (_buttonsEnabled)
                DrawHints(g);
        }

        private void DrawHeader(IBackend g, float x, float y, float width)
        {
            if (!string.IsNullOrEmpty(BannerTexture))
                g.Image(BannerTexture, x, y, width, BannerHeight, Color.White);
            else if (BannerRectangle != null)
                g.Rect(x, y, width, BannerHeight, BannerRectangle.Color);
            else if (BannerSprite != null)
                g.Sprite(BannerSprite.TextureDict, BannerSprite.TextureName, x, y, width, BannerHeight, 0f, BannerSprite.Color);

            DrawHeaderText(g, Title, x + (Title.TextAlignment == UIResText.Alignment.Centered ? WidthOffset / 2f : 0f), y);
            if (string.IsNullOrWhiteSpace(Subtitle.Caption))
                return;
            g.Rect(x, y + BannerHeight, width, SubtitleHeight, Color.Black);
            string counter = "";
            if (MenuItems.Count > _maxItems)
            {
                int total = MenuItems.Count(i => i.Selectable), current = MenuItems.Take(_index + 1).Count(i => i.Selectable);
                counter = CounterPretext + current + " / " + total;
                g.Text(counter, x + width - 6f, y + 110f, Font.ChaletLondon, 0.35f, Color.WhiteSmoke, UIResText.Alignment.Right, false, false, 0);
            }
            // A long subtitle must not cover the counter or leave the bar.
            string caption = Subtitle.Caption;
            if (Subtitle.TextAlignment == UIResText.Alignment.Left)
            {
                float room = width - Subtitle.Position.X - 8f - (counter.Length > 0 ? g.TextWidth(counter, Font.ChaletLondon, 0.35f) + 12f : 0f);
                caption = TextTools.Fit(caption, Subtitle.Font, Subtitle.Scale, room);
            }
            DrawHeaderText(g, Subtitle, x, y, caption);
        }

        private static void DrawHeaderText(IBackend g, UIResText t, float x, float y, string caption = null) =>
            g.Text(caption ?? t.Caption, x + t.Position.X, y + t.Position.Y, t.Font, t.Scale, t.Color, t.TextAlignment, t.DropShadow, t.Outline, t.Wrap);

        private void DrawDescription(IBackend g, float x, float y, float width)
        {
            string text = SelectedItem?.Description;
            if (string.IsNullOrWhiteSpace(text))
                return;
            int lines = g.LineCount(text, Font.ChaletLondon, 0.35f, width - 16f);
            g.Rect(x, y, width, 4f, Color.Black);
            g.Sprite("commonmenu", "gradient_bgd", x, y + 4f, width, lines * 25f + 11f, 0f, Color.White);
            g.Text(text, x + 8f, y + 6f, Font.ChaletLondon, 0.35f, Color.White, UIResText.Alignment.Left, false, false, width - 16f);
        }

        private void DrawHints(IBackend g)
        {
            bool gamepad = g.UsingGamepad, changed = false;
            int now = g.Time;
            // Refreshed also from time to time, because all the menus of the game share the same hints.
            if (_hintsDirty || gamepad != _hintsGamepad || _hintsItem != SelectedItem && _extraButtons.Count > 0 || unchecked(now - _hintsNext) >= 0)
            {
                _hintsDirty = false;
                _hintsGamepad = gamepad;
                _hintsItem = SelectedItem;
                _hintsNext = unchecked(now + 1000);
                changed = true;
                _hints.Clear();
                _hints.Add(new ButtonHint { Icon = g.ButtonIcon(Control.PhoneSelect), Text = SelectButtonText ?? g.Localized("HUD_INPUT2") });
                _hints.Add(new ButtonHint { Icon = g.ButtonIcon(Control.PhoneCancel), Text = BackButtonText ?? g.Localized("HUD_INPUT3") });
                foreach (InstructionalButton button in _extraButtons)
                    if (button.ItemBind == null || button.ItemBind == SelectedItem)
                        _hints.Add(new ButtonHint { Icon = button.GetButtonId(), Text = button.Text });
            }
            g.DrawButtons(_hints, changed);
            _hintsDrawn = true;
            _hintsDrawnAt = now;
        }

        #endregion

        /// <summary>True if the player is using a gamepad.</summary>
        public static bool IsUsingController => Backend.Current.UsingGamepad;
    }
}
