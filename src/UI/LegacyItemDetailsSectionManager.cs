using System.Collections.Generic;
using HarmonyLib;
using OutwardLegacyViewer.UI.Stats;
using OutwardLegacyViewer.Utility;

namespace OutwardLegacyViewer.UI
{
    public static class LegacyItemDetailsSectionManager
    {
        private static readonly Dictionary<ItemDetailsDisplay, LegacyItemDetailsSection> Sections =
            new Dictionary<ItemDetailsDisplay, LegacyItemDetailsSection>();

        public static LegacyItemDetailsSection GetOrCreate(ItemDetailsDisplay display)
        {
            if (display == null)
            {
                return null;
            }

            if (Sections.TryGetValue(display, out LegacyItemDetailsSection existing) && existing != null)
            {
                return existing;
            }

            LegacyItemDetailsSection section = new LegacyItemDetailsSection(display);
            Sections[display] = section;
            return section;
        }

        public static void Refresh(ItemDetailsDisplay display)
        {
            LegacyItemDetailsSection section = GetOrCreate(display);
            if (section == null || !section.IsValid)
            {
                return;
            }

            Item item = Traverse.Create(display).Field<Item>("m_lastItem").Value;
            section.SyncOriginalDescriptionVisibility();

            if (item == null)
            {
                section.Hide();
                return;
            }

            // If the viewed item is itself a legacy item, do not duplicate its own stats.
            if (LegacyItemDetector.IsLegacyItem(item.ItemID))
            {
                section.Hide();
                return;
            }

            if (!LegacyItemDetector.TryGetLegacyCounterpart(item, out Item legacyPrefab))
            {
                section.Hide();
                return;
            }

            List<StatEntry> stats = ItemStatExtractor.GetStatEntries(legacyPrefab);
            if (stats == null || stats.Count == 0)
            {
                section.Hide();
                return;
            }

            string label = string.IsNullOrWhiteSpace(legacyPrefab.Name) ? "Legacy" : legacyPrefab.Name;
            section.ShowLegacy(label, stats);
        }
    }
}
