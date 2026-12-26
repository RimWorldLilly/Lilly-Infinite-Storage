using System;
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
            if (InfiniteStorageMod.Settings == null ||
                !InfiniteStorageMod.Settings.autoSelectAllStorageFilters ||
                __instance == null ||
                __instance.def == null ||
                __instance.def.defName != AutoSelectAllStorageFiltersUtility.StorageDefName)
            {
                return;
            }

            AutoSelectAllStorageFiltersUtility.ApplyToStorage(__instance);
        }
    }

    internal static class AutoSelectAllStorageFiltersUtility
    {
        public const string StorageDefName = "LillyInfiniteStorage";

        public static void ApplyToExistingStorages()
        {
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
            if (storage == null)
                return;

            try
            {
                StorageSettings parentSettings = storage.GetParentStoreSettings();
                if (parentSettings != null)
                    ApplyToEmptyFilter(parentSettings.filter);

                StorageSettings activeSettings = storage.GetStoreSettings();
                if (activeSettings != null)
                    ApplyToEmptyFilter(activeSettings.filter);
            }
            catch (Exception exception)
            {
                Log.Warning(
                    "[Lilly - Infinite Storage] Could not automatically select all storage filters: " +
                    exception);
            }
        }

        private static void ApplyToEmptyFilter(ThingFilter filter)
        {
            if (filter == null || filter.AllowedDefCount > 0)
                return;

            // Allows every ThingDef that the game considers storable.
            filter.SetAllowAll(null, false);
        }
    }
}
