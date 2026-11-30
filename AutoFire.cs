using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PureSkillDemoAimbot;

/// <summary>
/// Fakes the game's Player/Attack input action while the aimbot is on target.
/// </summary>
static class AutoFire
{
    /// <summary>Set each frame by the aimbot; read by the input patches below.</summary>
    public static bool Want;

    public static bool IsFireAction(InputAction a) =>
        a != null && a.name == "Attack" && a.actionMap != null && a.actionMap.name == "Player";
}

/// <summary>Held: covers automatic weapons.</summary>
[HarmonyPatch(typeof(InputAction), nameof(InputAction.IsPressed))]
static class FireHeldPatch
{
    static void Postfix(InputAction __instance, ref bool __result)
    {
        if (!__result && AutoFire.Want && AutoFire.IsFireAction(__instance))
            __result = true;
    }
}

/// <summary>Pressed this frame: pulses every other frame so semi-autos see fresh clicks.</summary>
[HarmonyPatch(typeof(InputAction), nameof(InputAction.WasPressedThisFrame))]
static class FirePressedPatch
{
    static void Postfix(InputAction __instance, ref bool __result)
    {
        if (!__result && AutoFire.Want && AutoFire.IsFireAction(__instance) && (Time.frameCount & 1) == 0)
            __result = true;
    }
}