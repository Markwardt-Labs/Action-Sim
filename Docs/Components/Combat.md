# Combat

`World` advances everything by one tick: `PlayerMotor` moves the players and runs their actions, `ActionWatcher` lets their spells and shots take effect, `ReactionScout` offers reaction commands, `CombatResolver` decides blows, and `ProjectileSystem` and `ZoneSystem` run what flies and what stays. What the moves, spells and forms are is data from `Source/Content/`.

## Actions and moves

A player is always in one `PlayerAction`, which has a start and an end tick. A move is the action `Move` with the id of a `MoveDefinition`. Its hits, shots, approach and rise are placed at ticks after its start, and from its cancel tick on it can be left for the next attack, a command, a guard or dodge, or a jump. An aerial move takes the place of falling with a small hop: it rises, is back at its height when the next move may follow and sinks if none does, so that a combo stays with a launched target while the player keeps moving through the air. A spell cast in the air hops as well.

A press that cannot be honored yet is remembered for 20 ticks and used as soon as something may follow; a later press replaces it, and a command from the menu outranks a button. A combo is kept for 16 ticks after a move ends.

## Which move the attack button gives

In this order: a counter, within half a second of a guarded blow; the finisher of the form once its chain is through, which on the ground is the sweeping one when three or more bodies stand within 4.6 meters; as the first blow, a dash at a target beyond 3.6 meters or a rising cut at one more than 1.1 meters higher; otherwise the next move of the chain. The guard button during a chain, with no direction pushed on the ground, gives the form's branch instead (a launcher on the ground, a sweep in the air) without spending a step of the chain. A form (`FormDefinition`) is nothing but these lists and a few factors, so Ember and Tide need no code of their own.

## Aim and approach

The target of an attack is the body locked on to while it is within 16 meters, or else the one with the best score of distance and of how well it lies where the player pushes, within 10 meters. During the approach ticks of a move the player closes to the move's reach from the target's surface, easing in over the last of the way, and turns toward it for the first ticks. A move that seeks the target's height as well rises to it, but sinks only by what the blade cannot reach down, so whoever fights from above a target on the ground stays above it. A move with a distance behind the target ends on its far side, which is how a vault gets around a charge.

## Resolving a blow

A hit is a ball in front of the attacker during a span of ticks, tested against upright bodies, and `HitLedger` lets each hit of an action touch each victim once. Blows between players are all found before the first takes effect, so two who strike each other in the same tick both land theirs, whichever joined first.

On a player, in this order: one who is untouchable (a roll, a slide, the first ticks of some moves, the moments after rising or returning) evades it; a Mirror dome takes it into its count; a raised guard that faces it stops it, unless it cannot be guarded or breaks the guard; anything else lands. A blow from another player lands only if the two are on different sides of the same fight (`Side`), does two fifths of its damage and staggers for half a second at most; the last blow of every combo throws, so that nobody is held fast for good. On the ground a landed blow makes the player flinch; one that launches, or any in the air, sends the player tumbling, out of which a jump recovers and an attack dashes back at whoever struck.

On a monster with front armor, a blow from the front does only a share of its damage unless it is magic or a reaction or the monster is helpless; a finisher loses half as much. The blow then moves the monster by its weight: the light are thrown about, the medium a little less, the heavy only yield to finishers, reactions and blows while they are helpless, and a monster in an armored attack is interrupted by nothing but a reaction. One that lies open for longer than a light blow would stop it is not woken by that blow, or the opening won with a reaction would end with the first use made of it. The boss keeps one point of health against anything but a finisher, magic or a reaction, and after ten blows while helpless (magic counts half) it bursts free with a blow that cannot be guarded.

## Guarding

A guard stands from its first tick for as long as the button is held, and is lowered in six ticks during which it stops nothing. Every blow it takes wears it down instead of the player's health: by a little for any blow, and by more the larger a share of the player's full health it would have cost, so that a guard is worth as much in the story as in a battle. A whole one holds four to six ordinary blows of a monster or two to three heavy ones; the weapon (`GuardStrength`) and the knot of twine decide how much exactly. The blow that would empty it breaks it: it lands with all it has, staggers for 48 ticks unless it throws, and no guard can be raised again before two fifths of it have mended.

Standing behind a guard is never the best answer. A blow that meets it in its first nine ticks costs it nothing, throws the attacker back and sends a projectile home, while a guard that stood already only takes the blow, and the attack goes on. A guard raised within 18 ticks of the last, or one that goes up again by itself because the button is still held after a blow, does not count as fresh, so hammering the button gains nothing. The counter is on offer after any blow that was stopped.

