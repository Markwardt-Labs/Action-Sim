# Usage

The game starts on a loading screen while it makes everything it needs. The title screen follows, and in story mode the camera comes down from the sky to the town.

The row beneath the name of the game switches the title screen between **Story Mode** and **Battle Mode**: click one, or press Q and E (the bumpers), or left and right while no page is open. Each has its own choices, and the game opens with the one you chose last. In the menus the movement keys (W A S D) do what the arrow keys do, and Esc or B closes a page.

## Story mode

There are three places for journeys. Choose **Story Mode** on the title screen, then **Start** to begin a new one in any of them (a journey that is already there is only given up after asking once more), or **Load** to go on with one under way, where **Erase** clears a journey, after asking once more. A new journey begins with making its hero. The story is for one to three players. It is kept by itself at every new part and goes on there the next time.

### Your hero

Each journey has a hero of its own, which you design when it begins and lock in before the story starts: a masculine or a feminine body, a face, the color of the eyes and of the skin, how the hair is worn (simple headwear, such as a cap or goggles, is among the choices) and its color, and one of six basic outfits. The grander hats and helmets come with the outfit they belong to. Three outfits and half of the hair are made for each body, and only those are offered. **Any hair and outfit on either body** lifts that. Each part of the outfit, and of a hat or helmet, has a line of its own for its color.

Left and right change the line you are on, as does a click on a color or beside a name, and the hero beside the page puts on every choice a moment later. Drag beside the page, or push the right stick, to turn it. **Surprise me** makes every choice by chance and **Start over** returns to the look a hero begins with.

Friends can join while you are at it and see each other's heroes take shape. **Lock in** when you are done; the story starts a few seconds after everybody who has come has done so, and until then **Change something** takes it back. A friend who comes later without a hero makes one then, while the others play on.

### Playing together

Friends on your network find your story under **Story Mode**, **Join**, and others by your address, as with a match. They can come and go at any time. A friend brings the hero of one of their own journeys and keeps everything that hero comes by, and their journey goes on with yours when both are at the same place.

### Dev mode

For testing. With **Dev mode** switched on under **Settings**, **Gameplay**, the menu (Esc) of a story you host also offers **Skip to next part** and a list of all parts with **Go to that part**, backwards too; going to the part you are in starts it again. Every hero gets the tool and gear one would have by then. From the first skip until you leave, nobody's journey is saved, yours or a friend's, so choosing the journey again goes on where it was before.

### In town

- **Where to go.** The task stands at the top left, and a mark shows the place, or at the edge of the picture the side it lies on. There is no hurry: neighbors have something to say, and small things lie in corners off the way.
- **Talk, take, look.** Stand close and press the reaction button. The attack button goes on with a talk and gives the answer the cursor is on. What people say floats beside them. In a scene that is played out the talk goes on by itself, a press goes on sooner, and holding the button skips the rest of it.
- **Punts.** Step in with the reaction button and pole with the movement keys the way you look.
- **Tools.** When things become serious, three stand on barrels before you. You take them all along and choose the one that goes into your hand; the others are in your bag. A card over each shows its damage, speed, reach and block beside the others; step up to one to read more and take it with the reaction button. With friends, everyone chooses, any number may take the same, and you can change your mind until the last has chosen. The **reed knife** cuts quickly, five times in a row, and brings a single foe down faster than the others, but only up close. The **punt pole** does the least damage and is the safest: it reaches far, sweeps everyone before you away, and lunges at a foe further off. The **boat mallet** is slow and hits hardest: keep the attack button pressed until it shakes, then let go at the right moment.
- **Sprinting.** Hold Shift while you walk, whenever nobody is out to fight you.
- **Blocking and stepping aside.** Hold guard while standing to block from the front, and press it together with a direction in a fight to step that way, to any side, while you keep facing what you faced or are locked on to. Stepping aside is more modest than the roll of battle mode, until the hero has learned better, and there is a short rest between two of them.
- **Food.** Bread and jam heal, from the command menu or with a key of their own. You stand still while you eat.
- **Changing gear.** Two charms count at a time. Tools and charms can be changed whenever nothing is after you, once things have become serious, and clothes at any time.
- **Falling.** A friend who stays beside you helps you up. When everyone has fallen, the fight begins again.

### Your hero's pages

