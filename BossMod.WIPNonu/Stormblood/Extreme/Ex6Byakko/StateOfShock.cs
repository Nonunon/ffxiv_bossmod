namespace BossMod.Stormblood.Extreme.Ex6Byakko;

// two throws in a row, whoever caught the first one stays out of the second
class HighestStakes(BossModule module) : Components.GenericTowers(module, AID.HighestStakesAOE)
{
    private BitMask _forbidden;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.StateOfShock)
            _forbidden.Reset();
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.HighestStakes)
        {
            Towers.Add(new(actor.Position, 6, 3, 3, _forbidden, WorldState.FutureTime(6.1f)));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            Towers.Clear();
            foreach (var t in spell.Targets)
                _forbidden.Set(Raid.FindSlot(t.ID));
        }
    }
}
