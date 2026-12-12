# NEON RUSH — Technical Specification

## Product definition
A new, offline-first, single-player 3D open-world driving simulator for Android. The project is created from scratch; no legacy browser-game code is carried over.

## Locked decisions
- Platform: Android APK, ARM64.
- Engine: Unity 6 with Universal Render Pipeline (URP).
- Mode: single-player; no multiplayer.
- World: compact, dense modern city.
- Cameras: first-person and third-person, switchable.
- Vehicle handling: simulation-oriented, tuned for touchscreen play.
- Offline: core gameplay, settings and saves work without internet.
- Player nickname: нона.
- No mandatory story missions.

## World systems
- Downtown, residential area, private housing, industrial district, waterfront, roads and parking areas.
- Enterable buildings and usable interiors, introduced incrementally.
- Road traffic, pedestrians, traffic lights and pedestrian navigation.
- Police search and pursuit AI with line-of-sight checks.
- Dynamic day/night and weather; wet surfaces affect tire grip.
- Optional car meets, drift areas, drag events and photo mode.

## Vehicle systems
- Vehicle-specific geometry and handling data.
- Engine, transmission, drivetrain, suspension, tires, brakes and assists.
- First-person cockpit and third-person chase cameras.
- Functional dashboard, steering animation, lights and indicators.
- Modular damage for selected body panels and components.
- Garage, vehicle ownership, repair and customization.

## Art direction
- PBR materials and authored textures.
- Realistic lighting and shadows within mobile GPU budgets.
- LODs, occlusion/frustum culling, texture compression and streaming.
- Distinct quality presets with dynamic resolution where supported.
- Licensed or original vehicle assets only; asset licenses must be checked before inclusion.

## Android performance targets
- Target 30 FPS on supported mid-range devices and 60 FPS on higher-end devices.
- Landscape orientation.
- 4 GB RAM minimum target for initial compatibility testing; 6–8 GB recommended.
- ARM64 APK.
- Performance targets are goals and must be validated on real devices.

## Persistence
- Local versioned save data.
- Save player settings, owned vehicles, currency, homes and world state.
- Safe save migration between game versions.

## Audio
- Offline audio.
- Music can be fully muted independently of sound effects.
- Only user-provided music with appropriate rights may be included.

## Quality gates
- Install and launch APK on a physical Android device.
- Verify offline startup and save/load.
- Verify touch controls, both camera modes and vehicle handling.
- Profile CPU, GPU, memory, thermals and frame rate.
- No release claim until the relevant test has actually passed.
