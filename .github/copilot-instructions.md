# Tower Defense Game - Development Instructions

## Project Overview

**Tower Defense ("TD test")** is a 2D tile-based tower defense game in active development. Players place defensive towers to defeat waves of enemies following predetermined paths. The project uses **feature-based modular architecture** with component-based design.

### Core Systems
- **Tower System**: Placement, targeting, shooting, and multiple tower types (Basic, Spawner, Support, Energy)
- **Enemy System**: Wave spawning, path-following, health/damage
- **Resource Management**: Player money and lives tracking
- **UI System**: Tower selection and affordability displays
- **Path System**: Enemy waypoints and pathfinding

## Architecture & Design Patterns

### Organizational Structure
```
Scripts/
├── Towers/       (13 scripts) - Core tower mechanics & types
├── Enemies/      (2 scripts)  - Enemy behavior & health
├── Objects/      (2 scripts)  - Wave and spawn coordination
├── Path/         (3 scripts)  - Waypoint and pathfinding systems
├── UI/           (2 scripts)  - Player interface
├── TDTools/      (2 scripts)  - Editor helpers and wizards
└── Camera Move.cs (1 script)  - Camera control
```

### Key Patterns to Know

| Pattern | Examples | Usage |
|---------|----------|-------|
| **Component Composition** | `PlaceTower` combines specific components based on tower type | Build tower behavior by composition, not inheritance |
| **Targeting Strategy** | `Targetting.FindFurthestEnemy()` | Enemies closest to goal have priority |
| **Service Locator** | `FindObjectOfType<PlayerStats>()`, `FindObjectOfType<EnemySpawner>()` | For manager/service lookups (⚠️ can bottleneck—use sparingly) |
| **Editor Tools** | `AddNewTower` wizard, `WaypointsSpawner` | Rapid content creation via [MenuItem] |
| **Serialization** | Waves, EnemySpawn, tower properties via Inspector | Data-driven design |

### Game Flow
```
Player selects tower → Hover preview on tile → Affordability check → 
Tower placed with components → Targets enemies → Shoots bullets → Enemy takes damage → 
Enemies follow waypoints → Wave completes → Next wave
```

## Coding Conventions

### **Naming**
- **Classes**: PascalCase, descriptive nouns (e.g., `EnemyStats`, `TowerSelection`)
- **Methods**: PascalCase, verb-based (e.g., `TakeDamage()`, `SpawnEnemies()`)
- **Fields**: camelCase (e.g., `currentHealth`, `shootTimer`)
- **Public Properties**: Direct access via public fields with `[SerializeField]` for Inspector exposure

### **Script Organization**
- Declare fields first (public, then serialized private)
- Properties follow
- Methods organized: Initialization → Core Logic → Helpers
- Leave `Start()` and `Update()` empty if unused (do not delete—convention for future development)

### **Serialization**
- Use `[SerializeField]` for Inspector-configurable values
- Use `[Range(min, max)]` for numeric parameters
- Use serializable classes for grouped data (e.g., `EnemySpawn`, `Waves`)

## Development Guidelines

### **Active Features** ✅
- Tower shooting and damage system
- Enemy spawning and wave management
- Enemy pathfinding and escape logic
- Tower placement and affordability checks
- Camera movement

### **Work in Progress** 🔴
| Feature | Status | Notes |
|---------|--------|-------|
| **Tower Upgrades** | Empty skeleton | `UpgradePaths.cs` incomplete—fix syntax error and implement upgrade paths |
| **Support Towers** | Stub only | Defined in enum, not implemented in `AddNewTower.cs` |
| **Energy System** | Partial | `EnergyGenerator.cs` has `SetVariables()` method but not fully integrated |
| **Game Over UI** | Logic only | `PlayerStats` logs "Game Over!" but no UI screen present |

### **Common Tasks**

#### Adding a New Tower Type
1. Update tower enum in script needing the type
2. Extend `AddNewTower` wizard to instantiate with correct components:
   - `Targeting` for targeting logic
   - `Shooting` for attack
   - `SpawnStats` (spawner tower type)
   - `EnergyGenerator` (energy tower type)
3. Configure Inspector properties on prefab: range, damage, fire rate
4. Link to `PlayerStats` for cost deduction

