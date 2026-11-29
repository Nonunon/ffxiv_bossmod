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
// so drawn at 15y. The standards are also targetable: killing one dropped the buffs at once, so it's worth hitting while the
// boss is in its reach.
class SacredStandards(BossModule module) : BossComponent(module)
{
    private const float Radius = 15;

    private bool BossInside(Actor s) => !s.IsDead && s.Position.InCircle(Module.PrimaryActor.Position, Radius);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Tank && Module.Enemies(OID.SacredStandard).Any(BossInside))
            hints.Add("Pull the boss out of the Sacred Standard (15y), or kill it");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var e in hints.PotentialTargets.Where(e => e.Actor.OID == (uint)OID.SacredStandard))
            e.Priority = BossInside(e.Actor) ? 1 : AIHints.Enemy.PriorityPointless;
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        foreach (var s in Module.Enemies(OID.SacredStandard).Where(s => !s.IsDead))
            Arena.AddCircle(s.Position, Radius, ArenaColor.Object);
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

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 30, NameID = 3095, Incomplete = true)]
public class D303ManxomeMolaaJaJa(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room, closed at the north alcove; the south edge is a straight cut across the strip there (refine)
    private static readonly WPos ArenaCenter = new(73, -435.3f);
    private static readonly ArenaBoundsCustom ArenaShape = new(43, new([new RelPolygonWithHoles([new(-15.83f, 27.93f), new(-18.86f, 25.44f), new(-21.33f, 22.99f), new(-20.51f, 21.91f), new(-20.66f, 20.92f), new(-22.71f, 21.42f), new(-24.13f, 19.63f), new(-26.31f, 16.36f), new(-28.16f, 12.9f), new(-29.64f, 9.3f), new(-28.25f, 8.51f), new(-28.25f, 7.61f), new(-28.84f, 7.31f), new(-30.24f, 7.51f), new(-31.34f, 2.96f), new(-31.75f, -1.72f), new(-30.93f, -6.95f), new(-28.43f, -6.95f), new(-28.28f, -7.93f), new(-30.09f, -8.96f), new(-29.41f, -11.34f), new(-28.75f, -11.55f), new(-28.75f, -12.28f), new(-29.28f, -13f), new(-30.58f, -13.33f), new(-30.28f, -14.83f), new(-30.47f, -15.12f), new(-29.68f, -17.62f), new(-28.99f, -18.77f), new(-28.07f, -18.54f), new(-27.78f, -19.45f), new(-26.11f, -18.45f), new(-24.92f, -18.45f), new(-24.72f, -19.66f), new(-23.35f, -21.37f), new(-21.59f, -20.2f), new(-20.68f, -20.2f), new(-20.51f, -21.31f), new(-21.67f, -23.06f), new(-17.78f, -26.12f), new(-13.19f, -28.66f), new(-9.26f, -29.79f), new(-8.21f, -27.95f), new(-7.4f, -27.95f), new(7.4f, -27.95f), new(8.21f, -27.95f), new(9.26f, -29.79f), new(13.19f, -28.66f), new(17.78f, -26.12f), new(21.67f, -23.06f), new(20.51f, -21.31f), new(20.68f, -20.2f), new(21.59f, -20.2f), new(23.35f, -21.37f), new(24.72f, -19.66f), new(24.92f, -18.45f), new(26.12f, -18.45f), new(28.52f, -19.96f), new(28.94f, -18.67f), new(30.85f, -15.69f), new(30.28f, -14.83f), new(30.58f, -13.33f), new(29.28f, -13f), new(28.75f, -12.28f), new(28.75f, -11.55f), new(29.41f, -11.34f), new(30.08f, -9.01f), new(28f, -7.45f), new(28f, -7.2f), new(28.63f, -6.72f), new(30.92f, -7.01f), new(31.75f, -1.72f), new(30.95f, 7.61f), new(28.63f, 7.32f), new(28.05f, 7.76f), new(28.19f, 8.48f), new(30.09f, 9.56f), new(29.41f, 11.94f), new(28.75f, 12.15f), new(28.75f, 12.79f), new(30.55f, 14.08f), new(30.28f, 15.43f), new(30.84f, 16.29f), new(28.99f, 19.37f), new(28.07f, 19.14f), new(27.75f, 20.12f), new(26.33f, 19.05f), new(24.81f, 19.05f), new(23.52f, 21.63f), new(20.66f, 20.92f), new(20.51f, 21.91f), new(22.75f, 24.59f), new(24.77f, 25.1f), new(28.37f, 29.21f), new(29.07f, 29.79f)])]));
}
