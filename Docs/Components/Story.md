# Story

`StoryDirector` runs a story inside a `World` that was made with a `JourneyRecord` instead of a match. The acts in `Source/Story/Acts/` are its script, `Stage` is what they set scenes with, and `StoryState`, `FolkState` and `PropState` are what every player is told of it. `JourneyKeeper` saves it. All of it but the keeper's file runs on the host, without the engine.

## Beats and marks

The chapter is cut into `StoryBeat`s, and each can be begun by itself: its script first puts the party, the weather, the townsfolk and the tools into the state it needs, whatever was there before. That is what makes saving simple, since a journey only has to hold the beat, and it lets a test or a scripted scenario begin anywhere. Within a beat a script can reach a mark (`Stage.Reach`), such as the start of a fight, which is where a party that has fallen begins again.

Dev mode leans on this too. `StoryDirector.Skip` jumps the host's story to any beat from any other, backwards too. It clears away whatever lasts longer than a beat, marks the errands before the target as done, gives every hero what `Shortcut` says one has by then and begins the beat, so anything new that outlives its beat has to be reset there. The host does it directly and no request for it exists, so a guest cannot skip. A skip marks every hero (`PlayerState.IsTrial`, those who join later as well), and `JourneyKeeper` saves nothing for a marked one. The mark is on the hero and not in `StoryState` because a client has its own hero's newest state before it has the story's, and would save the new gear in between.

The three errands have no order. `Errands` in the state says which are done, and the platform is the beat between them.

## Scripts that wait

An act is an iterator of `Cue`s, and a cue is a condition: until a talk is over, a number of seconds has gone by, everyone is near a place. The director asks the current one every tick and goes on when it holds, so a script reads from top to bottom like the scene it describes, without callbacks, without a thread and in step with the simulation. A script that asked for wall time or used `async` was rejected, since neither would run in a test that plays the chapter in seconds.

A script holds no truth of its own that a late player could miss. Whatever has to be seen goes through the state: which shot is running since when, which line of a talk, how far the sky has gone (`Signs`, `TownMood`), what is asked and how much of it is done. A player who joins in the middle therefore sees what the others see. A new place is not begun before every client has said that it can see it, or half a minute has gone by, since a script would otherwise play its first moments to somebody who still loads.

## The party

Everyone is always in the same scene, which saves the host from running several and keeps friends together. What a chore asks for is shared, and whatever one hero finds all of them get, so nobody has to repeat or race for anything. A joining hero is set down beside the others, or where one of them last had dry ground under their feet when there is none beside them, and gets the tool that the moment asks for. Whoever still makes their hero (`Stage.Heroes` leaves them out) is not waited for when everybody has to do something, and is given what the others have found once they are ready. Whoever of the town walks along with the heroes follows the way they came (`Trail`) rather than the straight line, which would lead through water and walls.

`Rescue` looks after whoever is lost. A hero in the water or below the edge comes back to where they last stood; a fallen one is raised by a friend who stays beside them, or comes round alone, slowly, once no foe is left, and is brought ashore before that if it was struck down in the water. `Stage.Enclose` keeps a fight inside its stretch of ground and fetches whoever was left outside, or a party could be split by its own fence. It works the other way too: a monster is not knocked over an edge or down a shore, and one that has all the same ended up in deep water, on another level or out of sight for some seconds is set down in the stretch again, or a fight could never be won. When all have fallen the beat begins again from its mark, unless the loss is meant (`IsLossMeant`).

A `Talk` can be one that all hear, which stops everybody, or one hero's own, which leaves the others free. Any hero can cut a shot short by holding a button. What has to happen while a shot runs is given to `Stage.Shot`; it is left out when the shot is cut short, so the script makes up for whatever has to be so afterward. A shot in which somebody speaks says in `ShotCourse.Lines` when each line begins, so that nobody speaks of what cannot be seen yet.

## Dramas

A talk of the whole party that has a `Drama` is played instead of only told: `Stage.Talk` looks for one in `DramaBook` and no script has to know. A drama is data, one method for each in the `DramaScript` of its act: a stage (its middle and the way ahead, from which everything in it is measured in meters and degrees), the marks of the heroes and the people, what somebody does so many seconds into a line (`Blocking`), and what the camera shows from which moment on (`Take`).

`DramaRun` plays it on the host. It sets everybody on their marks in the dark, or at a cut when a shot has just ended, walks and turns them, goes on from line to line once there has been time to read, or at once when somebody presses a button, and puts whoever only played a part back where they were, so a script finds the people where it left them. Whoever still walks when the picture cuts to the next line has arrived. Heroes stay on their last marks. What needs no authority is worked out by every client from the same data and the start of the line: the camera (`Viewfinder`) and what a hero does besides walking. A late player is therefore in step with the others at once.

A drama has marks for a full party, but its takes only name the first hero, since nobody else has to be there. `DramaTests` plays each for one and for three and fails for a camera in a wall or in somebody, a face hidden by another, a mark that is no firm ground and somebody who is not back. It knows only what bodies walk against: whether a lamp hangs before the lens is seen in the pictures of the `dramas` scenario (`StoryDirector.Rehearse`).

## People with a day of their own

