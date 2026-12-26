# Animation

`ClipLibrary`, `BodyRig`, `BodyClip` and `BodyPose` turn the animation files into poses, `Puppet` is the body they move, `HeroAnimator` and `FoeAnimator` decide the pose of each moment, `PoseBender` bends single limbs of it, and `MoveArtBook` and `FoeArtBook` say how every move and attack is shown.

## One skeleton, sampled clips

Both animation files are imported onto Godot's humanoid profile, so their tracks carry the same bone names. `BodyRig` reads the 22 bones that are posed, their parents and rests once, from the first file. A clip is named `<file>/<animation>`; `ClipLibrary` samples it at 30 poses a second into a `BodyClip` the first time it is asked for, keeping the rotations of the bones and what the hips do above the ground and leaving out the path of the root, since where a body goes is up to the simulation. The import straightens the skeleton at rest, so the rest is not the pose the animations were made around; each file brings that pose along as a clip of its own. A clip is therefore kept as what it turns each bone away from that pose, applied to the rest, and a body built around the skeleton at rest stands the way it was built whenever an animation is at ease. A clip can be asked for mirrored, which swaps the bones of both sides and reflects their rotations. A name that does not exist gives a clip that stands still and a warning, and `ShowTests` fails for any name in the art books that is missing.

Reading a pose is then arithmetic on arrays, with no `AnimationPlayer` and no state, which is what lets an animator jump to any moment.

## The puppet

A `Puppet` is one node per bone, nested as the skeleton is, on a pivot. A look (`HeroLook`, `LancerLook`, `RegentLook`) has it wear a single surface that bends with all the bones, for which the puppet keeps a `Skeleton3D` beside its nodes and poses both alike; the nodes stay, since weapons and effects hang on them. Everything is given in the coordinates of the body at rest with its arms out, so that a look reads like a drawing. Applying a pose sets the rotation of every bone and the place of the hips, and the pivot turns the whole body about its middle for spins and flips.

A surface brings the places of its own joints, since the shoulders, the hips and the head of a body sit where its build puts them. One that stands on thick soles has its hips higher than the animations do, by as much in every pose. Where the hips are wide for the shoulders, arms that hang down are held a little away from the body, or the hands would sink into the thighs; an arm that is lifted keeps to the animation, since what it holds is aimed.

It also brings its tails: chains of extra bones for hair and cloth that hang loose. Each frame a tail is pulled toward the way it hangs at rest and toward the ground, keeps part of the swing it had, and is held to its length and to a widest angle, so it trails behind a body that runs and cannot fly off when a frame takes long. A body that is put somewhere else has its tails hang still at once and leaves no streak across the gap.

The blade is mounted on the right hand along the hand's own axis, and a step of an art can lay it along the forearm instead, for thrusts. While it cuts it leaves a streak (`BladeTrail`), one for each cut, from the hand whose step the cut belongs to.

## From state to pose

An animator is given a state (action, parameter, start tick), the tick to show, which may lie between two whole ticks, and how fast the body moves. It works out the pose of that moment from nothing else and blends from the last pose it showed, the turn of the whole body included, whenever the action changes, so the same state always ends in the same picture and a correction from the host cannot leave an animation in a wrong place.

Standing, running, jumping, falling and gliding are chosen and mixed by pace and rise, and for a few ticks after leaving or meeting the ground a body is some of both, or it would snap into its leap and out of it. Actions with fixed lengths (guard, roll, item, the change of form) are single stretches of clips.

## What the clips do not know

The animations were made on the ground and with an empty hand, and both have to be made up for.

