using System.Text.Json.Serialization;

public class Stargate : Component
{
    // private StargateWorldPanel _worldPanel;
    [Property]
    public string EventHorizonMaterialGroup { get; set; } = "default";

    // [Property]
    public virtual float RingSpeedPerSecond => 40f;

    [Sync]
    public float AutoCloseTime { get; set; } = -1;

    public Dictionary<string, string> SoundDict { get; set; } =
        new()
        {
            { "gate_open", "baseValue" },
            { "gate_close", "baseValue" },
            { "chevron_open", "baseValue" },
            { "chevron_close", "baseValue" },
            { "dial_fail", "baseValue" },
            { "dial_fail_noclose", "baseValue" },
        };

    [Sync]
    public TimeSince TimeSinceDialAction { get; set; } = 0f;

    public float InactiveDialShutdownTime { get; set; } = 20f;

    // public IStargateRamp Ramp { get; set; } = null;

    public Vector3 SpawnOffset { get; private set; } = new(0, 0, 95);

    public List<Chevron> Chevrons =>
        GameObject
            .Children.Where(go => go.Components.Get<Chevron>().IsValid())
            .Select(go => go.Components.Get<Chevron>())
            .ToList();

    [Property, JsonIgnore]
    public EventHorizon EventHorizon { get; private set; } = null;

    [Property]
    public IrisType? IrisType { get; set; }

    // [Button("Add Gate Iris", "")]
    // [ShowIf(nameof(HasIris), false)]
    // public void ButtonAddIris()
    // {
    //     AddIris(this, IrisType ?? IrisType.Standard);
    // }

    // [Button("Remove Gate Iris", "")]
    // [ShowIf(nameof(HasIris), true)]
    // public void ButtonRemoveIris()
    // {
    //     RemoveIris(this);
    // }

    [Property, JsonIgnore]
    public StargateIris Iris =>
        GameObject.Components.Get<StargateIris>(FindMode.EnabledInSelfAndDescendants);

    // [Button("Toggle Iris", "")]
    // [ShowIf(nameof(HasIris), true)]
    // public void ButtonToggleIris()
    // {
    //     Iris.Toggle();
    // }

    [Property, JsonIgnore]
    public GateRamp Ramp => GameObject.Components.Get<GateRamp>(FindMode.InParent);

    [Property, JsonIgnore]
    public Stargate OtherGate { get; set; } = null;

    [Property, ClientEditable, Group("Gate Information")]
    public string GateAddress { get; set; } = "";

    [Property, ClientEditable, Group("Gate Information")]
    public string GateGroup { get; set; } = "";

    public int GateGroupLength { get; set; } = 2;

    [Property, ClientEditable, Group("Gate Information")]
    public string GateName { get; set; } = "";

    [Property, ClientEditable, Group("Gate Information")]
    public bool AutoClose { get; set; } = false;

    [Property, ClientEditable, Group("Gate Information")]
    public bool GatePrivate { get; set; } = false;

    [Property, ClientEditable, Group("Gate Information")]
    public bool GateLocal { get; set; } = false;

    [Property]
    public GlyphType GateGlyphType { get; set; } = GlyphType.MILKYWAY;

    // Show Wormhole or not
    [Property]
    public bool ShowWormholeCinematic { get; set; } = false;

    [Sync]
    public bool Busy { get; set; } = false; // this is pretty much used anytime the gate is busy to do anything (usually during animations/transitions)

    [Sync]
    public bool Inbound { get; set; } = false;

    [Sync]
    public bool ShouldStopDialing { get; set; } = false;

    [Sync]
    public GateState CurGateState { get; set; } = GateState.IDLE;

    [Sync]
    public DialType CurDialType { get; set; } = DialType.FAST;

    [Sync]
    public bool IsManualDialInProgress { get; set; } = false;

    [Property, ClientEditable, Group("Debug")]
    public bool DebugDrawOtherView { get; set; } = false;

    // gate state accessors
    public bool Idle
    {
        get => CurGateState is GateState.IDLE;
    }
    public bool IsActive
    {
        get => CurGateState is GateState.ACTIVE;
    }
    public bool Dialing
    {
        get => CurGateState is GateState.DIALING;
    }
    public bool Opening
    {
        get => CurGateState is GateState.OPENING;
    }
    public bool Open
    {
        get => CurGateState is GateState.OPEN;
    }
    public bool Closing
    {
        get => CurGateState is GateState.CLOSING;
    }

    [Sync]
    public string DialingAddress { get; set; } = "";

    [Sync]
    public int ActiveChevrons { get; set; } = 0;

    [Sync]
    public bool IsLocked { get; set; } = false;

    [Sync]
    public bool IsLockedInvalid { get; set; } = false;

    [Sync]
    public char CurDialingSymbol { get; set; } = ' ';

    [Sync]
    public char CurRingSymbol { get; set; } = ' ';

    [Sync]
    public float CurRingSymbolOffset { get; set; } = 0;

    [Property]
    public bool CanOpenMenu { get; set; } = true;

    protected override void OnStart()
    {
        if (Scene.IsEditor)
            return;

        GameObjectExtensions.SetupNetworking(GameObject, orphaned: NetworkOrphaned.Host);

        if (IrisType.HasValue)
        {
            AddIris(this, IrisType.Value);
        }
    }

    public Dhd GetControllingDHD()
    {
        return Scene.Components.GetAll<Dhd>().FirstOrDefault(dhd => dhd.Gate == this);
    }

