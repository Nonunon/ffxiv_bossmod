namespace BossMod.RealmReborn.Dungeon.D30WanderersPalaceHard.D303ManxomeMolaaJaJa;

public enum OID : uint
{
    Boss = 0xDCE, // R2.160, x1
    Helper = 0xE78, // R0.500, x4, the Rot Gas puffs from players with Rotting Lungs
    SacredStandard = 0xDCF, // R1.400, dropped under the boss by Rot Gas; buffs Mamool Ja near it
    SacredIdol = 0xDD0, // R1.000, dropped once instead of a standard, tethered to the boss
    SilverscalesZenist = 0xDD1, // R1.000, x2, adds
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    RushingSlash = 3226, // Boss->player, no cast, single-target, at the tank
    VorpalWheel = 3227, // Boss->player, no cast, single-target, Rotting Lungs (622)
    RotGas = 3228, // Boss->self, 2.5s cast, range 6+R circle
    TyrannicBlare = 3229, // Boss->self, 3.5s cast, range 40+R 120-degree cone
    SoulDouse = 3230, // Boss->self, 3.0s cast, gaze, Doom
    RotGasLungs = 3440, // Helper->self, no cast, range 6 circle, around each player with Rotting Lungs
    Groundburst = 3233, // SilverscalesZenist->location, no cast, range 3 circle
}

public enum SID : uint
{
    RottingLungs = 622,
    Doom = 210,
    Poison = 559,
    Disease = 623,
}

class RotGas(BossModule module) : Components.StandardAOEs(module, AID.RotGas, 8.16f);
class TyrannicBlare(BossModule module) : Components.StandardAOEs(module, AID.TyrannicBlare, new AOEShapeCone(42.16f, 60.Degrees()));
// not a gaze: it lands on a random player wherever they stand (hit at 4-22y, facing away or not, 7 of 7 in the 2026-11-29 MCH
// run) and gives a 20s Doom (it killed Nonu once)
class SoulDouse(BossModule module) : Components.CastHint(module, AID.SoulDouse, "Doom on a random player next");

// Doom from Soul Douse: healing the target to full clears it (cactbot, wiki). vbm's healer AI only rushes Doom 1769, so the
// doomed player is called out and marked for healers.
class Doom(BossModule module) : BossComponent(module)
{
    private bool Doomed(Actor p) => p.FindStatus(SID.Doom) != null && p.HPMP.CurHP < p.HPMP.MaxHP;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Doomed(actor))
            hints.Add("Doom on you: get healed to full (Second Wind, potion)!");
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        foreach (var p in Raid.WithoutSlot().Where(Doomed))
            hints.Add($"Doom on {p.Name}: heal them to full!");
    }

    public override PlayerPriority CalcPriority(int pcSlot, Actor pc, int playerSlot, Actor player, ref uint customColor)
        => Doomed(player) ? PlayerPriority.Interesting : PlayerPriority.Irrelevant;
}

// Vorpal Wheel gives Rotting Lungs; at each Rot Gas cast, everyone with it puffs a 6y Rot Gas around themselves 1.1s after the
// cast ends (Poison and Disease to anyone in it): all three times in the 2026-11-29 run. They keep away from the party.
class RottingLungs(BossModule module) : Components.GenericStackSpread(module)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.RotGas)
            foreach (var p in Raid.WithoutSlot().Where(p => p.FindStatus(SID.RottingLungs) != null))
                Spreads.Add(new(p, 6, Module.CastFinishAt(spell, 1.1f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.RotGasLungs)
            Spreads.RemoveAll(s => s.Target.Position.InCircle(caster.Position, 1));
    }

    public override void Update()
    {
        Spreads.RemoveAll(s => s.Activation.AddSeconds(1) < WorldState.CurrentTime);
    }
}

// The standards buff Mamool Ja near them (Damage Up 290 and Vulnerability Down 350 on the boss ~3.8s after each landed under
// him): the tank keeps him moving out of them (wiki). Nonu's slow pull (2026-11-29 MCH run): the boss kept the buffs at
// 12.3-13.1y, lost them at 13.0-14.3y, and gained them again standing at 14.7-14.9y (the check seems to run every few seconds),
// so it reaches the boss's centre at ~15y. Nonu's /vbm d circle (2026-11-29) matched the ground marker at 12y, i.e. 12y plus the
// boss's 2.16 hitbox (and a bit), so the marker is drawn at 12y and the boss counts as inside within 15y. Standards last the whole fight (three or four by the end) and are targetable: killing one dropped the buffs
// at once, but that's the party's call, so the AI never picks one itself (pointless priority: still hit by AoEs, still
// targetable by hand). Left equal to the boss, a tank walked out of melee by a new standard Shield Lobbed the nearest standard
// twice (2026-11-30 PLD run, +122 and +144). The tank holding the boss walks out of the newest standard and any the boss stands
// in (to 19y, so he follows to past 15y); all of them would cover most of the room by the end.
class SacredStandards(BossModule module) : BossComponent(module)
{
    private const float DrawRadius = 12;
    private const float Radius = 15;
    private const float TankRadius = Radius + 4;

    private IEnumerable<Actor> Live => Module.Enemies(OID.SacredStandard).Where(s => !s.IsDead);
    private bool BossInside(Actor s) => s.Position.InCircle(Module.PrimaryActor.Position, Radius);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Tank && Live.Any(BossInside))
            hints.Add("Pull the boss out of the Sacred Standard, or kill it");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var e in hints.PotentialTargets.Where(e => e.Actor.OID == (uint)OID.SacredStandard))
            e.Priority = AIHints.Enemy.PriorityPointless;
        if (actor.Role != Role.Tank || Module.PrimaryActor.TargetID != actor.InstanceID)
            return;
        var newest = Live.LastOrDefault();
        foreach (var s in Live.Where(s => s == newest || BossInside(s)))
            hints.AddForbiddenZone(ShapeDistance.Circle(s.Position, TankRadius));
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        foreach (var s in Live)
            Arena.AddCircle(s.Position, DrawRadius, ArenaColor.Object);
    }
}

// kill the idol as soon as it appears (wiki); it tethers the boss and buffs him
class SacredIdol(BossModule module) : Components.Adds(module, (uint)OID.SacredIdol, 3)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add("Kill the Sacred Idol!");
    }
}

class Zenists(BossModule module) : Components.Adds(module, (uint)OID.SilverscalesZenist, 1);

class D303ManxomeMolaaJaJaStates : StateMachineBuilder
{
    public D303ManxomeMolaaJaJaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SacredIdol>()
            .ActivateOnEnter<Zenists>()
            .ActivateOnEnter<SacredStandards>()
            .ActivateOnEnter<RotGas>()
            .ActivateOnEnter<TyrannicBlare>()
            .ActivateOnEnter<SoulDouse>()
            .ActivateOnEnter<Doom>()
            .ActivateOnEnter<RottingLungs>();
    }
}

// The round room's floor (vnavmesh, inflated 0.5y) has small pillar nubs and alcoves around the rim; the largest circle inside it
// all round is 28.2y from (72,-435) (Nonu's ask, 2026-11-29). Players in both runs ran the rim out to 30-31y between the nubs, so
// the circle gives up ~2y of rim in exchange for a shape the AI can't get stuck on.
[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 30, NameID = 3095, Incomplete = true)]
public class D303ManxomeMolaaJaJa(ModuleInit init) : BossModule(init, new(72, -435), new ArenaBoundsCircle(28));
