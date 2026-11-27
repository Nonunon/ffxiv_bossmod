namespace BossMod.Stormblood.Dungeon.D02ShisuiOfTheVioletTides.D022RubyPrincess;

public enum OID : uint
{
    Boss = 0x1B0E, // R1.6
    Helper = 0x18D6
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target

    Tornadogenesis = 8063, // Boss->self, no cast, range 8+R 120-degree cone
    Old = 8062, // Helper->self, no cast, range 4 circle, chest when polymorphing player
    Seduce = 8058, // Boss->self, 7.0s cast, range 50 circle
    CoriolisKick = 8059, // Boss->self, 5.0s cast, range 13 circle
    AbyssalVolcano = 8060, // Boss->self, 3.0s cast, range 7 circle
    GeothermalFlatulenceFirst = 9431, // Helper->location, 3.8s cast, range 4 circle
    GeothermalFlatulenceRest = 8061 // Helper->location, no cast, range 4 circle
}

public enum SID : uint
{
    Old = 1259, // none->player, extra=0x3D
    Seduced = 991 // Boss->player, extra=0xF

}

public enum IconID : uint
{
    ChasingAOE = 1 // player
}

// TODO: SeduceOld (BMR GenericAOEs) not ported

class SeduceCoriolisKick(BossModule module) : Components.GenericAOEs(module)
{
    private readonly AOEShapeCircle circle = new(13f);
    public AOEInstance[] AOE = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => AOE;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        var id = spell.Action.ID;
        if (id == (uint)AID.Seduce)
        {
            AOE = [new(circle, new WPos(-0.046f, -208.362f), default, Module.CastFinishAt(spell, 8f))];
        }
        else if (id == (uint)AID.CoriolisKick)
        {
            AOE = [new(circle, spell.LocXZ, default, Module.CastFinishAt(spell))];
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.CoriolisKick)
        {
            AOE = [];
        }
    }
}

class AbyssalVolcano(BossModule module) : Components.StandardAOEs(module, AID.AbyssalVolcano, 7f);

// TODO: GeothermalFlatulence (BMR StandardChasingAOEs) not ported

// TODO: Tornadogenesis (BMR Cleave) not ported

class D022RubyPrincessStates : StateMachineBuilder
{
    public D022RubyPrincessStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SeduceCoriolisKick>()
            .ActivateOnEnter<AbyssalVolcano>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 235, NameID = 6241, Incomplete = true)]
public class D022RubyPrincess(ModuleInit init) : BossModule(init, new(-0.046f, -208.362f), new ArenaBoundsCircle(20)); // TODO: first shape of BMR's BuildArena; its cut-outs and unions not ported
