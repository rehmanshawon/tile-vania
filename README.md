# TileVania

> **Classic 2D Tilemap Action Platformer**

A 3-level 2D Tilemap platformer built with **Unity 6** and **WebGL**, featured in the **Industrial Logic Magic** browser arcade.

---

## Play Live

- **Play TileVania:** [https://games.industriallogicmagic.com/tile-vania/](https://games.industriallogicmagic.com/tile-vania/)
- **Industrial Logic Magic Games Portal:** [https://games.industriallogicmagic.com/](https://games.industriallogicmagic.com/)

---

## Features & Controls

- **3 Handcrafted Tilemap Levels:** Multi-tiered subterranean caverns with `CompositeCollider2D` terrain, hazards, ladders, patrolling enemies, coin pickups, and exit portals.
- **Persistent Game Session & HUD:** Tracks Lives, Score, and `LEVEL X / 3` across scenes, with a **Quest Complete!** Victory overlay and **Play Again** flow after Level 3.
- **Responsive WebGL Build:** `1920×1080` (`Match 0.5`) `CanvasScaler`, `Decompression Fallback` enabled, and quick level restart (`R`).

### Controls
| Action | Input |
| --- | --- |
| Move | `A / D` or `Arrow Keys` |
| Jump | `Space` |
| Climb Ladders | `W / S` |
| Shoot | `Left Click` / `Ctrl` |
| Restart Level | `R` |

---

## Tech Stack & Project Structure

- **Engine:** Unity `6000.5.1f1` (2D Tilemap, Cinemachine `2.10.7`, New Input System `1.19.0`, TextMeshPro)
- **Core Scripts:**
  - `Assets/Scripts/PlayerMovement.cs` — Running, jumping, ladder climbing, projectile firing, and hazard/enemy collision handling
  - `Assets/Scripts/GameSession.cs` — Persistent singleton for Lives, Score, Level HUD, `R` quick-restart, and Victory overlay
  - `Assets/Scripts/LevelExit.cs` — Level progression and final-level Victory trigger
  - `Assets/Scripts/EnemyMovement.cs` — Patrolling enemy AI with edge-turn detection
  - `Assets/Scripts/Bullet.cs` — Directional projectile combat
  - `Assets/Scripts/CoinPickup.cs` — Collectible coin scoring & SFX
  - `Assets/Scripts/ScenePersist.cs` — Per-level pickup/enemy persistence across retries
