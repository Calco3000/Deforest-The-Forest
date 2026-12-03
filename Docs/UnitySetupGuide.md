# Deforest the Forest — Unity Editor Setup Guide

This guide walks through configuring Unity, creating the initial ScriptableObjects and Prefabs, and wiring a playable vertical-slice scene matching the exact `[SerializeField]` names in `Assets/_Project/Scripts/`.

## Prerequisites

1. **Unity Version:** Unity 2022.3 LTS or Unity 6 (`6000.0+`).
2. **TextMeshPro:** Run `Window -> TextMeshPro -> Import TMP Essential Resources` (required in Unity 2022.3 LTS; bundled with `com.unity.ugui` in Unity 6).
3. **Input Handling:** Open `Edit -> Project Settings -> Player -> Other Settings -> Active Input Handling` and select **Both** (recommended) or **Input Manager (Old)**.

---

## Step 1: Configure Layers & Tags

Open `Edit -> Project Settings -> Tags and Layers` and add these User Layers:

| Layer Index | Layer Name | Used By |
| --- | --- | --- |
| 6 | `Player` | Player root & CharacterController |
| 7 | `Tree` | Tree root & `TrunkPivot` |
| 8 | `Log` | `LogPiece` & `BarkScrap` prefabs |
| 9 | `Interactable` | Machines, terminals, future world buttons |
| 10 | `SellZone` | `SellZone` trigger volume |

Ensure the Player's `Main Camera` keeps the built-in `MainCamera` tag (used by `WorldSpaceFeedbackText`).

---

## Step 2: Create ScriptableObject Assets (`Assets/_Project/Data/`)

Right-click in the Project window -> **Create -> Deforest The Forest -> ...**

### 1. Audio Event Channel
- Path: `Assets/_Project/Data/Audio/AudioEventChannel.asset`
- Menu: `Deforest The Forest/Audio/Audio Event Channel`
- *(Optional)* Create `AudioCueDefinition` assets (`Deforest The Forest/Audio/Audio Cue`) when SFX clips are ready; all audio slots are null-safe.

### 2. Tree Definition (`TreeDef_JungleCedar`)
- Path: `Assets/_Project/Data/Trees/TreeDef_JungleCedar.asset`
- Menu: `Deforest The Forest/Trees/Tree Definition`
- Serialized field values for vertical slice:
  - `treeId`: `"jungle_cedar"` | `displayName`: `"Jungle Cedar"` | `requiredToolTier`: `1`
  - `maxHealth`: `60` | `buckingHealthPerCut`: `20` | `logSegmentCount`: `3` | `logLength`: `2.2`
  - `debarkWorkRequired`: `30` | `baseLogValue`: `15` | `debarkedValueMultiplier`: `1.8` | `barkScrapValue`: `4`
  - `toppleForce`: `8` | `toppleTorque`: `18`
  - `barkMaterial`: brown bark material | `debarkedWoodMaterial`: smooth pale wood material
  - `logPiecePrefab`: assign `Log_JungleCedar.prefab` after Step 3A

### 3. Tool Definitions (`Assets/_Project/Data/Tools/`)
- Menu: `Deforest The Forest/Tools/Tool Definition`
- **`ToolDef_StarterAxe`**:
  - `toolId`: `"starter_axe"`, `displayName`: `"Starter Axe"`, `category`: `Axe`, `toolTier`: `1`
  - `basePower`: `15`, `baseSwingCooldown`: `0.6`, `hitDelaySeconds`: `0.14`, `hitRange`: `3.2`, `hitSphereRadius`: `0.15`, `staminaCost`: `6`
  - `cameraImpulseStrength`: `0.08`, `viewModelPrefab`: `VM_StarterAxe.prefab`
- **`ToolDef_DebarkingSpud`**:
  - `toolId`: `"debarking_spud"`, `displayName`: `"Debarking Spud"`, `category`: `Debarker`, `toolTier`: `1`
  - `basePower`: `10`, `baseSwingCooldown`: `0.45`, `hitDelaySeconds`: `0.10`, `hitRange`: `3.0`, `hitSphereRadius`: `0.18`, `staminaCost`: `3`
  - `cameraImpulseStrength`: `0.04`, `viewModelPrefab`: `VM_DebarkingSpud.prefab`

### 4. Starter Upgrade Definitions (`Assets/_Project/Data/Upgrades/`)
- Menu: `Deforest The Forest/Economy/Upgrade Definition` (`maxLevel = 0` for continuous non-prestige scaling):

