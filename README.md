# GameDev — lcevelik's Godot Projects

A monorepo containing Godot 4 C# game projects built with the help of [Godogen](https://github.com/htdt/godogen).

## Projects

### carnival-row/
**Carnival Row: The Cartographer's Daughter** — A 2D narrative sidescroller RPG set in a dark, Edwardian-steampunk fantasy city. Inspired by the Carnival Row universe.

- **Engine:** Godot 4.6 C# / .NET
- **Genre:** Narrative RPG / Sidescroller
- **Features:** Branching dialogue with skill checks, Cypher System-inspired stats (Might/Speed/Intellect), faction reputation, real-time combat, procedural backgrounds, achievement system, inventory, journal
- **Play time:** ~45-60 min for a full playthrough
- **Status:** Playable, multi-act story complete

### godogen-test-game/
**Maze Key Collector** — A minimal top-down maze game built as a godogen test/demo project.

- **Engine:** Godot 4 C# / .NET
- **Genre:** Puzzle / Maze
- **Features:** Key collection, door unlocking, HUD
- **Status:** Proof-of-concept

### godogen/ (submodule)
[Godogen](https://github.com/htdt/godogen) — An autonomous development pipeline that turns a natural-language game brief into a playable Godot or Bevy project.

## Quick Start

```bash
# Clone with submodules
git clone --recurse-submodules git@github.com:lcevelik/gamedev.git

# Or after clone:
git submodule update --init --recursive

# Open in Godot
# File > Open Project > select carnival-row/ or godogen-test-game/
```

## Architecture

Both game projects use Godot 4 with C#/.NET. All art is procedurally drawn using Godot's `_Draw()` API — no external image assets are required for the core gameplay.

## License

Individual projects retain their own licenses. Godogen is MIT-licensed.
