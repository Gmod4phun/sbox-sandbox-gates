using Sandbox.Rendering;

public class RenderStencil : Component
{
	[Property]
	public ModelRenderer Renderer => Components.Get<ModelRenderer>();

	[Property]
	public GameObject ClipPlaneOrigin { get; set; }

	[Property]
	public bool InvertNormal { get; set; } = false;

	[Button]
	public void AddToChildrenRecursiveBtn()
	{
		AddToChildrenRecursive(this);
	}

	Material matCullFar = Material.FromShader("shaders/model_clipping/stencil_cull_far.shader");
	Material matMaskNear = Material.FromShader("shaders/model_clipping/stencil_mask_near.shader");
	Material matCullNear = Material.FromShader("shaders/model_clipping/stencil_cull_near.shader");
	Material matClear = Material.FromShader("shaders/model_clipping/stencil_clear.shader");

	CommandList _cmdListBefore = new();
	CommandList _cmdListAfter = new();

	protected override void OnStart()
	{
		base.OnStart();

		if (!Renderer.IsValid())
		{
			Log.Warning("Renderer is not set for RenderStencil component.");
			return;
		}

		Renderer.ExecuteBefore = _cmdListBefore;
		Renderer.ExecuteAfter = _cmdListAfter;
	}

	protected override void OnPreRender()
	{
		base.OnPreRender();

		if (matCullFar == null || matMaskNear == null || matCullNear == null || matClear == null)
		{
			return;
		}

		_cmdListBefore.Reset();
		_cmdListAfter.Reset();

		if (!ClipPlaneOrigin.IsValid())
		{
			return;
		}

		if (!Renderer.IsValid())
		{
			return;
		}

		var normal = ClipPlaneOrigin.WorldTransform.Forward;
		var point = ClipPlaneOrigin.WorldTransform.Position;

		if (InvertNormal)
		{
			normal = -normal;
		}

		var activeCamera = Scene.Camera;
		if (!activeCamera.IsValid())
		{
			return;
		}

		_cmdListBefore.Attributes.Set("ClipPlaneNormal", normal);
		_cmdListBefore.Attributes.Set("ClipPlanePoint", point);

		// calc if we are behind or before the plane based on camera position
		var isCameraInFront = Vector3.Dot(activeCamera.WorldTransform.Position - point, normal) > 0;

		if (isCameraInFront)
		{
			DrawRenderersCullFar();
		}
		else
		{
			DrawRenderersCullNear();
		}
	}

	void DrawRenderersCullNear()
	{
		// first pass defines the area where the model will be invisible
		_cmdListBefore.DrawRenderer(Renderer, new RendererSetup() { Material = matCullNear });

		// now the model is rendered automatically, masked by the first pass

		// stencil is cleared here to avoid affecting other stuff
		_cmdListAfter.DrawRenderer(Renderer, new RendererSetup() { Material = matClear });
	}

	void DrawRenderersCullFar()
	{
		// first pass defines the area where the model will be visible
		_cmdListBefore.DrawRenderer(Renderer, new RendererSetup() { Material = matMaskNear });

		// second pass inverts that area, defining the area where the model will be invisible
		_cmdListBefore.DrawRenderer(Renderer, new RendererSetup() { Material = matCullFar });

		// now the model is rendered automatically, masked by the second pass

		// stencil is cleared here to avoid affecting other stuff
		_cmdListAfter.DrawRenderer(Renderer, new RendererSetup() { Material = matClear });
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();

		Renderer?.ExecuteBefore = null;
		Renderer?.ExecuteAfter = null;

		_cmdListBefore.Reset();
		_cmdListAfter.Reset();
	}

	public static void AddToChildrenRecursive(RenderStencil parent)
	{
		var childRenderers = parent.Components.GetAll<ModelRenderer>(
			FindMode.EverythingInDescendants
		);
		foreach (var renderer in childRenderers)
		{
			var newComponent = renderer.GameObject.Components.GetOrCreate<RenderStencil>();
			newComponent.ClipPlaneOrigin = parent.ClipPlaneOrigin;
			newComponent.InvertNormal = parent.InvertNormal;
		}
	}
}
