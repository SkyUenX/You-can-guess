using System;
using System.Collections.Generic;
using Karma.Api;
using Karma.Core;
using Karma.Exploits;
using UnityEngine;

namespace Karma.Menus;

internal class KarmaMenus
{
	public static MenuTab Tab;

	private static readonly List<(SingleButton Btn, Func<bool> Check)> _worldButtons = new List<(SingleButton, Func<bool>)>();

	private static int _wbEpoch = -1;

	private static int _wbRuns;

	public static void RefreshWorldButtons()
	{
		if (_wbEpoch != World.Epoch)
		{
			_wbEpoch = World.Epoch;
			_wbRuns = 0;
		}
		if (_wbRuns >= 6)
		{
			return;
		}
		_wbRuns++;
		foreach (var (singleButton, func) in _worldButtons)
		{
			try
			{
				singleButton.SetActive(func());
			}
			catch
			{
				singleButton.SetActive(active: false);
			}
		}
	}

	public static void Initialize()
	{
		MenuPage menuPage = new MenuPage("Karma Menus");
		menuPage.BackButton.SetActive(false);
		MenuPage PlayerMenus = new MenuPage("Player");
		ButtonCategory buttonCategory = PlayerMenus.AddCategory("");
		buttonCategory.AddSingleButton("General", () =>
		{
			PlayerGeneral.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Exploits", () =>
		{
			PlayerExploits.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Spoofers", () =>
		{
			PlayerSpoofers.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Information", () =>
		{
			PlayerInformation.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory.AddSingleButton("Chatbox", () =>
		{
			Chatbox.Page.Open();
		}, "", showJumpBadge: true);
		MenuPage RoomMenus = new MenuPage("Room Menus");
		ButtonCategory buttonCategory2 = RoomMenus.AddCategory("");
		buttonCategory2.AddSingleButton("General", () =>
		{
			RoomGeneral.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory2.AddSingleButton("Exploits", () =>
		{
			RoomExploits.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory2.AddSingleButton("Information", () =>
		{
			RoomInformation.Page.Open();
		}, "", showJumpBadge: true);
		MenuPage AvatarsMenus = new MenuPage("Avatar Menus");
		ButtonCategory buttonCategory3 = AvatarsMenus.AddCategory("");
		buttonCategory3.AddSingleButton("Current Avatar", () =>
		{
			CurrentAvatar.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory3.AddSingleButton("Whitelist", () =>
		{
			AvatarWhitelist.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory3.AddSingleButton("Blacklist", () =>
		{
			AvatarBlacklist.Page.Open();
		}, "", showJumpBadge: true);
		MenuPage ProtectionsMenus = new MenuPage("Protections Menus");
		ButtonCategory buttonCategory4 = ProtectionsMenus.AddCategory("");
		buttonCategory4.AddSingleButton("General", () =>
		{
			ProtectionsGeneral.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory4.AddSingleButton("Avatars", () =>
		{
			ProtectionsAvatars.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory4.AddSingleButton("Events", () =>
		{
			ProtectionsEvents.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory4.AddSingleButton("RPC", () =>
		{
			ProtectionsRPC.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory4.AddSingleButton("Udon", () =>
		{
			ProtectionsUdon.Page.Open();
		}, "", showJumpBadge: true);
		MenuPage HistoryMenus = new MenuPage("History Menus");
		ButtonCategory buttonCategory5 = HistoryMenus.AddCategory("");
		buttonCategory5.AddSingleButton("Instances", () =>
		{
			InstancesHistory.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory5.AddSingleButton("Players", () =>
		{
			PlayersHistory.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory5.AddSingleButton("Moderations", () =>
		{
			ModerationsHistory.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory5.AddSingleButton("Avatars", () =>
		{
			AvatarsHistory.Page.Open();
		}, "", showJumpBadge: true);
		MenuPage UIMenus = new MenuPage("UI Menus");
		ButtonCategory buttonCategory6 = UIMenus.AddCategory("");
		buttonCategory6.AddSingleButton("Nameplates", () =>
		{
			NameplateSettings.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory6.AddSingleButton("Menu Glow", () =>
		{
			MenuGlowSettings.Page.Open();
		}, "", showJumpBadge: true);
		buttonCategory6.AddSingleButton("Menu\nBackground", () =>
		{
			MenuBackgroundSettings.Page.Open();
		}, "", showJumpBadge: true);
		Tab = new MenuTab(menuPage.PageName, Assets.KarmaIcon);
		ButtonCategory buttonCategory7 = menuPage.AddCategory("");
		buttonCategory7.AddSingleButton("Player", () =>
		{
			PlayerMenus.Open();
		}, "", showJumpBadge: true, Assets.PlayerIcon);
		SingleButton roomBtn = buttonCategory7.AddSingleButton("Room", () =>
		{
			RoomMenus.Open();
		}, "", showJumpBadge: true, Assets.RoomIcon);
		buttonCategory7.AddSingleButton("Avatars", () =>
		{
			AvatarsMenus.Open();
		}, "", showJumpBadge: true, Assets.AvatarIcon);
		buttonCategory7.AddSingleButton("Protections", () =>
		{
			ProtectionsMenus.Open();
		}, "", showJumpBadge: true, Assets.ProtectionsIcon);
		buttonCategory7.AddSingleButton("Movements", () =>
		{
			Movements.Page.Open();
		}, "", showJumpBadge: true, Assets.MovementsIcon);
		buttonCategory7.AddSingleButton("Music", () =>
		{
			Music.Page.Open();
		}, "", showJumpBadge: true, Assets.MusicIcon);
		buttonCategory7.AddSingleButton("History", () =>
		{
			HistoryMenus.Open();
		}, "", showJumpBadge: true, Assets.HistoryIcon);
		buttonCategory7.AddSingleButton("Grabber", () =>
		{
			GrabberMenu.Page.Open();
		}, "", showJumpBadge: true, Assets.GrabberIcon);
		buttonCategory7.AddSingleButton("Lewd", () =>
		{
			Lewd.Page.Open();
		}, "", showJumpBadge: true, Assets.LewdIcon);
		buttonCategory7.AddSingleButton("UI", () =>
		{
			UIMenus.Open();
		}, "", showJumpBadge: true, Assets.UIIcon);
		buttonCategory7.AddSingleButton("Settings", () =>
		{
			Settings.Page.Open();
		}, "", showJumpBadge: true, Assets.SettingsIcon);
		WorldBtn("Murder 4", () =>
		{
			Murder4.Page.Open();
		}, () => Murder4Game.IsMurder4World(), Assets.Murder4Icon);
		WorldBtn("Pixel Gun", () =>
		{
			PixelGunMenu.Page.Open();
		}, () => PixelGun.InWorld, Assets.PixelGunIcon);
		WorldBtn("DEFLECT", () =>
		{
			DeflectMenu.Page.Open();
		}, () => Deflect.InWorld, Assets.DeflectIcon);
		WorldBtn("Garden", () =>
		{
			GrowGardenMenu.Page.Open();
		}, () => GrowGarden.InWorld, Assets.GardenIcon);
		WorldBtn("Steal an\nEgg", () =>
		{
			StealAnEggMenu.Page.Open();
		}, () => StealAnEgg.InWorld, Assets.EggIcon);
		WorldBtn("Crates", () =>
		{
			CratesMenu.Page.Open();
		}, () => CratesGame.InWorld, Assets.CratesIcon);
		WorldBtn("FISH!", () =>
		{
			FishMenu.Page.Open();
		}, () => FishUnlocks.InWorld, Assets.FishIcon);
		WorldBtn("Minecraft", () =>
		{
			VoxelCraftMenu.Page.Open();
		}, () => VoxelCraft.InWorld, Assets.VoxelCraftIcon);
		WorldBtn("Find the\nNeedle", () =>
		{
			FindTheNeedleMenu.Page.Open();
		}, () => FindTheNeedle.InWorld, Assets.NeedleIcon);
		WorldBtn("Break-n\nHaul", () =>
		{
			BreakNHaulMenu.Page.Open();
		}, () => BreakNHaul.InWorld, Assets.BreakNHaulIcon);
		void WorldBtn(string label, Action open, Func<bool> check, Sprite icon = null)
		{
			SingleButton singleButton = buttonCategory7.AddSingleButton(label, open, "", showJumpBadge: true, icon);
			singleButton.SetActive(active: false);
			try
			{
				singleButton.GameObject.transform.SetSiblingIndex(roomBtn.GameObject.transform.GetSiblingIndex() + 1 + _worldButtons.Count);
			}
			catch
			{
			}
			_worldButtons.Add((singleButton, check));
		}
	}
}
