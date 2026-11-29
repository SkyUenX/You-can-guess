using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class BreakNHaulMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Break-n-Haul");
		ButtonCategory buttonCategory = Page.AddCategory("Money");
		buttonCategory.AddSingleButton("+10K", () =>
		{
			BreakNHaul.AddCash(10000);
		}, "Add 10,000 cash and save (verified working).");
		buttonCategory.AddSingleButton("+100K", () =>
		{
			BreakNHaul.AddCash(100000);
		}, "Add 100,000 cash and save.");
		buttonCategory.AddSingleButton("+1M", () =>
		{
			BreakNHaul.AddCash(1000000);
		}, "Add 1,000,000 cash and save.");
		buttonCategory.AddToggleButton("Cash\nLoop", () =>
		{
			BreakNHaul.SetCashLoop(on: true);
		}, () =>
		{
			BreakNHaul.SetCashLoop(on: false);
		}, "Adds 100k/sec while on; saves when you turn it off.");
		buttonCategory.AddSingleButton("Force\nSave", BreakNHaul.ForceSave, "Writes persistence to disk now.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Unlocks");
		buttonCategory2.AddSingleButton("Unlock\nAll", BreakNHaul.UnlockAll, "All vehicles, all perks, 99x double-pay and hall-pass. Saves.");
		buttonCategory2.AddSingleButton("All\nVehicles", BreakNHaul.GrantVehicles, "Own every getaway vehicle.");
		buttonCategory2.AddSingleButton("Double\nPay x99", BreakNHaul.SetDoublePay, "Sets double-pay tokens to 99.");
		buttonCategory2.AddSingleButton("Hall Pass\nx99", BreakNHaul.SetHallPass, "Sets hall-pass tokens to 99.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Game (in a run)");
		buttonCategory3.AddSingleButton("Request\nGetaway", BreakNHaul.RequestGetaway, "Calls the getaway - only works during an active run.");
		buttonCategory3.AddSingleButton("Ready", BreakNHaul.RequestReady, "Marks you ready - in the planning lobby.");
		buttonCategory3.AddSingleButton("Release\nAll", BreakNHaul.ReleaseAll, "Releases everyone detained - during a run.");
		buttonCategory3.AddSingleButton("End\nRun", BreakNHaul.EndRun, "Ends the current run - only works mid-run.");
		Page.AddCategory("ESP").AddToggleButton("Loot ESP", () =>
		{
			BreakNHaul.SetLootESP(on: true);
		}, () =>
		{
			BreakNHaul.SetLootESP(on: false);
		}, "Highlights cash, coins, gold and other valuables in gold during a run.");
	}
}
