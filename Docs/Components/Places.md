# Places

What one sees of a place of the story is built from the same `ScenePlan` that the simulation walks on, so picture and ground cannot disagree: a deck is drawn where one stands, a wall where one is stopped. `Backdrop` holds the places, `SceneView` shows one, `SceneBuilder` builds it on worker threads and hands it over in slices, and `StorySky` holds the sky, sun, fog and what drifts down above it.

## Where things stand in the town

`LullmerePlan` puts the town together from the parts that have rules of their own. `BrookPlan` carves the stream and works out each bridge from where its lane crosses, so that it lies on both banks; along the stream, and along the sides of the bridges, stand walls nobody sees, because a hero should not end up in it. `PierPlan` lays level walks between platforms of a few heights, puts a flight of steps where two heights meet and a rail along every edge that nothing else joins. `StairPlan` grades the land below the Stair before laying it. `ClutterPlan` holds what people have left standing outside: it says what somebody needs where, and moves a thing a few steps, or leaves it out, when the place is on a lane, before a door or taken. `TownTests` holds the whole plan to the same rules.

What washes up on a shore is not planned: `Beachcomber` strews it by how far above the water the sand lies.

## Homes

Every house of the town belongs to somebody, and its `Homestead` in `HouseBook`, found by the number beside the door, decides everything about it: floors, walls, roof, colors, what is built onto it (`Wing`), what hangs on its walls (`Trinket`) and what stands around it (`Belonging`). All of it is given as somebody sees it who stands before the front, so that a house can be turned on the map without touching its home. Nothing is left to chance but the stray of a board or a stone. Houses of other places have no home and draw their looks from a seed.

A roof is a `RoofForm`: a handful of slopes, of which the lowest counts at every place. `RoofFramer` turns a shape into slopes, the solid one stands on takes its height from them, and `Tiler` cuts the same slopes into faces and lays courses on those. Any shape whose slopes bend only outward can be added there, and body and picture agree by themselves. Only the plain gable keeps a solid and a craftsman of its own. A wing is a building again (`Building.Part`), so it gets its solids, walls and roof the way a house does.

`HomePlan` puts the belongings down: on the land, on the boards of the Planks, on a roof, or afloat. A thing on a slope is sunk in a little, and what lies flat leans with the land. `HomeTests` keeps them off lanes, steps and walks, away from doors and from where the story and the camera need room, and out of walls and each other; it also fails when two homes look alike. Things on a wall claim a part of it, and windows go wherever nothing is claimed. The four roofs a lantern is chased over stay plain gables of about the same height.

The words for each door are in `DoorWords`, and `DoorPanel` shows them to whoever stops before it.

## Rooms

A house whose door stands open has an `Interior`, written down in `InteriorBook` by what the house is for: lining, colors, windows, lamps, what hangs on the walls and what stands on the floor. `RoomPlan` makes fixtures of the furniture, so they stop a body like anything else, and `Roomwright` builds the shell and hangs up the rest. Everything is measured from a wall, as seen by whoever looks at it, and by its distance from it: what is on a shelf or a wall cannot come away from it when a room changes size.

A window is given once and appears on both sides of the wall. From inside its pane shows a painted sky and hills in the light of the hour, because the real view would often be a wall or a hedge; only the bay of the station is a real hole. Shade is painted into floor and walls around whatever stands there and brightened below the lamps, and the lamps and, by day, the windows get a light of their own. Fires flicker, curtains stir, and the hands of the wall clocks (`RegulatorView`) show the hour of the story.

`InteriorTests` fails for anything that floats, stands in something else, hangs where it cannot be seen or comes through a wall from outside, a hedge or the land included.

## Built ahead

The places a party may go to next are built while it is still where it is, and the town, which it comes back to again and again and which takes the longest, is kept. A place that is not ready when it is needed is waited for in the dark: every client tells the host when it can see (`RequestKind.See`), and the script goes on once all can, though never after more than half a minute.

## Craftsmen and squares

The builder gives each kind of thing to a craftsman (`Landscaper`, `Housewright` with `Homewright`, `Shellwright`, `Wingwright`, `Roofer`, `Tiler`, `TrinketBook` and `Glazier`, `Joiner`, `Waller`, `Gardener` with `TreeBook`, `Beachcomber`, `Roomwright` with `HangingBook`, `StreetBook` with `RoomBook`, `FurnitureBook`, `ChattelBook`, `HomeBook`, `TradeBook`, `YardBook` and `QuayBook`), which cuts it with a `Carver`. Everything that stands still is merged into squares of 40 meters with one material each, since a town of single things would cost thousands of draw calls. Small parts are kept apart from the rest of their square, throw no shadow and go out in the distance, and what repeats by the hundred (trees, shrubs, grass, reeds) is a `Crowd`, drawn as a multimesh. The color of a corner carries its tint and the light painted on it, and its second coordinates the picture that covers it and a trait: how far the wind moves it, how much it glows when the lamps are lit or always, or that it is a view out of a window. The pictures (`PatternBook`, `EmblemBook`, `LetterBook`, `SprayBook`) are painted once a run, which takes longer than any place does; `PlaceKit.Prepare` does it ahead of time.

