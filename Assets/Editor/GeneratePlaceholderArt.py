"""
Dungeon Master V0 — Placeholder Art Generator
Generates procedural placeholder textures for game development.
All textures are procedural (no external assets required).
Replace with real art when final assets are available.
"""
import os
from PIL import Image, ImageDraw, ImageFilter, ImageFont

BASE = r"C:\Projects\DungeonMaster\Assets\Art"

def ensure(path):
    os.makedirs(path, exist_ok=True)

# ── UTILITY ──────────────────────────────────────────────────────────────────

def stone_texture(w, h, base_rgb, seed_offset=0):
    """Create a procedural stone/rock texture."""
    img = Image.new("RGB", (w, h), base_rgb)
    draw = ImageDraw.Draw(img)
    rng = __import__("random").Random(seed_offset)
    # Noise grain
    for _ in range(w * h * 3):
        x = rng.randint(0, w - 1)
        y = rng.randint(0, h - 1)
        c = tuple(max(0, min(255, v + rng.randint(-12, 12))) for v in base_rgb)
        img.putpixel((x, y), c)
    # Crack lines
    for _ in range(rng.randint(3, 6)):
        cx, cy = rng.randint(0, w - 1), rng.randint(0, h - 1)
        pts = [(cx, cy)]
        for _ in range(rng.randint(4, 10)):
            cx += rng.randint(-3, 3)
            cy += rng.randint(-2, 2)
            pts.append((max(0, min(w-1, cx)), max(0, min(h-1, cy))))
        draw.line(pts, fill=(40, 35, 30), width=1)
    # Blur to soften
    img = img.filter(ImageFilter.SMOOTH_MORE)
    return img