Tab (left bumper) opens the pages of your hero, and Q and E (the bumpers) turn them. The arrow keys, W A S D, the d-pad or the mouse move the cursor, Enter or A chooses, and Esc or B steps back. The story goes on meanwhile: your health stays in view, and the foot of the page warns when something is after you.

| Page | What it holds |
| --- | --- |
| Hero | Tool, two charms and clothes, each with everything there is to change it for, and what the choice would do to your measures. Drag or push the right stick to turn the hero |
| Bag | Everything you have found: food, which can be eaten from here, tools, charms, clothes and keepsakes. New things carry a mark |
| Skills | Your echo energy and the skill it has gone into, and what can be done with the tool in hand |
| Journey | The parts of the chapter as lanterns, with a word on each that is behind you, and the task at hand |
| Party | Who is along, what they carry and how they are |
| Guide | Every lesson so far, and all controls |

## Battle mode

**Battle Mode** on the title screen holds the matches: battles between players, each for themselves, in teams or through a tournament, and rounds against monsters, for up to 32 players.

### Hosting

Choose **Host**, enter your name, pick which journey your hero comes from and the kind of battle to begin with, set the port and press **Start hosting**. You play in the match you host. Others on the same network see it in their list under **Join** when it uses the default port, 27972, or the one they have set on their own **Host** page. Anyone else enters your address, with `:port` behind it if it is not the default. For players outside your network, forward the UDP port on your router to your machine.

A match ends for everyone when the host leaves. Whoever hosts sends as much as all the others receive together, about two to six megabits a second with 32 players, so a large match is best run by a dedicated server (see below).

### Joining

Choose **Join**, then pick a match from the list of those found on your network, or enter an address such as `192.168.1.20` or `example.org:27972`, and press **Join**. Host and players need the same version of the game. A match that is full, cannot be reached or ends leads back to the title screen, which says why. If a battle is under way you watch until the next one: attack and guard go through the fighters.

### The lobby

Everyone arrives in the lobby, where training posts stand, whatever is spent comes back and nobody can be harmed, so that moves can be tried out. Tab opens a page with the rules of the battle on one side and your hero on the other. The leader, who is the first player to have entered (the host, when the match is hosted from the title screen), sets the rules and starts the battle, from the page or with Enter or Start.

| Rule | Choices |
| --- | --- |
| Battle | Monster Rounds, Free for All, Team Battle, Tournament |
| Time | 3, 5 or 10 minutes; in a tournament 60, 90 or 150 seconds for a fight |
| First to | The score that wins at once unless two are level, or none; in a tournament one to three won fights |
| Teams | Two to four |
| Each side | One or two fighters in a tournament, with partners drawn by lot; two players alone always fight each other |
| Monsters | Whether they roam a free for all or a team battle |
| Weapons and skills | What each hero has found in the story, or everything for everyone |
| Arena | A larger one is taken by itself when there are more players than it has room for |

Your hero brings the tools, clothes and skills it has found in the story, and everyone has the blade. Nobody is tougher or strikes harder for it: all have the same health, every weapon is worth the same, and charms do not count here. Weapon, skill and, in a team battle, the team are chosen on the page.

After a battle the results list every player's score and how it came about, and the leader returns everyone to the lobby with Enter (or half a minute does). The leader can also end a battle early, from the menu.

### Free for all and team battle

The best score when the time is up wins. Felling a rival scores 100, and so do monsters, by their kind, if they are let in. Whoever falls leaves orbs behind and returns after five seconds at a quiet place, with full health and items and safe for a moment. If the best are level when the time is up, the battle goes on until one of them pulls ahead, but no longer than a minute.

Blows and spells do two fifths of the damage to a player that they do to a monster. Teammates cannot harm each other.

### Tournament

Everyone is drawn into a bracket, and whoever has no opponent goes on without a fight. Bouts are fought at the same time on courts inside a fence of light, which nobody can leave. Fighters have twice the usual health, one without a partner against two has twice that again, and a fall is final. When the time for a fight is up, whoever has more health left wins it. Those waiting or out watch, and Tab shows the bracket. The final is fought in the middle, once all other bouts are over.

### Monster rounds

Everyone fights together against six rounds, and nobody can harm a friend. In each round monsters enter in waves at random places; which monsters come is drawn anew every time from what the round allows, and there are more of them the more players there are, then tougher ones. They wander until they notice someone. The last round is the boss, The Hollow Regent, one for every eight players, who calls help once half his health is gone. Between rounds everyone standing gets some health back, and whoever falls returns after five seconds.

