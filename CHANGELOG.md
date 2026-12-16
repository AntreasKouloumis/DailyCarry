# Changelog

## [2.1.0] - 2026-12-16
- Add Echo, an opt-in logger: `Echo.Info`, `Echo.Warning`, `Echo.Error` and `Echo.Raise`. Each call is tagged with the calling class and grouped by its namespace folder, with no tag to pass.
- Info and Warning show when their class or namespace is switched on; Error and Raise always show. Raise is highlighted and removed outside the Editor and development builds.
- Add the Echo editor window (Tools > DailyCarry > Echo), styled like the Unity Console: Log tab with Raise filter, hidden counts and double-click to open the line, Tags tab with the namespace tree.
- Add the on-screen Echo for phones and development builds: hold three fingers for half a second or press backquote, with nothing on screen until then; switches made on a device are saved on that device.
- Add `EchoSettings` (Tools > DailyCarry > Echo Settings) for the class list, colours and console options.
- The runtime assembly now references `Unity.InputSystem` when that package is installed (`DAILYCARRY_INPUT_SYSTEM`).

## [2.0.0] - 2026-12-15
- Renamed from AntreasKouloumis UTK to DailyCarry, part of OpusGrade.
- Package id is now `com.opusgrade.dailycarry`; repo moved to https://github.com/AntreasKouloumis/DailyCarry.
- Breaking: namespaces moved from `AntreasKouloumis.Libraries.*` to `OpusGrade.DailyCarry.*`; assemblies are now `OpusGrade.DailyCarry` and `OpusGrade.DailyCarry.Editor`.
- Live edit menu moved to Tools > DailyCarry; the default local clone folder is now `OpusGrade/DailyCarry` next to the project.
- Licensed under MIT.

## [1.0.1] - 2026-12-03
- Add push and discard live options to the UTK menu

## [1.0.0] - 2026-12-03
- First release, extracted from Cupball: animations, collections, extensions, utilities, 3D layout groups, attributes, editors and sprites.
- `AnimationData` and `LayoutData` moved into the toolkit; data access through `IDataProvider` / `DataProvider`.
- Live-edit toolbar button and menu.
