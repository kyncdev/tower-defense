# Tower Defense

A 2D tower defense game made in Unity with C#. Enemies come down three roads, meet at a crossroads and march on your castle. You have only eight build spots, so where you put each unit is the whole game.

End-of-term project for the Game Development course (MOGP201) at Istanbul Arel University, Fall 2026.

![Gameplay: wave 4, all three roads open](screenshots/gameplay.png)

## How to play

You start with **15 lives** and **130 gold**. Survive all **five waves** to win; lose all your lives and it's game over.

| Action | Control |
|---|---|
| Pick a unit | Click a unit button, or press **1–4** |
| Place it | Left-click an empty build spot |
| Cancel | Right-click or **Esc** |
| Start the next wave | **Space**, or the **Dalgayı Başlat** (Start Wave) button |

Killing enemies earns gold and score. A goblin or wolf that reaches the castle costs 1 life, an ogre costs 3.

## Units

| Unit | Cost | Role |
|---|---|---|
| Knight (Şövalye) | 40 gold | Close-range fighter |
| Archer (Nişancı) | 60 gold | Shoots arrows |
| Mage (Büyücü) | 90 gold | Shoots fireballs |
| Priest (Rahip) | 70 gold | Doesn't attack: speeds up nearby units |

Units attack any enemy that enters their range on their own. Range is shown as a circle while you place a unit.

![Placing a unit, with its range shown](screenshots/placing-units.png)

## Level design

- **Plus-shaped map:** enemies come in on three arms of the plus and the castle sits on the fourth.
- **Eight build spots,** two in each corner of the plus, so every placement is a real decision.
- **Three enemy types:** goblins, wolves and ogres.
- **Difficulty ramps by opening roads:** wave 1 uses only the left road, wave 2 adds the top road, and from wave 3 all three are open.
- After balance testing showed the game was too easy, I raised the enemy counts in the later waves.

![Game over screen with restart](screenshots/game-over.png)

## How it's built

- **Unity 6.5** (6000.5.10f1), Universal 2D template, **C#**, Unity UI, Input System
- One scene. **Restart** reloads it with `LoadScene`.
- **Manager objects:** `GameManager` (rules, lives, gold, win/lose), `WaveManager` (waves and spawning), `BuildManager` (input and placement), `UIManager`, `SoundManager`
- **Enemies** follow waypoints, moving with `Rigidbody2D.MovePosition` in `FixedUpdate`, so speed doesn't depend on frame rate.
- **The castle** uses a trigger collider: an enemy tagged `Enemy` that enters it calls `ReachBase()`, which removes lives and destroys the enemy.
- **Units, enemies, projectiles and effects** are prefabs created with `Instantiate`.
- An **Editor** script (`GameSetup`) builds the prefabs and the scene. It isn't included in the game build.
- Includes sound effects and background music, and a **Windows build** was made.

![Unity Editor: Hierarchy and WaveManager](screenshots/unity-editor.png)

### A bug I fixed

When the scene was first set up, I got a `MissingReferenceException`. The prefabs were created first and a new scene was opened after them, which made Unity drop the prefab references from memory. Opening the scene before creating the prefabs fixed it.

## What I'd add next

- Upgrading and selling units
- Enemies that attack your units
- A main menu
- A second map

## Credits

The game idea, map layout and the four characters are my own. The C# scripts, scene setup, art and sounds were made with the help of the AI tool Claude (Anthropic). No Asset Store packages, ready-made sprites or stock sounds were used.

---

**Serdar Acar** · [LinkedIn](https://www.linkedin.com/in/serdar-acar-0a8962389) · acarserdar147@gmail.com
