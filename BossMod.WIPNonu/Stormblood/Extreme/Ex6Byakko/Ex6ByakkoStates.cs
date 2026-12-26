namespace BossMod.Stormblood.Extreme.Ex6Byakko;

// no timeline on purpose: unsynced groups skip whole phases, and a timeline that's out of step switches mechanics off
class Ex6ByakkoStates : StateMachineBuilder
{
    public Ex6ByakkoStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<StormPulse>()
            .ActivateOnEnter<StormPulseEnrage>()
            .ActivateOnEnter<RoarOfThunder>()
            .ActivateOnEnter<HeavenlyStrike>()
            .ActivateOnEnter<FireAndLightningBoss>()
            .ActivateOnEnter<FireAndLightningAdd>()
            .ActivateOnEnter<SteelClaw>()
            .ActivateOnEnter<Hakutei>()
            .ActivateOnEnter<WhiteHerald>()
            .ActivateOnEnter<DistantClap>()
            .ActivateOnEnter<SweepTheLegBoss>()
            .ActivateOnEnter<AratamaPuddleBait>()
            .ActivateOnEnter<AratamaPuddleVoidzone>()
            .ActivateOnEnter<HundredfoldHavoc>()
            .ActivateOnEnter<VoiceOfThunder>()
            .ActivateOnEnter<Intermission>()
            .ActivateOnEnter<IntermissionOrbAratama>()
            .ActivateOnEnter<IntermissionSweepTheLeg>()
            .ActivateOnEnter<ImperialGuard>()
            .ActivateOnEnter<FellSwoop>()
            .ActivateOnEnter<HighestStakes>()
            .ActivateOnEnter<UnrelentingAnguish>()
            .ActivateOnEnter<OminousWind>()
            .ActivateOnEnter<GaleForce>()
            .ActivateOnEnter<VacuumClaw>();
    }
}
