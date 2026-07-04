# Dungeon Master — Level Format Specification

> **Version:** 1.0  
> **Scope:** V0 hand-crafted dungeon floors and V1+ procedurally generated floors  
> **Serialization:** JSON (UTF-8, no BOM)

---

## 1. Overview

A level (dungeon floor) is a **grid-based** 2D map composed of tiles. Each tile occupies one cell at an integer `(x, y)` coordinate. The origin `(0, 0)` is the top-left corner. The positive Y axis extends downward (row index), matching Unity's 2D array convention.

The format supports:
- Six tile types: `floor`, `wall`, `door`, `pressure_plate`, `teleporter`, `pit`
- Item placements on floor tiles
- Monster spawns with patrol / guard behaviour
- Trigger links: pressure plates activate doors, teleporters, or pits
- Inscriptions (wall texts) for lore and hints
- Fog-of-war data per tile
- Hooks for procedural generation

---

## 2. File Structure

```json
{
  "meta": { ... },
  "tiles": [ ... ],
  "items": [ ... ],
  "monsters": [ ... ],
  "triggers": [ ... ],
  "inscriptions": [ ... ],
  "playerStart": { ... },
  "exit": { ... },
  "procedural": { ... }
}
```

---

## 3. Top-Level Fields

### 3.1 `meta`

| Field         | Type   | Description                                    |
|---------------|--------|------------------------------------------------|
| `index`       | int    | Floor number (0-based, 0 = intro/tutorial)     |
| `name`        | string | Display name shown on auto-map / HUD           |
| `width`       | int    | Grid width in tiles                            |
| `height`      | int    | Grid height in tiles                           |
| `difficulty`  | int    | 0–10, affects monster stat scaling             |
| `author`      | string | "hand-crafted" or generator identifier         |
| `created`     | string | ISO 8601 date                                  |
| `description` | string | Brief design notes (dev-only)                  |

### 3.2 `tiles`

Array of tile objects. Each tile:

| Field         | Type   | Required | Description                                           |
|---------------|--------|----------|-------------------------------------------------------|
| `x`           | int    | yes      | Column (0-based)                                      |
| `y`           | int    | yes      | Row (0-based, positive = down)                        |
| `type`        | string | yes      | One of: `floor`, `wall`, `door`, `pressure_plate`, `teleporter`, `pit` |
| `variant`     | int    | no       | Visual variant index (0 = default), for art diversity |
| `rotation`    | int    | no       | 0/90/180/270 degrees for directional tiles            |
| `doorState`   | string | no       | `"open"`, `"closed"`, `"locked"` (default: `"closed"`) |
| `keyId`       | string | no       | Required key ID for locked doors                      |
| `locked`      | bool   | no       | Whether the door starts locked (default: false)       |
| `teleportTarget` | object | no    | Destination for teleporter tiles (see §3.2.1)         |
| `pitClosed`   | bool   | no       | Whether a pit starts closed/covered (default: false)  |
| `pitDamage`   | int    | no       | HP damage when falling into a pit (default: 10)       |
| `hidden`      | bool   | no       | Tile hidden until revealed by trigger (default: false)|
| `tags`        | string[] | no    | Arbitrary tags for scripts to query                   |

#### 3.2.1 `teleportTarget`

```json
{
  "map": 1,          // target floor index (-1 = same floor)
  "x": 5,
  "y": 3,
  "direction": "south"  // optional facing after teleport
}
```

#### 3.2.2 Tile Visual Categories

| `type`             | Description                              |
|--------------------|------------------------------------------|
| `floor`            | Walkable ground, no obstruction          |
| `wall`             | Impassable, blocks movement and LOS      |
| `door`             | Can be opened (unlocked), locked (needs key), or triggered |
| `pressure_plate`   | Walkable, fires trigger when stepped on  |
| `teleporter`       | Walkable, transports to target tile      |
| `pit`              | Trap hole; walkable if closed, damaging if open |

---

### 3.3 `items`

Array of item placements on floor tiles.

