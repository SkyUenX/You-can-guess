using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;

namespace Karma.Menus;

internal class ProtectionsGeneral
{
	public static MenuPage Page;

	public static ToggleButton AntiMasterLock;

	public static void Initialize()
	{
		Page = new MenuPage("Protections General");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("Anti Infinity", () =>
		{
			Config.AntiInfinity = true;
		}, () =>
		{
			Config.AntiInfinity = false;
		}, "Snaps you back to your last safe spot if something flings/teleports you to infinity (NaN / huge coordinates / runaway velocity).", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti theft", () =>
		{
			Config.AntiTheft = true;
		}, () =>
		{
			Config.AntiTheft = false;
		}, "Players won't be able to grab pickups from your hand.");
		buttonCategory.AddToggleButton("Anti Block", () =>
		{
			Config.AntiBlock = true;
		}, () =>
		{
			Config.AntiBlock = false;
		}, "You will see players who blocked you but they won't.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti Kick", () =>
		{
			Config.AntiKick = true;
		}, () =>
		{
			Config.AntiKick = false;
		}, "Anti kick.", saveInConfig: true);
		AntiMasterLock = buttonCategory.AddToggleButton("Anti\nRoom Lock", () =>
		{
			Config.AntiMasterLockRoom = true;
		}, () =>
		{
			Config.AntiMasterLockRoom = false;
		}, "You will be able to enter room even if they are locked by a client user.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti Portals", () =>
		{
			Config.AntiPortals = true;
		}, () =>
		{
			Config.AntiPortals = false;
		}, "Will globally remove dropped portals.");
		buttonCategory.AddToggleButton("Destroy Blacklisted\nAvatars", () =>
		{
			Config.AvatarBlacklist = true;
		}, () =>
		{
			Config.AvatarBlacklist = false;
		}, "Will destroy blacklisted avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Reflections", () =>
		{
		}, () =>
		{
		}, "Will send back malicious events.");
		buttonCategory.AddToggleButton("Hide pickups", () =>
		{
			Config.HidePickups = true;
			try
			{
				foreach (GameObject allPickup in WorldUtils.AllPickups)
				{
					allPickup.SetActive(false);
				}
			}
			catch
			{
			}
		}, () =>
		{
			Config.HidePickups = false;
			try
			{
				foreach (GameObject allPickup2 in WorldUtils.AllPickups)
				{
					if (!((Object)allPickup2).name.ToLower().Contains("debug") && !((Object)allPickup2).name.ToLower().Contains("view") && !((Object)allPickup2).name.ToLower().Contains("camera"))
					{
						allPickup2.SetActive(true);
					}
				}
			}
			catch
			{
			}
		}, "Hides all pickups");
	}
}
