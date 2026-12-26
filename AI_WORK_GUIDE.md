# AI Work Guide

## Scope

- Target RimWorld 1.7 only.
- Keep this mod based on Adaptive Storage Framework (ASF).
- The storage building must remain a single 1×1 cell.
- All game-storable item types must remain eligible; do not add a static category allowlist that would exclude future modded categories.
- Stored items must remain protected from vanilla temperature-based rot.
- The building must have no research prerequisite and should be available for construction as soon as the mod loads.
- The automatic select-all storage filters setting defaults to enabled.
- Do not add power, fuel, research gating, or a separate storage container unless the user explicitly changes the design.

## Architecture

- Building Def parent: AdaptiveStorageMinifiableBase.
- Thing class: AdaptiveStorage.ThingClass.
- Storage graphics: AdaptiveStorage.GraphicsDef.
- Extension: AdaptiveStorage.Extension.temperature.
- Per-cell stack capacity: building.maxItemsInCell = 2147483647.
- showContainedItems = false intentionally avoids rendering every stored Thing on the same map cell; the ASF Contents tab remains enabled.
- Preserve the inherited ASF storage tabs, registration, retrieval, and save behavior.
- Mod settings and automatic storage-filter initialization are implemented in the mod's own C# assembly.
- The filter patch targets RimWorld's Building_Storage.SpawnSetup and checks the exact LillyInfiniteStorage DefName; it does not require a compile-time reference to ASF types.
- Use ThingFilter.SetAllowAll(null, false) to allow every ThingDef the game considers storable.
- Initialize both GetParentStoreSettings().filter and GetStoreSettings().filter when their AllowedDefCount is zero.
- Preserve filters that already contain one or more explicitly allowed ThingDefs.
- When the setting is switched on during a running game, initialize empty filters on already loaded maps.
- The setting is stored in ModSettings and defaults to true for both new and previously unset configurations.

## Important constraints

- maxItemsInCell counts stacks/slots, not total individual item count. Individual stack sizes still obey each ThingDef stackLimit.
- 2147483647 is the maximum signed 32-bit integer, not mathematical infinity. Do not describe this as unbounded memory or unlimited save size.
- ASF's temperature extension changes stored Things' AmbientTemperature; it is intended to stop vanilla rotting but cannot promise to disable arbitrary mod-specific decay systems.
- preventDeteriorationOnTop handles the relevant vanilla environmental deterioration protection for items stored on the building.
- Do not copy KV Infinite Storage's custom Thing container or Harmony patches. KV is a behavioral reference only.
- Do not copy ASF source code. Use its public Def names and XML extension API.
- The automatic filter feature must not overwrite non-empty user filters or globally change unrelated storage buildings.

## Build and validation

- Target framework: net10.0.
- Source/Mod.csproj references Assembly-CSharp.dll, UnityStubs.dll, and Harmony 3.0.
- Local build: Build.bat; paths are relative to the mod root and expect the RimWorld install two levels above the Mods folder.
- GitHub Actions checks out RimWorldLilly/RimWorldModBase at master, sparse-checks dll, builds on Windows with .NET SDK 10, and commits the generated DLL under Assemblies/.
- Validate.bat and Tools/Validate-Mod.ps1 are check-only; they must not auto-build or modify files.

## Repository conventions

- About/About.xml supports only 1.7 and lists ASF and Harmony dependencies.
- About/About.xml registers Lilly.InfiniteStorage.InfiniteStorageMod through modClass.
- The root LoadFolders.xml must load / and 1.7 for v1.7.
- Keep user-facing descriptions in English and Korean.
- Update CHANGELOG.md on every commit.
- Bump the patch component of modVersion to the cumulative repository commit count; use a minor version change for feature additions/removals.
- Keep LICENSE as GPL-3.0-only and mention it once in About description.

## Verification checklist

1. Load with RimWorld 1.7 and a compatible ASF release.
2. Confirm the building appears in the ASF storage architect category without completing any research and can be placed on one cell.
3. Confirm the mod settings category appears and the select-all option defaults to enabled.
4. Confirm an empty filter is populated with every game-storable item definition when a new storage building is placed.
5. Confirm non-empty manual filter choices remain unchanged.
6. Confirm existing empty storage filters are initialized on save load and when the setting is enabled mid-game.
7. Confirm the Contents tab lists the items and allows them to be retrieved.
8. Confirm food does not rot over an extended in-game period.
9. Confirm the building works without power or fuel.
10. Save and reload with a mix of item types already stored.
11. Check logs for missing Defs, null graphics, and storage registration errors.
