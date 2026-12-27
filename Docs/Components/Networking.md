# Networking

`GameServer` and `ServerRunner` on the host, `GameClient`, `ClientClock`, `ClientPrediction`, `FrameBuffer` and `ServerTimeline` on the client, and the codecs between them carry the fight over UDP. Every datagram is one `ClientPacket` or `ServerPacket` of `action.proto`.

## Joining and finding

A `JoinRequest` without a valid token is answered with a `Challenge`, whose token is a keyed hash of the sender's address. Only a client that receives at the address it claims can return it, and the host remembers nothing until then, so forged requests cost it no memory and send nothing worth mentioning to a victim. The request also carries the version, and a different one is refused, as is one more than there is room for (32 in a match, three in a story). What the player's hero looks like comes with it as a few bytes, which the host cuts or fills to their length and hands on in the roster unread: every number means something to whoever shows the hero. A guest without a hero says so, and makes one after joining. It brings along what the hero owns (`HeroRecord`), which the host cuts to what the rules allow. The accepted player gets a random session number that has to be in every later packet. The client asks again every 0.3 seconds until it is answered, and the host answers a repeated request the same way, since its answer may have been lost.

`Matchmaker` opens every socket of the game: the host's, a client's and that of `LanBrowser`, so whatever stands in for it decides what reaches the network. The browser asks the addresses it is given, which in the game are the broadcast address and the loopback, once a second with a `Discover`, which a host answers with its name, players and the kind of battle and whether it is under way, or the part of the story and whether its party still gathers; a host on this machine, which answers both, is listed once. The question is padded to the length of the answer, so that a host cannot be used to multiply traffic at a forged address. A host that stays silent for 3.5 seconds leaves the list.

## Snapshots

Every second tick the host captures a `WorldFrame`, in which each entity (the match or the story, the bouts of a tournament, players, monsters, projectiles, zones, orbs, townsfolk, things to use) is an array of integers written by its state's `Pass`: positions on a grid of 1/128 meter, angles in 4096 steps of a turn. Each player is sent the difference to the last frame that player confirmed, as a 64-bit mask of changed fields and one signed variable length integer for each, plus the entities that are gone. A player without a usable confirmed frame, such as a new one or one silent for longer than the three seconds of frames the host keeps, gets the difference to nothing.

With more than eight players in a match, `PeerView` picks what each of them is told: players and monsters farther than 17 meters are taken from the frame before two times out of three, at different ticks for each, so that they cost nothing in the difference, and events beyond 26 meters are left out unless they concern the player or everyone. The center is whoever the player follows while they watch. Since every player then knows a frame of their own, `PeerView` also keeps what it told, and differences are made against that. A full lobby comes to less than 24 kilobytes a second for each player.

In a story, `PeerView` tells a player of the people who only live in the town while they are within 95 meters, and goes on until 103, so that nobody at the edge comes and goes. Those beyond 40 meters are taken from the frame before five times out of six, and `WorldView` lets them glide from one word to the next. By day they come to about two to three kilobytes a second for each player, and to five at the fair, when all 48 are out. Everybody and everything else in a story is always told, since a party is three at most.

The fields after `MarkPrivate` (velocity, buffered input, combo step, items and the like) only go to the owner of a player. A packet longer than 1200 bytes is split into fragments, since longer datagrams would be split by the network and lost as a whole more often.

## What must arrive

Events, the roster of names and looks, and what a player asks for (the rules and the start of a battle, a team, an answer in the story, another tool, charm or clothes, whether it can see the place yet, what its hero is to look like, and whether that hero is ready) have no channel of their own. The host keeps each player's unconfirmed events and puts up to 48 of them into every snapshot, with their age in ticks, until an input packet confirms their number; the roster is repeated while the player's confirmed version is behind; a client repeats its commands until a snapshot confirms the newest. Nothing waits for anything else, so a lost packet delays only what it carried.

## Inputs and the client's clock

The client runs ahead of the host by just enough that its input for a tick arrives shortly before the host simulates that tick. The host reports in every snapshot how early the newest input came, and `ClientClock` runs up to 12 percent faster or 25 percent slower to hold a lead of 3 to 12 ticks, more on an unsteady connection: a lead that is too great is given up faster, since it makes everything the player does count late. A packet goes out with every tick and repeats all inputs not yet simulated, up to 16, in columns of differences, so single losses go unnoticed. If an input is still missing in time, the host goes on as if the last one were held, without giving its command from the menu again.

A frame that takes long leaves ticks behind that can no longer reach the host in time. The client knows from the reported lead how many, and plays those with the input before them instead of a new one, exactly as the host did, so that a stutter costs no correction and a button pressed during it counts for the first tick that can still arrive.

The clock runs on real time (`FrameClock`) rather than on the engine's frame time, which the engine caps after a long frame. No change of pace mends a clock that is far off soon enough, so a clock more than 20 ticks from where the host's own time puts it is set there at once, when three snapshots in a row agree. That place is the tick of a snapshot read without delay, plus the way there and back and the wanted lead.

## Prediction and correction

`ClientPrediction` keeps the integers it predicted for every tick. When the host's integers for a tick are the same, nothing happens. Otherwise it takes the host's state, repeats the later inputs, and lets the visible difference fade within a fraction of a second. A difference of more than 4 meters is a blow that threw the player or a return after a fall and is shown at once. A snapshot from beyond the last predicted tick, which a long frame leaves behind, is taken as it is and predicted on from there.

The other bodies, which the own hero collides with and lunges at, are only known as of the newest snapshot, some ticks before the tick being predicted. `BodyReader` works out how each one moved between the last two snapshots and `ClientPrediction.Others` moves it on by that, for a quarter of a second at most and never through the floor, to where it was one tick before the tick predicted, because that is what the host shows its own motors. Without it, whoever runs at a monster that walks aims at where it no longer is and is corrected with every snapshot. Two players who run into each other give way by half of their overlap each, since both motors run in the same tick without seeing the other move.

What cannot be predicted still costs corrections: a blow that lands on the player, a target thrown by the player's own hit, the wear of the player's guard, and the start of a round.

## The time others are shown at

`ServerTimeline` shows everything but the own hero 4 to 14 ticks behind the newest snapshot, more on an unsteady connection, so that there are always two frames to blend between. Events about the own hero are shown as soon as they are known; all others are held back until the shown time reaches them, so that a hit appears together with the body it strikes.

## Ending

A client that leaves says so three times, a host that closes tells every player, and either end gives up on a silent other end after 12 seconds. Malformed packets, wrong sessions and impossible values are dropped or cut to their limits without an answer.
