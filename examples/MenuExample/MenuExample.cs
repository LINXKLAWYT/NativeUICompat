using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GTA;
using GTA.Math;
using GTA.Native;
using NativeUI;
using Badge = NativeUI.UIMenuItem.BadgeStyle;

/// <summary>
/// Shows everything that NativeUICompat can do, with options that really work.
/// Press F5 to open it. The key can be changed in NativeUICompat.Example.ini.
/// </summary>
public class MenuExample : Script
{
    private readonly MenuPool pool = new MenuPool();
    private readonly UIMenu main;
    private readonly TimerBarPool bars = new TimerBarPool();
    private bool neverWanted;

    public MenuExample()
    {
        Keys key = Settings.GetValue("Settings", "MenuKey", Keys.F5);

        main = new UIMenu("NativeUI", "~b~NATIVEUICOMPAT 2.0") { CounterPretext = "~b~" };
        pool.Add(main);

        // Without these two lines the hints would use the language of the game.
        UIMenu.SelectButtonText = "Select";
        UIMenu.BackButtonText = "Back";

        AddPlayerMenu();
        AddVehicleMenu();
        AddWorldMenu();
        main.AddItem(new UIMenuSeparatorItem("Library"));
        AddItemsMenu();
        AddBadgesMenu();
        AddMessagesMenu();
        AddAppearanceMenu();

        KeyDown += (sender, e) =>
        {
            if (e.KeyCode != key)
                return;
            if (pool.IsAnyMenuOpen())
                pool.CloseAllMenus();
            else
                main.Visible = true;
        };
        Tick += OnTick;
    }

    private void OnTick(object sender, EventArgs e)
    {
        pool.ProcessMenus();
        bars.Draw();
        if (neverWanted && Game.Player.WantedLevel > 0)
            Game.Player.WantedLevel = 0;
    }

    // ---------------------------------------------------------------- player