    /*
    [ConCmd.Server]
    public static void RequestDial( DialType type, string address, int gate, float initialDelay = 0 )
    {
        if ( FindByIndex( gate ) is Stargate g && g.IsValid() )
        {
            switch ( type )
            {
                case DialType.FAST:
                    g.BeginDialFast( address );
                    break;

                case DialType.SLOW:
                    g.BeginDialSlow( address, initialDelay );
                    break;

                case DialType.INSTANT:
                    g.BeginDialInstant( address );
                    break;
            }
        }
    }

    [ConCmd.Server]
    public static void RequestClose( int gateID )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.Busy || ((g.Open || g.IsActive || g.Dialing) && g.Inbound) )
            {
                return;
            }

            if ( g.Open )
            {
                g.DoStargateClose( true );
            }
            else if ( g.Dialing )
            {
                g.StopDialing();
            }
        }
    }

    [ConCmd.Server]
    public static void ToggleIris( int gateID, int state )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.Iris.IsValid() )
            {
                if ( state == -1 )
                    g.Iris.Toggle();

                if ( state == 0 )
                    g.Iris.Close();

                if ( state == 1 )
                    g.Iris.Open();
            }
        }
    }

    [ConCmd.Server]
    public static void RequestAddressChange( int gateID, string address )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.GateAddress == address || !IsValidAddressOnly( address ) )
                return;

            g.GateAddress = address;

            g.RefreshGateInformation();
        }
    }

    [ConCmd.Server]
    public static void RequestGroupChange( int gateID, string group )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.GateGroup == group || !IsValidGroup( group ) || group.Length != g.GateGroupLength )
                return;

            g.GateGroup = group;

            g.RefreshGateInformation();
        }
    }

    [ConCmd.Server]
    public static void RequestNameChange( int gateID, string name )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.GateName == name )
                return;

            g.GateName = name;

            g.RefreshGateInformation();
        }
    }

    [ConCmd.Server]
    public static void SetAutoClose( int gateID, bool state )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.AutoClose == state )
                return;

            g.AutoClose = state;

            g.RefreshGateInformation();
        }
    }

    [ConCmd.Server]
    public static void SetGatePrivate( int gateID, bool state )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.GatePrivate == state )
                return;

            g.GatePrivate = state;

            g.RefreshGateInformation();
        }
    }

    [ConCmd.Server]
    public static void SetGateLocal( int gateID, bool state )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.GateLocal == state )
                return;

            g.GateLocal = state;

            g.RefreshGateInformation();
        }
    }

    [ConCmd.Server]
    public static void ToggleWormhole( int gateID, bool state )
    {
        if ( FindByIndex( gateID ) is Stargate g && g.IsValid() )
        {
            if ( g.ShowWormholeCinematic == state )
                return;

            g.ShowWormholeCinematic = state;

            g.RefreshGateInformation();
        }
    }
    */

    public static Stargate FindClosestGate(
        Vector3 postition,
        float max_distance = 0,
        Stargate[] exclude = null
    )
    {
        Stargate current = null;
        float distance = float.PositiveInfinity;

        foreach (Stargate gate in Game.ActiveScene.GetAllComponents<Stargate>())
        {
            if (exclude != null && exclude.Contains(gate))
                continue;

            float currDist = gate.WorldPosition.Distance(postition);
            if (distance > currDist)
            {
                if (max_distance > 0 && currDist > max_distance)
                    continue;

                distance = currDist;
                current = gate;
            }
        }

        return current;
    }

    // SOUNDS
    public virtual string GetSound(string key)
    {
        return SoundDict.GetValueOrDefault(key, "");
    }

    // VARIABLE RESET
    public virtual void ResetGateVariablesToIdle()
    {
        ShouldStopDialing = false;
        OtherGate = null;
        Inbound = false;
        Busy = false;
        CurGateState = GateState.IDLE;
        CurDialType = DialType.FAST;
        DialingAddress = "";
        ActiveChevrons = 0;
        IsLocked = false;
        IsLockedInvalid = false;
        AutoCloseTime = -1;
        CurDialingSymbol = ' ';
        IsManualDialInProgress = false;
    }

    // RING ANGLE
    public virtual float GetRingAngle()
    {
        return 0;
    }

    /*
    // USABILITY
    public bool IsUsable( Entity user )
    {
        return true; // we should be always usable
    }

    public bool OnUse( Entity user )
    {
        if ( CanOpenMenu )
        {
            OpenStargateMenu( To.Single( user ) );
        }

        return false; // aka SIMPLE_USE, not continuously
    }
    */

    // EVENT HORIZON

    public void CreateEventHorizon()
    {
        var eh = new GameObject();
        eh.Name = "Event Horizon";
        eh.WorldPosition = WorldPosition;
        eh.WorldRotation = WorldRotation;
        eh.WorldScale = WorldScale;
        eh.SetParent(GameObject);
        eh.Tags.Add(StargateTags.EventHorizon, "trigger");

        EventHorizon = eh.Components.Create<EventHorizon>();
        EventHorizon.EventHorizonMaterialGroup = EventHorizonMaterialGroup;

        EventHorizon.EventHorizonModel = eh.Components.Create<ModelRenderer>();
        EventHorizon.EventHorizonModel.RenderType = ModelRenderer.ShadowRenderType.Off;
        EventHorizon.EventHorizonModel.Model = Model.Load(
            "models/sbox_stargate/event_horizon/event_horizon.vmdl"
        );
        EventHorizon.EventHorizonModel.MaterialOverride = Material.Load(
            "models/sbox_stargate/event_horizon/event_horizon_establish.vmat"
        );

        if (EventHorizon.EventHorizonModel.SceneObject is SceneObject so && so.IsValid())
        {
            so.Flags.IsTranslucent = true;
            so.Flags.IsOpaque = !so.Flags.IsTranslucent;
        }

        EventHorizon.EventHorizonTrigger = eh.Components.Create<EventHorizonTrigger>();
        EventHorizon.EventHorizonTrigger.Model = EventHorizon.EventHorizonModel.Model;
        EventHorizon.EventHorizonTrigger.EventHorizon = EventHorizon;
        EventHorizon.EventHorizonTrigger.IsTrigger = true;
        EventHorizon.EventHorizonTrigger.IsMainTrigger = true;
        EventHorizon.EventHorizonTrigger.Static = true;

        EventHorizon.CreateTriggers();

        GameObjectExtensions.SetupNetworking(eh);
    }

    public void DeleteEventHorizon()
    {
        EventHorizon?.GameObject?.Destroy();
    }

    public async Task EstablishEventHorizon(float delay = 0)
    {
        await Task.DelaySeconds(delay);
        if (!this.IsValid())
            return;

        CreateEventHorizon();
        EventHorizon.Establish();

        await Task.DelaySeconds(3f);
        if (!this.IsValid() || !EventHorizon.IsValid())
            return;

        EventHorizon.IsFullyFormed = true;
    }

