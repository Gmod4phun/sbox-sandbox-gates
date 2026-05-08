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
		var worldInput = GetCamera(player).Components.GetOrCreate<WorldInput>();
		worldInput.LeftMouseAction = "use";
		worldInput.RightMouseAction = "use";
	}

	public static void CreateUndo(
		this PlayerController player,
		List<GameObject> objectsToUndo,
		string undoName
	)
	{
		var playerType = TypeLibrary.GetType("Player");
		var undoType = TypeLibrary.GetType("UndoSystem+PlayerStack");
		var createMethod = undoType.GetMethod("Create");
		var undoEntryType = TypeLibrary.GetType("UndoSystem+Entry");
		var addObjectMethod = undoEntryType.GetMethod("Add");

		foreach (var component in player.Components.GetAll())
		{
			if (component.GetType().Name == "Player")
			{
				var undo = playerType.GetProperty("Undo").GetValue(component);
				var undoEntry = createMethod.Invoke(undo);

				foreach (var obj in objectsToUndo)
				{
					addObjectMethod.Invoke(undoEntry, [obj]);
				}

				undoEntryType.SetValue(undoEntry, "Name", undoName);
			}
		}
	}
}
