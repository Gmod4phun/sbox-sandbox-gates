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

	TimeSince lastUpdate = 0;

	protected override void OnPreRender()
	{
		base.OnPreRender();

		var shouldUpdate = lastUpdate > 0.00625f;
		if (shouldUpdate)
		{
			lastUpdate = 0;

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
		}

		// var h = Screen.Height;
		// DebugOverlay.Texture(debugOutput, new Rect(0, 0, h, h));
	}
}
