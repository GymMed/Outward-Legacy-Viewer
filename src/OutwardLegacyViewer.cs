using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace OutwardLegacyViewer
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [BepInDependency("gymmed.outward_inventory_scroll_fix", BepInDependency.DependencyFlags.SoftDependency)]
    public class OutwardLegacyViewer : BaseUnityPlugin
    {
        public const string GUID = "gymmed.outward_legacy_viewer";
        public const string NAME = "Outward Legacy Viewer";
        public const string VERSION = "1.0.0";

        internal static ManualLogSource Log;

        internal void Awake()
        {
            Log = Logger;
            Log.LogMessage($"{NAME} {VERSION} loaded.");

            new Harmony(GUID).PatchAll();
        }
    }
}
