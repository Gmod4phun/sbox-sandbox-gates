public class DhdButton : Component, Component.ExecuteInEditor, Component.IPressable
{
    public ModelRenderer ButtonModel => Components.Get<ModelRenderer>();
    public ModelCollider ButtonCollider => Components.Get<ModelCollider>();

    [Property]
    public Dhd DHD => GameObject.Components.Get<Dhd>(FindMode.InParent);

    [Property, Sync]
    public string Action { get; set; } = "";

    [Property, Sync]
    public bool Disabled { get; set; } = false;

    [Sync]
    public bool On { get; set; } = false;
    private float _glowScale = 0;

    TimeSince lastPressed;
    readonly float longPressDelay = 0.5f;

    
    bool IPressable.Press(IPressable.Event e)
    {
        lastPressed = 0;
        return true;
    }
    
    bool IPressable.Pressing(IPressable.Event e)
    {
        return lastPressed < longPressDelay;
    }

    void IPressable.Release(IPressable.Event e)
    {
        if (lastPressed < longPressDelay)
        {
            OnShortPress(e.Source.GameObject);
            lastPressed = 0;
            return;
        }

        OnLongPress(e.Source.GameObject);
        lastPressed = 0;
    }

    void OnShortPress(GameObject user)
    {
        if (Time.Now < DHD.LastPressTime + DHD.PressDelay)
            return;

        Network.TakeOwnership();
        DHD.Network.TakeOwnership();
        DHD.Gate?.Network.TakeOwnership();

        DHD.LastPressTime = Time.Now;
        DHD.TriggerAction(Action, user);
    }

    void OnLongPress(GameObject user)
    {
        if (Action == "DIAL")
        {
            var player = user.Components.Get<PlayerController>();
            PlayerControllerExtensions.EnsureWorldInput(player);

            ToggleGateListPanel();
        }
    }

    void ToggleGateListPanel()
    {
        var dhdGateList = DHD.Components.Get<DhdGateList>(FindMode.EverythingInDescendants);
        if (dhdGateList.IsValid() && dhdGateList.GameObject.IsValid())
        {
            if (!DHD.Gate.IsValid() && !dhdGateList.GameObject.Enabled)
            {
                return;
            }

            dhdGateList.GameObject.Enabled = !dhdGateList.GameObject.Enabled;

            if (!dhdGateList.GameObject.Enabled)
            {
                DHD.SetDialGuideState(false);
            }
        }
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();

        if (ButtonModel.IsValid() && ButtonModel.SceneObject is SceneObject so)
        {
            _glowScale = _glowScale.LerpTo(On ? 1 : 0, Time.Delta * (On ? 2f : 20f));
            so.Batchable = false;
            so.Attributes.Set("selfillumscale", _glowScale);

            if (ButtonModel is Superglyph glyph)
            {
                glyph.GlyphEnabled = On;
            }

            // DrawSymbol();
        }
    }

    public IPressable.Tooltip? GetTooltip(IPressable.Event e)
    {
        if (!DHD.IsValid())
        {
            return null;
        }

        if (On && (Action != "DIAL"))
        {
            return null;
        }

        var dialTitle = DHD.DialIsLock
            ? On
                ? DHD.Gate.Inbound
                    ? "Inbound connection, cannot do anything"
                    : "Close the gate"
                : "Enter Point of Origin and Dial the gate"
            : "Dial the gate";

        var title = Action switch
        {
            "FAST" => "Fast dial",
            "SLOW" => "Slow dial",
            "INSTANT" => "Instant dial",
            "IRIS" => "Iris",
            "DIAL" => dialTitle,
            _ => Action == "#" ? "Point of Origin" : $"Symbol '{Action}'"
        };

        var desc = Action switch
        {
            "FAST" => "Quickly dials the selected address",
            "SLOW" => "Slowly dials the selected address",
            "INSTANT" => "Instantly dials the selected address",
            "IRIS" => "Closes or opens an iris or a gate shield if present",
            "DIAL" => "Press to attempt dial, Hold to toggle gate list",
            _ => $"Enters the symbol into the DHD"
        };

        var icon = Action switch
        {
            "FAST" => "5g",
            "SLOW" => "3g_mobiledata",
            "INSTANT" => "bolt",
            "IRIS" => "security",
            "DIAL" => "dialpad",
            _ => ""
        };

        return new IPressable.Tooltip(title, icon, desc);
    }

    /*
    public void DrawSymbol()
    {
        if ( Scene.Camera.IsValid() && ButtonCollider.IsValid() )
        {
            if ( !ButtonCollider.KeyframeBody.IsValid() )
                return;

            // Log.Info("Drawing symbol for button " + Action);

            var pos = ButtonCollider.KeyframeBody.MassCenter;
            var screenPos = Scene.Camera.PointToScreenPixels( pos );
            if (
                screenPos.x < 1
                || screenPos.x > Screen.Width - 1
                || screenPos.y < 1
                || screenPos.y > Screen.Height - 1
            )
                return;

            // Log.Info("Drawing symbol for button " + Action);

            if ( Action == "DIAL" )
            {
                // Log.Info(pos.DistanceSquared(Scene.Camera.WorldPosition));
            }

            if ( pos.DistanceSquared( Scene.Camera.WorldPosition ) < 4096 )
            {
                // var player = Scene
                // 	.GetAllComponents<PlayerController>()
                // 	.FirstOrDefault(p => p.GetCamera() == Scene.Camera);

                // if (!player.IsValid())
                // 	return;

                using ( Gizmo.Scope( "DhdSymbol", global::Transform.Zero ) )
                {
                    if ( Action != "DIAL" && !Disabled )
                    {
                        Gizmo.Draw.Color = Color.White;
                        Gizmo.Draw.Text(
                            Action,
                            global::Transform.Zero.WithPosition( pos ),
                            size: 32
                        );
                    }
                }
            }
        }
    }
    */
}