| Field      | Type     | Description                                          |
|------------|----------|------------------------------------------------------|
| `id`       | string   | Unique identifier (e.g. `"item_001"`)               |
| `x`        | int      | Tile X coordinate                                    |
| `y`        | int      | Tile Y coordinate                                    |
| `entries`  | string[] | Item names as they appear in the game                |
| `container`| string   | Optional container type: `"chest"`, `"urn"`, `"none"`|
| `hidden`   | bool     | Hidden until uncover condition met                   |
| `quantity` | int      | Stackable item count (default: 1)                    |
| `charges`  | int      | For items with charges (wands, torches)              |

Example:
```json
{ "id": "item_001", "x": 3, "y": 4, "entries": ["Torch (Charges=15)"] }
{ "id": "item_002", "x": 5, "y": 6, "entries": ["Gold Key"], "container": "chest" }
```

---

### 3.4 `monsters`

Array of monster spawns.

| Field         | Type     | Description                                            |
|---------------|----------|--------------------------------------------------------|
| `id`          | string   | Unique identifier (e.g. `"mon_001"`)                  |
| `x`           | int      | Spawn tile X                                           |
| `y`           | int      | Spawn tile Y                                           |
| `type`        | string   | Monster species: `"rat"`, `"skeleton"`, `"mummy"`      |
| `count`       | int      | Number of this monster on this tile (default: 1)       |
| `behaviour`   | string   | `"patrol"`, `"guard"`, `"sleep"`, `"ambush"`           |
| `patrolPath`  | int[][]  | Array of `[x, y]` waypoints for patrol behaviour       |
| `sightRange`  | int      | Tiles of detection range (default: 5)                  |
| `aggroRange`  | int      | Tiles before monster pursues (default: 2)              |
| `loot`        | string[] | Optional items dropped on death                        |
| `respawn`     | bool     | Whether monster respawns after kill (default: false)   |
| `generator`   | bool     | Tile acts as monster generator (spawns periodically)   |

Example:
```json
{
  "id": "mon_001",
  "x": 6, "y": 1,
  "type": "rat",
  "count": 2,
  "behaviour": "guard",
  "sightRange": 4,
  "loot": ["Corn", "Cheese"]
}
```

---

### 3.5 `triggers`

Array of trigger links connecting activators to responses.

| Field        | Type     | Description |
|--------------|----------|-------------|
| `id`         | string   | Unique ID   |
| `activatorType` | string | `"pressure_plate"`, `"button"`, `"item_deposit"`, `"monster_death"`, `"spell_cast"`, `"proximity"` |
| `activatorTile` | object | `{ x, y }` — position of the activator |
| `responseType`  | string | `"door_open"`, `"door_close"`, `"wall_reveal"`, `"wall_hide"`, `"pit_open"`, `"pit_close"`, `"teleporter_enable"`, `"teleporter_disable"`, `"message"`, `"spawn_monsters"` |
| `responseTiles` | array  | Array of `{ x, y }` target tile positions |
| `triggerOnce`   | bool   | Fire only once (default: true) |
| `delay`         | number | Seconds before response activates (default: 0) |
| `staysOpen`     | bool   | For doors: stays open after trigger (default: true) |
| `invert`        | bool   | Invert trigger logic (e.g. plate opens when UNstepped, default: false) |

Example:
```json
{
  "id": "trig_001",
  "activatorType": "pressure_plate",
  "activatorTile": { "x": 2, "y": 5 },
  "responseType": "door_open",
  "responseTiles": [
    { "x": 1, "y": 4 },
    { "x": 5, "y": 6 }
  ],
  "triggerOnce": false,
  "delay": 0.5
}
```

---

### 3.6 `inscriptions`

Wall text / plaque data (visible when facing the tile from an adjacent floor tile).

| Field   | Type   | Description                         |
|---------|--------|-------------------------------------|
| `id`    | string | Unique identifier                   |
| `x`     | int    | Wall tile X                         |
| `y`     | int    | Wall tile Y                         |
| `text`  | string | The displayed text                  |
| `facing`| string | Which side the text is on: `"north"`, `"south"`, `"east"`, `"west"` |
| `visibleInGame` | bool | Whether players can see it normally (default: true) |

Example:
```json
{ "id": "ins_001", "x": 4, "y": 3, "text": "Hall Of Champions", "facing": "south" }
```

