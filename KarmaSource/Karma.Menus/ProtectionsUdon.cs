using Karma.Api;
using Karma.Core;

namespace Karma.Menus;

internal class ProtectionsUdon
{
	public static MenuPage Page;

	public static ToggleButton BlockAllUdon;

	public static void Initialize()
	{
		Page = new MenuPage("Protections Udon");
		ButtonCategory buttonCategory = Page.AddCategory("");
		BlockAllUdon = buttonCategory.AddToggleButton("Block all", () =>
		{
			Config.BlockAllUdonEvents = true;
		}, () =>
		{
			Config.BlockAllUdonEvents = false;
		}, "Will block all udon events.", saveInConfig: true);
		buttonCategory.AddToggleButton("Anti Spam", () =>
		{
		}, () =>
		{
		}, "Will block all udon events above the spam limit.");
	}
}
