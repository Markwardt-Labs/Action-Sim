# Presentation

`WorldView` shows what a `GameClient` knows, through the views that `WorldViews` makes (`PlayerView`, the `EnemyView`s, `ProjectileView`, `ZoneView`, `OrbView`), on the stage of `ArenaView` and `Atmosphere`. `EventDirector` turns events into effects of the `EffectLayer`, sounds and camera shake, `CameraRig` follows the player, and `ModelKit` supplies every shape and material. Nothing here changes the fight.

## Two times in one picture

Each frame `WorldView` asks the client for the two snapshots around the moment the timeline shows and blends every body between them: position and facing by weight, and the state (what the body does) from the later one as soon as its action has begun. A step of more than a few meters between two snapshots is a jump that is not blended. The client's own hero is drawn from the prediction instead, between its last two ticks, with what is left of a correction added, so it is a few ticks ahead of everything around it. What goes along with a player, such as a ring of Flare or a dome, is drawn on that player's view rather than where the host last put it, or it would trail behind the predicted hero.

Frames arrive as integers. `FrameReader` reads each one into states once and keeps the newest, since a frame is shown for several pictures.

Views are made when an entity first appears in the later frame and freed when it is gone from it; a projectile bursts and an orb sparkles as it goes. A view is given the state and the tick each frame and works out its picture from them, like the animators do, so nothing has to be started or stopped.

## One style from one kit

`ModelKit` makes every mesh from a few functions (ball, limb, lathe, plate, blade, box, tube) and every surface from `Shaders/Toon.gdshader`: two flat bands of light and a tinted shade, a bright edge against the light, an optional highlight, and no ambient light of its own. Its next pass, `Outline.gdshader`, draws the back faces pushed outward by a steady width on the screen, which gives the dark line. Materials are shared by color and settings, so a puppet of forty parts costs a handful of them.

Two per-instance values let a whole body flash in a color when struck and fade by a dither pattern, which needs no sorted transparency: monsters fade in and out with it, a fallen hero fades, and one who has just returned flickers for as long as nothing can touch it.

The stage is drawn by `ArenaView` (the round plaza with its inlay, the lamps and the islands around it) and `Atmosphere` (a dusk sky from a shader, one sun with shadows from over the camera's shoulder, fog and glow). The simulation only knows the round floor, so none of it can be in anybody's way.

## Effects from pools

`EffectLayer` owns everything that flashes and fades: 1600 sparks in one multimesh whose shader draws several shapes by a per-instance number, and pools of rings, shells, pillars and six lights. A ring, shell or pillar takes a free item of its pool, or else the one with the least left to show, and sparks beyond the pool are simply not lit, so a busy fight allocates nothing.

`EventDirector` decides what an event looks and sounds like: a hit flashes and bursts in the color of its attacker's blade, more so when it is heavy, and shakes the camera of whoever dealt or took it; a guard, a deflected blow, an evasion, a reflection, a fall, a return, a form and each spell have their own. It also listens for what makes a sound without being an event: blades swung, jumps, rolls and the turns of a match by watching states change, and a monster's shot when `WorldView` first shows it. Lines for the feed on the display come from the same events.

## Camera

`CameraRig` follows the player from behind, and the mouse or the right stick turns it. The mouse counts by how far it moved on the screen rather than in the picture, which is stretched to the window, so the camera turns equally fast in a window of any size. While a target is locked on to and the player leaves the camera alone, it swings round by itself to keep the target ahead, backs off the further away the target is, tilts by the target's height and looks a little toward it. Shakes are added on top and die away, so they never move where the camera looks for long.
