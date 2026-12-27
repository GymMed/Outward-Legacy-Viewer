using HarmonyLib;
using OutwardLegacyViewer.UI;

namespace OutwardLegacyViewer.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), "Refresh")]
    internal static class Patch_ItemDetailsDisplay_Refresh
    {
        [HarmonyPostfix]
        private static void Postfix(global::ItemDetailsDisplay __instance)
        {
            LegacyItemDetailsSectionManager.Refresh(__instance);
        }
    }
}
