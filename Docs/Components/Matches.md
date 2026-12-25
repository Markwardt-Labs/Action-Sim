# Matches

`Director` runs the phases of a match and draws its monsters, `EnemyBrain` thinks and moves for them, `OrbSystem` hands out what they leave, and `MatchState` is the part of it that every player is told. All of it runs on the host only.

## Phases

A match is in one `MatchPhase` with an end tick: the lobby, the three seconds in which a round is announced, the fight, the pause after a round is cleared, and the results. Only the leader's request moves it out of the lobby and, before their half minute is over, out of the results. The leader is the first player to have entered; when the leader leaves, the player who has been there longest takes over, and a host that everyone has left goes back to its lobby.

Starting a match resets every player's health, magic, surge, items and scores. In the lobby a training post stands in the middle, which never falls and mends itself, and twice a second everyone gets back some of what they spent, so the lobby is for practice, against the post or each other.

## Drawing the monsters

A round (`RoundDefinition`) names a pool of kinds, a number of waves and how much threat a wave may hold against one player; every further player adds half as much again. For each wave the director draws kinds at random from those of the pool that still fit into what is left of the threat, up to fourteen monsters, so no two matches bring the same waves. The first wave of a round always contains the round's newest kind, so that a round shows what it is named for. Each monster enters at a random place that is as far from every body as a few tries find.

The next wave enters when at most one monster of the current one is left. A round is cleared when no wave waits and no monster lives; everyone standing then gets three tenths of their health back. In the last round the boss enters alone, across the plaza from the players, and his single wave of helpers is held back until half his health is gone. When he falls, every monster still there falls with him.

## How monsters think

A monster picks the nearest living player, with a preference for the one it already follows and for whoever struck it in the last four seconds. Until a player comes within its sight (13 meters for most) or strikes it, it only wanders the plaza at an easy pace; after that it stays alert for a few seconds beyond the last time it saw or felt someone.

An alert monster keeps the distance its kind fights at, circling a little, and thinks again after a short random rest. Only as many monsters as there are standing players, plus one, may be winding up or striking at once; the others hold back two meters further out, which keeps a crowd from attacking all at once. The boss ignores that limit. Among the attacks that are ready and whose range fits, one is drawn by weight. The range is measured between the surfaces of the two bodies and is never less than nothing, so pressing against a monster, or standing right under one that floats, is no shelter from it. An attack is a windup that turns toward the target and warns, a strike whose hits the combat resolves and whose shots and zones come at ticks of their own, and a recovery that leaves the monster open; its style says how it moves meanwhile (standing, leaping, charging in a nearly straight line, shooting, or blinking elsewhere). The strike's first tick is the one on which the windup ends, so what an attack names for tick 0 happens. Below half its health a monster is desperate: it rests half as long, and the boss also moves faster, has his attacks ready sooner and gains one that he does not use before.

## Orbs and scores

A felled monster leaves orbs of health, magic and surge, as many as its kind says, and a fallen player three of each. An orb bursts out, comes to rest and flies to the nearest living player within 4.5 meters; it is gone after 25 seconds, and once a round is cleared every orb left flies to the nearest player wherever they stand. A surge orb fills the gauge of a player in the plain form and lengthens the form of one who is in another. A magic orb shortens the wait of an empty gauge.

The score of a monster goes to whoever lands the last blow, except for the boss, whose score is shared by the damage each player did to him. Felling a rival scores too. `PlayerState` carries score, monsters and rivals felled, falls and damage, so the scoreboard and the results need nothing but the newest snapshot.
