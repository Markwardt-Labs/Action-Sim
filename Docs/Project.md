# Project

Documentation for this repository's own tooling and workflow.

## Requirements

Godot 4.7.2 (.NET build) as `godot` on the path, the .NET 10 SDK, and Git LFS. Models, fonts, images, audio and archives are stored in LFS (the patterns are in `.gitattributes`); without it a clone holds small pointer files in their place and the import fails. Run `git lfs install` before cloning, or `git lfs install && git lfs pull` in an existing clone.

## Layout

The game is a single project, `LingeringSky.csproj`, at the root beside its solution file (so `dotnet format` must be given the project): code in `Source/`, tests in `Tests/` (compiled in Debug builds only), the main scene in `Scenes/`, shaders in `Shaders/`, and the animation libraries and fonts in `Assets/`, which has its own `README.md`. The messages in `Source/Networking/Protocol/action.proto` are turned into C# by the build.

## Scripts

`Scripts/` holds file-based C# apps, run from the root with `dotnet run --file Scripts/<Name>.cs` (without `--file`, `dotnet run` runs the game project instead).

- `Scripts/Run.cs` - builds, imports the assets and starts the game.
- `Scripts/Reimport.cs` - clears Godot's imported assets and shader caches and imports again.
- `Scripts/Publish.cs` - cuts a release (see Publishing below). A manual, human-only action; needs the `gh` command line tool.

## Trying multiplayer on one machine

Start one game with `godot --path . -- --host` and another with `godot --path . -- --join=127.0.0.1`. Both share the same settings file; give the second one a separate one by setting `XDG_DATA_HOME` to another folder. A host without a window is `godot --path . --headless -- --server`.

## Tests

The tests are compiled into the game and run inside Godot: `godot --path . --headless --run-tests --quit-on-finish`, or `--run-tests=<Suite>` for one suite. Those in `Tests/Unit/` open no socket. `TestWorld` steps a world by hand, with a match or a journey in it; `TestGame` runs a host and its clients over a `SimulatedNetwork` that can delay, lose, repeat and reorder; and the screens are built for real from `Backstage`, played through `SceneDriver` (keys, mouse and gamepad as the engine delivers them) and read back through `RecordingUi`, with `SimulatedMatchmaker` in place of the real one. `Playhouse` sets up all of that for the display over a running game. `MeshProbe` and `PaintProbe` measure what the bodies are made of: whether one can look into a mesh, what passes through what, and which color each corner of it shows. Those in `Tests/Integration/` use real sockets on the loopback, with `LocalMatchmaker` keeping the search for matches on this machine.

Coverage counts everything but the generated code and the types that no test may run: `SettingsStore` and `JourneyStore`, which are the player's own files, and `AutoPilot` with what it takes pictures of places and props with, which need a renderer.

## Scripted scenarios

`AutoPilot` plays the game by itself and writes pictures, which shows on a virtual display what a change looks like: `xvfb-run -a -s "-screen 0 1600x900x24" godot --audio-driver Dummy --path . -- --auto=<scenario> --out=<folder>`. Without `--out` the pictures go to `user://shots`.

