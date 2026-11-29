using Karma.Api;

namespace Karma.Menus;

internal class Lobby
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Lobby");
		ButtonCategory buttonCategory = Page.AddCategory("Utilities");
		buttonCategory.AddToggleButton("", () =>
		{
		}, () =>
		{
		}, "");
		buttonCategory.AddSingleButton("", () =>
		{
		}, "");
	}
}
