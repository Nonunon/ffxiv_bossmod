using System.Reflection;

namespace BossMod;

// General Action 18 "Set Down" (Put down the object you are carrying): the single hotbar button while carrying a Waymaker Bomb
// or a Crystallized Rock in Copperbell Mines (Hard), and likely other old carry mechanics. The core doesn't register it, and the
// action queue discards unregistered actions, so it's added here once.
// TODO: drop this shim once the store BossMod registers it (branch SetMeDown, ActionDefinitions.IDGeneralSetDown); until then
// it skips itself when the core already knows the action.
public static class SetDown
{
    public static readonly ActionID ID = new(ActionType.General, 18);
    private static bool _registered;

    public static void Push(AIHints hints, Actor player)
    {
        if (!_registered)
        {
            _registered = true;
            try
            {
                if (ActionDefinitions.Instance[ID] == null && typeof(ActionDefinitions).GetField("_definitions", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(ActionDefinitions.Instance) is Dictionary<ActionID, ActionDefinition> defs)
                    defs.TryAdd(ID, new ActionDefinition(ID) { InstantAnimLock = 0.6f });
            }
            catch (Exception ex)
            {
                Service.Log($"[SetDown] could not register General 18: {ex.Message}");
            }
        }
        hints.ActionsToExecute.Push(ID, player, ActionQueue.Priority.High);
    }
}
