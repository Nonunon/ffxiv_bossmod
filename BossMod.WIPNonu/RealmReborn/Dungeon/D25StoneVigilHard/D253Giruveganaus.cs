namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.D253Giruveganaus;

public enum OID : uint
{
    Boss = 0xBBF, // R3.400, x1
    Actor1B2 = 0x1B2, // R0.500, x2
    Clone = 0xBC0, // R3.400, x1, spawns at 60% with full HP, same attacks
}

public enum AID : uint
{
    RipperClaw = 2310, // Boss->self, 2.2s cast, range 5+R ?-degree cone
    Fireball = 2311, // Boss/Clone->location, 3.2s cast, range 6 circle
    HeatBreath = 2312, // Boss/Clone->self, no cast, range 8+R ~90-degree cone, only once the clone is up
    TailSmash = 2313, // Boss/Clone->self, 3.0s cast, range 12+R ?-degree cone
    WildCharge = 2314, // Boss/Clone->Actor1B2, 3.5s cast, width 8 rect charge
    Bloodboil = 2315, // Boss/Clone->self, 3.0s cast, single-target, Damage Up (61) for ~15s
    BoneShaker = 2316, // Boss->self, no cast, single-target, as the clone appears
}

// TODO: angles not pinned down; ripper claw hit to 12 degrees and missed from 83, tail smash hit 11 degrees off his rear and missed at 41
class RipperClaw(BossModule module) : Components.StandardAOEs(module, AID.RipperClaw, new AOEShapeCone(8.4f, 45.Degrees()));
// Tail Smash's cast rotation already points out his back (180 degrees from his facing in the 12-03 AST96 and 12-05 19:00 logs;
// the hit itself carries his facing), so the cone goes along the cast rotation with no extra flip
class TailSmash(BossModule module) : Components.StandardAOEs(module, AID.TailSmash, new AOEShapeCone(15.4f, 45.Degrees()));
class Fireball(BossModule module) : Components.StandardAOEs(module, AID.Fireball, 6);
class WildCharge(BossModule module) : Components.ChargeAOEs(module, AID.WildCharge, 4);

// Heat Breath has no cast and no tell (8 in 3 logs, all after the clone, 2.5-22s apart, hits to 11.2y and 44 degrees off the
// front): too random to dodge, so only a reminder to stay on the flanks, which also avoids Ripper Claw and Tail Smash (wiki).
class HeatBreath(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Module.Enemies(OID.Clone).Any(c => !c.IsDead))
            hints.Add("Heat Breath has no tell: stay on the dragons' flanks");
    }
}

class D253GiruveganausStates : StateMachineBuilder
{
    public D253GiruveganausStates(BossModule module) : base(module)
    {
        // the clone outlives him (killed second), so the fight runs until both are down
        TrivialPhase()
            .ActivateOnEnter<RipperClaw>()
            .ActivateOnEnter<TailSmash>()
            .ActivateOnEnter<Fireball>()
            .ActivateOnEnter<WildCharge>()
            .ActivateOnEnter<HeatBreath>()
            .Raw.Update = () => Module.PrimaryActor.IsDeadOrDestroyed && Module.Enemies(OID.Clone).All(c => c.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2774, Incomplete = true)]
public class D253Giruveganaus(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(-128f, -55.9f);
    // vnavmesh floor (inflated 0.5y), cut at the east entrance
    private static readonly ArenaBoundsCustom ArenaShape = new(29, new([new RelPolygonWithHoles([new(23.75f, -16.06f), new(23.75f, 16.11f), new(15.96f, 23.9f), new(-15.96f, 23.9f), new(-23.75f, 15.85f), new(-23.75f, 6.64f), new(-23.5f, -1.81f), new(-23.75f, -5.33f), new(-23.75f, -16.06f), new(-17.23f, -22.56f), new(-15.25f, -23.85f), new(15.96f, -23.85f)])]));

    // the clone comes in at full HP; the wiki kills the original first and the clone after
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Boss => 1,
                (uint)OID.Clone => 0,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        if (!PrimaryActor.IsDead)
            Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Clone), ArenaColor.Enemy);
    }
}
