using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using GlobalSettings;
using HarmonyLib;
using HutongGames.PlayMaker;
using System;
using System.Linq;

[BepInPlugin("com.priler.hksmorerosaries", "HKS More Rosaries", "1.0.1")]
[BepInProcess("Hollow Knight Silksong.exe")]
public class HKSMod : BaseUnityPlugin
{
    private static int rosariesMinMultiplier = 1;
    private static int rosariesMaxMultiplier = 4;

    private static ConfigEntry<int> rosariesMultiplier;
    private new static ManualLogSource Logger;
    private static readonly Random Random = new Random();

    private static bool rosariesFromCocoon = false;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("Plugin loaded and initialized.");

        Harmony.CreateAndPatchAll(typeof(HKSMod), null);

        // HKSMod.rosariesMultiplier = Config.Bind("Gameplay", "RosariesMultiplier", defaultRosariesMultiplier, "Multiplier for more rosaries.");
    }

    [HarmonyPatch(typeof(PlayerData), "AddGeo")]
    [HarmonyPrefix]
    private static bool AddGeoPrefix(PlayerData __instance, ref int amount)
    {
        if (HKSMod.rosariesFromCocoon)
        {
            HKSMod.rosariesFromCocoon = false;
            return true; // return to og method
        }

        // Logger.LogInfo("Picking up ROSARIES " + amount);
        var amountMin = amount * rosariesMinMultiplier;
        var amountMax = amount * (rosariesMaxMultiplier);

        amount = HKSMod.Random.Next(amountMin, amountMax); // get random values in-between min/max mult range

        __instance.geo += amount;
        int currencyCap = Gameplay.GetCurrencyCap(CurrencyType.Money);
        if (__instance.geo > currencyCap)
        {
            __instance.geo = currencyCap;
        }

        return false; // replace original method
    }

    [HarmonyPatch(typeof(HeroController), "CocoonBroken", new Type[]
    {
                typeof(bool),
                typeof(bool)
    })]
    [HarmonyPrefix]
    private static void CocoonBrokenPrefix(ref bool doAirPause, ref bool forceCanBind, HeroController __instance)
    {
        // __instance.playerData.HeroCorpseMoneyPool = __instance.playerData.HeroCorpseMoneyPool;
        HKSMod.rosariesFromCocoon = true;
    }

    //[HarmonyPrefix]
    //[HarmonyPatch(typeof(HeroController), "AddGeoQuietly")]
    //private static bool AddGeoQuietlyPrefix(HeroController __instance, int amount)
    //{
    //    Logger.LogInfo("(quiet) HeroCorpseMoneyPool coins: " + __instance.playerData.HeroCorpseMoneyPool);
    //    Logger.LogInfo("(quiet) Amount coins: " + amount);
    //    Logger.LogInfo("(quiet) GameManager.instance.sceneName: " + GameManager.instance.sceneName);
    //    Logger.LogInfo("(quiet) playerData.HeroCorpseScene: " + __instance.playerData.HeroCorpseScene);

    //    if (amount == __instance.playerData.HeroCorpseMoneyPool && GameManager.instance.sceneName == __instance.playerData.HeroCorpseScene)
    //        return true; // that's a ghost coins pickup, return to original method

    //    __instance.playerData.AddGeo(((int)(amount)));

    //    return false; // skip original
    //}
}