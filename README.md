<p align="center"><img src=".github/icon.png" width="96" alt="DailyCarry"></p>

# DailyCarry

Unity toolkit: Echo logging, animation handlers, collections, extensions, 3D layout groups, inspector attributes and editor tools, as a UPM package.

**Everything you reach for, every project.** Part of [OpusGrade](https://github.com/AntreasKouloumis/OpusGrade).

## What it does

- **Echo**: opt-in logging tagged by class and grouped by namespace, with a Unity-style console window and an on-screen console for testing on a phone
- **Animations**: animation handlers (move, rotate, scale, fade, colour) driven by `AnimationData`
- **Collections**: cache, catalog and index ScriptableObject collections with custom inspectors
- **Extensions / Utilities**: general extension and utility libraries
- **Gui**: horizontal and vertical 3D layout groups driven by `LayoutData`
- **Attributes**: `[Button]` and `[ReadOnly]` inspector attributes
- **Editor**: folder colour coding, collection editors, live-edit switch for this package
- **Sprites**: gradients, nine-slices, resolution and transparency helpers

## Install

Requires Unity 6.0 or newer, and UniTask in the project (Unity packages cannot declare git dependencies). Add both to `Packages/manifest.json`:

```
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.11",
"com.opusgrade.dailycarry": "https://github.com/AntreasKouloumis/DailyCarry.git#v2.1.0"
```

## Data

Toolkit components load their data through `DataProvider`. Each project registers its own loader once at startup:

```csharp
DataProvider.Register(new MyDataProvider()); // implements IDataProvider
```

## Echo

```csharp
Echo.Info("Fetched PongBall: 1 active, 9 cached");   // shown when BallManager is switched on
Echo.Raise("Throw speed " + speed);                  // always shown, highlighted, dev builds only
```

No tag to pass: each log is tagged with the calling class and grouped by its namespace folder. Info and Warning are opt-in per class or namespace; Error and Raise always show. Switch classes in **Tools > DailyCarry > Echo**, in **Echo Settings**, or in the on-screen console on a device (hold three fingers for half a second). See [Documentation~/Echo.md](Documentation~/Echo.md).

## Editing the toolkit from a project

Click the **DailyCarry** button in the main toolbar (next to Play), or use **Tools > DailyCarry**.

- **DailyCarry: v2.x.x** means the project uses the released version from GitHub.
- **DailyCarry: LIVE** means the project uses your local clone (default: `OpusGrade/DailyCarry` next to the project), so edits apply immediately.

To release changes: commit in the DailyCarry folder, bump `version` in `package.json`, then

```
git tag v2.1.0
git push origin main --tags
```

and click the button to switch the project back to the released version.

## License

MIT. See [LICENSE](LICENSE).
