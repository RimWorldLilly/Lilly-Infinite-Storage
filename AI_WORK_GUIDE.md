# AI Work Guide

## Scope

- Target RimWorld 1.7 only.
- Keep this mod based on Adaptive Storage Framework (ASF).
- The storage building must remain a single 1×1 cell.
- All game-storable item types must remain eligible; do not add a static category allowlist that would exclude future modded categories.
- Stored items must remain protected from vanilla temperature-based rot.
- The building must have no research prerequisite and should be available for construction as soon as the mod loads.
- Do not add power, fuel, research gating, or a separate storage container unless the user explicitly changes the design.

## Architecture

- Building Def parent: AdaptiveStorageMinifiableBase.
- Thing class: AdaptiveStorage.ThingClass.
- Storage graphics: AdaptiveStorage.GraphicsDef.
- Extension: AdaptiveStorage.Extension.temperature.
- Per-cell stack capacity: building.maxItemsInCell = 2147483647.
- showContainedItems = false intentionally avoids rendering every stored Thing on the same map cell; the ASF Contents tab remains enabled.
- Preserve the inherited ASF storage tabs, registration, retrieval, and save behavior.

## Important constraints

- maxItemsInCell counts stacks/slots, not total individual item count. Individual stack sizes still obey each ThingDef stackLimit.
- 2147483647 is the maximum signed 32-bit integer, not mathematical infinity. Do not describe this as unbounded memory or unlimited save size.
- ASF's temperature extension changes stored Things' AmbientTemperature; it is intended to stop vanilla rotting but cannot promise to disable arbitrary mod-specific decay systems.
- preventDeteriorationOnTop handles the relevant vanilla environmental deterioration protection for items stored on the building.
- Do not copy KV Infinite Storage's custom Thing container or Harmony patches. KV is a behavioral reference only.
- Do not copy ASF source code. Use its public Def names and XML extension API.

## Repository conventions

- About/About.xml supports only 1.7 and lists ASF and Harmony dependencies.
- The root LoadFolders.xml must load / and 1.7 for v1.7.
- Keep user-facing descriptions in English and Korean.
- Update CHANGELOG.md on every commit.
- Bump the patch component of modVersion to the cumulative repository commit count; use a minor version change for feature additions/removals.
- Keep LICENSE as GPL-3.0-only and mention it once in About description.
- Validation scripts are check-only. Do not turn them into auto-build or auto-fix scripts.
- No Build.bat is needed while the project remains XML-only and contains no C# project.

## Verification checklist

1. Load with RimWorld 1.7 and a compatible ASF release.
2. Confirm the building appears in the ASF storage architect category without completing any research and can be placed on one cell.
3. Confirm it accepts food, rotten food, medicine, apparel, weapons, resources, chunks, and items added by other mods.
4. Confirm the Contents tab lists the items and allows them to be retrieved.
5. Confirm food does not rot over an extended in-game period.
6. Confirm the building works without power or fuel.
7. Save and reload with a mix of item types already stored.
8. Check logs for missing Defs, null graphics, and storage registration errors.
