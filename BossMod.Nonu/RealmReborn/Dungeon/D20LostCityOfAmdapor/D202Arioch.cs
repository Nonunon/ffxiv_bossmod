namespace BossMod.RealmReborn.Dungeon.D20LostCityOfAmdapor.D202Arioch;

public enum OID : uint
{
    Boss = 0xA8D, // R4.000, x1 (respawned as he flies about)
    RanchWamoura = 0xA8E, // R1.000, spawn during fight, passive
    PollenSmall = 0x1E8FC9, // R0.500, EventObj type, Plague Swipe's pollen puddle, first stage
    PollenMedium = 0x1E8FCA, // R0.500, EventObj type, second stage, 2s later
    PollenLarge = 0x1E8FCB, // R0.500, EventObj type, third stage, 4s later, stays ~26s
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 872, // RanchWamoura->player, no cast, single-target
    ScaleFlakes = 1896, // RanchWamoura->self, no cast, range 10+R cone, on death: Scale Flakes on whoever it hits
    PoisonDust = 1898, // RanchWamoura->self, 2.2s cast, range 10+R 120-degree cone
    Swoop = 1899, // Boss->self, no cast, range 6+R circle, when he comes down onto someone with Scale Flakes while hovering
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
// instant frontal at his target: 90 degrees (Nonu's 2026-11-29 GNB run hit the Black Mage at 44 degrees, missed them at 46-47)
class Stormwind(BossModule module) : Components.Cleave(module, AID.Stormwind, new AOEShapeCone(16, 45.Degrees()));

// Arioch is only targetable while someone has Scale Flakes, and he goes for whoever has the most stacks, so the tank wants them.
// A Ranch Wamoura sprays its flakes in a cone off its front when it dies (hits within 48 degrees of its facing, up to 7y, in
// the 2026-11-28 run, missed at 74 and 141 degrees in the 11-29 run; drawn as Poison Dust's 120 degrees). Every live wamoura's cone is drawn; below 25% HP the tank stands in it,
// everyone else stays out. When the tank's stacks run low another wamoura should die in front of them: in the 2026-11-28
// run they ran out at +45s and he flew up (Climb) and regenerated until a wamoura was killed.
class ScaleFlakes(BossModule module) : Components.GenericAOEs(module, AID.ScaleFlakes)
{
    private static readonly AOEShapeCone _shape = new(11, 60.Degrees());

    private IEnumerable<Actor> Live => Module.Enemies(OID.RanchWamoura).Where(w => !w.IsDead && w.IsTargetable);
    private static bool IsDying(Actor w) => w.HPMP.MaxHP > 0 && w.HPMP.CurHP < w.HPMP.MaxHP / 4;
    private IEnumerable<Actor> Dying => Live.Where(IsDying);

    // who should catch the flakes: the tank, or with no tank whoever the wamoura is hitting (anyone, solo)
    private bool Taker(Actor actor, Actor w)
    {
        if (actor.Role == Role.Tank)
            return true;
        var party = Raid.WithoutSlot().ToList();
        return !party.Any(p => p.Role == Role.Tank) && (w.TargetID == actor.InstanceID || party.Count == 1);
    }

    private bool NeedsFlakes(Actor actor) => actor.FindStatus(SID.ScaleFlakes) is not { } st || (st.ExpireAt - WorldState.CurrentTime).TotalSeconds < 12;

    // flakes are wanted while the taker has none or under 12s left, or while he's up in the air
    private bool Wanted(Actor actor) => NeedsFlakes(actor) || !Module.PrimaryActor.IsTargetable || Module.PrimaryActor.FindStatus(SID.Hover) != null;

    // The wamouras don't turn, so every live one's cone is outlined all the time, before the pull too (Nonu, 2026-11-29). It fills
    // green for the taker only while flakes are wanted or the wamoura is dying, and counts as danger for the others once it's below
    // 25% HP.
    public static void DrawOutlines(BossModule module)
    {
        foreach (var w in module.Enemies(OID.RanchWamoura).Where(w => !w.IsDead && w.IsTargetable))
            module.Arena.AddCone(w.Position, _shape.Radius, w.Rotation, _shape.HalfAngle, ArenaColor.Object);
    }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var w in Live)
        {
            if (Taker(actor, w))
            {
                if (IsDying(w) || Wanted(actor))
                    yield return new(_shape, w.Position, w.Rotation, default, ArenaColor.SafeFromAOE, Risky: false);
            }
            else if (IsDying(w))
            {
                yield return new(_shape, w.Position, w.Rotation);
            }
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc) => DrawOutlines(Module);

