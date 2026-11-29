using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class DeflectInteract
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
		Page = new MenuPage("DEFLECT Target");
		ButtonCategory buttonCategory = Page.AddCategory("Ball");
		buttonCategory.AddToggleButton("Hunt\nThem", () =>
		{
			Deflect.SetHuntTarget(on: true);
		}, () =>
		{
			Deflect.SetHuntTarget(on: false);
		}, "Pulls the ball to you whenever it's on someone else, then deflects it straight at them.");
		buttonCategory.AddToggleButton("Deflect\nAt Them", () =>
		{
			Deflect.SetAimDeflect(on: true);
			Deflect.SetAutoParry(on: true);
		}, () =>
		{
			Deflect.SetAimDeflect(on: false);
			Deflect.SetAutoParry(on: false);
		}, "Auto Parry with every deflect aimed at them.");
		buttonCategory.AddSingleButton("Pull\nBall", () =>
		{
			Deflect.PullBall();
		}, "The game's Pull: the ball comes to you.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Freeze");
		buttonCategory2.AddSingleButton("Freeze\n3 s", () =>
		{
			Deflect.FreezeTarget();
		}, "The game's Stasis on them for 3 s.");
		buttonCategory2.AddSingleButton("Freeze\n10 s", () =>
		{
			Deflect.FreezeTarget(10000);
		}, "Stasis for 10 s (the game may cap it).");
		buttonCategory2.AddToggleButton("Keep\nFrozen", () =>
		{
			Deflect.SetFreezeLoop(on: true);
		}, () =>
		{
			Deflect.SetFreezeLoop(on: false);
		}, "Stasis on them again every 2.5 s.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Stats");
		buttonCategory3.AddSingleButton("Their\nStats", () =>
		{
			Deflect.TargetStats();
		}, "Their level, elo, wins, kills, deaths, games, credits and shards.");
		buttonCategory3.AddSingleButton("Copy Their\nStats", () =>
		{
			Deflect.CopyTargetStats();
		}, "Set your level, elo, wins, kills, deaths and games to theirs.");
		Page.AddCategory("Player").AddSingleButton("Teleport\nTo", () =>
		{
			Deflect.TeleportToTarget();
		}, "Teleport right behind them.");
	}

	public static void Open()
	{
		Deflect.PickTarget();
		Page.Open();
	}
}
