# API reference

Everything is in the `NativeUI` namespace. The DLL comes with an XML file that shows these descriptions in the editor.

## MenuPool

| Member | Use |
|---|---|
| `Add(menu)`, `Remove(menu)`, `ToList()` | Menus of the pool |
| `AddSubMenu(menu, text, description, offset)` | Adds an item and returns the menu that it opens. The last two are optional |
| `ProcessMenus()` | Reads the controls and draws. Once per tick |
| `ProcessKey(key)` | For keys added with `SetKey(..., Keys)` |
| `CurrentMenu`, `IsAnyMenuOpen()`, `CloseAllMenus()`, `RefreshIndex()` | State |
| `MouseControlsEnabled`, `ControlDisablingEnabled`, `WidthOffset`, `SetBannerType(...)`, `SetKey(...)`... | Same as in `UIMenu`, for every menu already added |

## UIMenu

| Member | Use |
|---|---|
| `UIMenu(title, subtitle, offset, ...)` | The banner can be a game texture or an image file |
| `Visible` | Open or close |
| `AddItem`, `InsertItem`, `RemoveItemAt`, `Remove(condition)`, `Clear`, `MenuItems` | Items |
| `CurrentSelection`, `SelectedItem` | Highlighted item |
| `Title`, `Subtitle`, `CounterPretext` | Texts of the header |
| `SetBannerType(sprite / rectangle / path)`, `SetMenuWidthOffset(pixels)`, `Offset` | Appearance |
| `MaxItemsOnScreen` | 10 by default |
| `MouseControlsEnabled`, `MouseEdgeEnabled`, `ControlDisablingEnabled`, `ScaleWithSafezone`, `ResetIndexOnOpen` | Behaviour |
| `SetKey`, `ResetKey` | Change the controls |
| `BindMenuToItem`, `ReleaseMenuFromItem`, `ParentMenu`, `Children` | Submenus |
| `AddInstructionalButton`, `RemoveInstructionalButton`, `DisableInstructionalButtons` | Hints at the bottom |
| `UIMenu.SelectButtonText`, `UIMenu.BackButtonText` | Texts of the two basic hints. By default they use the language of the game |

Events: `OnItemSelect`, `OnCheckboxChange`, `OnListChange`, `OnSliderChange`, `OnIndexChange`, `OnMenuOpen`, `OnMenuClose` (the player closed it or went back) and `OnMenuChange` (entered or left a submenu).

## Items

All of them have `Text`, `Description`, `Enabled`, `SetLeftBadge`, `SetRightBadge`, `SetRightLabel`, `Tag` and the `Activated` event.

| Class | Its own members |
|---|---|
| `UIMenuItem` | |
| `UIMenuCheckboxItem` | `Checked`, `CheckboxEvent` |
| `UIMenuListItem` | `Items`, `Index`, `SelectedValue`, `OnListChanged` |
| `UIMenuDynamicListItem` | `CurrentListItem`, `Callback`, which returns the next text |
| `UIMenuSliderItem` | `Value`, `Maximum`, `Multiplier`, `Divider`, `BarColor`, `OnSliderChanged` |
| `UIMenuColoredItem` | `MainColor`, `HighlightColor`, `TextColor`, `HighlightedTextColor` |
| `UIMenuSeparatorItem` | An optional title. The highlight jumps over it |

## Other elements

- `TimerBarPool` with `TextTimerBar` and `BarTimerBar`: call `Draw()` every frame.
- `BigMessageThread.MessageInstance`: `ShowSimpleShard`, `ShowMissionPassedMessage`, `ShowColoredShard`...
- `Sprite`, `UIResText`, `UIResRectangle`: drawing in pixels of a 1080-high screen.
- `UIScreen`: resolution, safe zone and text measurements.