`TownLife` keeps the 48 people going who live in the numbered houses and have no part in the story (`Townsfolk.IsResident`). It is stepped by the director but knows no script and none knows it: whether they are about, and which round they make, follows from the scene, the beat, the hour and the mood alone, so that any beat can be begun by itself and a scene never has to clear them away. They are there until the sky breaks, run for the nearest doors then, and never come back.

`RoutineBook` is their timetable, written by one `QuarterBook` for each quarter of the town: for every part of the day a round of stops, each with a gesture, a length and perhaps a door to be behind or somebody to meet. The rounds are of different lengths, so they drift apart by themselves, and two who are to meet wait for each other for a while. A round of a single stop is where somebody stays, as the brothers do who sleep by day. How long people are behind their doors decides how full the town is: about twenty are out at a time by day, fewer in the evening, and everybody at the fair, spread from the Crook to the shore. On a day on which the doorless house has no door, whoever lives in it stays out. When the hour leaps in the dark everybody is put somewhere else on their round; in sight nobody is ever moved.

The timetable names places and no ways. `Footways` finds those on the ground of the plan, on lanes rather than over grass, without leaps, without climbing onto furniture and with dry feet, so the town can be laid out anew without touching them, and a stop that can no longer be reached is left out. Reading the ground is what costs, so a search is spread over many ticks, begins while the walker still stands at the stop before, and is kept for good.

They must never be in the way. A `Passerby` walks around whoever stands before them, waits a moment for a player where there is no room, and squeezes past after that, but never past heroes who are being spoken to, who could not step aside and would be pushed off their marks in a scene. The people and things of the story always win the choice of what a player turns to. Behind a door somebody stays on the stage unseen, which costs nothing to send and lets a client keep the body it has dressed. Who is far from a player is not sent to them at all (`Folk.Reach`).

## Tools, food and gear

`Stage.Lend` puts a tool into every hand for a chore and `Lend(null)` gives the heroes back what is their own, which is nothing before the breach. As long as `Signs.Gauges` is not set nothing can hurt anyone and no gauge is shown. After the breach the tool is chosen: the party is set down before three barrels while the camera is elsewhere, and a short shot along them (`ShotId.Tools`) ends behind the heroes (`ShotCourse.EndsBehind`), who therefore look straight at what they are asked to do. The barrels belong to the tools (`PropBook.Offered` and the stages after it) and not to the town, so its plan is the same on every other day; they are solid, but no blow lands on them. Everyone takes all three tools along with the first pick, and the picked one goes into the hand. A tool stays on its barrel until the last hero has picked, so any number can take the same. A guest who brings a tool of their own has it back in hand here, and `JourneyKeeper` keeps it on record through the parts in which nobody holds one. A client asks to change gear, to choose an answer or to use what is in front of it with a `RequestKind`; the director obeys only what the hero owns and what the moment allows.

What a hero owns is a set of flags (`Kit`) in the player's private state. The skill, the charms and the clothes are worked into `Talents`, health and look by `StoryDirector.Refit`, so the motor reads plain numbers and the prediction needs to know nothing of the story.

## Things that stay

A scene has only what its script puts there, so what always stands in the same place would come and go between scenes. `Heirlooms` puts the music box and the things on the shelf in the hulk into every scene of the town, in the state the signs give them. Whoever takes the box into their arms takes it off its shelf in the same tick (`Heirlooms.Lift`). `Stage.Put` uses a thing again that already is where it is told to put one. `StoryTests` counts the boxes and looks for doubles in every tick of every beat.

## Gathering

A new journey is hosted with `ServerOptions.Gathers`: the story is nowhere yet, everybody who joins is marked in `StoryState.Designing`, and only while a player is marked does the host take a new look from them (`StoryDirector.Dress`). `RequestKind.Ready` takes the mark away and, as long as the party gathers, puts it back. A few seconds after the last mark is gone the story begins; whoever leaves takes theirs along. The host cannot tell a basic outfit from another, since it does not read looks, so what a new hero may wear is only a matter of the page it is made on.

A guest without a hero who joins a story under way is marked as well. `Stage.Hold` keeps that hero still and safe until its player is ready. Until then no foe goes after it (`World.Standing`), and it does not count when all others have fallen.

## Journeys

A `JourneyRecord` holds how far a story is and the hero of whoever hosts it, with the look it was given at the start; a `HeroRecord` is what a guest brings along. The host reads both as hostile: kit that cannot be had, more energy than there is or a charm that is not owned is cut to what the rules allow. `JourneyKeeper` writes a journey whenever something about it changes. A guest's own journey keeps what their hero has found, and goes on to the beat reached with a friend only when it was at the same place, so nobody's story is skipped. `IJourneyStore` keeps three journeys in the player's folder.

## Words

Everything said or written is in one place: `TalkBook` for talks, `StoryWords` for tasks, hints, titles and calls, `GearWords` for things, `DoorWords` for the houses. Only numbers are sent. `WordsTests` checks that every number has its words, that every name in braces is a button and that every shot has a course.

## Playing it without hands

`StoryPilot` plays a hero from what a player could see: it walks to the marker with `PathFinder`, uses what is asked for, fights and answers. The tests let it play the whole chapter alone and with friends, with every tool, on the bare simulation; the scenario `story` lets it play through a real client, for the pictures.
