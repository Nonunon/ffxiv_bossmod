namespace BossMod.Shadowbringers.Trial.T07DiamondWeapon;

public enum OID : uint
{
    Boss = 0x32DC, // R18.000, x1
    Helper = 0x233C, // R0.500, x32, Helper type
    ArticulatedBit = 0x32DD, // R1.200, x8
    ArticulatedBit1 = 0x32DE, // R1.200, x8
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Ability22393 = 22393, // Helper->player, no cast, single-target
    AdamantPurge = 24474, // Boss->self, 4.0s cast, single-target
    AdamantPurge1 = 24475, // Boss->self, 4.0s cast, single-target
    AdamantPurge2 = 24476, // Boss->self, 4.0s cast, single-target
    AdamantPurge3 = 24477, // Boss->self, 4.0s cast, single-target
    ClawSwipe = 24478, // Boss->self, no cast, single-target
    ClawSwipe1 = 24479, // Boss->self, no cast, single-target
    HomingLaser = 24480, // Boss->self, no cast, single-target
    DiamondRain = 24487, // Boss->self, 5.0s cast, single-target
    PhotonBurst = 24488, // Boss->self, 5.0s cast, single-target
    ArticulatedBits = 24489, // Boss->self, 4.0s cast, single-target
    Ability24490 = 24490, // ArticulatedBit/ArticulatedBit1->location, no cast, single-target
    DiamondShrapnel = 24492, // Boss->self, 4.0s cast, single-target
    CodeChiXiStigma = 24493, // Boss->self, 4.0s cast, single-target
    Ability24494 = 24494, // Boss->self, no cast, single-target
    AuriArts = 24495, // Boss->location, 7.0s cast, single-target
    Ability24496 = 24496, // Boss->location, no cast, single-target
    Ability24497 = 24497, // Boss->location, no cast, single-target
    AuriArts1 = 24498, // Boss->location, 2.0s cast, single-target
    Ability24499 = 24499, // Boss->self, no cast, single-target
    Ability24500 = 24500, // Boss->location, no cast, single-target
    Ability24502 = 24502, // Boss->location, no cast, single-target
    Ability24504 = 24504, // Helper->location, 1.5s cast, width 10 rect charge
    AuriCyclone = 24505, // Boss->self, 4.9s cast, single-target
    Ability24506 = 24506, // Boss->location, no cast, single-target
    Ability24507 = 24507, // Boss->location, no cast, single-target
    Ability24510 = 24510, // Boss->self, no cast, single-target
    Ability24511 = 24511, // Boss->self, no cast, single-target
    DiamondFlash = 24532, // Boss->self, no cast, range 40 width 6 rect
    AetherialBullet = 24533, // ArticulatedBit/ArticulatedBit1->self, 5.0s cast, range 40 width 5 rect
    VerticalCleave = 24534, // Boss->location, 4.0s cast, single-target
    Outrage = 24535, // Boss->self, 5.0s cast, range 45 circle
    AuriDoomstead = 24536, // Boss->players, 5.0s cast, range 5 circle
    ClawSwipe2 = 24537, // Helper->self, 0.8s cast, range 22 width 42 rect
    ClawSwipe3 = 24538, // Helper->self, 0.8s cast, range 22 width 42 rect
    HomingLaser1 = 24539, // Helper->player, 5.0s cast, range 5 circle
    Burst = 24540, // Helper->self, no cast, range 3 circle
    AutoAttack1 = 24542, // Helper->self, no cast, range 40 width 4 rect
    DiamondRain1 = 24543, // Helper->self, no cast, range 82 width 22 rect
    PhotonBurst1 = 24544, // Helper->players, 6.0s cast, range 60 circle
    DiamondShrapnel1 = 24545, // Helper->self, 5.0s cast, range 8 circle
    DiamondShrapnel2 = 24546, // Helper->self, no cast, range 8 circle
    AuriArts2 = 24547, // Helper->location, 0.5s cast, width 10 rect charge
    AuriArts3 = 24548, // Helper->self, 0.5s cast, range 50 width 10 rect
    VerticalCleave1 = 24549, // Helper->self, 5.7s cast, range 45 circle
    AuriCyclone1 = 24550, // Helper->self, 5.9s cast, range 5 circle
    AuriCyclone2 = 24551, // Helper->self, 7.4s cast, range 5 circle
    AirshipsBane = 24552, // Helper->self, 4.5s cast, range 42 width 22 rect
    Ability24555 = 24555, // Helper->self, no cast, single-target
    Ability24556 = 24556, // Boss->self, no cast, single-target
    AuriArts4 = 24568, // Boss->location, 7.0s cast, single-target
    Ability24569 = 24569, // Boss->location, no cast, single-target
    Ability24570 = 24570, // Boss->location, no cast, single-target
    Ability24573 = 24573, // ArticulatedBit/ArticulatedBit1->location, no cast, single-target
    AirshipsBane1 = 24574, // Boss->location, 3.5s cast, single-target
    Ability24661 = 24661, // Boss->location, no cast, single-target
    Ability24880 = 24880, // Boss->location, no cast, single-target
    AdamantSphere = 24900, // Boss->self, 4.0s cast, single-target
    AuriArts5 = 24913, // Boss->self, 4.9s cast, single-target
    AuriArts6 = 24914, // Helper->self, 6.9s cast, range 16 circle
    AuriArts7 = 24922, // Helper->location, 0.5s cast, width 10 rect charge
    Ability24992 = 24992, // Helper->self, 1.5s cast, range 50 width 10 rect
}

