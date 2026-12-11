# CryptRunner (SEN4013)

A small top-down arena game made for the SEN4013 V&V project. Unity version: **6000.0.23f1**.

## Open and play
1. Unity Hub > **Add** > **Add project from disk** > select this `CryptRunner` folder > open it with Unity 6000.0.23f1.
   Nothing has to be imported and no extra package has to be installed.
2. The scene `Assets/CryptRunner/Scenes/CryptRunner.unity` opens by itself
   (if not, double-click it in the Project window). Everything is already placed in the scene:
   the arena, the player with its sword and range arc, four enemies, and the Game Manager.
3. Press **Play**.

Controls: **WASD / arrows** move, **SPACE** swings the sword, **E** drinks a potion, **R** restarts.

The sword swings in a half circle in the direction you last walked. The see-through half circle
shows exactly the area that gets hit. Select the **Player** and change **Attack Reach** on the
*Player Combat* component: the sword and the arc resize right away, even without pressing Play.

## What is where (Assets/CryptRunner)
- `Scripts/Game` - the 8 game scripts (simple MonoBehaviours, every part commented):
  - `GameManager` - enemies at the start, loot drops, messages, win / lose, restart (R)
  - `PlayerMovement` - WASD movement inside the arena, remembers the facing direction
  - `PlayerCombat` - SPACE attack: damage to enemies in reach and in front, critical hits
  - `PlayerStats` - health, coins, potions (E)
  - `Sword` - the swing animation and the range arc (size = Attack Reach)
  - `Enemy` - chase / touch damage / death; colour shows its state (dark red Idle, orange Chase, grey Dead)
  - `Pickup` - coin or potion on the floor (used by the two prefabs)
  - `GameHUD` - the text on screen
- `Scripts/Core` - the game rules in plain C# (no Unity), assembly `RogueMini.Core`. These are unit-tested.
- `Tests/EditMode` - 92 NUnit tests named `TC_<ID>_...` (assembly `RogueMini.Tests`).
- `Scenes`, `Prefabs` (Coin, Potion), `Art` (4 simple sprites), `Editor` (opens the scene on first start).

## Tests and report
1. Window > General > Test Runner > **EditMode** > **Run All** (92 tests). Filter by Category
   (Verification, Correctness, Robustness, Safety, Reliability, Sensitivity, Redundancy,
   Restriction, Partition, Pairwise, Visibility, Feedback).
2. Optional coverage (downloads the Code Coverage package): Window > Package Manager > Unity Registry >
   Code Coverage; then Window > Analysis > Code Coverage, include assembly RogueMini.Core.
3. Type the results into `report_tools/data/results.csv`, then run
   `cd report_tools && python build_report.py` (needs Python with reportlab and Pillow).

## Filling report_tools/data/results.csv
- Test rows (H01...G05): status column = PASS or FAIL; notes = optional comment.
- ENV:unity / ENV:date: type the Unity version / date in the status column.
- COV:<Class>:line / :branch: coverage percentage from the Code Coverage report, in the status column.
- MUT:<id>: status = KILLED or SURVIVED; notes = failing test IDs.
- PLAY:AT-01...AT-09: status = PASS or FAIL; notes = short comment.
- PLAYER:1..3: leave status empty; notes = `alias; understood controls (Y/N); fun 1-5; difficulty 1-5; comment`.
- INC:1: status = OPEN or RESOLVED; notes = real failure found while running the tests (adds row INC-04).
