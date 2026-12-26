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
- **Research requirement:** None. The building is available as soon as the mod loads successfully.

## Capacity details

maxItemsInCell is set to 2147483647, the maximum signed 32-bit integer. This is an extremely high stack-slot limit, not mathematical infinity. Practical limits are still imposed by memory and the game's data structures. Each individual stack continues to obey its ThingDef stackLimit.

## Construction

- **Research:** None required.
- **Materials:** 1 steel and 1 spacer component.
- **Work:** 1,000.

## Requirements

- [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework), using a RimWorld 1.7-compatible release.
- Harmony, required by ASF.

## Implementation

The building inherits AdaptiveStorageMinifiableBase and uses AdaptiveStorage.ThingClass. Storage registration, retrieval, the Contents tab, and storage data remain ASF-owned; this mod does not introduce a separate item container or replace those systems with Harmony patches.

Temperature settings use AdaptiveStorage.Extension.temperature:

- coolingOffset = 1000
- coolingMin = -20
- requiresPower = false
- requiresSwitchOn = false
- requiresFuel = false

AdaptiveStorage.GraphicsDef.showContainedItems is disabled so a large number of stored Things are not individually rendered on the same map cell. This does not disable storage or the Contents tab.

## Limitations

- “All items” means all items the game considers storable. Pawns, buildings, terrain, and other non-storable Things are not supported by this definition.
- The capacity is effectively enormous, not literally infinite. Holding very large numbers of distinct Thing stacks increases save size and memory usage.
- ASF temperature control lowers AmbientTemperature for stored Things. It cannot guarantee that every mod-specific spoilage or deterioration system is disabled.
- In-game placement, save/load, and food-rot behavior must still be verified with the actual RimWorld 1.7 and ASF combination.

## Development and validation

This is an XML/Def-only mod that uses ASF's existing classes, so it has no C# assembly to compile.

Validate.bat checks XML parsing and required Def settings. It does not build or modify files.