---

### 3.7 `playerStart`

Defines where the party spawns when entering this floor.

| Field       | Type   | Description                                      |
|-------------|--------|--------------------------------------------------|
| `x`         | int    | Spawn tile X                                     |
| `y`         | int    | Spawn tile Y                                     |
| `direction` | string | Initial facing: `"north"`, `"south"`, `"east"`, `"west"` |

---

### 3.8 `exit`

Exit point(s) to the next floor.

| Field       | Type   | Description                                      |
|-------------|--------|--------------------------------------------------|
| `type`      | string | `"stairs"`, `"teleporter"`, `"door"`             |
| `x`         | int    | Exit tile X                                      |
| `y`         | int    | Exit tile Y                                      |
| `targetMap` | int    | Floor index this leads to                        |
| `targetX`   | int    | Destination X on target floor                    |
| `targetY`   | int    | Destination Y on target floor                    |

---

### 3.9 `procedural` — Generation Hooks

Metadata for procedural generation systems (V1+).

| Field                | Type     | Description                                        |
|----------------------|----------|----------------------------------------------------|
| `generator`          | string   | Generator name (e.g. `"bsp_rooms"`, `"cellular"`) |
| `seed`               | int      | RNG seed for reproducibility                       |
| `roomCount`          | int      | Target number of rooms                             |
| `minRoomSize`        | int      | Minimum room width/height                          |
| `maxRoomSize`        | int      | Maximum room width/height                          |
| `corridorWidth`      | int      | Corridor width in tiles (1 or 2)                   |
| `enemyDensity`       | float    | 0.0–1.0 monster spawn density                      |
| `itemDensity`        | float    | 0.0–1.0 loot placement density                     |
| `treasureRooms`      | int      | Number of special treasure rooms                   |
| `puzzleCount`        | int      | Target number of pressure-plate puzzles            |
| `theme`              | string   | Visual theme: `"dungeon"`, `"cave"`, `"temple"`   |
| `difficultyCurve`    | string   | `"flat"`, `"increasing"`, `"peaked"`               |
| `allowLoops`         | bool     | Allow non-linear connections                       |
| `deadEndChance`      | float    | 0.0–1.0 chance of dead-end branches                |

Example:
```json
{
  "generator": "bsp_rooms",
  "seed": 42,
  "roomCount": 8,
  "minRoomSize": 4,
  "maxRoomSize": 8,
  "corridorWidth": 1,
  "enemyDensity": 0.3,
  "itemDensity": 0.15,
  "puzzleCount": 2,
  "theme": "dungeon",
  "allowLoops": true,
  "deadEndChance": 0.2
}
```

---

## 4. Coordinate System

```
(0,0) ──── x+ (East) ────→
  │
  │  Tile (x, y)
  │
 y+
(South)
  │
  ↓
```

- X increases to the **right** (East)
- Y increases **downward** (South)
- Directions: `"north"` = (0, -1), `"south"` = (0, +1), `"east"` = (+1, 0), `"west"` = (-1, 0)
- All tiles outside the grid bounds are implicitly walls

---

## 5. Validation Rules

1. Every tile position must be unique (no overlapping tiles).
2. The player start tile must be a `floor` type.
3. Every `activatorTile` in `triggers` must correspond to a `pressure_plate` tile.
4. Every `responseTiles` in `triggers` must correspond to a `door` or `pit` tile.
5. Locked doors must have a matching `keyId` that appears in an `items` entry somewhere on the same floor.
6. Teleporter targets must exist as `floor` or `teleporter` tiles within the same map (or be marked `map: -1` for cross-floor).
7. Monster spawn tiles must be `floor` type.
8. Item placement tiles must be `floor` type.

---

## 6. Future Extensibility

| Version | Additions |
|---------|-----------|
| V1      | Multiple floors, `stairs_up`/`stairs_down` tile types, auto-map fog-of-war data |
| V2      | Switches/levers, timed doors, moving walls, water tiles, lava tiles |
| V3      | Procedural rooms via BSP / cellular automata, theme packs |
| V4      | Modding support — external `.json` level files loaded at runtime |
