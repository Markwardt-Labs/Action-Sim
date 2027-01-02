# Matches

`Director` keeps the lobby, the rules, the arena and the results, a `Battle` runs the fight itself, `Armory` fits out the heroes, `EnemyBrain` thinks and moves for the monsters, `OrbSystem` hands out what they leave, and `MatchState` is the part of it all that every player is told. All of it runs on the host only.

## Phases and rules

A match is in one `MatchPhase` with an end tick: the lobby, the seconds in which a battle, a round or a bout is announced, the fight, the pause after it is decided, and the results. Only the leader's request moves it out of the lobby, ends a battle early and, before their half minute is over, leaves the results. The leader is the first player to have entered; when the leader leaves, the player who has been there longest takes over, and a host that everyone has left goes back to its lobby.

The rules are part of `MatchState`, so everyone reads them as the leader sets them (`RequestKind`). What a kind of battle offers, from its times and goals to its potions, is a `BattleDefinition` in `BattleBook`, and a value a kind does not offer is turned into one it does, so nothing a client sends leads to an impossible battle. Changing the kind keeps nobody waiting: the lobby goes on and the next battle is simply another one. When the number of teams changes, as few players as possible move to make them even.

Starting a battle resets every player's health, magic, surge, items and scores. In the lobby training posts stand, which never fall and mend themselves, and twice a second everyone gets back some of what they spent.

## Sides

Whom a player can harm is one number of their state, their `Side`: a ring and a team. Harm passes only between players in the same ring and on different teams, and nobody in ring zero can be harmed by another player. The lobby, the monster rounds and the story put everyone there, a free for all gives each their own team, and every court of a tournament is a ring of its own, so neighboring bouts never reach into each other. The seconds before and after a fight are ring zero too, which is all it takes to hold the peace. Before a fight between players everyone also stands on their mark (`Poise`), so that nobody gets ahead.

## The kinds of battle

`ScoreBattle` runs the free for all and the teams, which differ only in who shares a side. Fighters begin around the edge, or in rows on the part of it that belongs to their team. A knockout scores, the fallen return at a quiet place, and a level score at the end of the time adds up to a minute. Two who are level at the goal fight on until one of them is ahead. What a player scored stays with the team when the player leaves.

`TournamentBattle` draws the entrants into a bracket at the start. Where they do not fill its first stage some pass it without a fight, spread so that no two of them meet right after. A `Bout` is called once both its sides are known and a court is free, except the final, which waits for all others and gets the middle. The motor keeps fighters on their court (`Court`), so its fence needs no body of its own. Health is doubled in a bout, since one good combo would decide it otherwise, and doubled again for one who faces two alone. When the time is up the greater share of the health a side began with wins, which a partner who left has taken along, then the damage dealt, then the lot, so that no bout can hold up a tournament. A side that has left forfeits. Where there are only as many players as one side holds, they fight each other instead of side by side.

`RoundsBattle` leads through the rounds against monsters.

Whoever joins during a battle, or waits for a bout, is in the action `Watch`: without a body, unseen, and with the lock telling the host whom they look at. In the rounds they join in when the next one opens, and when everybody else has left the one that is fought begins anew with them.

## Fitting out

A hero comes with the record of its story (`HeroRecord`), of which `Armory` takes the tools, clothes and learned skills found and nothing that makes one hero stronger than another: health is the same for everyone and charms are left out. Everyone holds a blade if they like. One skill is trained at a time. When the leader opens the armory, everyone may pick anything. Weapons can be changed in the lobby only.

## Arenas

An `ArenaDefinition` holds the radius of the floor, how many players and monsters it has room for, and its courts. The smallest one with enough room is taken in the lobby and once more as a battle begins, never during one, since the floor is part of what clients predict with.

## Drawing the monsters

A round (`RoundDefinition`) names a pool of kinds, a number of waves and how much threat a wave may hold against one player; every further player adds half as much again. For each wave `MonsterWaves` draws kinds at random from those of the pool that still fit into what is left of the threat, up to the number the arena has room for, so no two matches bring the same waves. The threat that found no room makes the wave tougher instead, up to three times. The first wave of a round always contains the round's newest kind, so that a round shows what it is named for. Each monster enters at a random place that is as far from every body as a few tries find.

The next wave enters when at most one monster of the current one is left. A round is cleared when no wave waits and no monster lives; everyone standing then gets three tenths of their health back. In the last round one boss for every eight players enters across the arena from them, and the single wave of helpers is held back until one of the bosses is down to half his health.

In a free for all and between teams the leader can let monsters in, who then keep coming in ones and twos, more of them the more players there are.

## How monsters think

A monster picks the nearest living player, with a preference for the one it already follows and for whoever struck it in the last four seconds. Until a player comes within its sight (13 meters for most) or strikes it, it only wanders the arena at an easy pace; after that it stays alert for a few seconds beyond the last time it saw or felt someone.

An alert monster keeps the distance its kind fights at, circling a little, and thinks again after a short random rest. Only as many monsters as there are standing players, plus one, may be winding up or striking at once; the others hold back two meters further out, which keeps a crowd from attacking all at once. The boss ignores that limit. Among the attacks that are ready and whose range fits, one is drawn by weight. The range is measured between the surfaces of the two bodies and is never less than nothing, so pressing against a monster, or standing right under one that floats, is no shelter from it. An attack is a windup that turns toward the target and warns, a strike whose hits the combat resolves and whose shots and zones come at ticks of their own, and a recovery that leaves the monster open; its style says how it moves meanwhile (standing, leaping, charging in a nearly straight line, shooting, or blinking elsewhere). The strike's first tick is the one on which the windup ends, so what an attack names for tick 0 happens. Below half its health a monster is desperate: it rests half as long, and the boss also moves faster, has his attacks ready sooner and gains one that he does not use before.

## Orbs and scores

A felled monster leaves orbs of health, magic and surge, as many as its kind says, and a fallen player three of each. An orb bursts out, comes to rest and flies to the nearest living player within 4.5 meters; it is gone after 25 seconds, and once a round is cleared every orb left flies to the nearest player wherever they stand. A surge orb fills the gauge of a player in the plain form and lengthens the form of one who is in another. A magic orb shortens the wait of an empty gauge.

The score of a monster goes to whoever lands the last blow, except for the boss, whose score is shared by the damage each player did to him. In a tournament the score is the stage a player has come through. `PlayerState` carries score, monsters and rivals felled, falls and damage, so the scoreboard and the results need nothing but the newest snapshot.
