# Interface

`PlayerControls`, `CommandMenu` and `InputBindings` turn hands into `PlayerInput`; `Hud` and its panels draw the display over a match, `LobbyScreen` is the page of its rules, `StoryHud` those over the story, and `HeroMenu` holds the pages of the hero; `MenuScreen`, `LookPicker`, `PauseMenu`, `ControlsList` and `SettingsStore` are the menus; `UiKit` holds the fonts, colors and drawing habits they share.

## From buttons to input

The simulation asks for one `PlayerInput` per tick, while buttons arrive with frames. `PlayerControls` therefore latches every press until the next sample takes it, so a tap between two ticks is not lost, and reads held buttons, the stick and the camera's direction at the moment of the sample. The direction pushed is turned by the camera's yaw into a direction in the world, which is all the host needs to know of the camera.

Shift and X are one action for two things (`Dash`) and are sent as guard and sprint together, from which the motor picks; the right mouse button is guard alone and outranks them. A press on the left stick is sprint alone and lasts until the stick is let go, since a stick is hard to keep pressed while it is pushed.

Actions are registered in code by `InputBindings.Install`, not in the project file, and the same class names keys and buttons for hints and for the controls table, so the bindings and what the player is told come from one place.

The player can rebind the actions listed in `Rebindables`. Only what was changed is kept, as the text `Overrides`, so a new default still reaches everyone who left that action alone. An input belongs to one rebindable action at a time: giving it to another takes it away, and hands over the old one if nothing is left. An action that is on nothing has nothing to hand over and is refused the only key of another, so nothing ends up unreachable by accident. Sticks, and what menus and the game itself need (Escape, Back, Enter, Start, F3), are fixed. Keys are bound by their place on the keyboard and named by what the player's layout prints there. The engine moves the cursor of its menus with a gamepad but binds no button to choose or go back, so `Install` adds A and B to its own actions.

## The command menu and the attack button

`CommandMenu` is plain state: a page, a cursor and rows built from the player's newest state, each with what it costs and whether it can be given right now. Its `IsAllowed` repeats the motor's conditions instead of calling into it, since the menu has only a state and no world; `MenuTests` holds the two together by ordering every spell from a real world at several levels of magic, so a row that looks available is one the host will obey.

The attack button means Attack only while the cursor rests on the first row of the first page. Anywhere else it confirms the row: a page opens, or a command is queued for the next sample and the cursor returns to Attack. The press that confirmed is kept from also counting as an attack until the button is let go. Keys of their own give the same commands without the menu. A command travels as one number in the input of one tick, and the motor remembers it like a button pressed early.

## Locking on

The lock is a choice of the client: the entity's id travels in every input and the motor prefers it to its own pick. The lock button takes the target nearest to the middle of the picture, with nearness and being a monster rather than a rival counting a little, and lets go when pressed again; the switch button takes the next one to the right. The lock lets go by itself when the target is gone or far out of reach, and it takes only those whom the hero can harm.

Whoever watches has no hero to steer: `Spectator` picks a fighter to follow, attack and guard go to the next and the one before, and the choice travels as the target of the input, by which the host knows what the watcher is near to.

## The display

Every `HudPanel` covers the screen, ignores the mouse and redraws itself each frame from a shared `HudContext` (the world as shown, the menu, the camera, the controls, the client), so a panel keeps nothing but what it animates itself. Shapes are slanted slabs and bars drawn by `UiKit`, placed from the panel's own size so that they follow the window. A slab is drawn as a quad of its own rather than as a polygon: the engine cuts a polygon into triangles first and refuses one whose area is lost in the rounding of its coordinates, which is what the last sliver of a bar comes to.

The guard stands right above the health (`GaugePanel`) only while it is raised or worn. It cracks as it wears down, pulses when little is left, falls apart when it breaks, and then shows the mark from which it can be raised again. In the story it appears even before there is a use for the other gauges.

