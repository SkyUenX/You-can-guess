using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class VRPoker
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("VR Poker");
		ButtonCategory buttonCategory = Page.AddCategory("Money");
		buttonCategory.AddSingleButton("Free Chips\n×4", () =>
		{
			VRPokerGame.ClaimFreeChips();
		}, "Claims the free daily chip reward 4 times, bypassing the cooldown timer.");
		buttonCategory.AddSingleButton("Free Chips\n×20", () =>
		{
			VRPokerGame.ClaimFreeChips(20);
		}, "Claims free chips 20 times — timer bypassed each time.");
		buttonCategory.AddSingleButton("Claim\nRake Pot", VRPokerGame.ClaimRakePot, "Takes the rake pot (house cut from finished hands) for yourself.");
		buttonCategory.AddSingleButton("+100K\nChips", () =>
		{
			VRPokerGame.AddChips(100000);
		}, "Injects 100,000 chips directly into your currency ledger.");
		buttonCategory.AddSingleButton("+1M\nChips", () =>
		{
			VRPokerGame.AddChips();
		}, "Injects 1,000,000 chips directly into your currency ledger.");
		buttonCategory.AddSingleButton("+10M\nChips", () =>
		{
			VRPokerGame.AddChips(10000000);
		}, "Injects 10,000,000 chips directly into your currency ledger.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Table");
		buttonCategory2.AddSingleButton("Fold All\nOthers", VRPokerGame.FoldAllOthers, "Folds every seated player at your table, leaving you as the winner (sit at the table first).");
		buttonCategory2.AddSingleButton("Steal\nPot", VRPokerGame.StealPot, "Triggers FoldToOne on the pot manager — gives the pot to the last non-folded player.");
		buttonCategory2.AddSingleButton("Force\nStart", VRPokerGame.ForceStart, "Force-starts the round at your table.");
		buttonCategory2.AddSingleButton("Reset\nTable", VRPokerGame.ResetTable, "Resets the table so players can join/leave again.");
		ButtonCategory buttonCategory3 = Page.AddCategory("ESP / Info");
		buttonCategory3.AddSingleButton("Show All\nCards", VRPokerGame.ShowAllCards, "Broadcasts a hand-reveal to all clients — everyone's hole cards become visible.");
		buttonCategory3.AddSingleButton("Seat\nInfo", VRPokerGame.SeatInfo, "Logs each seat's player name and fold state to the console.");
	}
}
