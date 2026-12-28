using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using GTA;
using NativeUI;
using NativeUI.Internal;
using Keys = System.Windows.Forms.Keys;

internal static class Program
{
    private static int _checks, _failed;
    private static FakeGame _game;

    private static void Check(bool ok, string what)
    {
        _checks++;
        if (ok) return;
        _failed++;
        Console.WriteLine("  FAIL " + what);
    }
    private static void Test(string name, Action body)
    {
        using (_game = new FakeGame())
        {
            Backend.Current = _game;
            int before = _failed;
            try { body(); } catch (Exception e) { _failed++; Console.WriteLine("  FAIL " + e); }
            Console.WriteLine((before == _failed ? "ok   " : "FAIL ") + name);
        }
    }
    private static void Frame(MenuPool pool, int ms = 16)
    {
        _game.Texts.Clear(); _game.TextBoxes.Clear();
        pool.ProcessMenus();
        _game.New.Clear();
        _game.Time += ms;
    }
    private static void Tap(MenuPool pool, Control c)
    {
        _game.New.Add(c); _game.Down.Add(c);
        Frame(pool);
        _game.Down.Remove(c);
        Frame(pool);
    }
    private static MenuPool Pool(out UIMenu menu, int items = 0)
    {
        var pool = new MenuPool();
        menu = new UIMenu("Test", "SUB");
        pool.Add(menu);
        for (int i = 0; i < items; i++) menu.AddItem(new UIMenuItem("Item " + i, "d" + i));
        return pool;
    }

