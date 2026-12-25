# Interface

`PlayerControls`, `CommandMenu` and `InputBindings` turn hands into `PlayerInput`; `Hud` and its panels draw the display over a match; `MenuScreen`, `LookPicker`, `PauseMenu`, `ControlsList` and `SettingsStore` are the menus; `UiKit` holds the fonts, colors and drawing habits they share.

## From buttons to input

The simulation asks for one `PlayerInput` per tick, while buttons arrive with frames. `PlayerControls` therefore latches every press until the next sample takes it, so a tap between two ticks is not lost, and reads held buttons, the stick and the camera's direction at the moment of the sample. The direction pushed is turned by the camera's yaw into a direction in the world, which is all the host needs to know of the camera.

Actions are registered in code by `InputBindings.Install`, not in the project file, and the same class gives the lines of the controls page, so the bindings and the table shown to the player come from one place.

## The command menu and the attack button

`CommandMenu` is plain state: a page, a cursor and rows built from the player's newest state, each with what it costs and whether it can be given right now. Its `IsAllowed` repeats the motor's conditions instead of calling into it, since the menu has only a state and no world; `MenuTests` holds the two together by ordering every spell from a real world at several levels of magic, so a row that looks available is one the host will obey.

The attack button means Attack only while the cursor rests on the first row of the first page. Anywhere else it confirms the row: a page opens, or a command is queued for the next sample and the cursor returns to Attack. The press that confirmed is kept from also counting as an attack until the button is let go. Keys of their own give the same commands without the menu. A command travels as one number in the input of one tick, and the motor remembers it like a button pressed early.

## Locking on

The lock is a choice of the client: the entity's id travels in every input and the motor prefers it to its own pick. The lock button takes the target nearest to the middle of the picture, with nearness and being a monster rather than a rival counting a little, and lets go when pressed again; the switch button takes the next one to the right. The lock lets go by itself when the target is gone or far out of reach.

## The display

Every `HudPanel` covers the screen, ignores the mouse and redraws itself each frame from a shared `HudContext` (the world as shown, the menu, the camera, the controls, the client), so a panel keeps nothing but what it animates itself. Shapes are slanted slabs and bars drawn by `UiKit`, placed from the panel's own size so that they follow the window. A slab is drawn as a quad of its own rather than as a polygon: the engine cuts a polygon into triangles first and refuses one whose area is lost in the rounding of its coordinates, which is what the last sliver of a bar comes to.

What is drawn over the world is projected through the camera each frame and left out when it lies behind it or beside the picture: a golden mark on the locked target, a faint white one on the target the motor picked by itself, and the health of rivals above their heads. The banner reads the round and the phase from the match state of every snapshot and times its announcements from the moment it sees the phase change, so it needs no event and a player who joins in the middle is told the round at once. The feed is given its lines by `EventDirector` as events arrive.

## Menus

`MenuScreen` is the title screen with a page each for hosting, joining, the hero, the controls and the settings; the hero stands beside it on the plaza.

The hero's page is a column of `LookPicker`s, one for every choice of the look: a line of names to step through, or a row of colors to pick from, changed with left and right while the line has the focus or by a click. Under the hair and under the outfit stands a line for the color of each of their parts, so the page is rebuilt when either changes, and keeps the focus where it was. A choice goes into the settings at once, and the hero beside the page wears it as soon as it is built, a moment later, seen from close by, and from closer still while a line about its head has the focus. The page holds no look of its own: `Wardrobe` says what there is and what a choice does. The list of matches on the join page is a `LanBrowser`, asked of `IMatchmaker`, that only runs while that page is open. `PauseMenu` lies over a match without stopping it, since the match is everyone's; while it is open the controls give the host an empty input, so the hero stands still but can still be struck.

`SettingsStore` keeps name, look, port, last address, volumes, camera speed and tilt, and fullscreen in `user://settings.cfg`. The title screen changes them in memory as the player types or drags, and writes them when a slider is let go, a switch is flipped, a match is hosted or joined and when the screen closes. A volume is applied to its bus while the slider moves.
