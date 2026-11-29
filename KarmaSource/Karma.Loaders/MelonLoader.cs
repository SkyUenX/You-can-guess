using System;
using System.Reflection;
using MelonLoader;

namespace Karma.Loaders;

public class MelonLoader : MelonMod
{
	private static bool _updateFaulted;

	static MelonLoader()
	{
		AppDomain.CurrentDomain.AssemblyResolve += (object? _, ResolveEventArgs args) =>
		{
			AssemblyName assemblyName = new AssemblyName(args.Name);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (assembly.GetName().Name == assemblyName.Name)
				{
					return assembly;
				}
			}
			return (Assembly?)null;
		};
	}

	public override void OnInitializeMelon()
	{
		KarmaLoader.OnApplicationStart("");
	}

	public override void OnSceneWasLoaded(int buildIndex, string sceneName)
	{
		try
		{
			KarmaLoader.OnSceneWasLoaded(buildIndex, sceneName);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] OnSceneWasLoaded: " + ex.Message);
		}
	}

	public override void OnUpdate()
	{
		try
		{
			KarmaLoader.OnUpdate();
		}
		catch (Exception ex)
		{
			if (!_updateFaulted)
			{
				_updateFaulted = true;
				MelonLogger.Warning("[Karma] OnUpdate faulted (suppressing further): " + ex);
			}
		}
	}

	public override void OnLateUpdate()
	{
		if (!Startup.InitComplete)
		{
			return;
		}
		try
		{
			UpdateHandler.OnLateUpdate();
		}
		catch
		{
		}
	}

	public override void OnApplicationQuit()
	{
		KarmaLoader.OnApplicationQuit();
	}
}
