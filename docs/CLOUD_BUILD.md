# Cloud Android Build — phone-only workflow

This repository is prepared for Unity Build Automation. A desktop Unity Editor is not required on the user's phone for the cloud build itself.

## 1. Open the correct Unity Cloud project
1. Sign in at https://cloud.unity.com/.
2. Open the existing NEON RUSH project in the sniaptyfinskiy organization.
3. Open Development → Build Automation → Configurations.
4. If Build Automation is not listed under Shortcuts, add it from the Development menu.

## 2. Connect GitHub
1. In Build Automation, select Get started / Configure source control.
2. Select GitHub as the source control provider.
3. Authorize Unity to read the public repository.
4. Select `sniaptyfinskiy-ui/NEW-RUSH` and branch `main`.
5. Do not share a GitHub token in ChatGPT. Enter credentials only in the Unity Dashboard.
6. For a fine-grained GitHub token, the minimum repository permission for a read-only build is Contents: Read-only. Webhooks read/write is only needed if enabling automatic builds.

## 3. Create an Android target
Use Quick target setup or Target setup:
- Target name: NEON-RUSH-Android
- Branch: main
- Project subfolder: leave empty (Unity project root is repository root)
- Unity version: auto-detect from ProjectSettings/ProjectVersion.txt (6000.0.40f1)
- Platform: Android
- Architecture: ARM64
- Output: APK, not Android App Bundle
- Orientation: Landscape
- Build type: Development build for the first validation build

Save the configuration and run the first build.

## 4. Download and test
When the build finishes successfully, download the APK from Build Automation build history and install it on the Android phone. Test launch, controls, camera switching, vehicle physics, offline operation and save/load.

## Important
The repository currently contains a source foundation and a runtime blockout scene generator, not the finished game. The first cloud build is a compile/install validation build. Production vehicle models, polished city art, complete gameplay systems and device performance tuning remain development work. Do not distribute a build as NEON RUSH 1.0 until those systems are implemented and tested.
