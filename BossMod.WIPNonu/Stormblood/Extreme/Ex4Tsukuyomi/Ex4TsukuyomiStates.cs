namespace BossMod.Stormblood.Extreme.Ex4Tsukuyomi;

class Ex4TsukuyomiStates : StateMachineBuilder
{
    public Ex4TsukuyomiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Reprimand>()
            .ActivateOnEnter<Nightbloom>()
            .ActivateOnEnter<NightbloomHelper>()
            .ActivateOnEnter<Perilune>()
            .ActivateOnEnter<Antitwilight>()
            .ActivateOnEnter<DanceOfTheDead>()
            .ActivateOnEnter<Specters>()
            .ActivateOnEnter<TetheredSpecters>()
            .ActivateOnEnter<Dispersivity>()
            .ActivateOnEnter<LeadOfTheUnderworld>()
            .ActivateOnEnter<SteelOfTheUnderworld>()
            .ActivateOnEnter<TormentUntoDeath>()
            .ActivateOnEnter<TsukiNoMaiogi>()
            .ActivateOnEnter<LunarHalo>()
            .ActivateOnEnter<Moonfall>()
            .ActivateOnEnter<MoonfallBait>()
            .ActivateOnEnter<MoonFloor>()
            .ActivateOnEnter<BrightDarkBlade>()
            .ActivateOnEnter<WaxingWaningGrudge>()
            .ActivateOnEnter<Lunacy>()
            .ActivateOnEnter<Hagetsu>();
    }
}
