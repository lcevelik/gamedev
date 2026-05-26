# Game Plan: Maze Key Collector

## Risk Tasks

_(none — no procedural generation, no complex animations, no shaders)_

## Main Build

Top-down 2D maze game. Player moves through a hand-crafted maze collecting colored keys to unlock matching colored doors. All visuals are solid-color geometric shapes.

Systems:
- Player movement (CharacterBody2D, WASD/arrows, top-down)
- Key collectibles (Area2D, disappear on pickup)
- Doors (StaticBody2D, disabled collision + color change when unlocked)
- GameManager autoload (tracks keys held, win/lose state)
- HUD (key count display, win message)
- Main scene: static maze walls + placed keys + placed doors

- **Assets needed:** none — all visuals are ColorRect / procedural polygons

- **Verify:**
  - Player moves in all four directions, collides with walls
  - Keys disappear on collection, HUD key count increments
  - Door blocks passage when locked; opens (collision disabled, color changes) when player has matching key
  - Win message shown when all doors opened or exit reached
  - No missing resources, no compiler errors
  - **Presentation proof bundle:** `screenshots/result/1/` with raw frames and `video.mp4`

## Task Status

- [ ] Scaffold (project.godot, .csproj, stubs, STRUCTURE.md)
- [ ] Implement scripts (Player, Key, Door, GameManager, HUD)
- [ ] Build scenes (player.tscn, key.tscn, door.tscn, main.tscn)
- [ ] Verify build + headless quit
- [ ] Capture proof bundle
