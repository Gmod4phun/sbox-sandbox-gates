using Sandbox.Panels;

public static class PlayerControllerExtensions
{
    public static void ActivateTeleportScreenOverlay(PlayerController player, float duration)
    {
        var hudObj = player.Scene.GetAllObjects(true).FirstOrDefault(x => x.Name == "Hud");
        if (!hudObj.IsValid())
            return;

        var overlay = hudObj.Components.GetOrCreate<TeleportScreenoverlay>();
        overlay.ActivateFor(duration);
    }

    public static CameraComponent GetCamera(PlayerController player)
    {
        return Game.ActiveScene.Camera;
    }

    public static bool IsHoveringWorldPanel(PlayerController player)
    {
        var worldInput = player.Components.Get<WorldInput>(FindMode.InDescendants);
        return worldInput?.Hovered.IsValid() ?? false;
    }

    public static void EnsureWorldInput(PlayerController player)
    {
        var worldInput = GetCamera(player).Components.GetOrCreate<WorldInput>();
        worldInput.LeftMouseAction = "use";
        worldInput.RightMouseAction = "use";
    }

    // public static void CreateUndo(
    // 	this PlayerController player,
    // 	List<GameObject> objectsToUndo,
    // 	string undoName
    // )
    // {
    // 	if (player.Components.TryGet<Player>(out var playerComponent))
    // 	{
    // 		var undoEntry = playerComponent.Undo.Create();

    // 		foreach (var obj in objectsToUndo)
    // 		{
    // 			undoEntry.Add(obj);
    // 		}

    // 		undoEntry.Name = undoName;
    // 	}
    // }
}
