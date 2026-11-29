using System.IO;
using MelonLoader;

namespace Karma.Core;

internal class ConfigFile
{
	public static string ConfigPath = Directories.KarmaPath + "\\Config.ini";

	public static IniFile File;

	public static void Initialize()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		Logger.Log("Checking config...", Logger.Type.Debug);
		if (System.IO.File.Exists(ConfigPath))
		{
			File = new IniFile(ConfigPath);
			return;
		}
		System.IO.File.Create(ConfigPath);
		File = new IniFile(ConfigPath);
		Logger.Log("Created config at " + ConfigPath, Logger.Type.Warn);
		Logger.Log("Setting default settings for Karma...", Logger.Type.Debug);
		Logger.Log("Done.", Logger.Type.Debug);
	}
}
