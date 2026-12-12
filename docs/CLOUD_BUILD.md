# Cloud Android Build — phone-only workflow

A desktop Unity Editor is not required on the phone if Unity Build Automation is available for the Unity account. The project can be connected to GitHub and built in Unity's cloud dashboard.

## 1. Create or open a Unity Cloud project

1. Open https://cloud.unity.com/ in a browser and sign in.
2. Create a Unity project for NEON RUSH, or open the project already created for it.
3. Open Development → Build Automation. If it is not shown, add it from the Development menu.
4. Create an Android build configuration.

## 2. Connect GitHub

1. In Build Automation, select Get started / Configure source control.
2. Select GitHub as the source control provider.
3. Authorize Unity to read the public repository.
4. Select `sniaptyfinskiy-ui/NEW-RUSH` and branch `main`.
5. Keep the project subfolder empty: the Unity project root is the repository root.
6. Do not share a GitHub token in ChatGPT. Enter credentials only in the Unity Dashboard.

## 3. Configure the Android target

Use Quick target setup or Target setup:
- Target name: NEON-RUSH-Android
- Branch: main
- Project subfolder: empty
- Unity version: auto-detect from `ProjectSettings/ProjectVersion.txt` (6000.0.40f1)
- Platform: Android
- Architecture: ARM64
- Output: APK, not Android App Bundle
- Orientation: Landscape
- Build type: Development build for the first validation build

The Editor setup script creates the URP asset, startup scene and Android player settings when Unity imports the project. If the scene has not appeared, use **NEON RUSH → Prepare Android Project** in the Unity Editor.

## 4. Run, download and test

1. Save the build configuration and run the first build.
2. Wait for the cloud build to finish.
3. Download the APK from Build Automation build history.
4. Install it on the Android phone.
5. Test launch, controls, camera switching, vehicle physics, offline operation and save/load.

## Alternative: GitHub Actions build

The repository also includes a manual workflow at **Actions → NEON RUSH Android APK → Run workflow**. It builds a Development ARM64 APK and attaches it to the completed workflow run.

GameCI activation is required. For a Unity Personal license:
1. Obtain the Unity `.ulf` license file from Unity Hub on a computer where the Unity Personal license has been activated.
2. In GitHub, open **Settings → Secrets and variables → Actions**.
3. Add repository secrets named `UNITY_LICENSE` (the full contents of the `.ulf` file), `UNITY_EMAIL` and `UNITY_PASSWORD`.
4. Open **Actions → NEON RUSH Android APK → Run workflow**.
5. When the run succeeds, open its Artifacts section and download `NEON-RUSH-Android-APK`.

Never paste Unity credentials or license contents into ChatGPT, issues or source files. If a Unity license file is not available, use Unity Build Automation instead; it manages the cloud build environment separately.

## Important

The current repository is a source prototype and procedural blockout, not a finished game. The first cloud build is a compile/install validation build. Production vehicle models, polished city art, gameplay balancing, performance tuning and device testing remain development work. Do not distribute a build as NEON RUSH 1.0 until those systems are implemented and tested.
