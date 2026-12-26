namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

class Ex7SuzakuStates : StateMachineBuilder
{
    public Ex7SuzakuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ScreamsOfTheDamned>()
            .ActivateOnEnter<SouthronStar>()
            .ActivateOnEnter<SouthronStarEnrage>()
            .ActivateOnEnter<Cremate>()
            .ActivateOnEnter<Rout>()
            .ActivateOnEnter<FleetingSummer>()
            .ActivateOnEnter<WellOfFlame>()
            .ActivateOnEnter<ScathingNet>()
            .ActivateOnEnter<PhantomFlurryTankbuster>()
            .ActivateOnEnter<PhantomFlurryAOE>()
            .ActivateOnEnter<AshesToAshes>()
            .ActivateOnEnter<ScarletPlume>()
            .ActivateOnEnter<ScarletTailFeather>()
            .ActivateOnEnter<WingAndAPrayer>()
            .ActivateOnEnter<ScarletLady>()
            .ActivateOnEnter<Rekindle>()
            .ActivateOnEnter<ScarletFever>()
            .ActivateOnEnter<ScarletMelody>()
            .ActivateOnEnter<Hotspot>()
            .ActivateOnEnter<IncandescentInterlude>()
            .ActivateOnEnter<MesmerizingMelody>()
            .ActivateOnEnter<RuthlessRefrain>()
            .ActivateOnEnter<PayThePiper>();
    }
}