**The weapon.** The arms of a runner swing up to the face, which is no place for a blade. An `ArmPose` says where the upper arm, the forearm and the blade point, seen from the chest, and `PoseBender` bends the arm there, spreading the turn of the wrist over all of it. The hero is held so while running, in the air, rolling, struck by a blow, which throws the arms wide, and once it stands at ease with the blade lowered. A runner carries the blade low at its side with the point ahead, and the arm swings between two poses in time with the legs. A leap keeps the point ahead as well, further out to the side, or the blade would whip around with every jump; only a glide, which lies flat in the air, trails it behind. While the left hand casts or lifts a flask the right one keeps its stance, because the clips would lead it past the face. In Ember the hand that does not strike is always held so, since no clip knows of a second blade: it has a stance of its own, casts by pointing its blade ahead, and raises it where the clip would lift a flask. How much the arm turns with the chest is part of the pose: half of it is calm on a runner, all of it stays clear of a body that rolls. Whoever is felled drops with limp arms, and as long as a hero lies on the ground or gets up they are laid down beside it with the blade flat. Monsters carry their weapon in a pose of their own while they walk, have it thrown wide and then let it hang while they are staggered, and lie as heroes do. The Lancer draws its lance back as a warning, with the point on whoever it faces, and levels it as it charges.

**The air.** The clips of the sword plant both feet, and a hero that swings so in mid-air seems to stand on something. Of a move done in the air only the upper body is therefore taken from the clip, and a `Flight` says what the legs and the lean of the body do, as beats between which every angle runs in a smooth line: knees drawn up to gather, a leg thrown back with the cut, a tuck for a flip. Spells, items and whatever else has no flight of its own hover with one knee raised. A hero whose blow is guarded up there is thrown back with a flight as well, and one that is felled tumbles until it meets the ground.

## Moves: beats instead of playback speed

A `MoveArt` is a list of `ClipStep`s and `Twirl`s. A step takes over at a tick of the move and plays a stretch of a clip; its beats are pairs of a tick and a moment of the clip, between which time runs evenly. The beats are set so that the frame in which the clip's blade crosses the target falls on the ticks at which the move's hit is live, and so that a recovery can be held or hurried to fill the move's length. A step can be mirrored, and one marked upper only takes the bones from the waist up, so that a shot keeps the legs running beneath it; the chest makes up for the lean of the run, or the shot would be aimed at the ground. A twirl turns the whole body between two ticks, in full turns, for what no clip holds: the spin of a sweeping finisher, the flip of a vault.

A move, and every step within it, is blended in over all the ticks there are until its next cut, up to eight, since a limb that has to be there sooner jumps. The clips also turn the hips far around: a forehand ends facing far to one side, and a backhand begins there. Steps are therefore put in an order in which each begins the way the one before ends, or the body would whip around through its back.

Monsters with a humanoid body use the same clips through `FoeArt`: a stance, a way to carry the weapon and, for each attack, steps for its windup, strike and recovery, counted from the start of each part since their lengths are the simulation's. The other monsters (`MoteView`, `WispView`, `BulwarkView`, `DummyView`) have no skeleton: they are a `Figure` of a few rigid parts on joints that their view moves with sines and eases of the same ticks.

## Townsfolk and creatures

`FolkAnimator` moves the people of the story from one number, the `FolkGesture` they are busy with, and the tick it began: a clip of the library for most, bent by hand for the ones no clip knows (kneading, sweeping, poling, playing), with whatever the gesture needs in the hands. Whoever is spoken to turns the head toward the hero, and whoever speaks nods and gestures along.

The creatures of the story have a body of bones that no clip knows. Each `BeastView` poses its own from sines and eases of the ticks of what it does, stands on its feet by reckoning the legs back from where they are put down, and lets what hangs on it swing (`Lash`). A new one brings a body and a view and needs nothing else.

## Checked, not watched

`ShowTests` goes through the content: every move must have an art whose clips exist and whose beats rise in tick and stay inside the clip, every aerial move must have a flight, and every attack of a humanoid monster must have its three parts. A new move without an art therefore fails the tests rather than standing still in a match. `PoseTests` then measures the bodies through everything they do: how near a weapon comes to the head and the trunk, whether it comes up before the face, whether a runner carries it ahead, whether the blade is out in front during each blow, whether a shot is aimed as well at a run, whether feet are planted in the air, and whether any limb or weapon jumps from one tick to the next, also when the hero takes off or lands in the middle of something.
