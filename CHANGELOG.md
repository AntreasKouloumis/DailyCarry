# Changelog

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
