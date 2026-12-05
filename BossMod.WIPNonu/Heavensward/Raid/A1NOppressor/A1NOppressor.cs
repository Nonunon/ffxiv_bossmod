namespace BossMod.Heavensward.Raid.A1NOppressor;

public enum OID : uint
{
    Boss = 0x1162, // R4.500, x1
    Oppressor05 = 0x1163, // R4.500, x1
    Alarum = 0x1164, // R1.950, x1
    TonzeMissile = 0x1165, // R0.500, x16, Helper type
    Actor1E8FB8 = 0x1E8FB8, // R2.000, x4, EventObj type
    Actor1E9836 = 0x1E9836, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 4373, // Boss/Oppressor05->player, no cast, single-target
    RoyalFount = 4374, // Boss->self, no cast, range 17+R ?-degree cone
    GunneryPod = 4375, // Boss->self, no cast, range 80+R circle
    PhotonSpaser = 4376, // Boss/Oppressor05->self, 3.0s cast, range 60+R width 10 rect
    HydrothermalMissile = 4377, // Boss->self, 3.0s cast, single-target
    HydrothermalMissile1 = 4378, // TonzeMissile->player, no cast, single-target
    EmergencyDeployment = 4379, // Boss->self, 3.0s cast, single-target
    ResinBomb = 4380, // Boss/Oppressor05->self, 4.0s cast, single-target
    ResinBomb1 = 4381, // TonzeMissile->location, 3.0s cast, range 5 circle
    DistressSignal = 4382, // Boss->self, no cast, single-target
    SelfDetonate = 4383, // Oppressor05->self, 16.0s cast, range 80+R circle
    TonzeMissile = 4384, // Boss/Oppressor05->self, 3.0s cast, single-target
    ParticleCollision = 4391, // Alarum->self, 3.0s cast, range 3 circle
}

public enum IconID : uint
{
    Icon30 = 30, // player
}

public enum TetherID : uint
{
    Tether6 = 6, // Boss->Oppressor05
    Tether12 = 12, // Alarum->player
}

class PhotonSpaser(BossModule module) : Components.StandardAOEs(module, AID.PhotonSpaser, new AOEShapeRect(64.5f, 5));
class ResinBomb1(BossModule module) : Components.StandardAOEs(module, AID.ResinBomb1, 5);
class SelfDetonate(BossModule module) : Components.RaidwideCast(module, AID.SelfDetonate);
class ParticleCollision(BossModule module) : Components.StandardAOEs(module, AID.ParticleCollision, 3);

// TODO: Icon30 -> HydrothermalMissile1 (cast type 1, range 0): 4/4 marks, 6.1s later, 1 hit, 1 marked at once

class Oppressor05Adds(BossModule module) : Components.Adds(module, (uint)OID.Oppressor05);
class AlarumAdds(BossModule module) : Components.Adds(module, (uint)OID.Alarum);

class A1NOppressorStates : StateMachineBuilder
{
    public A1NOppressorStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Oppressor05Adds>()
            .ActivateOnEnter<AlarumAdds>()
            .ActivateOnEnter<PhotonSpaser>()
            .ActivateOnEnter<ResinBomb1>()
            .ActivateOnEnter<ParticleCollision>()
            .ActivateOnEnter<SelfDetonate>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 112, NameID = 3747, Incomplete = true)]
public class A1NOppressor(ModuleInit init) : BossModule(init, new(-0.9f, -165.9f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
