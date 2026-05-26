# Maze Key Collector

## Dimension: 2D

## Input Actions

| Action | Keys |
|--------|------|
| move_up | W, Up |
| move_down | S, Down |
| move_left | A, Left |
| move_right | D, Right |

## Scenes

### Main
- **File:** res://scenes/main.tscn
- **Root type:** Node2D
- **Children:** TileMap-style walls (StaticBody2D nodes), placed Key instances, placed Door instances, Player, CanvasLayer (HUD)

### Player
- **File:** res://scenes/player.tscn
- **Root type:** CharacterBody2D
- **Children:** CollisionShape2D, ColorRect (visual 32×32 cyan square)

### Key
- **File:** res://scenes/key.tscn
- **Root type:** Area2D
- **Children:** CollisionShape2D, ColorRect (24×24 colored square)

### Door
- **File:** res://scenes/door.tscn
- **Root type:** StaticBody2D
- **Children:** CollisionShape2D, ColorRect (32×64 or 64×32 colored rectangle)

## Scripts

### PlayerController
- **File:** res://scripts/PlayerController.cs
- **Extends:** CharacterBody2D
- **Attaches to:** Player:Player
- **Signals emitted:** KeyCollected(string color), DoorOpened(string color)

### KeyItem
- **File:** res://scripts/KeyItem.cs
- **Extends:** Area2D
- **Attaches to:** Key:Key
- **Signals emitted:** Collected(string color)

### DoorItem
- **File:** res://scripts/DoorItem.cs
- **Extends:** StaticBody2D
- **Attaches to:** Door:Door

### GameManager
- **File:** res://scripts/GameManager.cs
- **Extends:** Node
- **Autoload name:** GameManager
- **Signals emitted:** KeyCountChanged(int count), GameWon

### HUDController
- **File:** res://scripts/HUDController.cs
- **Extends:** CanvasLayer

## Signal Map

- Key:Key.Collected -> GameManager.OnKeyCollected
- GameManager.KeyCountChanged -> HUDController.OnKeyCountChanged
- GameManager.GameWon -> HUDController.OnGameWon

## Build Order

1. dotnet build
2. scenes/BuildPlayer.cs → scenes/player.tscn
3. scenes/BuildKey.cs → scenes/key.tscn
4. scenes/BuildDoor.cs → scenes/door.tscn
5. scenes/BuildMain.cs → scenes/main.tscn (depends: player.tscn, key.tscn, door.tscn)

## Asset Hints

- None — all visuals are solid-color rectangles drawn at runtime
