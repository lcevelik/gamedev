# GameDev PROJECT.md

> Monorepo project tracker for lcevelik's Godot game projects.
> Last updated: 2026-05-26

---

## Goals

- Build narrative-driven games using Godot 4 C# with AI-assisted development (godogen)
- Carnival Row: deliver a complete, replayable dark-fantasy narrative RPG with branching story, combat, and faction systems
- Maintain a modular monorepo with shared tooling via godogen submodule
- Explore godogen pipeline for rapid game prototyping

---

## In Progress

- [ ] **Carnival Row** — Final polish pass on all 9 rooms' procedural backgrounds
- [ ] **Carnival Row** — Balance tuning for enemy difficulty across Story/Standard/Gruelling modes
- [ ] **Carnival Row** — Add remaining rooms to LocationScene procedural backgrounds (Apothecary, Tetterby, Finistere, Precinct6 currently use asset-based backgrounds only)

---

## To Do

### Carnival Row — High Priority
- [ ] **Save/Load system** — GameState has Reset() and FactionSystem has Snapshot()/Restore(), but no serialization to disk exists. Add JSON save files.
- [ ] **Title screen polish** — MainMenuScene exists but needs character creation flow testing across all 5 archetypes
- [ ] **Room asset coverage** — Underneath, Apartment, and Precinct6 lack asset-based backgrounds; only procedural drawing
- [ ] **Missing room: Precinct6 entry dialogue** — `precinct6_arrive` node needs to be added to StoryContent
- [ ] **Missing room: Finistere entry dialogue** — `finistere_arrive` node needs to be added to StoryContent

### Carnival Row — Medium Priority
- [ ] **Touch/mobile controls** — Currently keyboard-only; no virtual joystick or touch input
- [ ] **Accessibility** — No font size scaling, no colorblind mode, no screen reader support
- [ ] **Localization prep** — All strings hardcoded in English; need i18n extraction
- [ ] **Enemy variety expansion** — 7 enemy types exist; could add boss variants for Act climaxes
- [ ] **Item variety expansion** — Only 4 cypher items; more would add build diversity
- [ ] **Portrait art** — DialogueUI loads from `res://assets/generated/` but falls back to letter symbols; full portrait set needed

### Carnival Row — Low Priority
- [ ] **Music system** — AudioManager uses procedural synthesis; could add optional sample-based music
- [ ] **Minimap improvements** — MiniMapUI exists but may need room connection visualization
- [ ] **New Game+ rewards** — `prior_run_complete` flag exists but no exclusive content for replay

### godogen-test-game
- [ ] **Expand test game** — Currently minimal maze; add more mechanics to validate godogen pipeline
- [ ] **Add godogen integration tests** — Use this project as a CI testbed for godogen skill execution

### Infrastructure
- [ ] **CI/CD pipeline** — Add GitHub Actions for dotnet build verification on push
- [ ] **Shared code library** — Extract common patterns (procedural drawing, audio synthesis) into shared module

---

## Done

- [x] **Carnival Row** — Core architecture: GameState, DialogueEngine, SceneDirector singletons
- [x] **Carnival Row** — Full 3-act branching story in StoryContent.cs (~3000 lines, 200+ dialogue nodes)
- [x] **Carnival Row** — 5 character archetypes (Inspector, Smuggler, Soldier, Mima, Constable) with unique stats/skills
- [x] **Carnival Row** — 5 playable races (Human, Faerie, Trow, Faun, Kobold) with stat bonuses
- [x] **Carnival Row** — Cypher System-inspired 3-pool stat block (Might/Speed/Intellect)
- [x] **Carnival Row** — Real-time 2D combat with 7 enemy types, each with unique behaviors
- [x] **Carnival Row** — Faction reputation system (Constabulary, Black Ravens, Community) with 40+ flag-driven triggers
- [x] **Carnival Row** — Achievement system with 20 achievements
- [x] **Carnival Row** — Inventory UI with 4 cypher items (procedurally drawn icons)
- [x] **Carnival Row** — Procedural ambient audio synthesis (per-room oscillator profiles + SFX baking)
- [x] **Carnival Row** — 9 explorable rooms with unique procedural backgrounds and platforms
- [x] **Carnival Row** — Journal system with dynamic entries from dialogue choices
- [x] **Carnival Row** — Character creation scene (race + archetype selection)
- [x] **Carnival Row** — NPC wander AI, proximity detection, dialogue indicators
- [x] **Carnival Row** — Skill check system in dialogue (Persuasion, Detection, etc.)
- [x] **Carnival Row** — Rain/weather overlay for outdoor rooms
- [x] **Carnival Row** — Atmosphere overlay (vignette + fog)
- [x] **Carnival Row** — World map UI
- [x] **Carnival Row** — Stats HUD
- [x] **Carnival Row** — Pause menu
- [x] **Carnival Row** — Save indicator
- [x] **Carnival Row** — Difficulty levels (Story/Standard/Gruelling)
- [x] **Carnival Row** — Second playthrough gate (new dialogue for returning players)
- [x] **Carnival Row** — All procedural art (no external image dependencies for core gameplay)
- [x] **godogen-test-game** — Maze Key Collector prototype built with godogen
- [x] **Monorepo** — Unified repo structure with godogen as git submodule

