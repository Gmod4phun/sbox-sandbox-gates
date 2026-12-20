using Sandbox.UI;

public class DhdGateList : PanelComponent
{
    Dhd DHD => Components.Get<Dhd>(FindMode.EverythingInSelfAndParent);
    Sandbox.WorldPanel WorldPanel => Components.Get<Sandbox.WorldPanel>(FindMode.EverythingInSelf);
    Vector2 TargetPanelSize => new Vector2(1600, 900);

    public bool Opening { get; set; } = false;

    Panel _builtPanel;
    int _builtHash;

    List<Stargate> GetAvailableGates()
    {
        var dhd = DHD;
        return Scene.Components
            .GetAll<Stargate>()
            .Where(gate => !gate.GatePrivate && gate != dhd.Gate)
            .ToList();
    }

    static string GetGateType(Stargate gate)
    {
        if (gate is StargatePegasus)
            return "Pegasus";
        if (gate is StargateUniverse)
            return "Universe";
        return "Milky Way";
    }

    void ClickGate(Stargate gate)
    {
        if (!gate.IsValid() || !DHD.IsValid())
            return;

        var guide = DHD.Components.GetOrCreate<DhdDialGuide>();
        guide.DestinationGate = gate;
        guide.Enabled = true;
    }

    static Color Rgba(float r, float g, float b, float a)
    {
        return new Color(r / 255f, g / 255f, b / 255f, a);
    }

    static Label AddLabel(Panel parent, string text, float size, Color color)
    {
        var label = new Label(text);
        label.Parent = parent;
        label.Style.FontSize = Length.Pixels(size);
        label.Style.FontWeight = 700;
        label.Style.FontColor = color;
        return label;
    }

    static void SetItemState(Panel item, bool hovered, bool pressed)
    {
        if (pressed)
            item.Style.BackgroundColor = Rgba(255, 255, 255, 0.4f);
        else if (hovered)
            item.Style.BackgroundColor = Rgba(255, 255, 255, 0.2f);
        else
            item.Style.BackgroundColor = Color.Transparent;

        item.Style.BorderColor = hovered ? Rgba(0, 213, 255, 37f / 255f) : Color.Transparent;
    }

    void Rebuild(List<Stargate> gates, List<string> addresses)
    {
        Panel.DeleteChildren();

        var background = new Panel(Panel);
        background.Style.Width = Length.Percent(100);
        background.Style.Height = Length.Percent(100);
        background.Style.BackgroundColor = Rgba(63, 63, 63, 0.5f);
        background.Style.BackdropFilterBlur = Length.Pixels(4);
        background.Style.BorderTopLeftRadius = Length.Percent(2);
        background.Style.BorderTopRightRadius = Length.Percent(2);
        background.Style.BorderBottomLeftRadius = Length.Percent(2);
        background.Style.BorderBottomRightRadius = Length.Percent(2);
        background.Style.PointerEvents = PointerEvents.All;

        var list = new Panel(background);
        list.Style.Display = DisplayMode.Flex;
        list.Style.FlexDirection = FlexDirection.Column;
        list.Style.Position = PositionMode.Absolute;
        list.Style.Top = Length.Pixels(0);
        list.Style.Left = Length.Pixels(0);
        list.Style.Width = Length.Percent(100);
        list.Style.Height = Length.Percent(100);
        list.Style.JustifyContent = Justify.Center;
        list.Style.AlignItems = Align.Center;

        if (!DHD.IsValid())
            return;

        var white = Rgba(255, 255, 255, 1f);

        var instructions = AddLabel(list, "Press USE key to select a gate", 22, white);
        instructions.Style.MarginBottom = Length.Pixels(20);

        if (gates.Count == 0)
        {
            var empty = AddLabel(list, "No gates found", 22, white);
            empty.Style.MarginBottom = Length.Pixels(20);
        }

        for (var i = 0; i < gates.Count; i++)
        {
            var gate = gates[i];
            var item = new Panel(list);
            item.Style.Padding = Length.Pixels(6);
            item.Style.JustifyContent = Justify.Center;
            item.Style.PointerEvents = PointerEvents.All;
            item.Style.Width = Length.Percent(100);
            item.Style.BorderWidth = Length.Pixels(4);
            SetItemState(item, false, false);

            var address = AddLabel(item, addresses[i], 32, Rgba(0, 119, 210, 1f));
            address.Style.FontFamily = "Stargate Address Glyphs SG1";
            address.Style.PointerEvents = PointerEvents.None;

            var type = AddLabel(item, $"| ({GetGateType(gate)})", 22, white);
            type.Style.PointerEvents = PointerEvents.None;

            Action onOver = () =>
            {
                SetItemState(item, true, false);
                item.PlaySound("ui.button.over");
            };
            Action onOut = () => SetItemState(item, false, false);
            Action onDown = () =>
            {
                SetItemState(item, true, true);
                item.PlaySound("ui.button.press");
            };
            Action onUp = () => SetItemState(item, true, false);
            Action onClick = () => ClickGate(gate);

            item.AddEventListener("onmouseover", onOver);
            item.AddEventListener("onmouseout", onOut);
            item.AddEventListener("onmousedown", onDown);
            item.AddEventListener("onmouseup", onUp);
            item.AddEventListener("onclick", onClick);
        }
    }

    void RefreshPanel()
    {
        if (Panel is null || !Panel.IsValid())
            return;

        var gates = new List<Stargate>();
        var addresses = new List<string>();
        var hash = new HashCode();

        var dhd = DHD;
        hash.Add(dhd.IsValid());

        if (dhd.IsValid())
        {
            foreach (var gate in GetAvailableGates())
            {
                var address = Stargate.GetOtherGateAddressForMenu(dhd.Gate, gate);
                gates.Add(gate);
                addresses.Add(address);
                hash.Add(gate);
                hash.Add(address);
            }
        }

        var panelChanged = Panel != _builtPanel;
        var newHash = hash.ToHashCode();
        if (!panelChanged && newHash == _builtHash)
            return;

        _builtPanel = Panel;
        _builtHash = newHash;
        Rebuild(gates, addresses);
    }

    protected override void OnEnabled()
    {
        if (this.WorldPanel.IsValid())
        {
            this.WorldPanel.PanelSize = new Vector2(0, 1);
        }

        Opening = true;
    }

    protected override void OnDisabled()
    {
        _builtPanel = null;
    }

    protected override void OnUpdate()
    {
        var world = this.WorldPanel;

        if (world.IsValid())
        {
            if (Opening && world.PanelSize.x != TargetPanelSize.x)
            {
                world.PanelSize = world.PanelSize.WithX(
                    MathX.Lerp(world.PanelSize.x, TargetPanelSize.x, Time.Delta * 12f)
                );
            }

            if (
                Opening
                && world.PanelSize.x.AlmostEqual(TargetPanelSize.x, 10f)
                && world.PanelSize.y != TargetPanelSize.y
            )
            {
                world.PanelSize = world.PanelSize.WithY(
                    MathX.Lerp(world.PanelSize.y, TargetPanelSize.y, Time.Delta * 6f)
                );
            }

            if (world.PanelSize == TargetPanelSize)
            {
                Opening = false;
            }
        }

        RefreshPanel();
    }
}