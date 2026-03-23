# Typing Defense

A typing-based space defense game built with XNA Game Studio 2.0 and C#.

Evil words attack the player's spaceship, and the ship's lasers can only be targeted via keyboard — type the attacking words to shoot them down!

Built on top of the Microsoft XNA "Net Rumble" starter kit, this project replaces traditional shooter controls with typing mechanics: words spawn and fly toward the player, and accurate typing is the only defense.

## Features

- **Typing-based combat** — type words to fire lasers at incoming threats
- **7 single-player levels** with escalating difficulty (Easy → Insane word lists)
- **Custom word lists** via XML — add your own words per level
- **Power-ups** — double laser, triple laser, rockets, auto-turret
- **Bloom post-processing** and particle effects for visual flair
- **Starfield background** with cloud parallax
- **Highscore tracking**
- **Networking support** (System Link / Xbox Live, inherited from Net Rumble)

## Requirements

- Visual Studio 2008
- XNA Game Studio 2.0
- .NET Framework 2.0
- Minimum: Vertex Shader 1.1, Pixel Shader 2.0
- Display: 1280×720

## Project Structure

```
TypingDefenseXNA2/
├── Gameplay/              # Core game logic library
│   ├── Gameplay/          #   Game entities (Player, Word, Weapons, etc.)
│   ├── Rendering/         #   Starfield, particle system
│   └── Utilities/         #   Highscore system
├── TypingDefense/         # Main game executable
│   ├── BloomPostprocess/  #   Bloom shader effects
│   ├── ScreenManager/     #   UI screen management
│   ├── Screens/           #   Menu, lobby, gameplay screens
│   └── Content/           #   All game assets (audio, textures, fonts, word lists, shaders)
└── TypingDefenseContentPipelineExtension/  # Custom content pipeline for word lists
```

## Status

This is an archived hobby project from 2008. It is preserved here for historical and sentimental reasons.
