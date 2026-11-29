namespace BossMod.RealmReborn.Dungeon.D20LostCityOfAmdapor.D202Arioch;

public enum OID : uint
{
    Boss = 0xA8D, // R4.000, x1 (respawned as he flies about)
    RanchWamoura = 0xA8E, // R1.000, spawn during fight, passive
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 872, // RanchWamoura->player, no cast, single-target
    ScaleFlakes = 1896, // RanchWamoura->self, no cast, range 10+R cone, on death: Scale Flakes on whoever it hits
    PoisonDust = 1898, // RanchWamoura->self, 2.2s cast, range 10+R 120-degree cone
    Swoop = 1899, // Boss->self, no cast, range 6+R circle, when he comes down onto someone with Scale Flakes
    Stormwind = 1900, // Boss->players, no cast, range 12+R cone, at his target
    Climb = 1901, // Boss->self, no cast, single-target, flies off (Hover, Regen) once nobody has Scale Flakes
    EerieSoundwave = 1902, // Boss->self, 3.2s cast, range 50+R circle
    PlagueSwipe = 1903, // Boss->self, 2.7s cast, range 12+R 90-degree cone
    CorrosiveGale = 1904, // Boss->self, 2.2s cast, range 40+R width 5 rect
}

public enum SID : uint
{
    ScaleFlakes = 429, // RanchWamoura->player, stacks, 45s; Arioch goes after the player with the most
    Hover = 412,
}

public enum IconID : uint
{
    ScaleFlakes = 1, // player, on whoever the dying wamoura's flakes hit
}

class PoisonDust(BossModule module) : Components.StandardAOEs(module, AID.PoisonDust, new AOEShapeCone(11, 60.Degrees()));
class EerieSoundwave(BossModule module) : Components.RaidwideCast(module, AID.EerieSoundwave);
class PlagueSwipe(BossModule module) : Components.StandardAOEs(module, AID.PlagueSwipe, new AOEShapeCone(16, 45.Degrees()));
class CorrosiveGale(BossModule module) : Components.StandardAOEs(module, AID.CorrosiveGale, new AOEShapeRect(44, 2.5f));
// instant frontal at his target (hits within 4 degrees of it in the 2026-11-28 run, 8.8-12y out); the width is a guess
class Stormwind(BossModule module) : Components.Cleave(module, AID.Stormwind, new AOEShapeCone(16, 45.Degrees()));

// Arioch is only targetable while someone has Scale Flakes, and he goes for whoever has the most stacks, so the tank wants them.
// A Ranch Wamoura sprays its flakes in a cone off its front when it dies (hits within 48 degrees of its facing, up to 7y, in
// the 2026-11-28 run; drawn as Poison Dust's 120 degrees). The cone is drawn on wamouras below 25% HP: the tank stands in it,
// everyone else stays out. When the tank's stacks run low another wamoura should die in front of them: in the 2026-11-28
// run they ran out at +45s and he flew up (Climb) and regenerated until a wamoura was killed.
class ScaleFlakes(BossModule module) : Components.GenericAOEs(module, AID.ScaleFlakes)
{
    private static readonly AOEShapeCone _shape = new(11, 60.Degrees());

    private IEnumerable<Actor> Dying => Module.Enemies(OID.RanchWamoura).Where(w => !w.IsDead && w.IsTargetable && w.HPMP.MaxHP > 0 && w.HPMP.CurHP < w.HPMP.MaxHP / 4);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        var tank = actor.Role == Role.Tank;
        foreach (var w in Dying)
            yield return new(_shape, w.Position, w.Rotation, default, tank ? ArenaColor.SafeFromAOE : 0, Risky: !tank);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Tank)
        {
            if (Dying.Any())
                hints.Add("Stand in front of the dying wamoura for Scale Flakes", !ActiveAOEs(slot, actor).Any(a => a.Check(actor.Position)));
        }
        else
        {
            base.AddHints(slot, actor, hints);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        var best = Raid.WithoutSlot().Where(p => p.Role == Role.Tank).Select(p => p.FindStatus(SID.ScaleFlakes)).Where(s => s != null).Select(s => s!.Value).MaxBy(s => s.ExpireAt);
        var left = best.ExpireAt == default ? 0 : (best.ExpireAt - WorldState.CurrentTime).TotalSeconds;
        if (left < 12)
            hints.Add(left <= 0 ? "Tank needs Scale Flakes: kill a Ranch Wamoura in front of them" : $"Tank's Scale Flakes end in {left:f0}s: kill a wamoura in front of them");
    }
}

class RanchWamoura(BossModule module) : Components.Adds(module, (uint)OID.RanchWamoura, 1);

class D202AriochStates : StateMachineBuilder
{
    public D202AriochStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<RanchWamoura>()
            .ActivateOnEnter<ScaleFlakes>()
            .ActivateOnEnter<PoisonDust>()
            .ActivateOnEnter<EerieSoundwave>()
            .ActivateOnEnter<PlagueSwipe>()
            .ActivateOnEnter<CorrosiveGale>()
            .ActivateOnEnter<Stormwind>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 22, NameID = 2560, Incomplete = true)]
public class D202Arioch(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room with its west and east corridors closed
    private static readonly WPos ArenaCenter = new(-17.9f, 64.1f);
    private static readonly ArenaBoundsCustom ArenaShape = new(27, new([new RelPolygonWithHoles([new(5.34f, -12.07f), new(11.25f, -8.22f), new(15.61f, -2.07f), new(16.26f, 0.34f), new(16.26f, 11.45f), new(15.61f, 13.87f), new(11.25f, 20.02f), new(5.34f, 23.87f), new(-2.35f, 25.41f), new(-9.55f, 23.87f), new(-14.67f, 20.54f), new(-16.74f, 18.47f), new(-19.81f, 13.86f), new(-20.46f, 11.45f), new(-20.46f, 0.34f), new(-19.81f, -2.07f), new(-15.45f, -8.21f), new(-11.52f, -10.84f), new(-8.59f, -11.08f), new(-7.37f, -12.55f), new(-2.35f, -13.61f)])]));

    // he starts untargetable and hovering: the fight starts when the first wamoura is attacked
    protected override bool CheckPull() => base.CheckPull() || Enemies(OID.RanchWamoura).Any(w => w.InCombat);
}
