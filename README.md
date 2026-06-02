# 👑 King Lane Sprint

A fast-paced endless lane runner built in Unity. Sprint, dodge, and collect your way to the highest time — every checkpoint buys you a few more seconds before the clock kills your run.

---

## 🎮 Gameplay Overview

The world scrolls toward you and never stops. Your job is to stay alive long enough to hit the next checkpoint before the timer reaches zero.

- **Collect coins** to build your score — each one worth 100 points
- **Grab apples** for an immediate speed burst — and the camera widens to match
- **Dodge obstacles** hurtling your way — each hit slows you down and triggers a stumble animation
- **Hit checkpoints** to add 5 seconds back to the timer and increase obstacle pressure
- **Game over** when the countdown hits zero

---

## ⚙️ Core Systems

### Procedural Chunk Generation (`ChunkGeneration.cs`, `Tile.cs`)
The track is built from chunk prefabs spawned ahead of the player and destroyed once they pass the camera. Every chunk rolls its own layout: fences block lanes at random, apples and coins spawn in whatever lanes are left clear. A checkpoint chunk is injected automatically every 8 tiles, keeping the run rhythm consistent no matter how long it goes.

### Timer & Game State (`GameManager.cs`)
A single countdown drives everything. It ticks down in real time, displays to one decimal place, and ends the run — freezing the game at 0.1× timescale — the moment it hits zero. Checkpoints call `AddTime()` to push the clock back; nothing else does.

### Difficulty Escalation
The game gets harder the better you do. Every checkpoint lowers the obstacle spawn interval (`ObstacleSpawner.cs`). Speed is shared state in `ChunkGeneration` — apples raise it, obstacle hits drop it — and it feeds directly into tile move speed, Physics gravity on the Z-axis, and the Cinemachine FOV, so the game *feels* faster, not just runs faster.

### Obstacle System (`ObstacleSpawner.cs`, `CollisionHandler.cs`, `Impact.cs`)
Obstacles spawn on a coroutine at a randomised X position ahead of the player. On collision: the player slows, the stumble animation triggers, a Cinemachine Impulse shakes the camera, particles fire at the contact point, and a sound effect plays. A cooldown prevents the same hit registering twice in quick succession.

### Collectibles (`Pickup.cs`, `Coin.cs`, `Apple.cs`)
Both pickups share a base `Pickup` class that handles rotation and the trigger collision. `Coin` calls into `ScoreSystem` to add points. `Apple` calls `changeMoveSpeed()` on `ChunkGeneration`, which clamps the result and fires the FOV zoom through `Cinemachine.cs`.

### Camera (`Cinemachine.cs`)
A Cinemachine Camera component with a custom wrapper. Speed changes lerp the FOV over a configurable duration — widening on boost, narrowing on slowdown. A particle speed-streak effect plays during positive speed changes.

---

## 🛠️ Built With

- **Engine:** Unity (URP)
- **Language:** C#
- **Packages:** Cinemachine, TextMesh Pro, Unity Input System

---

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── ChunkGeneration.cs    # Tile spawning, despawning, move speed control
│   ├── Tile.cs               # Per-tile fence / apple / coin layout
│   ├── GameManager.cs        # Countdown timer, game over, singleton state
│   ├── GameManagerLoader.cs  # Ensures GameManager persists across scenes
│   ├── PlayerControl.cs      # Rigidbody lane movement via Input System
│   ├── CollisionHandler.cs   # Obstacle hit: slowdown + stumble animation
│   ├── Impact.cs             # Camera shake, particles, audio on collision
│   ├── Cinemachine.cs        # FOV lerp + speed streak particle effect
│   ├── Checkpoint.cs         # Adds time, increases obstacle spawn rate
│   ├── ObstacleSpawner.cs    # Timed coroutine obstacle spawner
│   ├── ObstacleDestruction.cs# Destroys obstacles that pass the player
│   ├── Pickup.cs             # Abstract base: rotation + trigger detection
│   ├── Coin.cs               # Adds score via ScoreSystem
│   ├── Apple.cs              # Triggers speed boost via ChunkGeneration
│   └── ScoreSystem.cs        # Score tracking and UI update
├── Anims/
│   └── Stumble.anim          # Player hit animation
├── Imported Assets/
│   └── GDTV Assets/          # Models, textures, audio from GameDev.tv
├── Battle Percussion [LOOPS]/ # Background music tracks
└── Scenes/
    └── SampleScene.unity
```

---

## 🚀 How to Run

1. Clone the repo
2. Open the project in **Unity 2022.3+**
3. Open `Assets/Scenes/SampleScene.unity`
4. Hit **Play**

---

## 🔭 Possible Extensions

- High score persistence between sessions
- Multiple tile themes that unlock as run length increases
- Additional pickup types (shield, coin magnet, time freeze)
- Mobile touch input support — the Input System setup already makes this straightforward

---

*Developed by [Osama Alzoabi](https://github.com/Cuboon) — see more projects on [ArtStation](https://artstation.com/woobdub)*
