namespace BossMod.RealmReborn.Dungeon.D19HaukkeManorHard.D191ManorJester;

public enum OID : uint
{
    Boss = 0x96C, // R0.750, x1
    ManorButler = 0x96D, // R0.900, x6, two lie dead at the start, more walk in through the two doors
    DanseMacabre = 0x8EE, // R0.500, x2, casts Danse Macabre
    IcePatch = 0x1E8FBD, // R0.500, EventObj type, left by Icefall
}

public enum AID : uint
{
    AutoAttack = 870, // ManorButler->player, no cast, single-target
    HellSlash = 341, // ManorButler->player, no cast, single-target
    Blizzard = 967, // Boss->player, 1.0s cast, single-target
    VoidBlizzardIII = 1696, // Boss->player, 3.0s cast, single-target
    VoidBlizzard = 1697, // Boss->player, 2.5s cast, single-target, Slow
    Icefall = 1698, // Boss->location, no cast, range 5 circle, leaves an ice patch
    DanseMacabre = 1612, // DanseMacabre->self, 11.0s cast, range 8+R circle, raises the dead Butlers in it
}

public enum SID : uint
{
    Slow = 9, // Void Blizzard
    Frostbite = 285, // standing in an ice patch
}

class VoidBlizzardIII(BossModule module) : Components.SingleTargetCast(module, AID.VoidBlizzardIII);
class SlowCleanse(BossModule module) : Cleanse(module, (uint)SID.Slow, "Slow");
// Icefall has no cast; the patch it leaves gives Frostbite while stood in
class IcePatch(BossModule module) : Components.Voidzone(module, 5, (uint)OID.IcePatch);
// raised both dead Butlers in the 2026-11-29 run (the Butlers it hit got back up 5s later); it hits no players
class DanseMacabre(BossModule module) : Components.CastHint(module, AID.DanseMacabre, "Dead Butlers get back up: kill the Jester or be ready to re-kill them", true);
class Butlers(BossModule module) : Components.Adds(module, (uint)OID.ManorButler, 1);

class D191ManorJesterStates : StateMachineBuilder
{
    public D191ManorJesterStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Butlers>()
            .ActivateOnEnter<VoidBlizzardIII>()
            .ActivateOnEnter<SlowCleanse>()
            .ActivateOnEnter<IcePatch>()
            .ActivateOnEnter<DanseMacabre>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 19, NameID = 426, Incomplete = true)]
public class D191ManorJester(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the upstairs hall, closed at the west and east doorways
    private static readonly WPos ArenaCenter = new(-2.4f, 4f);
    private static readonly ArenaBoundsCustom ArenaShape = new(32, new([new RelPolygonWithHoles([new(-23.58f, -7.92f), new(-23.34f, -13.22f), new(-22.61f, -13.94f), new(-22.88f, -19.04f), new(-14.68f, -18.47f), new(-13.9f, -14.56f), new(-12.91f, -14.08f), new(-13.17f, -15.62f), new(-12.14f, -15.88f), new(-12.4f, -18.13f), new(-10.19f, -18.68f), new(-9.66f, -19.75f), new(-4.79f, -19.75f), new(-4.2f, -18.57f), new(-3.7f, -19.14f), new(-2.22f, -18.25f), new(4.06f, -18.5f), new(4.56f, -19.75f), new(10.2f, -19.75f), new(12.16f, -16.07f), new(15.88f, -16.95f), new(17.13f, -18.45f), new(19.34f, -18.94f), new(19.88f, -19.75f), new(23.33f, -19.75f), new(23.67f, -17.39f), new(22.75f, -15.87f), new(22.42f, -15.7f), new(22.68f, -12.4f), new(21.9f, -12.14f), new(21.9f, -11.57f), new(22.55f, -9.38f), new(23.4f, -9.11f), new(23.4f, -7.92f), new(23.4f, -0.08f), new(23.4f, 1.36f), new(22.57f, 1.63f), new(22.18f, 3.39f), new(23.65f, 5.6f), new(23.65f, 9.87f), new(22.9f, 11.37f), new(22.9f, 12.65f), new(22.12f, 13.82f), new(21.26f, 13.61f), new(21.22f, 13.76f), new(22.4f, 14.47f), new(22.4f, 15.91f), new(23.68f, 16.43f), new(23.35f, 19.75f), new(21.01f, 19.75f), new(20.76f, 18.75f), new(19.1f, 18.75f), new(18.35f, 19.51f), new(17.4f, 18.25f), new(12.38f, 18.25f), new(11.13f, 19.75f), new(-11.37f, 19.75f), new(-11.87f, 19f), new(-12.94f, 19f), new(-13.95f, 16.46f), new(-15.97f, 16.21f), new(-16.21f, 15.5f), new(-17.38f, 15.5f), new(-17.64f, 19.07f), new(-19.79f, 18.78f), new(-21.66f, 16.22f), new(-23.35f, 13.45f), new(-23.35f, 12.23f), new(-21.79f, 11.19f), new(-21.41f, 9.27f), new(-22.35f, 8.81f), new(-22.35f, 5.62f), new(-23.6f, 3.12f), new(-23.6f, -0.08f)])]));
}
