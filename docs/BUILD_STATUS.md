# Build Status

## Current repository state

The repository contains a Unity 6 project skeleton and an expanding C# source prototype. The Editor setup script creates the URP asset, startup scene and Android ARM64 player settings. A custom Android build entry point and a manual GitHub Actions workflow are included.

Implemented in source:
- Unity 6.0.40f1 project and URP 17 package manifest.
- Editor bootstrap that creates the Main scene and assigns the URP pipeline.
- Android ARM64, landscape, IL2CPP player configuration.
- Runtime scene bootstrap and procedural city generation.
- Road grid, crosswalks, sidewalks, street furniture, buildings and placeholder interiors.
- Enterable buildings, persistent home ownership and purchase prompts.
- Six vehicle profiles: starter sedan, compact hatchback, sport coupe, off-road SUV, muscle GT and rally wagon.
- WheelCollider vehicle controller, automatic reverse selection, drivetrain profiles, braking and tire grip.
- Wet-weather tire grip, rain particles, day/night lighting and fog.
- Procedural engine audio, automatic headlights, brake lights, reverse lights and steering-based turn indicators.
- Vehicle fuel, refueling station, damage response and repair garage.
- Player movement, vehicle entry/exit, touch controls and keyboard fallback.
- First-person, chase and photo camera modes with screenshot capture.
- Garage UI, vehicle purchase/selection, persistent engine/tire/suspension upgrades and paint selection.
- Local JSON save data for player and vehicle positions, cash, ownership, upgrades, fuel, weather and settings.
- Garage UI dynamically lays out all six vehicle profiles and refreshes ownership and selection labels.
- Offline map waypoint selection: tap the city map to save a destination marker and show straight-line distance on the HUD.
- Autosave persists the active vehicle transform, fuel and weather; when saved while driving, the player is restored beside the car.
- Saved player nicknames are preserved between launches, with an empty-name fallback.
- Traffic vehicles, traffic signals, pedestrian waypoint movement and police patrol/pursuit.
- Wanted level, car meet, drift challenge and timed drag race.
- HUD, city map with service/event locations, pause menu and graphics/audio controls.
- GitHub Actions workflow for a manual Android APK build, plus Unity Build Automation instructions.

## Not yet implemented or validated

- No Unity Editor compile has been run in this environment.
- No Android APK has been produced, installed or tested.
- All vehicles, buildings, interiors, police and traffic visuals are procedural blockout geometry, not production-quality 3D assets.
- Vehicle physics, damage, AI navigation, collision response and event balancing need in-Editor playtesting.
- Pedestrian avoidance, traffic lane-changing, robust police navigation and full wanted gameplay need further development.
- The city map supports saved waypoint selection and straight-line distance; road routing and turn-by-turn guidance are not implemented.
- No production music, voice acting, licensed vehicle models or authored environment packs are included.
- CPU/GPU/memory use, thermals and frame rate have not been profiled on Android hardware.
- The GitHub Actions build requires Unity activation secrets. Unity Build Automation must be connected to the repository before it can build.

## Next technical gates

1. Configure Unity Build Automation or add the required GameCI Unity license secrets.
2. Run the first Android ARM64 Development APK build.
3. Fix compiler, import and Android toolchain errors from the real build log.
4. Install the APK on a physical Android device and test startup, driving, controls, cameras, saving and offline operation.
5. Profile performance and fix device-specific problems.
6. Replace blockout geometry with original or properly licensed production assets.
7. Continue implementation until all release criteria are met.

A source feature is not considered complete until it has been built and tested. An APK is not considered ready until installation and device checks pass.
