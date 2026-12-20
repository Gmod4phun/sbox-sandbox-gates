using Sandbox.UI;

public class TeleportScreenoverlay : PanelComponent
{
    const float FadeOutSeconds = 0.1f;

    [Property]
    public bool Visible { get; set; } = false;

    Panel _overlay;
    float _alpha;
    float _hideAt;

    public void ActivateFor(float duration)
    {
        Visible = true;
        _hideAt = Time.Now + duration;
    }

    protected override void OnDisabled()
    {
        _overlay = null;
    }

    protected override void OnUpdate()
    {
        if (Visible && _hideAt > 0f && Time.Now >= _hideAt)
        {
            Visible = false;
            _hideAt = 0f;
        }

        if (Panel is null || !Panel.IsValid())
            return;

        if (_overlay is null || !_overlay.IsValid() || _overlay.Parent != Panel)
        {
            _overlay = new Panel(Panel);
            _overlay.Style.Position = PositionMode.Absolute;
            _overlay.Style.Width = Length.Percent(100);
            _overlay.Style.Height = Length.Percent(100);
            _overlay.Style.ZIndex = 1;
        }

        // Appears instantly, fades out over FadeOutSeconds.
        _alpha = Visible ? 1f : MathX.Approach(_alpha, 0f, Time.Delta / FadeOutSeconds);
        var shade = Visible ? 1f : 0f;
        _overlay.Style.BackgroundColor = new Color(shade, shade, shade, _alpha);
    }
}
