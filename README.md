# NativeUICompat

[All my GTA V mods](https://linxklawyt.github.io/klaw-gta-mods/)

The classic NativeUI menus for GTA V, rewritten from scratch for **ScriptHookVDotNet 3**.

It keeps the names and methods of NativeUI (`UIMenu`, `MenuPool`, `UIMenuListItem`...), so the source of an old mod can usually be updated by changing the reference and recompiling.

![Main menu of the example](images/1-main-menu.jpg)

## For players

1. Install [ScriptHookV](http://www.dev-c.com/gtav/scripthookv/) and ScriptHookVDotNet 3.
2. Copy `NativeUICompat.dll` to the `scripts` folder of the game.

By itself it does nothing: it is used by other mods. Mods that were already compiled for the old `NativeUI.dll` still need that file.

## For modders

```csharp
using System;
using System.Windows.Forms;
using GTA;
using NativeUI;

public class MyMod : Script
{
    private readonly MenuPool pool = new MenuPool();

    public MyMod()
    {
        var menu = new UIMenu("My mod", "OPTIONS");
        pool.Add(menu);

        var god = new UIMenuCheckboxItem("Invincible", false, "Nothing can hurt you.");
        god.CheckboxEvent += (item, on) => Game.Player.IsInvincible = on;
        menu.AddItem(god);

        UIMenu more = pool.AddSubMenu(menu, "More options");
        more.AddItem(new UIMenuListItem("Weather", new[] { "Clear", "Rain" }));

        Tick += (sender, e) => pool.ProcessMenus();
        KeyDown += (sender, e) =>
        {
            if (e.KeyCode == Keys.F5 && !pool.IsAnyMenuOpen())
                menu.Visible = true;
        };
    }
}
```

A bigger example, with every feature and options that really work, is in [examples/MenuExample](examples/MenuExample/MenuExample.cs).

- [Getting started, and how to move a mod from NativeUI](docs/GETTING_STARTED.md)
- [API reference](docs/API_REFERENCE.md)
- [Changelog](docs/CHANGELOG.md)

## What it has

- Items: normal, checkbox, list, dynamic list, slider, coloured and separator.
- Submenus, badges, labels on the right, long descriptions and custom banners (game textures, colours or image files).
- Keyboard, gamepad and mouse. Holding a key repeats it, faster after a while.
- Hints of the keys at the bottom of the screen.
- Timer bars and big messages.
- Respects the safe zone and works with any aspect ratio, ultrawide included.

| | |
|---|---|
| ![Item types](images/2-item-types.jpg) | ![Badges](images/3-badges.jpg) |
| ![Messages and timer bars](images/4-messages.jpg) | ![Banner and width](images/5-appearance.jpg) |

The pause menu of NativeUI (`TabView`) is not included.

## Building

You need the .NET SDK 8 or newer; everything else is downloaded automatically.

```
dotnet build -c Release
tests/NativeUICompat.Tests/bin/Release/net48/NativeUICompat.Tests.exe
```

The tests run without the game. Give the program a folder and it will also save pictures of some menus there.

## License

MIT. NativeUI was created by [Guad](https://github.com/Guad/NativeUI).
