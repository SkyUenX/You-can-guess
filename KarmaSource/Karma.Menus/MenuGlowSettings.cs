using System;
using System.Diagnostics;
using System.IO;
using Karma.Api;
using Karma.Modules;
using MelonLoader;

namespace Karma.Menus;

internal class MenuGlowSettings
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Menu Glow");
		ButtonCategory buttonCategory = Page.AddCategory("Menu Glow");
		buttonCategory.AddToggleButton("Menu Glow", () =>
		{
			MenuGlow.OnToggle(state: true);
		}, () =>
		{
			MenuGlow.OnToggle(state: false);
		}, "Glow around the Quick Menu in your UI theme colour").SetToggleState(MenuGlow.Enabled, invoke: false);
		buttonCategory.AddToggleButton("Radial Glow", () =>
		{
			MenuGlow.RadialGlow = true;
		}, () =>
		{
			MenuGlow.RadialGlow = false;
		}, "The glow round the Action Menu wheel too").SetToggleState(MenuGlow.RadialGlow, invoke: false);
		SingleButton effect = null;
		effect = buttonCategory.AddSingleButton("Glow: " + MenuGlow.EffectLabel, () =>
		{
			effect.SetText("Glow: " + MenuGlow.NextEffect());
		}, "Next glow effect (Karma, Snake, Electric, Neon, Aura, Plasma, Sparkle, Orbit, Embers, Rainbow, ...)");
		buttonCategory.AddSingleButton("Previous Glow", () =>
		{
			effect.SetText("Glow: " + MenuGlow.NextEffect(-1));
		}, "Previous glow effect");
		buttonCategory.AddSingleButton("Glow Assets", () =>
		{
			try
			{
				Directory.CreateDirectory(GlowEffects.Folder);
				Process.Start(new ProcessStartInfo(GlowEffects.Folder)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] Glow Assets: " + ex.Message);
			}
		}, "Open UserData\\Karma\\Assets\\Glow: one folder per effect (frames, particles, effect.cfg)");
		buttonCategory.AddSingleButton("Reload Glow", () =>
		{
			MenuGlow.ReloadEffects();
			effect.SetText("Glow: " + MenuGlow.EffectLabel);
		}, "Load new or edited glow effects from the Glow folder");
		Page.AddSlider("Glow Strength", "How bright the menu glow is", (float v) =>
		{
			MenuGlow.Intensity = v / 100f;
		}, 10f, 100f, MenuGlow.Intensity * 100f, floor: true);
		Page.AddSlider("Glow Size", "How far the glow reaches past the menu", (float v) =>
		{
			MenuGlow.Spread = v;
		}, 20f, 160f, MenuGlow.Spread, floor: true, percent: false);
	}
}
