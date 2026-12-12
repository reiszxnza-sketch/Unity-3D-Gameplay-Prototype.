<h1 align="center">Unity 3D Gameplay Prototype</h1>

<p align="center">
  <img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=22&duration=3500&pause=1000&color=6F89D8&center=true&vCenter=true&width=760&lines=Unity+3D+Gameplay+Prototype;Academic+Project+%7C+Unity+%26+C%23;Movement+%E2%86%92+Cameras+%E2%86%92+Projectiles" alt="Animated project title: Unity 3D Gameplay Prototype" />
</p>

**Academic project (BMS) — a 3D gameplay prototype built in Unity.**

This project explores character movement, camera control, jumping, projectiles, and collision responses. It was developed as part of my game development learning at BMS School of Technology and Creativity.

> **Public portfolio scope:** This repository shares selected gameplay scripts and a project overview. It does **not** include the complete Unity project, scenes, third-party asset packs, or a playable build.

## Project overview

| Item | Details |
| --- | --- |
| Engine | Unity 2022.3.62f3 |
| Language | C# |
| Type | 3D game prototype |
| Main scene in the original project | `SampleScene` |
| Focus | Player controls, cameras, physics, and interaction |

## How it works

- **Movement:** `MovePlayer.cs` reads the horizontal and vertical input axes. It moves the character relative to its facing direction, checks whether it is on the ground, and updates animation states.
- **Jump:** `MovePlayer.cs` uses the Jump input and a `Rigidbody` to apply upward velocity after a short delay.
- **Camera:** `RotateCam.cs` rotates the view with mouse movement and limits vertical rotation. `SwitchCam.cs` changes between assigned cameras when **Q** is pressed.
- **Shooting:** `Bullet.cs` creates a projectile when the left mouse button is pressed, launches it forward, and removes it after five seconds.
- **Collision:** `OTiro.cs` removes the projectile on impact and also removes an object when it belongs to the configured target layer.

## Controls in the scripts

| Action | Input |
| --- | --- |
| Move | Unity's Horizontal and Vertical axes (typically WASD or arrow keys) |
| Look / rotate | Mouse movement |
| Jump | Unity's Jump input (typically Space) |
| Shoot | Left mouse button |
| Switch camera | Q |

> These controls describe the code and Unity's usual input defaults. The scene must have its references and input settings configured for them to work.

## Repository contents

This portfolio version shares the gameplay scripts and an explanation of the original project. The original Unity scene and third-party visual asset packs are not included here. **This repository alone is not a playable download.**

```text
Unity-3D-Gameplay-Prototype/
├── README.md
└── Scripts/
    ├── Bullet.cs
    ├── MovePlayer.cs
    ├── OTiro.cs
    ├── RotateCam.cs
    └── SwitchCam.cs
```

## What I learned

I practiced connecting player input to movement and animation, using Unity physics for jumping and projectiles, switching cameras, and organizing gameplay behavior into separate scripts.

## Credits and scope

The original local project uses additional Unity assets and packages from third parties. They are excluded from this public code sample. This is an educational prototype; it is not presented as a finished game.

## Repository limitation

This public repository contains only selected base files and explanatory material. It does **not** include the complete Unity project, its original scene, third-party asset packs, or a playable build.
