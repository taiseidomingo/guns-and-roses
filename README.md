# Guns and Roses

An offline-first, realistic military FPS for Android, built with Unity 6 LTS, URP and C#.

Status: Milestone 00, project initialization. There is no gameplay yet.

Unity version: **6000.3.31f1** (Unity 6.3 LTS). The game runs on ARM64 phones with Android 8.0 or later.

## Building online

The game is built by [Unity Build Automation](https://docs.unity.com/en-us/build-automation), so Unity
doesn't have to be installed on your computer. The build target in the Unity Dashboard uses:

| Setting | Value |
| --- | --- |
| Platform | Android |
| Branch | `main` |
| Unity version | Auto detect |
| Android SDK version | 36 |
| Credentials | Auto-generated debug keystore |
| Bundle ID | `com.taiseidomingo.gunsandroses` |
| Pre-Export Method (Advanced settings) | `CloudBuildHooks.PreExport` |
| Auto-build | Off, to save free build minutes |

Before each build, `CloudBuildHooks.PreExport` applies the settings below and creates the URP assets if
they are missing. It then prints the files Unity generated to the build log, on lines starting with
`GNR-EXPORT`, so they can be recovered from the log and committed.

A release for Google Play also needs **Build app bundles (.aab)** turned on and a release keystore
uploaded in the dashboard. Never commit the keystore, and back it up with its passwords.

## Settings

| Setting | Value |
| --- | --- |
| Orientation | Landscape, both directions |
| Application ID | `com.taiseidomingo.gunsandroses` (permanent once published) |
| Scripting backend | IL2CPP, ARM64 only |
| Android versions | Minimum API 26 (Android 8.0), target API 36 (Android 16) |
| Graphics | URP, linear color, Vulkan with OpenGL ES 3 as fallback |
| Internet permission | Not forced |
| Version control | Force Text serialization, Visible Meta Files |

These are defined in `Assets/_Project/Editor/ProjectSetup.cs`.

## Folder structure

```text
Assets/Editor/      Hook that Unity Build Automation calls
Assets/_Project/
  Art/        Models, textures, materials, animations
  Audio/      Sound effects and music
  Editor/     Project setup and build tools, not included in the game
  Prefabs/    Reusable game objects
  Scenes/     Game scenes
  Scripts/    Game code
  Settings/   URP assets
Packages/         Package list
ProjectSettings/  Unity project settings
```

Imported third-party assets stay outside `_Project`, so they are easy to tell apart.

## Using a local editor (optional)

Open the folder with Unity 6000.3.31f1 and Android Build Support, then use the **Guns and Roses** menu to
apply the settings and build.

## Git

Commit `Assets`, `Packages` and `ProjectSettings`, always including `.meta` files. `Library`, `Temp`,
`Logs`, `UserSettings` and `Builds` are ignored because Unity regenerates them.