| Asset | `displayName` | `statType` | `effectPerLevel` | `isAdditiveBonus` | `baseCost` | `costGrowthFactor` |
| --- | --- | --- | --- | --- | --- | --- |
| `UpgradeDef_ChopDamage` | Sharper Axe Edge | `ChopDamage` | `0.25` | `false` | `25` | `1.35` |
| `UpgradeDef_DebarkSpeed` | Honed Spud Blade | `DebarkSpeed` | `0.25` | `false` | `35` | `1.35` |
| `UpgradeDef_SwingSpeed` | Lumberjack Rhythm | `SwingSpeed` | `0.15` | `false` | `40` | `1.40` |
| `UpgradeDef_LogValue` | Timber Market Ties | `LogValueMultiplier` | `0.20` | `false` | `60` | `1.45` |

---

## Step 3: Build Prefabs (`Assets/_Project/Prefabs/`)

### A. `Log_JungleCedar.prefab`
1. Create root `Log_JungleCedar` on Layer `Log` with a child Cylinder mesh scaled `(0.45, 1.0, 0.45)`.
2. Add `Rigidbody` (`Mass = 12`, `Collision Detection = Continuous`) and `CapsuleCollider`.
3. Add `LogPiece` and assign:
   - `treeDefinition`: `TreeDef_JungleCedar`
   - `logRigidbody`: root `Rigidbody`
   - `logColliders`: log's `CapsuleCollider` (or leave empty to auto-collect children)
   - `logRenderer`: Cylinder's `MeshRenderer`
   - `barkMaterialIndex`: `0`
   - `carryWeight`: `1.0`
   - `audioChannel`: `AudioEventChannel`
4. Save prefab and assign it to `TreeDef_JungleCedar.logPiecePrefab`.

### B. `Tree_JungleCedar.prefab`
1. Create root `Tree_JungleCedar` on Layer `Tree` (no `Rigidbody` on root).
2. Add child `Stump` at `(0, 0.35, 0)`.
3. Add child `TrunkPivot` at `(0, 0.7, 0)` on Layer `Tree`:
   - Add `Rigidbody` (`Mass = 80`, `Is Kinematic = true`).
   - Add `CapsuleCollider` (or convex `MeshCollider` — avoid non-convex `MeshCollider` because the trunk becomes dynamic when felled).
   - Add trunk & canopy visual meshes under `TrunkPivot`.
   - *(Optional)* Add child empty Transforms `CutPoint_0`, `CutPoint_1`, `CutPoint_2` along the trunk for exact buck spawn positions.
4. Add `ChopableTree` on root `Tree_JungleCedar` and assign:
   - `treeDefinition`: `TreeDef_JungleCedar`
   - `trunkPivot`: `TrunkPivot`
   - `trunkRigidbody`: `TrunkPivot`'s `Rigidbody`
   - `stumpObject`: `Stump`
   - `buckCutPoints`: `[CutPoint_0, CutPoint_1, CutPoint_2]` (optional)
   - `buckReadyIndicator`: optional highlight child on `TrunkPivot`
   - `audioChannel`: `AudioEventChannel`

### C. Tool View-Models (`VM_StarterAxe.prefab`, `VM_DebarkingSpud.prefab`)
- Build simple tool shapes oriented forward/up. **Delete all Colliders** on view-model prefabs so they never block raycasts or collide with logs. Assign them to each `ToolDefinition.viewModelPrefab`.

### D. `Player.prefab`
Build this hierarchy (root Layer = `Player`):

```text
Player                           (CharacterController, FirstPersonController,
│                                 PlayerInteractionController, PlayerCarryController, ToolController)
└── CameraPivot                  (Local Pos: 0, 1.65, 0)
    └── CameraShakeTarget        (Local Pos: 0, 0, 0)
        ├── Main Camera          (Tag: MainCamera, Near Clip: 0.05)
        ├── HoldAnchor           (Local Pos: 0, -0.2, 1.5)
        └── ToolRig              (FirstPersonToolRig, Local Pos: 0.32, -0.28, 0.55)
            └── ToolSocket       (Local Pos: 0, 0, 0)
```

