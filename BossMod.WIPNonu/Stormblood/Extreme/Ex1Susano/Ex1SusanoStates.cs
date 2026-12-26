namespace BossMod.Stormblood.Extreme.Ex1Susano;

class Ex1SusanoStates : StateMachineBuilder
{
    public Ex1SusanoStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<RasenKaikyo>()
            .ActivateOnEnter<Ukehi>()
            .ActivateOnEnter<Brightstorm>()
            .ActivateOnEnter<ThePartingClouds>()
            .ActivateOnEnter<Stormsplitter>()
            .ActivateOnEnter<Churn>()
            .ActivateOnEnter<YataNoKagami>()
            .ActivateOnEnter<Seasplitter>()
            .ActivateOnEnter<TheSealedGate>()
            .ActivateOnEnter<BladesShadow>()
            .ActivateOnEnter<AmeNoMurakumo>()
            .ActivateOnEnter<AmeNoMurakumoWipe>()
            .ActivateOnEnter<AmeNoMurakumoRect>()
            .ActivateOnEnter<SheerForce>()
            .ActivateOnEnter<DarkLevin>()
            .ActivateOnEnter<Sinkhole>()
            .ActivateOnEnter<Levinbolt>();
    }
}
