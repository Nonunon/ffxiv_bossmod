namespace BossMod.Stormblood.Dungeon.D14SaintMociannesArboretumHard.D143Tokkapchi;

public enum OID : uint
{
    Boss = 0x242B, // R3.600, x1
    Helper = 0x233C, // R0.500, x24
    MuddyDorpokkur = 0x242C, // R1.200, x2
    MudSlime = 0x242E, // R1.000, x2
}

public enum AID : uint
{
    AutoAttack = 872, // Boss/MuddyDorpokkur->player, no cast, single-target
    MuddyPuddles = 12576, // MuddyDorpokkur->self, 5.0s cast, range 4 circle
    Mudsling = 12597, // Boss->player, 3.0s cast, single-target
    Quickmire = 12598, // Helper->self, no cast, range 50 ???
    MudPie = 12599, // Boss->self, 3.0s cast, single-target
    Quagmire = 12600, // Boss->self, 5.0s cast, single-target
    RoyalFlush = 12602, // Boss->self, 5.0s cast, range 8 circle
    FromMud = 12605, // Boss->self, no cast, single-target
    Ability12606 = 12606, // Boss->location, no cast, ???
    Quagmire1 = 12828, // Helper->player, no cast, range 6 circle
    Rapture = 13196, // ?->self, 3.0s cast, range 6 circle
    Corrupture = 13197, // MudSlime->self, 3.0s cast, range 60 circle
}

public enum IconID : uint
{
    Icon139 = 139, // player
}

class MuddyPuddles(BossModule module) : Components.StandardAOEs(module, AID.MuddyPuddles, 4);
class Mudsling(BossModule module) : Components.SingleTargetCast(module, AID.Mudsling);
class RoyalFlush(BossModule module) : Components.StandardAOEs(module, AID.RoyalFlush, 8);
class Rapture(BossModule module) : Components.StandardAOEs(module, AID.Rapture, 6);
class Corrupture(BossModule module) : Components.RaidwideCast(module, AID.Corrupture);

class Quagmire1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon139, AID.Quagmire1, 6, 5.2f);

class MuddyDorpokkurAdds(BossModule module) : Components.Adds(module, (uint)OID.MuddyDorpokkur);
class MudSlimeAdds(BossModule module) : Components.Adds(module, (uint)OID.MudSlime);

class D143TokkapchiStates : StateMachineBuilder
{
    public D143TokkapchiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<MuddyDorpokkurAdds>()
            .ActivateOnEnter<MudSlimeAdds>()
            .ActivateOnEnter<Quagmire1Spread>()
            .ActivateOnEnter<MuddyPuddles>()
            .ActivateOnEnter<Mudsling>()
            .ActivateOnEnter<RoyalFlush>()
            .ActivateOnEnter<Rapture>()
            .ActivateOnEnter<Corrupture>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 584, NameID = 7662, Incomplete = true)]
public class D143Tokkapchi(ModuleInit init) : BossModule(init, new(354.6f, -342.0f), new ArenaBoundsCircle(16)); // TODO: arena from where players stood, not traced