public enum IconID : uint
{
    Icon87 = 87, // player
    Icon96 = 96, // player
    Icon197 = 197, // player
    Icon243 = 243, // player
}

public enum TetherID : uint
{
    Tether154 = 154, // Helper->Helper
    Tether155 = 155, // Helper->Helper
    Tether156 = 156, // Helper->Helper
    Tether157 = 157, // Boss->Helper
    Tether158 = 158, // Boss->Helper
}

class Ability24504(BossModule module) : Components.ChargeAOEs(module, AID.Ability24504, 5);
class AetherialBullet(BossModule module) : Components.StandardAOEs(module, AID.AetherialBullet, new AOEShapeRect(40, 2.5f));
class Outrage(BossModule module) : Components.RaidwideCast(module, AID.Outrage);
class ClawSwipe2(BossModule module) : Components.StandardAOEs(module, AID.ClawSwipe2, new AOEShapeRect(22, 21));
class ClawSwipe3(BossModule module) : Components.StandardAOEs(module, AID.ClawSwipe3, new AOEShapeRect(22, 21));
class DiamondShrapnel1(BossModule module) : Components.StandardAOEs(module, AID.DiamondShrapnel1, 8);
class AuriArts2(BossModule module) : Components.ChargeAOEs(module, AID.AuriArts2, 5);
class AuriArts3(BossModule module) : Components.StandardAOEs(module, AID.AuriArts3, new AOEShapeRect(50, 5));
class VerticalCleave1(BossModule module) : Components.RaidwideCast(module, AID.VerticalCleave1);
class AuriCyclone1(BossModule module) : Components.StandardAOEs(module, AID.AuriCyclone1, 5);
class AuriCyclone2(BossModule module) : Components.StandardAOEs(module, AID.AuriCyclone2, 5);
class AirshipsBane(BossModule module) : Components.StandardAOEs(module, AID.AirshipsBane, new AOEShapeRect(42, 11));
class AuriArts6(BossModule module) : Components.StandardAOEs(module, AID.AuriArts6, 16);
class AuriArts7(BossModule module) : Components.ChargeAOEs(module, AID.AuriArts7, 5);
class Ability24992(BossModule module) : Components.StandardAOEs(module, AID.Ability24992, new AOEShapeRect(50, 5));

class HomingLaser1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon96, AID.HomingLaser1, 5, 5);
// TODO: Icon87 -> PhotonBurst1 (cast type 2, range 60): 12/12 marks, 6.0s later, 8 hit, 2 marked at once
// TODO: Icon197 -> AutoAttack1 (cast type 12, range 40): 2/6 marks, 0.1s later, 1 hit, 2 marked at once
// TODO: Icon243 -> AuriDoomstead (cast type 2, range 5): 4/4 marks, 4.9s later, 1.5 hit, 1 marked at once

class T07DiamondWeaponStates : StateMachineBuilder
{
    public T07DiamondWeaponStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HomingLaser1Spread>()
            .ActivateOnEnter<Ability24504>()
            .ActivateOnEnter<AetherialBullet>()
            .ActivateOnEnter<Outrage>()
            .ActivateOnEnter<ClawSwipe2>()
            .ActivateOnEnter<ClawSwipe3>()
            .ActivateOnEnter<DiamondShrapnel1>()
            .ActivateOnEnter<AuriArts2>()
            .ActivateOnEnter<AuriArts3>()
            .ActivateOnEnter<VerticalCleave1>()
            .ActivateOnEnter<AuriCyclone1>()
            .ActivateOnEnter<AuriCyclone2>()
            .ActivateOnEnter<AirshipsBane>()
            .ActivateOnEnter<AuriArts6>()
            .ActivateOnEnter<AuriArts7>()
            .ActivateOnEnter<Ability24992>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 781, NameID = 9953, Incomplete = true)]
public class T07DiamondWeapon(ModuleInit init) : BossModule(init, new(88.2f, 101.6f), new ArenaBoundsCircle(38)); // TODO: arena from where players stood, not traced
