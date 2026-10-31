public class RippleController : Component
{
	ComputeShader compute;

	Texture state;

	Texture debugOutput;

	int textureSize = 512;

	[Property, Range(0, 1)]
	float ripplePosX { get; set; } = 0.5f;

	[Property, Range(0, 1)]
	float ripplePosY { get; set; } = 0.5f;

	[Property]
	bool rippleActive { get; set; } = true;

	[Property, Range(0.90f, 0.9999f)]
	float dispersion { get; set; } = 0.99f;

	Material rippleMaterial;
	Texture rippleNormalTexture;

	[Property]
	ModelRenderer rippleRenderer;

	Texture CreateTexture()
	{
		return new Texture2DBuilder()
			.WithSize(textureSize, textureSize)
			.WithFormat(ImageFormat.RGBA16161616F)
			.WithUAVBinding()
			.WithDynamicUsage()
			.Finish();
	}

	protected override void OnStart()
	{
		base.OnStart();

		compute = new ComputeShader("shaders/ripple_compute.shader");
		state = CreateTexture();
		debugOutput = CreateTexture();

		// rippleNormalTexture = new Texture2DBuilder()
		// 	.WithSize(textureSize, textureSize)
		// 	// .WithScreenFormat()
		// 	.WithFormat(ImageFormat.RGBA16161616F)
		// 	.WithDynamicUsage()
		// 	.Finish();

		rippleMaterial = Material.FromShader("shaders/ripple.shader");

		rippleRenderer = Components.Get<ModelRenderer>();
	}

	const float StepTime = 1f / 120f;
	const int MaxStepsPerFrame = 4;

	float accumulator = 0f;

	protected override void OnPreRender()
	{
		base.OnPreRender();

		accumulator += Time.Delta;

		int steps = 0;
		while (accumulator >= StepTime && steps < MaxStepsPerFrame)
		{
			accumulator -= StepTime;
			steps++;

			var mousePos = Mouse.Position / Screen.Height;

			compute.Attributes.Set("State", state);
			compute.Attributes.Set("DebugOutput", debugOutput);
			compute.Attributes.Set("Resolution", (float)textureSize);
			compute.Attributes.Set("RipplePosition", mousePos);
			compute.Attributes.Set("RippleActive", rippleActive);
			compute.Attributes.Set("Dispersion", dispersion);
			compute.Attributes.Set("CurTime", Time.Now);

			compute.Dispatch(textureSize, textureSize, 1);

			// Graphics.CopyTexture(debugOutput, rippleNormalTexture);
		}

		// Drop excess time after hitting the cap to avoid a spiral of death
		if (steps == MaxStepsPerFrame)
			accumulator = 0f;

		rippleRenderer.Attributes.Set("RippleNormal", debugOutput);

		if (rippleRenderer.IsValid())
		{
			// if (rippleRenderer.MaterialOverride != rippleMaterial)
			// {
			// 	rippleRenderer.MaterialOverride = rippleMaterial;
			// }

			if (rippleRenderer.Materials.GetOverride(0) == null)
			{
				rippleRenderer.Materials.SetOverride(0, rippleMaterial);
			}

			if (rippleRenderer.SceneObject.IsValid())
			{
				rippleRenderer.SceneObject.Flags.IsOpaque = false;
				rippleRenderer.SceneObject.Flags.IsTranslucent = true;
			}
		}

		// var h = Screen.Height;
		// DebugOverlay.Texture(debugOutput, new Rect(0, 0, h, h));
	}
}