#### Adding Enemy Behaviors
- Extend `PathFollower.cs` with waypoint completion logic
- Update `EnemyStats.cs` for health/damage rules
- Ensure wave completion triggers through `EnemySpawner`

#### Debugging Editor Issues
- Use `DeleteInEditor.cs` pattern for custom editor deletion
- `HoverShowRange` and `ShowTargetRadius` are debug helpers—toggle via Inspector

### **Anti-Patterns to Avoid**
- ❌ Do NOT use multiple `FindObjectOfType<>()` calls in `Update()`—cache references
- ❌ Do NOT bypass affordability checks in `CheckCanAfford.cs`
- ❌ Do NOT hardcode tower prefab paths—use asset referenced via Inspector
- ❌ Do NOT modify waypoint lists at runtime—use `DeleteInEditor` or rebuild paths
- ❌ Do NOT directly access private fields across systems—use public properties/methods

### **Architecture Concerns**
- **Loose Coupling**: Current `FindObjectOfType()` pattern works for this scope but will bottleneck with many scenes. Consider EventSystem or manager pattern for scaling.
- **Scaling**: Physics checks like `Physics2D.OverlapCircleAll()` scale linearly with tower/enemy count—profile before optimizing.
- **Editor Tools**: `AddNewTower` generates prefabs; validate component attachment to avoid runtime errors.

## Testing & Validation

### **Manual Testing Checklist**
- [ ] Tower places without errors when afforded
- [ ] Tower places are refused when not afforded
- [ ] Enemies spawn in wave sequence
- [ ] Enemies follow path without getting stuck
- [ ] Towers target and shoot enemies correctly
- [ ] Enemy health reduces on bullet hit
- [ ] Wave completes when all enemies defeated
- [ ] Lives/money update correctly
- [ ] Camera controls function smoothly

### **Current Limitations** (No Automated Tests)
- No unit test framework present
- Development uses Scene-based testing in editor
- Recommend adding tests for:
  - Damage calculations
  - Pathfinding logic
  - Affordability checks
  - Wave spawning sequences

## File Reference Guide

### Critical Files
- [Towers/PlaceTower.cs](Towers/PlaceTower.cs) - Tower placement & preview logic
- [Towers/PlayerStats.cs](Towers/PlayerStats.cs) - Game state (money, lives)
- [Objects/EnemySpawner.cs](Objects/EnemySpawner.cs) - Wave coordination
- [Enemies/PathFollower.cs](Enemies/PathFollower.cs) - Enemy movement
- [Path/Waypoints.cs](Path/Waypoints.cs) - Path data container

### Investigation Files
- [Camera Move.cs](Camera%20Move.cs) - Camera control implementation
- [Towers/Targeting.cs](Towers/Targetting.cs) - Enemy detection/prioritization
- [Towers/Shooting.cs](Towers/Shooting.cs) - Bullet spawning & fire rate
- [TDTools/AddNewTower.cs](TDTools/AddNewTower.cs) - Tower creation wizard

## Next Steps & Improvements

### **High Priority**
1. **Complete UpgradePaths.cs**: Implement tower upgrade progression system
2. **Implement Support Tower**: Add buff/effect mechanics
3. **Game Over Screen**: Create UI for game ending
4. **Fix syntax in UpgradePaths.cs**: `var upgradePathsJson` declaration is incomplete

### **Medium Priority**
1. Wire Energy System fully: Complete `EnergyGenerator.cs` integration
2. Add unit tests for core mechanics
3. Optimize `FindObjectOfType()` with manager pattern
4. Document tower component composition in code comments

### **Low Priority**
1. Profile physics checks for scaling
2. Consider object pooling for bullets/enemies
3. Refactor PlaceTower mixed concerns (preview + validation)

## Resources & References

- **Unity Documentation**: [MonoBehaviour](https://docs.unity3d.com/ScriptReference/MonoBehaviour.html), [Physics2D](https://docs.unity3d.com/ScriptReference/Physics2D.html)
- **Pattern Reference**: Component-based design, Service Locator (see examples in `PlaceTower`, `Shooting`)
- **Editor Tools**: MenuItem system for [custom windows](https://docs.unity3d.com/Manual/editor-EditorWindows.html)

---

**Last Updated**: March 21, 2026  
**Project Stage**: Early Development (Core mechanics complete, progression systems in progress)  
**Architecture**: Stable for current scope, consider refactoring for multiplayer/larger scale
