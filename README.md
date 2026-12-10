# Weather Simulation - Dalil El-Gew

An animated, interactive 2D simulation of Egyptian weather, written in **C# with OpenGL 3.3 (OpenTK 4)**.
Final project of **Computer Graphics (IT381)**, Faculty of Computers and Information, Minia University, academic year 2026-2027.

- Supervisor: Dr. Rehab Emad El-Din
- Teaching assistant: Dr. Marco Edwer
- Team *Dalil El-Gew*: Antonios Mohsen Khalaf, Eslam Bhaa Elbakry

| Desert (Nile valley) | Sea | City at night |
|---|---|---|
| ![Desert](docs/desert.jpg) | ![Sea](docs/sea.jpg) | ![City](docs/city.jpg) |

## What it is

One shared weather system drives three switchable places:

- **Desert:** pyramids, the Nile with a felucca, palm trees and dunes, with water reflections.
- **Sea:** three layers of animated waves, a sailboat that rides the waves, a lighthouse with a sweeping beam, seagulls.
- **City:** a skyline whose windows light up at night, a mosque, a church, a suspension bridge with cars, street lights.

Weather: sunny, scattered clouds, rain, thunderstorm with lightning and thunder, and a *khamsin* sandstorm that turns the sky orange.
There is a smooth day/night cycle, wind, procedural sound, and an icon panel that shows the current state.

## How to run

**Requirements:** Windows 10/11 (64-bit), a graphics card and driver with OpenGL 3.3, and the .NET SDK or runtime that matches `TargetFramework` in `WeatherSimulation/WeatherSimulation.csproj` (NAudio 3 needs .NET 9 or newer).

1. Open `WeatherSimulation.slnx` in Visual Studio 2026. NuGet packages restore automatically.
2. Choose the **Release** configuration and press **F5** (or Ctrl+F5).

From a terminal, in the folder that contains the `.csproj`:

```
dotnet run -c Release
```

Sound uses the Windows audio device. If there is none, the program prints "Audio disabled" and runs silently.

## Controls

| Input | Action |
|---|---|
| **1 / 2 / 3 / 4 / 5** | Sunny / Scattered clouds / Rain / Thunderstorm / Khamsin sandstorm |
| **6 / 7 / 8** | Desert / Sea / City |
| **D / N** | Day / Night (smooth transition) |
| **Left / Right arrow** | Wind: steps of 0.5 from -1 (left) to +1 (right) |
| **Space** | Pause |
| **M** | Mute / unmute |
| **H** | Hide / show the icon panel |
| **Esc** | Close |
| **Left click** on empty sky | Lightning strikes there (thunder follows) |
| **Left drag** on the sun, moon or a cloud | Move it |
| **Right click** | Add a cloud (up to 8 added clouds per place) |

The window can be resized. The title shows the place, the weather, PAUSED / MUTED and the FPS.

The icon panel (top-left) shows, from left to right: weather, day or night, wind direction and strength, place, pause, sound.

## How the requirements are met

| Requirement | How and where |
|---|---|
| At least 4 primitive types | All 7 are on screen. **Points:** stars, sand, windows, bridge lamps. **Lines:** rain, bridge hangers, lane dashes. **Line Strip:** lightning, bridge cable, wave crests. **Line Loop:** rings on the crosses and the minaret, panel border. **Triangles:** most buildings, boats, cars. **Triangle Strip:** sky, river, dunes, waves. **Triangle Fan:** circles, rock, panel. |
| Own Line, Circle and Ellipse functions | `ShapeFactory.cs`: midpoint line, circle (first octant mirrored) and ellipse (regions 1 and 2) on a virtual integer grid, converted back to world units. Used for the sun and moon, domes, car wheels, the rings on the crosses and more. |
| Vertex colors, vertex and fragment shader | `Shaders/basic.vert`, `Shaders/basic.frag`; vertex = position (x, y) + color (r, g, b, a). |
| At least 4 transformations as matrices in the vertex shader | Translation, rotation, scaling, shearing and reflection, all `mat4` uniforms (`uModel`, `uWorld`, `uProjection`). Examples: palms shear in the wind, the sun and the lighthouse beam scale, boats rotate with the waves, `WaterReflection` mirrors objects around a waterline, cars and boats flip with a negative scale. |
| Time-based animation | Everything uses `deltaTime` (`Game.cs`); weather changes blend with `1 - e^(-k * deltaTime)`. |
| At least 3 keyboard or mouse controls | See the controls table: 11 inputs. |
| At least 6 scene objects, 3 moving at different speeds | Sun, moon, clouds, pyramids, river, boats, palms, buildings, cars and more. Clouds, boats, cars, seagulls, waves and rain all move at their own speeds. |
| Code split into classes with comments | See the project structure below. |
| At least 2 original features | Khamsin sandstorm; water reflections; plus windows that light up group by group, a lighthouse beam, procedural sound synced to lightning, seagulls with two-level wing animation, picking and dragging with the mouse. |
| Relative paths | Shaders are loaded relative to the program folder (`AppContext.BaseDirectory`); there are no other asset files. |

