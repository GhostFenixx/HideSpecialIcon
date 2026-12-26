using System;
using System.Collections;
using System.Reflection;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace HideSpecialIconGrids.Patches;

public class SlotItemViewNewSlotItemViewPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SlotItemView), nameof(SlotItemView.NewSlotItemView));
    }

    [PatchPostfix]
    public static void Postfix(SlotItemView __instance, Item item)
    {
        if (!HideSpecialIconGridsPlugin.Instance.Enable.Value)
            return;

        if (!(item is CompoundItem lootItem))
            return;

        if (lootItem.Grids != null && lootItem.Grids.Length <= 0)
            return;

        HideSpecialIconGridsPlugin.Instance.Runner.StartCoroutine(DoCoroutine(__instance).WrapToIl2Cpp());
    }

    private static IEnumerator DoCoroutine(SlotItemView slotItemView)
    {
        for (Int32 i = 0; i < HideSpecialIconGridsPlugin.Instance.FramesToWait.Value; i++)
        {
            yield return null;
        }

        // The view can be destroyed while we wait, e.g. if the inventory is closed
        if (slotItemView == null || slotItemView.transform.parent == null)
            yield break;

        GeneratedGridsView generatedGridsView = slotItemView.transform.parent.GetComponentInChildren<GeneratedGridsView>();

        if (generatedGridsView != null)
            generatedGridsView.gameObject.SetActive(false);
    }
}