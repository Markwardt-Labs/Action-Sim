# Presentation

`WorldView` shows what a `GameClient` knows, through the views that `WorldViews` makes (`PlayerView`, the `EnemyView`s, `ProjectileView`, `ZoneView`, `OrbView`), on the stage of `ArenaView` and `Atmosphere`. `EventDirector` turns events into effects of the `EffectLayer`, sounds and camera shake, `CameraRig` follows the player, and `ModelKit` supplies every shape and material. Nothing here changes the fight.

## Two times in one picture

Each frame `WorldView` asks the client for the two snapshots around the moment the timeline shows and blends every body between them: position and facing by weight, and the state (what the body does) from the later one as soon as its action has begun. A step of more than a few meters between two snapshots is a jump that is not blended. The client's own hero is drawn from the prediction instead, between its last two ticks, with what is left of a correction added, so it is a few ticks ahead of everything around it. What goes along with a player, such as a ring of Flare or a dome, is drawn on that player's view rather than where the host last put it, or it would trail behind the predicted hero.

Frames arrive as integers. `FrameReader` reads each one into states once and keeps the newest, since a frame is shown for several pictures.

Views are made when an entity first appears in the later frame and freed when it is gone from it; a projectile bursts and an orb sparkles as it goes. A view is given the state and the tick each frame and works out its picture from them, like the animators do, so nothing has to be started or stopped.

## One painted world

Everything one sees is painted by the same two rules: shade deepens a color instead of graying it, and the light of the world only leans on light and shade that are painted already. There are no outlines, no ambient light and no tone mapping, which would wash the colors out, and `Painted.gdshaderinc` holds what the shaders share.

`ModelKit` supplies the shapes and materials. Monsters and weapons are `PaintedModel`s, sculpted and painted in code with the tools the heroes are made with. `Toymaker` makes the monsters that are no humans as rigid parts, each laid out around the joint it hangs on, so that a `Figure` can move them one by one; `LancerLook` and `RegentLook` are suits of armor cut to measure on a body that bends; and `Bladesmith` makes the weapons. Scenery takes one color a piece instead: `ModelKit` turns it from outlines (lathe, ring, boulder), and `Coat.gdshader` paints it from its shape alone, worn at the edges, dark in the hollows, lighter from above, in courses of blocks where it is masonry. The floor is drawn by `Floor.gdshader` from rings and spokes. All shapes but the tube are closed, so none can be looked into from any side, and parts run into each other but never share a plane, where they would flicker as if they had holes.

A model is built once and shared, on worker threads when it is asked for ahead of time: `WorldViews.Prepare` has all of them made as soon as the game starts, so that none holds a match up when it is first seen. What somebody already waits for goes before what is only made ahead of time.

Two per-instance values let a whole body flash and fade. The flash, in a color of its own for a blow taken, a warning and a form, bleaches the picture toward that color instead of laying light over it, which would hide what is painted all through a busy fight. The fade is a dither pattern, which needs no sorted transparency: monsters come and go with it, a fallen hero fades, and one who has just returned flickers for as long as nothing can touch it.

The stage is set by `ArenaView`, which builds the arena the match names (`ArenaPalette` gives each its stone and inlay, with lamps and islands around it), and `Atmosphere` (a dusk sky from a shader, one sun with shadows from over the camera's shoulder, fog, glow, and motes and blossoms drifting by). The simulation only knows the round floor, so none of it can be in anybody's way. A `CourtFence` of light rises around each court while a bout is fought on it.

## Picture quality

`Graphics` turns the `GraphicsLevels` of the settings into engine and shader values. What belongs to the viewport or the engine it sets itself; a sky or a sun is dressed by whoever owns it (`Atmosphere`, `StorySky`), and distances of scenery are set by `SceneView` and by the global shader value `scenery_reach`. `Revision` goes up with each change, and each owner compares it every frame, so a new level shows in a running match without rebuilding anything. Scripted pictures hold one level, or they would differ with the settings of whoever takes them.

The finer levels keep to the two rules of the painted world. There is no ambient light for contact shading to take away, so it is taken from the light itself. Cloud shadows and gusts change the painted light value, so what they darken deepens in color instead of graying.

## Effects from pools

`EffectLayer` owns everything that flashes and fades: 1600 sparks in one multimesh whose shader draws several shapes by a per-instance number, and pools of rings, shells, pillars and six lights. A ring, shell or pillar takes a free item of its pool, or else the one with the least left to show, and sparks beyond the pool are simply not lit, so a busy fight allocates nothing. Effects add their light to what is behind them, and light on light turns white, above all before the bright sky. Their shaders therefore also cover a part of what is behind them, which lets a cloud of sparks keep its color, and a light or the flash of a blow takes the place of one that still shines close by, so that a blow that strikes three does not burn the spot white.

`EventDirector` decides what an event looks and sounds like: a hit flashes and bursts in the color of its attacker's blade, more so when it is heavy, and shakes the camera of whoever dealt or took it; a fresh guard, which rings, one that only takes the blow, which knocks, one that breaks, a deflected blow, an evasion, a reflection, a fall, a return, a form and each spell have their own. It also listens for what makes a sound without being an event: jumps, rolls and the turns of a match by watching states change, a blade as each of its cuts comes by rather than when the move begins, and a monster's shot when `WorldView` first shows it. Lines for the feed on the display come from the same events.

## Camera

`CameraRig` follows the player from behind, and the mouse or the right stick turns it. The mouse counts by how far it moved on the screen rather than in the picture, which is stretched to the window, so the camera turns equally fast in a window of any size. While a target is locked on to and the player leaves the camera alone, it swings round by itself to keep the target ahead, backs off the further away the target is, tilts by the target's height and looks a little toward it. Outside of a fight it stands closer, looks past the hero's right shoulder and widens its view a little during a sprint; in a fight, with a target locked on to or on a punt it takes a second to stand back behind the hero, where more of what is around can be seen. Shakes are added on top and die away, so they never move where the camera looks for long.

In the story it has walls to deal with. The look past the shoulder gives way before a wall on that side. It comes in when something is in the way, but never so near that the hero hides everything else: from there on it looks through what is in the way, which parts in front of it. In a room (`ScenePlan.Room`) it looks past no shoulder, stays between the walls and glides aside along the longer way instead of backing into one, and the hero is steered by where it truly looks.

At a talk it sits down beside the two who speak, on the first of a list of seats from which it has a free sight of both heads, and before the face of whoever looks away from the hero. A course of its own (`ShotCourse`) overrides everything, and may be measured from a thing that moves, such as the engine. In a drama `DramaCamera` frames the take that is on from where the heads of those are whom it shows, and always moves a little; between takes it cuts. The own hero is then shown from snapshots like everybody else, since the host moves it, weapons are out of the hands unless the drama says otherwise, and whoever only passes by is left out of the picture around the stage. A quake (`CameraRig.Quake`) shakes the picture there too, as much as the player's setting for camera shake allows.
