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

		DestroyGameObject();
	}
}
