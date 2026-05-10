using System.Text.Json.Serialization;

public class EHVideoData : Component
{
	[Property, FilePath(Extension = "mp4")]
	public string VideoPath { get; set; }

	[Property, Hide]
	public byte[] VideoBytes { get; set; }

	[Property, ReadOnly, JsonIgnore]
	public int VideoSize => VideoBytes?.Length ?? 0;

	[Button]
	public void LoadVideoBytes()
	{
		try
		{
			VideoBytes = FileSystem.Mounted.ReadAllBytes(VideoPath).ToArray();
			Log.Info($"Loaded video from MOUNTED: {VideoPath}, size: {VideoSize} bytes.");
		}
		catch (Exception ex)
		{
			Log.Error($"Failed to load video from MOUNTED: {VideoPath}: {ex.Message}");
		}
	}

	[Button]
	public void ClearVideoBytes()
	{
		VideoBytes = null;
		Log.Info("Cleared video bytes from memory.");
	}

	[Button]
	public void CreateVideoInDataFolder()
	{
		if (VideoSize < 1)
		{
			Log.Warning("No video bytes to save.");
			return;
		}

		try
		{
			if (FileSystem.Data.FileExists(VideoPath))
			{
				// do nothing if we already exist
				return;
			}

			FileSystem.Data.WriteAllBytes(VideoPath, VideoBytes);
			Log.Info($"Saved video bytes to DATA: {VideoPath}, size: {VideoSize} bytes.");

			var fullPath = FileSystem.Data.GetFullPath(VideoPath);
			Log.Info($"Full path of the saved video: {fullPath}");
		}
		catch (Exception ex)
		{
			Log.Error($"Failed to save video bytes to DATA: {VideoPath}: {ex.Message}");
		}
	}

	[Button]
	public void DeleteVideoFromDataFolder()
	{
		try
		{
			if (FileSystem.Data.FileExists(VideoPath))
			{
				FileSystem.Data.DeleteFile(VideoPath);
				Log.Info($"Deleted video from DATA: {VideoPath}.");
			}
			else
			{
				Log.Info($"File does not exist in DATA: {VideoPath}, nothing to delete.");
			}
		}
		catch (Exception ex)
		{
			Log.Error($"Failed to delete video from DATA: {VideoPath}: {ex.Message}");
		}
	}
}
