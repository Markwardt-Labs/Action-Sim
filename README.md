[![Release](https://img.shields.io/github/v/release/Markwardt-Labs/Action-Sim)](https://github.com/Markwardt-Labs/Action-Sim/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Build](https://github.com/Markwardt-Labs/Action-Sim/actions/workflows/build.yml/badge.svg)](https://github.com/Markwardt-Labs/Action-Sim/actions/workflows/build.yml)
[![Coverage](.github/badges/badge_linecoverage.svg)](https://github.com/Markwardt-Labs/Action-Sim/actions/workflows/build.yml)

# Lingering Sky

An online cooperative action RPG, built with Godot 4.7.2 and C#. Every player makes a hero of their own: body, face, eyes, skin, hair or headwear, outfit, and the color of each part.

- **Story mode** is an adventure for one to three players. Its first chapter begins in Lullmere, a sleepy town by a lake where a train has been due out tomorrow for as long as anyone can say, and ends with that train leaving its rails. Do the morning's chores, play at tipping, look into corners, and learn to fight with a reed knife, a punt pole or a boat mallet on the evening something comes through the sky.
- **Battle mode** is for up to 32 players in arenas above the clouds: every player for themselves, team against team, a tournament down to one champion, or everyone together against waves of monsters and a boss. Lock on to a target, chain ground and air combos into finishers, guard and counter, dodge, cast six spells from a command menu, answer a monster's attack with a reaction command and spend the Surge gauge on the Ember and Tide forms. Heroes bring what they found in the story, and still meet as equals.

One player hosts and the others join over UDP, with protobuf messages, on the local network or by address. The game is an original one in the manner of the lock-on action RPGs of the consoles: its heroes, townsfolk, monsters, places, display, sounds and music are made here, sculpted, painted and synthesized in code. Released builds include the third-party software and fonts listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt), and [Assets/README.md](Assets/README.md) names the sources of the animations and fonts.

## Requirements

- Windows 10 or 11, 64-bit, or Linux, x86-64 (glibc-based distro), with graphics that support Vulkan. No separate .NET runtime install is needed.
- To host for players outside your own network: UDP port 27972 (or the one you choose) forwarded to the host.

## Installing

Download the `.zip` for your platform from the latest [Release](https://github.com/Markwardt-Labs/Action-Sim/releases/latest) and extract the whole of it. The executable needs the files and folders beside it.

- **Windows** - extract `Markwardt.LingeringSky-windows.zip` and run `Markwardt.LingeringSky.exe`.
- **Linux** - extract `Markwardt.LingeringSky-linux.zip`, mark the program executable if needed (`chmod +x Markwardt.LingeringSky.x86_64`), and run it.

## Documentation

| File | Covers |
| --- | --- |
| [Docs/Usage.md](Docs/Usage.md) | Player guide: the story, hosting, joining, controls, how fighting and matches work, launch options, dedicated server |
| [Docs/Game/](Docs/Game) | Game design, including what is planned and not built yet |
| [Docs/Architecture.md](Docs/Architecture.md) | Design decisions and their reasons |
| [Docs/Project.md](Docs/Project.md) | Repository tooling: scripts, running from source, scripted scenarios, publishing, CI |
| [Docs/Components/](Docs/Components) | One file per complex internal component: networking, combat, matches, story, places, presentation, characters, animation, interface, audio |
