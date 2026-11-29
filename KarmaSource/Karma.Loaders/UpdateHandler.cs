using System;
using System.Collections.Generic;
using System.Diagnostics;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Karma.Api;
using Karma.ColorApi;
using Karma.Console;
using Karma.Core;
using Karma.Exploits;
using Karma.Extensions;
using Karma.Mcp;
using Karma.Menus;
using Karma.Modules;
using Karma.Modules.Rotator;
using Karma.Patches;
using MelonLoader;
using UnityEngine;

namespace Karma.Loaders;

internal class UpdateHandler
{
	private static float _nextSecond = 1f;

	private static int _frameRate = -1;

	private static readonly HashSet<string> _failed = new HashSet<string>();

	private static int _f;

	private static void Every(string name, Action job)
	{
		long timestamp = Stopwatch.GetTimestamp();
		BlackBox.Enter(name);
		try
		{
			job();
		}
		catch (Exception ex)
		{
			if (_failed.Add(name))
			{
				MelonLogger.Warning($"[Karma] {name} failed (further failures hidden): {ex.GetType().Name}: {ex.Message}");
			}
		}
		finally
		{
			BlackBox.Exit();
		}
		Perf.Add(name, Stopwatch.GetTimestamp() - timestamp);
	}

	private static void EveryN(string name, int n, int phase, Action job)
	{
		if ((_f + phase) % n == 0)
		{
			Every(name, job);
		}
	}

