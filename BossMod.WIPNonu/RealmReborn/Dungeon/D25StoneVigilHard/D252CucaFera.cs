namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.D252CucaFera;

public enum OID : uint
{
    Boss = 0xBB8, // R6.250, x1
    Paleoaevis = 0xBB9, // R1.760, x4
    Sordes = 0xBBA, // R1.000, x15
    HouseDurendaireKnight = 0xBBB, // R0.500, x2
    HouseDurendaireKnight1 = 0xBBC, // R0.500, x2
    HouseDurendaireKnight2 = 0xBBD, // R0.500, x2
    HouseDurendaireKnight3 = 0xBBE, // R0.500, x2
    Bertha = 0xC1B, // R0.500, x16
    CucaFera = 0xD25, // R0.500, x20
}

public enum AID : uint
{
    FastBlade = 717, // HouseDurendaireKnight/HouseDurendaireKnight1->Boss, no cast, single-target
    TrueThrust = 722, // HouseDurendaireKnight2/HouseDurendaireKnight3->Boss, no cast, single-target
    AutoAttack = 870, // Paleoaevis/HouseDurendaireKnight/HouseDurendaireKnight1->player/Boss, no cast, single-target
    AutoAttack1 = 871, // HouseDurendaireKnight2/HouseDurendaireKnight3->Boss, no cast, single-target
    AutoAttack2 = 872, // Boss/Sordes->HouseDurendaireKnight/HouseDurendaireKnight1/HouseDurendaireKnight2/HouseDurendaireKnight3, no cast, single-target
    HardStomp = 2299, // Boss->self, 5.0s cast, range 40+R circle
    Diamondback = 2300, // Boss->self, 2.5s cast, single-target
    Whipstream = 2302, // CucaFera->location, no cast, range 8 circle
    Ability2303 = 2303, // Boss->self, no cast, single-target
    CannonballRicochet = 2304, // CucaFera->location, no cast, range 5 circle
    ElectricVelitation = 2305, // Paleoaevis->location, 3.0s cast, range 5 circle
    TailChase = 2306, // Sordes->self, 2.5s cast, range 3+R circle
    IronKiss = 2307, // Bertha->location, no cast, range 5 circle
    SpindlyFinger = 2308, // Bertha->location, no cast, range 5 circle
    CannonballRicochet1 = 2309, // Bertha->Boss, no cast, single-target
    FallingSky = 2336, // Boss->self, no cast, range 50+R circle
}

public enum SID : uint
{
    Stun = 149, // Bertha->Boss, Spindly Finger
    InvincibilityRoll = 325, // Boss, while Whipstream rolls
    Vertigo = 506, // Boss, 6s after a roll
    InvincibilityDiamondback = 529, // Boss, 6s after Diamondback
}

class HardStomp(BossModule module) : Components.RaidwideCast(module, AID.HardStomp);

// Players fight from the four cannons (Bertha): Iron Kiss for damage, Spindly Finger to stun (wiki). Shots fired while she has
// either Invincibility come back as Cannonball Ricochet on that cannon (every ricochet in the 2026-12-03 shared AST log fell in
// one); a Spindly Finger stun cut a Hard Stomp short. The AI doesn't work the cannons, so these are only text hints.
class CannonHints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var boss = Module.PrimaryActor;
        if (boss.CastInfo?.IsSpell(AID.HardStomp) == true)
            hints.Add("Stun Hard Stomp with Spindly Finger!");
        else if (boss.FindStatus(SID.InvincibilityDiamondback) != null || boss.FindStatus(SID.InvincibilityRoll) != null)
            hints.Add("Hold cannon fire: shots are reflected");
        else if (boss.FindStatus(SID.Vertigo) != null)
            hints.Add("Vertigo: fire away");
    }
}
class ElectricVelitation(BossModule module) : Components.StandardAOEs(module, AID.ElectricVelitation, 5);
class TailChase(BossModule module) : Components.StandardAOEs(module, AID.TailChase, 4);

// Spins out from the middle toward one corner cannon and back: an 8y circle about every 1.4s, out to ~16.8y along the
// diagonal, then the boss ends it with 2303. The first steps sit on the middle; the first one off it gives the line.
class Whipstream(BossModule module) : Components.GenericAOEs(module, AID.Whipstream)
{
    private static readonly AOEShapeRect Path = new(25, 8, 8);
    private AOEInstance? _aoe;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => Utils.ZeroOrOne(_aoe);

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Whipstream)
        {
            var dir = spell.TargetXZ - Arena.Center;
            if (_aoe is { } aoe)
                _aoe = aoe with { Activation = WorldState.FutureTime(1.4f) };
            else if (dir.LengthSq() > 0.25f)
                _aoe = new(Path, Arena.Center, Angle.FromDirection(dir), WorldState.FutureTime(1.4f));
        }
        else if ((AID)spell.Action.ID == AID.Ability2303)
        {
            _aoe = null;
        }
    }

    public override void Update()
    {
        if (_aoe is { } aoe && WorldState.CurrentTime > aoe.Activation.AddSeconds(3))
            _aoe = null;
    }
}

class PaleoaevisAdds(BossModule module) : Components.Adds(module, (uint)OID.Paleoaevis);
class SordesAdds(BossModule module) : Components.Adds(module, (uint)OID.Sordes);

class D252CucaFeraStates : StateMachineBuilder
{
    public D252CucaFeraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<PaleoaevisAdds>()
            .ActivateOnEnter<SordesAdds>()
            .ActivateOnEnter<HardStomp>()
            .ActivateOnEnter<ElectricVelitation>()
            .ActivateOnEnter<TailChase>()
            .ActivateOnEnter<Whipstream>()
            .ActivateOnEnter<CannonHints>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2775, Incomplete = true)]
public class D252CucaFera(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(0.4f, -248.1f);
    // vnavmesh floor (inflated 0.5y), cut at the south entrance; centre kept on the roll pivot
    private static readonly ArenaBoundsCustom ArenaShape = new(31, new([new RelPolygonWithHoles([new(17.03f, -21.94f), new(19.4f, -22.42f), new(20.92f, -21.81f), new(21.86f, -20.55f), new(21.61f, -17.36f), new(23.35f, -15.88f), new(23.35f, 16.08f), new(21.6f, 17.58f), new(21.6f, 21.37f), new(19.71f, 22.63f), new(17.04f, 22.14f), new(15.58f, 23.85f), new(-16.63f, 23.85f), new(-18.09f, 22.14f), new(-20.79f, 22.63f), new(-22.67f, 21.07f), new(-22.41f, 17.81f), new(-24.4f, 16.08f), new(-24.4f, -15.88f), new(-22.44f, -17.59f), new(-22.93f, -20.29f), new(-21.37f, -22.17f), new(-18.11f, -21.91f), new(-16.38f, -23.9f), new(15.33f, -23.9f)])]));
}
