using System;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using Karma.Modules;
using VRC;

namespace Karma.Menus;

internal class NameplateSettings
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Nameplates");
		Page.AddCategory("Size").AddSlider("Nameplate Size", "How big Karma's nameplate is (3 = VRChat's own name size).", (float v) =>
		{
			Nameplates.Scale = v;
		}, 1f, 6f, 3f, floor: false, percent: false);
		ButtonCategory buttonCategory = Page.AddCategory("Glow & Voice");
		buttonCategory.AddToggleButton("Nameplate Glow", () =>
		{
			MenuGlow.NameplateGlow = true;
		}, () =>
		{
			MenuGlow.NameplateGlow = false;
		}, "The menu glow (same effect and colour) around each nameplate.").SetToggleState(MenuGlow.NameplateGlow, invoke: false);
		buttonCategory.AddToggleButton("Speaking", () =>
		{
			Config.SpeakingTag = true;
		}, () =>
		{
			Config.SpeakingTag = false;
		}, "Bouncing voice bars above a player's nameplate while they talk.", saveInConfig: true, defaultState: true);
		ButtonCategory buttonCategory2 = Page.AddCategory("Tags");
		buttonCategory2.AddToggleButton("Ping / Frames", () =>
		{
			Config.PingFramesTag = true;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().PingFramesTag.GameObject.SetActive(true);
				}
				catch
				{
				}
			});
		}, () =>
		{
			Config.PingFramesTag = false;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().PingFramesTag.GameObject.SetActive(false);
				}
				catch
				{
				}
			});
		}, "Toggle ping and frames tag.", saveInConfig: true, defaultState: true);
		buttonCategory2.AddToggleButton("Master", () =>
		{
			Config.MasterTag = true;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					if (p.IsMaster())
					{
						p.GetKarmaplate().MasterTag.GameObject.SetActive(true);
					}
				}
				catch
				{
				}
			});
		}, () =>
		{
			Config.MasterTag = false;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					if (p.IsMaster())
					{
						p.GetKarmaplate().MasterTag.GameObject.SetActive(false);
					}
				}
				catch
				{
				}
			});
		}, "Toggle master tag.", saveInConfig: true, defaultState: true);
		buttonCategory2.AddToggleButton("Platform", () =>
		{
			Config.PlatformTag = true;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().PlatformTag.GameObject.SetActive(true);
				}
				catch
				{
				}
			});
		}, () =>
		{
			Config.PlatformTag = false;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().PlatformTag.GameObject.SetActive(false);
				}
				catch
				{
				}
			});
		}, "Toggle platform tag.", saveInConfig: true);
		buttonCategory2.AddToggleButton("Lagging", () =>
		{
			Config.LaggingTag = true;
		}, () =>
		{
			Config.LaggingTag = false;
		}, "Toggle lagging tag.", saveInConfig: true, defaultState: true);
		buttonCategory2.AddToggleButton("Crashed", () =>
		{
			Config.CrashedTag = true;
		}, () =>
		{
			Config.CrashedTag = false;
		}, "Toggle crashed tag.", saveInConfig: true, defaultState: true);
		buttonCategory2.AddToggleButton("Actor ID", () =>
		{
			Config.ActorTag = true;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().ActorTag.GameObject.SetActive(true);
				}
				catch
				{
				}
			});
		}, () =>
		{
			Config.ActorTag = false;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().ActorTag.GameObject.SetActive(false);
				}
				catch
				{
				}
			});
		}, "Toggle actor tag.", saveInConfig: true);
		buttonCategory2.AddToggleButton("Avatar release", () =>
		{
			Config.AvatarReleaseTag = true;
		}, () =>
		{
			Config.AvatarReleaseTag = false;
			ForEachKarmaplate((Player p) =>
			{
				try
				{
					p.GetKarmaplate().AvatarReleaseTag.GameObject.SetActive(false);
				}
				catch
				{
				}
			});
		}, "Toggle avatar release tag.", saveInConfig: true, defaultState: true);
	}

	private static void ForEachKarmaplate(Action<Player> action)
	{
		try
		{
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				action(enumerator.Current);
			}
		}
		catch
		{
		}
	}
}
