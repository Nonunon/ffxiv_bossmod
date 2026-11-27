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

class HardStomp(BossModule module) : Components.RaidwideCast(module, AID.HardStomp);
class ElectricVelitation(BossModule module) : Components.StandardAOEs(module, AID.ElectricVelitation, 5);
class TailChase(BossModule module) : Components.StandardAOEs(module, AID.TailChase, 4);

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
            .ActivateOnEnter<TailChase>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2775, Incomplete = true)]
public class D252CucaFera(ModuleInit init) : BossModule(init, new(0.4f, -248.1f), new ArenaBoundsCircle(24)); // TODO: arena from the cannon spots players held (about 16y out on both axes)
