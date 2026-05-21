using Sandbox.Rendering;

public class RenderStencil : Component
{
	[Property]
	public ModelRenderer Renderer => Components.Get<ModelRenderer>();

	Material stencilMat = Material.Load("materials/stencil_mask.vmat");
	Material stencilClearMat = Material.Load("materials/stencil_mask_clear.vmat");
	Material stencilWrite2Mat = Material.Load("materials/stencil_write_2.vmat");

	[Property]
	public GameObject ClipPlaneOrigin { get; set; }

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

		ClipPlaneOrigin = Scene
			.GetAllObjects(true)
			.FirstOrDefault(x => x.Name == "stargatepegasus");

		Renderer.ExecuteBefore = _cmdListBefore;
		Renderer.ExecuteAfter = _cmdListAfter;
	}

	protected override void OnPreRender()
	{
		base.OnPreRender();

		if (stencilMat == null || stencilClearMat == null)
		{
			return;
		}

		Renderer.SceneObject.RenderingEnabled = true;

		_cmdListBefore.Reset();
		_cmdListAfter.Reset();

		if (!ClipPlaneOrigin.IsValid())
		{
			return;
		}

		var normal = ClipPlaneOrigin.WorldTransform.Backward;
		var point = ClipPlaneOrigin.WorldTransform.Position + normal * 1f;

		stencilMat.Set("g_vClipPlaneNormal", normal);
		stencilMat.Set("g_vClipPlanePoint", point);
		stencilClearMat.Set("g_vClipPlaneNormal", normal);
		stencilClearMat.Set("g_vClipPlanePoint", point);
		stencilWrite2Mat.Set("g_vClipPlaneNormal", normal);
		stencilWrite2Mat.Set("g_vClipPlanePoint", point);

		var activeCamera = Scene.Camera;

		if (!activeCamera.IsValid())
		{
			return;
		}

		// calc if we are behind or before the plane based on camera position
		var isCameraInFront = Vector3.Dot(activeCamera.WorldTransform.Position - point, normal) > 0;

		// if (isCameraInFront)
		{
			RenderFromFront();
		}
	}

	void RenderFromFront()
	{
		// first pass defines the area where the model will be visible
		_cmdListBefore.DrawRenderer(Renderer, new RendererSetup() { Material = stencilWrite2Mat, });

		// second pass inverts that area, defining the area where the model will be invisible
		_cmdListBefore.DrawRenderer(Renderer, new RendererSetup() { Material = stencilMat, });

		// now the model is rendered automatically, masked by the second pass

		// stencil is cleared here to avoid affecting other stuff
		_cmdListAfter.DrawRenderer(Renderer, new RendererSetup() { Material = stencilClearMat });

		using (Gizmo.ObjectScope(GameObject, Scene.Transform.World))
		{
			Gizmo.Draw.IgnoreDepth = true;

			var start = WorldTransform.Position;
			Gizmo.Draw.Arrow(start, start + ClipPlaneOrigin.WorldTransform.Backward * 64f);
		}
	}
}
