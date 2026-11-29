using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class StealAnEggMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Steal an egg!");
		ButtonCategory buttonCategory = Page.AddCategory("Teleport");
		buttonCategory.AddSingleButton("Nearest\nEgg", () =>
		{
			StealAnEgg.TeleportNearestEgg();
		}, "Teleport to the nearest egg up for grabs (nest or loose).");
		buttonCategory.AddSingleButton("Hub", () =>
		{
			StealAnEgg.TeleportHome();
		}, "Teleport back to the hub.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Biomes");
		(string, string)[] biomes = StealAnEgg.Biomes;
		for (int num = 0; num < biomes.Length; num++)
		{
			(string, string) tuple = biomes[num];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string b = item;
			buttonCategory2.AddSingleButton(item2.Replace(" ", "\n"), () =>
			{
				StealAnEgg.TeleportBiome(b);
			}, "Teleport to " + item2 + ".");
		}
		ButtonCategory buttonCategory3 = Page.AddCategory("Coins (risky)");
		buttonCategory3.AddSingleButton("+10K", () =>
		{
			StealAnEgg.AddCoins(10000.0);
		}, "Add 10,000 coins. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		buttonCategory3.AddSingleButton("+1M", () =>
		{
			StealAnEgg.AddCoins(1000000.0);
		}, "Add 1,000,000 coins. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		buttonCategory3.AddSingleButton("+100M", () =>
		{
			StealAnEgg.AddCoins(100000000.0);
		}, "Add 100,000,000 coins. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		buttonCategory3.AddSingleButton("+10B", () =>
		{
			StealAnEgg.AddCoins(10000000000.0);
		}, "Add 10,000,000,000 coins. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Speed (risky)");
		buttonCategory4.AddSingleButton("+1K", () =>
		{
			StealAnEgg.AddSpeed(1000.0);
		}, "Add 1,000 speed. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		buttonCategory4.AddSingleButton("+100K", () =>
		{
			StealAnEgg.AddSpeed(100000.0);
		}, "Add 100,000 speed. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		buttonCategory4.AddSingleButton("+10M", () =>
		{
			StealAnEgg.AddSpeed(10000000.0);
		}, "Add 10,000,000 speed (opens every biome gate). The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
		Page.AddCategory("Unlocks (risky)").AddSingleButton("Unlock\nAll", () =>
		{
			StealAnEgg.UnlockAll();
		}, "Own every bat, trail and treadmill. The world can query and report your save (AdminInbox), so odd numbers can get you flagged.");
	}
}