What is drawn over the world is projected through the camera each frame and left out when it lies behind it or beside the picture: a golden mark on the locked target, a faint white one on the target the motor picked by itself, and the names of other players above their heads, with the health of rivals and what is left of a worn guard below them, in full for those near and fading with distance, so that a crowd stays readable. Whatever is written over the world stands on a dark plate or band of its own (`UiKitExtensions`), since a sky, a lamp or a flash may be behind it. The banner reads the round and the phase from the match state of every snapshot and times its announcements from the moment it sees the phase change, so it needs no event and a player who joins in the middle is told the round at once. The feed is given its lines by `EventDirector` as events arrive.

## Battles

`BattleWords` holds what a kind of battle, its rules and its moments are called. With teams or a bout on, `WorldView.ColorOf` gives everyone the color of their side (`TeamPalette`), the same on the ring under their feet, their name and every score. `ScorePanel` lists no more than fit: the first few and the player's own line, or the teams. `DuelPanel` shows both sides of the bout one is in or looks at, `WatchPanel` says whom one watches and what is being waited for, and `BoardPanel`, behind the same button as the hero's pages, lists everybody, or the bracket of a tournament.

`LobbyScreen` lies over the lobby with the rules on one side and the hero's own weapon, skill and team on the other. Like the pages of the story it changes nothing by itself: it asks the host and shows what the next snapshot says. Its lines are `LookPicker`s, locked for everyone but the leader where they set a rule.

## Over the story

The panels of `StoryHud` read the same context and `StoryState`. They show one thing each: the task and the way to it, what can be done with what the hero stands before, what there is to see at a door (`DoorPanel`, as long as the town is whole), a talk, a call in passing, a lesson, a thing just found, the friends. The gauges, the command menu and the scores stay away as long as the story has no use for them, so that the first morning is a town and not a dashboard.

Over the tools to choose from after the breach `ToolPanel` hangs a card each, with bars that compare them with one another rather than with anything else, as a number would tell nothing to somebody who has not fought yet. The cards share one height and push each other aside, a line leads from each to its tool, and the one in reach unfolds and offers itself, in place of the marker and the prompt.

Whatever anybody says floats beside their head (`Interface/Bubbles/`): a bubble with their name and color in a talk (`DialogPanel`), a small one for a call in passing (`BarkPanel`), a jagged one for a shout. What nobody says, the narration of a talk and what there is to see at a door, is a cloud over the hero who thinks it, and answers hang beside the hero, the chosen one by a tail. `BubbleSight` finds the heads in the picture and `BubbleSeat` a place that covers no face, keeps to it while the picture moves and gives it up where the picture cuts. A bubble of somebody out of the picture stands at the edge they are beyond.

A lesson (`HintPanel`) names the buttons of whatever the player last used, keyboard or gamepad (`InputBindings.Name`), and goes away by itself. `VeilPanel` holds the dark between two scenes, and keeps it for as long as the next one is still being built, so nobody sees a town grow. While a talk waits for the player, the attack button belongs to the talk (`PlayerControls`), and the press that ended it does not strike. In a drama only the bubbles and the bars above and below the picture are left of the display, and holding the button, rather than pressing it, asks the host to skip. The host is told so with the guard button, which `PlayerControls` therefore leaves out of everything else while a drama is played.

## The pages of the hero

`HeroMenu` is the frame: the tabs, how the hero is, the hints at the foot, and the world behind it, blurred and sunk into dusk by a shader. Each tab is a `HeroPage`, handed a `HeroStanding` (hero, story, party, whether anything is after them) every frame, since the story does not stop for a menu. The display over the world is hidden meanwhile, and a talk or a shot closes the pages. A new page is a class and a line in `HeroMenu`.

The pages change nothing by themselves: they ask the host with a `RequestKind`, or order food as the command menu does, and show what the next snapshot says. What the host would refuse is dimmed, and says why. The host keeps charms in the order they were put on, so `GearPage` remembers which of the two places each was put in.

