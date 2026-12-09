Assignment 02 - Combat System
Game Development in Game Engines (203.7000)
Kristina Pugachev & Naji Kayal

How to run
----------
Open the Unity project in the "Assignment_02" folder (Unity 6000.3.26f1),
open the scene Assets/Scenes/Assignment_02.unity and press Play.

Controls
--------
W / A / S / D   - walk
Left mouse      - punch

Rules
-----
- You and one enemy start with 100 health. Your punch deals 50 damage.
- The enemy walks toward you and punches when you are in range, waiting 2 seconds between attacks.
- When the game starts, one enemy type is chosen at random:
    Normal enemy - 30 damage per punch
    Strong enemy - 60 damage per punch, tinted green
- Hitting the enemy cancels its current attack and restarts its 2-second timer.
- Bring the enemy to 0 health to win; if your health reaches 0, you lose.
  A centered "You Won" / "You Lose" message is shown, and every health change is printed to the Console.
- Bonus: after the enemy dies it blinks for 1 second and disappears.

Project structure
-----------------
Assets/Scenes/Assignment_02.unity    - the game scene
Assets/Scripts/                      - all game scripts
    Player, PunchHitbox              - player movement, punching, punch hit detection
    HealthScript                     - shared health for the player and the enemy
    GameUIManager                    - end-of-game message
    EnemyController                  - enemy chase, attack loop, hurt / death, death blink
    EnemyRangeDetector               - tells the enemy when the player is in attack range
    EnemyPunchHitbox                 - enemy punch hit detection
    EnemySpawner                     - picks a random enemy type and spawns it at the spawn point
    UtilityFunctions                 - IsAnimationFinished (from class)
Assets/Prefabs/                      - Player, Enemy (base), Enemy_Normal and Enemy_Strong (Prefab Variants), EnemySpawner
Assets/Characters/Player, /Enemy     - Animator Controllers and animation clips
Assets/DouglasAvila/                 - "Cobra Robot - Character Pack" from the Unity Asset Store (sprites and source clips)

Work split
----------
Kristina: player, health system, UI.
Naji: enemy, combat rules, enemy types and spawner, bonus, integration.
