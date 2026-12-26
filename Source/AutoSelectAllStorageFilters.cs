using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.InfiniteStorage
{
    [HarmonyPatch(typeof(Building_Storage), nameof(Building_Storage.SpawnSetup))]
    internal static class AutoSelectAllStorageFiltersPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Building_Storage __instance)
        {
            if (__instance == null ||
                __instance.def == null ||
                __instance.def.defName != AutoSelectAllStorageFiltersUtility.StorageDefName ||
                InfiniteStorageMod.Settings == null)
            {
                return;
            }

            AutoSelectAllStorageFiltersUtility.ScanForNewDefinitions();
            AutoSelectAllStorageFiltersUtility.ApplyToStorage(__instance);
        }
    }

    internal static class AutoSelectAllStorageFiltersUtility
    {
        public const string StorageDefName = "LillyInfiniteStorage";

        private static bool _definitionScanCompleted;
        private static readonly List<ThingDef> _newStorableThingDefs = new List<ThingDef>();
        private static readonly List<SpecialThingFilterDef> _newConfigurableSpecialFilters =
            new List<SpecialThingFilterDef>();

        public static void ApplyToExistingStorages()
        {
            ScanForNewDefinitions();

            if (Current.Game == null)
                return;

            ThingDef storageDef = DefDatabase<ThingDef>.GetNamedSilentFail(StorageDefName);
            if (storageDef == null || Find.Maps == null)
                return;

            foreach (Map map in Find.Maps)
            {
                if (map == null || map.listerThings == null)
                    continue;

                foreach (Thing thing in map.listerThings.ThingsOfDef(storageDef))
                {
                    Building_Storage storage = thing as Building_Storage;
                    if (storage != null)
                        ApplyToStorage(storage);
                }
            }
        }

        public static void ApplyToStorage(Building_Storage storage)
        {
            if (storage == null || InfiniteStorageMod.Settings == null)
                return;

            bool selectAll = InfiniteStorageMod.Settings.autoSelectAllStorageFilters;
            bool autoAddNewItems = InfiniteStorageMod.Settings.autoAddNewModItems;
            if (!selectAll && !autoAddNewItems)
                return;

            try
            {
                StorageSettings parentSettings = storage.GetParentStoreSettings();
                if (parentSettings != null)
                    ApplyToSettings(parentSettings, selectAll, autoAddNewItems);

                StorageSettings activeSettings = storage.GetStoreSettings();
                if (activeSettings != null)
                    ApplyToSettings(activeSettings, selectAll, autoAddNewItems);
            }
            catch (Exception exception)
            {
                Log.Warning(
                    "[Lilly - Infinite Storage] Could not update automatic storage filters: " +
                    exception);
            }
        }

        public static void ScanForNewDefinitions()
        {
            if (_definitionScanCompleted || InfiniteStorageMod.Settings == null)
                return;

            InfiniteStorageSettings settings = InfiniteStorageMod.Settings;

            try
            {
                List<string> currentThingKeys = new List<string>();
                List<ThingDef> currentThingDefs = new List<ThingDef>();

                foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (thingDef == null || !thingDef.EverStorable(willMinifyIfPossible: true))
                        continue;

                    currentThingKeys.Add(GetDefKey(thingDef));
                    currentThingDefs.Add(thingDef);
                }

                List<string> currentSpecialFilterKeys = new List<string>();
                List<SpecialThingFilterDef> currentSpecialFilters =
                    new List<SpecialThingFilterDef>();

                foreach (SpecialThingFilterDef specialFilter in
                    DefDatabase<SpecialThingFilterDef>.AllDefsListForReading)
                {
                    if (specialFilter == null || !specialFilter.configurable)
                        continue;

                    currentSpecialFilterKeys.Add(GetDefKey(specialFilter));
                    currentSpecialFilters.Add(specialFilter);
                }

                _newStorableThingDefs.Clear();
                _newConfigurableSpecialFilters.Clear();

                if (settings.hasKnownDefBaseline)
                {
                    HashSet<string> previousThingKeys =
                        new HashSet<string>(settings.knownStorableThingDefKeys, StringComparer.Ordinal);
                    HashSet<string> previousSpecialFilterKeys =
                        new HashSet<string>(settings.knownConfigurableSpecialFilterKeys, StringComparer.Ordinal);

                    for (int i = 0; i < currentThingDefs.Count; i++)
                    {
                        if (!previousThingKeys.Contains(currentThingKeys[i]))
                            _newStorableThingDefs.Add(currentThingDefs[i]);
                    }

                    for (int i = 0; i < currentSpecialFilters.Count; i++)
                    {
                        if (!previousSpecialFilterKeys.Contains(currentSpecialFilterKeys[i]))
                            _newConfigurableSpecialFilters.Add(currentSpecialFilters[i]);
                    }
                }

                currentThingKeys.Sort(StringComparer.Ordinal);
                currentSpecialFilterKeys.Sort(StringComparer.Ordinal);

                settings.knownStorableThingDefKeys = currentThingKeys;
                settings.knownConfigurableSpecialFilterKeys = currentSpecialFilterKeys;
                settings.hasKnownDefBaseline = true;
                settings.Write();

                _definitionScanCompleted = true;

                if (settings.autoAddNewModItems &&
                    (_newStorableThingDefs.Count > 0 || _newConfigurableSpecialFilters.Count > 0))
                {
                    ApplyNewDefinitionsToExistingStorages();
                }
            }
            catch (Exception exception)
            {
                _definitionScanCompleted = false;
                Log.Warning(
                    "[Lilly - Infinite Storage] Could not detect newly added item definitions: " +
                    exception);
            }
        }

        private static string GetDefKey(Def def)
        {
            string packageId = def.modContentPack == null
                ? string.Empty
                : def.modContentPack.PackageId;

            return packageId + "|" + def.defName;
        }

        private static void ApplyToSettings(
            StorageSettings storageSettings,
            bool selectAll,
            bool autoAddNewItems)
        {
            if (storageSettings == null || storageSettings.filter == null)
                return;

            if (selectAll)
                ApplyToEmptyFilter(storageSettings.filter);

            if (autoAddNewItems)
                ApplyNewDefinitions(storageSettings.filter);
        }

        private static void ApplyToEmptyFilter(ThingFilter filter)
        {
            if (filter == null || filter.AllowedDefCount > 0)
                return;

            // Allows every ThingDef that the game considers storable.
            filter.SetAllowAll(null, false);
        }

        private static void ApplyNewDefinitions(ThingFilter filter)
        {
            if (filter == null)
                return;

            foreach (ThingDef thingDef in _newStorableThingDefs)
            {
                if (thingDef != null)
                    filter.SetAllow(thingDef, true);
            }

            foreach (SpecialThingFilterDef specialFilter in _newConfigurableSpecialFilters)
            {
                if (specialFilter != null && specialFilter.configurable)
                    filter.SetAllow(specialFilter, true);
            }
        }

        private static void ApplyNewDefinitionsToExistingStorages()
        {
            if (Current.Game == null || Find.Maps == null)
                return;

            ThingDef storageDef = DefDatabase<ThingDef>.GetNamedSilentFail(StorageDefName);
            if (storageDef == null)
                return;

            foreach (Map map in Find.Maps)
            {
                if (map == null || map.listerThings == null)
                    continue;

                foreach (Thing thing in map.listerThings.ThingsOfDef(storageDef))
                {
                    Building_Storage storage = thing as Building_Storage;
                    if (storage == null)
                        continue;

                    try
                    {
                        StorageSettings parentSettings = storage.GetParentStoreSettings();
                        if (parentSettings != null)
                            ApplyNewDefinitions(parentSettings.filter);

                        StorageSettings activeSettings = storage.GetStoreSettings();
                        if (activeSettings != null)
                            ApplyNewDefinitions(activeSettings.filter);
                    }
                    catch (Exception exception)
                    {
                        Log.Warning(
                            "[Lilly - Infinite Storage] Could not add newly loaded mod items to a storage filter: " +
                            exception);
                    }
                }
            }
        }
    }
}
