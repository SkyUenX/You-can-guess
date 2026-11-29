using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class DeflectMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("DEFLECT");
		ButtonCategory buttonCategory = Page.AddCategory("Parry");
		buttonCategory.AddToggleButton("Auto\nParry", () =>
		{
			Deflect.SetAutoParry(on: true);
		}, () =>
		{
			Deflect.SetAutoParry(on: false);
		}, "When the ball comes for you and gets close, you deflect it automatically (the game's own deflect).");
		buttonCategory.AddToggleButton("Legit Auto\nParry", () =>
		{
			Deflect.SetLegitParry(on: true);
		}, () =>
		{
			Deflect.SetLegitParry(on: false);
		}, "Parries like a person: human reaction timing, your swing cooldown, aims where you look, misses now and then. (Auto Parry overrides it.)");
		buttonCategory.AddSlider("Legit Miss %", "How many throws Legit Auto Parry lets through on purpose.", (float v) =>
		{
			Deflect.LegitMissChance = v;
		}, 0f, 30f, Deflect.LegitMissChance, floor: true, percent: false);
		buttonCategory.AddSlider("Parry Range", "How close (metres) the ball gets before Auto Parry holds your parry; it grows with ball speed.", (float v) =>
		{
			Deflect.ParryRange = v;
		}, 2f, 20f, Deflect.ParryRange, floor: true, percent: false);
		buttonCategory.AddToggleButton("Aim\nDeflect", () =>
		{
			Deflect.SetAimDeflect(on: true);
		}, () =>
		{
			Deflect.SetAimDeflect(on: false);
		}, "Auto Parry sends the ball at your Target (or the player open in the Quick Menu), otherwise the nearest player.");
		buttonCategory.AddToggleButton("No Swing\nCooldown", () =>
		{
			Deflect.SetNoSwingCooldown(on: true);
		}, () =>
		{
			Deflect.SetNoSwingCooldown(on: false);
		}, "Swing again right away (1.5 s -> 0.05 s).");
		buttonCategory.AddToggleButton("Long Parry\nWindow", () =>
		{
			Deflect.SetLongParryWindow(on: true);
		}, () =>
		{
			Deflect.SetLongParryWindow(on: false);
		}, "Each swing stays a parry for 1.2 s instead of 0.3 s.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Movement & Abilities");
		buttonCategory2.AddToggleButton("No Dash\nCooldown", () =>
		{
			Deflect.SetNoDashCooldown(on: true);
		}, () =>
		{
			Deflect.SetNoDashCooldown(on: false);
		}, "Dash every 0.25 s.");
		buttonCategory2.AddToggleButton("Super\nDash", () =>
		{
			Deflect.SetSuperDash(on: true);
		}, () =>
		{
			Deflect.SetSuperDash(on: false);
		}, "Dash speed 12 -> 30.");
		buttonCategory2.AddToggleButton("No Ability\nCooldown", () =>
		{
			Deflect.SetNoAbilityCooldown(on: true);
		}, () =>
		{
			Deflect.SetNoAbilityCooldown(on: false);
		}, "Guard, Overcharge, Pull, Stasis and Taunt every 0.25 s.");
		buttonCategory2.AddToggleButton("Long\nGuard", () =>
		{
			Deflect.SetLongGuard(on: true);
		}, () =>
		{
			Deflect.SetLongGuard(on: false);
		}, "Guard stays up 5x longer.");
		Page.AddCategory("You").AddToggleButton("Godmode", () =>
		{
			Deflect.SetGodmode(on: true);
		}, () =>
		{
			Deflect.SetGodmode(on: false);
		}, "The ball hitting you and death zones are skipped on your side.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Target");
		buttonCategory3.AddSingleButton("Pick\nTarget", () =>
		{
			Deflect.PickTarget();
		}, "Open a player in the Quick Menu, then press this: they become the target.");
		buttonCategory3.AddSingleButton("Target\nStats", () =>
		{
			Deflect.TargetStats();
		}, "Print the target's level, elo, wins, kills, deaths, games, credits and shards.");
		buttonCategory3.AddSingleButton("Copy Their\nStats", () =>
		{
			Deflect.CopyTargetStats();
		}, "Set your level, elo, wins, kills, deaths and games to the target's.");
		buttonCategory3.AddSingleButton("Freeze\nTarget", () =>
		{
			Deflect.FreezeTarget();
		}, "The game's Stasis on the target for 3 s.");
		buttonCategory3.AddToggleButton("Keep\nFrozen", () =>
		{
			Deflect.SetFreezeLoop(on: true);
		}, () =>
		{
			Deflect.SetFreezeLoop(on: false);
		}, "Stasis on the target again every 2.5 s.");
		buttonCategory3.AddToggleButton("Hunt\nTarget", () =>
		{
			Deflect.SetHuntTarget(on: true);
		}, () =>
		{
			Deflect.SetHuntTarget(on: false);
		}, "Pulls the ball to you whenever it's on someone else, then deflects it straight at the target.");
		buttonCategory3.AddSingleButton("Pull\nBall", () =>
		{
			Deflect.PullBall();
		}, "The game's Pull: the ball comes to you.");
		buttonCategory3.AddSingleButton("Teleport\nTo Target", () =>
		{
			Deflect.TeleportToTarget();
		}, "Teleport right behind the target.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Level & Rank");
		buttonCategory4.AddSingleButton("Show\nStats", () =>
		{
			Deflect.Stats();
		}, "Print your level, elo, wins, kills, deaths, games, credits and shards.");
		buttonCategory4.AddSingleButton("+1\nLevel", () =>
		{
			Deflect.AddLevels(1);
		}, "One level up.");
		buttonCategory4.AddSingleButton("+10\nLevels", () =>
		{
			Deflect.AddLevels(10);
		}, "Ten levels up.");
		buttonCategory4.AddSingleButton("+100\nLevels", () =>
		{
			Deflect.AddLevels(100);
		}, "A hundred levels up.");
		buttonCategory4.AddSingleButton("-1\nLevel", () =>
		{
			Deflect.AddLevels(-1);
		}, "One level down.");
		buttonCategory4.AddSingleButton("-10\nLevels", () =>
		{
			Deflect.AddLevels(-10);
		}, "Ten levels down.");
		buttonCategory4.AddSingleButton("+10\nElo", () =>
		{
			Deflect.AddStat("elo", 10L);
		}, "Elo +10.");
		buttonCategory4.AddSingleButton("+100\nElo", () =>
		{
			Deflect.AddStat("elo", 100L);
		}, "Elo +100.");
		buttonCategory4.AddSingleButton("-10\nElo", () =>
		{
			Deflect.AddStat("elo", -10L);
		}, "Elo -10.");
		buttonCategory4.AddSingleButton("-100\nElo", () =>
		{
			Deflect.AddStat("elo", -100L);
		}, "Elo -100.");
		buttonCategory4.AddSingleButton("Max\nRank", () =>
		{
			Deflect.SetStat("elo", 1600L);
		}, "Elo 1600: max rank (from 1500).");
		StatSteps("Wins", "wins");
		StatSteps("Kills", "kills");
		StatSteps("Deaths", "deaths");
		StatSteps("Games Played", "gamesPlayed");
		ButtonCategory buttonCategory5 = Page.AddCategory("Money");
		buttonCategory5.AddSingleButton("+1,000\nCredits", () =>
		{
			Deflect.Give("credits", 1000);
		}, "Add 1,000 credits (your VRChat PlayerData).");
		buttonCategory5.AddSingleButton("+10,000\nCredits", () =>
		{
			Deflect.Give("credits", 10000);
		}, "Add 10,000 credits.");
		buttonCategory5.AddSingleButton("+100,000\nCredits", () =>
		{
			Deflect.Give("credits", 100000);
		}, "Add 100,000 credits.");
		buttonCategory5.AddSingleButton("-10,000\nCredits", () =>
		{
			Deflect.Give("credits", -10000);
		}, "Take 10,000 credits away.");
		buttonCategory5.AddSingleButton("+100\nShards", () =>
		{
			Deflect.Give("shards", 100);
		}, "Add 100 shards.");
		buttonCategory5.AddSingleButton("+1,000\nShards", () =>
		{
			Deflect.Give("shards", 1000);
		}, "Add 1,000 shards.");
		buttonCategory5.AddSingleButton("+10,000\nShards", () =>
		{
			Deflect.Give("shards", 10000);
		}, "Add 10,000 shards.");
		buttonCategory5.AddSingleButton("-1,000\nShards", () =>
		{
			Deflect.Give("shards", -1000);
		}, "Take 1,000 shards away.");
	}

	private static void StatSteps(string title, string key)
	{
		ButtonCategory buttonCategory = Page.AddCategory(title);
		int[] array = new int[5] { 1, 10, 100, -1, -10 };
		foreach (int num in array)
		{
			int step = num;
			buttonCategory.AddSingleButton(((step > 0) ? "+" : "") + step + "\n" + title, () =>
			{
				Deflect.AddStat(key, step);
			}, $"{title} {((step > 0) ? "+" : "")}{step}.");
		}
		buttonCategory.AddSingleButton("Reset\n" + title, () =>
		{
			Deflect.SetStat(key, 0L);
		}, title + " back to 0.");
	}
}