    public async Task CollapseEventHorizon(float sec = 0)
    {
        await Task.DelaySeconds(sec);
        if (!this.IsValid() || !EventHorizon.IsValid())
            return;

        EventHorizon.IsFullyFormed = false;
        EventHorizon.Collapse();

        await Task.DelaySeconds(sec + 2f);
        if (!this.IsValid() || !EventHorizon.IsValid())
            return;

        DeleteEventHorizon();
    }

    // IRIS
    public bool HasIris => Iris.IsValid();

    public bool IsIrisClosed => HasIris && Iris.Closed;

    public void ToggleIris()
    {
        Iris?.Toggle();
    }

    // DIALING -- please don't touch any of these, dialing is heavy WIP

    public void MakeBusy(float duration)
    {
        Busy = true;
        AddTask(Time.Now + duration, () => Busy = false, TimedTaskCategory.SET_BUSY);
    }

    public bool CanStargateOpen()
    {
        return (!Busy && !Opening && !Open && !Closing);
    }

    public bool CanStargateClose()
    {
        return (!Busy && Open);
    }

    public bool CanStargateStartDial()
    {
        return (
            Idle
            && !Busy
            && !Dialing
            && !Inbound
            && !Open
            && !Opening
            && !Closing
            && (IsManualDialInProgress ? !IsLocked : true)
        );
    }

    public bool CanStargateStopDial()
    {
        if (!Inbound)
            return (!Busy && Dialing);

        return (!Busy && IsActive);
    }

    public bool CanStargateStartManualDial()
    {
        if (!Dialing)
            return CanStargateStartDial();

        return (!IsManualDialInProgress && !IsLocked);
    }

    public bool ShouldGateStopDialing()
    {
        return ShouldStopDialing;
    }

    public async Task DoStargateOpen()
    {
        if (!CanStargateOpen())
            return;

        OnStargateBeginOpen();

        await EstablishEventHorizon(0.5f);
        if (!this.IsValid())
            return;

        OnStargateOpened();
    }

    public async Task DoStargateClose(bool alsoCloseOther = false)
    {
        if (!CanStargateClose())
            return;

        if (alsoCloseOther && OtherGate.IsValid() && OtherGate.Open)
            OtherGate.DoStargateClose();

        OnStargateBeginClose();

        await CollapseEventHorizon(0.25f);
        if (!this.IsValid())
            return;

        OnStargateClosed();
    }

    public bool IsStargateReadyForInboundFast() // checks if the gate is ready to do a inbound anim for fast dial
    {
        if (!Dialing)
        {
            return (!Busy && !Open && !Inbound);
        }
        else
        {
            return (
                !Busy
                && !Open
                && !Inbound
                && (
                    CurDialType is DialType.SLOW
                    || CurDialType is DialType.DHD
                    || CurDialType is DialType.MANUAL
                )
            );
        }
    }

    public bool IsStargateReadyForInboundFastEnd() // checks if the gate is ready to open when finishing fast dial?
    {
        return (!Busy && !Open && !Dialing && Inbound);
    }

    public bool IsStargateReadyForInboundInstantSlow() // checks if the gate is ready to do inbound for instant or slow dial
    {
        return (!Busy && !Open && !Inbound);
    }

    public bool IsStargateReadyForInboundDHD() // checks if the gate is ready to be locked onto by dhd dial
    {
        if (!Dialing)
        {
            return (!Busy && !Open && !Inbound);
        }
        else
        {
            return (
                !Busy
                && !Open
                && !Inbound
                && (CurDialType == DialType.SLOW || CurDialType is DialType.MANUAL)
            );
        }
    }

    public bool IsStargateReadyForInboundDHDEnd() // checks if the gate is ready to be opened while locked onto by a gate using dhd dial
    {
        if (!Dialing)
        {
            return (!Busy && !Open && Inbound);
        }
        else
        {
            return (
                !Busy
                && !Open
                && Inbound
                && (CurDialType == DialType.SLOW || CurDialType is DialType.MANUAL)
            );
        }
    }

    // begin dial
    public virtual async Task BeginDialFast(string address) { }

    public virtual async Task BeginDialSlow(string address, float initialDelay = 0) { }

    public virtual async Task BeginDialInstant(string address) { } // instant gate open, with kawoosh

    public virtual async Task BeginDialNox(string address) { } // instant gate open without kawoosh - asgard/ancient/nox style

    // begin inbound
    public virtual async Task BeginInboundFast(int numChevs)
    {
        if (Inbound && !Dialing)
            StopDialing(true);
    }

    public virtual async Task BeginInboundSlow(int numChevs) // this can be used with Instant dial, too
    {
        if (Inbound && !Dialing)
            StopDialing(true);
    }

    // DHD DIAL
    public virtual async Task BeginOpenByDHD(string address) { } // when dhd dial button is pressed

    public virtual async Task BeginInboundDHD(int numChevs) { } // when a dhd dialing gate locks onto another gate

    // stop dial
    public async Task StopDialing(bool immediate = false)
    {
        if (!CanStargateStopDial())
            return;

        OnStopDialingBegin();

        if (!immediate)
        {
            await Task.DelaySeconds(1.25f);
            if (!this.IsValid())
                return;
        }

        OnStopDialingFinish();
    }

    public virtual void OnStopDialingBegin()
    {
        Busy = true;
        ShouldStopDialing = true; // can be used in ring/gate logic to to stop ring/gate rotation

        if (Inbound)
        {
            // Event.Run( StargateEvent.InboundAbort, this );
        }
        else
        {
            // Event.Run( StargateEvent.DialAbort, this );
        }

        ClearTasksByCategory(TimedTaskCategory.DIALING);

        if (OtherGate.IsValid())
        {
            OtherGate.ClearTasksByCategory(TimedTaskCategory.DIALING);

            if (OtherGate.Inbound && !OtherGate.ShouldStopDialing)
                OtherGate.StopDialing();
        }
    }

    public virtual void OnStopDialingFinish()
    {
        ResetGateVariablesToIdle();
        // Event.Run( StargateEvent.DialAbortFinished, this );
    }

