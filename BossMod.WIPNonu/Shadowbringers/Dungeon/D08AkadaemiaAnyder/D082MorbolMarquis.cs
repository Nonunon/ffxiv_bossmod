namespace BossMod.Shadowbringers.Dungeon.D08AkadaemiaAnyder.D082MorbolMarquis;

public enum OID : uint
{
    MorbolMarquis = 0x249E, // R5.5
    Voidzone = 0x1EA1A1, // R2.0
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // MorbolMarquis->player, no cast, single-target

    SapShowerVisual = 15892, // MorbolMarquis->self, no cast, single-target, spread
    SapShower = 15893, // Helper->player, 5.0s cast, range 8 circle

    Lash = 15894, // MorbolMarquis->players, no cast, single-target, double hit tankbuster, after every putrid breath and every sap shower

    ArborStorm = 15895, // MorbolMarquis->self, 3.0s cast, range 50 circle, raidwide

    ExtensibleTendrilsFirst = 15888, // MorbolMarquis->self, 5.0s cast, range 25 width 6 cross, 5 hits, sort of a rotation, except sometimes the boss seems to hit the same spot multiple times (random?)
    ExtensibleTendrilsRest = 15889, // MorbolMarquis->self, no cast, range 25 width 6 cross

    PutridBreath = 15890, // MorbolMarquis->self, no cast, range 25 90-degree cone, after 5 hits of Extensible Tendrils
    Blossom = 15891 // MorbolMarquis->self, 4.0s cast, single-target
}

class ArborStorm(BossModule module) : Components.RaidwideCast(module, AID.ArborStorm);

// TODO: Leash (BMR SingleTargetEventDelay) not ported

// TODO: LeashSapShower (BMR Leash) not ported
// TODO: LeashPutridBreath (BMR Leash) not ported

class SapShower(BossModule module) : Components.SpreadFromCastTargets(module, AID.SapShower, 8f);

class ExtensibleTendrilsPutridBreath(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCross cross = new(25f, 3f);
    private static readonly AOEShapeCone cone = new(25f, 45f.Degrees());
    private AOEInstance[] _aoe = [];
    private DateTime activation;
    private int remainingCasts;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_aoe.Length != 0)
        {
            return _aoe;
        }
        var aoes = new List<AOEInstance>(2);
        if (remainingCasts > 0)
        {
            var delay1 = activation.AddSeconds((5f - remainingCasts) * 6.1f);
            if ((delay1 - WorldState.CurrentTime).TotalSeconds <= 2.5f)
            {
                aoes.Add(new(cross, Module.PrimaryActor.Position, Module.PrimaryActor.Rotation + 45f.Degrees(), delay1));
            }
        }
        var delay2 = activation.AddSeconds(27.1f);
        if (activation != default && (delay2 - WorldState.CurrentTime).TotalSeconds <= 4.9f)
        {
            aoes.Add(new(cone, Module.PrimaryActor.Position, Module.PrimaryActor.Rotation, delay2));
        }
        return aoes;
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ExtensibleTendrilsFirst)
        {
            remainingCasts = 5;
            activation = Module.CastFinishAt(spell);
            _aoe = [new(cross, spell.LocXZ, spell.Rotation, activation)];
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.ExtensibleTendrilsFirst:
            case (uint)AID.ExtensibleTendrilsRest:
                _aoe = [];
                --remainingCasts;
                break;

            case (uint)AID.PutridBreath:
                activation = default;
                break;
        }
    }
}

// TODO: BlossomArenaChanges (BMR BossComponent) not ported

class D082MorbolMarquisStates : StateMachineBuilder
{
    public D082MorbolMarquisStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ArborStorm>()
            .ActivateOnEnter<SapShower>()
            .ActivateOnEnter<ExtensibleTendrilsPutridBreath>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.MorbolMarquis, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 661, NameID = 8272, Incomplete = true)]
public class D082MorbolMarquis(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
