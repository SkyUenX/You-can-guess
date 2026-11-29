using System.Collections.Generic;
using System.IO;

namespace Karma.Core;

internal class Directories
{
	public static string KarmaPath = Directory.GetCurrentDirectory() + "\\Karma";

	public static string AvatarsPath = KarmaPath + "\\Avatars";

	public static string History = KarmaPath + "\\History";

	public static string Musics = KarmaPath + "\\Musics";

	public static string LoadingScreen = KarmaPath + "\\LoadingScreen";

	public static void Initialize()
	{
		Logger.Log("Checking directories...", Logger.Type.Debug);
		foreach (string item in new List<string> { KarmaPath, AvatarsPath, History, Musics, LoadingScreen })
		{
			if (!Directory.Exists(item))
			{
				Directory.CreateDirectory(item);
				Logger.Log("Created missing directory at " + item, Logger.Type.Warn);
			}
		}
		Logger.Log("Done.", Logger.Type.Debug);
		Files.Initialize();
		ConfigFile.Initialize();
	}
}
