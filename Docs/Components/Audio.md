# Audio

`SoundBank` makes every sound, `TuneBook` the music and `AmbienceBook` what can be heard all the time in a place, all as waves at run time; `SoundStage` plays them. No audio file is loaded.

## Sounds as functions

A sound is a function of time built from a few parts (a sine tone whose pitch may slide, noise, an exponential fade, a hump that swells and dies) and a single low pass setting. `SoundBank` evaluates each one once into 16-bit samples when the game starts, with a few milliseconds of fade at the end so that none clicks, and presses peaks beyond the limit down softly instead of cutting them off, which would rasp. A new sound is one more line in that table and a member of `SoundKind`.

## Music as notes

A piece is a `Score`: notes in beats, each for an `Instrument`. `ArenaBand` writes the pieces of battle mode (its title screen has the tune of the fight, at a slower pace), `Composer` those of the story, and the `Orchestra` plays them, every note as a voice of its instrument: one that is struck and rings (`Struck`), one that is held (`Held`) or a drum (`DrumKit`), with a seat in the room and a share of its echo. What rings past the end is wrapped around to the start, so a loop has no seam.

Nearly all of the story's music is the phrase of the music box, kept in the `Songbook` and turned over: a waltz for the town, slowed down and full of gaps where the town is broken, in the minor for a fight, and whole again only as the train leaves. A new piece starts from there too, or the box would lose what makes it matter.

A place has an ambience instead of silence, a loop like the music, written as wind, water, bells and wheels.

Rendering a loop takes a while, so it is made on the workers when it is first asked for and kept. `SoundStage.Prepare` has the next pieces made ahead, and one that is not ready begins a moment later instead of holding the game up. `GameScreen` takes the piece from the phase of the match or from the state of the story, and `MenuScreen` from the mode in `ModeBook`.

## Playing

`SoundStage` is a node that outlives the screens. It keeps a pool of positional players for sounds in the world and a few plain ones for sounds of the interface, and takes them in turn, so when all are busy the sound that started longest ago gives way. Each sound in the world is played at a slightly random pitch, so that a string of hits does not sound like a machine. Music and ambience each have two decks that take turns, one fading in while the other fades out. Music, sounds, surroundings, menus and voices each go through a bus of their own, picked from the kind of a sound, whose loudness follows the settings while a slider moves. While another window is in front the whole output is muted, if the player wants that.

The engine lets go of a sound that was stopped only once its mixer has come around to it, and reports one it still holds at shutdown as a leak. `Main.Leave` therefore hushes the stage (every player stopped, every stream let go of) and quits a moment later, and the window's close button takes the same way. A hushed stage starts nothing new, since a match goes on during that moment and would otherwise fill it with sounds again.
