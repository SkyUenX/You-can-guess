using System.Collections.Generic;
using System.IO;

namespace Karma.Core;

internal class Files
{
	public static string AvatarsFile = Directories.History + "\\Avatars.txt";

	public static string AvatarsBlacklistFile = Directories.AvatarsPath + "\\Blacklist.txt";

	public static string AvatarsWhitelistFile = Directories.AvatarsPath + "\\Whitelist.txt";

	public static string InstancesFile = Directories.History + "\\Instances.txt";

	public static string PlayersFile = Directories.History + "\\Players.txt";

	public static string ModerationsFile = Directories.History + "\\Moderations.txt";

	public static void Initialize()
	{
		Logger.Log("Checking files...", Logger.Type.Debug);
		foreach (string item in new List<string> { InstancesFile, PlayersFile, AvatarsFile, AvatarsBlacklistFile, AvatarsWhitelistFile, ModerationsFile })
		{
			if (!File.Exists(item))
			{
				File.Create(item);
				Logger.Log("Created missing file at " + item, Logger.Type.Warn);
			}
		}
		Logger.Log("Done.", Logger.Type.Debug);
		ConfigFile.Initialize();
	}
}
