using Sandbox.Panels;

public class MultiSpawner : Component
{
	protected override void OnStart()
	{
		if (IsProxy)
			return;

		var hudObj = Scene.GetAllObjects(true).FirstOrDefault(x => x.Name == "Hud");
		if (!hudObj.IsValid())
			return;

		var spawner = hudObj.Components.GetOrCreate<MultiSpawnerSelection>();
		spawner.SpawnPosition = WorldPosition;
		spawner.SpawnRotation = WorldRotation;

		FindOwnableConnection(spawner);
		InitializeEHVideo();

		DestroyGameObject();
	}

	private void FindOwnableConnection(MultiSpawnerSelection spawner)
	{
		// tries to find the Ownable component on the object get the connection
		foreach (var c in GameObject.Components.GetAll())
		{
			if (c.GetType().Name == "Ownable")
			{
				var desc = TypeLibrary.GetType("Ownable");
				if (desc == null)
					return;

				var method = desc.GetProperty("Owner");
				if (method == null)
					return;

				var connection = method.GetValue(c) as Connection;
				spawner.Connection = connection;
			}
		}
	}

	private void InitializeEHVideo()
	{
		var ehVideoData = Components.Get<EHVideoData>(FindMode.EverythingInSelfAndChildren);

		if (ehVideoData == null)
		{
			Log.Warning("No EHVideoData component found, skipping video initialization.");
			return;
		}

		ehVideoData.CreateVideoInDataFolder();
	}
}
