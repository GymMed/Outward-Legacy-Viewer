using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace OutwardLegacyViewer.UI.Stats
{
    /// <summary>
    /// Renders item stats using the game's own ItemDetailRowDisplay rows (original icons/formatting).
    /// Rows are grouped in a dedicated holder so Content's VerticalLayoutGroup does not add spacing between each row.
    /// </summary>
    public sealed class LegacyStatRowsRenderer
    {
        private readonly RectTransform _contentRoot;
        private readonly Transform _rowTemplate;
        private readonly RectTransform _holder;
        private readonly List<ItemDetailRowDisplay> _rows = new List<ItemDetailRowDisplay>();

        public bool IsValid => _contentRoot != null && _rowTemplate != null && _holder != null;

        public LegacyStatRowsRenderer(ItemDetailsDisplay display, RectTransform contentRoot)
        {
            _contentRoot = contentRoot;
            _rowTemplate = ResolveRowTemplate(display);

            if (_contentRoot == null || _rowTemplate == null)
            {
                OutwardLegacyViewer.Log?.LogWarning("[LegacyStatRowsRenderer] Missing content root or row template; legacy stat rows disabled.");
                return;
            }

            GameObject holderObject = new GameObject("legacyviewer-Stats", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            holderObject.transform.SetParent(_contentRoot, false);
            _holder = holderObject.GetComponent<RectTransform>();

            VerticalLayoutGroup layout = holderObject.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.spacing = 0f;
            layout.padding = new RectOffset(0, 0, 0, 0);

            ContentSizeFitter fitter = holderObject.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _holder.gameObject.SetActive(false);
        }

        public void Show(IReadOnlyList<StatEntry> entries, Transform placeAfter)
        {
            if (!IsValid)
            {
                return;
            }

            if (entries == null || entries.Count == 0)
            {
                Hide();
                return;
            }

            EnsureRowCount(entries.Count);

            int siblingIndex = placeAfter != null ? placeAfter.GetSiblingIndex() + 1 : _contentRoot.childCount;
            _holder.SetSiblingIndex(siblingIndex);
            _holder.gameObject.SetActive(true);

            for (int i = 0; i < _rows.Count; i++)
            {
                ItemDetailRowDisplay row = _rows[i];
                if (row == null)
                {
                    continue;
                }

                if (i >= entries.Count)
                {
                    if (row.IsDisplayed)
                    {
                        row.Hide();
                    }
                    else if (row.gameObject.activeSelf)
                    {
                        row.gameObject.SetActive(false);
                    }
                    continue;
                }

                if (!row.gameObject.activeSelf)
                {
                    row.gameObject.SetActive(true);
                }
                if (!row.IsDisplayed)
                {
                    row.Show();
                }

                ApplyEntry(row, entries[i]);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_holder);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentRoot);
        }

        public void Hide()
        {
            for (int i = 0; i < _rows.Count; i++)
            {
                ItemDetailRowDisplay row = _rows[i];
                if (row == null)
                {
                    continue;
                }

                if (row.IsDisplayed)
                {
                    row.Hide();
                }
                else if (row.gameObject.activeSelf)
                {
                    row.gameObject.SetActive(false);
                }
            }

            if (_holder != null)
            {
                _holder.gameObject.SetActive(false);
            }
        }

        private void EnsureRowCount(int count)
        {
            while (_rows.Count < count)
            {
                Transform clone = UnityEngine.Object.Instantiate(_rowTemplate, _holder);
                clone.name = "legacyviewer-Row" + _rows.Count;
                clone.ResetLocal(true);

                ItemDetailRowDisplay row = clone.GetComponent<ItemDetailRowDisplay>();
                if (row == null)
                {
                    OutwardLegacyViewer.Log?.LogWarning("[LegacyStatRowsRenderer] Cloned row template is missing ItemDetailRowDisplay.");
                    clone.gameObject.SetActive(false);
                    _rows.Add(null);
                    continue;
                }

                row.gameObject.SetActive(false);
                _rows.Add(row);
            }
        }

        private static void ApplyEntry(ItemDetailRowDisplay row, StatEntry entry)
        {
            if (row == null || entry == null)
            {
                return;
            }

            try
            {
                switch (entry.Kind)
                {
                    case StatEntryKind.DamageList:
                        row.SetInfo(entry.Label, entry.DamageList, entry.IsProtection, entry.DisplayPercent);
                        break;
                    default:
                        row.SetInfo(entry.Label, entry.TextValue, entry.Icon);
                        break;
                }
            }
            catch (Exception ex)
            {
                OutwardLegacyViewer.Log?.LogWarning($"[LegacyStatRowsRenderer] Failed to apply stat '{entry.Label}': {ex.Message}");
            }
        }

        private static Transform ResolveRowTemplate(ItemDetailsDisplay display)
        {
            try
            {
                if (display != null)
                {
                    Transform prefab = Traverse.Create(display).Field<Transform>("ItemDetailRowPrefab").Value;
                    if (prefab != null)
                    {
                        return prefab;
                    }

                    Transform detailHolder = Traverse.Create(display).Field<Transform>("m_detailHolder").Value;
                    if (detailHolder != null)
                    {
                        ItemDetailRowDisplay existing = detailHolder.GetComponentInChildren<ItemDetailRowDisplay>(true);
                        if (existing != null)
                        {
                            return existing.transform;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OutwardLegacyViewer.Log?.LogWarning($"[LegacyStatRowsRenderer] Failed to resolve row template: {ex.Message}");
            }

            return null;
        }
    }
}
