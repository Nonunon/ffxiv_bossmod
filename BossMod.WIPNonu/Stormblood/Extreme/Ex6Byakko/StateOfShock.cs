namespace BossMod.Stormblood.Extreme.Ex6Byakko;

class StateOfShock(BossModule module) : Components.CastCounter(module, AID.StateOfShockSecond)
{
    public int NumStuns;

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Stun)
            ++NumStuns;
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Stun)
            --NumStuns;
    }
}

// TODO: HighestStakes (BMR GenericTowers) not ported