    // opening
    public virtual void OnStargateBeginOpen()
    {
        CurGateState = GateState.OPENING;
        Busy = true;
        // Event.Run( StargateEvent.GateOpening, this );
    }

    public virtual void OnStargateOpened()
    {
        CurGateState = GateState.OPEN;
        Busy = false;
        // Event.Run( StargateEvent.GateOpen, this );
    }

    // closing
    public virtual void OnStargateBeginClose()
    {
        CurGateState = GateState.CLOSING;
        Busy = true;

        KillAllPlayersInTransit();
        // Event.Run( StargateEvent.GateClosing, this );
    }

    public virtual void OnStargateClosed()
    {
        ResetGateVariablesToIdle();

        if (GetControllingDHD() is Dhd DHD)
        {
            DHD.SetDialGuideState(false);
        }
        // Event.Run( StargateEvent.GateClosed, this );
    }

    // reset
    public virtual async Task DoStargateReset()
    {
        ResetGateVariablesToIdle();
        ClearTasks();

        // Event.Run( StargateEvent.Reset, this );
    }

    public virtual void EstablishWormholeTo(Stargate target)
    {
        target.OtherGate = this;
        OtherGate = target;

        target.Inbound = true;

        target.DoStargateOpen();
        DoStargateOpen();
    }

    // CHEVRON
    
    public virtual Chevron GetChevron(int num)
    {
        return Chevrons.Where(c => c.Number == num).FirstOrDefault();
    }

    public virtual Chevron GetTopChevron()
    {
        return GetChevron(7);
    }

    public bool IsChevronActive(int num)
    {
        var chev = GetChevron(num);

        if (!chev.IsValid())
            return false;

        return chev.On;
    }

    public virtual void SetChevronsGlowState(bool state, float delay = 0)
    {
        foreach (Chevron chev in Chevrons)
        {
            if (state)
                chev.TurnOn(delay);
            else
                chev.TurnOff(delay);
        }
    }

    public Chevron GetChevronBasedOnAddressLength(int num, int len = 7)
    {
        if (len == 8)
        {
            if (num == 7)
                return GetChevron(8);
            else if (num == 8)
                return GetChevron(7);
        }
        else if (len == 9)
        {
            if (num == 7)
                return GetChevron(8);
            else if (num == 8)
                return GetChevron(9);
            else if (num == 9)
                return GetChevron(7);
        }
        return GetChevron(num);
    }

    public int GetChevronOrderOnGateFromChevronIndex(int index)
    {
        if (index <= 3)
            return index;
        if (index >= 4 && index <= 7)
            return index + 2;
        return index - 4;
    }

    // DHD/Fast Chevron Encode/Lock
    public virtual void DoDHDChevronEncode(char sym)
    {
        if (DialingAddress.Contains(sym))
            return;

        // if we were already dialing but not via DHD, dont do anything
        if (Dialing && CurDialType != DialType.DHD)
            return;

        TimeSinceDialAction = 0;

        if (!Dialing) // if gate wasnt dialing, begin dialing
        {
            CurGateState = GateState.DIALING;
            CurDialType = DialType.DHD;
        }

        DialingAddress += sym;
        // Event.Run( StargateEvent.DHDChevronEncoded, this, sym );
    }

    public virtual void DoDHDChevronLock(char sym)
    {
        if (DialingAddress.Contains(sym))
            return;

        // if we were already dialing but not via DHD, dont do anything
        if (CurDialType != DialType.DHD)
            return;

        TimeSinceDialAction = 0;

        DialingAddress += sym;

        var gate = FindDestinationGateByDialingAddress(this, DialingAddress);
        var valid = (gate != this && gate.IsValid() && gate.IsStargateReadyForInboundDHD());

        IsLocked = true;
        IsLockedInvalid = !valid;

        // Event.Run( StargateEvent.DHDChevronLocked, this, sym, valid );
    }

    // Manual/Slow Chevron Encode/Lock
#pragma warning disable CS1998
    public virtual async Task<bool> DoManualChevronEncode(char sym)
#pragma warning restore CS1998
    {
        if (!Symbols.Contains(sym))
            return false;

        // if we try to encode 9th symbol, do a lock instead
        if (DialingAddress.Length == 8)
        {
            _ = DoManualChevronLock(sym);
            return false;
        }

        if (!CanStargateStartManualDial())
            return false;

        // if we were already dialing but not MANUAL, dont do anything
        if (Dialing && CurDialType != DialType.MANUAL)
            return false;

        if (DialingAddress.Contains(sym))
            return false;

        if (DialingAddress.Length > 8)
            return false;

        if (!Dialing) // if gate wasnt dialing, begin dialing
        {
            CurGateState = GateState.DIALING;
            CurDialType = DialType.MANUAL;

            // Event.Run( StargateEvent.DialBegin, this, "" );
        }

        TimeSinceDialAction = 0;

        return true;
    }

#pragma warning disable CS1998
    public virtual async Task<bool> DoManualChevronLock(char sym)
#pragma warning restore CS1998
    {
        if (!Symbols.Contains(sym))
            return false;

        // if we try to lock sooner than 7th symbol, do nothing
        if (DialingAddress.Length < 6)
        {
            return false;
        }

        if (!CanStargateStartManualDial())
            return false;

        if (!Dialing)
            return false;

        // if we were already dialing but not MANUAL, dont do anything
        if (Dialing && CurDialType != DialType.MANUAL)
            return false;

        if (DialingAddress.Contains(sym))
            return false;

        if (DialingAddress.Length < 6)
            return false;

        TimeSinceDialAction = 0;

        return true;
    }

    public virtual async Task BeginManualOpen(string address) { } // when dialing manually, open the gate do the target address

    // THINK
    public void AutoCloseThink()
    {
        if (AutoClose && AutoCloseTime != -1 && AutoCloseTime <= Time.Now && CanStargateClose())
        {
            AutoCloseTime = -1;
            DoStargateClose(true);
        }
    }

    public void CloseIfNoOtherGate()
    {
        if (Open && !OtherGate.IsValid())
        {
            DoStargateClose();
        }
    }

