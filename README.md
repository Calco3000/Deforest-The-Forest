# Deforest the Forest

A 3D first-person incremental/tycoon jungle logging game built in Unity (continuous linear/exponential progression, no prestige).

## Core Gameplay Loop

1. **Fell** standing jungle trees with your axe (with hit sway, camera punch, and physics toppling).
2. **Buck** fallen trunks into physical logs.
3. **Debark** raw logs with your debarking spud/drawknife for a high value multiplier and optional bark scraps.
4. **Carry & Sell** logs at the Sell Zone for continuous cash scaling.
5. **Upgrade & Automate** tool power, swing speed, debark efficiency, log value, and mid/late-game logging machines.

## Repository Layout

- `Assets/_Project/Scripts/` — Modular C# codebase organized by namespace:
  - `Core/` (`DeforestTheForest.Core`) — Decoupled interfaces, hit payloads, stat snapshot, currency formatting
  - `Player/` (`DeforestTheForest.Player`) — First-person controller, raycast interaction, log carry/drop, held tool rig
  - `Tools/` (`DeforestTheForest.Tools`) — `ToolDefinition` ScriptableObject & `ToolController`
  - `TreesAndLogs/` (`DeforestTheForest.TreesAndLogs`) — `TreeDefinition`, `ChopableTree`, `LogPiece`, `BarkScrap`
  - `EconomyAndUpgrades/` (`DeforestTheForest.EconomyAndUpgrades`) — `UpgradeDefinition`, `EconomyManager`, `UpgradeManager`, `SellZone`
  - `Machines/` (`DeforestTheForest.Machines`) — `MachineDefinition`, `IMachine`, `MachineBase`, `AutoDebarkerMachine`
  - `UI/` (`DeforestTheForest.UI`) — HUD prompts/bars, toggleable Upgrade Menu, floating world-space sale feedback
  - `Audio/` (`DeforestTheForest.Audio`) — `AudioCueDefinition`, `AudioEventChannel`, pooled `AudioEventListener`
- `Docs/` — Architecture and Editor setup documentation.

## Documentation

- [System Architecture](Docs/Architecture.md) — Folder layout, namespace dependency graph, ScriptableObjects, events/interfaces, and UI design.
- [Unity Editor Setup Guide](Docs/UnitySetupGuide.md) — Step-by-step Layers, ScriptableObjects, Prefabs, Inspector wiring, and controls.
