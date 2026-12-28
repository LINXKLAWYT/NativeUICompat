# Getting started

## A new mod

1. Create a class library for **.NET Framework 4.8**.
2. Reference `ScriptHookVDotNet3.dll` and `NativeUICompat.dll`.
3. Create a `MenuPool`, add your menus to it and call `ProcessMenus()` in `Tick`. The README has a full example.
4. Copy your DLL and `NativeUICompat.dll` to `scripts`.

Create the menus once, in the constructor of the script. You can add and remove items at any time, even while the menu is open.

## Moving a mod from NativeUI

Replace the reference to `NativeUI.dll` with `NativeUICompat.dll` and keep `using NativeUI;`. Your script also has to use ScriptHookVDotNet 3 instead of 2, which has its own changes: `UI.Notify` is now `GTA.UI.Notification.Show`, for example.

Differences to keep in mind:

| NativeUI | NativeUICompat |
|---|---|
| `NativeUI.Screen` | `NativeUI.UIScreen`, so that it does not collide with `GTA.UI.Screen` |
| `GTA.Font` | `GTA.UI.Font` |
| `UIResText`, `UIResRectangle` and `Sprite` derive from classes of SHVDN 2 | Independent classes |
| Items can be extended by overriding `Draw()` and `Position()` | Not possible; use the included items |
| `TabView` pause menu | Not included |

## Common questions

**`Sprite` is ambiguous.** GTA.UI has a class with the same name. Add `using Sprite = NativeUI.Sprite;`.

**The menu does not open.** Check that `ProcessMenus()` is called on every tick and that the menu was added to the pool.

**I use `SetKey` with a keyboard key and it does nothing.** Call `pool.ProcessKey(e.KeyCode)` in `KeyDown`.

**I do not want the mouse.** `pool.MouseControlsEnabled = false;` after adding the menus.