    public void DhdDialTimerThink()
    {
        if (
            Dialing
            && CurDialType is DialType.DHD
            && TimeSinceDialAction > InactiveDialShutdownTime
        )
        {
            StopDialing();
        }
    }

    public void ManualDialTimerThink()
    {
        if (
            Dialing
            && CurDialType is DialType.MANUAL
            && TimeSinceDialAction > InactiveDialShutdownTime
        )
        {
            StopDialing();
        }
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();

        StargateTick();
        TaskThink();
    }

    public void StargateTick()
    {
        AutoCloseThink();
        CloseIfNoOtherGate();
        DhdDialTimerThink();
        ManualDialTimerThink();
    }

    /*
    [GameEvent.Client.Frame]
    private void WorldPanelThink()
    {
        var isNearGate = Position.DistanceSquared( Camera.Position ) < (512 * 512);
        if ( isNearGate && !WorldPanel.IsValid() )
            WorldPanel = new StargateWorldPanel( this );
        else if ( !isNearGate && WorldPanel.IsValid() )
            WorldPanel.Delete();
    }
    */

    // UI Related stuff

    /*
    [ClientRpc]
    public void OpenStargateMenu( Dhd dhd = null )
    {
        var hud = Game.RootPanel;
        var count = 0;
        foreach ( StargateMenuV2 menu in hud.ChildrenOfType<StargateMenuV2>() ) count++;

        // this makes sure if we already have the menu open, we cant open it again
        if ( count == 0 ) hud.AddChild( new StargateMenuV2( this, dhd ) );
    }

    [ClientRpc]
    public void RefreshGateInformation()
    {
        Event.Run( "stargate.refreshgateinformation" );
    }
    */

    public Stargate FindClosestGate()
    {
        return FindClosestGate(this.WorldPosition, 0, new Stargate[] { this });
    }

    protected override void OnDestroy()
    {
        // if ( Ramp != null ) Ramp.Gate.Remove( this );

        if (OtherGate.IsValid())
        {
            if (OtherGate.Inbound && !OtherGate.Dialing)
                OtherGate.StopDialing();
            if (OtherGate.Open)
                OtherGate.DoStargateClose();
        }

        KillAllPlayersInTransit();

        base.OnDestroy();
    }

    private void KillAllPlayersInTransit()
    {
        if (!EventHorizon.IsValid())
            return;

        foreach (var ply in EventHorizon.InTransitPlayers)
        {
            EventHorizon.DissolveEntity(ply);
        }
    }

    //// End of Stargate class, here is what was previously StargateLib, partial class Stargate, but Breen does not support partials
    /// End of Stargate class
    /// This section was previously part of StargateLib as a partial class Stargate, but partial classes are not supported in Breen.

    public const string Symbols = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789*#@"; // symbol * (Aquila) isnt on the DHD, so gates using that symbol cant be dialed without a computer/other means
    public const string SymbolsForAddress = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789*";
    public const string SymbolsForGroup = "@";
    public const char PointOfOrigin = '#';

    public const int AutoCloseTimerDuration = 5;

    public readonly int[] ChevronAngles = { 40, 80, 120, 240, 280, 320, 0, 160, 200 };

    private List<TimedTask> StargateActions = new();

    // Utility funcs

    /// <summary>
    /// Generates a random 2 symbol Gate Group.
    /// </summary>
    /// <returns>Gate Group.</returns>
    public static string GenerateGateGroup()
    {
        StringBuilder symbolsCopy = new(SymbolsForAddress + SymbolsForGroup);

        string generatedGroup = "";
        for (int i = 0; i < 2; i++) // pick random symbols without repeating
        {
            var randomIndex = new Random().Int(0, symbolsCopy.Length - 1);
            generatedGroup += symbolsCopy[randomIndex];

            symbolsCopy = symbolsCopy.Remove(randomIndex, 1);
        }

        return generatedGroup;
    }

    /// <summary>
    /// Generates a random 6 symbol Gate Address, excluding characters from a Gate Group.
    /// </summary>
    /// <returns>Gate Adress.</returns>
    public static string GenerateGateAddress(string excludeGroup)
    {
        StringBuilder symbolsCopy = new(SymbolsForAddress);

        foreach (var c in excludeGroup) // remove group chars from symbols
        {
            if (symbolsCopy.ToString().Contains(c))
                symbolsCopy = symbolsCopy.Remove(symbolsCopy.ToString().IndexOf(c), 1);
        }

        string generatedAddress = "";
        for (int i = 0; i < 6; i++) // pick random symbols without repeating
        {
            var randomIndex = new Random().Int(0, symbolsCopy.Length - 1);
            generatedAddress += symbolsCopy[randomIndex];

            symbolsCopy = symbolsCopy.Remove(randomIndex, 1);
        }

        return generatedAddress;
    }

    public static string GetFullGateAddress(Stargate gate, bool only8chev = false)
    {
        if (!only8chev)
            return gate.GateAddress + gate.GateGroup + PointOfOrigin;

        return gate.GateAddress + gate.GateGroup[0] + PointOfOrigin;
    }

    /// <summary>
    /// Checks if the format of the input string is that of a valid full Stargate Address (Address + Group + Point of Origin).
    /// </summary>
    /// <param name="address">The gate address represented in the string.</param>
    /// <returns>True or False</returns>
    public static bool IsValidFullAddress(string address) // a valid address has an address, a group and a point of origin, with no repeating symbols
    {
        if (address.Length < 7 || address.Length > 9)
            return false; // only 7, 8 or 9 symbol addresses

        foreach (char sym in address)
        {
            if (!Symbols.Contains(sym))
                return false; // only valid symbols
            if (address.Count(c => c == sym) > 1)
                return false; // only one occurence
        }

        if (!address.EndsWith(PointOfOrigin))
            return false; // must end with point of origin

        return true;
    }

    /// <summary>
    /// Checks if the format of the input string is that of a valid Stargate Address (6 non-repeating valid symbols).
    /// </summary>
    /// <param name="address">The gate address represented in the string.</param>
    /// <returns>True or False</returns>
    public static bool IsValidAddressOnly(string address)
    {
        if (address.Length != 6)
            return false; // only 7, 8 or 9 symbol addresses

        foreach (char sym in address)
        {
            if (!SymbolsForAddress.Contains(sym))
                return false; // only valid symbols
            if (address.Count(c => c == sym) > 1)
                return false; // only one occurence
        }

        return true;
    }

