# Story

`StoryDirector` runs a story inside a `World` that was made with a `JourneyRecord` instead of a match. The acts in `Source/Story/Acts/` are its script, `Stage` is what they set scenes with, and `StoryState`, `FolkState` and `PropState` are what every player is told of it. `JourneyKeeper` saves it. All of it but the keeper's file runs on the host, without the engine.

## Beats and marks

The chapter is cut into `StoryBeat`s, and each can be begun by itself: its script first puts the party, the weather, the townsfolk and the tools into the state it needs, whatever was there before. That is what makes saving simple, since a journey only has to hold the beat, and it lets a test or a scripted scenario begin anywhere. Within a beat a script can reach a mark (`Stage.Reach`), such as the start of a fight, which is where a party that has fallen begins again.

The three errands have no order. `Errands` in the state says which are done, and the platform is the beat between them.

## Scripts that wait

An act is an iterator of `Cue`s, and a cue is a condition: until a talk is over, a number of seconds has gone by, everyone is near a place. The director asks the current one every tick and goes on when it holds, so a script reads from top to bottom like the scene it describes, without callbacks, without a thread and in step with the simulation. A script that asked for wall time or used `async` was rejected, since neither would run in a test that plays the chapter in seconds.

A script holds no truth of its own that a late player could miss. Whatever has to be seen goes through the state: which shot is running since when, which line of a talk, how far the sky has gone (`Signs`, `TownMood`), what is asked and how much of it is done. A player who joins in the middle therefore sees what the others see. A new place is not begun before every client has said that it can see it, or half a minute has gone by, since a script would otherwise play its first moments to somebody who still loads.

## The party

Everyone is always in the same scene, which saves the host from running several and keeps friends together. What a chore asks for is shared, and whatever one hero finds all of them get, so nobody has to repeat or race for anything. A joining hero is set down beside the others and gets the tool that the moment asks for. Whoever of the town walks along with the heroes follows the way they came (`Trail`) rather than the straight line, which would lead through water and walls.

`Rescue` looks after whoever is lost. A hero in the water or below the edge comes back to where they last stood; a fallen one is raised by a friend who stays beside them, or comes round alone, slowly, once no foe is left. `Stage.Enclose` keeps a fight inside its stretch of ground and fetches whoever was left outside, or a party could be split by its own fence. It works the other way too: a monster is not knocked over an edge or down a shore, and one that has all the same ended up in deep water, on another level or out of sight for some seconds is set down in the stretch again, or a fight could never be won. When all have fallen the beat begins again from its mark, unless the loss is meant (`IsLossMeant`).

A `Talk` can be one that all hear, which stops everybody, or one hero's own, which leaves the others free. Any hero can cut a shot short by holding a button.

## Tools, food and gear

`Stage.Lend` puts a tool into every hand for a chore and `Lend(null)` gives the heroes back what is their own, which is nothing before the breach. As long as `Signs.Gauges` is not set nothing can hurt anyone and no gauge is shown. A client asks to change gear, to choose an answer or to use what is in front of it with a `RequestKind`; the director obeys only what the hero owns and what the moment allows.

What a hero owns is a set of flags (`Kit`) in the player's private state. The skill, the charms and the clothes are worked into `Talents`, health and look by `StoryDirector.Refit`, so the motor reads plain numbers and the prediction needs to know nothing of the story.

## Journeys

A `JourneyRecord` holds how far a story is and the hero of whoever hosts it; a `HeroRecord` is what a guest brings along. The host reads both as hostile: kit that cannot be had, more energy than there is or a charm that is not owned is cut to what the rules allow. `JourneyKeeper` writes a journey whenever something about it changes. A guest's own journey keeps what their hero has found, and goes on to the beat reached with a friend only when it was at the same place, so nobody's story is skipped. `IJourneyStore` keeps three journeys in the player's folder.

## Words

Everything said or written is in one place: `TalkBook` for talks, `StoryWords` for tasks, hints, titles and calls, `GearWords` for things. Only numbers are sent. `WordsTests` checks that every number has its words, that every name in braces is a button and that every shot has a course.

## Playing it without hands

`StoryPilot` plays a hero from what a player could see: it walks to the marker with `PathFinder`, uses what is asked for, fights and answers. The tests let it play the whole chapter alone and with friends, with every tool, on the bare simulation; the scenario `story` lets it play through a real client, for the pictures.
