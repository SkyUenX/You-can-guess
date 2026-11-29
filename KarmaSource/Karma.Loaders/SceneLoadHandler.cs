using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Karma.Core;
using Karma.Exploits;
using Karma.Extensions;
using Karma.Menus;
using Karma.Modules;
using Karma.Modules.Rotator;
using UnityEngine;

namespace Karma.Loaders;

internal class SceneLoadHandler
{
	public static void OnSceneWasLoaded(int buildIndex)
	{
		BlackBox.Enter("SceneLoad " + buildIndex);
		try
		{
			Loaded(buildIndex);
		}
		finally
		{
			BlackBox.Exit();
		}
	}

	private static void Loaded(int buildIndex)
	{
		World.Epoch++;
		PlayerWatcher.OnSceneLoaded();
		EventLogs.OnSceneLoaded();
		PlayerUser.OnSceneLoaded();
		HighlightESP.OnSceneLoaded();
		PrisonEscapeGame.OnSceneLoaded();
		Murder4Extras.OnSceneLoaded();
		BlackoutGame.OnSceneLoaded();
		BreakNHaul.OnSceneLoaded();
		WorldHostGame.OnSceneLoaded();
		LimbGrabber.OnSceneLoaded();
		HandPointer.OnSceneLoaded();
		LocoAnim.OnWorldChanged();
		RotatorModule.OnSceneLoaded();
		PlayerPickup.OnSceneLoaded();
		ColliderFit.OnSceneLoaded();
		FindTheNeedle.OnSceneLoaded();
		LoadingMusics.ShuffleMusic();
		if (buildIndex != -1)
		{
			return;
		}
		Logger.Log("New scene loaded", Logger.Type.Debug);
		try
		{
			WorldUtils.AllPickups = WorldUtils.FindAllPickups();
		}
		catch
		{
			WorldUtils.AllPickups = new List<GameObject>();
		}
		try
		{
			WorldUtils.PickupsSDK2 = WorldUtils.FindPickupsSDK2();
		}
		catch
		{
		}
		try
		{
			WorldUtils.PickupsSDK3 = WorldUtils.FindPickupsSDK3();
		}
		catch
		{
		}
		try
		{
			WorldUtils.PickupsSync = WorldUtils.FindObjectSyncs();
		}
		catch
		{
		}
		try
		{
			WorldUtils.Triggers = WorldUtils.FindTriggers();
		}
		catch
		{
		}
		try
		{
			WorldUtils.UdonBehaviours = WorldUtils.FindUdonBehaviours();
		}
		catch
		{
		}
		try
		{
			WorldUtils.PhotonViews = WorldUtils.FindPhotonViews();
		}
		catch
		{
		}
		try
		{
			WorldUtils.FindPens();
		}
		catch
		{
		}
		try
		{
			if (Config.ClippingFix)
			{
				WorldUtils.FixNearClipping();
			}
		}
		catch
		{
		}
		try
		{
			if (Config.HidePickups && WorldUtils.AllPickups != null)
			{
				foreach (GameObject allPickup in WorldUtils.AllPickups)
				{
					if ((Object)(object)allPickup != (Object)null && ((Il2CppObjectBase)allPickup).Pointer != IntPtr.Zero)
					{
						allPickup.SetActive(false);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			if (Config.InfiniteRange)
			{
				Karma.Exploits.Exploits.SetInfinitePickupRange(enabled: true);
			}
		}
		catch
		{
		}
		try
		{
			HighlightESP.HighlightPickups(Config.PickupsEsp);
		}
		catch
		{
		}
		try
		{
			HighlightESP.HighlightTriggers(Config.TriggersEsp);
		}
		catch
		{
		}
		try
		{
			KarmaWings.OnLoaded();
		}
		catch
		{
		}
		try
		{
			KarmaInteract.OnLoaded();
		}
		catch
		{
		}
		try
		{
			Murder4.DisableAll();
		}
		catch
		{
		}
		try
		{
			Murder4Interact.Refresh();
		}
		catch
		{
		}
		try
		{
			PrisonEscapeInteract.Refresh();
		}
		catch
		{
		}
		try
		{
			DeflectInteract.Refresh();
		}
		catch
		{
		}
		try
		{
			InstancesHistory.OnLoaded();
		}
		catch
		{
		}
		PlayerExtensions.TotalPlayers = 0;
	}
}