    /// <summary>
    /// Checks if the format of the input string is that of a valid Stargate Group.
    /// </summary>
    /// <param name="group">The gate group represented in the string.</param>
    /// <returns>True or False</returns>
    public static bool IsValidGroup(string group) // a valid address has an address, a group and a point of origin, with no repeating symbols
    {
        if (group.Length != 2)
            return false; // only 2 symbol groups

        var validSyms = SymbolsForAddress + SymbolsForGroup;

        foreach (char sym in group)
        {
            if (!validSyms.Contains(sym))
                return false; // only valid symbols
            if (group.Count(c => c == sym) > 1)
                return false; // only one occurence
        }
        return true;
    }

    public static bool IsUniverseGate(Stargate gate)
    {
        if (!gate.IsValid())
            return false;
        return gate is StargateUniverse;
    }

    public static Stargate FindDestinationGateByDialingAddress(Stargate gate, string address)
    {
        var addrLen = address.Length;
        var otherAddress = address.Substring(0, 6);
        var otherGroup =
            (addrLen == 9)
                ? address.Substring(6, 2)
                : (addrLen == 8)
                    ? address.Substring(6, 1)
                    : "";

        Stargate target = null;

        if (addrLen == 9) // 9 chevron connection - universe connection
        {
            target = FindByFullAddress(address);
            if (target.IsValid())
            {
                // cant have 9 chevron connection between 2 universe or 2 non-universe gates
                if (!IsUniverseGate(gate) && !IsUniverseGate(target))
                    target = null;
                if (IsUniverseGate(gate) && IsUniverseGate(target))
                    target = null;

                if (gate.GateLocal || target.IsValid() && target.GateLocal)
                    target = null;
            }
        }
        else if (addrLen == 8) // 8 chevron connection - different group
        {
            if (otherGroup[0] != gate.GateGroup[0])
                target = FindByAddress8Chev(address);
            if (target.IsValid())
            {
                if (gate.GateLocal || target.GateLocal)
                    target = null;
                if (IsUniverseGate(gate) || IsUniverseGate(target))
                    target = null; // make it invalid if for some reason we got a universe gate
            }
        }
        else // classic 7 chevron connection - must have same group, unless both are universe, they always use 7 symbols
        {
            target = FindByAddressAndGroup(address, gate.GateGroup);
            if (!IsUniverseGate(gate) && !IsUniverseGate(target)) // both arent universe gates
            {
                if (target.IsValid() && target.GateGroup != gate.GateGroup)
                    target = null; // if found gate does not have same group, its not valid
            }
            else if (IsUniverseGate(gate) != IsUniverseGate(target)) // only one of them is universe gate and the other is not
            {
                target = null;
            }
        }

        return target;
    }

    /// <summary>
    /// Returns the gate if it finds it by a specified full address.
    /// </summary>
    /// <param name="address">The full gate address represented in the string.</param>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindByFullAddress(string address)
    {
        // foreach ( Stargate gate in Entity.All.OfType<Stargate>() )
        foreach (Stargate gate in Game.ActiveScene.GetAllComponents<Stargate>())
        {
            if (GetFullGateAddress(gate) == address)
                return gate;
        }
        return null;
    }

    /// <summary>
    /// Returns the gate if it finds it by a specified address.
    /// </summary>
    /// <param name="address">The gate address represented in the string.</param>
    /// /// <param name="group">The gate group represented in the string.</param>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindByAddressAndGroup(string address, string group)
    {
        foreach (Stargate gate in Game.ActiveScene.GetAllComponents<Stargate>())
        {
            if (gate.GateAddress + PointOfOrigin == address && gate.GateGroup == group)
                return gate;
        }
        return null;
    }

    /// <summary>
    /// Returns the gate if it finds it by a specified address.
    /// </summary>
    /// <param name="address">The gate address represented in the string.</param>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindByAddress8Chev(string address)
    {
        foreach (Stargate gate in Game.ActiveScene.GetAllComponents<Stargate>())
        {
            if (gate.GateAddress + gate.GateGroup[0] + PointOfOrigin == address)
                return gate;
        }
        return null;
    }

    public static string GetSelfAddressBasedOnOtherAddress(Stargate gate, string otherAddress)
    {
        if (otherAddress.Length == 7)
        {
            return gate.GateAddress + PointOfOrigin;
        }
        else if (otherAddress.Length == 8)
        {
            return gate.GateAddress + gate.GateGroup[0] + PointOfOrigin;
        }
        else if (otherAddress.Length == 9)
        {
            return GetFullGateAddress(gate);
        }

        return "";
    }

    public static string GetOtherGateAddressForMenu(Stargate gate, Stargate otherGate)
    {
        var finalAddress = "";

        // return empty string if either of the gates is null/not valid
        if (!gate.IsValid() || !otherGate.IsValid())
            return finalAddress;

        if (!IsUniverseGate(gate) && !IsUniverseGate(otherGate)) // none of them are universe gates
        {
            if (gate.GateGroup == otherGate.GateGroup) // if groups are equal, return address
            {
                finalAddress = otherGate.GateAddress + PointOfOrigin;
            }
            else // if groups arent equal, return addres with first group symbol
            {
                finalAddress = otherGate.GateAddress + otherGate.GateGroup[0] + PointOfOrigin;
            }
        }
        else // one or both are universe gates
        {
            if (IsUniverseGate(gate) && IsUniverseGate(otherGate)) // both are universe gates
            {
                if (gate.GateGroup == otherGate.GateGroup) // they have same gate group
                {
                    finalAddress = otherGate.GateAddress + PointOfOrigin;
                }
                else
                {
                    finalAddress = otherGate.GateAddress + PointOfOrigin;
                }
            }
            else // only one is universe gate
            {
                finalAddress = GetFullGateAddress(otherGate);
            }
        }

        return finalAddress;
    }

    /// <summary>
    /// Return the random gate.
    /// </summary>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindRandomGate()
    {
        var allGates = Game.ActiveScene.GetAllComponents<Stargate>().ToList();

        return allGates.Count is 0 ? null : new Random().FromList(allGates);
    }

