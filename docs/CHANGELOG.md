# Changelog

## 2.0.1 (2026-12-28)

- The phone no longer reacts to the keys used in an open menu: Enter could answer a call.
- A long subtitle is shortened instead of covering the counter.

## 2.0.0 (2026-12-28)

Rewritten from scratch. Version 1 could not be used by other mods: its controller was private, items could not be selected or changed, there were no events and the menu was drawn as a subtitle.

- Same public API as NativeUI, in the `NativeUI` namespace, for ScriptHookVDotNet 3.
- Real menus with banner, badges, descriptions, submenus, mouse and gamepad.
- New: separators, width and number of rows per menu, `SelectedItem`, `InsertItem`, `CurrentMenu`.
- Tests that run without the game.

Problems of the original NativeUI that do not happen here:

- An empty menu or list does not cause errors.
- Items can be changed while the menu is open without losing the highlighted one.
- The key that opens a menu does not select its first item, and the one that closes it does not open the pause menu or the phone.
- Long texts do not cover each other.
- Every `TimerBarPool` has its own bars, and they move up instead of covering the button hints.
- The colours of `ShowColoredShard` are no longer swapped.

The classes of version 1 (`Menu`, `MenuItem`, `MenuController`...) no longer exist.

## 1.0.0 (2025-11-29)

First version.
