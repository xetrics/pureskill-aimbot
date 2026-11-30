using CheatIncremental;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PureSkillDemoAimbot;

/// <summary>
/// Runs after FPSController.Update has applied mouse look: picks/keeps a target,
/// rotates the view toward its head, and flags AutoFire when on target.
/// </summary>
[HarmonyPatch(typeof(FPSController), "Update")]
static class AimbotPatch
{
    static BotController _locked;

    static void Postfix(FPSController __instance)
    {
        AutoFire.Want = false;

        if (!Plugin.AimbotEnabled.Value || !__instance.InputEnabled || Cursor.lockState != CursorLockMode.Locked)
        {
            _locked = null;
            return;
        }

        if (IsPaused()) return;

        var cam = Camera.main;
        var mgr = GameRefs.BotManager;
        if (cam == null || mgr == null) return;

        Vector3 eye = cam.transform.position;
        // Keep the current target until it dies or ends up behind too many walls
        if (_locked == null || !_locked.IsAlive || !Targeting.CanTarget(mgr, eye, _locked))
            _locked = Targeting.FindTarget(mgr, eye);
        if (_locked == null) return;

        Vector3 head = _locked.HeadPoint;

        AimAt(__instance, cam, eye, head);
        AutoFire.Want = IsOnTarget(cam, head, _locked);
    }

    /// <summary>Temporary holds that keep the lock but skip aiming and firing.</summary>
    static bool IsPaused()
    {
        // Mouse4 held = manual control
        var mouse = Mouse.current;
        if (mouse != null && mouse.backButton.isPressed) return true;

        // Reloading = don't aim or shoot
        var w = GameRefs.Weapon;
        if (w != null && w.IsReloading) return true;

        return false;
    }

    /// <summary>
    /// Rotates toward the target using the camera's actual facing (includes recoil).
    /// Snap mode applies the full correction; smooth mode eases in frame-rate independently.
    /// </summary>
    static void AimAt(FPSController controller, Camera cam, Vector3 eye, Vector3 target)
    {
        Vector3 fwd = cam.transform.forward;
        Vector3 dir = (target - eye).normalized;

        float errYaw = Mathf.DeltaAngle(
            Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg,
            Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
        float errPitch = (Mathf.Asin(dir.y) - Mathf.Asin(fwd.y)) * Mathf.Rad2Deg;

        float k = Plugin.AimbotSnap.Value
            ? 1f
            : 1f - Mathf.Exp(-Plugin.AimbotSmoothing.Value * Time.deltaTime);
        controller.Yaw += errYaw * k;
        controller.Pitch = Mathf.Clamp(controller.Pitch + errPitch * k, -85f, 85f);
        controller.ApplyRotation();
    }

    /// <summary>True when the (just-rotated) crosshair is within the head's angular size.</summary>
    static bool IsOnTarget(Camera cam, Vector3 head, BotController bot)
    {
        Vector3 to = head - cam.transform.position;
        float radius = Mathf.Max(bot.HeadRadius, 0.08f);
        float tolerance = Mathf.Atan2(radius, to.magnitude) * Mathf.Rad2Deg * 0.8f;
        return Vector3.Angle(cam.transform.forward, to) < tolerance;
    }
}

static class Targeting
{
    static readonly RaycastHit[] _hits = new RaycastHit[16];

    /// <summary>Highest bounty first, then closest; skips bots behind too many walls.</summary>
    public static BotController FindTarget(BotManager mgr, Vector3 eye)
    {
        BotController best = null;
        BotBounty bestBounty = default;
        float bestDist = float.MaxValue;

        foreach (var bot in mgr.Bots)
        {
            if (bot == null || !bot.IsAlive || !CanTarget(mgr, eye, bot)) continue;

            BotBounty bounty = bot.Bounty;
            float dist = (bot.HeadPoint - eye).sqrMagnitude;

            if (best == null || bounty > bestBounty || (bounty == bestBounty && dist < bestDist))
            {
                best = bot;
                bestBounty = bounty;
                bestDist = dist;
            }
        }
        return best;
    }

    /// <summary>True if the bot's head is behind no more walls than the wallbang setting allows.</summary>
    public static bool CanTarget(BotManager mgr, Vector3 eye, BotController bot)
    {
        var level = Plugin.Wallbang.Value;
        if (level == WallbangLevel.AllWalls) return true;

        return WallsBetween(mgr, eye, bot.HeadPoint) <= (int)level;
    }

    /// <summary>
    /// Number of environment colliders the line from -> to passes into.
    /// Uses the same layer mask the game uses for its own visibility checks.
    /// </summary>
    static int WallsBetween(BotManager mgr, Vector3 from, Vector3 to)
    {
        Vector3 delta = to - from;
        float dist = delta.magnitude;
        if (dist < 0.001f) return 0;

        return Physics.RaycastNonAlloc(from, delta / dist, _hits, dist,
            mgr.EnvironmentMask, QueryTriggerInteraction.Ignore);
    }
}