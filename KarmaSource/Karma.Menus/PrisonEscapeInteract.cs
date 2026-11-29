using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class PrisonEscapeInteract
{
	public static MenuPage Page;

	public static void Refresh()
	{
		if (Page == null)
		{
			return;
		}
		foreach (ToggleButton toggle in Page.Toggles)
		{
			toggle.SetToggleState(state: false, invoke: true);
		}
	}

	public static void Initialize()
	{
		Page = new MenuPage("Prison Escape Target");
		ButtonCategory buttonCategory = Page.AddCategory("Scoreboard");
		buttonCategory.AddSingleButton("+ Points", () =>
		{
			PrisonEscapeGame.ScoreSelected("__0__AddPoints");
		}, "Adds points to their scorecard.");
		buttonCategory.AddToggleButton("Points\nLoop", () =>
		{
			PrisonEscapeGame.SetTargetPointsLoop(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetTargetPointsLoop(on: false);
		}, "Keeps adding points to their scorecard.");
		buttonCategory.AddSingleButton("+ Guard\nKill", () =>
		{
			PrisonEscapeGame.ScoreSelected("_AddGuardKill");
		}, "Adds a guard kill to them.");
		buttonCategory.AddSingleButton("+ Prisoner\nKill", () =>
		{
			PrisonEscapeGame.ScoreSelected("__0__AddPrisKill");
		}, "Adds a prisoner kill to them.");
		buttonCategory.AddSingleButton("+ Escape\nWin", () =>
		{
			PrisonEscapeGame.ScoreSelected("_AddEscape");
		}, "Adds an escape win to them.");
		buttonCategory.AddSingleButton("+ Guard\nWin", () =>
		{
			PrisonEscapeGame.ScoreSelected("_AddWin");
		}, "Adds a guard win to them.");
		buttonCategory.AddSingleButton("Clear\nScorecard", () =>
		{
			PrisonEscapeGame.ScoreSelected("__0__ClearScorecard");
		}, "Clears their scorecard.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Give Items");
		buttonCategory2.AddSingleButton("Pistol", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Static Guns/Pistol", 12);
		}, "Puts the next pistol at their feet.");
		buttonCategory2.AddSingleButton("Shotgun", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Static Guns/Shotgun", 4);
		}, "Puts the next shotgun at their feet.");
		buttonCategory2.AddSingleButton("SMG", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Static Guns/SMG", 4);
		}, "Puts the next SMG at their feet.");
		buttonCategory2.AddSingleButton("M4A1", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Static Guns/M4A1", 4);
		}, "Puts the next M4A1 at their feet.");
		buttonCategory2.AddSingleButton("Sniper", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Static Guns/Sniper", 2);
		}, "Puts the next sniper at their feet.");
		buttonCategory2.AddSingleButton("Magnum", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Static Guns/Magnum");
		}, "Puts the magnum at their feet.");
		buttonCategory2.AddSingleButton("Revolver", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Random Guns/Revolver");
		}, "Puts the revolver at their feet.");
		buttonCategory2.AddSingleButton("AK47", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Large Rewards/AK47");
		}, "Puts the AK47 at their feet.");
		buttonCategory2.AddSingleButton("P90", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Large Rewards/P90");
		}, "Puts the P90 at their feet.");
		buttonCategory2.AddSingleButton("LMG", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Large Rewards/LMG");
		}, "Puts the LMG at their feet.");
		buttonCategory2.AddSingleButton("RPG", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Large Rewards/RPG", 2);
		}, "Puts the next RPG at their feet.");
		buttonCategory2.AddSingleButton("Knife", () =>
		{
			PrisonEscapeGame.GiveTarget("Items/Knives/Knife", 5);
		}, "Puts the next knife at their feet.");
		buttonCategory2.AddSingleButton("Machete", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Large Rewards/Machete");
		}, "Puts the machete at their feet.");
		buttonCategory2.AddSingleButton("Broom", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Large Rewards/Broomstick", 1, 0.5f);
		}, "Puts the broom at their feet.");
		buttonCategory2.AddSingleButton("Armor", () =>
		{
			PrisonEscapeGame.GiveTarget("Crates/Small Rewards/Armor", 3);
		}, "Puts the next armor at their feet.");
		buttonCategory2.AddSingleButton("Keycards", PrisonEscapeGame.GiveTargetKeycards, "Puts every keycard at their feet.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Player");
		buttonCategory3.AddSingleButton("Teleport\nTo", PrisonEscapeGame.TeleportToTarget, "Teleports you to them.");
		buttonCategory3.AddToggleButton("Hitbox\nHighlight", () =>
		{
			PrisonEscapeGame.SetTargetHitbox(on: true);
		}, () =>
		{
			PrisonEscapeGame.SetTargetHitbox(on: false);
		}, "Highlights just their hitbox (blue guard / orange prisoner).");
	}
}
