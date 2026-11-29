using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class PrisonEscape
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Prison Escape");
		ButtonCategory buttonCategory = Page.AddCategory("Game");
		buttonCategory.AddSingleButton("Force\nStart", PrisonEscapeGame.ForceStart, "Starts the game now.");
		buttonCategory.AddSingleButton("Start\nCountdown", PrisonEscapeGame.StartCountdown, "Starts the game countdown.");
		buttonCategory.AddSingleButton("Force\nEnd", PrisonEscapeGame.ForceEnd, "Ends the game.");
		buttonCategory.AddSingleButton("Abort\nGame", PrisonEscapeGame.AbortGame, "Aborts the current game.");
		buttonCategory.AddSingleButton("Guards\nWin", PrisonEscapeGame.GuardsWin, "Guards win.");
		buttonCategory.AddSingleButton("Prisoners\nWin", PrisonEscapeGame.PrisonersWin, "Prisoners win.");
		buttonCategory.AddSingleButton("Take\nKeycard", PrisonEscapeGame.TakeKeycard, "Takes the guards' keycard.");
		buttonCategory.AddSingleButton("Reset\nScene", PrisonEscapeGame.ResetScene, "Resets the scene.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Doors / Power / Fire");
		buttonCategory2.AddSingleButton("Open Cell\nDoors", PrisonEscapeGame.OpenCellDoors, "Opens the cell doors.");
		buttonCategory2.AddSingleButton("Open All\nCells", PrisonEscapeGame.OpenAllCellDoors, "Opens every cell door.");
		buttonCategory2.AddSingleButton("Close All\nCells", PrisonEscapeGame.CloseAllCellDoors, "Closes every cell door.");
		buttonCategory2.AddSingleButton("Open\nGate", PrisonEscapeGame.OpenGate, "Opens the main gate.");
		buttonCategory2.AddSingleButton("Close\nGate", PrisonEscapeGame.CloseGate, "Closes the main gate.");
		buttonCategory2.AddSingleButton("Power\nOff", PrisonEscapeGame.PowerOff, "Cuts the power.");
		buttonCategory2.AddSingleButton("Power\nOn", PrisonEscapeGame.PowerOn, "Restores the power.");
		buttonCategory2.AddSingleButton("Start\nFire", PrisonEscapeGame.StartFire, "Sets the prison on fire.");
		buttonCategory2.AddSingleButton("Stop\nFire", PrisonEscapeGame.StopFire, "Puts the fire out.");
		buttonCategory2.AddSingleButton("Alarm\nOn", PrisonEscapeGame.AlarmOn, "Sounds the alarm.");
		buttonCategory2.AddSingleButton("Alarm\nOff", PrisonEscapeGame.AlarmOff, "Silences the alarm.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Cheats");
		buttonCategory3.AddToggleButton("God\nMode", () =>
		{
			PrisonEscapeGame.SetGodMode(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetGodMode(on: false);
		}, "Turns off everyone else's damage sync so their hits don't land on you.");
		buttonCategory3.AddToggleButton("Gold\nGuns", () =>
		{
			PrisonEscapeGame.SetGoldGuns(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetGoldGuns(on: false);
		}, "Gives you gold guns (kept on every few seconds).");
		buttonCategory3.AddToggleButton("Remove\nDoors", () =>
		{
			PrisonEscapeGame.SetRemoveDoors(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetRemoveDoors(on: false);
		}, "Removes the prison doors and cells (for you).");
		buttonCategory3.AddToggleButton("Hitbox\nESP", () =>
		{
			PrisonEscapeGame.SetHitboxESP(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetHitboxESP(on: false);
		}, "Highlights everyone's hitbox: guards blue, prisoners orange.");
		buttonCategory3.AddToggleButton("Laser\nSights", () =>
		{
			PrisonEscapeGame.SetLasers(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetLasers(on: false);
		}, "Red laser from every held gun to where it's aiming.");
		buttonCategory3.AddToggleButton("Money\nESP", () =>
		{
			PrisonEscapeGame.SetMoneyESP(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetMoneyESP(on: false);
		}, "Highlights the money green.");
		buttonCategory3.AddToggleButton("Remove Height\nChecker", () =>
		{
			PrisonEscapeGame.AutoHeightChecker = true;
		}, () =>
		{
			PrisonEscapeGame.AutoHeightChecker = false;
		}, "Removes the world's avatar height checker whenever it appears.", saveInConfig: true, defaultState: true);
		ButtonCategory buttonCategory4 = Page.AddCategory("Super Weapons");
		buttonCategory4.AddSingleButton("Super\nEverything", PrisonEscapeGame.SuperEverything, "Every gun below at once.");
		buttonCategory4.AddSingleButton("Super\nPistols", PrisonEscapeGame.SuperPistols, "No reload or fire delay on the pistols.");
		buttonCategory4.AddSingleButton("Super\nShotgun", PrisonEscapeGame.SuperShotgun, "No reload or fire delay on the shotguns.");
		buttonCategory4.AddSingleButton("Super\nRevolver", PrisonEscapeGame.SuperRevolver, "No reload or fire delay on the revolver.");
		buttonCategory4.AddSingleButton("Super\nMagnum", PrisonEscapeGame.SuperMagnum, "No reload or fire delay on the magnum.");
		buttonCategory4.AddSingleButton("Super\nSniper", PrisonEscapeGame.SuperSniper, "No reload or fire delay on the snipers, no desktop scope.");
		buttonCategory4.AddSingleButton("Super\nKnives", PrisonEscapeGame.SuperKnives, "No delay on the knives, guards can use them, they stay in your hand.");
		buttonCategory4.AddSingleButton("M4A1\nReload", PrisonEscapeGame.M4A1, "Instant reload on the M4A1s.");
		buttonCategory4.AddSingleButton("SMG\nReload", PrisonEscapeGame.SMG, "Instant reload on the SMGs.");
		buttonCategory4.AddSingleButton("AK47\nReload", PrisonEscapeGame.AK47, "Instant reload on the AK47.");
		buttonCategory4.AddSingleButton("P90\nReload", PrisonEscapeGame.P90, "Instant reload on the P90.");
		buttonCategory4.AddSingleButton("LMG\nReload", PrisonEscapeGame.LMG, "Instant reload on the LMG.");
		ButtonCategory buttonCategory5 = Page.AddCategory("Bring Items");
		buttonCategory5.AddSingleButton("Pistol", () =>
		{
			PrisonEscapeGame.Bring("Items/Static Guns/Pistol", 12);
		}, "Brings the next pistol to you.");
		buttonCategory5.AddSingleButton("Shotgun", () =>
		{
			PrisonEscapeGame.Bring("Items/Static Guns/Shotgun", 4);
		}, "Brings the next shotgun to you.");
		buttonCategory5.AddSingleButton("SMG", () =>
		{
			PrisonEscapeGame.Bring("Items/Static Guns/SMG", 4);
		}, "Brings the next SMG to you.");
		buttonCategory5.AddSingleButton("M4A1", () =>
		{
			PrisonEscapeGame.Bring("Items/Static Guns/M4A1", 4);
		}, "Brings the next M4A1 to you.");
		buttonCategory5.AddSingleButton("Sniper", () =>
		{
			PrisonEscapeGame.Bring("Items/Static Guns/Sniper", 2);
		}, "Brings the next sniper to you.");
		buttonCategory5.AddSingleButton("Magnum", () =>
		{
			PrisonEscapeGame.Bring("Items/Static Guns/Magnum");
		}, "Brings the magnum to you.");
		buttonCategory5.AddSingleButton("Revolver", () =>
		{
			PrisonEscapeGame.Bring("Items/Random Guns/Revolver");
		}, "Brings the revolver to you.");
		buttonCategory5.AddSingleButton("AK47", () =>
		{
			PrisonEscapeGame.Bring("Crates/Large Rewards/AK47");
		}, "Brings the AK47 to you.");
		buttonCategory5.AddSingleButton("P90", () =>
		{
			PrisonEscapeGame.Bring("Crates/Large Rewards/P90");
		}, "Brings the P90 to you.");
		buttonCategory5.AddSingleButton("LMG", () =>
		{
			PrisonEscapeGame.Bring("Crates/Large Rewards/LMG");
		}, "Brings the LMG to you.");
		buttonCategory5.AddSingleButton("RPG", () =>
		{
			PrisonEscapeGame.Bring("Crates/Large Rewards/RPG", 2);
		}, "Brings the next RPG to you.");
		buttonCategory5.AddSingleButton("Knife", () =>
		{
			PrisonEscapeGame.Bring("Items/Knives/Knife", 5);
		}, "Brings the next knife to you.");
		buttonCategory5.AddSingleButton("Machete", () =>
		{
			PrisonEscapeGame.Bring("Crates/Large Rewards/Machete");
		}, "Brings the machete to you.");
		buttonCategory5.AddSingleButton("Broom", () =>
		{
			PrisonEscapeGame.Bring("Crates/Large Rewards/Broomstick", 1, 0.5f);
		}, "Brings the broom to you.");
		buttonCategory5.AddSingleButton("Armor", () =>
		{
			PrisonEscapeGame.Bring("Crates/Small Rewards/Armor", 3);
		}, "Brings the next armor to you.");
		buttonCategory5.AddSingleButton("Keycards", PrisonEscapeGame.BringKeycards, "Brings every keycard to you.");
		ButtonCategory buttonCategory6 = Page.AddCategory("Scoreboard (Me)");
		buttonCategory6.AddSingleButton("+ Points", () =>
		{
			PrisonEscapeGame.ScoreMe("__0__AddPoints");
		}, "Adds points to your scorecard.");
		buttonCategory6.AddToggleButton("Points\nLoop", () =>
		{
			PrisonEscapeGame.PointsLoop = true;
		}, () =>
		{
			PrisonEscapeGame.PointsLoop = false;
		}, "Keeps adding points to your scorecard.");
		buttonCategory6.AddSingleButton("+ Guard\nKill", () =>
		{
			PrisonEscapeGame.ScoreMe("_AddGuardKill");
		}, "Adds a guard kill.");
		buttonCategory6.AddSingleButton("+ Prisoner\nKill", () =>
		{
			PrisonEscapeGame.ScoreMe("__0__AddPrisKill");
		}, "Adds a prisoner kill.");
		buttonCategory6.AddSingleButton("+ Escape\nWin", () =>
		{
			PrisonEscapeGame.ScoreMe("_AddEscape");
		}, "Adds an escape win.");
		buttonCategory6.AddSingleButton("+ Guard\nWin", () =>
		{
			PrisonEscapeGame.ScoreMe("_AddWin");
		}, "Adds a guard win.");
		buttonCategory6.AddSingleButton("Clear\nScorecard", () =>
		{
			PrisonEscapeGame.ScoreMe("__0__ClearScorecard");
		}, "Clears your scorecard.");
		ButtonCategory buttonCategory7 = Page.AddCategory("Scoreboard (Selected Player)");
		buttonCategory7.AddSingleButton("+ Points", () =>
		{
			PrisonEscapeGame.ScoreSelected("__0__AddPoints");
		}, "Adds points to the selected player's scorecard.");
		buttonCategory7.AddSingleButton("+ Guard\nKill", () =>
		{
			PrisonEscapeGame.ScoreSelected("_AddGuardKill");
		}, "Adds a guard kill to the selected player.");
		buttonCategory7.AddSingleButton("+ Prisoner\nKill", () =>
		{
			PrisonEscapeGame.ScoreSelected("__0__AddPrisKill");
		}, "Adds a prisoner kill to the selected player.");
		buttonCategory7.AddSingleButton("+ Escape\nWin", () =>
		{
			PrisonEscapeGame.ScoreSelected("_AddEscape");
		}, "Adds an escape win to the selected player.");
		buttonCategory7.AddSingleButton("+ Guard\nWin", () =>
		{
			PrisonEscapeGame.ScoreSelected("_AddWin");
		}, "Adds a guard win to the selected player.");
		buttonCategory7.AddSingleButton("Clear\nScorecard", () =>
		{
			PrisonEscapeGame.ScoreSelected("__0__ClearScorecard");
		}, "Clears the selected player's scorecard.");
		ButtonCategory buttonCategory8 = Page.AddCategory("Scoreboard (Everyone)");
		buttonCategory8.AddToggleButton("Chaos\n(All Events)", () =>
		{
			PrisonEscapeGame.ChaosAll = true;
		}, () =>
		{
			PrisonEscapeGame.ChaosAll = false;
		}, "Spams Guard Kill All + Prisoner Kill All + Escape Win All + Guard Win All to everyone every 0.1 s.");
		buttonCategory8.AddSingleButton("+ Points\nAll", () =>
		{
			PrisonEscapeGame.ScoreAll("__0__AddPoints");
		}, "Adds points to everyone.");
		buttonCategory8.AddSingleButton("+ Guard\nKill All", () =>
		{
			PrisonEscapeGame.ScoreAll("_AddGuardKill");
		}, "Adds a guard kill to everyone.");
		buttonCategory8.AddSingleButton("+ Prisoner\nKill All", () =>
		{
			PrisonEscapeGame.ScoreAll("__0__AddPrisKill");
		}, "Adds a prisoner kill to everyone.");
		buttonCategory8.AddSingleButton("+ Escape\nWin All", () =>
		{
			PrisonEscapeGame.ScoreAll("_AddEscape");
		}, "Adds an escape win to everyone.");
		buttonCategory8.AddSingleButton("+ Guard\nWin All", () =>
		{
			PrisonEscapeGame.ScoreAll("_AddWin");
		}, "Adds a guard win to everyone.");
		buttonCategory8.AddSingleButton("Clear All\nScorecards", () =>
		{
			PrisonEscapeGame.ScoreAll("__0__ClearScorecard");
		}, "Clears every scorecard.");
		ButtonCategory buttonCategory9 = Page.AddCategory("Misc");
		buttonCategory9.AddSingleButton("Free\nCrates", PrisonEscapeGame.FreeCrates, "Every crate opens for free (guards too).");
		buttonCategory9.AddSingleButton("TP Money", PrisonEscapeGame.TPMoney, "Teleports all the money to you.");
		buttonCategory9.AddSingleButton("Remove Height\nChecker", PrisonEscapeGame.RemoveHeightChecker, "Removes the avatar height checker now.");
	}
}
