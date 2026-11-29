using System;
using System.Collections;
using Karma.Api;
using Karma.Console;
using Karma.Core;
using Karma.Menus;
using Karma.Modules;
using MelonLoader;
using UnityEngine;

namespace Karma.Loaders;

internal class Menu
{
	public static IEnumerator Initialize()
	{
		while ((Object)(object)GameObject.Find("UserInterface/Canvas_QuickMenu(Clone)") == (Object)null)
		{
			yield return null;
		}
		Logger.Log("Creating menus....", Logger.Type.Debug);
		if (Config.PhotonBots)
		{
			Step("PhotonBotsWing", PhotonBotsWing.Initialize);
			Step("PhotonBots", PhotonBots.Initialize);
			Step("PhotonMovements", PhotonMovements.Initialize);
			Step("PhotonExploitsGeneral", PhotonExploitsGeneral.Initialize);
			Step("PhotonExploits1", PhotonExploits1.Initialize);
			Step("PhotonExploits6", PhotonExploits6.Initialize);
			Step("PhotonExploits7", PhotonExploits7.Initialize);
			Step("PhotonExploits9", PhotonExploits9.Initialize);
			Step("PhotonMediaPlayer", PhotonMediaPlayer.Initialize);
			Step("PhotonAnimations", PhotonAnimations.Initialize);
			Step("PhotonDebug", PhotonDebug.Initialize);
			Step("PhotonInteract", PhotonInteract.Initialize);
		}
		Step("KarmaMenus", KarmaMenus.Initialize);
		Step("AvatarFavorites.BuildPage", AvatarFavorites.BuildPage);
		Step("KarmaWings", KarmaWings.Initialize);
		Step("KarmaInteract", KarmaInteract.Initialize);
		Step("PlayerInteract", PlayerInteract.Initialize);
		Step("PlayerGeneral", PlayerGeneral.Initialize);
		Step("PlayerExploits", PlayerExploits.Initialize);
		Step("PlayerSpoofers", PlayerSpoofers.Initialize);
		Step("PlayerInformation", PlayerInformation.Initialize);
		Step("Chatbox", Chatbox.Initialize);
		Step("RoomGeneral", RoomGeneral.Initialize);
		Step("RoomExploits", RoomExploits.Initialize);
		Step("RoomInformation", RoomInformation.Initialize);
		Step("ProtectionsGeneral", ProtectionsGeneral.Initialize);
		Step("ProtectionsAvatars", ProtectionsAvatars.Initialize);
		Step("ProtectionsEvents", ProtectionsEvents.Initialize);
		Step("ProtectionsRPC", ProtectionsRPC.Initialize);
		Step("ProtectionsUdon", ProtectionsUdon.Initialize);
		Step("InstancesHistory", InstancesHistory.Initialize);
		Step("PlayersHistory", PlayersHistory.Initialize);
		Step("AvatarsHistory", AvatarsHistory.Initialize);
		Step("ModerationsHistory", ModerationsHistory.Initialize);
		Step("CurrentAvatar", CurrentAvatar.Initialize);
		Step("SelectedAvatarMenu", SelectedAvatarMenu.Initialize);
		Step("AvatarBlacklist", AvatarBlacklist.Initialize);
		Step("AvatarWhitelist", AvatarWhitelist.Initialize);
		Step("LogsGeneral", LogsGeneral.Initialize);
		Step("LogsNetworking", LogsNetworking.Initialize);
		Step("LogsOpRaiseEvent", LogsOpRaiseEvent.Initialize);
		Step("LogsOnEvent", LogsOnEvent.Initialize);
		Step("NameplateSettings", NameplateSettings.Initialize);
		Step("MenuGlowSettings", MenuGlowSettings.Initialize);
		Step("MenuBackgroundSettings", MenuBackgroundSettings.Initialize);
		Step("Settings", Settings.Initialize);
		Step("Movements", Movements.Initialize);
		Step("PlayerRotator", PlayerRotatorMenu.Initialize);
		Step("Music", Music.Initialize);
		Step("MovieBrowserMenu", MovieBrowserMenu.Initialize);
		Step("MovieFavoritesMenu", MovieFavoritesMenu.Initialize);
		Step("Lewd", Lewd.Initialize);
		Step("Murder4", Murder4.Initialize);
		Step("Murder4Interact", Murder4Interact.Initialize);
		Step("PixelGunMenu", PixelGunMenu.Initialize);
		Step("DeflectMenu", DeflectMenu.Initialize);
		Step("GrowGardenMenu", GrowGardenMenu.Initialize);
		Step("StealAnEggMenu", StealAnEggMenu.Initialize);
		Step("FindTheNeedleMenu", FindTheNeedleMenu.Initialize);
		Step("CratesMenu", CratesMenu.Initialize);
		Step("FishMenu", FishMenu.Initialize);
		Step("VoxelCraftMenu", VoxelCraftMenu.Initialize);
		Step("AmongUs", AmongUs.Initialize);
		Step("AmongUsInteract", AmongUsInteract.Initialize);
		Step("PrisonEscape", PrisonEscape.Initialize);
		Step("PrisonEscapeInteract", PrisonEscapeInteract.Initialize);
		Step("DeflectInteract", DeflectInteract.Initialize);
		Step("Blackout", Blackout.Initialize);
		Step("BlackoutInteract", BlackoutInteract.Initialize);
		Step("BreakNHaul", BreakNHaulMenu.Initialize);
		Step("VRPoker", VRPoker.Initialize);
		Step("SelectedUser", SelectedUser.Initialize);
		Step("LewdInteract", LewdInteract.Initialize);
		Step("GrabberMenu", GrabberMenu.Initialize);
		Step("ExploitsInteract", ExploitsInteract.Initialize);
		Step("ScreenAvatar", ScreenAvatar.Initialize);
		Step("ScreenUserInfo", ScreenUserInfo.Initialize);
		Step("ScreenWorldInfo", ScreenWorldInfo.Initialize);
		Logger.Log("Menus were created.", Logger.Type.Debug);
		Logger.Log("Changing UI elements...", Logger.Type.Debug);
		Step("KarmaUI", KarmaUI.Initialize);
		VRConsole.Log("Changing UI elements...");
		yield return null;
	}

	private static void Step(string name, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning($"[Karma] menu '{name}' failed: {ex.GetType().Name}: {ex.Message}");
		}
	}
}
