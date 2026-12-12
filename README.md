# NEON RUSH

Offline single-player 3D open-world driving simulator for Android.

## Project status
The Unity source prototype is under active development. Procedural world generation, vehicle systems, gameplay loops, save data and Android build automation are in the repository. No playable APK has been built or verified yet.

## Locked technical decisions
- Android ARM64 APK
- Unity 6 + Universal Render Pipeline (URP)
- Single-player, offline-first
- Dense modern city
- First-person and third-person cameras
- Simulation-oriented vehicle physics tuned for touch controls
- Local save files and adjustable graphics
- Player nickname: нона
- No mandatory story missions

## Core systems
Vehicle physics, multiple vehicle profiles, traffic and pedestrians, police pursuit, traffic signals, dynamic weather, enterable interiors, purchasable homes, garages, fuel, vehicle tuning, optional drift and drag events, car meets and photo mode.

## Development approach
Development is organized in packages of four stages. Each package must be integrated and tested before moving on. Do not claim a feature or APK is complete until it has actually been built and tested.

See [Technical Specification](docs/TECHNICAL_SPEC.md), [Roadmap](docs/ROADMAP.md), [Build Status](docs/BUILD_STATUS.md) and [Cloud Build](docs/CLOUD_BUILD.md).