Felling a monster scores for whoever lands the last blow (10 to 80 points; the 1000 of the boss are shared by the damage each player did to him).

| Monster | What it does |
| --- | --- |
| Mote | Small and quick. Swipes and pounces. |
| Lancer | Thrusts twice, the second of which throws, and charges across the arena. |
| Wisp | Floats above the ground, sends slow bolts that follow from afar, and blinks elsewhere when someone comes close. |
| Bulwark | A golem that ordinary blows do not stagger and whose face plate turns blows from the front aside, so strike from behind, use magic or a finisher. Slams the ground, which sends a wave along it, and rolls over whoever is in the way. |
| The Hollow Regent | The boss: three cuts in a row, a dash, a leap that sends a wave along the ground, stars that follow, and a cyclone once half his health is gone. Only a finisher, magic or a reaction command takes his last health. |

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Run | W A S D | Left stick |
| Camera | Mouse | Right stick |
| Attack, confirm a command | Left click, J | A |
| Jump, again in the air, hold to glide | Space | B |
| Guard (hold, standing), dodge (running), air slide | Shift, right click | X |
| Sprint (hold, running outside of a fight) | Shift | X, or press left stick |
| Reaction command | E | Y |
| Lock on, let go | Q, middle click | Right bumper |
| Next target | R | Press right stick |
| Command menu up, down | Arrow keys, mouse wheel | D-pad |
| Command menu confirm, back | Right arrow; C, left arrow | D-pad right, left |
| Flare, Frost, Volt, Mend, Pull, Mirror | 1 to 6 | Command menu |
| Tonic, Ether | Z, X | Command menu |
| Ember, Tide, revert | F, G, V | Command menu |
| Bread, jam (story) | Z, X | Command menu |
| Hero (story), rules (lobby), scores (battle) | Tab, I | Left bumper |
| Next, previous fighter (watching) | Attack, guard | A, X |
| Start the battle (leader) | Enter | Start |
| Menu | Esc | Back |
| Connection figures | F3 | |

These are the keys and buttons as the game comes; each can be changed under **Settings**, **Controls**. Esc opens a menu over a match or the story, which is everyone's and goes on meanwhile.

## Settings

**Settings** is on the title screen and in the menu over a match or the story. Q and E (the bumpers) turn its pages, a change takes effect at once and is kept between sessions, and **Restore this page** puts one page back the way it came.

| Page | What it holds |
| --- | --- |
| Gameplay | How much the camera shakes, whether it follows a locked target, how fast talk is written, hints in the story, dev mode |
| Video | Window or fullscreen, window size, vertical sync, a frame rate limit; the quality of the picture; field of view, brightness, frame rate and connection figures |
| Sound | Loudness of everything, music, sounds, surroundings, menus and voices, and silence while another window is in front |
| Controls | Speed of mouse and stick for the camera, inverting either way, the dead zone of the sticks, and the keys and buttons |

To change a key or button, choose it and press the new one; Escape, or Back on a gamepad, leaves it as it was. Whatever else was on it loses it, and takes over the old one if nothing is left to it. Sticks, the menu, the start of a battle and the figures stay where they are.

### Picture quality

**Overall** picks one of four levels at once, and every row below it can then be changed by itself. **High** is what the game comes with.

| | Low | Medium | High | Ultra |
| --- | --- | --- | --- | --- |
| Render scale | 75 % | 100 % | 100 % | 150 % |
| Edge smoothing | SMAA | MSAA 2x | MSAA 4x | MSAA 4x |
| Texture filtering | 4x | 8x | 16x | 16x |
| Shadows | Low | Medium | High | Ultra |
| Contact shading | Off | Standard | Standard | Fine |
| Scenery detail and distance | Low | Medium | High | Ultra |
| Cloud shadows, wind and glitter | Off | On | On | On |
| Glow | On | On | On | On |
| Soft background in talks | Off | Off | On | On |

## Fighting in battle mode

