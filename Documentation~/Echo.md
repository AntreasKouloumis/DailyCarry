# Echo

An opt-in logger tagged by the calling class, with a Unity-style editor window and an on-screen console for testing on a phone.

## Logging

```csharp
using OpusGrade.DailyCarry.Logging;

Echo.Info("Fetched PongBall: 1 active, 9 cached");
Echo.Warning("Rack has fewer than 10 cups");
Echo.Error("BallCatalog is missing", this);
Echo.Raise("Throw speed " + speed);
```

There is no tag to pass. Each call is tagged with the class (script file) it comes from, for example `[BallManager]`, and grouped by its namespace folder, for example `Gameplay/Managers`. The compiler fills in the caller's path through `[CallerFilePath]`, so finding the tag costs a dictionary lookup per call and no stack trace.

| Call | Shown |
| --- | --- |
| `Echo.Info` | When the class or its namespace is switched on |
| `Echo.Warning` | When the class or its namespace is switched on |
| `Echo.Error` | Always |
| `Echo.Raise` | Always, highlighted. For whatever you are testing right now. Removed by the compiler outside the Editor and development builds. |

- A class that logs for the first time is added to the list automatically. It starts in the state of its namespace, or switched off.
- Hidden logs are kept, and both consoles show how many Info and Warning logs are hidden. Switching a class on shows its earlier logs too.
- Shown logs are also written to the Unity Console with a coloured tag. The Echo methods carry `[HideInCallstack]`, so with **Strip logging callstack** turned on in the Unity Console, double-clicking a log opens your code, not Echo's.
- The optional second argument is a context object, as with `Debug.Log`.

## Settings asset

`EchoSettings` (ScriptableObject), created with **Tools > DailyCarry > Echo Settings** at `Assets/Resources/EchoSettings.asset`.

| Field | Default | Meaning |
| --- | --- | --- |
| Tags | empty | One row per class: namespace folder, name, colour, on/off. Filled automatically. |
| Groups | empty | Namespace switches, so new classes in a switched namespace start in the same state. |
| Enable New Tags | off | Whether a class outside any switched namespace starts switched on. |
| Mirror To Unity Console | on | Also write shown logs to the Unity Console. |
| Max Entries | 500 | How many logs are kept in memory. |
| Show In Builds | on | Create the on-screen console in development builds. Release builds never get it. |
| Open With Three Finger Hold | on | Hold three fingers on the screen for half a second to open or close the on-screen console. |
| Show Corner Button | off | A small button in the top-right corner that opens the on-screen console. |

## Echo window

**Tools > DailyCarry > Echo** (also under **Window > DailyCarry**). A normal Unity window, styled like the Unity Console, that works in and out of Play Mode.

- **Log tab**: Unity's log icons, alternating rows, time, coloured class tag and message. Raise rows are highlighted. Click a row for the full message, class and file:line; double-click opens that line in your IDE.
- **Toolbar**: Clear, Pause, Copy, a Raise filter with its count, search across class and message, and the hidden counts.
- **Tags tab**: the namespace tree. Each folder has a foldout and a checkbox that switches everything under it (mixed when some are on); each class has a checkbox, an editable colour and its number of logs. **All On**, **All Off** and **Select Settings** in the toolbar.

## On-screen console

The in-game view of the same logs, designed for a phone. Created automatically in the Editor and in development builds as `Echo` under DontDestroyOnLoad.

- **Open**: hold three fingers on the screen for half a second, or press the backquote key. Nothing is on screen until you do; the corner button is optional and off by default. One- and two-finger input is left free for the game.
- **Log tab**: time, coloured class tag and message. Warnings and errors are tinted, Raise rows are highlighted. Drag to scroll; new logs follow the bottom unless you have scrolled up.
- **Tags tab**: the same namespace tree with a switch per folder and per script.
- **Buttons**: Clear, Pause, Copy, Close, and All on / All off on the Tags tab.
- Scales with screen density and stays inside the safe area.

## Where switches are saved

- In the Editor, switches change the settings asset, so they are kept after Play Mode ends.
- On a device the asset cannot be written, so switches are saved in PlayerPrefs and applied on the next launch.

## Files

```
Runtime/Logging/Echo.cs          the API, log buffer and Unity Console mirror
Runtime/Logging/EchoEntry.cs     one logged line and EchoLevel
Runtime/Logging/EchoTag.cs       one class and one namespace switch
Runtime/Logging/EchoPath.cs      caller path to namespace folder and class
Runtime/Logging/EchoSettings.cs  the ScriptableObject
Runtime/Logging/EchoTree.cs      namespace tree rows for the Tags tabs
Runtime/Logging/EchoView.cs      the on-screen console
Editor/Logging/EchoWindow.cs          the editor window
Editor/Logging/EchoSettingsEditor.cs  inspector with All On / All Off
Editor/Logging/EchoSettingsMenu.cs    Tools > DailyCarry > Echo Settings
```

## Later

- A search field in the on-screen Log tab.
- Pin tags to the top of the Tags tab.
- Stack traces for errors, collapsed by default.
