# Dungeon Master — Project Context

## Overview
Flatscreen Unity 6 LTS modernised rebuild of FTL's 1987 classic *Dungeon Master*.
Grid-based real-time first-person dungeon crawler with spell mixing, party combat, and puzzle-heavy levels.

## Key Constraints
- **Unity 6 LTS** (6000.4.10f1) — same version as Dungeon VR
- **Flatscreen** — no VR packages, no XR dependencies
- **Windows standalone** target (CI builds StandaloneWindows64)
- **Personal license** — CI uses UNITY_LICENSE (not UNITY_SERIAL)

## Project Structure
```
C:\Projects\DungeonMaster\
├── Assets/
│   ├── Scripts/
│   │   ├── Core/          — GameManager, PartyManager, GridManager
│   │   ├── Combat/        — CombatSystem, DamageCalc, MonsterAI
│   │   ├── Spells/        — SpellSystem, RuneMixer, SpellEffect
│   │   ├── Inventory/     — InventorySystem, ItemData, Equipment
│   │   ├── Dungeon/       — TileMap, GridBuilder, Triggers
│   │   ├── UI/            — HUD, SpellPanel, InventoryPanel, Map
│   │   └── Save/          — SaveManager, Serialization
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Art/
│   │   ├── Textures/
│   │   └── Materials/
│   └── Tests/
│       └── EditMode/
├── Packages/
├── ProjectSettings/
└── SCOPE.md
```

## V0 Goals
- Grid-snapped movement (WASD + Q/E turn, optional smooth mouse-look)
- Party of 4 champions (create, name, stats)
- 4-element spell mixing (Fire, Water, Earth, Air), ~8 spells
- 1 hand-crafted dungeon floor (~30 tiles)
- Pressure plates, doors, teleporters
- Inventory + equipment (click-and-drag)
- Auto-map overlay
- Save/load (3 slots, JSON)

## Team
- **Halk (Captain)** — me, routing and orchestrating
- **gameplay-systems** — core loop, combat, grid movement
- **level-content** — dungeon design, puzzles
- **art-asset** — textures, UI sprites, icons
- **networking-architect** — save system, CI
- **qa-test** — playtesting, regression

## CI
- game-ci/unity-builder@v4 on GitHub Actions
- EditMode tests on push/PR
- Build artifact on success
- See .github/workflows/ for details
