# Animation

`ClipLibrary`, `BodyRig`, `BodyClip` and `BodyPose` turn the animation files into poses, `Puppet` is the body they move, `HeroAnimator` and `FoeAnimator` decide the pose of each moment, and `MoveArtBook` and `FoeArtBook` say how every move and attack is shown.

## One skeleton, sampled clips

Both animation files are imported onto Godot's humanoid profile, so their tracks carry the same bone names. `BodyRig` reads the 22 bones that are posed, their parents and rests once, from the first file. A clip is named `<file>/<animation>`; `ClipLibrary` samples it at 30 poses a second into a `BodyClip` the first time it is asked for, keeping the rotations of the bones and what the hips do above the ground and leaving out the path of the root, since where a body goes is up to the simulation. A clip can be asked for mirrored, which swaps the bones of both sides and reflects their rotations. A name that does not exist gives a clip that stands still and a warning, and `ShowTests` fails for any name in the art books that is missing.

Reading a pose is then arithmetic on arrays, with no `AnimationPlayer` and no state, which is what lets an animator jump to any moment.

## The puppet

A `Puppet` is one node per bone, nested as the skeleton is, on a pivot. A look (`HeroLook`, `LancerLook`, `RegentLook`) hangs rigid parts on the bones: balls, rounded limbs, lathed shapes, plates and blades from `ModelKit`. Parts are given in the coordinates of the body at rest with its arms out, and the puppet converts them to the bone they hang on, so that a look reads like a drawing. Applying a pose sets the rotation of every bone node and the place of the hips. The pivot turns the whole body about its middle for spins and flips. Cloth is a `Streamer`: a plate on a hinge that lifts with speed and sways.

The blade is mounted on the right hand along the hand's own axis, and a step of an art can lay it along the forearm instead, for thrusts.

## From state to pose

An animator is given a state (action, parameter, start tick), the tick to show, which may lie between two whole ticks, and how fast the body moves. It works out the pose of that moment from nothing else and blends from the last pose it showed whenever the action changes, so the same state always ends in the same picture and a correction from the host cannot leave an animation in a wrong place.

Standing, running, jumping, falling and gliding are chosen and mixed by pace and rise. Actions with fixed lengths (guard, roll, item, the change of form) are single stretches of clips.

## Moves: beats instead of playback speed

A `MoveArt` is a list of `ClipStep`s and `Twirl`s. A step takes over at a tick of the move and plays a stretch of a clip; its beats are pairs of a tick and a moment of the clip, between which time runs evenly. The beats are set so that the frame in which the clip's blade crosses the target falls on the ticks at which the move's hit is live, and so that a recovery can be held or hurried to fill the move's length. A step can be mirrored, and one marked upper only takes the bones from the waist up, so that a shot or a cast keeps the legs running beneath it. A twirl turns the whole body between two ticks, in full turns, for what no clip holds: the spin of a sweeping finisher, the flip of a vault.

Monsters with a humanoid body use the same clips through `FoeArt`: a stance and, for each attack, steps for its windup, strike and recovery, counted from the start of each part since their lengths are the simulation's. The other monsters (`MoteView`, `WispView`, `BulwarkView`, `DummyView`) have no skeleton: they are a `Figure` of a few shapes on joints that their view moves with sines and eases of the same ticks.

## Checked, not watched

`ShowTests` goes through the content: every move must have an art whose clips exist and whose beats rise in tick and stay inside the clip, and every attack of a humanoid monster must have its three parts. A new move without an art therefore fails the tests rather than standing still in a match.
