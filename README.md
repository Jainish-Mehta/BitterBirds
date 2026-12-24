# BitterBirds

![BitterBirds Banner](docs/media/Bitter%20Birds.webp)

![Unity](https://img.shields.io/badge/Unity-6000.5.1f1-black?logo=unity) ![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp) ![Platform](https://img.shields.io/badge/Platform-Android-3DDC84?logo=android) ![2D Physics](https://img.shields.io/badge/Genre-2D%20Physics%20Slingshot-orange)

**BitterBirds** is a 2D physics-based slingshot destruction game built in **Unity 6 (2D URP)** for Android. Launch a roster of unique birds with player-triggered mid-flight abilities, topple multi-material fortresses, trigger TNT chain reactions, and conquer a 20-level campaign powered by a custom procedural level-building pipeline.

---

## Screenshots

| 20-Level Campaign Map | Boss Arena (Floating Islands & TNT) |
| :---: | :---: |
| ![Level Select Map](docs/media/SelectLevelMap_20261224_131847.png) | ![Boss Arena](docs/media/Level20_20261224_132437.png) |

| Curved Valleys & Boulder Pit | Multi-Material Towers & Floating Pods |
| :---: | :---: |
| ![Curved Valleys](docs/media/Level18_20261224_132359.png) | ![Multi-Material Towers](docs/media/Level16_20261224_132344.png) |

---

## Key Features

### Slingshot & 2D Physics

* **Responsive Aiming & Launch (`Movement.cs`):** Kinematic drag handling in `Update()` eliminates short-pull jitter, paired with `CollisionDetectionMode2D.Continuous` to prevent high-speed tunneling through thin Tilemaps and wind zones.
* **Visual Aim Feedback (`DottedTrajectory.cs`, `BirdTrail.cs`):** Pooled aiming trajectory arc with raycast cutoff and persistent flight-path trails between turns.
* **Spatial Score Batching (`GameManager.cs`, `FloatingScore.cs`):** Merges simultaneous multi-block destruction points within a configurable radius into dynamic world-space score popups, complete with star rating thresholds (`30% / 50% / 80%`) and leftover bird bonuses.

### Playable Bird Roster & Manual Abilities (`BirdData.cs`, `BirdAbilities.cs`)

Every bird ability is triggered manually mid-flight via tap, click, or Space:

| Bird | Ability | Description |
| :--- | :--- | :--- |
| **GreenBird** | `None` | Classic heavy-impact slingshot bird |
| **Vampire Bat** | `SonicBoom` | Emits an expanding shockwave blast (`ShockWaveEffect`) with impact shake |
| **Dasher** | `StraightDash` | High-velocity mid-air forward boost |
| **PostBird** | `TNTDelivery` | Drops a live TNT crate downward with upward recoil |
| **SpinkyBird** | `Split` | Splits mid-flight into fanned-out clones (`±8°`, `±16°`) with zero inter-clone collision |
| **White Dov** | `HeavyFall` | Slams straight downward and triggers a heavy ground-impact shock |

### Destructible Worlds & Dynamic Hazards

* **Multi-Material Blocks (`DestructibleBlock.cs`, `BlockData.cs`):** Wood, Stone, and Ice structures with `40%` damaged sprite swaps and instant-detonation TNT chain reactions.
* **Boss & Minion Enemies (`Enemy.cs`, `EnemyData.cs`):** Impact-based damage scaling with optional Boss Animator hooks (`Roar`, `Hurt`, `IsDamaged` below 50% HP).
* **Environmental Physics:** Floating balloon platforms with scale-proof rope physics (`RopeFollow.cs`), scene-wide Perlin-noise wind (`GlobalWindManager.cs`), updraft geysers (`AreaEffector2D`), and procedural `SpriteShape` cliffs and valleys.

### Cinematic Camera System (`Zoom.cs`, `CameraShake.cs`)

* **Unified Manual & Dynamic Zoom:** Supports trackpad scroll and mobile two-finger pinch scouting (`14–21`), smooth pull-to-aim zoom-out (up to `25`), and speed-reactive flight zoom (up to `32`) via Cinemachine.
* **Non-Drifting Stacked Shake:** Decaying screen-space camera shake stacked via `Mathf.Max()` so major explosions are never overridden by minor jolts, with calibrated presets for TNT, Heavy Fall, Sonic Boom, and Bomber recoil.

### Per-Scene Audio & Persistent Settings (`AudioManager.cs`, `SaveSystem.cs`)

* **Dynamic Per-Scene Crossfading:** `SceneMusicTrack` routes biome and boss tracks per scene with smooth unscaled-time crossfading and automatic continuity when adjacent levels share a track.
* **Persistent Audio Settings:** Independent BGM and SFX sliders and mute toggles saved via `PlayerPrefs` (`SaveSystem.cs`), preloaded in `Awake()`, and applied live across music, SFX, bird audio, and speed-scaled flight wind.
* **Tabbed Settings & Persistent HUD:** Modular `SettingsPanel` (`SettingsTabManager.cs`, `AudioSettingsUI.cs`) on `SelectLevelMap`, plus an auto-spawned `GlobalUI.prefab` (`Sorting Order: 201`) providing Pause/Resume, Restart, and Menu controls across all gameplay levels.

---

## Custom Unity Editor Tools

Built-in tools under the **`BitterBirds`** menu bar accelerate level design and build management:

* **Ultimate Structure Builder (`Assets/Editor/StructureGeneratorWindow.cs`):** Reflection-based blueprint runner (`Level_1`–`Level_20`), GUID-backed drag-and-drop custom prefab library, collapsible foldouts, `SpawnTerrain` procedural `SpriteShape` builder, and scale-proof balloon/rope helpers.
* **Level Map Builder (`Assets/Editor/LevelMapBuilder.cs`):** Automatically spawns and numbers `LevelButton` entries under `LevelGrid` inside `SelectLevelMap`.
* **Auto-Add Scenes to Build Profile (`Assets/Editor/AutoAddScenesToBuild.cs`):** Naturally sorts `Assets/Scenes` (`BitterBirds` → `SelectLevelMap` → `Level1..LevelN`) and syncs both `EditorBuildSettings` and Unity 6's active `BuildProfile`.
* **Structure Exporter (`Assets/Editor/StructureExporter.cs`):** Right-click Hierarchy utility that exports local block coordinates and rotations straight to the clipboard.
* **BirdData Custom Inspector (`Assets/Editor/BirdDataEditor.cs`):** Dynamically shows/hides ability parameters based on the chosen `BirdAbility` enum.

---

## Project Structure

```text
Assets/
├── Editor/
│   ├── AutoAddScenesToBuild.cs        # Syncs scenes to Build Settings & Unity 6 BuildProfile
│   ├── BirdDataEditor.cs              # Custom Inspector for BirdData assets
│   ├── LevelMapBuilder.cs             # Auto-generates SelectLevelMap level buttons
│   ├── StructureBlueprint.cs          # Base class for C# procedural level blueprints
│   ├── StructureExporter.cs           # Exports Hierarchy block coordinates to clipboard
│   ├── StructureGeneratorWindow.cs    # Procedural structure & SpriteShape terrain generator
│   └── Buildings/                     # Level_1.cs .. Level_20.cs procedural blueprints
├── Resources/
│   ├── GlobalUI.prefab                # Auto-spawned persistent level HUD Canvas
│   ├── FloatingScorePrefab.prefab     # World-space score popup prefab
│   └── EpicStructures/                # Generated level structure prefabs
├── Scenes/
│   ├── BitterBirds.unity              # Main Menu (Build Index 0)
│   ├── SelectLevelMap.unity           # 20-level map & tabbed Settings menu
│   ├── Level1.unity .. Level20.unity  # Campaign levels
│   └── CommingSoon.unity              # End-of-campaign placeholder scene
└── Scripts/
    ├── GameManager.cs                 # Scoring, spatial batching, stars & win/lose flow
    ├── GlobalWindManager.cs           # Perlin-noise wind for floating bodies
    ├── SaveSystem.cs                  # Static PlayerPrefs storage (scores, stars, audio)
    ├── Bird/                          # BirdData, BirdManager, Movement, BirdAbilities & Abilities/
    ├── Camera/                        # CameraShake, Zoom
    ├── Crates and Obstacles/          # BlockData, DestructibleBlock, FloatingScore, RopeFollow
    ├── Enemy/                         # EnemyData, Enemy (with Boss Animator hooks)
    ├── LevelMap/                      # LevelButton
    ├── Scene/                         # Scene_Manager
    ├── Sound/                         # AudioManager (SceneMusicTrack crossfader & settings)
    └── UI/                            # GlobalUI, AudioSettingsUI, SettingsTabManager, MenuFloat, AnimatedUIImage
docs/
└── media/                             # README banner & gameplay screenshots
```

---

## Getting Started

### Prerequisites

* **Unity `6000.5.1f1`** (Unity 6) with **Android Build Support** (SDK, NDK, OpenJDK) installed via Unity Hub.

### Setup & Running Locally

1. Clone the repository:

   ```bash
   git clone https://github.com/mehtajainish81/BitterBirds.git
   ```
2. Open the project folder in **Unity Hub** using Unity `6000.5.1f1`.
3. Sync all scenes to your Build Profile via the Unity menu bar: **`BitterBirds > Auto-Add Scenes to Build Profile`**
4. Open `Assets/Scenes/BitterBirds.unity` and press **Play** (starting from `BitterBirds` initializes the persistent `AudioManager` singleton).

### Building for Android

* Switch to the **Android** Build Profile via **`File > Build Profiles`** and click **Build** (or **Build and Run**).
* *Windows Tip:* Exclude your project directory from Windows Security real-time scanning to prevent `Library/Bee` DLL file-locking errors during ILPP post-processing.

---

## Roadmap

* \[x\] Core slingshot physics, anti-tunneling, and 6 playable birds with manual abilities
* \[x\] Procedural `StructureGeneratorWindow`, `SpawnTerrain`, and Levels 1–20
* \[x\] Per-scene crossfade BGM (`SceneMusicTrack`) and persistent BGM/SFX Audio Settings
* \[x\] Persistent `GlobalUI` gameplay HUD and 20-slot `SelectLevelMap`
* \[ \] Populate remaining `SettingsPanel` tabs (Controls, Data/Reset Progress, About)
* \[ \] Card-based In-Game Store & Bird/Ability Unlock Progression
* \[ \] Infinite Dungeon Mode using procedural `EpicStructures` prefabs
* \[ \] Asynchronous PvP Arena Mode (long-term)