Extra features: particle system (rain, sand), alpha blending (clouds, haze, glow), smooth day/night, window resize, hierarchical animation (seagull: body, wing, wing tip), mouse picking, procedural sound, icon panel.

## Project structure

```
WeatherSimulation.slnx
WeatherSimulation/
  Program.cs            starts the game window
  Game.cs               window, game loop, deltaTime, keyboard and mouse input
  Shader.cs             loads, compiles and links the shaders; uniform setters
  Mesh.cs               vertex array / buffer wrapper, draw calls
  MeshBuilder.cs        builds vertex arrays (add vertices, trapezoids)
  ShapeFactory.cs       own midpoint line, circle and ellipse
  Shaders/              basic.vert, basic.frag
  Weather/              WeatherProfile, WeatherManager (weather, day/night, wind)
  Locations/            Location (base), LocationManager, Desert/Sea/CityLocation
  Scene/                SceneObject (base) and all objects:
                        sky: Sky, Stars, Sun, Moon, Cloud
                        weather: Rain, Sandstorm, Lightning
                        desert: Pyramid, Dunes, River, Boat, Palm, WaterReflection
                        sea: Waves, Sailboat, Lighthouse, LighthouseBeam, Seagull
                        city: Skyline, SkylineWindows, Mosque, Church, ChurchLights,
                              Bridge, Car, Road, StreetLight
                        Hud (icon panel)
  Audio/                AudioEngine, Soundscape, LowPass, Rain/Wind/ThunderGenerator
```

## How it works

- **Coordinates:** the world is 2 units high (y from -1 to 1); x spans the window aspect ratio. The projection is orthographic, so circles stay round.
- **Shader:** `gl_Position = uProjection * uWorld * uModel * position`. `uTint` and `uLight` change colors (weather tint, ambient light), `uPointSize` sets the size of points.
- **Drawing:** every place keeps a list of scene objects in drawing order, back to front. Each frame calls `Update(deltaTime)` on them, then `Draw`. Alpha blending is on.
- **Weather:** `WeatherManager` holds one profile per weather type (sky colors, ambient light, cloud cover, sun, rain, sand). The current values ease toward the target profile, so changes are smooth. Day/night and wind ease the same way.
- **Sound:** made in code, nothing is loaded from files. Rain, wind and thunder start as random noise and are shaped with one-pole filters. Thunder starts after a delay and is quieter when the bolt is farther to the side.

## Team contributions

| Member | Contribution |
|---|---|
| Antonios Mohsen Khalaf | Main developer: design and programming of the whole program (graphics, shaders, weather system, the three places, sound, keyboard and mouse input), the README and the report. |
| Eslam Bhaa Elbakry | Ideas for the project, testing, reviewing the project and its documents, and suggestions to improve it. |

## Sources and licenses

| Item | Source | License |
|---|---|---|
| OpenTK 4 (OpenGL bindings, window) | NuGet, https://opentk.net | MIT |
| NAudio 3 (sound output) | NuGet, https://github.com/naudio/NAudio | MIT |
| .NET | Microsoft | MIT |
| Images, textures, models, fonts | none used | - |
| Sounds | generated by our own code in `Audio/` | no external audio files |
| Midpoint line, circle and ellipse algorithms | taught in the course lectures; implemented by us in `ShapeFactory.cs` | - |

The window and shader structure follows the official OpenTK learning pages (https://opentk.net/learn/).

Development notes: the code was written with the help of an AI assistant (Claude by Anthropic) while the team reviewed and tested it. The program itself does not use any AI.

## Known limitations

- Lightning and some outlines are thin, because core-profile OpenGL draws lines 1 pixel wide; glow is faked with shifted copies.
- Rain has no splashes and falls in front of everything.
- Water reflections are mirrored copies; the lit windows of the church are not reflected.
- Sound works on Windows only.
