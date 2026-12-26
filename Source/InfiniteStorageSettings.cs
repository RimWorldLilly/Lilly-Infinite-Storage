using System.Collections.Generic;
using Verse;

namespace Lilly.InfiniteStorage
{
    public sealed class InfiniteStorageSettings : ModSettings
    {
        public bool autoSelectAllStorageFilters = true;
        public bool autoAddNewModItems = true;
        public bool hasKnownDefBaseline;
        public List<string> knownStorableThingDefKeys = new List<string>();
        public List<string> knownConfigurableSpecialFilterKeys = new List<string>();

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(
                ref autoSelectAllStorageFilters,
                "autoSelectAllStorageFilters",
                true);
            Scribe_Values.Look(
                ref autoAddNewModItems,
                "autoAddNewModItems",
                true);
            Scribe_Values.Look(
                ref hasKnownDefBaseline,
                "hasKnownDefBaseline",
                false);

            Scribe_Collections.Look(
                ref knownStorableThingDefKeys,
                "knownStorableThingDefKeys",
                LookMode.Value);
            Scribe_Collections.Look(
                ref knownConfigurableSpecialFilterKeys,
                "knownConfigurableSpecialFilterKeys",
                LookMode.Value);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (knownStorableThingDefKeys == null)
                    knownStorableThingDefKeys = new List<string>();

                if (knownConfigurableSpecialFilterKeys == null)
                    knownConfigurableSpecialFilterKeys = new List<string>();
            }
        }
    }
}
