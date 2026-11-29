using System.Collections;
using System.Collections.Generic;
using Il2Cpp;
using Karma.Api;
using Karma.Core;
using Karma.Exploits;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;

namespace Karma.Menus;

internal class KarmaWings
{
	private static Dictionary<string, WingButton> WorldsPage = new Dictionary<string, WingButton>();

	private static WingButton _leftAmongUs;

	private static WingButton _leftPrisonEscape;

	private static WingButton _leftBlackout;

	private static WingButton _leftVRPoker;

	private static WingButton _rightAmongUs;

	private static WingButton _rightPrisonEscape;

	private static WingButton _rightBlackout;

	private static WingButton _rightVRPoker;

	public static void Initialize()
	{
		WingMenu PageLeft = new WingMenu("Menus");
		WingButton.Create("Karma", "Karma Menu", () =>
		{
			PageLeft.Open();
		}, Assets.KarmaIcon, WingSide.Left, arrow: true, background: true, separator: true, first: true);
		WingMenu wingMenu = PageLeft.AddSubMenu("Player", "Player menu", Assets.PlayerIcon, () =>
		{
			PlayerGeneral.Page.Open();
		});
		wingMenu.AddButton("General", "General menu", () =>
		{
			PlayerGeneral.Page.Open();
		});
		wingMenu.AddButton("Exploits", "Exploits menu", () =>
		{
			PlayerExploits.Page.Open();
		});
		wingMenu.AddButton("Spoofers", "Spoofers menu", () =>
		{
			PlayerSpoofers.Page.Open();
		});
		wingMenu.AddButton("Information", "Information menu", () =>
		{
			PlayerInformation.Page.Open();
		});
		WingMenu wingMenu2 = PageLeft.AddSubMenu("Room", "Room menu", Assets.RoomIcon, () =>
		{
			RoomGeneral.Page.Open();
		});
		wingMenu2.AddButton("General", "General menu", () =>
		{
			RoomGeneral.Page.Open();
		});
		wingMenu2.AddButton("Exploits", "Exploits menu", () =>
		{
			RoomExploits.Page.Open();
		});
		wingMenu2.AddButton("Information", "Information menu", () =>
		{
			RoomInformation.Page.Open();
		});
		WorldsPage.Add("Left_wrld_858dfdfc-1b48-4e1e-8a43-f0edc611e5fe", PageLeft.AddButton("Murder 4", "Murder 4 menu", () =>
		{
			Murder4.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_a57f61d6-6479-4703-a6de-a8d1c4926b77", PageLeft.AddButton("Pixel Gun", "Pixel Gun 3D menu", () =>
		{
			PixelGunMenu.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_6302d5b0-09e1-448e-98bc-753d75480e74", PageLeft.AddButton("DEFLECT", "DEFLECT menu", () =>
		{
			DeflectMenu.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_2939e341-372e-44d7-b401-304d87d33363", PageLeft.AddButton("Garden", "Grow Your Garden menu", () =>
		{
			GrowGardenMenu.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_ba727d7e-221e-4f55-bb4e-04b31db093ea", PageLeft.AddButton("Steal an egg", "Steal an egg! menu", () =>
		{
			StealAnEggMenu.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_9907d48d-47e6-4139-b859-297396ed0f13", PageLeft.AddButton("Crates", "A Game About Crates menu", () =>
		{
			CratesMenu.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_ae001ea3-ed05-42f0-adf2-3d47efd10a77", PageLeft.AddButton("FISH!", "FISH! menu", () =>
		{
			FishMenu.Page.Open();
		}));
		WorldsPage.Add("Left_wrld_36ee176b-cddc-404c-ac82-45a122507a9e", PageLeft.AddButton("Minecraft", "Minecraft (VoxelCraft) menu", () =>
		{
			VoxelCraftMenu.Page.Open();
		}));
		PageLeft.AddButton("Grabber", "Limb Grabber & Player Pickup", () =>
		{
			GrabberMenu.Page.Open();
		}, Assets.GrabberIcon);
		_leftAmongUs = PageLeft.AddButton("Among Us", "Among Us menu", () =>
		{
			AmongUs.Page.Open();
		});
		_leftPrisonEscape = PageLeft.AddButton("Prison Escape", "Prison Escape menu", () =>
		{
			PrisonEscape.Page.Open();
		});
		_leftBlackout = PageLeft.AddButton("Blackout", "Blackout menu", () =>
		{
			Blackout.Page.Open();
		});
		_leftVRPoker = PageLeft.AddButton("VR Poker", "VR Poker menu", () =>
		{
			VRPoker.Page.Open();
		});
		WingMenu wingMenu3 = PageLeft.AddSubMenu("Avatar", "Avatar menu", Assets.AvatarIcon, () =>
		{
			CurrentAvatar.Page.Open();
		});
		wingMenu3.AddButton("Current avatar", "Current avatar menu", () =>
		{
			CurrentAvatar.Page.Open();
		});
		wingMenu3.AddButton("Whitelist", "Whitelist menu", () =>
		{
			AvatarWhitelist.Page.Open();
		});
		wingMenu3.AddButton("Blacklist", "Blacklist menu", () =>
		{
			AvatarBlacklist.Page.Open();
		});
		WingMenu wingMenu4 = PageLeft.AddSubMenu("Protections", "Protections menu", Assets.ProtectionsIcon, () =>
		{
			ProtectionsGeneral.Page.Open();
		});
		wingMenu4.AddButton("General", "General menu", () =>
		{
			ProtectionsGeneral.Page.Open();
		});
		wingMenu4.AddButton("Avatars", "Avatars menu", () =>
		{
			ProtectionsAvatars.Page.Open();
		});
		wingMenu4.AddButton("Events", "Events menu", () =>
		{
			ProtectionsEvents.Page.Open();
		});
		wingMenu4.AddButton("RPC", "RPC menu", () =>
		{
			ProtectionsRPC.Page.Open();
		});
		wingMenu4.AddButton("Udon", "Udon menu", () =>
		{
			ProtectionsUdon.Page.Open();
		});
		PageLeft.AddButton("Movements", "Movements menu", () =>
		{
			Movements.Page.Open();
		}, Assets.MovementsIcon);
		PageLeft.AddButton("Music", "Music menu", () =>
		{
			Music.Page.Open();
		}, Assets.MusicIcon);
		WingMenu wingMenu5 = PageLeft.AddSubMenu("History", "History menu", Assets.HistoryIcon, () =>
		{
			InstancesHistory.Page.Open();
		});
		wingMenu5.AddButton("Instances", "Instances history", () =>
		{
			InstancesHistory.Page.Open();
		});
		wingMenu5.AddButton("Players", "Players history", () =>
		{
			PlayersHistory.Page.Open();
		});
		wingMenu5.AddButton("Moderations", "Moderations history", () =>
		{
			ModerationsHistory.Page.Open();
		});
		wingMenu5.AddButton("Avatars", "Avatars history", () =>
		{
			AvatarsHistory.Page.Open();
		});
		PageLeft.AddButton("Lewd", "Lewd menu", () =>
		{
			Lewd.Page.Open();
		}, Assets.LewdIcon);
		WingMenu wingMenu6 = PageLeft.AddSubMenu("Logs", "Logs menu", Assets.LogsIcon, () =>
		{
			LogsGeneral.Page.Open();
		});
		wingMenu6.AddButton("General", "General menu", () =>
		{
			LogsGeneral.Page.Open();
		});
		wingMenu6.AddButton("Networking", "Networking menu", () =>
		{
			LogsNetworking.Page.Open();
		});
		wingMenu6.AddButton("OpRaiseEvent", "OpRaiseEvent menu", () =>
		{
			LogsOpRaiseEvent.Page.Open();
		});
		wingMenu6.AddButton("OnEvent", "OnEvent menu", () =>
		{
			LogsOnEvent.Page.Open();
		});
		WingMenu wingMenu7 = PageLeft.AddSubMenu("UI", "UI menu", Assets.UIIcon, () =>
		{
			NameplateSettings.Page.Open();
		});
		wingMenu7.AddButton("Nameplates", "Nameplates menu", () =>
		{
			NameplateSettings.Page.Open();
		});
		wingMenu7.AddButton("Menu Glow", "Menu glow settings", () =>
		{
			MenuGlowSettings.Page.Open();
		});
		PageLeft.AddButton("Settings", "Settings menu", () =>
		{
			Settings.Page.Open();
		}, Assets.SettingsIcon);
		WingMenu PageRight = new WingMenu("Menus", leftWing: false);
		WingButton.Create("Karma", "Karma Menu", () =>
		{
			PageRight.Open();
		}, Assets.KarmaIcon, WingSide.Right, arrow: true, background: true, separator: true, first: true);
		WingMenu wingMenu8 = PageRight.AddSubMenu("Player", "Player menu", Assets.PlayerIcon, () =>
		{
			PlayerGeneral.Page.Open();
		});
		wingMenu8.AddButton("General", "General menu", () =>
		{
			PlayerGeneral.Page.Open();
		});
		wingMenu8.AddButton("Exploits", "Exploits menu", () =>
		{
			PlayerExploits.Page.Open();
		});
		wingMenu8.AddButton("Spoofers", "Spoofers menu", () =>
		{
			PlayerSpoofers.Page.Open();
		});
		wingMenu8.AddButton("Information", "Information menu", () =>
		{
			PlayerInformation.Page.Open();
		});
		WingMenu wingMenu9 = PageRight.AddSubMenu("Room", "Room menu", Assets.RoomIcon, () =>
		{
			RoomGeneral.Page.Open();
		});
		wingMenu9.AddButton("General", "General menu", () =>
		{
			RoomGeneral.Page.Open();
		});
		wingMenu9.AddButton("Exploits", "Exploits menu", () =>
		{
			RoomExploits.Page.Open();
		});
		wingMenu9.AddButton("Information", "Information menu", () =>
		{
			RoomInformation.Page.Open();
		});
		WorldsPage.Add("Right_wrld_858dfdfc-1b48-4e1e-8a43-f0edc611e5fe", PageRight.AddButton("Murder 4", "Murder 4 menu", () =>
		{
			Murder4.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_a57f61d6-6479-4703-a6de-a8d1c4926b77", PageRight.AddButton("Pixel Gun", "Pixel Gun 3D menu", () =>
		{
			PixelGunMenu.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_6302d5b0-09e1-448e-98bc-753d75480e74", PageRight.AddButton("DEFLECT", "DEFLECT menu", () =>
		{
			DeflectMenu.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_2939e341-372e-44d7-b401-304d87d33363", PageRight.AddButton("Garden", "Grow Your Garden menu", () =>
		{
			GrowGardenMenu.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_ba727d7e-221e-4f55-bb4e-04b31db093ea", PageRight.AddButton("Steal an egg", "Steal an egg! menu", () =>
		{
			StealAnEggMenu.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_9907d48d-47e6-4139-b859-297396ed0f13", PageRight.AddButton("Crates", "A Game About Crates menu", () =>
		{
			CratesMenu.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_ae001ea3-ed05-42f0-adf2-3d47efd10a77", PageRight.AddButton("FISH!", "FISH! menu", () =>
		{
			FishMenu.Page.Open();
		}));
		WorldsPage.Add("Right_wrld_36ee176b-cddc-404c-ac82-45a122507a9e", PageRight.AddButton("Minecraft", "Minecraft (VoxelCraft) menu", () =>
		{
			VoxelCraftMenu.Page.Open();
		}));
		PageRight.AddButton("Grabber", "Limb Grabber & Player Pickup", () =>
		{
			GrabberMenu.Page.Open();
		}, Assets.GrabberIcon);
		_rightAmongUs = PageRight.AddButton("Among Us", "Among Us menu", () =>
		{
			AmongUs.Page.Open();
		});
		_rightPrisonEscape = PageRight.AddButton("Prison Escape", "Prison Escape menu", () =>
		{
			PrisonEscape.Page.Open();
		});
		_rightBlackout = PageRight.AddButton("Blackout", "Blackout menu", () =>
		{
			Blackout.Page.Open();
		});
		_rightVRPoker = PageRight.AddButton("VR Poker", "VR Poker menu", () =>
		{
			VRPoker.Page.Open();
		});
		WingMenu wingMenu10 = PageRight.AddSubMenu("Avatar", "Avatar menu", Assets.AvatarIcon, () =>
		{
			CurrentAvatar.Page.Open();
		});
		wingMenu10.AddButton("Current avatar", "Current avatar menu", () =>
		{
			CurrentAvatar.Page.Open();
		});
		wingMenu10.AddButton("Whitelist", "Whitelist menu", () =>
		{
			AvatarWhitelist.Page.Open();
		});
		wingMenu10.AddButton("Blacklist", "Blacklist menu", () =>
		{
			AvatarBlacklist.Page.Open();
		});
		WingMenu wingMenu11 = PageRight.AddSubMenu("Protections", "Protections menu", Assets.ProtectionsIcon, () =>
		{
			ProtectionsGeneral.Page.Open();
		});
		wingMenu11.AddButton("General", "General menu", () =>
		{
			ProtectionsGeneral.Page.Open();
		});
		wingMenu11.AddButton("Avatars", "Avatars menu", () =>
		{
			ProtectionsAvatars.Page.Open();
		});
		wingMenu11.AddButton("Events", "Events menu", () =>
		{
			ProtectionsEvents.Page.Open();
		});
		wingMenu11.AddButton("RPC", "RPC menu", () =>
		{
			ProtectionsRPC.Page.Open();
		});
		wingMenu11.AddButton("Udon", "Udon menu", () =>
		{
			ProtectionsUdon.Page.Open();
		});
		PageRight.AddButton("Movements", "Movements menu", () =>
		{
			Movements.Page.Open();
		}, Assets.MovementsIcon);
		PageRight.AddButton("Music", "Music menu", () =>
		{
			Music.Page.Open();
		}, Assets.MusicIcon);
		WingMenu wingMenu12 = PageRight.AddSubMenu("History", "History menu", Assets.HistoryIcon, () =>
		{
			InstancesHistory.Page.Open();
		});
		wingMenu12.AddButton("Instances", "Instances history", () =>
		{
			InstancesHistory.Page.Open();
		});
		wingMenu12.AddButton("Players", "Players history", () =>
		{
			PlayersHistory.Page.Open();
		});
		wingMenu12.AddButton("Moderations", "Moderations history", () =>
		{
			ModerationsHistory.Page.Open();
		});
		wingMenu12.AddButton("Avatars", "Avatars history", () =>
		{
			AvatarsHistory.Page.Open();
		});
		PageRight.AddButton("Lewd", "Lewd menu", () =>
		{
			Lewd.Page.Open();
		}, Assets.LewdIcon);
		WingMenu wingMenu13 = PageRight.AddSubMenu("Logs", "Logs menu", Assets.LogsIcon, () =>
		{
			LogsGeneral.Page.Open();
		});
		wingMenu13.AddButton("General", "General menu", () =>
		{
			LogsGeneral.Page.Open();
		});
		wingMenu13.AddButton("Networking", "Networking menu", () =>
		{
			LogsNetworking.Page.Open();
		});
		wingMenu13.AddButton("OpRaiseEvent", "OpRaiseEvent menu", () =>
		{
			LogsOpRaiseEvent.Page.Open();
		});
		wingMenu13.AddButton("OnEvent", "OnEvent menu", () =>
		{
			LogsOnEvent.Page.Open();
		});
		WingMenu wingMenu14 = PageRight.AddSubMenu("UI", "UI menu", Assets.UIIcon, () =>
		{
			NameplateSettings.Page.Open();
		});
		wingMenu14.AddButton("Nameplates", "Nameplates menu", () =>
		{
			NameplateSettings.Page.Open();
		});
		wingMenu14.AddButton("Menu Glow", "Menu glow settings", () =>
		{
			MenuGlowSettings.Page.Open();
		});
		PageRight.AddButton("Settings", "Settings menu", () =>
		{
			Settings.Page.Open();
		}, Assets.SettingsIcon);
		foreach (WingButton value in WorldsPage.Values)
		{
			value.GameObject.SetActive(false);
		}
		_leftAmongUs.GameObject.SetActive(false);
		_leftPrisonEscape.GameObject.SetActive(false);
		_leftBlackout.GameObject.SetActive(false);
		_leftVRPoker.GameObject.SetActive(false);
		_rightAmongUs.GameObject.SetActive(false);
		_rightPrisonEscape.GameObject.SetActive(false);
		_rightBlackout.GameObject.SetActive(false);
		_rightVRPoker.GameObject.SetActive(false);
	}

	public static void OnLoaded()
	{
		MelonCoroutines.Start(WaitForRoom());
		static IEnumerator WaitForRoom()
		{
			while (!Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0) || _rightVRPoker == null)
			{
				yield return null;
			}
			string text = WorldUtils.GetWorldId() ?? "";
			foreach (KeyValuePair<string, WingButton> item in WorldsPage)
			{
				WingButton value = item.Value;
				if (value != null)
				{
					GameObject gameObject = value.GameObject;
					if (gameObject != null)
					{
						gameObject.SetActive(text.Length > 0 && item.Key.Contains(text));
					}
				}
			}
			bool active = AmongUsGame.IsAmongUsWorld();
			bool active2 = text == "wrld_14750dd6-26a1-4edb-ae67-cac5bcd9ed6a";
			bool inWorld = BlackoutGame.InWorld;
			bool inWorld2 = VRPokerGame.InWorld;
			WingButton leftAmongUs = _leftAmongUs;
			if (leftAmongUs != null)
			{
				GameObject gameObject2 = leftAmongUs.GameObject;
				if (gameObject2 != null)
				{
					gameObject2.SetActive(active);
				}
			}
			WingButton leftPrisonEscape = _leftPrisonEscape;
			if (leftPrisonEscape != null)
			{
				GameObject gameObject3 = leftPrisonEscape.GameObject;
				if (gameObject3 != null)
				{
					gameObject3.SetActive(active2);
				}
			}
			WingButton leftBlackout = _leftBlackout;
			if (leftBlackout != null)
			{
				GameObject gameObject4 = leftBlackout.GameObject;
				if (gameObject4 != null)
				{
					gameObject4.SetActive(inWorld);
				}
			}
			WingButton leftVRPoker = _leftVRPoker;
			if (leftVRPoker != null)
			{
				GameObject gameObject5 = leftVRPoker.GameObject;
				if (gameObject5 != null)
				{
					gameObject5.SetActive(inWorld2);
				}
			}
			WingButton rightAmongUs = _rightAmongUs;
			if (rightAmongUs != null)
			{
				GameObject gameObject6 = rightAmongUs.GameObject;
				if (gameObject6 != null)
				{
					gameObject6.SetActive(active);
				}
			}
			WingButton rightPrisonEscape = _rightPrisonEscape;
			if (rightPrisonEscape != null)
			{
				GameObject gameObject7 = rightPrisonEscape.GameObject;
				if (gameObject7 != null)
				{
					gameObject7.SetActive(active2);
				}
			}
			WingButton rightBlackout = _rightBlackout;
			if (rightBlackout != null)
			{
				GameObject gameObject8 = rightBlackout.GameObject;
				if (gameObject8 != null)
				{
					gameObject8.SetActive(inWorld);
				}
			}
			WingButton rightVRPoker = _rightVRPoker;
			if (rightVRPoker != null)
			{
				GameObject gameObject9 = rightVRPoker.GameObject;
				if (gameObject9 != null)
				{
					gameObject9.SetActive(inWorld2);
				}
			}
		}
	}
}
