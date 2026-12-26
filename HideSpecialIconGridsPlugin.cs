using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HideSpecialIconGrids.Patches;
using SPTushonka.Reflection.Patching;
using System;
using UnityEngine;

namespace HideSpecialIconGrids;

[BepInPlugin("com.pandahhcorp.hidespecialicongrids", "HideSpecialIconGrids", HideSpecialIconGridsVersion)]
[BepInDependency("com.sptushonka.core")]
public class HideSpecialIconGridsPlugin : BasePlugin
{
    public const string HideSpecialIconGridsVersion = "2.0.0";

    public static HideSpecialIconGridsPlugin Instance { get; private set; }
    public ConfigEntry<Boolean> Enable { get; private set; }
    public ConfigEntry<Int32> FramesToWait { get; private set; }

    // BasePlugin is not a Unity component, so coroutines need their own host
    internal CoroutineRunner Runner { get; private set; }

    public override void Load()
    {
        HideSpecialIconGridsPlugin.Instance = this;
        this.Enable = this.Config.Bind("General", "Enable", true);
        this.FramesToWait = this.Config.Bind("General", "Frames To Wait", 1);
        this.Runner = this.AddComponent<CoroutineRunner>();
        new SlotItemViewNewSlotItemViewPatch().Enable();
        ModulePatch.Summarise("HideSpecialIconGrids");
    }
}
public class CoroutineRunner : MonoBehaviour
{
    public CoroutineRunner(IntPtr pointer) : base(pointer)
    {
    }
}