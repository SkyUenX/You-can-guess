using Karma.Api;
using Karma.Modules;

namespace Karma.Menus;

internal class MenuBackgroundSettings
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Menu Background");
		ButtonCategory buttonCategory = Page.AddCategory("Menu Background");
		buttonCategory.AddToggleButton("Background", () =>
		{
			MenuBackground.Enabled = true;
		}, () =>
		{
			MenuBackground.Enabled = false;
		}, "Custom Quick Menu background (still image or animated GIF) from the Backgrounds folder.").SetToggleState(MenuBackground.Enabled, invoke: false);
		SingleButton pick = null;
		pick = buttonCategory.AddSingleButton("Next: " + Short(MenuBackground.CurrentName), () =>
		{
			string s = MenuBackground.Next();
			pick.SetText("Next: " + Short(s));
		}, "Next background in the folder (png / jpg / gif).");
		buttonCategory.AddSingleButton("Previous", () =>
		{
			string s = MenuBackground.Next(-1);
			pick.SetText("Next: " + Short(s));
		}, "Previous background.");
		buttonCategory.AddSingleButton("Reload", () =>
		{
			MenuBackground.Rescan();
			pick.SetText("Next: " + Short(MenuBackground.CurrentName));
		}, "Re-scan the Backgrounds folder for new files.");
		buttonCategory.AddSingleButton("Open\nFolder", () =>
		{
			MenuBackground.OpenFolder();
		}, "Open the Backgrounds folder (Sanity\\Backgrounds, or UserData\\Karma\\Assets\\Backgrounds).");
		Page.AddSlider("Opacity", "How solid the background is", (float v) =>
		{
			MenuBackground.Opacity = v / 100f;
		}, 10f, 100f, MenuBackground.Opacity * 100f, floor: true);
	}

	private static string Short(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "(none)";
		}
		if (s.Length > 12)
		{
			return s.Substring(0, 12);
		}
		return s;
	}
}
