using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PureSkillDemoAimbot;

/// <summary>How many walls may be between the camera and a target's head.</summary>
public enum WallbangLevel
{
    NoWalls = 0,
    OneWall = 1,
    TwoWalls = 2,
    AllWalls = 3,
}

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    // ── Logging ──────────────────────────────────────────────────────────────
    internal static new ManualLogSource Logger;
    public static void Log(object msg) => Logger.LogInfo($"[{MyPluginInfo.PLUGIN_GUID}] {msg}");

    // ── Config ───────────────────────────────────────────────────────────────
    public static ConfigEntry<bool> UIEnabled { get; private set; }
    public static ConfigEntry<KeyboardShortcut> UIToggleBind { get; private set; }

    public static ConfigEntry<bool> AimbotEnabled { get; private set; }
    public static ConfigEntry<bool> AimbotSnap { get; private set; }
    public static ConfigEntry<float> AimbotSmoothing { get; private set; }
    public static ConfigEntry<KeyboardShortcut> AimbotToggleBind { get; private set; }
    public static ConfigEntry<KeyboardShortcut> AimbotSnapToggleBind { get; private set; }
    public static ConfigEntry<WallbangLevel> Wallbang { get; private set; }
    public static ConfigEntry<KeyboardShortcut> WallbangCycleBind { get; private set; }

    private GUIStyle _textStyle;

    // ── Unity lifecycle ──────────────────────────────────────────────────────
    private void Awake()
    {
        Logger = base.Logger;

        BindConfig();
        CreateStyles();

        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();

        Log($"loaded. Game version: {Application.version}");
    }

    private void Update()
    {
        if (UIToggleBind.Value.IsDown())
        {
            UIEnabled.Value = !UIEnabled.Value;
            Log($"UI toggled: {UIEnabled.Value}");
        }

        if (AimbotToggleBind.Value.IsDown())
        {
            AimbotEnabled.Value = !AimbotEnabled.Value;
            Log($"aimbot toggled: {AimbotEnabled.Value}");
        }

        if (AimbotSnapToggleBind.Value.IsDown())
        {
            AimbotSnap.Value = !AimbotSnap.Value;
            Log($"aimbot mode: {(AimbotSnap.Value ? "snap" : "smooth")}");
        }

        if (WallbangCycleBind.Value.IsDown())
        {
            Wallbang.Value = (WallbangLevel)(((int)Wallbang.Value + 1) % 4);
            Log($"wallbang: {Wallbang.Value}");
        }
    }

    private void OnGUI()
    {
        if (UIEnabled.Value)
        {
            GUI.Label(new Rect(20, 20, 400, 50), $"Aimbot (F5): {AimbotEnabled.Value}", _textStyle);
            string mode = AimbotSnap.Value ? "Snap" : $"Smooth ({AimbotSmoothing.Value})";
            GUI.Label(new Rect(20, 40, 400, 50), $"Mode (F6): {mode}", _textStyle);
            GUI.Label(new Rect(20, 60, 400, 50), $"Wallbang (F7): {Wallbang.Value}", _textStyle);

            if (Hub.IsOpen && Hub.CanGiveCases && GUI.Button(new Rect(20, 90, 140, 28), "Give 5 cases"))
                Hub.GiveCases(5);
        }
    }

    // ── Setup ────────────────────────────────────────────────────────────────
    private void BindConfig()
    {
        UIEnabled = Config.Bind("General", "UIEnabled", true, "Enables or disables the helper UI in the top left.");
        UIToggleBind = Config.Bind("Keybinds", "UIToggleBind", new KeyboardShortcut(KeyCode.F4), "Enable/disable helper UI");

        AimbotEnabled = Config.Bind("General", "EnableAimbot", false,
            "Enables or disables the aimbot.");
        AimbotSnap = Config.Bind("General", "AimbotSnap", false,
            "true = snap instantly to the target; false = rotate toward it using AimbotSmoothing.");
        AimbotSmoothing = Config.Bind("General", "AimbotSmoothing", 20f,
            "Smoothing of aimbot snap. Higher = faster snap. Ignored when AimbotSnap is on.");
        AimbotToggleBind = Config.Bind("Keybinds", "ToggleAimbot", new KeyboardShortcut(KeyCode.F5),
            "Enable/disable aimbot");
        AimbotSnapToggleBind = Config.Bind("Keybinds", "ToggleAimbotSnap", new KeyboardShortcut(KeyCode.F6),
            "Switch between snap and smooth aiming");
        Wallbang = Config.Bind("General", "Wallbang", WallbangLevel.AllWalls,
            "How many walls a target may be behind: NoWalls, OneWall, TwoWalls, AllWalls.");
        WallbangCycleBind = Config.Bind("Keybinds", "CycleWallbang", new KeyboardShortcut(KeyCode.F7),
            "Cycle the wallbang level");
    }

    private void CreateStyles()
    {
        _textStyle = new GUIStyle { fontSize = 12, fontStyle = FontStyle.Bold };
        _textStyle.normal.textColor = Color.white;
    }
}