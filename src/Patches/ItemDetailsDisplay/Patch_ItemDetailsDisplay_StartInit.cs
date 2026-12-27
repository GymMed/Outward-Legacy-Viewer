using HarmonyLib;
using OutwardLegacyViewer.UI;

namespace OutwardLegacyViewer.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), "StartInit")]
    internal static class Patch_ItemDetailsDisplay_StartInit
    {
        [HarmonyPostfix]
        private static void Postfix(global::ItemDetailsDisplay __instance)
        {
            LegacyItemDetailsSectionManager.GetOrCreate(__instance);
        }
    }
}
