using System.Collections.Generic;
using OutwardLegacyViewer.UI.Stats;
using UnityEngine;
using UnityEngine.UI;

namespace OutwardLegacyViewer.UI
{
    /// <summary>
    /// Adds an isolated "Legacy" details section (separator + red label + stat rows) to an ItemDetailsDisplay.
    /// Reuses the game's original row rendering (ItemDetailRowDisplay) so icons/values match the normal weapon UI.
    /// </summary>
    public sealed class LegacyItemDetailsSection
    {
        private readonly Text _labelText;
        private readonly GameObject _separator;
        private readonly GameObject _labelObject;
        private readonly Transform _originalSeparator;
        private readonly Transform _originalDescription;
        private readonly Text _originalDescriptionText;
        private readonly LegacyStatRowsRenderer _statRowsRenderer;

        public bool IsValid => _separator != null && _labelObject != null && _labelText != null;

        public LegacyItemDetailsSection(ItemDetailsDisplay display)
        {
            Transform viewport = display != null
                ? display.transform.Find("ItemDetails/Stats/Scroll View/Viewport")
                : null;

            if (viewport == null)
            {
                OutwardLegacyViewer.Log?.LogWarning("[LegacyItemDetailsSection] Could not find details viewport.");
                return;
            }

            RectTransform contentRoot = viewport.Find("Content") as RectTransform;
            _originalSeparator = contentRoot != null ? contentRoot.Find("Separator") : null;
            _originalDescription = contentRoot != null ? contentRoot.Find("Description") : null;
            _originalDescriptionText = _originalDescription != null
                ? _originalDescription.Find("lblDescription")?.GetComponent<Text>()
                : null;

            if (_originalSeparator == null || _originalDescription == null || contentRoot == null)
            {
                OutwardLegacyViewer.Log?.LogWarning("[LegacyItemDetailsSection] Could not find original separator/description.");
                return;
            }

            Transform separatorClone = Object.Instantiate(_originalSeparator, _originalSeparator.parent);
            separatorClone.name = "legacyviewer-Separator";
            _separator = separatorClone.gameObject;

            Transform labelClone = Object.Instantiate(_originalDescription, _originalDescription.parent);
            labelClone.name = "legacyviewer-Label";
            _labelObject = labelClone.gameObject;

            Transform textTransform = labelClone.Find("lblDescription");
            _labelText = textTransform != null ? textTransform.GetComponent<Text>() : null;

            if (_labelText == null)
            {
                OutwardLegacyViewer.Log?.LogWarning("[LegacyItemDetailsSection] Cloned description has no lblDescription Text.");
                return;
            }

            _labelText.color = Color.red;
            _statRowsRenderer = new LegacyStatRowsRenderer(display, contentRoot);

            _separator.transform.SetAsLastSibling();
            _labelObject.transform.SetAsLastSibling();

            Hide();
        }

        public void ShowLegacy(string label, IReadOnlyList<StatEntry> statEntries)
        {
            if (!IsValid)
            {
                return;
            }

            _labelText.text = label ?? "Legacy";
            _separator.SetActive(true);
            _labelObject.SetActive(true);

            _separator.transform.SetAsLastSibling();
            _labelObject.transform.SetAsLastSibling();

            if (statEntries != null && statEntries.Count > 0)
            {
                _statRowsRenderer.Show(statEntries, _labelObject.transform);
            }
            else
            {
                _statRowsRenderer.Hide();
            }
        }

        public void Hide()
        {
            if (_separator != null)
            {
                _separator.SetActive(false);
            }

            if (_labelObject != null)
            {
                _labelObject.SetActive(false);
            }

            _statRowsRenderer?.Hide();
        }

        public void SyncOriginalDescriptionVisibility()
        {
            if (_originalSeparator == null || _originalDescription == null)
            {
                return;
            }

            bool hasDescription = _originalDescriptionText != null && !string.IsNullOrWhiteSpace(_originalDescriptionText.text);
            _originalSeparator.gameObject.SetActive(hasDescription);
            _originalDescription.gameObject.SetActive(hasDescription);
        }
    }
}
