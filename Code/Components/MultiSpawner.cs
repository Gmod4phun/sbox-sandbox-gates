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
		if (GameObject.Components.TryGet<Ownable>(out var ownable))
		{
			spawner.Connection = ownable.Owner;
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
