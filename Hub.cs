using CheatIncremental;
using UnityEngine;

namespace PureSkillDemoAimbot;

/// <summary>Helpers for the out-of-match hub screen.</summary>
static class Hub
{
    static HubUI _hub;
    static float _nextCheck;

    /// <summary>
    /// True while the HubUI is present and active. The scene lookup runs at most
    /// twice a second, because OnGUI calls this several times per frame.
    /// </summary>
    public static bool IsOpen
    {
        get
        {
            if (_hub == null && Time.unscaledTime >= _nextCheck)
            {
                _nextCheck = Time.unscaledTime + 0.5f;
                _hub = Object.FindFirstObjectByType<HubUI>();
            }
            return _hub != null && _hub.isActiveAndEnabled;
        }
    }

    /// <summary>True when a save slot is loaded (not on the main menu) and there are case types.</summary>
    public static bool CanGiveCases
    {
        get
        {
            var session = GameSession.Instance;
            return session != null && session.Data != null && session.Balance.cases.Length > 0;
        }
    }

    /// <summary>
    /// Adds <paramref name="count"/> of the case currently selected on the Cases tab
    /// (or the first case type if none is selected yet). Same as the game's own
    /// match-drop path: push the id into caseStock, then NotifyChanged so the hub refreshes.
    /// </summary>
    public static void GiveCases(int count)
    {
        if (!CanGiveCases) return;

        var session = GameSession.Instance;
        CaseDefinition box = (_hub != null ? _hub.SelectedCase : null) ?? session.Balance.cases[0];

        for (int i = 0; i < count; i++)
            session.Data.caseStock.Add(box.id);

        session.NotifyChanged();
        Plugin.Log($"gave {count}x case '{box.id}' (stock now {CaseOpener.Stock(session, box)})");
    }
}