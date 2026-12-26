namespace BossMod.Stormblood.Extreme.Ex2Lakshmi;

class Ex2LakshmiStates : StateMachineBuilder
{
    public Ex2LakshmiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Kshatriya>()
            .ActivateOnEnter<InnerDemonsGaze>()
            .ActivateOnEnter<InnerDemonsAOE>()
            .ActivateOnEnter<VrilUse>()
            .ActivateOnEnter<VrilOrbs>()
            .ActivateOnEnter<Dreamers>()
            .ActivateOnEnter<Stotram>()
            .ActivateOnEnter<AlluringEmbrace>()
            .ActivateOnEnter<DivineDoubt>()
            .ActivateOnEnter<ThePullOfLight>()
            .ActivateOnEnter<ThePullOfLightChanchala>()
            .ActivateOnEnter<ThePallOfLight>()
            .ActivateOnEnter<ThePallOfLightChanchala>()
            .ActivateOnEnter<ThePathOfLight>()
            .ActivateOnEnter<WaterIII>()
            .ActivateOnEnter<DivineDenialRaidwide>()
            .ActivateOnEnter<DivineDenial>()
            .ActivateOnEnter<DivineDesire>()
            .ActivateOnEnter<DesirePuddle>()
            .ActivateOnEnter<SmallPuddle>()
            .ActivateOnEnter<MediumPuddle>()
            .ActivateOnEnter<LargePuddle>()
            .ActivateOnEnter<BlissfulSpearLong>()
            .ActivateOnEnter<BlissfulSpearShort>()
            .ActivateOnEnter<BlissfulSpearDonut>()
            .ActivateOnEnter<BlissfulBaits>();
    }
}
