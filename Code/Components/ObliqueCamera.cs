public class ObliqueCamera : Component
{
	[Property]
	public CameraComponent MainPlayerCamera { get; set; }

	[Property]
	public CameraComponent Camera { get; set; }

	[Property]
	public GameObject Target { get; set; }

	// public SkinnedModelRenderer skinnedModelRenderer { get; set; }

	protected override void OnEnabled()
	{
		base.OnEnabled();

		if (!MainPlayerCamera.IsValid())
		{
			Log.Warning("MainPlayerCamera is not set for ObliqueCamera component.");
			return;
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();

		if (!MainPlayerCamera.IsValid() || !Camera.IsValid() || !Target.IsValid())
			return;

		var normal = Target.WorldRotation.Forward;
		var pos = Target.WorldPosition + normal * 1f;

		var plane = new Plane(pos, -normal);

		var newMatrix = Camera.CalculateObliqueMatrix(plane);

		Camera.ZFar = MainPlayerCamera.ZFar;
		Camera.ZNear = MainPlayerCamera.ZNear;
		Camera.FovAxis = MainPlayerCamera.FovAxis;
		Camera.FieldOfView = MainPlayerCamera.FieldOfView;

		var isLookingFromBehind = Vector3.Dot(Camera.WorldPosition - pos, normal);

		// Log.Info($"Looking from behind: {isLookingFromBehind}");

		// Log.Info($"Is looking from behind: {isLookingFromBehind}");

		Camera.CustomProjectionMatrix = isLookingFromBehind > -2 ? null : newMatrix;
		// Camera.UpdateSceneCamera
	}
}
