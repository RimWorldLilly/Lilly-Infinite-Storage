# Lilly - Infinite Storage

A 1×1 infinite-style storage building for RimWorld 1.7. It uses the storage implementation provided by [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework).

## Features

- **Footprint:** 1×1.
- **Accepted items:** Every item type that the game considers storable. No category whitelist is used; this includes food, medicine, raw resources, weapons, apparel, body parts, and other storable items.
- **Rot prevention:** ASF temperature extension lowers the ambient temperature of stored items to at most -20°C.
- **Environmental deterioration:** preventDeteriorationOnTop is enabled.
- **Power and fuel:** None required.
- **Storage UI:** Uses the ASF Contents tab and standard item retrieval.
- **Rendering:** Contained item rendering is hidden; only the storage building graphic is shown. Contents remain accessible in the Contents tab.

## Storage filter settings

### Automatically select all storage filters

Enabled by default.

- When a storage filter is empty, it is populated with every ThingDef the game considers storable.
- Filters that already contain user selections are not overwritten.
- Existing storage buildings with empty filters are initialized when the building is loaded.
- Enabling the option during a game immediately initializes empty filters on currently loaded maps.
- Disabling the option stops future select-all initialization. It does not undo filters that were already populated.

### Automatically add new items when mods change

Enabled by default.

- Detects newly introduced storable ThingDefs when a mod or DLC is enabled or an existing mod is updated.
- Adds only the new item definitions and configurable special filters to existing infinite-storage filters.
- Existing item selections and restrictions are preserved.
- Items removed by disabling a mod are not automatically removed from storage filters.
- The known Def list is saved in the mod settings and applied when an existing storage building loads or a new one is placed.

## Capacity details

maxItemsInCell is set to 2147483647, the maximum signed 32-bit integer. This is an extremely high stack-slot limit, not mathematical infinity. Practical limits are still imposed by memory and the game's data structures. Each individual stack continues to obey its ThingDef stackLimit.

## Construction

- **Research:** None required.
- **Materials:** 1 steel and 1 spacer component.
- **Work:** 1,000.

## Requirements

- [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework), using a RimWorld 1.7-compatible release.
- Harmony, required by ASF and the filter initialization patch.

## Implementation

The building inherits AdaptiveStorageMinifiableBase and uses AdaptiveStorage.ThingClass. Storage registration, retrieval, the Contents tab, and storage data remain ASF-owned.

Temperature settings use AdaptiveStorage.Extension.temperature:

- coolingOffset = 1000
- coolingMin = -20
- requiresPower = false
- requiresSwitchOn = false
- requiresFuel = false

Select-all initialization uses the game's ThingFilter.SetAllowAll(null, false). New-item detection tracks the DefName and owning package ID of storable ThingDefs and configurable SpecialThingFilterDefs, then compares the lists with the previous run.

AdaptiveStorage.GraphicsDef.showContainedItems is disabled so a large number of stored Things are not individually rendered on the same map cell. This does not disable storage or the Contents tab.

## Limitations

- “All items” means all items the game considers storable. Pawns, buildings, terrain, and other non-storable Things are not supported by this definition.
- The capacity is effectively enormous, not literally infinite. Holding very large numbers of distinct Thing stacks increases save size and memory usage.
- ASF temperature control lowers AmbientTemperature for stored Things. It cannot guarantee that every mod-specific spoilage or deterioration system is disabled.
- In-game placement, mod-update migration, save/load, and food-rot behavior must still be verified with the actual RimWorld 1.7 and ASF combination.

## Development and validation

- Source/Mod.csproj builds Assemblies/Lilly.InfiniteStorage.dll against RimWorld 1.7 reference assemblies and Harmony.
- Build.bat performs a local Release build using the RimWorld installation path.
- GitHub Actions builds on Windows using the reference DLLs in RimWorldModBase/dll and commits the generated assembly under Assemblies/.
- Validate.bat checks XML and required source settings only; it does not build or modify files.
