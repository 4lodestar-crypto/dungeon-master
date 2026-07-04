# Dungeon Master — Modernised Rebuild (V0)

## Premise
A flatscreen Unity 6 modernisation of FTL's 1987 classic *Dungeon Master*. Same core loop — real-time first-person grid-crawler, party management, spell-mixing, puzzle-heavy dungeon — rebuilt with modern controls, UI, and tooling. Later mined for design patterns to inform Dungeon VR.

## Engine & Stack
- **Unity 6 LTS** (6000.x) — same version as Dungeon VR
- **UI Toolkit** for menus / HUD
- **Input System** package (new Unity input stack)
- **Addressables** for dungeon asset streaming (gains experience for VR)

## V0 Scope — "Playable Dungeon, One Party"

### Core Gameplay
- [x] Grid-snapped movement: WASD/arrows step one tile, Q/E turn 90° — *optional* smooth mouse-look as toggle
- [x] Party of 4 champions: create, name, stat (strength, dexterity, wisdom, vitality, etc.)
- [x] Real-time with stamina clock — actions consume stamina, rest to recover, monster turns tick on move
- [x] First-person view: camera locked to party position, rotates with turns
- [x] Basic combat: click a direction to attack adjacent tile, damage rolls based on weapon + strength, monster HP

### Spell System
- [x] 4-element mixing: Fire, Water, Earth, Air runes
- [x] Spell panel: drag runes into mixing slots, cast on confirm
- [x] ~8 starter spells (Fireball, Heal, Light, Shield, etc.)
- [x] Spell success chance based on wisdom + class affinity

### Dungeon
- [x] One hand-crafted dungeon floor (~30 tiles) — tutorial / intro floor
- [x] Tile types: floor, wall, door (locked/unlocked), pressure plate, teleporter, pit
- [x] Items on floor: pick up, equip, drop
- [x] Pressure plates trigger: door open, trap activate, teleporter enable

### Inventory & Equipment
- [x] Backpack system (container slots, weight limit)
- [x] Equipment slots: weapon, shield, helm, torso, legs, feet, hands, neck, ring x2
- [x] Click-and-drag items between inventory, equipment, floor
- [x] Tooltips on hover: name, stats, description

### Saving
- [x] Save anywhere (json serialisation)
- [x] Load game from title screen
- [x] Save slot management (3 slots)

### UI / QoL (Modernisation)
- [x] Resolution-independent UI Toolkit interface
- [x] Auto-map overlay (M key to toggle; fog-of-war tiles explored)
- [x] Mouse-look toggle (smooth orbit camera vs grid-snap camera)
- [x] Quest log / journal for in-game hints
- [x] Tooltips everywhere

### Non-Goals (V1+)
- Multiple dungeon floors
- Monster variety (V0 has 3 types: rat, skeleton, mummy)
- Sound / music
- Character portraits / animated sprites
- Campaign / story
- Modding / custom dungeons
- Multiplayer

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
│   │   └── Dungeon_Floor1.unity
│   ├── Art/
│   │   ├── Textures/      — Wall/floor tiles, UI sprites
│   │   └── Materials/
│   ├── UI/
│   └── Settings/
│       └── InputSystem/
├── Packages/
├── ProjectSettings/
└── SCOPE.md
```

## CI / GitHub
- GitHub repo: `4lodestar-crypto/dungeon-master`
- CI: game-ci/unity-builder@v4 (same as Dungeon VR — will need UNITY_SERIAL resolved or a different license)
- Build target: Windows standalone (flatscreen)

## Team Allocation
| Specialist | Work |
|---|---|
| **gameplay-systems** | Core loop, combat, stats, grid movement, stamina clock |
| **level-content** | Floor 1 dungeon design, pressure plates, puzzles |
| **art-asset** | Tile textures, UI sprites, item icons, champion stats screen |
| **networking-architect** | Save system JSON serialisation, CI pipeline setup |
| **qa-test** | Playtest V0, edge cases, regression |
