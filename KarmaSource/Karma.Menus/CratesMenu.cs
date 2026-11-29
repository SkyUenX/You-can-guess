using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class CratesMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("A Game About Crates");
		ButtonCategory buttonCategory = Page.AddCategory("Credits (session)");
		buttonCategory.AddSingleButton("+10K", () =>
		{
			CratesGame.AddCredits(10000f);
		}, "Add 10,000 credits. Session boost - the world's encrypted save isn't force-written, so it may not persist a rejoin.");
		buttonCategory.AddSingleButton("+1M", () =>
		{
			CratesGame.AddCredits(1000000f);
		}, "Add 1,000,000 credits. Session boost - the world's encrypted save isn't force-written, so it may not persist a rejoin.");
		buttonCategory.AddSingleButton("+100M", () =>
		{
			CratesGame.AddCredits(100000000f);
		}, "Add 100,000,000 credits. Session boost - the world's encrypted save isn't force-written, so it may not persist a rejoin.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Every Currency (session)");
		buttonCategory2.AddSingleButton("+10K\nAll", () =>
		{
			CratesGame.AddEvery(10000f);
		}, "Add 10,000 to every currency (orbs, tokens, shards, credits). Session boost - the world's encrypted save isn't force-written, so it may not persist a rejoin.");
		buttonCategory2.AddSingleButton("+1M\nAll", () =>
		{
			CratesGame.AddEvery(1000000f);
		}, "Add 1,000,000 to every currency. Session boost - the world's encrypted save isn't force-written, so it may not persist a rejoin.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Selling");
		buttonCategory3.AddSingleButton("Sell\nAll", () =>
		{
			CratesGame.SellAll();
		}, "Sell every item in your inventory (the game's Sell All).");
		buttonCategory3.AddToggleButton("Auto\nSell", () =>
		{
			CratesGame.SetAutoSell(on: true);
		}, () =>
		{
			CratesGame.SetAutoSell(on: false);
		}, "Sell everything every 5 s (the game's Sell All).");
		string[] array = new string[6] { "Common", "Uncommon", "Rare", "Epic", "Legendary", "Exotic" };
		foreach (string text in array)
		{
			string rarity = text;
			buttonCategory3.AddSingleButton("Sell\n" + text, () =>
			{
				CratesGame.SellRarity(rarity);
			}, "Sell every " + text.ToLowerInvariant() + " item.");
		}
	}
}
