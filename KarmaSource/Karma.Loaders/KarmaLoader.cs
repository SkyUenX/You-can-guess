using Karma.Core;
using Karma.Modules;

namespace Karma.Loaders;

public class KarmaLoader
{
	public static void OnApplicationStart(string Key)
	{
		Startup.OnApplicationStart(Key);
	}

	public static void OnSceneWasLoaded(int buildIndex, string sceneName)
	{
		if (Startup.InitComplete)
		{
			KarmaLoadingScreen.OnSceneLoaded(sceneName);
			PlayerList.ResetJoins();
			try
			{
				ThirdPerson.SetFirstPerson();
			}
			catch
			{
			}
			SceneLoadHandler.OnSceneWasLoaded(buildIndex);
		}
	}

	public static void OnUpdate()
	{
		Startup.PumpInit();
		if (Startup.InitComplete && !KarmaAuth.Revoked)
		{
			UpdateHandler.OnUpdate();
		}
	}

	public static void OnApplicationQuit()
	{
		QuitHandler.OnApplicationQuit();
	}
}
