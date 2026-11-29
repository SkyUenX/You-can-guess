using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class Settings
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Settings");
		ButtonCategory buttonCategory = Page.AddCategory("General");
		buttonCategory.AddToggleButton("Unlimited FPS", () =>
		{
			Config.UnlimitedFPS = true;
			Application.targetFrameRate = 244;
		}, () =>
		{
			Config.UnlimitedFPS = false;
			Application.targetFrameRate = 90;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Karma Tab", () =>
		{
			KarmaMenus.Tab.GameObject.SetActive(true);
		}, () =>
		{
			KarmaMenus.Tab.GameObject.SetActive(false);
		}, "Show Karma's tab in the Quick Menu. Off: open Karma by clicking the Karma logo at the top of the Quick Menu.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Abyss Loading\nScreen", () =>
		{
			Config.AbyssLoading = true;
		}, () =>
		{
			Config.AbyssLoading = false;
		}, "KARMA - The Abyss Protocol as the loading screen (next load). Off: Karma's restyled VRChat loading screen.", saveInConfig: true);
		Page.AddCategory("Quick Menu").AddSlider("QM Opacity", "Quick Menu panel opacity: 60% is VRChat's default (see-through), 100% is solid.", (float v) =>
		{
			QmTheme.QmPanelOpacity = Mathf.Clamp01(v / 100f);
		}, 60f, 100f, 60f, floor: true);
		ButtonCategory buttonCategory2 = Page.AddCategory("Discord");
		buttonCategory2.AddToggleButton("Discord RPC", () =>
		{
			KarmaDiscord.Enabled = true;
		}, () =>
		{
			KarmaDiscord.Enabled = false;
		}, "Karma on your Discord profile: world, instance, players, time in world.").SetToggleState(KarmaDiscord.Enabled, invoke: false);
		buttonCategory2.AddToggleButton("Hide World", () =>
		{
			KarmaDiscord.HideWorld = true;
		}, () =>
		{
			KarmaDiscord.HideWorld = false;
		}, "Show \"In a world\" instead of the world's name.").SetToggleState(KarmaDiscord.HideWorld, invoke: false);
		ButtonCategory buttonCategory3 = Page.AddCategory("Keybinds");
		buttonCategory3.AddToggleButton("Teleport to cursor\nCTRL + T", () =>
		{
			Config.TeleportCursor = true;
		}, () =>
		{
			Config.TeleportCursor = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory3.AddToggleButton("Fly\nCTRL + F", () =>
		{
			Config.FlyKeybind = true;
		}, () =>
		{
			Config.FlyKeybind = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory3.AddToggleButton("Esp\nCTRL + E", () =>
		{
			Config.EspKeybind = true;
		}, () =>
		{
			Config.EspKeybind = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory3.AddToggleButton("Third person\nCTRL + Tab", () =>
		{
			Config.ThirsPersonKeybind = true;
		}, () =>
		{
			Config.ThirsPersonKeybind = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory3.AddToggleButton("Zoom\nALT", () =>
		{
			Config.ZoomKeybind = true;
		}, () =>
		{
			Config.ZoomKeybind = false;
		}, "Press Left Alt to toggle a zoomed-in camera view.", saveInConfig: true, defaultState: true);
	}
}
