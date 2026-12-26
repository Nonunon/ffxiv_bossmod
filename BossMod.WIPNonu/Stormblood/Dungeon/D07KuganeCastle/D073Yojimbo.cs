namespace BossMod.Stormblood.Dungeon.D07KuganeCastle.D073Yojimbo;

public enum OID : uint
{
    Boss = 0x1A78, // R1.800, x1
    Daigoro = 0x1A79, // R2.500, x2
    Kageyama = 0x1A8F, // R0.600, x3
    DragonsHead = 0x1A90, // R1.500, x4
    Inoshikacho = 0x1A91, // R0.600, x12
    GoldPile = 0x1EA306, // R0.500, EventObj type
    Payday = 0x1EA307, // R0.500, EventObj type
    Helper = 0x18D6 // R0.500, x29
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Wakizashi = 7841, // Boss->player, no cast, single-target
    IaiGiri = 7842, // Boss->self, 3.0s cast, range 6+R circle
    MettaGiri = 7843, // Boss->self, 3.0s cast, range 80 circle
    ZanmatoVisual = 8306, // Boss->location, no cast, single-target
    Zanmato = 7844, // Helper->self, no cast, range 80 circle
    InoshikachoVisual = 7845, // Boss->self, 3.0s cast, single-target
    Fragility = 7850, // Inoshikacho->self, 3.0s cast, range 8 circle
    DragonsLair = 7846, // Boss->self, 3.0s cast, single-target
    Dragonfire = 7851, // DragonsHead->self, 3.0s cast, range 40+R width 4 rect
    ZeniMasshiguraFirst = 7847, // Daigoro->location, 3.0s cast, width 4 rect charge
    ZeniMasshiguraRest = 7848, // Daigoro->location, no cast, width 4 rect charge
    ZeniMasshiguraTelegraph = 7849, // Helper->location, 3.5s cast, width 4 rect charge
    Gratuity = 7854 // Kageyama->self, no cast, single-target
}

class IaiGiri(BossModule module) : Components.StandardAOEs(module, AID.IaiGiri, 7.8f);
class MettaGiri(BossModule module) : Components.RaidwideCast(module, AID.MettaGiri);
class Dragonfire(BossModule module) : Components.StandardAOEs(module, AID.Dragonfire, new AOEShapeRect(41.5f, 2));

class Zanmato(BossModule module) : Components.RaidwideInstant(module, AID.Zanmato, 1.7f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if ((AID)spell.Action.ID == AID.ZanmatoVisual)
            Activation = WorldState.FutureTime(Delay);
    }
}

// Daigoro is ~0.4s ahead of the helpers that show the later charges
class ZeniMasshigura(BossModule module) : Components.ChargeAOEs(module, AID.ZeniMasshiguraFirst, 2);
class ZeniMasshiguraTelegraph(BossModule module) : Components.ChargeAOEs(module, AID.ZeniMasshiguraTelegraph, 2)
{
    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => base.ActiveAOEs(slot, actor).Select(a => a with { Activation = a.Activation.AddSeconds(-0.4f) });
}

// four around the middle, then eight around the edge 4s later, each 9s after it lands
class Fragility(BossModule module) : Components.GenericAOEs(module, AID.Fragility)
{
    private readonly List<(Actor Source, DateTime Activation)> _butterflies = [];
    private static readonly AOEShapeCircle _shape = new(8);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_butterflies.Count == 0)
            yield break;
        var cutoff = _butterflies[0].Activation.AddSeconds(1);
        foreach (var b in _butterflies)
            yield return new(_shape, b.Source.Position, default, b.Activation, b.Activation < cutoff ? ArenaColor.Danger : ArenaColor.AOE, b.Activation < cutoff);
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Inoshikacho)
            _butterflies.Add((actor, WorldState.FutureTime(9)));
    }

    public override void OnActorDestroyed(Actor actor) => _butterflies.RemoveAll(b => b.Source == actor);

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _butterflies.RemoveAll(b => b.Source == caster);
        }
    }
}

// every pile Daigoro gets to first makes the next Zanmato stronger
class GoldPiles(BossModule module) : BossComponent(module)
{
    private IEnumerable<Actor> Piles => Module.Enemies(OID.GoldPile).Where(p => p.IsTargetable);

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Piles.Any())
            hints.Add("Pick up the gold before Daigoro does!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        hints.InteractWithTarget ??= Piles.Closest(actor.Position);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc) => Arena.Actors(Piles, ArenaColor.Object, true);
}

class DragonsHead(BossModule module) : Components.Adds(module, (uint)OID.DragonsHead, 1);

class D073YojimboStates : StateMachineBuilder
{
    public D073YojimboStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<IaiGiri>()
            .ActivateOnEnter<MettaGiri>()
            .ActivateOnEnter<Dragonfire>()
            .ActivateOnEnter<Zanmato>()
            .ActivateOnEnter<ZeniMasshigura>()
            .ActivateOnEnter<ZeniMasshiguraTelegraph>()
            .ActivateOnEnter<Fragility>()
            .ActivateOnEnter<GoldPiles>()
            .ActivateOnEnter<DragonsHead>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 262, NameID = 6089, Incomplete = true)]
public class D073Yojimbo(ModuleInit init) : BossModule(init, new(280, 359.3f), new ArenaBoundsCircle(19.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Daigoro), ArenaColor.Object, true);
    }
}