`SprayBook` keeps four channels instead of colors: light, warmth, what it is (leaf, wood, seed head or petal) and where there is anything, so that one picture serves leaves of every tint. Three of its cells are closed all over (leaves, needles, bark). Crowns and hedges have a body painted with those (`Carver.Quilt`) under the sprays that lie on it, so a gap between two sprays shows more leaves in the shade and never a dark core.

Where land is steep and bent between its corners it gets a point more, since two flat faces would miss the ground one walks on.

## Trees near and far

A `Nursery` raises about twenty plants once a run, in neutral colors, and every tree and shrub of a place is one of them, turned, stretched and dyed. Each has up to three versions: a full model, one of a few large sheets, and a picture on a card that turns to the eye. `CrownBook` draws those pictures from the models themselves, on the worker threads, so they cannot disagree. A `Grove` sorts the plants into crowds, and the shader switches each plant by its own distance (`Span.gdshaderinc`) in complementary dots, which is why nothing pops although a crowd is as wide as its square. The engine's visibility range only leaves out crowds that are out of reach as a whole.

## The woods

`ForestPlan` closes Lullmere in with a `Forest`, which knows for every place how deep behind the edge it is. What stops a body stands along one line of equal depth, and shrubs, brambles and young spruces are planted along lines beside it, so nobody is stopped by anything unseen. Trunks stand close together behind them, and darken with their depth. Three lanes lead in, each to a fold a few steps inside. The mist at the end of the world closes around `ScenePlan.Haze`, further out than the bounds, or it would swallow the edge.

## Grass

`Sower` sows in three layers: a dense lawn around the eye, drifts of taller growth further out, and broad tufts that stand in for both in the distance, one try in each cell of a grid so that no bare patches are left. What grows depends on the place: ferns by the woods and under trees, broad blades and bellflowers where it is damp, heather high up, nothing where it is paved, trodden, wet, steep or built on. Ground and grass take their color from the same function (`Meadow.gdshaderinc`), so the one goes over into the other.

## Weather

While the sun shines, shadows of clouds pass over ground, buildings and leaves (`clouded` in `Place.gdshaderinc`), gusts run over the grass as a paler shade, and water toward the sun glitters. All three are cosmetic, off at the lowest picture quality, and gone at night and in the void, since `PlacePaints` gives the shaders how brightly the sun shines.

## One rule for where things are

The land folds, the border mist rises and the world ends in `Place.gdshaderinc`, which every shader of a place includes, so that all of them agree on where a thing is. Set pieces have shaders of their own, and `SceneView` carries them along instead. The mist takes the color of the sky behind it, which hides where the land stops.

`Parted.gdshaderinc` opens whatever stands between the camera and the hero, in fine dots that need no sorting: a tube from the eye to the hero, and everything right in front of the eye. Leaves open wider than walls, and what lies on the ground at the hero's feet stays. Places and pieces read the same two global shader values, which `Backdrop` sets every frame.

## Light of the day

`DayBook` turns the hour, mood and signs of the story into a `DayLight`, and `DayTrack` goes from one to the next over a few seconds, or at once when a scene begins. Seen from the void the town is no longer drawn at all, only the glow that the sky has for it.

## Between the worlds

`void_color` in `Welkin.gdshader` paints what lies between the worlds, wherever it is seen: through the hole in the sky, from the leaving train and out of its windows. Clouds of gas in strong colors are bent by noise and cut by dark dust, and in front of them hang curtains of light, wheels of circles and rays, spiral galaxies, other worlds in their veils, comets, and stars in every color. Outside the windows `Horizon` lets colored wisps and torn land go by and `PassingLights` small lights, the nearer the faster, since the sky itself stands still.

A place does not fade into it but is torn away: `left` in `Place.gdshaderinc` takes land and water apart in shreds with a glowing rim, the farthest first, and the sky opens by the same kind of noise. Set pieces have no part in that and go at its beginning. Once nothing of the ordinary sky is left it is no longer worked out, which pays for most of the void.

## The sky breaks

The airship rams the cracked sky three times from outside and bursts through it at the next blow. Everything about that goes by one moment, the `Reveal` of its shot, or the ship would be there before the hole is. The host sets the signs and the mood in that tick and sounds the crash. The ship is put on the stage hidden and gets its start with the first tick of the shot, not when it is put there, since the shot waits until everybody sees the town. The camera sees hardly any wider for the first second after the burst, or the ship would seem to slip back while it comes nearer. `SkyBreak` works out the rest from the seconds before and after it: how far the sky is pressed in, how wide it stands open, the flash and the quake. `DayTrack` lays what lasts only for the moment over the light of the day, from which the sky, the lamps, the leaves and the water take it. `ShardFall` lets each piece of glass come loose when the hole in the sky has grown to its place, and `CameraRig` shakes with the quake, which dies away by itself when the shot is cut short.

The hole is painted on the sky and has no place of its own, only a direction. The ship and the glass therefore start on the line from the camera to it, and only what is through that plane is drawn of the ship.
