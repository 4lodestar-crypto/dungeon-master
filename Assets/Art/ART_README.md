# Dungeon Master V0 — Placeholder Art Guide

> **Status:** Placeholder — all assets are procedurally generated with Unity terrain-style
> colors. **Replace with final art before production release.**

---

## Asset Inventory

### 1. Tile Textures (`Assets/Art/Tiles/`)

All tiles are 256×256 PNG, intended for use with **URP Lit shader** on Quad or custom
mesh faces. Configured for `TextureWrapMode.Repeat` and `FilterMode.Bilinear`.

| Folder | File(s) | Variants | Description |
|--------|---------|----------|-------------|
| `Floor/` | `dm_floor_00`–`03` (×4) | 4 variants | Grey-brown stone floor with grain noise and crack lines. Grid-aligned at 128px. |
| `Wall/` | `dm_wall_N`, `_E`, `_S`, `_W` (×4) | 4 cardinal directions | Stone block wall with horizontal mortar lines and alternating vertical joins. Edge-darkened for depth. |
| `Door/` | `dm_door_closed`, `_open`, `_locked`, `_arch` (×4) | 4 states | closed=wooden planks+handle, open=dark opening+floor, locked=with keyhole, arch=stone archway. |
| `Teleporter/` | `dm_teleporter_idle`, `_active`, `_blue`, `_red` (×4) | 4 variants | Circular magical platforms with runic rings. Active glows cyan. Blue/red = team/color variants. |
| `PressurePlate/` | `dm_pressureplate_unpressed`, `_pressed`, `_trapped`, `_solved` (×4) | 4 states | Floor-level plates with bevel edges. Pressed=sunk+glow. Trapped=skull warning. Solved=green. |

### 2. UI Sprites (`Assets/Art/UI/`)

All UI sprites are RGBA PNG, import as `Sprite (2D and UI)`.

#### Spell Panel (`SpellPanel/`)
- **`spell_panel_bg.png`** (400×300) — Dark parchment-style panel with rounded corners
  and decorative corner runes.

#### Inventory (`Inventory/`)
- **`inventory_slot.png`** (80×80) — Square slot with dark bg, purple border, cross-hair guides.

#### Buttons (`Buttons/`)
- **`btn_normal.png`** (160×40) — Default dark button.
- **`btn_hover.png`** (160×40) — Brighter variant for hover state.
- **`btn_pressed.png`** (160×40) — Darker variant for pressed state.

#### Rune Icons (`Runes/`)
- **`rune_fire.png`** (64×64) — Orange-red flame triangle.
- **`rune_water.png`** (64×64) — Blue wave with droplet.
- **`rune_earth.png`** (64×64) — Green diamond/crystal.
- **`rune_air.png`** (64×64) — Cyan swirl/spiral.

All runes have a dark circular background with colored border and an inner symbol.

#### Bars (`Bars/`)
- **`health_bg.png`** / **`health_fill.png`** (200×20) — Red HP bar background and fill.
- **`stamina_bg.png`** / **`stamina_fill.png`** (200×20) — Blue stamina bar background and fill.

### 3. Champion Stat Screen (`Assets/Art/Champion/`)
- **`champion_stat_screen.png`** (600×400) — Full layout mockup showing portrait area,
  name/level, six stats (STR/DEX/CON/INT/WIS/CHA), HP/Mana/Stamina bars,
  six equipment slots, and resistances grid.

---

## Setup Instructions

### Step 1 — Import Textures
The PNG files are already in `Assets/Art/`. Unity will import them automatically.
If textures look grey/pink in the editor, reimport them via:
> **Right-click** `Assets/Art/` → **Reimport**

### Step 2 — Create Materials
Run the setup script:
> **Menu** → **Assets** → **Dungeon Master** → **Setup Placeholder Art Materials**

This creates:
- `Assets/Art/Materials/` — URP Lit materials for all tiles
- Configures all UI textures as Sprite mode
- Sets smoothness/metallic to near-zero for stone look

### Step 3 — Assign to Prefabs
After material creation, assign materials to tile/UI prefabs:
- `Assets/Prefabs/Tiles/` — Assign `Mat_Floor_*` to floor tiles, `Mat_Wall_*` to walls, etc.
- `Assets/Prefabs/UI/` — Assign sprite references to UI Image components.

---

## Replacement Roadmap

When commissioning/purchasing final art, replace in this priority order:

### Priority 1 — Tile Textures (core gameplay visibility)
| Asset | What to replace | Recommended spec |
|-------|-----------------|------------------|
| Floor | `dm_floor_*.png` | 256×256 or 512×512 PBR tileable |
| Wall  | `dm_wall_*.png`  | 512×512 PBR tileable, 4-direction variants |
| Door  | `dm_door_*.png`  | 256×256, match grid scale |

### Priority 2 — UI (player interaction)
| Asset | What to replace | Recommended spec |
|-------|-----------------|------------------|
| Runes | `rune_*.png` | 64×64 vector or high-res stylized icons |
| Buttons | `btn_*.png` | 9-slice sprite, 3 states |
| Bars | `health_fill.png`, `stamina_fill.png` | Gradient fill textures |

### Priority 3 — Screens (final polish)
| Asset | What to replace | Recommended spec |
|-------|-----------------|------------------|
| Champion screen | `champion_stat_screen.png` | Composite UI layout — replace with actual UI prefab |
| Spell panel | `spell_panel_bg.png` | 9-slice background |
| Inventory slot | `inventory_slot.png` | 9-slice or single sprite |

### Art Style Guidelines (for final art)
- **Style:** Clean, readable fantasy — think *Legend of Grimrock* but modern
- **Color palette:** Muted earth tones (stone: #6B6359), magical accents (cyan/orange)
- **Lighting:** Works with URP Lit shader — use albedo + normal maps for tiles
- **Scale:** 1 Unity unit = 1 tile (texture maps to 1×1 quad at 256px)

---

## Technical Notes

- **Shader:** URP Lit (`Universal Render Pipeline/Lit`) for all tile materials.
- **Sprite Settings:** UI sprites use `Sprite (2D and UI)` import type, `Bilinear` filter.
- **Texture Sizes:** Tiles are 256×256 (power of 2, good for POT compression).
- **Alpha:** UI sprites use RGBA for transparency. Tile textures are opaque RGB.
- **Generator script:** `Assets/Editor/GeneratePlaceholderArt.py` — re-run to regenerate
  all placeholder textures if originals are lost.

---

*Last updated: July 2026 — Dungeon Master V0*