    private static int Main(string[] args)
    {
        Test("empty menu does not fail", () =>
        {
            MenuPool pool = Pool(out UIMenu m);
            m.Visible = true;
            Frame(pool);
            foreach (Control c in new[] { Control.PhoneUp, Control.PhoneDown, Control.PhoneLeft, Control.PhoneRight, Control.FrontendAccept }) Tap(pool, c);
            Check(m.Visible && m.CurrentSelection == 0 && m.SelectedItem == null, "still open and empty");
        });
        Test("navigation, wrap and scroll", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 25);
            var seen = new List<int>();
            m.OnIndexChange += (s, i) => seen.Add(i);
            m.Visible = true; Frame(pool);
            Tap(pool, Control.PhoneUp);
            Check(m.CurrentSelection == 24, "up from the first goes to the last");
            Check(_game.Texts.Contains("Item 24") && _game.Texts.Contains("Item 15") && !_game.Texts.Contains("Item 14"), "last page visible");
            Check(_game.Texts.Contains("25 / 25"), "counter");
            string subtitle = m.Subtitle.Caption; m.Subtitle.Caption = "A very long subtitle that would cover the counter of the list"; Frame(pool);
            Check(_game.Texts.Any(t => t.StartsWith("A very long") && t.EndsWith("...")) && _game.Texts.Contains("25 / 25"), "long subtitle"); m.Subtitle.Caption = subtitle; Frame(pool);
            Tap(pool, Control.PhoneDown);
            Check(m.CurrentSelection == 0 && _game.Texts.Contains("Item 0"), "down from the last goes to the first");
            Check(seen.SequenceEqual(new[] { 24, 0 }), "one event per change");
            for (int i = 0; i < 25; i++) { Check(_game.Texts.Contains("Item " + m.CurrentSelection), "selected always visible"); Tap(pool, Control.PhoneDown); }
        });
        Test("separators are skipped", () =>
        {
            MenuPool pool = Pool(out UIMenu m);
            m.AddItem(new UIMenuSeparatorItem("A")); m.AddItem(new UIMenuItem("1")); m.AddItem(new UIMenuSeparatorItem()); m.AddItem(new UIMenuItem("2")); m.AddItem(new UIMenuSeparatorItem());
            m.Visible = true; Frame(pool);
            Check(m.CurrentSelection == 1, "starts on the first item");
            Tap(pool, Control.PhoneDown); Check(m.CurrentSelection == 3, "jumps down");
            Tap(pool, Control.PhoneDown); Check(m.CurrentSelection == 1, "wraps");
            Tap(pool, Control.PhoneUp); Check(m.CurrentSelection == 3, "wraps up");
            m.Clear(); m.AddItem(new UIMenuSeparatorItem()); Frame(pool);
            Tap(pool, Control.PhoneDown); Tap(pool, Control.FrontendAccept); Check(m.Visible, "only separators");
        });
        Test("checkbox, list, slider and dynamic list", () =>
        {
            MenuPool pool = Pool(out UIMenu m);
            var c = new UIMenuCheckboxItem("c", false); var l = new UIMenuListItem("l", new List<object> { "a", 7, 2.5 }, 0);
            var s = new UIMenuSliderItem("s") { Maximum = 12, Multiplier = 5 }; var d = new UIMenuDynamicListItem("d", "0", (i, dir) => (int.Parse(i.CurrentListItem) + (dir == UIMenuDynamicListItem.ChangeDirection.Left ? -1 : 1)).ToString());
            foreach (UIMenuItem i in new UIMenuItem[] { c, l, s, d }) m.AddItem(i);
            var log = new List<string>();
            m.OnCheckboxChange += (a, i, v) => log.Add("check" + v); c.CheckboxEvent += (i, v) => log.Add("own" + v);
            m.OnListChange += (a, i, v) => log.Add("list" + i.Items[v]); l.OnListChanged += (i, v) => log.Add("own" + v);
            m.OnSliderChange += (a, i, v) => log.Add("slide" + v); m.OnItemSelect += (a, i, v) => log.Add("select" + v);
            m.Visible = true; Frame(pool);
            Tap(pool, Control.FrontendAccept); Tap(pool, Control.PhoneDown);
            Tap(pool, Control.PhoneRight); Tap(pool, Control.PhoneLeft); Tap(pool, Control.PhoneLeft); Tap(pool, Control.FrontendAccept);
            Check(string.Join(",", log) == "checkTrue,ownTrue,list7,own1,lista,own0,list" + 2.5 + ",own2,select1", string.Join(",", log));
            Tap(pool, Control.PhoneDown); log.Clear();
            for (int i = 0; i < 5; i++) Tap(pool, Control.PhoneRight);
            Check(s.Value == 12 && log.Count == 3, "slider stops at the maximum without more events");
            s.Maximum = 0; Check(s.Maximum == 1 && s.Value == 1, "maximum is never zero"); Frame(pool);
            Tap(pool, Control.PhoneDown); Tap(pool, Control.PhoneLeft); Check(d.CurrentListItem == "-1", "dynamic list");
            l.Items = new List<object>(); Frame(pool); Check(l.CurrentItem() == "" && l.SelectedValue == null, "empty list");
            l.Items = new List<object> { "x", "y" }; l.Index = -1; Check(l.Index == 1, "negative index"); l.Items.RemoveAt(1); Check(l.CurrentItem() == "x", "shrunk list");
        });
        Test("disabled items", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 1); int n = 0;
            m.MenuItems[0].Enabled = false; m.OnItemSelect += (a, b, c) => n++;
            m.Visible = true; Frame(pool); Tap(pool, Control.FrontendAccept);
            Check(n == 0 && _game.Sounds.Last() == "ERROR", "cannot be used");
        });
        Test("submenus", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 3);
            UIMenu sub = pool.AddSubMenu(m, "Sub", "desc"); sub.AddItem(new UIMenuItem("inside"));
            var log = new List<string>();
            m.OnMenuChange += (a, b, f) => log.Add("m" + f); sub.OnMenuChange += (a, b, f) => log.Add("s" + f); sub.OnMenuClose += a => log.Add("close");
            m.Visible = true; m.CurrentSelection = 3; Frame(pool); Tap(pool, Control.FrontendAccept);
            Check(sub.Visible && !m.Visible && pool.CurrentMenu == sub, "enters");
            Tap(pool, Control.PhoneCancel);
            Check(m.Visible && !sub.Visible && m.CurrentSelection == 3, "comes back to the same item");
            Check(string.Join(",", log) == "mTrue,sFalse,close", string.Join(",", log));
            m.MenuItems[3].Activated += (a, b) => m.Visible = false;
            Tap(pool, Control.FrontendAccept); Check(!pool.IsAnyMenuOpen(), "a menu closed by its event does not open the submenu");
        });
        Test("the key that opens does not select", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 2); int n = 0; m.OnItemSelect += (a, b, c) => n++;
            _game.Down.Add(Control.FrontendAccept); _game.New.Add(Control.FrontendAccept);
            m.Visible = true; Frame(pool); Frame(pool); Check(n == 0, "ignored while held");
            _game.Down.Clear(); Frame(pool); Tap(pool, Control.FrontendAccept); Check(n == 1, "works after releasing");
        });
        Test("holding a key", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 40); m.Visible = true; Frame(pool);
            _game.New.Add(Control.PhoneDown); _game.Down.Add(Control.PhoneDown); Frame(pool);
            for (int i = 0; i < 20; i++) Frame(pool); Check(m.CurrentSelection == 1, "waits before repeating");
            for (int i = 0; i < 60; i++) Frame(pool); int a = m.CurrentSelection; Check(a > 5 && a < 12, "repeats: " + a);
            for (int i = 0; i < 400; i++) Frame(pool); Check(m.CurrentSelection == 39, "stops at the end");
            _game.Down.Clear(); Frame(pool); Tap(pool, Control.PhoneDown); Check(m.CurrentSelection == 0, "a new press wraps");
        });
        Test("changing the items while open", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 20); m.Visible = true; m.CurrentSelection = 15; Frame(pool);
            UIMenuItem selected = m.SelectedItem; m.RemoveItemAt(2); m.InsertItem(0, new UIMenuItem("new")); m.InsertItem(0, new UIMenuItem("new"));
            Check(m.SelectedItem == selected, "same item"); Frame(pool); Check(_game.Texts.Contains("Item 15"), "still visible");
            m.MenuItems.RemoveRange(3, m.MenuItems.Count - 3); Frame(pool); Check(m.CurrentSelection == 2 && _game.Texts.Contains("new"), "list cut from outside");
            m.OnItemSelect += (a, b, c) => m.Clear(); Tap(pool, Control.FrontendAccept); Check(m.Size == 0 && m.Visible, "cleared from its own event");
            m.AddItem(new UIMenuItem("a")); m.Remove(i => i.Text == "a"); Check(m.Size == 0, "remove by condition");
        });
        Test("keyboard keys and custom controls", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 3); m.Visible = true; Frame(pool);
            pool.SetKey(UIMenu.MenuControls.Down, Keys.NumPad2); pool.ProcessKey(Keys.NumPad2); Check(m.CurrentSelection == 1, "key"); pool.ProcessKey(Keys.A); Check(m.CurrentSelection == 1, "other key");
            pool.ResetKey(UIMenu.MenuControls.Down); Tap(pool, Control.PhoneDown); Check(m.CurrentSelection == 1, "reset"); pool.SetKey(UIMenu.MenuControls.Down, Control.Jump, 2); Tap(pool, Control.Jump); Check(m.CurrentSelection == 2, "custom");
        });
        Test("controls stay blocked for a moment after closing", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 1); Frame(pool); Check(_game.Disabled == 0, "nothing while closed");
            m.Visible = true; Frame(pool); Tap(pool, Control.PhoneCancel); Check(!m.Visible, "closed");
            int n = _game.Disabled; Frame(pool); Check(_game.Disabled == n + 1, "blocked"); for (int i = 0; i < 30; i++) Frame(pool); n = _game.Disabled; Frame(pool); Check(_game.Disabled == n, "released");
        });
        Test("mouse", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 3); m.AddItem(new UIMenuListItem("list", new[] { "a", "b", "c" })); int n = -1; m.OnItemSelect += (a, b, i) => n = i;
            m.Visible = true; Frame(pool); float top = 27 + 144;
            _game.Cursor = new PointF(100, top + 38 * 2 + 10); Frame(pool); Check(m.CurrentSelection == 2 && m.MenuItems[2].Hovered, "hover selects");
            Tap(pool, Control.PhoneUp); Check(m.CurrentSelection == 1, "a still mouse does not fight the keyboard");
            Tap(pool, Control.CursorAccept); Check(n == 2, "click");
            var list = (UIMenuListItem)m.MenuItems[3]; _game.Cursor = new PointF(48 + 420, top + 38 * 3 + 10); Tap(pool, Control.CursorAccept); Check(list.Index == 1, "right arrow"); _game.Cursor = new PointF(48 + 260, top + 38 * 3 + 10); Tap(pool, Control.CursorAccept); Check(list.Index == 0, "left arrow");
            _game.Cursor = new PointF(5, 900); Frame(pool); Check(_game.Turned > 0, "edge"); _game.UsingGamepad = true; float t = _game.Turned; Frame(pool); Check(_game.Turned == t, "no mouse with a gamepad");
        });
        Test("a menu opened under a still mouse", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 5); _game.Cursor = new PointF(100, 27 + 144 + 38 * 3 + 10);
            m.Visible = true; Frame(pool); Frame(pool); Check(m.CurrentSelection == 0, "keeps its selection");
            Check(_game.LastControls == "cursor", "the camera stays blocked while the cursor is visible");
            _game.Cursor = new PointF(110, 27 + 144 + 38 * 3 + 12); Frame(pool); Check(m.CurrentSelection == 3, "follows the mouse when it moves");
        });
        Test("long and strange texts", () =>
        {
            foreach (string s in new[] { new string('a', 500), string.Concat(Enumerable.Repeat("ñandú 日本 😀 ", 40)), string.Concat(Enumerable.Repeat("~r~red ~b~blue~w~ ", 30)), "short", new string('~', 300) })
            {
                List<string> parts = TextTools.Split(s).ToList();
                Check(string.Concat(parts) == s && parts.All(p => Encoding.UTF8.GetByteCount(p) <= 99 && p.Length > 0 && !char.IsLowSurrogate(p[0])), "split");
            }
            Check(TextTools.Split(string.Concat(Enumerable.Repeat("~r~red ~b~blue~w~ ", 30))).All(p => p.Count(c => c == '~') % 2 == 0), "colour codes are not broken");
            MenuPool pool = Pool(out UIMenu m); m.AddItem(new UIMenuItem(new string('W', 200), null)); m.AddItem(new UIMenuListItem("A label that is really quite long for a menu", new[] { "And a value that is even longer than the label" }) ); var v = new UIMenuItem("Label"); v.SetRightLabel(new string('x', 100)); m.AddItem(v);
            foreach (int w in new[] { 0, 200, -200 }) { m.SetMenuWidthOffset(w); m.Visible = true; Frame(pool); Check(_game.TextBoxes.Where(b => b.Y > 27 + 144).All(b => b.Left >= 48 && b.Right <= 48 + 431 + w + 1), "inside the menu " + w); }
        });
        Test("one hint update per second at most", () =>
        {
            MenuPool pool = Pool(out UIMenu m, 5); m.Visible = true; for (int i = 0; i < 125; i++) Frame(pool); Check(_game.ButtonUpdates <= 4, _game.ButtonUpdates + " updates in 2 s");
        });
        if (args.Length > 0) Pictures(args[0]);
        Console.WriteLine($"{_checks} checks, {_failed} failed");
        return _failed == 0 ? 0 : 1;
    }

    // ---------------------------------------------------------------- pictures

    private static void Picture(string file, float width, MenuPool pool)
    {
        _game.ScreenWidth = width; _game.Safezone = new PointF(width * .025f, 27f);
        using (var bmp = new Bitmap((int)width, 1080)) using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (var sky = new LinearGradientBrush(new Rectangle(0, 0, (int)width, 1080), Color.FromArgb(120, 140, 160), Color.FromArgb(60, 70, 62), 90f)) g.FillRectangle(sky, 0, 0, width, 1080);
            _game.Picture = g; Frame(pool); _game.Picture = null;
            bmp.Save(file, ImageFormat.Png);
        }
    }

    private static void Pictures(string folder)
    {
        Directory.CreateDirectory(folder);
        Test("pictures", () =>
        {
            MenuPool pool = Pool(out UIMenu m); m.Title.Caption = "NativeUI"; m.Subtitle.Caption = "~b~ITEM TYPES"; m.CounterPretext = "~b~";
            var star = new UIMenuItem("Normal item", "A long description is split into lines by itself, so the mod does not have to measure or cut the text."); star.SetLeftBadge(UIMenuItem.BadgeStyle.Star); star.SetRightLabel("$1,500"); m.AddItem(star);
            m.AddItem(new UIMenuCheckboxItem("Ticked checkbox", true)); m.AddItem(new UIMenuCheckboxItem("Empty checkbox", false));
            m.AddItem(new UIMenuSeparatorItem("Values")); m.AddItem(new UIMenuListItem("Food", new[] { "Banana", "Pizza" })); m.AddItem(new UIMenuSliderItem("Volume", "", true) { Value = 65 });
            m.AddItem(new UIMenuSeparatorItem()); m.AddItem(new UIMenuItem("Disabled") { Enabled = false }); m.AddItem(new UIMenuColoredItem("Coloured", Color.FromArgb(150, 160, 30, 30), Color.FromArgb(230, 90, 90)));
            pool.AddSubMenu(m, "Another menu"); for (int i = 0; i < 5; i++) m.AddItem(new UIMenuItem("More " + i));
            m.Visible = true;
            Picture(Path.Combine(folder, "1.png"), 1920, pool); m.CurrentSelection = 4; Picture(Path.Combine(folder, "2.png"), 1920, pool);
            m.CurrentSelection = 5; m.SetMenuWidthOffset(120); Picture(Path.Combine(folder, "3.png"), 2560, pool); m.SetMenuWidthOffset(0); m.CurrentSelection = 14; Picture(Path.Combine(folder, "4.png"), 1440, pool);
        });
    }
}
