# Architecture

## An original game in a familiar genre

The game takes the kind of fight that lock-on action RPGs are known for: a target to lock on to, combos that end in finishers, a guard and a dodge, magic from a command menu, forms bought with a gauge, and reaction commands that answer what an enemy does. Everything that carries it is made here: the heroes, the people and the monsters, the town and the arenas, the display, the names, the sounds and the music. Copying the characters or the look of an existing game was rejected, since those belong to their makers and mechanics do not.

## Two modes, one world

Story mode is the adventure the game is built around, and battle mode holds the battles between players and against monsters. Both run in the same `World`, with the same motor, combat, snapshots and prediction, and differ in who leads: a `StoryDirector` or a `Director`. A mode of its own for the story, or a story that runs on each machine by itself, was rejected, since every fight rule would then exist twice and friends could not be in the same scene.

## The host decides everything

One machine simulates the fight and all others show it. Peer to peer lockstep was rejected because everyone would wait for the slowest connection, and trusting each client with its own hits was rejected because it invites cheating and lets two players both win the same exchange, which matters in a game where players strike each other. The price is that a hit on something other than the player's own body is only certain after a round trip, which the presentation hides.

A hosting player joins their own host through the loopback address like everyone else. That costs the host a few milliseconds of delay and in return there is a single code path, which every test and every match exercises. The same host runs without a player as a dedicated server.

## The simulation knows nothing of the engine

`Source/Simulation/`, `Source/Story/` and `Source/Content/` are plain C# with Godot's math types and collision of their own: ground (a round floor, or a town with heights, walls, decks and water), upright bodies and balls that strike them. The host runs them on a thread of its own at 60 ticks per second, whatever the frame rate, and tests play whole matches in moments. Godot's physics was rejected because the client has to repeat many ticks of its own player within one frame, exactly as the host computed them, and the engine's physics step can neither be repeated nor run apart from the scene.

Chance (which monsters come, where they enter, what they decide) is drawn on the host alone and reaches the players as state like everything else, so nothing but the player's own motor has to give the same result on two machines.

## Prediction by the same code

The player's own hero runs through `PlayerMotor` on the client at once and again on the host. Every state is rounded to the precision of the network after every tick, so an undisturbed prediction is identical to the host's result, integer for integer, and any difference means that something really happened. Only then does the client start over from the host's state and repeat its inputs.

A motor may only know of other bodies what a client can know as well: where they were after the previous tick. Being struck cannot be predicted, and neither are blows on others: a hit shown and then taken back feels worse than one that comes a moment later.

## Others are shown in the past, and struck in the present

Everything but the own hero is drawn a little behind the newest snapshot, between two known states, since guessing ahead fails whenever someone changes direction. The host judges every blow by where it has the bodies at that tick and does not rewind them to what the attacker saw. Rewinding was rejected for this game: blows seek their target and reach generously, monsters announce their attacks, and a rival who guarded or rolled in time on their own screen should not be struck through it afterwards. The price is that at a high ping a blow against a fast rival can miss what the picture showed.

## One unreliable stream instead of two channels

State is sent as differences against the last snapshot the client confirmed, so a lost packet needs no repetition: the next one covers it. What must arrive, such as events, names and the request to start, rides along in every packet until it is confirmed. A separate reliable channel, or a library that has one, would add waiting for lost packets, which is what a fast fight cannot afford.

Protobuf carries it all. Its variable length integers make small differences one byte each, and unset fields cost nothing, so no hand-written bit packing is needed.

## Moves are data

Every attack is a record of ticks: when it can strike, how it carries the player, what may interrupt it, what follows. Combos, finishers, counters and reaction commands are links between such records, and spells, forms, monsters, their attacks and the rounds are records too. A script per move was rejected since it could not be predicted and tested in one way.

## A town made of plans

A place is a plan: where its lanes run, what stands on each plot, where a deck lies and how high. From the same plan the simulation builds what one stands on and runs into, the display builds what one sees, and the scripts find where to put people. A scene file from the editor was rejected because the host needs the ground without an engine, and a second description of the same town would sooner or later disagree with the first.

## One number says who is an enemy

Every player carries a side, made of a ring and a team, and a blow lands on another player only in the same ring and from another team. Free for all, teams, bouts beside each other, the peace of a lobby and the story, where nobody can harm a friend, are all nothing but who stands on which side. A rule per kind of battle inside the combat was rejected, since every blow, spell, shot and target would have had to know all of them.

Blows between players do two fifths of their damage and stagger for half a second at most, so that a combo meant to juggle a monster does not finish a rival in one go. What balances players against each other (that share, the weights of the weapons, the health in a bout) applies in battles alone, so the story can be tuned without it.

## Telling less of what is far away

A full lobby has 32 heroes and as many monsters, and the host sends each player a picture of them 30 times a second. Beyond eight players everyone is told of what is far from them only every third time, and not of small events beyond hearing, while the player's own state, their target and whoever they watch always arrive in full. Leaving out what is far altogether was rejected, since the lock, the scores and the board need everyone. The host still sends in proportion to the square of the players, which is why a dedicated server is advised for a full lobby.

## Bodies are built, not modeled

A hero is one surface of some tens of thousands of triangles that bends with the bones of the shared skeleton, built from what its player chose: body, face, hair or headwear, outfit and the color of every part. Monsters and weapons are sculpted with the same tools. Characters from a modeling program were rejected because nothing here should be bought or borrowed, and because a look that is code can be combined freely, recolored part by part and checked in a test. The price is that every shape has to be described in numbers, so a body is as fine as its description.

## Light is painted, not computed

The manner is that of the console games of the 2000s, whose artists painted light, shade, folds and seams into the textures. So does the code: every garment, lock and plate is painted on a flat sheet, and the shaders let the sun only lean on the result. A dark outline with flat bands of light was rejected, since it makes a cartoon of everyone, and so was light computed by the engine, which makes smooth plastic of surfaces that carry no detail of their own. The price is that a body has to be painted when it is first needed, which takes longer than a frame; that is done beside the game, and everyone who looks the same shares the result.

## Clips for the body, ticks for the blade

Bodies are moved by motion clips, but a clip does not decide when a blow lands. Each move names stretches of clips and ties ticks of its record to moments of the clip, so the blade is in the target at the tick at which the host strikes, however fast the clip was made, and spins and flips that no clip holds are laid over the whole body. Playing attack clips at their own pace was rejected because their timing would be a second truth beside the move data.

## A command menu on the attack button

Magic, items and forms are chosen from a small menu whose first row is Attack, and the attack button confirms the row the cursor is on, as the genre has it. That gives a gamepad everything without chords. Keys of their own for every spell exist as well, since a keyboard has room for them, and the cursor returns to Attack after every command so that the next press strikes.

## Sounds and music from code

All sounds are synthesized waves made at start and the music is written as notes, so that nothing has to be licensed and the download stays small. Replacing them touches only `Source/Audio/`.