---

## Blocked

- [ ] **Godot 4.6 .NET export templates** — Need to verify export templates are available for target platforms
- [ ] **Asset pipeline for portraits** — Depends on external tools (PixelLab, Tripo3D) which need API keys

---

## Releases

### v0.1.0 — Initial Monorepo (2026-05-26)
- Combined carnival-row-game-project, godogen-test-game, and godogen into single monorepo
- Carnival Row: playable 3-act story with combat, factions, achievements
- godogen-test-game: proof-of-concept maze game
- godogen: linked as git submodule at latest upstream

---

## Notes

### Architecture Decisions
- **All procedural art**: Every visual element (characters, backgrounds, UI, icons) is drawn at runtime using Godot's `_Draw()` API. Zero external image dependencies for core gameplay. This enables instant builds with no asset pipeline.
- **All procedural audio**: AudioManager synthesizes ambient drones and SFX using AudioStreamGenerator — no audio files needed. Each room has a unique harmonic profile.
- **Signal-driven architecture**: GameState emits FlagSet, DialogueEngine emits NodeChanged/ChoicesAvailable/DialogueEnded/SceneChangeRequested. Systems subscribe and react.
- **StoryContent as pure data**: The ~3000-line StoryContent.cs is a static class with zero Godot dependencies — pure C# data definitions. This makes it testable outside Godot.
- **Autoload singletons**: GameState, DialogueEngine, CombatManager, and FactionSystem are all autoloads, initialized before any scene.
- **SceneBuilder pattern**: `BuildMain.cs` generates `.tscn` files programmatically, keeping scene definitions in C# rather than binary Godot files.

### Code Metrics (Carnival Row)
- **Scripts**: 26 C# source files
- **StoryContent.cs**: ~3000 lines, ~200+ dialogue nodes, ~40+ branching choices
- **SceneDirector.cs**: ~1300 lines — largest orchestrator
- **Rooms**: 9 unique locations
- **Enemy types**: 7 (Chopper, BlackRaven, Constable, PactAgent, Vampire, Marrok, DreamSallow)
- **Factions**: 3 (Constabulary, Black Ravens, Community) with 40+ flag-to-reputation mappings
- **Achievements**: 20
- **Cypher items**: 4
- **Archetypes**: 5
- **Races**: 5

---

## Deep Code Analysis

### Strengths

1. **Exceptional narrative depth** — StoryContent.cs is a ~3000-line branching dialogue tree with 200+ nodes. The writing quality is remarkably high for a game project — atmospheric, morally complex, with genuine consequences for player choices. The Carnival Row worldbuilding is rich and consistent.

2. **Clean signal architecture** — The event-driven design (FlagSet -> FactionSystem, DialogueEnded -> SceneDirector) keeps systems decoupled. Adding new flag-reactive systems requires zero changes to existing code.

3. **Zero-dependency design** — All art, audio, and scenes are procedural. This is an impressive constraint that eliminates asset pipeline complexity and makes the project instantly buildable anywhere.

4. **Sophisticated combat system** — EnemyCharacter.cs implements a full state machine (Patrol/Chase/Attack/Dead/Stunned) with per-type stat tables, difficulty scaling, floating damage numbers, and special behaviors (Marrok charge bursts, Vampire lifesteal, DreamSallow intellect damage).

5. **Rich procedural audio** — AudioManager.cs implements real-time additive synthesis with LFO modulation, pink noise, and per-room harmonic profiles. The SFX baking approach (pre-computed WAV data) is efficient.

6. **Comprehensive NPC system** — NpcCharacter.cs handles proximity detection, wander AI, dialogue indicators, and physical blocking. The diamond-shaped "!" indicator with sine-wave bob is a nice UI touch.

### Issues & Recommendations

#### Critical

1. **No save/load persistence** — GameState.Reset() and FactionSystem.Snapshot()/Restore() exist but there's no serialization to disk. Players lose all progress on quit. Recommend: JSON serialization of GameState flags, journal, stats, inventory, faction rep, and current room.