    private void AddPlayerMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "Player", "Health, armour and police.");

        var heal = new UIMenuItem("Heal", "Restores your health and armour.");
        heal.SetLeftBadge(Badge.Heart);
        heal.Activated += (sender, item) =>
        {
            Ped player = Game.Player.Character;
            player.Health = player.MaxHealth;
            player.Armor = 100;
            GTA.UI.Notification.Show("Health and armour ~g~restored~w~.");
        };
        menu.AddItem(heal);

        var invincible = new UIMenuCheckboxItem("Invincible", Game.Player.IsInvincible, "Nothing can hurt you.");
        invincible.CheckboxEvent += (item, on) => Game.Player.IsInvincible = on;
        menu.AddItem(invincible);

        var stars = new UIMenuListItem("Wanted level", Enumerable.Range(0, 6).Select(i => i.ToString()), 0, "Changes as you move left and right.");
        stars.OnListChanged += (item, index) => Game.Player.WantedLevel = index;
        menu.AddItem(stars);

        var never = new UIMenuCheckboxItem("Never wanted", false, "The police ignore you. While it is on, the wanted level cannot be changed.");
        never.CheckboxEvent += (item, on) =>
        {
            neverWanted = on;
            stars.Enabled = !on;
            if (on)
                stars.Index = 0;
        };
        menu.AddItem(never);
    }

    // ---------------------------------------------------------------- vehicle

    private void AddVehicleMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "Vehicle", "Spawn a vehicle and change its colour.");
        var models = new List<object> { VehicleHash.Adder, VehicleHash.Zentorno, VehicleHash.Sultan, VehicleHash.Sanchez, VehicleHash.Bati, VehicleHash.Buffalo };
        Vehicle Current() => Game.Player.Character.CurrentVehicle;

        var spawn = new UIMenuListItem("Spawn", models, 0, "Left and right to choose, Enter to spawn it.");
        spawn.SetLeftBadge(Badge.Car);
        spawn.Activated += (sender, item) =>
        {
            Ped player = Game.Player.Character;
            var model = new Model((VehicleHash)spawn.SelectedValue);
            if (!model.Request(3000))
            {
                GTA.UI.Notification.Show("~r~The model could not be loaded.");
                return;
            }
            Vehicle vehicle = World.CreateVehicle(model, player.GetOffsetPosition(new Vector3(0f, 5f, 0.5f)), player.Heading + 90f);
            model.MarkAsNoLongerNeeded();
            if (vehicle == null)
                return;
            vehicle.PlaceOnGround();
            player.SetIntoVehicle(vehicle, VehicleSeat.Driver);
            vehicle.MarkAsNoLongerNeeded();
        };
        menu.AddItem(spawn);

        menu.AddItem(new UIMenuSeparatorItem("Colour"));
        UIMenuSliderItem red = ColourSlider("Red", Color.FromArgb(220, 50, 50));
        UIMenuSliderItem green = ColourSlider("Green", Color.FromArgb(60, 180, 75));
        UIMenuSliderItem blue = ColourSlider("Blue", Color.FromArgb(57, 116, 200));
        foreach (UIMenuSliderItem slider in new[] { red, green, blue })
            menu.AddItem(slider);
        menu.OnSliderChange += (sender, item, value) =>
        {
            Vehicle vehicle = Current();
            if (vehicle != null)
                vehicle.Mods.CustomPrimaryColor = Color.FromArgb(red.Value, green.Value, blue.Value);
        };

        menu.AddItem(new UIMenuSeparatorItem());
        var repair = new UIMenuItem("Repair", "Leaves the vehicle as new.");
        repair.SetRightBadge(Badge.Tick);
        repair.Activated += (sender, item) => Current()?.Repair();
        menu.AddItem(repair);

        // Items can be enabled and disabled at any time.
        menu.OnMenuOpen += sender =>
        {
            bool driving = Current() != null;
            red.Enabled = green.Enabled = blue.Enabled = repair.Enabled = driving;
        };
        spawn.Activated += (sender, item) => red.Enabled = green.Enabled = blue.Enabled = repair.Enabled = Current() != null;
    }

    private static UIMenuSliderItem ColourSlider(string text, Color colour) =>
        new UIMenuSliderItem(text, "Get into a vehicle to use it.") { Maximum = 255, Multiplier = 15, Value = 120, BarColor = colour };

    // ---------------------------------------------------------------- world

    private void AddWorldMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "World", "Time and weather.");

        // A dynamic list calculates its text while the player moves.
        var hour = new UIMenuDynamicListItem("Hour", "Moves the clock one hour at a time.", Clock(), (item, direction) =>
        {
            int now = World.CurrentTimeOfDay.Hours + (direction == UIMenuDynamicListItem.ChangeDirection.Left ? -1 : 1);
            World.CurrentTimeOfDay = new TimeSpan((now + 24) % 24, 0, 0);
            return Clock();
        });
        menu.AddItem(hour);
        menu.OnMenuOpen += sender => hour.CurrentListItem = Clock();

        var types = new List<object> { Weather.ExtraSunny, Weather.Clear, Weather.Clouds, Weather.Foggy, Weather.Raining, Weather.ThunderStorm, Weather.Christmas };
        var weather = new UIMenuListItem("Weather", types, 0, "Press Enter to apply it.");
        weather.Activated += (sender, item) => World.Weather = (Weather)weather.SelectedValue;
        menu.AddItem(weather);
    }

    private static string Clock() => World.CurrentTimeOfDay.ToString(@"hh\:mm");

    // ---------------------------------------------------------------- items

    private void AddItemsMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "Item types", "One example of each item.");

        var normal = new UIMenuItem("Normal item", "A long description is split into lines by itself, so the mod does not have to measure or cut the text.");
        normal.SetRightLabel("$1,500");
        menu.AddItem(normal);
        menu.AddItem(new UIMenuCheckboxItem("Checkbox", true, "Enter changes it."));
        menu.AddItem(new UIMenuListItem("List", new[] { "First", "Second", "Third" }, 0, "Left and right change the value. Hold the key to go faster."));
        menu.AddItem(new UIMenuSliderItem("Slider", "With a mark in the middle.", true) { Value = 65 });
        menu.AddItem(new UIMenuItem("Disabled item", "It can be highlighted, but not used.") { Enabled = false });
        menu.AddItem(new UIMenuSeparatorItem("Separator"));
        menu.AddItem(new UIMenuColoredItem("Coloured item", "Each state has its own colours.", Color.FromArgb(150, 160, 30, 30), Color.FromArgb(230, 90, 90)));

        UIMenu longList = pool.AddSubMenu(menu, "Long list", "A hundred items: only the visible ones are drawn.");
        for (int i = 1; i <= 100; i++)
            longList.AddItem(new UIMenuItem("Item " + i));

        menu.OnItemSelect += (sender, item, index) => GTA.UI.Screen.ShowSubtitle("Selected: ~b~" + item.Text);
        menu.AddInstructionalButton(new InstructionalButton(GTA.Control.PhoneRight, "Change value"));
    }

    private void AddBadgesMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "Badges", "Icons for the left and right of an item.");
        foreach (Badge badge in Enum.GetValues(typeof(Badge)))
        {
            if (badge == Badge.None)
                continue;
            var item = new UIMenuItem(badge.ToString());
            item.SetLeftBadge(badge);
            item.SetRightBadge(badge);
            menu.AddItem(item);
        }
    }

    // ---------------------------------------------------------------- messages

    private void AddMessagesMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "Messages", "Big messages and timer bars.");
        BigMessageHandler message = BigMessageThread.MessageInstance;

        void Add(string text, Action action)
        {
            var item = new UIMenuItem(text);
            item.Activated += (sender, i) => action();
            menu.AddItem(item);
        }
        Add("Mission passed", () => message.ShowMissionPassedMessage("mission passed"));
        Add("Shard", () => message.ShowSimpleShard("NativeUICompat", "Big messages are easy"));
        Add("Coloured shard", () => message.ShowColoredShard("Wasted time", "This one has colours", HudColor.HUD_COLOUR_WHITE, HudColor.HUD_COLOUR_RED));

        menu.AddItem(new UIMenuSeparatorItem("Timer bars"));
        var progress = new BarTimerBar("PROGRESS") { Percentage = 0.65f, ForegroundColor = Color.FromArgb(57, 116, 200), BackgroundColor = Color.FromArgb(4, 32, 57) };
        var text2 = new TextTimerBar("SCORE", "1,250");
        var show = new UIMenuCheckboxItem("Show timer bars", false, "At the bottom right of the screen.");
        show.CheckboxEvent += (item, on) =>
        {
            if (on)
            {
                bars.Add(progress);
                bars.Add(text2);
            }
            else
            {
                bars.Remove(progress);
                bars.Remove(text2);
            }
        };
        menu.AddItem(show);
        var level = new UIMenuSliderItem("Progress", "Moves the first bar.") { Value = 65 };
        level.OnSliderChanged += (item, value) => progress.Percentage = value / 100f;
        menu.AddItem(level);
    }

    // ---------------------------------------------------------------- appearance

    private void AddAppearanceMenu()
    {
        UIMenu menu = pool.AddSubMenu(main, "Appearance", "Changes the look of this very menu.");

        var banners = new Dictionary<string, Action>
        {
            { "Default", () => pool.SetBannerType(new Sprite("commonmenu", "interaction_bgd", Point.Empty, Size.Empty)) },
            { "Red", () => pool.SetBannerType(new UIResRectangle(Point.Empty, Size.Empty, Color.FromArgb(170, 30, 40))) },
            { "Green", () => pool.SetBannerType(new UIResRectangle(Point.Empty, Size.Empty, Color.FromArgb(30, 120, 70))) },
            { "Los Santos Customs", () => pool.SetBannerType(new Sprite("shopui_title_carmod", "shopui_title_carmod", Point.Empty, Size.Empty)) },
        };
        var banner = new UIMenuListItem("Banner", banners.Keys, 0, "Any colour, texture of the game or image file.");
        banner.OnListChanged += (item, index) =>
        {
            banners[item.CurrentItem()]();
            string title = item.CurrentItem() == "Los Santos Customs" ? "" : "NativeUI";
            foreach (UIMenu m in pool.ToList())
                m.Title.Caption = title;
        };
        menu.AddItem(banner);

        var width = new UIMenuSliderItem("Width", "From 431 to 631 pixels.") { Maximum = 200, Multiplier = 20 };
        width.OnSliderChanged += (item, value) => pool.WidthOffset = value;
        menu.AddItem(width);

        var rows = new UIMenuListItem("Visible rows", new[] { "5", "7", "10", "14" }, 2, "Look at the badges menu to see the difference.");
        rows.OnListChanged += (item, index) =>
        {
            foreach (UIMenu m in pool.ToList())
                m.MaxItemsOnScreen = int.Parse(item.CurrentItem());
        };
        menu.AddItem(rows);

        var mouse = new UIMenuCheckboxItem("Mouse", true, "Without it, the mouse moves the camera as usual.");
        mouse.CheckboxEvent += (item, on) => pool.MouseControlsEnabled = on;
        menu.AddItem(mouse);
    }
}
