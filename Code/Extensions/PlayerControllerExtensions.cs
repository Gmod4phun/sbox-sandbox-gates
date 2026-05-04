using Sandbox.Panels;

public static class PlayerControllerExtensions
{
	public static void ActivateTeleportScreenOverlay(this PlayerController player, float duration)
	{
		var hudObj = player.Scene.GetAllObjects(true).FirstOrDefault(x => x.Name == "Hud");
		if (!hudObj.IsValid())
			return;

		var overlay = hudObj.Components.GetOrCreate<TeleportScreenoverlay>();
		overlay.ActivateFor(duration);
	}

	public static CameraComponent GetCamera(this PlayerController player)
	{
		return Game.ActiveScene.Camera;
	}

	public static bool IsHoveringWorldPanel(this PlayerController player)
	{
		var worldInput = player.Components.Get<WorldInput>(FindMode.InDescendants);
		return worldInput?.Hovered.IsValid() ?? false;
	}

	public static void EnsureWorldInput(this PlayerController player)
	{
		GetCamera(player).Components.GetOrCreate<WorldInput>();
	}
}