2. **StoryContent.cs is monolithic** — At ~3000 lines, this single file contains the entire game's narrative. It should be split into per-act files (Act1Apartment.cs, Act1CarnivalRow.cs, Act2Docklands.cs, etc.) or loaded from JSON/external data files to enable non-programmer editing.

3. **Missing entry dialogue nodes** — SceneDirector references `precinct6_arrive` and `finistere_arrive` in EntryDialogue, but these may not exist in StoryContent.cs (truncation prevented verification). Missing nodes cause DialogueEngine to push warnings and end dialogue silently.

4. **No error handling on resource loading** — RoomScene.BuildBackground() loads textures with ResourceLoader.Load<Texture2D>() and logs warnings on failure, but DialogueUI.TryLoadPortrait() uses a bare catch{} that swallows all exceptions. This could hide filesystem permission errors.

#### Architecture

5. **Singleton proliferation** — GameState, DialogueEngine, CombatManager, FactionSystem, AudioManager, AchievementSystem, SceneDirector are all singletons. Consider a service locator pattern or dependency injection to improve testability.

6. **SceneDirector.cs is too large** — At ~1300 lines, it handles room management, NPC spawning, exit zones, fade transitions, journal, inventory, pause menu, main menu, character creation, save indicator, rain, atmosphere, achievements, and world map. Extract: RoomManager, NpcSpawner, TransitionManager, MenuManager.

7. **Hardcoded NPC definitions** — SceneDirector.RoomNpcs contains ~30 NPC definitions with hardcoded colors, positions, and flags. This should be data-driven (JSON/YAML) to enable content iteration without recompilation.

8. **No unit tests** — Zero test files for any game logic. GameState, DialogueEngine, PlayerStats, and FactionSystem are all testable as pure C# without Godot. Recommend: xUnit tests for flag propagation, dialogue traversal, stat calculations, and faction reputation updates.

#### Performance

9. **QueueRedraw every frame** — EnemyCharacter._Process(), InventoryUI._Process(), and NpcCharacter._Process() all call QueueRedraw() every frame. This forces a full redraw cycle even when nothing changes. Use dirty flags or only redraw on state change.

10. **StoryContent.BuildData() allocates 200+ objects on every call** — This is called once in DialogueEngine._Ready() so it's not a hot path, but the data should be cached or lazily initialized.

11. **AudioManager pushes samples every _Process frame** — This is correct for AudioStreamGenerator but the _Process frequency (monitor refresh rate) may cause buffer underruns on slow frames. Consider using _PhysicsProcess or a dedicated thread.

#### Security

12. **Debug autostart via /tmp file** — SceneDirector checks for `/tmp/godot_autostart` and auto-starts the game if found. This is a minor security concern in shared environments — any user can create this file to bypass the menu. Remove for production builds.

13. **No input validation on dialogue node IDs** — StoryContent uses string IDs that are referenced by other nodes. A typo creates a silent dead-end. Add a startup validation pass that verifies all NextId/AutoNext/FallbackId references exist.

#### Code Quality

14. **Inconsistent null handling** — Some singletons use `null!` initialization (GameState.Instance), others use nullable types (CombatManager.Instance?). Standardize on one pattern.

15. **Magic numbers in combat** — Attack cooldown (0.45f), attack range (90f), damage formulas, and XP tables are scattered as constants. Extract to a GameBalance static class or config file.

16. **LocationScene.cs only handles 5 of 9 rooms** — The DrawLocation() switch only covers mira_apartment, carnival_row, docklands, black_row, underneath. The other 4 rooms (Apothecary, Tetterby, Finistere, Precinct6) fall through to the default (Apartment) drawing. This means those rooms look wrong in the parallax background layer.

17. **WORLDBUILDING.md is unused** — The file exists with rich Carnival Row lore but nothing in the code references it. It's documentation-only. Consider extracting race/archetype descriptions into this file and having the character creation scene read from it.

### godogen-test-game Analysis

- **Simple and clean** — 6 scripts, all under 55 lines. Good demonstration of the godogen pipeline.
- **GameManager pattern** — Matches Carnival Row's singleton pattern, showing consistency.
- **Missing features from PLAN.md** — The plan mentions "Win message shown when all doors opened" — verify GameWon signal is properly connected to HUDController.
- **No game reset flow** — GameManager.Reset() exists but there's no UI to trigger it.

### godogen (submodule) Analysis

- **Well-organized** — Clean separation of shared/godot/bevy concerns.
- **Dual-agent support** — Publishes for both Claude Code and Codex from single source.
- **Capture-first philosophy** — Proof bundles (screenshots + video) provide visual verification.
- **Budget-aware** — Asset generation respects user-provided budgets.