Wire component fields:
- **`CharacterController`**: `Height = 1.8`, `Center = (0, 0.9, 0)`, `Radius = 0.4`.
- **`FirstPersonController`**: `cameraPivot = CameraPivot`, `cameraShakeTarget = CameraShakeTarget`.
- **`FirstPersonToolRig`** (on `ToolRig`): `toolSocket = ToolSocket`, `playerController = Player`, `useProceduralSwingFallback = true`.
- **`PlayerCarryController`**: `holdAnchor = HoldAnchor`, `cameraTransform = Main Camera`, `toolRig = ToolRig`, `audioChannel = AudioEventChannel`.
- **`PlayerInteractionController`**: `cameraTransform = Main Camera`, `playerController = Player`, `carryController = Player`, `interactRange = 3.5`, `interactionLayerMask` = `Default | Tree | Log | Interactable` (exclude `Player` and `SellZone`).
- **`ToolController`**: `unlockedTools = [ToolDef_StarterAxe, ToolDef_DebarkingSpud]`, `cameraTransform = Main Camera`, `toolHitMask` = `Default | Tree | Log` (exclude `Player` and `SellZone`), `toolRig = ToolRig`, `playerController = Player`, `carryController = Player`, `audioChannel = AudioEventChannel`.

### E. `SellZone.prefab`
1. Create root `SellZone` on Layer `SellZone` with `BoxCollider` (`Size = (4, 2.5, 4)`, **`Is Trigger = true`**).
2. Add a flat visual depot pad mesh child and an empty child `FeedbackSpawnPoint` at `(0, 1.5, 0)`.
3. Add `SellZone` component: `sellHeldItems = false`, `audioChannel = AudioEventChannel`, `feedbackSpawnPoint = FeedbackSpawnPoint`.

### F. UI Prefabs (`UpgradeRowUI`, `WorldSpaceFeedbackText`, `HUDCanvas`)
1. **`UpgradeRowUI.prefab`**: Horizontal panel with `titleText`, `descriptionText`, `levelText`, `costText` (`TMP_Text`), `iconImage` (`Image`), and `buyButton` (`Button`) wired to `UpgradeRowUI`.
2. **`WorldSpaceFeedbackText.prefab`**: World-space Canvas (scale `0.01`) with a `TMP_Text` child wired to `WorldSpaceFeedbackText.labelText`.
3. **`HUDCanvas.prefab`**: Screen Space Overlay Canvas (`1920x1080` reference resolution) holding:
   - **`GameplayHudController`**: wire `moneyText`, `activeToolNameText`, `activeToolIcon`, `crosshairImage`, `promptContainer`, `interactPromptText`, `toolActionPromptText`, `debarkProgressContainer`, `debarkProgressFill` (`Image Type = Filled`), `debarkProgressText`, `staminaFillImage` (`Image Type = Filled`), `saleToastText`.
   - **`UpgradeMenuUI`** (place on `HUDCanvas` root, NOT on the hidden panel): wire `menuRoot` (`UpgradeMenuPanel`), `rowsContainer` (inside a `VerticalLayoutGroup`), `rowPrefab` (`UpgradeRowUI.prefab`), `balanceText`, `closeButton`.

---

## Step 4: Scene Wiring (`Scenes/MainJungle.unity`)

1. Create Terrain/Ground (`Default` layer) and Directional Light.
2. Create empty GameObject **`GameManagers`** with:
   - `EconomyManager` (`startingMoney = 0`, `audioChannel = AudioEventChannel`)
   - `UpgradeManager` (`economyManager`, `availableUpgrades` list with the 4 starter upgrades, `audioChannel`)
   - `AudioEventListener` (`audioChannel`, `initialPoolSize = 12`)
   - `SalePopupSpawner` (`economyManager`, `feedbackPrefab = WorldSpaceFeedbackText.prefab`)
3. Place `Player`, `SellZone`, `HUDCanvas`, an `EventSystem`, and several `Tree_JungleCedar` instances in the scene.
4. Connect scene manager references:
   - Assign `UpgradeManager` on `Player`'s `FirstPersonController`, `PlayerCarryController`, and `ToolController`.
   - Assign `EconomyManager` and `UpgradeManager` on `SellZone`.
   - Assign `EconomyManager`, `UpgradeManager`, and `Player` components on `GameplayHudController` and `UpgradeMenuUI`.

## Controls Summary (Default Vertical Slice)

| Input | Action |
| --- | --- |
| `W A S D` + `Shift` + `Space` | Move, Sprint (uses Stamina), Jump |
| `1` / `2` or `Mouse Wheel` | Switch tools (`[1]` Starter Axe, `[2]` Debarking Spud) |
| `Left Click` (hold or tap) | Chop/Buck tree (Axe) or Debark log (Debarking Spud) |
| `E` | Pick up log / Drop carried log / Toggle machine |
| `Right Click` | Toss carried log forward |
| `Tab` or `B` (`Esc` to close) | Toggle Upgrade Menu |
