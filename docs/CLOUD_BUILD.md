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


## Alternative: build from GitHub Actions

The repository also includes a manual workflow at **Actions → NEON RUSH Android APK → Run workflow**. It builds a Development ARM64 APK and attaches it to the completed workflow run.

GameCI activation is required. For a Unity Personal license:
1. Obtain the Unity `.ulf` license file from Unity Hub on a computer where the Unity Personal license has been activated.
2. In GitHub, open **Settings → Secrets and variables → Actions**.
3. Add repository secrets named `UNITY_LICENSE` (the full contents of the `.ulf` file), `UNITY_EMAIL` and `UNITY_PASSWORD`.
4. Open **Actions → NEON RUSH Android APK → Run workflow**.
5. When the run succeeds, open its Artifacts section and download `NEON-RUSH-Android-APK`.

Never paste Unity credentials or license contents into ChatGPT, issues, or source files. If a Unity license file is not available, use Unity Build Automation instead; it manages the cloud build environment separately.
