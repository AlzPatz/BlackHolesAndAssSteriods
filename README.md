# Black Holes And Ass Steriods

A port of Black Holes And Ass Steriods (2007–08, XNA 2.0, PC + Xbox 360), an asteroids-style sandbox around black holes, to a C# app on Yak2D with audio through MiniAudioEx.

- `legacy/` — the original "To Dan" (April 2008) release source, flattened. Only swear words in comments were stripped; signing keys and build output were left out.
- `assets/textures/` — every texture converted from the original DDS/BMP to 32-bit RGBA PNG, same base names. `Ship.png` is from `Ship.dds` (the one the content project compiled); `Ship_bmp_unused.png` is the unused `Ship.bmp`.
- `assets/audio/` — the original PCM WAVs (BG and IM are the music tracks).

## What it is

A 2007–08 XNA sandbox: you fly a ship around the screen, shoot asteroids, and add and remove black holes whose gravity pulls on everything, ship included.

## Screenshots

| | |
|---|---|
| ![Title menu](docs/screenshots/01-menu.png)<br>The original title menu art (unchanged) | ![Ship firing](docs/screenshots/02-firing.png)<br>The ship firing a stream of bullets across the field |
| ![Bullets and asteroid explosion](docs/screenshots/03-bullets-explosion.png)<br>A line of bullets ending in an asteroid explosion | ![Black holes](docs/screenshots/04-black-holes.png)<br>Three black holes pulling in debris |
| ![Detonate all](docs/screenshots/05-detonate-all.png)<br>Detonate all (End): every asteroid goes at once | ![Nebula background](docs/screenshots/06-nebula.png)<br>F3 on: the radial-blurred nebula behind a firefight |

### More gameplay

Captured from scripted play. The capture build fires three times faster than the game (30 shots a second instead of 10) so the bullet streams show up at this size; the game itself is unchanged.

| | | |
|---|---|---|
| ![Gameplay](docs/screenshots/01-play.png) | ![Gameplay](docs/screenshots/02-play.png) | ![Gameplay](docs/screenshots/03-play.png) |
| ![Gameplay](docs/screenshots/04-play.png) | ![Gameplay, nebula on](docs/screenshots/05-play.png) | ![Gameplay, nebula on](docs/screenshots/06-play.png) |
| ![Gameplay, nebula on](docs/screenshots/07-play.png) | ![Gameplay, nebula on](docs/screenshots/08-play.png) | ![Gameplay, nebula on](docs/screenshots/09-play.png) |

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
