# 🎯 Target Shooting Game

### A First-Person Target Shooting Experience Made in Unity

A fast-paced **FPS target shooting game** where the player must locate moving targets, shoot them accurately, and achieve the highest score within a limited time.
The game provides a simple yet exciting loop with smooth controls, responsive UI, and clean scene transitions.

---

## 📌 Table of Contents

* [🎮 Gameplay Overview](#-gameplay-overview)
* [🧩 Core Mechanics](#-core-mechanics)
* [🧭 Player Controls](#-player-controls)
* [🎯 Target System](#-target-system)
* [🔫 Shooting Mechanism](#-shooting-mechanism)
* [⏱ UI & Game Flow](#-ui--game-flow)
* [🧵 Scene Structure](#-scene-structure)
* [🎨 Visuals & Audio](#-visuals--audio)
* [💡 Creative Features](#-creative-features)
* [📁 Project Structure](#-project-structure)
* [▶ How to Run the Game](#-how-to-run-the-game)

---

# 🎮 Gameplay Overview

The game features a **moving target** that appears randomly in the environment.
The player must:

* Locate the target
* Move towards it if necessary (target has limited effective range)
* Aim using the mouse
* Shoot the target to earn points

After a successful hit:

* A hit sound plays
* The target receives force and falls to the ground
* A new target appears

The total game time is **60 seconds**.

---

# 🧩 Core Mechanics

### ✔ Player Movement

Implemented using:

* `FPS_Movement` → WASD / Arrow keys
* `Mouse_Look` → Mouse rotation + locked mouse cursor

### ✔ Target Spawning

* Random position chosen inside a defined **Target Zone** (box collider)
* Ensures the position is not too far from the player
* If no valid position is found in several attempts → last generated position is used
* Target instantly teleports to new position (no smoothing to make the game harder)

### ✔ Target Behavior

* Has two timers:

  * **General timer** → moves target every 3 seconds if not hit
  * **Shooted timer** → 2 seconds after being hit → apply gravity → fall → become inactive
* Target faces the player after spawning
* Physics toggles on/off depending on state

### ✔ Shooting Mechanism

Using `Gunshot` script:

* Fires once every second
* Uses **Raycast** to detect hit
* On hit:

  * Calls target’s `TakeDamage()`
  * Sets `shooted = true`
  * Adds force
  * Plays impact SFX
  * Increases score

---

# ⏱ UI & Game Flow

### ✔ In-Game UI (`GameUIManager`)

Displays:

* Remaining time
* Player score (number of targets hit)

When timer reaches **0**:
→ Automatically loads **Game Over Scene**

### ✔ Game Session (`GameSession`)

* Stores score & time values persistently across scenes
* Implemented as a Singleton (only one instance exists)

---

# 🧵 Scene Structure

Your project contains 3 main scenes:

| Scene               | Purpose                                |
| ------------------- | -------------------------------------- |
| **StartMenu_Scene** | Main menu – Start / Quit               |
| **Game Scene**      | Core gameplay                          |
| **GameOver_Scene**  | Shows final score, Retry, Back to Menu |

---

# 🎨 Visuals & Audio

### ✔ Environment

* A war-themed urban environment
* Balanced lighting for FPS gameplay
* Crosshair rendered on-screen

### ✔ Sound Effects

* Gunshot
* Bullet hit target
* Game start & end sounds
* Score animation sound in Game Over menu

---

# 💡 Creative Features

* Instant (non-smooth) random target teleportation to increase difficulty
* Physical reaction when hit → target falls realistically
* Clean UI and scene transitions
* Simple but effective score animation in Game Over screen
* Player-centered target rotation for better gameplay feedback

---

# 📁 Project Structure

```
/Assets
    /Scripts
        FPS_Movement.cs
        Mouse_Look.cs
        Gunshot.cs
        Target.cs
        GameUIManager.cs
        GameSession.cs
        GameStartManager.cs
        GameOverManager.cs
    /Models
    /Audio
    /Prefabs
    /Scenes
        StartMenu_Scene
        Game Scene
        GameOver_Scene
/ProjectSettings
/Packages
README.md
```

---

# ▶ How to Run the Game

1. Clone the repository:

   ```bash
   git clone https://github.com/yourusername/TargetShootingGame.git
   ```
2. Open **Unity Hub**
3. Click **Add Project**
4. Select the project folder
5. Press **Play** in Unity

---

# 📥 Download Build (Windows)

You can download the playable build of the game from the link below:

👉 **[Download From Google Drive](https://drive.google.com/file/d/1rtkMa3hfCd97H52rHo9XQfjAoZpVrjS5/view?usp=sharing)**

---

# ❤️ Author
Mohammad SharafBayani