	public static void OnUpdate()
	{
		Perf.Frame();
		BlackBox.FrameStart();
		_f++;
		Every("VRMApi.Flush", VRMApi.FlushCallback);
		Every("UrlResolver.Flush", UrlResolver.FlushCallback);
		Every("Mcp.Pump", () =>
		{
			KarmaMcp.Pump();
		});
		Every("VRConsole.Pump", VRConsole.Pump);
		Every("KarmaLoadingScreen", () =>
		{
			KarmaLoadingScreen.OnUpdate();
		});
		Every("WingMenu.Tick", () =>
		{
			WingMenu.Tick();
		});
		Every("PlayerWatcher.Tick", () =>
		{
			PlayerWatcher.Tick();
		});
		EveryN("EventLogs.Tick", 2, 1, EventLogs.Tick);
		Every("Nameplates.Tick", Nameplates.Tick);
		Every("NameplateSpeaking.Tick", NameplateSpeaking.Tick);
		Every("MediaTick", () =>
		{
			KarmaUI.MediaTick();
		});
		Every("MediaChatbox.Tick", MediaChatbox.Tick);
		Every("ChatboxVideo.Tick", ChatboxVideo.Tick);
		Every("AvatarView.Tick", () =>
		{
			AvatarView.Tick();
		});
		EveryN("QmTheme.Tick", 3, 0, () =>
		{
			QmTheme.Tick();
		});
		EveryN("GlowTheme.OnUpdate", 2, 0, GlowTheme.OnUpdate);
		EveryN("MenuGlow.OnUpdate", 2, 1, MenuGlow.OnUpdate);
		Every("MenuBackground.OnUpdate", MenuBackground.OnUpdate);
		Every("KarmaUI.HideThankYou", () =>
		{
			KarmaUI.HideThankYou();
		});
		Every("KarmaMic.Tick", () =>
		{
			KarmaMic.Tick();
		});
		Every("HighlightPool.Tick", HighlightPool.TickAll);
		Every("SkeletonESP.Update", SkeletonESP.Update);
		Every("Movement.Update", () =>
		{
			Movement.Update();
		});
		Every("Freecam.Update", Freecam.Update);
		Every("Keybinds.Update", () =>
		{
			Keybinds.Update();
		});
		Every("PatreonExploit.Update", () =>
		{
			PatreonExploit.Update();
		});
		Every("Murder4Game.Update", () =>
		{
			Murder4Game.Update();
		});
		Every("Murder4Extras.Update", Murder4Extras.Update);
		Every("PrisonEscapeGame.Update", PrisonEscapeGame.Update);
		Every("BlackoutGame.Update", BlackoutGame.Update);
		Every("BreakNHaul.Update", BreakNHaul.Update);
		Every("FishLoop.Update", FishLoop.Update);
		Every("FishAuto.Update", FishAuto.Update);
		Every("PixelGun.Update", PixelGun.Update);
		Every("Deflect.Update", Deflect.Update);
		Every("GrowGarden.Update", GrowGarden.Update);
		Every("CratesGame.Update", CratesGame.Update);
		Every("VoxelCraft.Update", VoxelCraft.Update);
		Every("FindTheNeedle.Esp", FindTheNeedle.UpdateEsp);
		Every("WorldHostGame.Update", WorldHostGame.Update);
		Every("LimbGrabber.Update", LimbGrabber.Update);
		Every("HandPointer.Update", HandPointer.Update);
		Every("PlayerRotator.Update", RotatorModule.OnUpdate);
		Every("LocoAnim.Tick", LocoAnim.Tick);
		Every("ColliderFit.Update", ColliderFit.Update);
		Every("PlayerPickup.Update", PlayerPickup.Update);
		Every("Music.Tick", Music.Tick);
		EveryN("KarmaWatermark.Update", 2, 0, KarmaWatermark.Update);
		Every("KarmaMediaPanel.Update", KarmaMediaPanel.Update);
		Every("ItemOrbit.Update", ItemOrbit.Update);
		Every("PortalHalo.Update", PortalHalo.Update);
		Every("PlayerOrbit.Update", PlayerOrbit.Update);
		Every("Lovense.Update", Lovense.Update);
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime >= _nextSecond)
		{
			_nextSecond = unscaledTime + 1f;
			Every("KarmaUI.UpdateClock", () =>
			{
				KarmaUI.UpdateClock();
			});
			Every("MainMenuFavorites.Tick", MainMenuFavorites.Tick);
			Every("KarmaDiscord.Tick", KarmaDiscord.Tick);
			Every("WorldPickups.Tick", WorldPickups.Tick);
			Every("AudioSpy.Tick", AudioSpy.Tick);
			Every("LazyHooks", HarmonyPatches.TickLazyHooks);
			Every("SelectedUser.Tick", () =>
			{
				SelectedUser.Tick();
			});
			Every("SelectedAvatarMenu.Tick", () =>
			{
				SelectedAvatarMenu.Tick();
			});
			Every("AvatarDistanceHider.Update", () =>
			{
				AvatarDistanceHider.Update();
			});
			Every("CurrentAvatar.Refresh", () =>
			{
				CurrentAvatar.Refresh();
			});
			Every("PlayerList.Refresh", () =>
			{
				PlayerList.Refresh();
			});
			Every("AntiCrash.Update", () =>
			{
				AntiCrash.Update();
			});
			Every("PlayerInformation.Refresh", () =>
			{
				PlayerInformation.Refresh();
			});
			Every("PlayerExploits.Refresh", () =>
			{
				PlayerExploits.Refresh();
			});
			Every("PlayerInteract.Refresh", () =>
			{
				PlayerInteract.Refresh();
			});
			Every("KarmaInteract.Refresh", () =>
			{
				KarmaInteract.Refresh();
			});
			Every("RoomInformation.Refresh", () =>
			{
				RoomInformation.Refresh();
			});
			Every("RoomExploits.Refresh", () =>
			{
				RoomExploits.Refresh();
			});
			Every("WorldButtons.Refresh", KarmaMenus.RefreshWorldButtons);
		}
		if (Config.HideAvatar)
		{
			Every("HideAvatar", HideOwnAvatar);
		}
		int num;
		if (Application.isFocused)
		{
			num = (Config.UnlimitedFPS ? 244 : 90);
		}
		else
		{
			num = 20;
		}
		if (num != _frameRate)
		{
			_frameRate = num;
			Application.targetFrameRate = num;
		}
	}

	public static void OnLateUpdate()
	{
		Every("LimbGrabber.LateUpdate", LimbGrabber.LateUpdate);
		Every("HandPointer.LateUpdate", HandPointer.LateUpdate);
		Every("PlayerRotator.LateUpdate", RotatorModule.OnLateUpdate);
		Every("LocoAnim.LateTick", LocoAnim.LateTick);
	}

	private static void HideOwnAvatar()
	{
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if ((Object)(object)field_Internal_Static_VRCPlayer_ == (Object)null || ((Il2CppObjectBase)field_Internal_Static_VRCPlayer_).Pointer == IntPtr.Zero)
		{
			return;
		}
		VRCAvatarManager avatarManager = field_Internal_Static_VRCPlayer_.GetAvatarManager();
		if (!((Object)(object)avatarManager == (Object)null) && !(((Il2CppObjectBase)avatarManager).Pointer == IntPtr.Zero))
		{
			GameObject gameObject = ((Component)avatarManager).gameObject;
			if ((Object)(object)gameObject != (Object)null && ((Il2CppObjectBase)gameObject).Pointer != IntPtr.Zero && gameObject.activeSelf)
			{
				gameObject.SetActive(false);
			}
		}
	}
}
