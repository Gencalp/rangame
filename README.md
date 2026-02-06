# İkili Kaçış - Couch Co-op Game

A 2D top-down co-op action + light puzzle game built in Unity.

## Game Concept
**Title:** İkili Kaçış  
**Genre:** 2D top-down co-op action + light puzzle  
**Players:** 2 (local co-op)

### Core Loop
Two players clear a small level by:
1. Collecting energy cores
2. Opening gates via cooperative switches
3. Surviving enemy waves
4. Beating a mini-boss to exit

### Player Roles
- **Player 1 (Mühendis):** Can place a temporary "Barrier" that blocks enemies/projectiles for 3 seconds (cooldown 8s)
- **Player 2 (Koşucu):** Has a short "Dash" with invulnerability frames (cooldown 3s) and carries cores faster

### Controls
| Action | Player 1 | Player 2 |
|--------|----------|----------|
| Move | WASD | Arrow Keys |
| Ability | Space (Barrier) | RightCtrl / Enter (Dash) |
| Interact | E | RightShift |
| Attack | LeftShift | RightAlt / Numpad0 |

### Win Condition
Defeat the boss, door opens, both players reach the exit zone.

### Lose Condition
Both players are downed (shared revive system).

## Project Structure
```
Assets/
├── Scenes/
│   ├── MenuScene.unity
│   └── GameScene.unity
├── Scripts/
│   ├── GameManager.cs
│   ├── PlayerController.cs
│   ├── PlayerAttack.cs
│   ├── HealthSystem.cs
│   ├── EnemyChase.cs
│   ├── TurretEnemy.cs
│   ├── BossController.cs
│   ├── Projectile.cs
│   ├── EnergyCore.cs
│   ├── CoopSwitch.cs
│   ├── Gate.cs
│   ├── Barrier.cs
│   ├── UIManager.cs
│   ├── MenuManager.cs
│   ├── CameraFollow.cs
│   ├── LevelSetup.cs
│   ├── EnemySpawner.cs
│   └── ExitZone.cs
├── Prefabs/
│   ├── (Player1.prefab)
│   ├── (Player2.prefab)
│   ├── (EnemyChase.prefab)
│   ├── (TurretEnemy.prefab)
│   ├── (Boss.prefab)
│   ├── (Projectile.prefab)
│   ├── (EnergyCore.prefab)
│   ├── (Barrier.prefab)
│   ├── (CoopSwitch.prefab)
│   ├── (Gate.prefab)
│   └── (Wall.prefab)
├── UI/
└── ScriptableObjects/
```

## Quick Setup Guide
See [UNITY_SETUP_GUIDE.md](UNITY_SETUP_GUIDE.md) for detailed step-by-step instructions.

## Requirements
- Unity 2022 LTS or 2023 LTS
- Unity Input System package (optional, keyboard input works out of the box)
- No external assets needed

## License
This project is for educational and personal use.
