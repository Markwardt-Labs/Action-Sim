# Places

What one sees of a place of the story is built from the same `ScenePlan` that the simulation walks on, so picture and ground cannot disagree: a deck is drawn where one stands, a wall where one is stopped. `Backdrop` holds the places, `SceneView` shows one, `SceneBuilder` builds it on worker threads and hands it over in slices, and `StorySky` holds the sky, sun, fog and what drifts down above it.

## Built ahead

The places a party may go to next are built while it is still where it is, and the town, which it comes back to again and again and which takes the longest, is kept. A place that is not ready when it is needed is waited for in the dark: every client tells the host when it can see (`RequestKind.See`), and the script goes on once all can, though never after more than half a minute.

## Craftsmen and squares

The builder gives each kind of thing to a craftsman (`Landscaper`, `Housewright` with `Roofer` and `Glazier`, `Joiner`, `Waller`, `Gardener`, `StreetBook`, `RoomBook`), which cuts it with a `Carver`. Everything that stands still is merged into squares of 40 meters with one material each, since a town of single things would cost thousands of draw calls. Small parts are kept apart from the rest of their square, throw no shadow and go out in the distance, and what repeats by the hundred (grass, reeds, leaves) is a `Crowd`, drawn as a multimesh. The color of a corner carries its tint and the light painted on it, and its second coordinates the picture that covers it and a trait: how far the wind moves it, or how much it glows when the lamps are lit. The pictures (`PatternBook`, `EmblemBook`, `SprayBook`) are painted once a run, which takes longer than any place does; `PlaceKit.Prepare` does it ahead of time.

Where land is steep and bent between its corners it gets a point more, since two flat faces would miss the ground one walks on.

## One rule for where things are

The land folds, the border mist rises and the world ends in `Place.gdshaderinc`, which every shader of a place includes, so that all of them agree on where a thing is. Set pieces have shaders of their own, and `SceneView` carries them along instead. The mist takes the color of the sky behind it, which hides where the land stops.

`Parted.gdshaderinc` opens whatever stands between the camera and the hero, in fine dots that need no sorting: a tube from the eye to the hero, and everything right in front of the eye. Leaves open wider than walls, and what lies on the ground at the hero's feet stays. Places and pieces read the same two global shader values, which `Backdrop` sets every frame.

## Light of the day

`DayBook` turns the hour, mood and signs of the story into a `DayLight`, and `DayTrack` goes from one to the next over a few seconds, or at once when a scene begins. Seen from the void the town is no longer drawn at all, only the glow that the sky has for it.
