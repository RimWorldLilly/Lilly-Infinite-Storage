using Verse;

namespace Lilly.InfiniteStorage
{
    public sealed class InfiniteStorageSettings : ModSettings
    {
        public bool autoSelectAllStorageFilters = true;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(
                ref autoSelectAllStorageFilters,
                "autoSelectAllStorageFilters",
                true);
        }
    }
}