They tell no more than the hero knows. Before the breach there are no numbers and no tools to swap, echo energy has no name before the first of it is won, a stretch of the story is only told of once it is over, and an empty compartment in the bag does not say what belongs there.

`Tile`s are buttons drawn by hand, so focus, mouse and gamepad are the engine's. `Flourish` has the ornaments they and the pages share. `HeroStage` shows heroes as `PlayerView`s in a small world of its own, always at ease and as they are dressed at the moment. `HeroMeasures` works out what tool and charms come to from the same content the fight reads, so a change there shows here.

The icons are painted in code by `IconBook`, one method each, out of a few shapes with light and shade on them (`IconPainter`), on the worker threads while the screen is built; until one is ready its place stays empty. A new icon is a value of `IconId` and its method. `KeyedText` is any text that names buttons in braces, here and in the lessons.

## Menus

`MenuScreen` is the title screen. The `ModeSelector` beneath the name picks a way to play, and everything else follows from it: `ModeBook` says for each `GameMode` which music, ambience and choices belong to it, and a `TitleScene` shows its place. `HarborTitle` is the real town on the evening of the fair, seen from the water while the hour sways between dusk and night, and `CourtTitle` the largest arena at dusk, empty but for the weapons left in its floor. Another way to play is a value of `GameMode`, an entry in `ModeBook` and a scene. The one chosen last is kept in the settings and opens first.

The scenes belong to the `TitleStage`, which outlives the screens, so each is built once and a switch, or the way back from a match, shows it at once; one that is not shown rests and costs a frame nothing. The camera stands where it looks at its scene. Only when the game has just begun, on the story's scene, does it start in the sky and come down, and it looks up into the live sky for as long as a place is not built, so nothing fades in.

`Main` shows the `LoadingScreen` before the first title screen, because building while the title screen is up would make it stutter: a scene built while its models are still being painted waits for them on the main thread for seconds. So it first has everything painted that was ordered (all a match needs as well as the sounds), only then has the scenes built, then draws each behind its cover from where the camera will pass, so the graphics card has met everything, and clears away the garbage. It goes on after a minute whatever is missing. A match entered from the command line skips it until the title screen is first wanted.

The lists of matches and of stories are a `LanBrowser`, asked of `IMatchmaker`, that only runs while such a page is open. `PauseMenu` lies over a match or the story without stopping it, since either is everyone's; while it is open the controls give the host an empty input, so the hero stands still but can still be struck, and the button that closed it is not taken for a jump or a dodge. In dev mode the menu of a story the player hosts also skips to a part of it, which `GameScreen` hands to its own host with `ServerRunner.Change`.

`FittingScreen` is where a hero is made. `GameScreen` lays it over the game while `StoryState` says that the party gathers or that the own player is still designing, hides the world and the display meanwhile, and shows the party in a `FittingRoom` with a camera of its own: the own hero from close by, from closer still while a line about its head has the focus, and everybody once it is locked in. The page is a column of `LookPicker`s: a line of names to step through, or a row of colors to pick from, changed with left and right while the line has the focus or by a click. Under the hair and under the outfit stands a line for the color of each of their parts, so the page is rebuilt when either or the body changes, and keeps the focus where it was. What may be picked is up to `Outfitter`. The host is told of a look once the player has rested on it for a moment, and always before it is told that they are ready. Once the player has locked in, the town is built ahead of time.

`SettingsPanel` holds the pages of the settings and is the same node in `MenuScreen` and `PauseMenu`. It changes `ISettingsStore` in memory and tells whoever has to act at once (`SoundStage`, `IGraphics`, `InputBindings`); what is read each frame anyway, such as by `CameraRig`, needs no telling. It writes the settings when a slider is let go, a choice is made and when it is left. A key waited for is taken in `_Input` and marked as handled, or the same press would move the cursor or close the menu.

`SettingsStore` keeps them in `user://settings.cfg`, with the name, port, last address, and the look for journeys that have none of their own. `FactorySettings` alone says what they are before the player changes them, for a first start and for restoring a page.
