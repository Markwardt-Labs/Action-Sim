[![Release](https://img.shields.io/github/v/release/Markwardt-Labs/Action-Sim)](https://github.com/Markwardt-Labs/Action-Sim/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Build](https://github.com/Markwardt-Labs/Action-Sim/actions/workflows/build.yml/badge.svg)](https://github.com/Markwardt-Labs/Action-Sim/actions/workflows/build.yml)
[![Coverage](.github/badges/badge_linecoverage.svg)](https://github.com/Markwardt-Labs/Action-Sim/actions/workflows/build.yml)

# Action Sim

An action RPG brawl for up to four players, built with Godot 4.7.2 and C#. Every player is a Warden with a broad blade on a plaza above the clouds: lock on to a target, chain ground and air combos into finishers, guard and counter, dodge, cast six spells from a command menu, answer a monster's attack with a reaction command and spend the Surge gauge on the Ember and Tide forms. Monsters come in waves that are drawn anew for every match and end with a boss, and all the while the players can strike each other for a place on the scoreboard. One player hosts and the others join over UDP, with protobuf messages, on the local network or by address. The game is an original one in the manner of the lock-on action RPGs of the consoles: its heroes, monsters, plaza, display, sounds and music are made here, sculpted, painted and synthesized in code. Every player makes a hero of their own: body, face, eyes, skin, hair or headwear, outfit, and the color of each part. Released builds include the third-party software and fonts listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt), and [Assets/README.md](Assets/README.md) names the sources of the animations and fonts.

## Requirements

- Windows 10 or 11, 64-bit, or Linux, x86-64 (glibc-based distro), with graphics that support Vulkan. No separate .NET runtime install is needed.
- To host for players outside your own network: UDP port 27972 (or the one you choose) forwarded to the host.

## Installing

Download the `.zip` for your platform from the latest [Release](https://github.com/Markwardt-Labs/Action-Sim/releases/latest) and extract the whole of it. The executable needs the files and folders beside it.

- **Windows** - extract `Markwardt.ActionSim-windows.zip` and run `Markwardt.ActionSim.exe`.
- **Linux** - extract `Markwardt.ActionSim-linux.zip`, mark the program executable if needed (`chmod +x Markwardt.ActionSim.x86_64`), and run it.

## Documentation

| File | Covers |
| --- | --- |
| [Docs/Usage.md](Docs/Usage.md) | Player guide: hosting, joining, controls, how fighting and matches work, launch options, dedicated server |
| [Docs/Game/](Docs/Game) | Game design, including what is planned and not built yet |
| [Docs/Architecture.md](Docs/Architecture.md) | Design decisions and their reasons |
| [Docs/Project.md](Docs/Project.md) | Repository tooling: scripts, running from source, scripted scenarios, publishing, CI |
| [Docs/Components/](Docs/Components) | One file per complex internal component: networking, combat, matches, presentation, characters, animation, interface, audio |
