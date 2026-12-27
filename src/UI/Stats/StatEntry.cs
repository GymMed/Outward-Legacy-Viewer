using UnityEngine;

namespace OutwardLegacyViewer.UI.Stats
{
    public sealed class StatEntry
    {
        public StatEntryKind Kind { get; }
        public string Label { get; }
        public string TextValue { get; }
        public DamageList DamageList { get; }
        public bool IsProtection { get; }
        public bool DisplayPercent { get; }
        public Sprite Icon { get; }

        private StatEntry(StatEntryKind kind, string label, string textValue, DamageList damageList, bool isProtection, bool displayPercent, Sprite icon)
        {
            Kind = kind;
            Label = label;
            TextValue = textValue;
            DamageList = damageList;
            IsProtection = isProtection;
            DisplayPercent = displayPercent;
            Icon = icon;
        }

        public static StatEntry Text(string label, string value, Sprite icon = null)
        {
            return new StatEntry(StatEntryKind.Text, label, value ?? string.Empty, null, false, false, icon);
        }

        public static StatEntry Damages(string label, DamageList damageList, bool isProtection = false, bool displayPercent = false)
        {
            return new StatEntry(StatEntryKind.DamageList, label, null, damageList, isProtection, displayPercent, null);
        }
    }
}