    /// <summary>
    /// Return the random gate, this gate will never be the gate given in the argument
    /// </summary>
    /// <param name="ent">A gate that is eliminated with a random outcome.</param>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindRandomGate(Stargate ent)
    {
        var allGates = Game.ActiveScene.GetAllComponents<Stargate>().ToList();
        allGates.Remove(ent); // it will always be in the list, since it is a stargate

        return allGates.Count is 0 ? null : new Random().FromList(allGates);
    }

    /// <summary>
    /// It finds the nearest gate from the entity. It returns that gate.
    /// </summary>
    /// <param name="ent">The entity that will be the first point of remoteness.</param>
    /// <param name="maxDistance">The maximum distance. No limit by default.</param>
    /// <param name="sameWorld">Whether or not the gate should be in the same world as the GameObject.</param>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindNearestGate(
        GameObject ent,
        float maxDistance = -1,
        bool sameWorld = false
    )
    {
        var allGates = Game.ActiveScene.GetAllComponents<Stargate>().ToList();
        if (allGates.Count() is 0)
            return null;

        var distances = new float[allGates.Count()];
        for (int i = 0; i < allGates.Count(); i++)
        {
            distances[i] = ent.WorldPosition.Distance(allGates[i].WorldPosition);
        }

        if (maxDistance > 0 && distances.Min() > maxDistance)
            return null;

        return allGates[distances.ToList().IndexOf(distances.Min())];
    }

    /// <summary>
    /// It finds the furthest gate from the entity that is in the argument. It returns that gate.
    /// </summary>
    /// <param name="ent">The entity that will be the first point of remoteness.</param>
    /// <param name="maxDistance">The maximum distance. No limit by default.</param>
    /// <returns>A gate that matches the parameter.</returns>
    public static Stargate FindFarthestGate(GameObject ent, float maxDistance = -1)
    {
        var allGates = Game.ActiveScene.GetAllComponents<Stargate>().ToList();
        if (allGates.Count() is 0)
            return null;

        var distances = new float[allGates.Count()];
        for (int i = 0; i < allGates.Count(); i++)
            distances[i] = ent.WorldPosition.Distance(allGates[i].WorldPosition);

        if (maxDistance > 0 && distances.Min() > maxDistance)
            return null;

        return allGates[distances.ToList().IndexOf(distances.Max())];
    }

    
    /// <summary>
    /// Adds an Iris or Atlantis Gate Shield to the target Stargate if it does not have one yet.
    /// </summary>
    /// <returns>The just created, or already existing Iris.</returns>
    public static StargateIris AddIris(
        Stargate gate,
        IrisType irisType
    )
    {
        if (!gate.HasIris)
        {
            var iris_object = new GameObject();
            iris_object.Name = "Iris";
            iris_object.WorldPosition = gate.WorldPosition;
            iris_object.WorldRotation = gate.WorldRotation;
            iris_object.WorldScale = gate.WorldScale;
            iris_object.SetParent(gate.GameObject);
            iris_object.Tags.Add("no_decal");

            var iris_component = irisType switch
            {
                IrisType.Atlantis
                    => iris_object.Components.Create<StargateIrisAtlantis>(),
                _ => iris_object.Components.Create<StargateIris>()
            };

            iris_component.IrisModel = iris_object.Components.Create<SkinnedModelRenderer>();
            iris_component.IrisModel.Model = Model.Load(
                irisType switch
                {
                    IrisType.Atlantis
                        => "models/sbox_stargate/iris_atlantis/iris_atlantis.vmdl",
                    _ => "models/sbox_stargate/iris/iris.vmdl"
                }
            );

            iris_component.IrisCollider = iris_object.Components.Create<ModelCollider>();
            iris_component.IrisCollider.Model = iris_component.IrisModel.Model;
            iris_component.IrisCollider.Enabled = false;
        }
        return gate.Iris;
    }

    /// <summary>
    /// Attempts to remove the Iris from the target Stargate.
    /// </summary>
    /// <returns>Whether or not the Iris was removed succesfully.</returns>
    public static bool RemoveIris(Stargate gate)
    {
        if (gate.HasIris)
        {
            gate.Iris?.GameObject?.Destroy();
            return true;
        }
        return false;
    }

    // sounds

    [Rpc.Broadcast]
    public static void PlaySoundBroadcast(Guid gameObjectId, string name, float delay = 0)
    {
        var go = Game.ActiveScene.GetAllObjects(true).FirstOrDefault(x => x.Id == gameObjectId);
        if (go.IsValid())
        {
            PlaySound(go, name, delay);
        }
    }

    public static void PlaySound(Component comp, string name, float delay = 0)
    {
        PlaySound(comp?.GameObject, name, delay);
    }

    public static async Task PlaySound(GameObject gameObject, string name, float delay = 0)
    {
        if (delay > 0)
        {
            // await Task.DelaySeconds(delay);
            // have to handle delays here, breen pls fix
        }

        if (!gameObject.IsValid())
            return;

        Sound.Play(name, gameObject.WorldPosition);
    }

    public static async Task PlaySound(Vector3 position, string name, float delay = 0)
    {
        if (delay > 0)
        {
            // await Task.DelaySeconds(delay);
            // have to handle delays here, breen pls fix
        }

        Sound.Play(name, position);
    }

    public static SoundHandle PlayFollowingSound(GameObject followObject, string name)
    {
        var sound = Sound.Play(name);
        sound.Parent = followObject;
        sound.FollowParent = true;
        return sound;
    }

    /// <summary>
    /// Attempts to position a Stargate onto a Ramp.
    /// </summary>
    /// <returns>Whether or not the Gate was positioned on the Ramp succesfully.</returns>
    // public static bool PutGateOnRamp(Stargate gate, GateRamp ramp)
    // {
    //     if (gate.IsValid() && ramp.IsValid()) // gate ramps
    //     {
    //         if (ramp.HasFreeSlot())
    //         {
    //             gate.WorldPosition = ramp.Transform.World.PointToWorld(ramp.StargatePositionOffset);
    //             gate.WorldRotation = ramp.Transform.World.RotationToWorld(
    //                 ramp.StargateRotationOffset.ToRotation()
    //             );
    //             gate.GameObject.SetParent(ramp.GameObject);
    //             return true;
    //         }
    //     }

    //     return false;
    // }

    // [Event("trace.prepare")] // sbox plus legacy code
    // public static void OnTracePrepare(SceneTrace trace, GameObject ent, Action<SceneTrace> returnFn)
    // {
    //     returnFn(GetAdjustedTraceForClipping(ent, trace));
    // }

    public static SceneTrace GetAdjustedTraceForClipping(GameObject ent, SceneTrace trace)
    {
        if (ent.Tags.Has(StargateTags.BehindGate))
            trace = trace.WithoutTags(StargateTags.InBufferFront);

        if (ent.Tags.Has(StargateTags.BeforeGate))
            trace = trace.WithoutTags(StargateTags.InBufferBack);

        return trace;
    }

    public static TagSet GetAdjustedIgnoreTagsForClipping(GameObject ent, TagSet tags)
    {
        tags.Set(StargateTags.InBufferFront, ent.Tags.Has(StargateTags.BehindGate));
        tags.Set(StargateTags.InBufferBack, ent.Tags.Has(StargateTags.BeforeGate));

        return tags;
    }

    public static bool IsPointBehindEventHorizon(Vector3 point, Stargate gate)
    {
        if (!gate.IsValid())
            return false;

        var eh = gate.EventHorizon;
        if (!eh.IsValid())
            return false;

        return (point - eh.WorldPosition).Dot(eh.WorldRotation.Forward) < 0;
    }

    public static bool IsAllowedForGateTeleport(GameObject e)
    {
        if (!e.IsValid())
            return false;

        if (e.Tags.Has("player"))
            return true;

        // if our parent isnt the scene, we are a child of something else
        // if ( e.Parent is not Scene _ )
        //     return false;

        if (e.Components.Get<Rigidbody>() is null)
            return false;

        // if ( e is StargateIris || e is GateBearing || e is PickupTrigger || e is EventHorizonTrigger || e is EventHorizonCollider )
        //     return false;

        // if ( e is Water || e is WaterController || e is WaterFunc )
        //     return false;

        return true;
    }

    public static List<GameObject> GetAllChildrenRecursive(GameObject e)
    {
        var l = new List<GameObject>();

        foreach (var c1 in e.Children)
        {
            l.Add(c1);

            if (c1.Children.Count > 0)
            {
                foreach (var c2 in GetAllChildrenRecursive(c1))
                {
                    l.Add(c2);
                }
            }
        }

        return l;
    }

    public static List<GameObject> GetSelfWithAllChildrenRecursive(GameObject e)
    {
        var l = GetAllChildrenRecursive(e);
        l.Add(e);
        return l;
    }

    /*
    [Event( "weapon.shootbullet" )]
    public static void OnShootBullet( ShootBulletParams param )
    {
        var tr = param.tr;
        if ( tr.Entity is EventHorizon eh )
        {
            param.preventDefault = true;
            eh.PlayTeleportSound();

            if ( !eh.IsFullyFormed )
                return;

            var isInbound = eh.Gate.Inbound;
            var otherEH = eh.GetOther();
            var otherIrisClosed = otherEH.Gate.IsIrisClosed();
            var fromBehind = eh.IsPointBehindEventHorizon( tr.HitPosition );

            if ( !isInbound && !fromBehind && otherIrisClosed )
                otherEH.Gate.Iris.PlayHitSound();

            if ( isInbound || fromBehind || otherIrisClosed )
                return;

            var newCoords = eh.CalcExitPointAndDir( tr.HitPosition, tr.Direction );
            var newPos = newCoords.Item1;
            var newDir = newCoords.Item2;

            //if ( Game.IsClient )
            //{
            //	DebugOverlay.Line( tr.StartPosition, tr.EndPosition, 4 );
            //	DebugOverlay.Line( newPos + newDir * 2, newPos + newDir * 5000, 4 );
            //}

            // shoot a bullet from the other EH, new pos will be offset forward to avoid hitting itself
            var offset = newDir * 0.5f;
            Weapon weapon = param.weapon;
            var spread = param.spread;
            var force = param.force;
            var damage = param.damage;
            var bulletSize = param.bulletSize;
            weapon.ShootBullet( newPos + offset, newDir, spread, force, damage, bulletSize );
            eh.GetOther().PlayTeleportSound();
        }
    }
    */

    // WIP tasks testing

    public void AddTask(float time, Action task, TimedTaskCategory category)
    {
        // if ( IsProxy ) return;
        StargateActions.Add(new TimedTask(time, task, category));
    }

    public void ClearTasks()
    {
        // if ( IsProxy ) return;
        StargateActions.Clear();
    }

    public void ClearTasksByCategory(TimedTaskCategory category)
    {
        // if ( IsProxy ) return;
        var rem = StargateActions.RemoveAll(task => task.TaskCategory == category);
    }

    // [GameEvent.Tick.Server]
    private void TaskThink() // dont mind the retarded checks, it prevents ArgumentOutOfRangeException if actions get deleted while the loop runs, probably thread related stuff
    {
        if (StargateActions.Count > 0)
        {
            for (var i = StargateActions.Count - 1; i >= 0; i--)
            {
                if (StargateActions.Count > i)
                {
                    var task = StargateActions[i];
                    if (Time.Now >= task.TaskTime)
                    {
                        if (!task.TaskFinished)
                        {
                            task.Execute();
                            if (StargateActions.Count > i)
                                StargateActions.RemoveAt(i);
                        }
                    }
                }
            }
        }
    }

    // Timed Tasks
    public struct TimedTask
    {
        public TimedTask(float time, Action action, TimedTaskCategory category)
        {
            TaskTime = time;
            TaskAction = action;
            TaskCategory = category;
            TaskFinished = false;
        }

        public TimedTaskCategory TaskCategory { get; set; }
        public float TaskTime { get; set; }
        public bool TaskFinished { get; set; }
        private Action TaskAction { get; set;}

        public void Execute()
        {
            TaskAction();
            TaskFinished = true;
        }
    }
}
