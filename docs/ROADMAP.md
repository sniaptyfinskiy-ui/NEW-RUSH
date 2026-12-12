# NEON RUSH — Development Roadmap

Work is grouped into packages of four stages. Each package is integrated and tested before moving on.

## Current progress

The source prototype now contains initial implementations spanning Packages 1–4, plus an Android ARM64 build entry point and a manual cloud-build workflow. These packages are **not verified complete**: the first Unity compile, Android APK build and physical-device tests are still outstanding. Current inventory and blockers are tracked in [Build Status](BUILD_STATUS.md).

## Package 1 — Foundation
1. Unity URP project, Android target, project structure and boot flow.
2. Vehicle physics foundation: rigidbody, suspension, drivetrain, tires and braking.
3. Player movement, touch input and switchable first-/third-person cameras.
4. First placeholder vehicle with cockpit, dashboard, audio hooks and damage interfaces.

**Exit criteria:** installable development build; drive, brake, steer and switch camera on Android.

## Package 2 — City
1. Dense city block layout and road network.
2. Modular buildings and exterior art.
3. Enterable interiors and interaction points.
4. Vegetation, water, lighting, day/night and weather foundation.

**Exit criteria:** explorable city block with measured Android performance.

## Package 3 — City life
1. Vehicle traffic AI and pedestrian navigation.
2. Police perception, pursuit and wanted-state logic.
3. Garage, repair, customization and economy.
4. Homes, shops and interactable locations.

**Exit criteria:** persistent free-roam gameplay with traffic and police.

## Package 4 — Automotive content
1. Expand vehicle roster using original or properly licensed assets.
2. Cockpit detail, dashboard animation, lights and vehicle audio.
3. Drift, car meets, drag events and photo mode.
4. Modular collision and damage presentation.

**Exit criteria:** varied vehicle roster and optional automotive activities.

## Package 5 — Release
1. Graphics presets, LODs, compression and performance optimization.
2. UI, phone, map, navigation and accessibility settings.
3. Local saves, audio settings and offline verification.
4. Device testing, bug fixing, signed ARM64 APK and release notes.

**Exit criteria:** tested release APK and reproducible build instructions.

## Development rule
Do not label a feature complete until implemented and tested. Do not label an APK ready until a real Android build has succeeded and installation has been verified.
