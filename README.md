# Black Holes And Ass Steriods

A port of Black Holes And Ass Steriods (2007–08, XNA 2.0, PC + Xbox 360), an asteroids-style sandbox around black holes, to a C# app on Yak2D with audio through MiniAudioEx.

- `legacy/` — the original "To Dan" (April 2008) release source, flattened. Only swear words in comments were stripped; signing keys and build output were left out.
- `assets/textures/` — every texture converted from the original DDS/BMP to 32-bit RGBA PNG, same base names. `Ship.png` is from `Ship.dds` (the one the content project compiled); `Ship_bmp_unused.png` is the unused `Ship.bmp`.
- `assets/audio/` — the original PCM WAVs (BG and IM are the music tracks).

## What it is

A 2007–08 XNA sandbox: you fly a ship around the screen, shoot asteroids, and add and remove black holes whose gravity pulls on everything, ship included.

## Controls

From `InputMap.Bindings` in `src/BlackHolesAndAssSteriods/Input/InputMap.cs`.

| Action | Keyboard | Pad |
|---|---|---|
| Start | Enter | Start |
| Exit | Esc | Back |
| Fullscreen | F11, F1 or Alt+Enter | keyboard only |
| Spin | Left / Right | left stick X beyond 0.3 |
| Thrust | Up | left stick Y above 0.2 |
| Fire | Space | A |
| Add black hole | `+` | D-pad Up |
| Remove black hole | `-` | D-pad Down |
| Asteroid target up / down | PageUp / PageDown | D-pad Right / Left |
| Asteroid target zero | Home | keyboard only |
| Detonate all | End | Y |
| Control assist | F2 | left stick click |
| Nebula background | **F3** | right stick click |

Launch options (`Program.cs`): `--sprite-test` shows the sprite test view; `--capture <dir> --frames N` runs N fixed steps with idle input and writes PNG frames to `<dir>`.

## Build, test, publish

```
dotnet build BlackHolesAndAssSteriods.slnx -p:NuGetAudit=false
dotnet test BlackHolesAndAssSteriods.slnx -p:NuGetAudit=false
bash packaging/publish.sh [outdir]
```

`publish.sh` builds a framework-dependent release (no RuntimeIdentifier; the machine needs the .NET 10 runtime) into `dist/black-holes-and-ass-steriods` by default. It refuses `/`, `$HOME` and any non-empty folder that lacks its `.bhas-release` marker. From the publish folder:

- `./black-holes-and-ass-steriods` starts the game.
- `./install-desktop.sh` adds a menu entry for the current user (`~/.local/share/applications/black-holes-and-ass-steriods.desktop`, no root).

With no audio device the game runs silently: `SoundManager` falls back to `SilentSoundBackend`.

## `legacy/`

The preserved original source, kept for reference only. It is not part of the solution and is not built.

## Deliberate deviations from the original

- **Menu-Esc crash fix** (`GravityWell.cs`, Update): on Esc/Back the original stopped `BackgroundMusic`, which is still null on the menu; the port stops all sound instead.
- **F1 single toggle**: the original called ToggleFullScreen on every frame F1 was held (`legacy/GravityWell.cs` 1038-1044); the port toggles once per press (`InputKind.Press` on ToggleFullscreen; test `F1HeldAcrossStepsTogglesOnce`).
- **r=0 gravity guard** (`Sim/Simulation.cs`): at r == 0 the original divides by zero and the body's velocity becomes NaN; the port skips that hole's pull on that body.
- **Asteroid-collision /n.X guard** (`Sim/Simulation.cs`): the original divided by `UnitDistance.X`, which is NaN or infinite on an exactly vertical contact or coincident centres; the port uses |c1 − c2| (equal to the original whenever n.X != 0) and skips pairs whose centres coincide.
- **Single seeded RNG** (`Sim/Simulation.cs`, `Sim/BlackHole.cs`): the original built its own unseeded generators; every roll in the port comes from the game's one seeded Random.
- **Thrusters loop** (`GravityWell.cs`, `Audio/SoundSettings.cs`): the original re-cued the thrusters sound every update; the port plays one looping voice while Up is held.
- **Letterboxed resizable window** (`YakHost.cs`, `Letterbox.cs`): the 1024x768 virtual surface is letterboxed into a resizable window.