    // the taker is pulled into the cone 3.5y ahead of the wamoura: the flakes hit at 2.1-3.4y and 1-12 degrees off its facing, and
    // missed at 74 and 141 degrees (Nonu's 2026-11-29 GNB run). Strongly once it's dying, weakly ahead of time while their flakes
    // are wanted; the others keep out of dying ones.
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var dying = Dying.ToList();
        foreach (var w in Live)
        {
            var spot = w.Position + 3.5f * w.Rotation.ToDirection();
            if (Taker(actor, w))
            {
                if (IsDying(w))
                    hints.GoalZones.Add(AIHints.GoalProximity(spot, 3.5f, 10));
                else if (dying.Count == 0 && Wanted(actor))
                    hints.GoalZones.Add(AIHints.GoalProximity(spot, 3.5f, 2));
            }
            else if (IsDying(w))
            {
                hints.AddForbiddenZone(_shape, w.Position, w.Rotation);
            }
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Tank)
        {
            if (Dying.Any())
                hints.Add("Stand in front of the dying wamoura for Scale Flakes", !Dying.Any(w => _shape.Check(actor.Position, w.Position, w.Rotation)));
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

// Plague Swipe leaves a pollen puddle under Arioch, grown in three EventObjs 2s apart at his spot (2026-11-29 GNB run). Pollen
// (19, a DoT) came and went at 9.7-10.2y from its centre once the third was up (Nonu walked its edge), and went at 6.6y with only
// the first two; the first stage's size is a guess. The third lasted ~26s, until he died.
class PlaguePollen(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<Actor> _puddles = [];

    private static float Radius(Actor a) => (OID)a.OID switch
    {
        OID.PollenSmall => 4,
        OID.PollenMedium => 7,
        _ => 10
    };

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_puddles.MaxBy(Radius) is { } p)
            yield return new(new AOEShapeCircle(Radius(p)), p.Position);
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID is OID.PollenSmall or OID.PollenMedium or OID.PollenLarge)
            _puddles.Add(actor);
    }

    public override void OnActorDestroyed(Actor actor) => _puddles.Remove(actor);
}

// While he hovers, the first Scale Flakes brings him down on the flaked player 0.4-2.8s later (usually 1-2.6s, 13 swoops over
// 6 logs), hitting everyone within 10y; bystanders were hit in 4 of them. So the flakes make a spread on whoever caught them.
class Swoop(BossModule module) : Components.UniformStackSpread(module, 0, 10, alwaysShowSpreads: true)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.ScaleFlakes:
                if (!Module.PrimaryActor.IsTargetable || Module.PrimaryActor.FindStatus(SID.Hover) != null)
                    foreach (var t in spell.Targets)
                        if (Raid.FindSlot(t.ID) >= 0 && WorldState.Actors.Find(t.ID) is { } target && !Spreads.Any(s => s.Target == target))
                            AddSpread(target, WorldState.FutureTime(1.5f));
                break;
            case AID.Swoop:
                Spreads.Clear();
                break;
        }
    }

    public override void Update()
    {
        Spreads.RemoveAll(s => WorldState.CurrentTime > s.Activation.AddSeconds(3));
        base.Update();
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
            .ActivateOnEnter<Swoop>()
            .ActivateOnEnter<PoisonDust>()
            .ActivateOnEnter<EerieSoundwave>()
            .ActivateOnEnter<PlagueSwipe>()
            .ActivateOnEnter<PlaguePollen>()
            .ActivateOnEnter<CorrosiveGale>()
            .ActivateOnEnter<Stormwind>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 22, NameID = 2560)]
public class D202Arioch(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room with its west and east corridors closed
    // Nonu's Workbench outline (2026-11-30) with the west doorway flattened like the east one (Nonu's ask), so the AI isn't
    // drawn into either; the ranch wamouras spawn near the four diagonals, outside any circle that fits
    private static readonly WPos ArenaCenter = new(-20f, 70f);
    private static readonly ArenaBoundsCustom ArenaShape = new(21, new([new RelPolygonWithHoles([new(7.44f, -17.97f), new(13.35f, -14.12f), new(17.71f, -7.97f), new(18.36f, -5.56f), new(18.36f, 5.55f), new(17.71f, 7.97f), new(13.35f, 14.12f), new(7.44f, 17.97f), new(-0.25f, 19.51f), new(-7.45f, 17.97f), new(-12.57f, 14.64f), new(-14.64f, 12.57f), new(-17.71f, 7.96f), new(-18.36f, 5.55f), new(-18.36f, -5.56f), new(-17.71f, -7.97f), new(-13.35f, -14.11f), new(-9.42f, -16.74f), new(-6.49f, -16.98f), new(-5.27f, -18.45f), new(-0.25f, -19.51f)])]));

    // he starts untargetable and hovering: the fight starts when the first wamoura is attacked
    protected override bool CheckPull() => base.CheckPull() || Enemies(OID.RanchWamoura).Any(w => w.InCombat);

    // the first wamoura spawns before he first lands, so it and its cone are drawn before the pull too (Nonu)
    protected override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (StateMachine.ActiveState == null)
            ScaleFlakes.DrawOutlines(this);
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.RanchWamoura), ArenaColor.Enemy);
    }
}