def make_rune(size, shape_name, color):
    """Draw a simple rune symbol on a transparent background."""
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    cx, cy = size // 2, size // 2
    r = size // 3
    if shape_name == "fire":
        # Flame triangle
        pts = [(cx, cy - r), (cx - r, cy + r//2), (cx + r, cy + r//2)]
        draw.polygon(pts, fill=color + (220,))
        # Inner
        pts2 = [(cx, cy - r//2), (cx - r//3, cy + r//4), (cx + r//3, cy + r//4)]
        draw.polygon(pts2, fill=(255, 255, 200, 180))
    elif shape_name == "water":
        # Wave (two arcs)
        for dy in (-r//4, r//4):
            y0 = cy + dy
            draw.ellipse([cx - r, y0 - r//2, cx + r, y0 + r//2], outline=color + (220,), width=2)
        # Drop
        draw.ellipse([cx - r//3, cy - r//2, cx + r//3, cy + r//2], fill=color + (200,))
    elif shape_name == "earth":
        # Diamond / crystal
        pts = [(cx, cy - r), (cx + r, cy), (cx, cy + r), (cx - r, cy)]
        draw.polygon(pts, fill=color + (220,))
        pts2 = [(cx, cy - r//2), (cx + r//2, cy), (cx, cy + r//2), (cx - r//2, cy)]
        draw.polygon(pts2, fill=(255, 240, 200, 180))
    elif shape_name == "air":
        # Swirl / spiral (circle with spiral inside)
        draw.ellipse([cx - r, cy - r, cx + r, cy + r], outline=color + (220,), width=2)
        draw.ellipse([cx - r//2, cy - r//2, cx + r//2, cy + r//2], outline=color + (200,), width=1)
        draw.arc([cx - r, cy - r, cx + r, cy + r], 0, 270, fill=color + (180,), width=2)
    return img

# ── 1. TILE TEXTURES ─────────────────────────────────────────────────────────

def generate_tiles():
    print("Generating tile textures...")

    # 1a. Floor — Stone floor tile (4 variations)
    floor_dir = os.path.join(BASE, "Tiles", "Floor")
    ensure(floor_dir)
    base = (110, 105, 100)  # Grey-brown stone
    for i in range(4):
        img = stone_texture(256, 256, base, seed_offset=100 + i)
        # Grid lines for tile definition
        draw = ImageDraw.Draw(img)
        draw.rectangle([0, 0, 255, 255], outline=(60, 55, 50), width=2)
        # Slight grout
        draw.line([(0, 128), (255, 128)], fill=(80, 75, 70), width=1)
        draw.line([(128, 0), (128, 255)], fill=(80, 75, 70), width=1)
        path = os.path.join(floor_dir, f"dm_floor_0{i}.png")
        img.save(path)
        print(f"  Saved {path}")

    # 1b. Wall — Stone wall (4 directions)
    wall_dir = os.path.join(BASE, "Tiles", "Wall")
    ensure(wall_dir)
    base_wall = (95, 90, 85)
    for i, label in enumerate(["N", "E", "S", "W"]):
        img = stone_texture(256, 256, base_wall, seed_offset=200 + i)
        draw = ImageDraw.Draw(img)
        # Horizontal mortar lines (stone block look)
        for y in range(0, 256, 48):
            draw.line([(0, y), (255, y)], fill=(55, 50, 45), width=2)
        # Vertical mortar (offset alternating rows)
        offset = 0
        for y in range(0, 256, 48):
            step = 64
            for x in range(offset, 256, step):
                draw.line([(x, y), (x, min(255, y + 48))], fill=(55, 50, 45), width=2)
            offset = 32 if offset == 0 else 0  # alternate
        # Slight edge darkening for depth
        draw.rectangle([0, 0, 255, 255], outline=(40, 38, 35), width=3)
        path = os.path.join(wall_dir, f"dm_wall_{label}.png")
        img.save(path)
        print(f"  Saved {path}")

    # 1c. Door
    door_dir = os.path.join(BASE, "Tiles", "Door")
    ensure(door_dir)
    for i, label in enumerate(["closed", "open", "locked", "arch"]):
        img = Image.new("RGB", (256, 256), (60, 50, 40))
        draw = ImageDraw.Draw(img)
        if label == "closed":
            # Wooden door
            draw.rectangle([40, 16, 215, 240], fill=(120, 90, 55))
            draw.rectangle([42, 18, 213, 238], fill=(110, 85, 50))
            # Planks
            for y in range(20, 240, 32):
                draw.line([(44, y), (211, y)], fill=(90, 70, 40), width=1)
            # Handle
            draw.ellipse([180, 120, 195, 135], fill=(180, 160, 80))
            # Frame
            draw.rectangle([38, 14, 217, 242], outline=(80, 65, 45), width=3)
        elif label == "open":
            # Dark opening
            draw.rectangle([40, 16, 215, 240], fill=(15, 15, 20))
            # Frame
            draw.rectangle([38, 14, 217, 242], outline=(80, 65, 45), width=3)
            # Floor visible inside
            draw.rectangle([50, 200, 205, 238], fill=(90, 85, 80))
        elif label == "locked":
            # Wooden door with lock
            draw.rectangle([40, 16, 215, 240], fill=(120, 90, 55))
            for y in range(20, 240, 32):
                draw.line([(44, y), (211, y)], fill=(90, 70, 40), width=1)
            # Lock mechanism
            draw.rectangle([165, 110, 195, 145], fill=(160, 140, 60))
            draw.rectangle([170, 115, 190, 140], fill=(140, 120, 50))
            # Keyhole
            draw.ellipse([178, 122, 186, 134], fill=(30, 25, 20))
            draw.rectangle([180, 126, 184, 134], fill=(30, 25, 20))
            draw.rectangle([38, 14, 217, 242], outline=(80, 65, 45), width=3)
        elif label == "arch":
            # Stone archway (open passage)
            img = Image.new("RGB", (256, 256), (25, 25, 30))
            draw = ImageDraw.Draw(img)
            # Arch stones
            draw.arc([40, 10, 215, 150], 0, 180, fill=(95, 90, 85), width=20)
            draw.arc([38, 8, 217, 152], 0, 180, fill=(80, 75, 70), width=4)
            # Pillars
            draw.rectangle([30, 80, 55, 242], fill=(95, 90, 85))
            draw.rectangle([200, 80, 225, 242], fill=(95, 90, 85))
            # Floor
            draw.rectangle([56, 220, 199, 242], fill=(90, 85, 80))
        path = os.path.join(door_dir, f"dm_door_{label}.png")
        img.save(path)
        print(f"  Saved {path}")

    # 1d. Teleporter
    tele_dir = os.path.join(BASE, "Tiles", "Teleporter")
    ensure(tele_dir)
    for i, label in enumerate(["idle", "active", "blue", "red"]):
        img = Image.new("RGB", (256, 256), (25, 20, 35))
        draw = ImageDraw.Draw(img)
        if label == "idle":
            # Dark platform with runic circle
            draw.ellipse([48, 48, 207, 207], fill=(30, 25, 45))
            draw.ellipse([50, 50, 205, 205], fill=(40, 35, 55), outline=(80, 60, 120), width=2)
            draw.ellipse([80, 80, 175, 175], outline=(60, 50, 90), width=1)
        elif label == "active":
            # Glowing teleporter
            draw.ellipse([48, 48, 207, 207], fill=(40, 30, 60))
            draw.ellipse([50, 50, 205, 205], fill=(50, 40, 70), outline=(100, 200, 255), width=3)
            draw.ellipse([80, 80, 175, 175], fill=(60, 50, 90), outline=(150, 220, 255), width=2)
            # Inner glow
            draw.ellipse([100, 100, 155, 155], fill=(180, 230, 255))
        elif label == "blue":
            # Blue variant
            draw.ellipse([48, 48, 207, 207], fill=(20, 30, 60))
            draw.ellipse([50, 50, 205, 205], fill=(30, 40, 80), outline=(60, 120, 220), width=3)
            draw.ellipse([90, 90, 165, 165], fill=(40, 60, 120), outline=(80, 160, 255), width=1)
        elif label == "red":
            # Red variant
            draw.ellipse([48, 48, 207, 207], fill=(60, 20, 25))
            draw.ellipse([50, 50, 205, 205], fill=(80, 30, 35), outline=(220, 60, 60), width=3)
            draw.ellipse([90, 90, 165, 165], fill=(120, 40, 45), outline=(255, 80, 80), width=1)
        # Platform edge
        draw.rectangle([0, 0, 255, 255], outline=(50, 40, 60), width=2)
        path = os.path.join(tele_dir, f"dm_teleporter_{label}.png")
        img.save(path)
        print(f"  Saved {path}")

    # 1e. Pressure plate
    pp_dir = os.path.join(BASE, "Tiles", "PressurePlate")
    ensure(pp_dir)
    for i, label in enumerate(["unpressed", "pressed", "trapped", "solved"]):
        img = Image.new("RGB", (256, 256), (100, 95, 90))
        draw = ImageDraw.Draw(img)
        if label == "unpressed":
            # Slightly raised plate
            draw.rectangle([32, 32, 223, 223], fill=(120, 115, 105))
            draw.rectangle([36, 36, 219, 219], fill=(130, 125, 115))
            # Edge bevel
            draw.rectangle([32, 32, 223, 223], outline=(90, 85, 78), width=2)
            # Center rune
            draw.ellipse([96, 96, 159, 159], outline=(70, 65, 55), width=2)
        elif label == "pressed":
            # Depressed (darker, no bevel)
            draw.rectangle([32, 32, 223, 223], fill=(95, 90, 82))
            draw.rectangle([36, 36, 219, 219], fill=(100, 95, 87))
            draw.rectangle([32, 32, 223, 223], outline=(65, 60, 55), width=2)
            # Glow ring
            draw.ellipse([96, 96, 159, 159], outline=(120, 180, 255), width=2)
            draw.ellipse([108, 108, 147, 147], fill=(100, 160, 255, 100))
        elif label == "trapped":
            # Pressure plate with skull warning
            draw.rectangle([32, 32, 223, 223], fill=(120, 115, 105))
            draw.rectangle([36, 36, 219, 219], fill=(130, 125, 115))
            draw.rectangle([32, 32, 223, 223], outline=(90, 85, 78), width=2)
            # Skull icon
            draw.ellipse([104, 96, 151, 143], fill=(80, 75, 65))
            draw.ellipse([112, 104, 119, 111], fill=(160, 90, 70))
            draw.ellipse([136, 104, 143, 111], fill=(160, 90, 70))
            # Mouth
            draw.arc([112, 120, 143, 140], 0, 180, fill=(80, 75, 65), width=2)
        elif label == "solved":
            # Green-tinted, glowing
            draw.rectangle([32, 32, 223, 223], fill=(100, 110, 95))
            draw.rectangle([36, 36, 219, 219], fill=(110, 125, 100))
            draw.rectangle([32, 32, 223, 223], outline=(70, 90, 65), width=2)
            draw.ellipse([96, 96, 159, 159], outline=(100, 220, 100), width=3)
            draw.ellipse([108, 108, 147, 147], fill=(80, 200, 80, 100))
        # Floor context
        draw.rectangle([0, 0, 255, 255], outline=(80, 75, 70), width=1)
        path = os.path.join(pp_dir, f"dm_pressureplate_{label}.png")
        img.save(path)
        print(f"  Saved {path}")

# ── 2. UI SPRITES ────────────────────────────────────────────────────────────

def generate_ui():
    print("\nGenerating UI sprites...")

    # 2a. Spell panel background
    sp_dir = os.path.join(BASE, "UI", "SpellPanel")
    ensure(sp_dir)
    img = Image.new("RGBA", (400, 300), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    # Parchment-style background
    draw.rounded_rectangle([2, 2, 397, 297], radius=8, fill=(30, 25, 35, 230))
    draw.rounded_rectangle([2, 2, 397, 297], radius=8, outline=(80, 70, 100, 220), width=2)
    # Inner panel
    draw.rounded_rectangle([10, 10, 389, 289], radius=6, fill=(40, 35, 50, 200))
    draw.rounded_rectangle([10, 10, 389, 289], radius=6, outline=(60, 55, 75, 180), width=1)
    # Decorative corner runes
    for (cx, cy) in [(30, 30), (370, 30), (30, 270), (370, 270)]:
        draw.ellipse([cx-8, cy-8, cx+8, cy+8], outline=(100, 90, 130, 180), width=1)
    img.save(os.path.join(sp_dir, "spell_panel_bg.png"))
    print(f"  Saved spell_panel_bg.png")

    # 2b. Inventory slot
    inv_dir = os.path.join(BASE, "UI", "Inventory")
    ensure(inv_dir)
    img = Image.new("RGBA", (80, 80), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    draw.rounded_rectangle([2, 2, 77, 77], radius=4, fill=(35, 30, 45, 230))
    draw.rounded_rectangle([2, 2, 77, 77], radius=4, outline=(80, 70, 100, 200), width=2)
    # Inner highlight
    draw.rounded_rectangle([6, 6, 73, 73], radius=3, fill=None, outline=(60, 55, 75, 120), width=1)
    # Cross lines
    draw.line([(40, 10), (40, 69)], fill=(50, 45, 60, 80), width=1)
    draw.line([(10, 40), (69, 40)], fill=(50, 45, 60, 80), width=1)
    img.save(os.path.join(inv_dir, "inventory_slot.png"))
    print(f"  Saved inventory_slot.png")

    # 2c. Button (Normal, Hover, Pressed)
    btn_dir = os.path.join(BASE, "UI", "Buttons")
    ensure(btn_dir)
    for label, fill, ol, txt in [
        ("normal", (50, 45, 65, 230), (100, 90, 130, 220), (180, 175, 190)),
        ("hover", (60, 55, 80, 240), (130, 120, 160, 230), (210, 205, 220)),
        ("pressed", (35, 30, 45, 240), (70, 60, 90, 220), (140, 135, 150)),
    ]:
        img = Image.new("RGBA", (160, 40), (0, 0, 0, 0))
        draw = ImageDraw.Draw(img)
        draw.rounded_rectangle([2, 2, 157, 37], radius=6, fill=fill)
        draw.rounded_rectangle([2, 2, 157, 37], radius=6, outline=ol, width=2)
        # Text placeholder
        draw.text((80 - 18, 10), "Button", fill=txt + (220,))
        path = os.path.join(btn_dir, f"btn_{label}.png")
        img.save(path)
        print(f"  Saved {path}")

    # 2d. Rune icons (Fire, Water, Earth, Air)
    rune_dir = os.path.join(BASE, "UI", "Runes")
    ensure(rune_dir)
    runes = [
        ("fire", (230, 80, 30)),
        ("water", (40, 100, 210)),
        ("earth", (80, 160, 50)),
        ("air", (180, 190, 210)),
    ]
    for name, color in runes:
        img = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
        # Background circle
        draw = ImageDraw.Draw(img)
        draw.ellipse([4, 4, 59, 59], fill=(25, 22, 35, 220))
        draw.ellipse([4, 4, 59, 59], outline=color + (200,), width=2)
        rune_img = make_rune(64, name, color)
        img = Image.alpha_composite(img, rune_img)
        path = os.path.join(rune_dir, f"rune_{name}.png")
        img.save(path)
        print(f"  Saved {path}")

    # 2e. Health / Stamina bar backgrounds
    bar_dir = os.path.join(BASE, "UI", "Bars")
    ensure(bar_dir)
    for label, color in [("health_bg", (60, 25, 25)), ("stamina_bg", (25, 40, 60))]:
        img = Image.new("RGBA", (200, 20), (0, 0, 0, 0))
        draw = ImageDraw.Draw(img)
        draw.rounded_rectangle([0, 0, 199, 19], radius=3, fill=(15, 15, 20, 220))
        draw.rounded_rectangle([0, 0, 199, 19], radius=3, outline=(50, 50, 60, 200), width=1)
        # Inner fill area
        draw.rounded_rectangle([2, 2, 197, 17], radius=2, fill=color + (180,))
        path = os.path.join(bar_dir, f"{label}.png")
        img.save(path)
        print(f"  Saved {path}")
    # Bar fill overlays
    for label, color in [("health_fill", (180, 40, 40)), ("stamina_fill", (40, 100, 180))]:
        img = Image.new("RGBA", (200, 20), (0, 0, 0, 0))
        draw = ImageDraw.Draw(img)
        draw.rounded_rectangle([0, 0, 199, 19], radius=3, fill=color + (220,))
        # Gradient effect from left
        for x in range(200):
            alpha = int(100 * (1 - x / 200))
            draw.point((x, 0), fill=(255, 255, 255, alpha // 4))
        path = os.path.join(bar_dir, f"{label}.png")
        img.save(path)
        print(f"  Saved {path}")

# ── 3. CHAMPION STAT SCREEN LAYOUT ──────────────────────────────────────────

def generate_champion():
    print("\nGenerating champion stat screen layout...")
    champ_dir = os.path.join(BASE, "Champion")
    ensure(champ_dir)

    # Full mockup canvas (placeholder portrait + stat layout)
    img = Image.new("RGBA", (600, 400), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)

    # Main background
    draw.rounded_rectangle([5, 5, 594, 394], radius=10, fill=(25, 22, 32, 240))
    draw.rounded_rectangle([5, 5, 594, 394], radius=10, outline=(80, 70, 100, 220), width=2)

    # Portrait area (left)
    draw.rounded_rectangle([20, 20, 180, 220], radius=8, fill=(40, 35, 50, 220))
    draw.rounded_rectangle([20, 20, 180, 220], radius=8, outline=(100, 90, 130, 200), width=2)
    draw.text((65, 100), "PORTRAIT", fill=(120, 115, 135, 180))

    # Name area
    draw.rounded_rectangle([195, 20, 390, 55], radius=4, fill=(35, 30, 45, 200))
    draw.text((210, 28), "Champion Name", fill=(180, 175, 190, 220))

    # Level / Class
    draw.text((195, 65), "Level 1  -  Class", fill=(140, 135, 155, 200))

    # Stats grid
    stats = [
        ("STR", 12), ("DEX", 10), ("CON", 14),
        ("INT", 16), ("WIS", 13), ("CHA", 8),
    ]
    for i, (name, val) in enumerate(stats):
        x = 20 + (i % 3) * 65
        y = 250 + (i // 3) * 35
        draw.rounded_rectangle([x, y, x + 55, y + 28], radius=3, fill=(35, 30, 45, 200))
        draw.rounded_rectangle([x, y, x + 55, y + 28], radius=3, outline=(70, 65, 85, 180), width=1)
        draw.text((x + 6, y + 4), f"{name}: {val}", fill=(170, 165, 185, 220))

    # Health / Mana bars (right side)
    draw.text((220, 110), "Health", fill=(160, 155, 170, 200))
    draw.rounded_rectangle([220, 125, 400, 145], radius=3, fill=(40, 25, 25, 200))
    draw.rounded_rectangle([220, 125, 400, 145], radius=3, outline=(80, 50, 50, 180), width=1)
    draw.rounded_rectangle([222, 127, 360, 143], radius=2, fill=(180, 40, 40, 220))

    draw.text((220, 155), "Mana", fill=(160, 155, 170, 200))
    draw.rounded_rectangle([220, 170, 400, 190], radius=3, fill=(25, 25, 45, 200))
    draw.rounded_rectangle([220, 170, 400, 190], radius=3, outline=(50, 50, 90, 180), width=1)
    draw.rounded_rectangle([222, 172, 350, 188], radius=2, fill=(40, 80, 180, 220))

    draw.text((220, 200), "Stamina", fill=(160, 155, 170, 200))

    # Equipment slots (bottom right)
    eq_slots = ["Head", "Chest", "Weapon", "Off-hand", "Ring", "Feet"]
    for i, slot in enumerate(eq_slots):
        x = 430 + (i % 3) * 55
        y = 20 + (i // 3) * 60
        draw.rounded_rectangle([x, y, x + 48, y + 48], radius=4, fill=(35, 30, 45, 200))
        draw.rounded_rectangle([x, y, x + 48, y + 48], radius=4, outline=(70, 65, 85, 180), width=1)
        # Small label
        fs = min(8, 48 // len(slot))
        draw.text((x + 6, y + 18), slot, fill=(100, 95, 115, 160))

    # Resistances
    draw.text((20, 340), "Resistances:", fill=(140, 135, 155, 200))
    resists = [("Fire", (200, 80, 30)), ("Cold", (40, 120, 200)),
               ("Lightning", (180, 180, 50)), ("Poison", (60, 160, 40))]
    for i, (rname, col) in enumerate(resists):
        x = 20 + i * 85
        draw.rectangle([x, 365, x + 75, 380], fill=(30, 27, 40, 200))
        draw.rectangle([x, 365, x + 75, 380], outline=col + (150,), width=1)
        draw.text((x + 5, 367), f"{rname}: 0%", fill=(160, 155, 170, 200))

    img.save(os.path.join(champ_dir, "champion_stat_screen.png"))
    print(f"  Saved champion_stat_screen.png")

# ── RUN ──────────────────────────────────────────────────────────────────────

if __name__ == "__main__":
    ensure(os.path.join(BASE, "Tiles", "Floor"))
    ensure(os.path.join(BASE, "Tiles", "Wall"))
    ensure(os.path.join(BASE, "Tiles", "Door"))
    ensure(os.path.join(BASE, "Tiles", "Teleporter"))
    ensure(os.path.join(BASE, "Tiles", "PressurePlate"))
    ensure(os.path.join(BASE, "UI", "SpellPanel"))
    ensure(os.path.join(BASE, "UI", "Inventory"))
    ensure(os.path.join(BASE, "UI", "Buttons"))
    ensure(os.path.join(BASE, "UI", "Runes"))
    ensure(os.path.join(BASE, "UI", "Bars"))
    ensure(os.path.join(BASE, "Champion"))
    generate_tiles()
    generate_ui()
    generate_champion()
    print("\nDone! All placeholder textures generated.")
    print(f"Location: {BASE}")
