using System;
using System.Collections.Generic;

namespace OutwardLegacyViewer.Utility
{
    /// <summary>
    /// Detects legacy (pre-DE) items and resolves legacy/DE counterpart pairs.
    /// A legacy item is an old pre-DE item whose ID is referenced by a DE replacement's LegacyItemID.
    /// </summary>
    public static class LegacyItemDetector
    {
        private static readonly object Sync = new object();
        private static HashSet<int> _legacyItemIds;
        private static Dictionary<int, int> _replacementIdByLegacyId;

        public static bool IsLegacyItem(Item item)
        {
            if (item == null)
            {
                return false;
            }

            return IsLegacyItem(item.ItemID);
        }

        public static bool IsLegacyItem(int itemId)
        {
            if (itemId <= 0)
            {
                return false;
            }

            EnsureInitialized();
            return _legacyItemIds != null && _legacyItemIds.Contains(itemId);
        }

        /// <summary>
        /// True when this item is a DE replacement that maps back to a legacy item.
        /// </summary>
        public static bool HasLegacyMapping(Item item)
        {
            return item != null && item.LegacyItemID != -1;
        }

        public static bool TryGetLegacyCounterpart(Item item, out Item legacyPrefab)
        {
            legacyPrefab = null;
            if (item == null || item.LegacyItemID == -1)
            {
                return false;
            }

            legacyPrefab = GetPrefab(item.LegacyItemID);
            return legacyPrefab != null;
        }

        public static bool TryGetReplacementForLegacyItem(Item item, out Item replacementPrefab)
        {
            replacementPrefab = null;
            if (item == null)
            {
                return false;
            }

            EnsureInitialized();
            if (_replacementIdByLegacyId == null)
            {
                return false;
            }

            if (!_replacementIdByLegacyId.TryGetValue(item.ItemID, out int replacementId))
            {
                return false;
            }

            replacementPrefab = GetPrefab(replacementId);
            return replacementPrefab != null;
        }


        private static Item GetPrefab(int itemId)
        {
            try
            {
                return ResourcesPrefabManager.Instance != null
                    ? ResourcesPrefabManager.Instance.GetItemPrefab(itemId)
                    : null;
            }
            catch (Exception ex)
            {
                OutwardLegacyViewer.Log?.LogError($"[LegacyItemDetector] Failed to resolve prefab {itemId}: {ex}");
                return null;
            }
        }

        private static void EnsureInitialized()
        {
            if (_legacyItemIds != null)
            {
                return;
            }

            lock (Sync)
            {
                if (_legacyItemIds != null)
                {
                    return;
                }

                HashSet<int> ids = new HashSet<int>();
                Dictionary<int, int> replacementByLegacyId = new Dictionary<int, int>();

                try
                {
                    Dictionary<string, Item> prefabs = ResourcesPrefabManager.ITEM_PREFABS;
                    if (prefabs == null)
                    {
                        _legacyItemIds = ids;
                        _replacementIdByLegacyId = replacementByLegacyId;
                        return;
                    }

                    foreach (KeyValuePair<string, Item> pair in prefabs)
                    {
                        Item prefab = pair.Value;
                        if (prefab == null)
                        {
                            continue;
                        }

                        int legacyId = prefab.LegacyItemID;
                        if (legacyId > 0)
                        {
                            ids.Add(legacyId);

                            // Keep first mapping; avoids accidental overwrite on duplicates.
                            if (!replacementByLegacyId.ContainsKey(legacyId))
                            {
                                replacementByLegacyId[legacyId] = prefab.ItemID;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    OutwardLegacyViewer.Log?.LogError($"[LegacyItemDetector] Failed to build legacy ID cache: {ex}");
                }

                _legacyItemIds = ids;
                _replacementIdByLegacyId = replacementByLegacyId;
            }
        }
    }
}
