# Changelog

## 1.0.7 - 2026-12-27

- Fix the Windows CI changelog update expression so generated assembly commits can complete.

## 1.0.6 - 2026-12-27

- Add a mod setting to automatically select all storable items in empty storage filters; enabled by default.
- Preserve filters that already contain user selections and initialize existing empty filters when the option is enabled.
- Add a RimWorld 1.7 C# assembly, local Build.bat, and Windows GitHub Actions build workflow.

## 1.0.5 - 2026-12-26

- Remove the unrequested research prerequisite so the storage building is available immediately.
- Remove the standalone research Def and its Korean and English translations.
- Update construction documentation and validation rules to match research-free construction.

## 1.0.3 - 2026-12-26

- Add a dedicated storage-unit texture instead of reusing the generic mod icon.

## 1.0.2 - 2026-12-26

- Initial implementation of the 1×1 ASF-based storage building.
- Accepts all game-storable item types and uses a very high per-cell stack limit.
- Applies ASF temperature control to prevent vanilla food rot without power or fuel.
- Adds Korean and English Def translations, documentation, icon and validation workflow.
