public static class ConnectionExtensions
{
	// var playerController = Scene.Components.GetAll<PlayerController>().Where(x=> x.Network.Owner == Connection).FirstOrDefault();

	public static PlayerController GetPlayerController(this Connection connection)
	{
		return Game
			.ActiveScene.Components.GetAll<PlayerController>()
			.FirstOrDefault(x => x.Network.Owner == connection);
	}
}
