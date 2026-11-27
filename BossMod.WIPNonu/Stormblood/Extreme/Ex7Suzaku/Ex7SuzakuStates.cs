namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

class Ex7SuzakuStates : StateMachineBuilder
{
    public Ex7SuzakuStates(BossModule module) : base(module)
    {
        DeathPhase(0u, SinglePhase);
    }

    private void SinglePhase(uint id)
    {
        ScreamsOfTheDamned(id, 6.1f);
        PhoenixDown(id + 0x10000u, 8.5f);
        LimitBreakPhase(id + 0x20000u, 6.7f);
        Phase2Start(id + 0x30000u, 6.2f);
        Hotspot1(id + 0x40000u, 12.8f);
        Phase2AfterHotspot1(id + 0x50000u, 9.9f);
        Hotspot2(id + 0x60000u, 13.9f);
        Phase2AfterHotspot2(id + 0x70000u, 9.5f);
        Hotspot3(id + 0x80000u, 16.9f);
        Phase2AfterHotspot3(id + 0x90000u, 16.9f);
        SimpleState(id + 0xA0000u, 23.5f, "Enrage");
    }

    private void ScreamsOfTheDamned(uint id, float delay)
    {
        Cast(id, AID.ScreamsOfTheDamned, delay, 3f, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide)
            .ActivateOnEnter<Rout>();
        Timeout(id + 0x10u, 9.9f, "Spreadmarkers appear");
        ComponentCondition<Rout>(id + 0x20u, 3.1f, static comp => comp.NumCasts != 0, "Rect AOE")
            .DeactivateOnExit<Rout>();
        Timeout(id + 0x30u, 2f, "Spreads resolve")
            .ActivateOnEnter<FleetingSummer>();
        ComponentCondition<FleetingSummer>(id + 0x40u, 8.9f, static comp => comp.NumCasts != 0, "Cone AOE")
            .DeactivateOnExit<FleetingSummer>();
        Cast(id + 0x50u, AID.Cremate, 4.6f, 3f, "Tankbuster")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void PhoenixDown(uint id, float delay)
    {
        Cast(id, AID.PhoenixDown, delay, 3f, "Feathers spawn");
        Condition(id + 0x10u, 1f, () =>
        {
            var feathers = Module.Enemies((uint)OID.ScarletPlume);
            var count = feathers.Count;
            for (var i = 0; i < count; ++i)
            {
                if (feathers[i].IsTargetable)
                {
                    return true;
                }
            }
            return false;
        }, "Feathers targetable");
        Timeout(id + 0x20u, 7.4f, "Spreadmarkers appear");
        Timeout(id + 0x30u, 5.1f, "Spreads resolve");
        Cast(id + 0x40u, AID.Cremate, 7.9f, 10.9f, "Tankbuster")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Timeout(id + 0x50u, 1.1f, "Feathers resolve");
        Cast(id + 0x60u, AID.ScreamsOfTheDamned, 9.4f, 3f, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
        Condition(id + 0x70u, 10.1f, () =>
        {
            var birds = Module.Enemies((uint)OID.ScarletLady);
            var count = birds.Count;
            for (var i = 0; i < count; ++i)
            {
                if (!birds[i].IsDead)
                {
                    return false;
                }
            }
            return true;
        }, "Birds enrage");
        Targetable(id + 0x80u, false, 1.4f);
        Targetable(id + 0x90u, true, 0.7f);
    }

    private void LimitBreakPhase(uint id, float delay)
    {
        Targetable(id, false, delay)
            .SetHint(StateMachine.StateHint.DowntimeStart);
        Timeout(id + 0x10u, 20.4f, "DDR start");
        Timeout(id + 0x20u, 31.2f, "DDR end");
        ActorCast(id + 0x30u, () => Helper(Module), AID.ScarletFever, 4.9f, 7f, true, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
        static Actor? Helper(BossModule module)
        {
            var helpers = module.Enemies((uint)OID.Helper1);
            var count = helpers.Count;
            for (var i = 0; i < count; ++i)
            {
                var h = helpers[i];
                if (h.CastInfo?.IsSpell(AID.ScarletFever) ?? false)
                    return h;
            }
            return null;
        }
        Timeout(id + 0x40u, 0.7f, "Donut arena"); // TODO: BMR waited for its ArenaChange donut here
        Targetable(id + 0x50u, true, 4f)
            .SetHint(StateMachine.StateHint.DowntimeEnd);
    }

    private void Phase2Start(uint id, float delay)
    {
        SouthronStar(id, delay);
        Timeout(id + 0x10u, 11.1f, "Pull")
            .SetHint(StateMachine.StateHint.Knockback)
            .ActivateOnEnter<RekindleP2>();
        RekindleWellOfFlameScathingNet(id + 0x20u, 3.1f);
        PhantomFlurry(id + 0x70u, 1f);
    }

    private void Hotspot1(uint id, float delay)
    {
        Timeout(id, delay, "Panels");
        float[] delays = [11.7f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 10.7f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f];
        for (var i = 0u; i < 16u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + casts * 0x10u, delays[i], $"Hotspot {casts}");
        }
    }

    private void Hotspot2(uint id, float delay)
    {
        Timeout(id, delay, "Panels");
        MesmerizingMelodyRuthlessRefrain(id + 0x10u, 1.6f);
        float[] delays = [6.1f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 5.4f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f, 1.25f];
        for (var i = 0u; i < 8u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + 0x10u + casts * 0x10u, delays[i], $"Hotspot {casts}");
        }
        Cast(id + 0xA0u, AID.SouthronStar, 1.4f, 4f, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
        for (var i = 8u; i < 16u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + 0xA0u + (casts - 8u) * 0x10u, delays[i], $"Hotspot {casts}");
        }
    }

    private void Hotspot3(uint id, float delay)
    {
        Timeout(id, delay, "Panels")
            .ActivateOnEnter<RekindleP2>();
        ComponentCondition<RekindleP2>(id + 0x10u, 2.9f, static comp => comp.Spreads.Count != 0, "Spreadmarkers appear")
            .ActivateOnEnter<WellOfFlame>();
        ComponentCondition<WellOfFlame>(id + 0x20u, 4.1f, static comp => comp.NumCasts != 0, "Frontal AOE")
            .DeactivateOnExit<WellOfFlame>();
        ComponentCondition<RekindleP2>(id + 0x30u, 1f, static comp => comp.Spreads.Count == 0, "Spreads resolve")
            .DeactivateOnExit<RekindleP2>();
        float[] delays = [6.1f, 1.25f, 1.25f, 1.25f, 0.45f, 1.25f, 1.25f, 0.25f, 5.3f, 1.25f, 1.25f, 1.25f, 0.65f, 1.25f, 1.25f, 1.25f];
        for (var i = 0u; i < 4u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + 0x30u + casts * 0x10u, delays[i], $"Hotspot {casts}");
        }
        Timeout(id + 0x80u, 5f, "Forced march tethers");
        Timeout(id + 0x90u, 10.3f, "Forced march starts");
        for (var i = 4u; i < 8u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + 0x90u + (casts - 4u) * 0x10u, delays[i], $"Hotspot {casts}");
            if (i == 6u)
            {
                Timeout(id + 0xC1u, 1f, "Forced march ends");
            }
        }
        MesmerizingMelodyRuthlessRefrain(id + 0xE0u, 5.8f);
        for (var i = 8u; i < 12u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + 0xE0u + (casts - 8u) * 0x10u, delays[i], $"Hotspot {casts}");
        }
        PhantomFlurry(id + 0x130u, 3.2f);
        for (var i = 12u; i < 16u; ++i)
        {
            var casts = i + 1u;
            Timeout(id + 0x160u + (casts - 12u) * 0x10u, delays[i], $"Hotspot {casts}");
        }
    }

    private void Phase2AfterHotspot1(uint id, float delay)
    {
        MesmerizingMelodyRuthlessRefrain(id, delay);
        Cast(id + 0x10u, AID.CloseQuarterCrescendo, 7.2f, 4f);
        Timeout(id + 0x20u, 2.5f, "Forced march tethers");
        Timeout(id + 0x30u, 10.3f, "Forced march starts");
        Timeout(id + 0x40u, 4f, "Forced march ends")
            .ActivateOnEnter<RekindleP2>();
        RekindleWellOfFlameScathingNet(id + 0x50u, 0.5f);
        PhantomFlurry(id + 0xA0u, 4f, 1.6f);
    }

    private void Phase2AfterHotspot2(uint id, float delay)
    {
        PhantomFlurry(id, delay);
        SouthronStar(id + 0x40u, 5.1f)
            .ActivateOnEnter<RekindleP2>();
        Timeout(id + 0x50u, 14.3f, "Towers appear");
        ComponentCondition<RekindleP2>(id + 0x60u, 4.8f, static comp => comp.Spreads.Count != 0, "Spreadmarkers appear");
        Timeout(id + 0x70u, 2.5f, "Knockback")
            .SetHint(StateMachine.StateHint.Knockback);
        Timeout(id + 0x80u, 2.3f, "Towers resolve");
        ComponentCondition<RekindleP2>(id + 0x90u, 0.25f, static comp => comp.Spreads.Count == 0, "Spreads resolve")
            .ActivateOnEnter<WellOfFlame>()
            .DeactivateOnExit<RekindleP2>();
        ComponentCondition<WellOfFlame>(id + 0xA0u, 4.8f, static comp => comp.NumCasts != 0, "Frontal AOE")
            .DeactivateOnExit<WellOfFlame>();
    }

    private void Phase2AfterHotspot3(uint id, float delay)
    {
        SouthronStar(id, delay);
        MesmerizingMelodyRuthlessRefrain(id + 0x10u, 9.1f)
            .ActivateOnEnter<RekindleP2>();
        RekindleWellOfFlameScathingNet(id + 0x20u, 8.2f);
        PhantomFlurry(id + 0x70u, 1f);
        SouthronStar(id + 0xB0u, 5.1f);
        MesmerizingMelodyRuthlessRefrain(id + 0xC0, 9.1f);
        SouthronStar(id + 0xD0u, 9.2f);
        PhantomFlurry(id + 0xE0u, 2.6f);
    }

    private State PhantomFlurry(uint id, float delay, float delay2 = 1.6f)
    {
        Cast(id, AID.PhantomFlurryVisual, delay, 4f)
            .ActivateOnEnter<PhantomFlurryAOE>()
            .ActivateOnEnter<PhantomFlurryTB>();
        ComponentCondition<PhantomFlurryTB>(id + 0x10u, 0.1f, static comp => comp.NumCasts == 1, "Tank swap")
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<PhantomFlurryAOE>(id + 0x20u, 6.1f, static comp => comp.NumCasts != 0, "Frontal AOE")
            .DeactivateOnExit<PhantomFlurryAOE>();
        return ComponentCondition<PhantomFlurryTB>(id + 0x30u, delay2, static comp => comp.NumCasts == 2)
            .DeactivateOnExit<PhantomFlurryTB>();
    }

    private State MesmerizingMelodyRuthlessRefrain(uint id, float delay)
    {
        return CastMulti(id, [AID.MesmerizingMelody, AID.RuthlessRefrain], delay, 4f, "Knockback OR Pull")
            .SetHint(StateMachine.StateHint.Knockback);
    }

    private State SouthronStar(uint id, float delay)
    {
        return Cast(id, AID.SouthronStar, delay, 4f, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private State RekindleWellOfFlameScathingNet(uint id, float delay)
    {
        ComponentCondition<RekindleP2>(id, delay, static comp => comp.Spreads.Count != 0, "Spreadmarkers appear")
            .ActivateOnEnter<WellOfFlame>();
        ComponentCondition<WellOfFlame>(id + 0x10u, 4.2f, static comp => comp.NumCasts != 0, "Frontal AOE")
            .DeactivateOnExit<WellOfFlame>();
        ComponentCondition<RekindleP2>(id + 0x20u, 0.9f, static comp => comp.Spreads.Count == 0, "Spreads resolve")
            .DeactivateOnExit<RekindleP2>()
            .ActivateOnEnter<ScathingNet>();
        ComponentCondition<ScathingNet>(id + 0x30u, 1.2f, static comp => comp.Stacks.Count != 0, "Stackmarker appears");
        return ComponentCondition<ScathingNet>(id + 0x40u, 5.1f, static comp => comp.Stacks.Count == 0, "Stack resolves")
            .DeactivateOnExit<ScathingNet>();
    }
}
