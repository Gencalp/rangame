# MVP Verification Checklist

Use this list to verify the game works correctly after setup.

## 10 Concrete Checks

### ✅ 1. Both Players Move Simultaneously
- Player 1 moves with WASD
- Player 2 moves with Arrow Keys
- Both can move at the same time without input conflicts
- Movement feels smooth at 60fps

### ✅ 2. Player Abilities Work
- Player 1 (Mühendis): Press Space → cyan barrier appears in movement direction
- Barrier blocks enemies and projectiles for 3 seconds
- Barrier has 8-second cooldown
- Player 2 (Koşucu): Press RightCtrl or Enter → short dash forward
- Dash grants invulnerability during animation
- Dash has 3-second cooldown

### ✅ 3. Energy Cores Can Be Collected
- Walk over yellow circles to collect them
- UI counter updates: "Çekirdek: 1/3", "Çekirdek: 2/3", etc.
- Cores disappear after collection

### ✅ 4. Co-op Switches Require Both Players
- Single player standing on one switch → switch turns yellow but gate stays closed
- Both players on paired switches simultaneously → both turn green
- After 2 seconds of both pressed → gate opens with message "Kapı açıldı!"
- Gate collision is disabled, visually fades

### ✅ 5. Enemies Work Correctly
- Chase enemies (red circles) move toward the nearest non-downed player
- Chase enemies deal damage on contact (1 damage)
- Turret enemies (dark red diamonds) shoot slow projectiles
- Projectiles damage players on hit
- Projectiles are destroyed by barriers and walls

### ✅ 6. Boss Spawns After All Cores Collected
- After collecting all 3 cores, boss (large purple square) spawns at boss spawn point
- Message "Boss geldi!" appears
- Boss alternates between charging at players and spawning chase enemies
- Boss flashes yellow before charging (telegraph)

### ✅ 7. Boss Can Be Defeated
- Players can attack boss with melee attacks (LeftShift / RightAlt)
- Boss health decreases, message shows "Boss Can: X/20"
- When boss reaches 0 HP:
  - "Harika! +1 Can" message appears
  - Both players get +1 max health
  - Exit door opens
  - Boss is destroyed

### ✅ 8. Revive System Works
- When a player takes enough damage, they go "downed" (turn gray)
- Downed player cannot move
- Other player can stand near downed player and hold interact (E or RightShift) for 2 seconds to revive
- Revived player returns with partial health
- If downed timer reaches 10 seconds without revive → KO (permanent)

### ✅ 9. Win Condition Triggers
- After boss is defeated, exit door disappears
- When BOTH players stand in the exit zone (neither downed):
  - "Kazandın!" panel appears
  - Game pauses (Time.timeScale = 0)
  - "Yeniden Dene" and "Menü" buttons appear

### ✅ 10. Lose Condition Triggers
- When BOTH players are downed simultaneously:
  - "Yenildin!" panel appears
  - Game pauses
  - "Yeniden Dene" and "Menü" buttons appear
- Restarting reloads the game scene fresh

## Bonus Checks

### 🎁 Sound Toggle
- Menu scene has a "Ses" toggle
- Toggle saves preference via PlayerPrefs
- AudioListener.volume is set accordingly

### 🎁 Camera Behavior
- Camera follows midpoint between both players
- Camera zooms out when players are far apart
- Camera zooms in when players are close together

## Turkish UI Verification
- [ ] Menu: "Başla" button text visible
- [ ] Menu: "Çıkış" button text visible
- [ ] HUD: "Çekirdek: 0/3" format
- [ ] HUD: "Can:" format for both players
- [ ] Win: "Kazandın!" text
- [ ] Lose: "Yenildin!" text
- [ ] Buttons: "Yeniden Dene" text
- [ ] Gate: "Kapı açıldı!" message
