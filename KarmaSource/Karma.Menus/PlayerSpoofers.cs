using Karma.Api;
using Karma.Core;

namespace Karma.Menus;

internal class PlayerSpoofers
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Player Spoofers");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("World\nSpoof", () =>
		{
			Config.WorldSpoof = true;
		}, () =>
		{
			Config.WorldSpoof = false;
		}, "Your friends will see you in a random world.\nDoes not work with offline spoof.", saveInConfig: true);
		buttonCategory.AddToggleButton("Eco\nSpoof", () =>
		{
			Config.EcoSpoof = true;
		}, () =>
		{
			Config.EcoSpoof = false;
		}, "Store items (VRC+ / bought) count as owned.", saveInConfig: true);
	}
}
