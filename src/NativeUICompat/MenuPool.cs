using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NativeUI.Internal;
using Control = GTA.Control;

namespace NativeUI
{
    /// <summary>
    /// Keeps the menus of a script together. Call <see cref="ProcessMenus"/> in the Tick event.
    /// </summary>
    public class MenuPool
    {
        private readonly List<UIMenu> _menus = new List<UIMenu>();

        /// <summary>New submenus copy the banner of their parent.</summary>
        public bool BannerInheritance = true;
        /// <summary>New submenus copy the offset of their parent.</summary>
        public bool OffsetInheritance = true;

        #region Settings for every menu

        public bool MouseEdgeEnabled { set => _menus.ForEach(m => m.MouseEdgeEnabled = value); }
        public bool ControlDisablingEnabled { set => _menus.ForEach(m => m.ControlDisablingEnabled = value); }
        public bool ResetCursorOnOpen { set => _menus.ForEach(m => m.ResetCursorOnOpen = value); }
        public bool UseCursor { set => _menus.ForEach(m => m.UseCursor = value); }
        public bool MouseControlsEnabled { set => _menus.ForEach(m => m.MouseControlsEnabled = value); }
        public bool FormatDescriptions { set => _menus.ForEach(m => m.FormatDescriptions = value); }
        public string AUDIO_LIBRARY { set => _menus.ForEach(m => m.AUDIO_LIBRARY = value); }
        public string AUDIO_UPDOWN { set => _menus.ForEach(m => m.AUDIO_UPDOWN = value); }
        public string AUDIO_LEFTRIGHT { set => _menus.ForEach(m => m.AUDIO_LEFTRIGHT = value); }
        public string AUDIO_SELECT { set => _menus.ForEach(m => m.AUDIO_SELECT = value); }
        public string AUDIO_BACK { set => _menus.ForEach(m => m.AUDIO_BACK = value); }
        public string AUDIO_ERROR { set => _menus.ForEach(m => m.AUDIO_ERROR = value); }
        public int WidthOffset { set => _menus.ForEach(m => m.SetMenuWidthOffset(value)); }
        public string CounterPretext { set => _menus.ForEach(m => m.CounterPretext = value); }
        public bool DisableInstructionalButtons { set => _menus.ForEach(m => m.DisableInstructionalButtons(value)); }

        public void SetBannerType(Sprite bannerType) => _menus.ForEach(m => m.SetBannerType(bannerType));
        public void SetBannerType(UIResRectangle bannerType) => _menus.ForEach(m => m.SetBannerType(bannerType));
        public void SetBannerType(string bannerPath) => _menus.ForEach(m => m.SetBannerType(bannerPath));
        public void SetKey(UIMenu.MenuControls menuControl, Control control) => _menus.ForEach(m => m.SetKey(menuControl, control));
        public void SetKey(UIMenu.MenuControls menuControl, Control control, int controllerIndex) => SetKey(menuControl, control);
        public void SetKey(UIMenu.MenuControls menuControl, Keys control) => _menus.ForEach(m => m.SetKey(menuControl, control));
        public void ResetKey(UIMenu.MenuControls menuControl) => _menus.ForEach(m => m.ResetKey(menuControl));

        #endregion

        public void Add(UIMenu menu)
        {
            if (menu != null && !_menus.Contains(menu))
                _menus.Add(menu);
        }

        public bool Remove(UIMenu menu) => _menus.Remove(menu);
        public List<UIMenu> ToList() => _menus;

        /// <summary>Adds an item to the menu and creates the submenu that it opens.</summary>
        public UIMenu AddSubMenu(UIMenu menu, string text) => AddSubMenu(menu, text, "");
        public UIMenu AddSubMenu(UIMenu menu, string text, Point offset) => AddSubMenu(menu, text, "", offset);
        public UIMenu AddSubMenu(UIMenu menu, string text, string description) =>
            AddSubMenu(menu, text, description, OffsetInheritance ? menu.Offset : Point.Empty);

        public UIMenu AddSubMenu(UIMenu menu, string text, string description, Point offset)
        {
            var item = new UIMenuItem(text, description);
            menu.AddItem(item);
            var submenu = new UIMenu(menu.Title.Caption, text, offset);
            if (BannerInheritance)
                submenu.CopyBanner(menu);
            submenu.MouseEdgeEnabled = menu.MouseEdgeEnabled;
            submenu.MouseControlsEnabled = menu.MouseControlsEnabled;
            submenu.ControlDisablingEnabled = menu.ControlDisablingEnabled;
            submenu.MaxItemsOnScreen = menu.MaxItemsOnScreen;
            submenu.SetMenuWidthOffset(menu.WidthOffset);
            Add(submenu);
            menu.BindMenuToItem(submenu, item);
            return submenu;
        }

        /// <summary>The menu on the screen, or null.</summary>
        public UIMenu CurrentMenu => _menus.FirstOrDefault(m => m.Visible);
        public bool IsAnyMenuOpen() => CurrentMenu != null;
        public void RefreshIndex() => _menus.ForEach(m => m.RefreshIndex());

        public void CloseAllMenus()
        {
            foreach (UIMenu menu in _menus.Where(m => m.Visible).ToList())
                menu.Visible = false;
        }

        /// <summary>Reads the controls and draws the open menu. Call it on every tick; with no menu open it costs nothing.</summary>
        public void ProcessMenus()
        {
            ProcessControl();
            ProcessMouse();
            Draw();

            // The key that closed the menu is still down: without this, Esc would open the pause menu and Enter the phone.
            UIMenu current = CurrentMenu;
            if (current != null)
                _last = current;
            else if (_last != null)
            {
                int now = Backend.Current.Time;
                if (!_closing)
                {
                    _closing = true;
                    _closedAt = now;
                }
                if (_last.ControlDisablingEnabled && unchecked(now - _closedAt) < 250)
                {
                    Backend.Current.DisableControls();
                    return;
                }
                _last = null;
            }
            _closing = false;
        }
        private UIMenu _last;
        private bool _closing;
        private int _closedAt;

        // Only one menu at a time: the events may open another one, which will be read on the next tick.
        public void ProcessControl() => CurrentMenu?.ProcessControl();
        public void ProcessMouse() => CurrentMenu?.ProcessMouse();
        public void Draw() => CurrentMenu?.Draw();

        /// <summary>Call it in the KeyDown event if you use SetKey with keyboard keys.</summary>
        public void ProcessKey(Keys key) => CurrentMenu?.ProcessKey(key);
    }
}
