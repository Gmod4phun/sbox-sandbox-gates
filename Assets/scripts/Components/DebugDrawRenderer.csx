using Sandbox.Rendering;

public class DebugDrawRenderer : Component
{
	[Property]
	public ModelRenderer Renderer { get; set; }

	Material matDebug = Material.FromShader("shaders/model_clipping/debug.shader");

	protected override void OnStart()
	{
		base.OnStart();

		Renderer = Components.Get<ModelRenderer>();

		Renderer.ExecuteBefore = new CommandList();
		Renderer.ExecuteAfter = new CommandList();
	}

	protected override void OnPreRender()
	{
		base.OnPreRender();

		if (matDebug == null)
		{
			return;
		}

		if (!Renderer.IsValid() || Renderer.ExecuteBefore == null || Renderer.ExecuteAfter == null)
		{
			return;
		}

		Renderer.ExecuteBefore.Reset();
		Renderer.ExecuteAfter.Reset();

		var newTransform = WorldTransform.WithPosition(WorldTransform.Position + Vector3.Up * 32f);

		Renderer.ExecuteAfter.DrawRenderer(
			Renderer,
			new RendererSetup() { Material = matDebug, Transform = newTransform }
		);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();

		Renderer?.ExecuteBefore = null;
		Renderer?.ExecuteAfter = null;
	}
}
