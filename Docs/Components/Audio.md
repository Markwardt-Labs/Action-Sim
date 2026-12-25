# Audio

`SoundBank` makes every sound and `TuneBook` both pieces of music as waves at run time; `SoundStage` plays them. No audio file is loaded.

## Sounds as functions

A sound is a function of time built from a few parts (a sine tone whose pitch may slide, noise, an exponential fade, a hump that swells and dies) and a single low pass setting. `SoundBank` evaluates each one once into 16-bit samples when the game starts, with a few milliseconds of fade at the end so that none clicks, and presses peaks beyond the limit down softly instead of cutting them off, which would rasp. A new sound is one more line in that table and a member of `SoundKind`.

## Music as notes

A piece is written as chords, a bass and a tune in note numbers and beats. `TuneBook` renders every note as a voice with its own attack, decay and overtones into one buffer, the battle piece with drums made from noise and a falling tone, and wraps what rings past the end around to the start, so the loop has no seam. Rendering takes a moment, so a piece is made when it is first asked for and kept.

There are two: a calm one for the title screen, the lobby and the results, and a fast one for the rounds. `GameScreen` chooses by the phase of the match.

## Playing

`SoundStage` is a node that outlives the screens. It keeps a pool of positional players for sounds in the world and a few plain ones for sounds of the interface, and takes them in turn, so when all are busy the sound that started longest ago gives way. Each sound in the world is played at a slightly random pitch, so that a string of hits does not sound like a machine. Two music players take turns, one fading in while the other fades out. Sounds and music go through buses of their own, whose loudness follows the settings while a slider moves.

The engine lets go of a sound that was stopped only once its mixer has come around to it, and reports one it still holds at shutdown as a leak. `Main.Leave` therefore hushes the stage (every player stopped, every stream let go of) and quits a moment later, and the window's close button takes the same way. A hushed stage starts nothing new, since a match goes on during that moment and would otherwise fill it with sounds again.
