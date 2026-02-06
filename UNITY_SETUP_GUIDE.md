# İkili Kaçış - Unity Setup Guide

## QUICK PLAN (25-line checklist)

1. Create Unity 2D project (Unity 2022/2023 LTS)
2. Import Input System package (optional for gamepad support)
3. Create folder structure: Scripts/, Prefabs/, Scenes/, UI/
4. Copy all .cs scripts into Assets/Scripts/
5. Create Tags: "Wall", "Barrier", "Player", "Enemy"
6. Create Layers: "Player", "Enemy", "Barrier", "Projectile"
7. Create Player1 prefab: square sprite, blue, Rigidbody2D, BoxCollider2D, PlayerController, PlayerAttack
8. Create Player2 prefab: square sprite, green, Rigidbody2D, BoxCollider2D, PlayerController, PlayerAttack
9. Create EnemyChase prefab: red circle, Rigidbody2D, CircleCollider2D, EnemyChase script
10. Create TurretEnemy prefab: dark red diamond shape, Rigidbody2D, BoxCollider2D, TurretEnemy script
11. Create Boss prefab: large purple square, Rigidbody2D, BoxCollider2D, BossController script
12. Create Projectile prefab: small red circle, CircleCollider2D (trigger), Projectile script
13. Create Barrier prefab: cyan rectangle, BoxCollider2D, Barrier script, tag "Barrier"
14. Create EnergyCore prefab: yellow circle, CircleCollider2D (trigger), EnergyCore script
15. Create CoopSwitch prefab: gray square, BoxCollider2D (trigger), CoopSwitch script
16. Create Gate prefab: brown rectangle, BoxCollider2D, Gate script
17. Create Wall prefab: white rectangle, BoxCollider2D, tag "Wall"
18. Build MenuScene with Canvas, "Başla" button, "Çıkış" button, sound toggle
19. Build GameScene with level layout, walls, enemies, cores, switches, gates
20. Add GameManager empty object, wire player refs
21. Add UIManager to Canvas, wire all text fields and panels
22. Add CameraFollow to Main Camera, wire player transforms
23. Add EnemySpawner with spawn points
24. Configure Physics2D collision matrix
25. Test both players moving, abilities, revive, boss, and win/lose

---

## FILE TREE

```
Assets/
├── Scenes/
│   ├── MenuScene.unity      (Menu with Başla, Çıkış buttons)
│   └── GameScene.unity       (Main game level)
├── Scripts/
│   ├── GameManager.cs        (Core game loop, win/lose, boss spawn)
│   ├── PlayerController.cs   (Movement, input, abilities, downed/revive)
│   ├── PlayerAttack.cs       (Melee attack against enemies)
│   ├── HealthSystem.cs       (Reusable health component)
│   ├── EnemyChase.cs         (Chase AI enemy)
│   ├── TurretEnemy.cs        (Ranged turret enemy)
│   ├── BossController.cs     (Mini-boss with charge + spawn phases)
│   ├── Projectile.cs         (Slow projectile from turrets)
│   ├── EnergyCore.cs         (Collectible energy core)
│   ├── CoopSwitch.cs         (Pressure plate requiring player presence)
│   ├── Gate.cs               (Door that opens from switches)
│   ├── Barrier.cs            (Player 1's barrier ability)
│   ├── UIManager.cs          (HUD, win/lose panels, Turkish text)
│   ├── MenuManager.cs        (Menu scene logic)
│   ├── CameraFollow.cs       (Dynamic camera between both players)
│   ├── LevelSetup.cs         (Helper for programmatic level creation)
│   ├── EnemySpawner.cs       (Periodic enemy wave spawner)
│   └── ExitZone.cs           (Exit zone detection)
├── Prefabs/
│   ├── Player1.prefab
│   ├── Player2.prefab
│   ├── EnemyChase.prefab
│   ├── TurretEnemy.prefab
│   ├── Boss.prefab
│   ├── Projectile.prefab
│   ├── EnergyCore.prefab
│   ├── Barrier.prefab
│   ├── CoopSwitch.prefab
│   ├── Gate.prefab
│   └── Wall.prefab
├── UI/
└── ScriptableObjects/
```

---

## UNITY SETUP STEPS

### Step 1: Create Project
1. Open Unity Hub → New Project → **2D (URP)** or **2D Core**
2. Name: "IkiliKacis"
3. Unity version: 2022.3 LTS or 2023.2 LTS

### Step 2: Create Folder Structure
In the Project window:
- Right-click Assets → Create → Folder: `Scripts`
- Create folders: `Prefabs`, `Scenes`, `UI`, `ScriptableObjects`

### Step 3: Import Scripts
- Copy all `.cs` files from this repo's `Assets/Scripts/` into your project's `Assets/Scripts/`
- Wait for Unity to compile (check Console for errors)

### Step 4: Create Tags and Layers

