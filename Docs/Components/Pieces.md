# Set pieces and props

A set piece is one of the large things a place is known by: the windmill, the hulk, the train, the water tower, the clock, the inside of the car. A prop is anything in the story that is used, carried, struck or watched, from a loaf of bread to the airship.

## Who makes them

`SetPieceMaker` turns a `Fixture` into a node with its foot at the origin and its front along its own Z, or into nothing when the kind is not one of its own. What the story changes about it is an `IStagePiece`, which is told the state of the story every frame. `PropMaker` makes a `PropView` for a kind of prop and, with `MakeCarried`, the thing as it lies in both arms, with its origin where the forearms are under it.

Whoever shows a prop sets its place and its turn from the state and then has it show itself. A view keeps no time of its own: it works out its picture from the stage, the tick it got there and the tick that is shown, so that whoever joins late sees the same as everyone else. Three of them need to be known:

- The parts of the moving train take their place in the world by themselves, from `TrainRun`, so their parent has to stand at the origin. Their `Place` tells a camera where they are.
- The airship moves within its prop, whose own place is where it hovers. Its first stage may be set without a new start, as its arrival goes on from when it appeared. It is larger than itself as it breaks through the sky, far away, and has its own size by the time it is near.
- The light that is shed is drawn to the heroes who stand near, whose places `ShedView.Near` has to be given every frame.

What somebody could use is told by its shape and by a `Glimmer`: every few seconds a gleam runs up over it and a star or two flash where it leaves. Nothing floats above it.

## How they are built

The models are sculpted and painted like the bodies, by a maker for each trade: `Millwright`, `Trainwright`, `Shipwright`, `Skywright`, `Haltwright`, `Clockmaker`, `Handyman` and `Dreamer`. `Carpenter` adds what a limb cannot give: beams, moldings, panels, arches, ropes and turned solids. `Finisher` holds the hand they are all painted with: the grain of timber, courses of stone and shingles, rivets, wear and rust. `Storeroom` knows every model by its name, so that one that is needed in two places is built once, and has them built beside the game.

A model is one mesh for each part that moves and shares one picture. `Piece.gdshader` shows it and adds what changes about it: lamps that can be lit and put out, a gleam, a fade, a sway, and the coat of the train. Whatever was painted with a `Flare` takes on the color of the coat, as light or dark as the old paint was at that place, so the train keeps its seams and its shine in every color. It also parts in front of the camera like the walls of a place.

What one stands on or bumps into is drawn where the solids of the `Fixture` are. The exceptions are the half finished boat and the wreck, which are open and whose solids are plain boxes around them, and the roof of the water tower, which is steep where its solid is flat and out of reach.

## The train under way

`TrainRun` takes the train along the rails and, where they end, straight on over nothing, always level. It rounds off the joints between the straight pieces of the rails, at which the train would jerk. For a moment after the end the wheels run on nothing at all; from `SparkTime` on `WheelSparks` lets them throw sparks and leave bands of light behind. Every spark follows from the moment alone, so all players see the same, and the whole cloud hangs on the train, or the engine would cull it by where the train set out.

The trestle breaks off in plain sight (`Deck.BreaksOff`). Until the camera is on it, a bank of mist lies across it; `Clearing` opens the mist from the end of the rails outward, by the `Reveal` of `ShotId.Leaving`, and keeps it open for the shots after.

People ride on the engine by `Stage.Seat`: their place is told as seen from the engine (`FolkState.IsAboard`), and every client puts them where it shows the engine. A place in the world would be rounded for the network and tremble against the cab.
