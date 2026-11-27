namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.VaultYan;

public enum OID : uint
{
    VaultYan = 0x4902, // R1.0
    SilverSack = 0x1EBE48, // R0.5
    GoldSack = 0x1EBE47 // R0.5
}

public enum AID : uint
{
    Rush = 44269 // VaultYan->location, 4.0s cast, width 8 rect charge
}

class Rush(BossModule module) : Components.ChargeAOEs(module, AID.Rush, 4f);

// TODO: CollectSacks (BMR GenericTowers) not ported

class VaultYanStates : StateMachineBuilder
{
    public VaultYanStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Rush>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.SilverSack, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14046, Incomplete = true)]
public class VaultYan(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
