using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class FindTheNeedleMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Find the Needle");
		Page.AddCategory("ESP").AddToggleButton("Needle\nESP", () =>
		{
			FindTheNeedle.NeedleEsp = true;
		}, () =>
		{
			FindTheNeedle.NeedleEsp = false;
		}, "Highlights the real needle through the haystack.");
		Page.AddCategory("Teleport").AddSingleButton("To\nNeedle", () =>
		{
			FindTheNeedle.TeleportToNeedle();
		}, "Teleport directly to the real needle.");
		ButtonCategory buttonCategory = Page.AddCategory("Gems (risky)");
		buttonCategory.AddSingleButton("+100", () =>
		{
			FindTheNeedle.AddGems(100L);
		}, "Add 100 gems. CheatWatch is active — large jumps may flag you.");
		buttonCategory.AddSingleButton("+1K", () =>
		{
			FindTheNeedle.AddGems(1000L);
		}, "Add 1,000 gems. CheatWatch is active — large jumps may flag you.");
		buttonCategory.AddSingleButton("+10K", () =>
		{
			FindTheNeedle.AddGems(10000L);
		}, "Add 10,000 gems. CheatWatch is active — large jumps may flag you.");
		buttonCategory.AddSingleButton("+100K", () =>
		{
			FindTheNeedle.AddGems(100000L);
		}, "Add 100,000 gems. CheatWatch is active — large jumps may flag you.");
	}
}
