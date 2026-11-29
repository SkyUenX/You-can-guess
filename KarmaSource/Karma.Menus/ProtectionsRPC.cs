using Karma.Api;
using Karma.Core;

namespace Karma.Menus;

internal class ProtectionsRPC
{
	public static MenuPage Page;

	public static ToggleButton BlockAllRPCs;

	public static void Initialize()
	{
		Page = new MenuPage("Protections RPC");
		ButtonCategory buttonCategory = Page.AddCategory("");
		BlockAllRPCs = buttonCategory.AddToggleButton("Block all", () =>
		{
			Config.BlockAllRPCS = true;
		}, () =>
		{
			Config.BlockAllRPCS = false;
		}, "Will block all udon rpcs.", saveInConfig: true);
		buttonCategory.AddToggleButton("Anti Spam", () =>
		{
		}, () =>
		{
		}, "Will block all rpcs above the spam limit.");
	}
}
