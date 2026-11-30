using CheatIncremental;
using UnityEngine;

namespace PureSkillDemoAimbot;

/// <summary>
/// Cached lookups for game singletons that have no static Instance.
/// Unity's == treats destroyed objects as null, so these re-find
/// automatically after a scene/level reload.
/// </summary>
static class GameRefs
{
    static BotManager _botManager;
    public static BotManager BotManager
    {
        get
        {
            if (_botManager == null) _botManager = Object.FindFirstObjectByType<BotManager>();
            return _botManager;
        }
    }

    static PlayerWeapon _weapon;
    public static PlayerWeapon Weapon
    {
        get
        {
            if (_weapon == null) _weapon = Object.FindFirstObjectByType<PlayerWeapon>();
            return _weapon;
        }
    }
}