using System.Collections.ObjectModel;
using Sandbox.Rendering;

public class FakeClipPlane : Component
{
	[Property]
	public ObservableCollection<ModelRenderer> Renderers { get; } = [];

	[Property]
	public GameObject ClipPlaneOrigin { get; set; }

	[Property]
	public bool InvertNormal { get; set; } = false;

	[Button]
	public void AddToChildrenRecursiveBtn()
	{
		AddToChildrenRecursive(this);
	}

	[Button]
	public void Test()
	{
		// add all existing renderers to the list
		foreach (
			var renderer in Scene.Components.GetAll<ModelRenderer>(FindMode.EverythingInDescendants)
		)
		{
			// if (renderer.GameObject.Name.Contains("gate"))
			// {
			Renderers.Add(renderer);
			// }
		}
	}

	Material matCullFar = Material.FromShader("shaders/model_clipping/stencil_cull_far.shader");
	Material matMaskNear = Material.FromShader("shaders/model_clipping/stencil_mask_near.shader");
	Material matCullNear = Material.FromShader("shaders/model_clipping/stencil_cull_near.shader");
	Material matClear = Material.FromShader("shaders/model_clipping/stencil_clear.shader");

	protected override void OnStart()
	{
		base.OnStart();

		ClipPlaneOrigin = GameObject;

		Renderers.CollectionChanged += (sender, args) =>
		{
			if (args.NewItems != null)
			{
				foreach (ModelRenderer renderer in args.NewItems)
				{
					AddRenderer(renderer);
				}
			}

			if (args.OldItems != null)
			{
				foreach (ModelRenderer renderer in args.OldItems)
				{
					RemoveRenderer(renderer);
				}
			}
		};
	}

	static void AddRenderer(ModelRenderer renderer)
	{
		if (!renderer.IsValid())
			return;

		renderer.ExecuteBefore = new CommandList();
		renderer.ExecuteAfter = new CommandList();
	}

	static void RemoveRenderer(ModelRenderer renderer)
	{
		if (!renderer.IsValid())
			return;

		renderer.ExecuteBefore = null;
		renderer.ExecuteAfter = null;
	}

	void RemoveAllRenderers()
	{
		foreach (var renderer in Renderers)
		{
			RemoveRenderer(renderer);
		}

		Renderers.Clear();
	}

	protected override void OnPreRender()
	{
		base.OnPreRender();

		if (matCullFar == null || matMaskNear == null || matCullNear == null || matClear == null)
		{
			return;
		}

		if (!ClipPlaneOrigin.IsValid())
		{
			return;
		}

		if (Renderers.Count == 0)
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

		foreach (var renderer in Renderers)
		{
			if (
				!renderer.IsValid()
				|| renderer.ExecuteBefore == null
				|| renderer.ExecuteAfter == null
			)
				continue;

			renderer.ExecuteBefore.Reset();
			renderer.ExecuteAfter.Reset();

			renderer.ExecuteBefore.Attributes.Set("ClipPlaneNormal", normal);
			renderer.ExecuteBefore.Attributes.Set("ClipPlanePoint", point);
		}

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
		foreach (var renderer in Renderers)
		{
			if (
				!renderer.IsValid()
				|| renderer.ExecuteBefore == null
				|| renderer.ExecuteAfter == null
			)
				continue;

			// first pass defines the area where the model will be invisible
			renderer.ExecuteBefore.DrawRenderer(
				renderer,
				new RendererSetup() { Material = matCullNear }
			);

			// now the model is rendered automatically, masked by the first pass

			// stencil is cleared here to avoid affecting other stuff
			renderer.ExecuteAfter.DrawRenderer(
				renderer,
				new RendererSetup() { Material = matClear }
			);
		}
	}

	void DrawRenderersCullFar()
	{
		foreach (var renderer in Renderers)
		{
			if (
				!renderer.IsValid()
				|| renderer.ExecuteBefore == null
				|| renderer.ExecuteAfter == null
			)
				continue;

			// first pass defines the area where the model will be visible
			renderer.ExecuteBefore.DrawRenderer(
				renderer,
				new RendererSetup() { Material = matMaskNear }
			);

			// second pass inverts that area, defining the area where the model will be invisible
			renderer.ExecuteBefore.DrawRenderer(
				renderer,
				new RendererSetup() { Material = matCullFar }
			);

			// now the model is rendered automatically, masked by the second pass

			// stencil is cleared here to avoid affecting other stuff
			renderer.ExecuteAfter.DrawRenderer(
				renderer,
				new RendererSetup() { Material = matClear }
			);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();

		RemoveAllRenderers();
	}

	public static void AddToChildrenRecursive(FakeClipPlane parent)
	{
		var childRenderers = parent.Components.GetAll<ModelRenderer>(
			FindMode.EverythingInDescendants
		);

		foreach (var renderer in childRenderers)
		{
			var newComponent = renderer.GameObject.Components.GetOrCreate<FakeClipPlane>();
			newComponent.ClipPlaneOrigin = parent.ClipPlaneOrigin;
			newComponent.InvertNormal = parent.InvertNormal;
		}
	}
}