- **Aim.** Attacks go for the target locked on to, or else for whoever is nearest, with a preference for where you push, and close the gap by themselves. Locking on also turns the camera to keep the target ahead. Its name and health stand at the top right.
- **Combos.** Attack again and again: three blows on the ground or in the air, then a finisher that launches or slams. The first blow becomes a dash at a target that is far away and a rising cut at one overhead, and the finisher becomes a sweep all around when three or more others stand close. The guard button during a ground combo, with no direction pushed, cuts the target skyward, to be followed with a jump, and during an air combo it sweeps around. A press shortly before a move ends is remembered.
- **Other tools.** With the knife, the pole or the mallet your hero fights as in the story: each has chains, a reach and a step aside of its own.
- **Guard and counter.** Hold guard while standing to stop blows from the front. Each wears down the guard gauge above your health, and the blow that empties it breaks the guard, lands and leaves you reeling until part of it has mended. A guard raised just before the blow costs nothing, throws back whoever struck and returns shots. Attack right after a blow was stopped for a counter that sweeps everyone near away. Some attacks cannot be guarded.
- **Sprint.** With nobody near to fight, nobody locked on to and no blow in the last few seconds, Shift while running sprints instead of dodging. The right mouse button dodges everywhere.
- **Dodge.** Guard while running rolls, and nothing touches you for most of the roll. There is a rest of half a second before the next one. In the air the same button slides once per jump.
- **When thrown.** In the air after a blow, jump to catch yourself or attack to dash back at whoever struck you.
- **Reaction commands.** When a prompt appears above the command menu, the reaction button answers what a monster is doing: **Vault** over a charging Lancer to strike its back, **Topple** a Bulwark that slams or rolls so that it lies helpless, **Rebound** to send bolts back at whoever sent them, and **Clash** to meet the Regent's dash blade on blade.
- **Magic.** Six spells cost magic: **Flare** burns in a ring around you, **Frost** sends a shard that pierces, **Volt** strikes the target's place from above, **Mend** spends all the magic left and restores three fifths of your health, **Pull** draws monsters into a vortex, and **Mirror** raises a dome that swallows blows and bursts with what it took. When the gauge is empty it refills by itself in ten seconds, and nothing can be cast until then. Magic orbs shorten the wait and an Ether ends it.
- **Surge and forms.** Blows of the plain form fill the Surge gauge, finishers twice as much, and so do gold orbs. Three of its four bars buy a form for 25 seconds; taking it restores health and magic and throws back everyone near. **Ember** fights with two blades in longer chains, hits harder and takes less, but cannot cast. **Tide** puts the blade away, turns every attack into shots that seek their target, and casts for less with more effect. Gold orbs lengthen a form, and **Revert** ends it early.
- **Items.** Tonics restore health and Ethers fill the magic gauge. Everyone has three and two of them against monsters, and fewer against each other.
- **Orbs.** Fallen monsters leave green orbs for health, blue for magic and gold for surge, which fly to a player who comes near.
- **Do not juggle the boss forever.** Struck too often while he is helpless, he bursts free, and that burst cannot be guarded.
- **On screen.** Top left: the best players and you, with their scores, or the teams, or the bouts being fought. Top middle: the round or the time left, and in a bout both sides with their health. Top right: the target. Bottom left: the command menu, with the reaction command above it while one is on offer. Bottom right: the guard while it is raised or worn, health, magic with the time until it refills, the Surge gauge or the time left of a form, and the items. Rivals nearby carry their health above their heads, and teammates and opponents wear the color of their team.

## Launch options

Options for the game come after `--`, for example `LingeringSky.x86_64 -- --join=192.168.1.20`.

| Option | Effect |
| --- | --- |
| `--story=<1 to 3>` | Goes on with a journey at once, the first unless a number is given |
| `--host` | Hosts a match and plays in it at once |
| `--battle=<kind>` | The kind of battle a hosted match begins with: `rounds`, `freeforall`, `teams` or `tournament` |
| `--join=<address[:port]>` | Joins a match at once |
| `--server` | Only hosts, without a player |
| `--port=<number>` | The port to host on |
| `--name=<text>` | The name of the player, or of the match of a dedicated server |
| `--look=<code>` | What the player's hero looks like, as the settings file keeps it, instead of the one it has. A new journey begins with it as far as a new hero may wear it |
| `--seed=<number>` | What the random draws of the match start from, instead of a number picked by chance |
| `--quality=<level>` | Draws the picture at `low`, `medium`, `high` or `ultra` whatever the settings say |

## Dedicated server

Run the game without a window as `LingeringSky.x86_64 --headless -- --server --port=27972`. Everyone, including you, then joins as a player, and the first to enter leads and sets the rules. When the leader leaves, the player who has been there longest leads, and the server goes back to its lobby when the last player has left.
