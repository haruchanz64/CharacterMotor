# CharacterMotor Architecture

`CharacterMotor` (`com.haruchanz64.character-motor`) separates character movement math from Unity physics backends. A shared `MotorPipeline` processes input and pluggable `IMotorModule` stages, while swappable backends apply the result to `CharacterController`, `Rigidbody`, or `Rigidbody2D`.

## Assembly & Dependency Graph

```mermaid
flowchart TD
    Runtime["Locomotion.Runtime"]
    InputBridge["Locomotion.InputSystem (optional)"]
    Editor["Locomotion.Editor (Editor-only)"]
    Tests["Locomotion.Editor.Tests (Editor-only)"]

    InputBridge --> Runtime
    InputBridge --> UnityInput["Unity.InputSystem"]
    Editor --> Runtime
    Tests --> Runtime
    Tests --> Editor
```

| Assembly | Root Namespace | Platforms | References |
| --- | --- | --- | --- |
| `Locomotion.Runtime` | `Locomotion` | All | None |
| `Locomotion.InputSystem` | `Locomotion.InputSystemBridge` | All | `Locomotion.Runtime`, `Unity.InputSystem` |
| `Locomotion.Editor` | `Locomotion.Editor` | `Editor` | `Locomotion.Runtime` |
| `Locomotion.Editor.Tests` | `Locomotion.Tests` | `Editor` | `UnityEngine.TestRunner`, `UnityEditor.TestRunner`, `Locomotion.Runtime`, `Locomotion.Editor` |

`Locomotion.InputSystem` uses `versionDefines` on `com.unity.inputsystem` (`1.0.0+`) so projects without the New Input System still compile `Locomotion.Runtime`.

## Folder & Namespace Map

| Path | Responsibility |
| --- | --- |
| `Runtime/Core/` | Contracts (`ICharacterMotor`, `ICharacterInputSource`, `IMotorModule`, `IMovementReferenceFrame`), config (`MotorConfigAsset`, `MotorSettings`), state (`MotorState`, `MotorContext`, `MotorInput`), and `MotorPipeline`. |
| `Runtime/Motors/` | `CharacterMotorBase` plus backends: `CharacterControllerMotor3D`, `RigidbodyMotor3D`, `RigidbodyMotor2D`. |
| `Runtime/Input/` | `LegacyInputSource` (legacy `UnityEngine.Input` adapter). |
| `Runtime/InputSystem/` | `NewInputSystemSource` (`InputActionReference` + `Keyboard`/`Mouse` fallback adapter). |
| `Editor/Inspectors/` | `CharacterMotorInspector`. |
| `Editor/UI/` | `MotorDebuggerWindow` (`Tools/Character Locomotion/Motor Debugger`). |
| `Editor/Utilities/` | `CharacterMotorMenuItems` (rig creation shortcuts under `GameObject/Character Locomotion/`). |
| `Samples~/Sample/` | `CharacterMotorSample.unity`, `LocomotionSampleSceneController`, and example modules (`SampleCoyoteJumpModule`, `SampleDashModule`, `SampleSprintModifierModule`, `SampleFirstPersonCamera`, `SampleThirdPersonOrbitCamera`). |
| `Tests/Editor/` | `MotorBackendTests`, `MotorPipelineTests`. |

## Core Execution Flow

1. `CharacterMotorBase` reads a `MotorInput` frame from an `ICharacterInputSource` (`NewInputSystemSource` or `LegacyInputSource`).
2. `MotorContext` packages the current `MotorState`, `MotorSettings`, `MotorInput`, delta time, and `IMovementReferenceFrame` (defaulting to `TransformReferenceFrame`).
3. `MotorPipeline` executes registered `IMotorModule` instances in priority order to adjust velocity, jump logic, dash bursts, or movement modifiers.
4. The active backend (`CharacterControllerMotor3D`, `RigidbodyMotor3D`, or `RigidbodyMotor2D`) applies the resulting velocity/displacement to the Unity physics component and writes grounded/velocity telemetry back into `MotorState`.

## Key Types

| Type | Location | Role |
| --- | --- | --- |
| `MotorPipeline` | `Runtime/Core/MotorPipeline.cs` | Ordered execution loop for `IMotorModule` stages. |
| `IMotorModule` / `MotorModuleBehaviour` | `Runtime/Core/IMotorModule.cs` | Pure-C# and `MonoBehaviour` base types for custom movement modules. |
| `MotorConfigAsset` / `MotorSettings` | `Runtime/Core/MotorConfigAsset.cs` | Serializable speed, acceleration, gravity, jump, and rotation configuration. |
| `MotorState` / `MotorContext` / `MotorInput` | `Runtime/Core/` | Value/context structs passed through each physics tick. |
| `CharacterMotorBase` | `Runtime/Motors/CharacterMotorBase.cs` | Shared lifecycle, input polling, and module hosting for all backends. |
| `CharacterControllerMotor3D`, `RigidbodyMotor3D`, `RigidbodyMotor2D` | `Runtime/Motors/` | Concrete 3D and 2D physics backends. |
| `NewInputSystemSource` | `Runtime/InputSystem/NewInputSystemSource.cs` | New Input System adapter with latched jump polling for `FixedUpdate`. |
| `MotorDebuggerWindow` | `Editor/UI/MotorDebuggerWindow.cs` | Live Play Mode telemetry window. |

## Extension Points

- Subclass `MotorModuleBehaviour` (or implement `IMotorModule`) to add coyote time, double jump, dashes, climbing, or speed modifiers without modifying any motor backend.
- Implement `ICharacterInputSource` to drive motors from AI, replay streams, or network snapshots.
- Implement `IMovementReferenceFrame` to orient movement relative to a camera, planet surface, or spline.

## Editor Tooling & Tests

- **Menu items:** `Tools/Character Locomotion/Motor Debugger`, plus rig generators under `GameObject/Character Locomotion/`.
- **Tests:** `MotorBackendTests`, `MotorPipelineTests` (EditMode NUnit).