**Tags** (Edit → Project Settings → Tags and Layers → Tags):
- `Wall`
- `Barrier`
- `Player`
- `Enemy`

**Layers** (same window → Layers):
- Layer 6: `Player`
- Layer 7: `Enemy`
- Layer 8: `Barrier`
- Layer 9: `Projectile`

### Step 5: Physics2D Collision Matrix
Go to Edit → Project Settings → Physics 2D:
- **Player** vs **Enemy**: ✓ (players collide with enemies)
- **Player** vs **Projectile**: ✓ (projectiles hit players)
- **Player** vs **Barrier**: ✗ (players walk through their own barriers)
- **Enemy** vs **Barrier**: ✓ (enemies blocked by barriers)
- **Projectile** vs **Barrier**: ✓ (projectiles blocked by barriers)
- **Enemy** vs **Enemy**: ✗ (enemies don't collide with each other)
- **Projectile** vs **Enemy**: ✗ (turret projectiles don't hit enemies)

### Step 6: Create Prefabs

#### Player1 (Mühendis)
1. Hierarchy → Right-click → 2D Object → Sprites → Square
2. Name: "Player1"
3. Color: Blue (`#0055FF`)
4. Scale: (0.8, 0.8, 1)
5. Add Component: **Rigidbody2D** (Gravity Scale = 0, Freeze Rotation Z = ✓)
6. Add Component: **BoxCollider2D**
7. Add Component: **PlayerController**
   - Player Index: 0
   - Player Name: "Mühendis"
   - Move Speed: 5
   - Max Health: 5
   - Normal Color: Blue
   - Barrier Prefab: (drag Barrier prefab here later)
8. Add Component: **PlayerAttack**
   - Attack Range: 1.5
   - Attack Damage: 1
   - Enemy Layer: select "Enemy" layer
9. Tag: "Player", Layer: "Player"
10. Drag to Prefabs folder

#### Player2 (Koşucu)
1. Duplicate Player1, rename to "Player2"
2. Color: Green (`#00CC44`)
3. PlayerController settings:
   - Player Index: 1
   - Player Name: "Koşucu"
   - Ability Cooldown: 3 (dash)
   - Normal Color: Green
   - Dash Color: Cyan
4. Drag to Prefabs folder

#### EnemyChase
1. Create Circle sprite, color: Red (`#CC0000`)
2. Scale: (0.7, 0.7, 1)
3. Add: Rigidbody2D (Gravity Scale = 0, Freeze Rotation Z = ✓)
4. Add: CircleCollider2D
5. Add: EnemyChase script (moveSpeed=3, maxHealth=3, damage=1)
6. Tag: "Enemy", Layer: "Enemy"
7. Drag to Prefabs

#### TurretEnemy
1. Create Square sprite, color: Dark Red (`#880000`)
2. Rotate 45° for diamond look
3. Scale: (0.8, 0.8, 1)
4. Add: Rigidbody2D (Gravity Scale = 0, Body Type = Kinematic)
5. Add: BoxCollider2D
6. Add: TurretEnemy script
   - Projectile Prefab: (drag Projectile prefab here)
   - Fire Rate: 2, Range: 8
7. Tag: "Enemy", Layer: "Enemy"
8. Drag to Prefabs

#### Projectile
1. Create Circle sprite, color: Red, Scale: (0.2, 0.2, 1)
2. Add: CircleCollider2D (Is Trigger = ✓)
3. Add: Projectile script
4. Layer: "Projectile"
5. Drag to Prefabs

#### Boss
1. Create Square sprite, color: Purple (`#800080`)
2. Scale: (1.5, 1.5, 1)
3. Add: Rigidbody2D (Gravity Scale = 0, Freeze Rotation Z = ✓)
4. Add: BoxCollider2D
5. Add: BossController script
   - Max Health: 20
   - Add Prefab: drag EnemyChase prefab
6. Tag: "Enemy", Layer: "Enemy"
7. Drag to Prefabs

#### Barrier
1. Create Square sprite, color: Cyan (0, 0.8, 1, 0.6)
2. Scale: (2, 0.5, 1)
3. Add: BoxCollider2D
4. Add: Barrier script
5. Tag: "Barrier", Layer: "Barrier"
6. Drag to Prefabs

#### EnergyCore
1. Create Circle sprite, color: Yellow
2. Scale: (0.5, 0.5, 1)
3. Add: CircleCollider2D (Is Trigger = ✓)
4. Add: EnergyCore script
5. Drag to Prefabs

#### CoopSwitch (make 2)
1. Create Square sprite, color: Gray
2. Scale: (1, 1, 1)
3. Add: BoxCollider2D (Is Trigger = ✓)
4. Add: CoopSwitch script
5. Drag to Prefabs

#### Gate
1. Create Square sprite, color: Brown
2. Scale: (3, 0.5, 1)
3. Add: BoxCollider2D
4. Add: Gate script
5. Drag to Prefabs

#### Wall
1. Create Square sprite, color: White
2. Add: BoxCollider2D
3. Tag: "Wall"
4. Drag to Prefabs

### Step 7: Build MenuScene

1. File → New Scene → Save as "MenuScene" in Assets/Scenes/
2. Add Canvas (UI → Canvas)
3. Add UI → Text: "İkili Kaçış" (Title, centered, large font)
4. Add UI → Button: text "Başla"
5. Add UI → Button: text "Çıkış"
6. Add UI → Toggle: label "Ses" (Sound toggle)
7. Create Empty → Add MenuManager script
   - Wire: Start Button → startButton
   - Wire: Quit Button → quitButton
   - Wire: Sound Toggle → soundToggle

### Step 8: Build GameScene

1. File → New Scene → Save as "GameScene" in Assets/Scenes/
2. **Create Level Layout:**
   - Place Wall prefabs around the perimeter (roughly 30x20 units)
   - Add internal walls to create rooms/corridors
   - Place a Gate prefab blocking a path

3. **Place Players:**
   - Drag Player1 prefab to (-3, -6)
   - Drag Player2 prefab to (3, -6)

4. **Place Energy Cores (3):**
   - Core 1: (5, 3)
   - Core 2: (-5, 5)
   - Core 3: (0, 8) (behind the gate)

5. **Place Co-op Switches (2):**
   - Switch A: (-2, 2)
   - Switch B: (2, 2)
   - In Inspector: link both to the same Gate
   - Set each switch's "Paired Switch" to the other

6. **Place Enemies:**
   - 2x EnemyChase at various positions
   - 1x TurretEnemy in a corridor

7. **Create Empty Objects:**
   - "GameManager" → Add GameManager script
     - Wire: player1, player2 references
     - Wire: bossPrefab
     - Set: totalCores = 3
     - Create empty "BossSpawnPoint" at (0, 5), assign to bossSpawnPoint
     - Create Gate for exitDoor, assign reference
     - Create empty "ExitZone" with BoxCollider2D (trigger), ExitZone script, assign transform
   - "EnemySpawner" → Add EnemySpawner script
     - Wire: chasePrefab, turretPrefab
     - Create 3 empty "SpawnPoint" objects at edges, assign to spawnPoints array

8. **Setup Camera:**
   - Select Main Camera → Add CameraFollow script
   - Wire: player1 and player2 transforms
   - Set Camera to Orthographic, Size = 7

9. **Setup UI:**
   - Add Canvas to scene
   - Add UI elements:
     - Text "Mühendis Can: 5/5" (top-left)
     - Text "Koşucu Can: 5/5" (top-right)
     - Text "Çekirdek: 0/3" (top-center)
     - Text "" for messages (center)
     - Panel "WinPanel" (hidden):
       - Text: "Kazandın!"
       - Button: "Yeniden Dene"
       - Button: "Menü"
     - Panel "LosePanel" (hidden):
       - Text: "Yenildin!"
       - Button: "Yeniden Dene"
       - Button: "Menü"
   - Create Empty → UIManager script, wire all references

### Step 9: Build Settings
1. File → Build Settings
2. Add scenes in order:
   - Scene 0: MenuScene
   - Scene 1: GameScene
3. Platform: PC, Mac & Linux Standalone

### Step 10: Assign Cross-References
- Player1's PlayerController → barrierPrefab: drag Barrier prefab
- TurretEnemy → projectilePrefab: drag Projectile prefab
- BossController → addPrefab: drag EnemyChase prefab
- CoopSwitch A → linkedGate: drag Gate, pairedSwitch: drag Switch B
- CoopSwitch B → linkedGate: drag Gate, pairedSwitch: drag Switch A
- EnemySpawner → wire prefabs and spawn points
- PlayerAttack (both players) → enemyLayer: select "Enemy"

---

## HOW TO TEST IN EDITOR

1. Open GameScene
2. Press Play
3. Use WASD (Player 1) and Arrow Keys (Player 2) simultaneously
4. Walk to yellow circles to collect cores
5. Stand on both gray switches simultaneously for 2 seconds
6. Player 1: Press Space near enemies to place barrier
7. Player 2: Press RightCtrl or Enter to dash
8. Player 1: Press LeftShift to attack enemies
9. Player 2: Press RightAlt to attack enemies
10. Collect all 3 cores → Boss spawns
11. Attack boss until defeated → Exit door opens
12. Both players walk to exit zone → "Kazandın!" appears
13. If both players die → "Yenildin!" appears
14. Test revive: when one player is downed, other holds interact near them

---

## INPUT REFERENCE

| Action | Player 1 (Mühendis) | Player 2 (Koşucu) |
|--------|---------------------|-------------------|
| Move | W/A/S/D | Arrow Keys |
| Ability | Space (Barrier) | RightCtrl or Enter (Dash) |
| Interact/Revive | E (hold) | RightShift (hold) |
| Attack | LeftShift | RightAlt or Numpad0 |