- `menu` - the loading screen, the title screen as the camera comes down, then each of its modes and every page of it, those of the settings included, with a second match hosted beside it so that the list of matches is not empty.
- `pages` - the pages of the hero, early in the story and at its end.
- `icons` - every icon in two sizes on one picture.
- `dev` - the dev mode switch, the menu of a story with it, and the part that a skip leads to.
- `fitting` - a new journey from the page its hero is made on: every basic outfit, two friends who join, the lock in and the first pictures of the story, then somebody who joins a story under way without a hero.
- `gallery` - heroes of chance in the middle of a few actions and forms, one of them struck and with its eyes shut, then rows that stand still to be compared, each from the front and from behind: both bodies, every outfit, every way to wear the hair and every face, the last two also with the heads close up.
- `heads` - the head of every way to wear the hair on the body it is made for, turned from the front to the back, and each again from above and from below. `--only=<part of a name>` takes a few of them.
- `sway` - every outfit on the body it is made for as strips of film that show how its cloth and hair swing: at a run, stopping, jumping, turning on the spot and thrown on its back. `--only=<part of a name>` takes a few of them.
- `portrait` - one look (`--look`) on a man and a woman: with the arms out the way bodies are built, at ease from all sides, their heads from close by, and the blade.
- `moves` - a strip of film of every move of the hero and of everything else it does (a guard held and broken and a sprint among them), from the side and from the front, then the hilt of the blade by itself from all sides.
- `monsters` - every kind of monster at rest and in the middle of an attack, then strips of film of how those with a skeleton walk, attack and are struck. `--foe=<EnemyKind>` keeps to one.
- `match` - hosts a match that bots play: one of them is shown, and up to 31 more (`--bots=<number>`) join over the loopback as players of their own. `--battle=<rounds, freeforall, teams or tournament>` names the kind of battle, monster rounds unless given, and `--sides=<number>` the number of teams, or of fighters on each side in a tournament. Pictures the lobby and its rules, the fight at intervals, every round or stage of a tournament once with the board of scores, and the results, and ends by reporting the phase and round reached, the ping, and how often and how far the host corrected the shown player. `--seconds=<number>` sets how long it plays (40 unless given; all six rounds take about six and a half minutes with three bots).
- `tools` - the three tools of the story from close by, then each in a hero's hands: standing, running, holding off a blow, stepping aside, building up a swing, in every move and through a whole combo, as strips of film.
- `folk` - everybody in the story side by side, the things they use, and everything they can be busy with as strips of film.
- `duel` - one creature (`--foe=<EnemyKind>`, the Magpie unless named) against a hero with nothing but a blade and a block, with a picture every second.
- `guard` - a hero in the lobby holds its guard under blow after blow until it breaks, and then sprints, with the camera and the display of a match.
- `magic` - one bot goes through both forms and all six spells at the training post of the lobby, with a picture of each.
- `story` - a scripted hero plays the story through a real client, from the part named by `--beat=<StoryBeat>` on (the first unless given), with the tool named by `--tool=<Knife, Pole or Mallet>`. `--bots=<0 to 2>` adds friends over the loopback and `--seconds=<number>` sets how long it plays. It watches every drama to its end. Pictures every part, talk, take and shot, and a few seconds of everything between. It reads and writes no journey of the player's.
- `dramas` - every drama of the story by itself, with a picture of each of its takes and one of what comes after it. `--name=<beginning of a TalkId>` takes a few of them, more than one with commas between, and `--bots=<0 to 2>` adds friends.
- `choice` - the choice of a tool after the breach, with a friend who takes their time: the cards from where the hero stands first, before each tool, with one in hand, and from farther off.
- `places` - every place of the story from good viewpoints, at several hours, moods and signs, and what the camera sees on every course it takes by itself, with the draw calls, triangles and milliseconds each picture costs and how long each place took to build. `--name=<beginning>` takes only the pictures whose names begin with it, such as `town_`, `planks_`, `rise_`, `shot_` or `room_`, which looks into every room from its corners. `--name=break_` plays the airship breaking through the sky tick by tick, with a picture every four ticks around the moment it does, and `--name=rails_` the train running off the end of the rails and out of the world.
- `pieces` - every set piece and every prop in all its stages on a neutral ground, the large ones from several sides with a hero for scale, and strips of film of what moves. `--name=<beginning>` as above.
- `map` - the ground of every place from above, as the simulation knows it.
- `join` - joins the match at `--join=<address>` with a bot and pictures what it sees, which checks a host in another process, such as a dedicated server.

`--port`, `--seed`, `--name` and `--look` apply to the scenarios as they do to a match. They draw at `--quality`, High unless given, whatever the settings say. The frame rate on a virtual display is limited by copying the picture, not by the game.

## Publishing

Run `Scripts/Publish.cs` locally to cut a release:

1. It prompts for the version to publish (e.g. `1.2.3`).
2. It creates the GitHub Release (and its underlying tag) for that version locally via `gh release create` - done locally because a repo ruleset blocks the default `GITHUB_TOKEN` from creating tags.
3. It dispatches `build.yml`'s `workflow_dispatch` trigger with the version as input. The workflow verifies the dispatcher has Admin permission on the repo, refuses to run from anything but `main`, exports and zips Windows and Linux builds via Godot's own export system, adds `LICENSE` and `THIRD-PARTY-NOTICES.txt` to each, and uploads them as release assets.
4. It waits for that run to finish, rolling the release/tag back if the workflow fails, so a failed publish never leaves one behind. If it can't confirm the run happened at all, it leaves the release in place instead, rather than risk deleting one that's still running.

The export presets are in `export_presets.cfg`.

## Workflows

- `.github/workflows/codeql.yml` - CodeQL security analysis of the C# on every push/PR to `main` and weekly.
- `.github/workflows/build.yml` - on every push/PR to `main`, builds in locked mode and in the `ExportRelease` configuration, verifies formatting (`dotnet format LingeringSky.csproj --verify-no-changes`, never applies fixes), and runs the test suite, built optimized so that it finishes in time on CI's four cores, inside Godot under coverlet, which only notes whether a line was run (`--single-hit`), since the threads that paint the bodies would queue up for its counters otherwise; its `publish` job (see Publishing above) only runs on `workflow_dispatch`, gated on the dispatcher having Admin permission on the repo and the run being on `main`. LFS files are kept in the Actions cache and only what it lacks is downloaded, since downloads count against the repository owner's monthly LFS quota. Both jobs install .NET 10 into a private `DOTNET_INSTALL_DIR`, so that Godot cannot roll forward to a newer runtime shipped with the runner image.

## Local exports

Exporting from a local checkout (`godot --headless --export-release "Linux" Build/Linux/LingeringSky.x86_64`, with the export templates of the same Godot version installed) restores the smaller `ExportRelease` package set over `packages.lock.json`. Discard that change before committing; the publish job is unaffected, since it exports from a fresh checkout.
