# PIXEL RUN

---

### CPSC 362 - Group 6
### A video game for a software engineering project where you clear levels quickly while avoiding traps.

---

## TABLE OF CONTENTS
- [Project Description](#project-description)
- [Before and After](#before-and-after)
- [Team](#team)
- [Tech Stack](#tech-stack)
- [Features](#features)
- [Levels](#levels)
- [Controls](#controls)
- [Getting Started](#getting-started)
- [Directory Structure](#directory-structure)
- [Credits](#credits)

# Project Description
- This is a 2D platformer made in the Unity engine, based on clearing levels quickly. Players try multiple times to find the hidden traps and improve their clearing times.
- Built for the **Gaming** prompt: a board and card game company wants its first video game and the ability to pivot quickly to market trends. Every trap is a small reusable component, so new traps and levels can be added in a single sprint without rewriting existing code.
- The game has a main menu, five levels that each introduce a new trap, a pause menu, and a game complete screen.

# Before and After

### Before (October)
Placeholder art and a square player; three levels with spikes, a moving trap and a disappearing floor.

<img src="readme/demo.gif" alt="Earlier build from October with placeholder art" width="700">

### After (Final)
Five levels, six trap types, menus, transitions, music and sound.

<img src="readme/Final_Demo.gif" alt="Final build gameplay" width="700">

# Team

| Member | GitHub | Main contributions |
| --- | --- | --- |
| Casey | [@AkersC](https://github.com/AkersC) | Repo setup and CI, traps and respawn, moving trap, player animations, spring pad and flip platform, Level 5 |
| Kevin | [@KetsuBean](https://github.com/KetsuBean) | Player movement and physics, tilemaps and tileset, Levels 1–3, disappearing floor |
| Rocky | [@Arkashia1864](https://github.com/Arkashia1864) | Gameplay and menu scenes, pause menu prefab, background music and sound |
| Chandler | [@chandlerngo-tech](https://github.com/chandlerngo-tech) | Scene switching, level endpoint and progression, transitions, menu UI, chase sequence and Level 4 |

# Tech Stack

| Technology | Purpose |
| --- | --- |
| Unity 6000.6.2f1 | Game engine and scene editor |
| C# | Gameplay, movement, traps, menus, and transitions |
| Unity 2D Physics | Rigidbody movement, collision detection, and triggers |
| Unity Tilemap and Tilemap Extras | Painting level geometry and reusable trap sections |
| Unity Animator | Player idle, run and jump animations, and menu animations |
| Universal Render Pipeline 17.6.0 | Rendering with the project's 2D renderer |
| Unity Input System 1.20.0 | Keyboard movement, jump and pause actions |
| Unity UI and TextMesh Pro | Menus, buttons, and text |
| Unity Audio | Background music and death sound |
| Kenney 1-Bit Platformer Pack | Tiles and character sprites |
| Git and GitHub | Source control, pull request reviews, and the Scrum board |
| GitHub Actions / Super-Linter | C# lint checks on pushes and pull requests |

# Features

- **Player movement:** Horizontal movement, grounded jumping, and stronger falling gravity.
- **Player animations:** Idle, run and jump animations, and the sprite faces the direction of movement.
- **Stationary traps:** Player contact with a trap trigger returns the player to the scene's spawn point.
- **Moving traps:** Configurable travel offsets, speed, and pauses at each end of a path. The safe top carries the player.
- **Disappearing floors:** Stepping on a tile removes its entire edge-connected section; diagonal-only neighbors stay separate. Floors come back when the player respawns.
- **Chase sequence:** Near the end of the level, the endpoint turns into a chaser and the spawn point becomes a platform that carries the player to safety.
- **Spring pads:** Launch the player high into the air when they land on top.
- **Flip platforms:** Platforms with spikes underneath that flip on a timer, with a shake warning before each flip.
- **Shared respawn event:** Every trap reset is triggered by one event, so new traps can reset themselves without changing existing code.
- **Pause controls:** Pause, resume, restart the current level, or return to the main menu, in every level.
- **Level endpoints:** Level complete and game complete screens with a configurable next-scene destination.
- **Scene transitions:** An animated screen wipe between scenes.
- **Music and sound:** Background music across scenes and a death sound.

# Levels

| Level | New mechanic |
| --- | --- |
| Level 1 | Movement and spike traps |
| Level 2 | Moving trap |
| Level 3 | Disappearing floor |
| Level 4 | Chase sequence |
| Level 5 | Spring pads and flip platforms, then the game complete screen |

# Controls

| Action | Key |
| --- | --- |
| Move left / right | `A` / `D` |
| Jump | `Space` |
| Pause / resume | `Esc` |

# Getting Started

1. Install **Unity Hub** and the Unity Editor version **6000.6.2f1**.
2. Clone the repository:
   ```bash
   git clone https://github.com/AkersC/cpsc-362_g6.git
   ```
3. In Unity Hub, click **Add → Add project from disk** and select the `cpsc-362_g6` folder.
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

# Directory Structure

Only the folders the team works in are shown. Every Unity asset also has a matching `.meta` file, which must be committed with it.

```
cpsc-362_g6/
├── .github/
│   └── workflows/
│       └── ci.yml              # GitHub Actions: Super-Linter for C# on every push and PR
├── Assets/                     # Everything in the game
│   ├── Animations/
│   │   ├── Menu/               # Main menu animations
│   │   └── Player/             # Idle, Run and Jump clips and the player's Animator Controller
│   ├── Art/
│   │   ├── Environment/        # Kenney 1-Bit tilesheet (tiles and character sprites)
│   │   └── UI/                 # Menu and UI art
│   ├── Fonts/                  # Kenney fonts used by TextMesh Pro
│   ├── Palettes/               # Tile Palette used to paint levels
│   ├── Prefabs/                # Reusable objects: Player, endpoint, moving trap, spring, flip platform
│   ├── Scenes/                 # MainMenu, Gameplay (Level 1), Level2–Level5, and the UI (pause menu) prefab
│   ├── Scripts/                # All gameplay C# scripts
│   │   └── Editor/             # Editor-only tools (e.g. the "Disappearing Floor" menu item)
│   ├── Settings/               # URP render pipeline and 2D renderer settings
│   ├── Sound/                  # Background music and sound effects
│   ├── Tiles/                  # Tile assets painted into the tilemaps (ground, spikes)
│   ├── TextMesh Pro/           # TextMesh Pro fonts and shaders (Unity package content)
│   └── PlayerMovement.inputactions  # Input bindings for move and jump
├── Packages/                   # Unity package manifest (which packages the project uses)
├── ProjectSettings/            # Unity project settings, including the scene build order
└── readme/                     # GIFs used in this README
```

# Credits
- Art: [1-Bit Platformer Pack](https://kenney-assets.itch.io/1-bit-platformer-pack) by **Kenney** (CC0).
- Built with [Unity](https://unity.com/).
