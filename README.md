<h1 align="center">
    Outward Legacy Viewer
</h1>
<br/>
<div align="center">
  <img src="https://raw.githubusercontent.com/GymMed/Outward-Legacy-Viewer/refs/heads/main/preview/images/Logo.png" alt="Outward Legacy Viewer logo"/>
</div>

<div align="center">
	<a href="https://thunderstore.io/c/outward/p/GymMed/Legacy_Viewer/">
		<img src="https://img.shields.io/thunderstore/dt/GymMed/Legacy_Viewer" alt="Thunderstore Downloads">
	</a>
	<a href="https://thunderstore.io/c/outward/p/GymMed/Legacy_Viewer/">
		<img src="https://img.shields.io/thunderstore/v/GymMed/Legacy_Viewer" alt="Thunderstore Version">
	</a>
</div>
<div align="center">
	<a href="https://thunderstore.io/c/outward/p/GymMed/Inventory_Scroll_Fix/">
		<img src="https://img.shields.io/badge/Inventory_Scroll_Fix-v1.0.0-D9898A" alt="Inventory Scroll Fix (Soft Dependency)">
	</a>
</div>

<div align="center">
	An Outward mod that shows legacy item stats directly in the item details panel.
</div>

---

## Why Use This Mod?

Wondering what you'll actually get when you pass an item down through a **Legacy Chest**? Tired of checking the [Outward Wiki](https://outward.fandom.com/wiki/Outward_Wiki) just to see what the legacy version of an item looks like?

Outward's legacy system links items to their legacy counterparts, but the game doesn't show those legacy stats in the item details UI. If you want to see that information in-game, this mod gives you a simple way to do it.

**Outward Legacy Viewer** adds a clear **Legacy** section to the item details panel whenever the item you are viewing has a legacy counterpart. You can inspect the legacy version's name and stats right on the item, in-game, without leaving to external resources.

## How It Works

Outward links an item to its legacy counterpart through the game's legacy item reference. When you inspect an item that has such a legacy counterpart, the mod:

- Detects the legacy link for the viewed item.
- Adds a separate red **Legacy** section below the normal item details.
- Shows the legacy item's name and its stats using the game's original stat row display.

If the item has no legacy counterpart, nothing extra is shown. If you are viewing a legacy item itself, the mod does not duplicate its own stats.

## Features

- **In-game legacy stats** - See legacy item stats directly on the item.
- **Legacy Chest clarity** - Quickly check what the legacy version of an item is before committing to a Legacy Chest.
- **Automatic detection** - Works automatically for items that have a legacy counterpart.
- **Native look** - Reuses the game's own item detail rows, so values and icons match the normal UI.
- **Clear separation** - Legacy information is shown in its own red-labeled section to avoid confusion with current stats.
- **Lightweight and standalone** - Requires only BepInEx and Harmony.

## Installation

1. Install [BepInEx](https://thunderstore.io/c/outward/p/BepInEx/BepInExPack_Outward/) for Outward.
2. Download the mod from [Thunderstore](https://thunderstore.io/c/outward/p/GymMed/Legacy_Viewer/) or the [GitHub releases](https://github.com/GymMed/Outward-Legacy-Viewer/releases/latest).
3. Place the mod DLL in your `BepInEx/plugins/` folder (or install with r2modman).
4. (Recommended, soft dependency) Install [Inventory Scroll Fix](https://thunderstore.io/c/outward/p/GymMed/Inventory_Scroll_Fix/) for a smoother item details scrolling experience.

---

### If you liked the mod, leave a star on [GitHub](https://github.com/GymMed/Outward-Legacy-Viewer) - it's free!
