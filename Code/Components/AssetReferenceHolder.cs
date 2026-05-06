public class AssetReferenceHolder : Component
{
	[FontName]
	[Property]
	public string FontName { get; set; }

	[Property]
	public List<PrefabFile> Prefabs { get; set; } = new List<PrefabFile>();
}
