# Little Stonewood

Little Stonewood is a 3D management game built in Unity. The player develops a small settlement by placing production buildings, managing resources, and choosing where each building can operate.

## Gameplay

The main gameplay loop is:

1. Select a building type.
2. Place it on the grid, meeting its placement requirements and paying its resource cost.
3. Let construction finish.
4. Manage production and use generated resources to place or upgrade buildings.

The game has three resources: Wood, Stone, and Metal. Woodcutters produce Wood, Quarries produce Stone, and Smelters consume Wood and Stone to produce Metal. Production pauses at night and resumes during the day.

## Controls

| Input | Action |
|---|---|
| WASD | Move the world cursor |
| Q / E | Rotate the camera |
| 1 | Select Woodcutter |
| 2 | Select Quarry |
| 3 | Select Smelter |
| Left mouse button | Place the selected building; when no building is selected, select a completed building to upgrade it |
| Escape / Right mouse button | Cancel building selection |
| Space | Pause or resume the simulation |

To upgrade, move the cursor over a completed building with a green arrow and left-click. The upgrade costs Metal and makes the building produce more quickly. The arrow is shown when an upgrade is available and the player has enough Metal.

## Implemented Extensions

### Mandatory building extension

Placement depends on nearby world resources. A Woodcutter must be placed near trees, and a Quarry must be placed near a stone deposit. These checks connect the placement system to the environment and give the player a reason to consider building location.

### Mandatory day/night extension

The day/night cycle affects the production simulation: production buildings operate during the day and pause at night. The HUD communicates the current period and whether production is active.

### Student-selected extension: building upgrades

Completed production buildings can be upgraded by spending Metal. Each upgrade level reduces the building's production interval, so upgrading changes its actual output rate. A green arrow marks buildings that can currently be upgraded. Upgrade level and production state are included in building save data.

## Main Systems

- **GameManager** — manages game states and starts gameplay.
- **SimulationManager** — initializes the resource and grid systems, places buildings, advances production, and captures/restores simulation state.
- **ManagementCursor** — reads player input for cursor movement, building selection, placement, cancellation, and building upgrades.
- **BuildingData** — stores building-specific configuration such as type, prefab, footprint, costs, and production settings.
- **ProductionBuilding** — handles construction progress, production, upgrade levels, and per-building save data.
- **BuildingGrid** — tracks occupied cells and prevents overlapping placement.
- **DayNightCycle** — provides the current time period used by production.
- **GameEventSystem** — communicates gameplay changes to UI and other listeners, including resource/building feedback and player messages.

## Persistence

Save/load covers player resources and placed production buildings. Building data includes grid position, construction and production timers, construction state, and upgrade level. Verify these fields against the final project version before submission.

## Download the Standalone Build

The standalone Windows build is available from the project's https://github.com/XamkGamelab/fed-26s-vovenko-julia/releases/tag/v0.1.0. Download the latest release ZIP, extract it, and run the `.exe` file. The build will be linked from the final repository commit submitted for evaluation.

## Implementation Notes and Challenges

- Building placement rules use nearby trees and stone deposits, so placement feedback helps explain invalid locations.
- The upgrade action depends on the world cursor being over the completed building. The tutorial/HUD instruction should make this clear.
- Construction visuals use separate placement, in-progress, and completion effects. Particle direction and prefab references required manual adjustment so the effects read correctly from the gameplay camera.
- A land-unlock/fog prototype was considered and then removed because it was not needed for the project requirements. It is not part of the submitted gameplay scope.

## Sources and Asset Credits

| Models | Creator/source | License | 
|---|---|---|---|
"Quarry" (https://skfb.ly/6YwF8) by pablomorro is licensed under Creative Commons Attribution-NonCommercial (http://creativecommons.org/licenses/by-nc/4.0/). https://sketchfab.com/3d-models/quarry-f0fd8fb43a8040c5b72a2824a18e9da8? 


"Low Poly Sawmill" (https://skfb.ly/oyPsB) by REDIZIT is licensed under Creative Commons Attribution (http://creativecommons.org/licenses/by/4.0/). https://sketchfab.com/3d-models/low-poly-sawmill-12fca67ff61f41ce8d3c390143fc5fc3?.com 


## Build Information

- Unity version: 6000.6.0f1
- Target platform: Windows 64-bit 
- Release asset: https://github.com/XamkGamelab/fed-26s-vovenko-julia/releases/tag/v0.1.0

- For AI assistance used during development, see [LLM Usage Record](llm-usage.md)
