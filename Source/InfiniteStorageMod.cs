using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Lilly.InfiniteStorage
{
    public sealed class InfiniteStorageMod : Mod
    {
        private readonly InfiniteStorageSettings settings;

        public static InfiniteStorageSettings Settings { get; private set; }

        public InfiniteStorageMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<InfiniteStorageSettings>();
            Settings = settings;

            Harmony harmony = new Harmony("Lilly.InfiniteStorage");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        public override string SettingsCategory()
        {
            return "Lilly - Infinite Storage";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            bool previousValue = settings.autoSelectAllStorageFilters;
            listing.CheckboxLabeled(
                "LillyInfiniteStorage_AutoSelectAllFilters".Translate(),
                ref settings.autoSelectAllStorageFilters,
                "LillyInfiniteStorage_AutoSelectAllFilters_Desc".Translate());

            listing.End();

            if (previousValue != settings.autoSelectAllStorageFilters)
            {
                settings.Write();

                if (settings.autoSelectAllStorageFilters)
                    AutoSelectAllStorageFiltersUtility.ApplyToExistingStorages();
            }
        }
    }
}