The wear is kept as what it was when it last changed and the tick from which it mends (`PlayerState.WearAt`), which costs the network nothing while it mends: by one in three ticks, one second after the last blow, and three times as slowly while the guard is up. Out of a guard a player turns toward whoever is locked on to or where they push, and can dodge, jump, strike or give a command.

## Sprinting

Outside of a fight a player who holds the button runs half as fast again, gains and loses that pace within a quarter of a second, takes wider turns, and keeps the pace through a jump. `PlayerMotor.IsFighting` says what a fight is, on both ends: somebody the player can strike within ten meters or locked on to, or a blow given or taken within the last four seconds. The camera stands back by the same rule.

One key serves both: it arrives as guard and sprint together, which means sprint while running outside of a fight and guard or dodge otherwise. A fight that begins during a sprint only takes the pace back; the key has to be pressed anew to dodge. Guard alone always guards, and sprint alone never does. A step aside or roll sets the tick from which there can be another (`PlayerState.StepFrom`), half a second after it ends.

A step aside with a tool goes to any side without turning the hero. It faces whoever is locked on to, or else what it looked at before the direction was pressed: a direction key turns the hero at once and guard follows a moment later, so every step would go straight ahead otherwise. The motor therefore keeps the old facing for a quarter of a second after a sharp turn (`PlayerState.TurnedTick`), and the side the step goes to is the action's `Param`, which tells everyone who sees it. It bursts off and brakes, while a roll turns the hero into its way and slows down evenly.

## Reaction commands

Each tick `ReactionScout` offers every player at most one reaction: the one named by an attack of a monster nearby that is in its reaction window, ranked so that a clash outranks a vault and a vault a topple, or else a rebound when a reflectable projectile within 3.6 meters is flying at the player. The offer is part of the player's state, so the motor can start the reaction's move from it on both ends. The move is an ordinary one whose hits carry the reaction flag, to which each monster answers in its own way: a vaulted Lancer is stunned for close to three seconds, a toppled Bulwark is launched and lies helpless where it lands, and a clash ends with a blow that counts as a finisher. A vault keeps closing in until its blow is through, because the Lancer it leaps over is still running.

## Magic, items and forms

A spell is the action `Cast`: at its release tick `ActionWatcher` lets its projectile fly or places its zone, on the caster, at the target or ahead. Spending the last of the gauge starts a wait of ten seconds after which it is full again, and nothing can be cast meanwhile. A zone strikes at intervals with a hit of its own (`ZoneSystem`), follows its owner or stays, and what a player casts strikes monsters and opponents alike, except the vortex of Pull, which gathers monsters only. The dome of Mirror turns what it swallowed into the strength of the burst that follows it, and a reflectable projectile that meets a fresh guard, a dome or a Rebound flies back at its sender faster and stronger.

Taking a form is an action of its own during which nothing touches the player; at its twentieth tick the form begins, health and magic are restored and a burst throws back everyone near. A form ends by its timer, by Revert or by a fall.

## Falling and returning

A player without health lies fallen, leaves three orbs of each kind, and returns after five seconds at a place away from everyone with full health and magic, untouchable for two and a half seconds. In a tournament nobody returns before the next fight, and nothing is left behind.

## What a weapon changes

A `WeaponDefinition` says which chain a tool of the story fights with, how far it reaches, how much its guard holds and how it steps aside, so that the tools play differently without code of their own. Each of the first three is best at one thing. The knife does the most to a single foe for as long as its cuts go on, but only up close, and its last blow is the only one to push anybody away. The pole does the least, from the farthest: its sweeps are cones (`HitDefinition.Spread`) that throw back all who stand before the hero and nobody beside it. The mallet has the slowest blows and the hardest: its combo falls between the two, and a full swing let go at the right moment does four times what the knife's best cut does. `CombatTests.TheToolsPlayDifferently` holds them to that. Hits that are two parts of one blow, as along the length of the pole, are felt once (`HitDefinition.IsPart`). Outside of the story each tool also has a factor for its damage (`BattleScale`), since it would lose to the blade otherwise. The mallet's first blow, held, becomes the action `Charge`: the hero walks slowly while it builds up and lets go of a half or a full swing, which the motor decides from the ticks alone. In the story nothing the heroes do touches a friend, monsters leave orbs of health only and the fallen leave none, nobody returns by themselves, and what one is capable of beyond the tool (a roll, a riposte, a leap up) comes from the flags in `Talents` that the hero's skill and charms set.
