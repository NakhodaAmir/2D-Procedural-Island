# 2D Procedural Island

A 2D procedural island generator and playable action-adventure prototype built in **Unity (C#)**. QuestRunner combines multi-layered fractal noise, climate-driven biome mapping, sibling-aware Rule Tiles, and a Finite State Machine (FSM) player controller into a single playable vertical slice.

<!-- 
1. The Height, Moisture, and Heat debug maps
2. The generated 5-biome island with elevated terrain
3. The player running/attacking across biomes
![QuestRunner Showcase](docs/showcase.gif)
-->

---

## Key Features

* **Multi-Layered fBm Noise:** Generates independent **Height**, **Moisture**, and **Heat** maps using seeded multi-octave Perlin noise with configurable `scale`, `octaves`, `persistance`, and `lacunarity`.
* **Parameterized Island Falloff:** Shapes raw noise into natural island coastlines using a tunable sigmoidal falloff curve.
* **5 Data-Driven Biomes:** Uses Unity `ScriptableObject` presets (`Desert`, `Forest`, `Swamp`, `Taiga`, and `Tundra`) mapped dynamically from moisture and heat thresholds.
* **Multi-Tier Elevation:** Populates three stacked Unity Tilemaps (`seaLevelTileMap`, `mountainLevelTileMap`, `mountainLevelTileMap1`) to create distinct ocean, lowland, and elevated plateau layers.
* **Live Debug Heat Maps:** Renders the normalized height, moisture, and heat gradients directly to runtime `Texture2D` materials for immediate visual inspection and tuning.
* **Sibling-Aware Autotiling:** Extends Unity's `RuleTile` (`CustomRuleTile.cs`) with a `Siblings` list so adjacent biomes and elevated tiles blend cleanly without broken edges.
* **Modular Player FSM:** Implements a state-driven character controller (`FiniteStateMachine.cs`, `PlayerState.cs`, `PlayerManager.cs`) supporting idle, run, turn, jump, land, roll, hit, death, and sword slash/stab animations.

---

## Procedural Generation Pipeline

### 1. Fractal Noise Generation (`NoiseGenerator.cs`)
Each island generates three independent 2D scalar fields—**Height**, **Moisture**, and **Heat**—by layering multiple octaves of Perlin noise. Each octave scales frequency by `lacunarity` and amplitude by `persistance`, and the resulting field is normalized to $[0, 1]$ via `Mathf.InverseLerp`.

### 2. Sigmoidal Island Falloff (`IslandGenerator.cs`)
To keep terrain bounded as an island surrounded by water, each cell's Chebyshev distance from the center is passed through a sigmoidal falloff function before being subtracted from the noise values:

$$f(x) = \frac{x^a}{x^a + (b - bx)^a}$$

Tuning parameters `a` (slope steepness) and `b` (falloff shift) in the Inspector controls coastline sharpness and island footprint.

### 3. Climate-Based Biome Selection (`BiomePreset.cs`, `BiomeTempData.cs`)
For every cell, the generator filters all `BiomePreset` assets whose `minMoisture` and `minHeat` thresholds are satisfied, then selects the closest match by minimizing:

$$\Delta = (\text{moisture} - \text{minMoisture}) + (\text{heat} - \text{minHeat})$$

Cells are then assigned to `waterTile`, `biome.tile`, or `biome.elevatedTile` across the three elevation tilemaps based on `seaLevel`, `mountainLevel`, and `mountainLevel1`.

### 4. Custom Sibling Rule Tiles (`CustomRuleTile.cs`)
Standard Unity Rule Tiles only auto-connect to identical tiles, which creates harsh seams between biomes. `CustomRuleTile` overrides `RuleMatch` to treat any tile in its `Siblings` list as a valid neighbor (`Neighbor.This`), enabling smooth transitions across all five biomes and their elevated variants.

---

## Project Structure

```text
Assets/
├── Animation/              # Player & Sword Animator Controllers and .anim clips
├── Biomes/                 # ScriptableObject presets (Desert, Forest, Swamp, Taiga, Tundra)
├── Rule Tile/              # Standard and Elevated Rule Tile assets per biome
├── Rule Tile Scripts/
│   ├── CustomRuleTile.cs   # Sibling-aware RuleTile override
│   └── DestroySelf.cs      # Tilemap cleanup utility
├── Scenes/
│   └── SampleScene.unity   # Main playable scene & debug map renderers
└── Scripts/
    ├── BiomePreset.cs      # ScriptableObject biome definition
    ├── BiomeTempData.cs    # Climate-matching helper
    ├── IslandGenerator.cs  # Multi-island generation, falloff, elevation & debug textures
    ├── NoiseGenerator.cs   # Seeded fBm Perlin noise generator
    └── FSM/                # FiniteStateMachine, State, PlayerState, PlayerManager
