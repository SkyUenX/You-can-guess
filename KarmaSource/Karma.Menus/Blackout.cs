using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class Blackout
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Blackout");
		ButtonCategory buttonCategory = Page.AddCategory("Cheats");
		buttonCategory.AddToggleButton("God Mode", () =>
		{
			BlackoutGame.SetGodMode(on: true);
		}, () =>
		{
			BlackoutGame.SetGodMode(on: false);
		}, "Turns off everyone else's damage sync so their hits don't land on you.");
		buttonCategory.AddToggleButton("Fullbright", () =>
		{
			BlackoutGame.SetFullbright(on: true);
		}, () =>
		{
			BlackoutGame.SetFullbright(on: false);
		}, "Keeps the lit mansion and no black screen during a blackout (for you).");
		buttonCategory.AddToggleButton("Walk Through\nDoors", () =>
		{
			BlackoutGame.SetWalkThroughDoors(on: true);
		}, () =>
		{
			BlackoutGame.SetWalkThroughDoors(on: false);
		}, "Turns the doors' collision off for you.");
		buttonCategory.AddToggleButton("Remove Height\nChecker", () =>
		{
			BlackoutGame.AutoHeightChecker = true;
		}, () =>
		{
			BlackoutGame.AutoHeightChecker = false;
		}, "Turns the world's avatar height checker off whenever it's on.", saveInConfig: true, defaultState: true);
		ButtonCategory buttonCategory2 = Page.AddCategory("ESP");
		buttonCategory2.AddToggleButton("Hitbox ESP", () =>
		{
			BlackoutGame.SetHitboxESP(on: true);
		}, () =>
		{
			BlackoutGame.SetHitboxESP(on: false);
		}, "Everyone's hitbox by role: murderer red, investigator blue, guest white.");
		buttonCategory2.AddToggleButton("Item ESP", () =>
		{
			BlackoutGame.SetItemESP(on: true);
		}, () =>
		{
			BlackoutGame.SetItemESP(on: false);
		}, "Guns, weapons, poison and traps yellow.");
		buttonCategory2.AddToggleButton("Key ESP", () =>
		{
			BlackoutGame.SetKeyESP(on: true);
		}, () =>
		{
			BlackoutGame.SetKeyESP(on: false);
		}, "Keys light blue.");
		buttonCategory2.AddToggleButton("Clue ESP", () =>
		{
			BlackoutGame.SetClueESP(on: true);
		}, () =>
		{
			BlackoutGame.SetClueESP(on: false);
		}, "Clues, safe pages and death diaries green.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Game");
		buttonCategory3.AddSingleButton("Start\nCountdown", BlackoutGame.StartCountdown, "Starts the round countdown for everyone.");
		buttonCategory3.AddSingleButton("Force\nStart", BlackoutGame.ForceStart, "Starts the round now (takes the game state's ownership).");
		buttonCategory3.AddSingleButton("Abort\nGame", BlackoutGame.AbortGame, "Aborts the round.");
		buttonCategory3.AddSingleButton("End\nGame", BlackoutGame.EndGame, "Ends the round.");
		buttonCategory3.AddSingleButton("Murderers\nWin", BlackoutGame.MurderersWin, "Murderers win.");
		buttonCategory3.AddSingleButton("Reroll\nTeams", BlackoutGame.RerollTeams, "Reassigns everyone's roles.");
		buttonCategory3.AddSingleButton("Show Team\nTags", BlackoutGame.ShowTeamTags, "Shows the team tags over players (for you).");
		ButtonCategory buttonCategory4 = Page.AddCategory("Power / Blackout");
		buttonCategory4.AddSingleButton("Power\nOff", BlackoutGame.PowerOff, "Turns the power off.");
		buttonCategory4.AddSingleButton("Power\nOn", BlackoutGame.PowerOn, "Turns the power on.");
		buttonCategory4.AddSingleButton("Start\nBlackout", BlackoutGame.StartBlackout, "Starts the blackout timer.");
		buttonCategory4.AddSingleButton("Play\nGramophone", BlackoutGame.PlayGramophone, "Starts the gramophone.");
		buttonCategory4.AddSingleButton("Spawn Grim\nReaper", BlackoutGame.SpawnReaper, "Spawns the grim reaper (ritual).");
		buttonCategory4.AddSingleButton("Despawn\nReaper", BlackoutGame.DespawnReaper, "Removes the grim reaper.");
		ButtonCategory buttonCategory5 = Page.AddCategory("Collect");
		buttonCategory5.AddSingleButton("Collect\nEverything", BlackoutGame.CollectEverything, "Takes every live key, clue, safe page, death diary, music sheet and seed packet.");
		buttonCategory5.AddSingleButton("Keys", BlackoutGame.CollectKeys, "Takes every live key.");
		buttonCategory5.AddSingleButton("Clues", BlackoutGame.CollectClues, "Finds every live clue.");
		buttonCategory5.AddSingleButton("Safe\nPages", BlackoutGame.CollectSafeClues, "Finds every live safe page.");
		buttonCategory5.AddSingleButton("Death\nDiaries", BlackoutGame.CollectDeathDiaries, "Takes every live death diary.");
		buttonCategory5.AddSingleButton("Poison", BlackoutGame.CollectPoison, "Takes every live poison bottle.");
		buttonCategory5.AddSingleButton("Music\nSheets", BlackoutGame.CollectMusicSheets, "Finds every music sheet.");
		buttonCategory5.AddSingleButton("Seed\nPackets", BlackoutGame.CollectSeeds, "Takes every seed packet.");
		buttonCategory5.AddSingleButton("Unlock\nLocks", BlackoutGame.UnlockAllLocks, "Uses every lock (needs keys).");
		buttonCategory5.AddSingleButton("Open\nSafes", BlackoutGame.OpenAllSafes, "Tries to open every safe.");
		ButtonCategory buttonCategory6 = Page.AddCategory("Spawn / Self");
		buttonCategory6.AddSingleButton("Spawn\nGun", BlackoutGame.SpawnGun, "Spawns the gun.");
		buttonCategory6.AddSingleButton("Spawn\nItems", BlackoutGame.SpawnItems, "Spawns the items.");
		buttonCategory6.AddSingleButton("Spawn\nKeys", BlackoutGame.SpawnKeys, "Spawns the starting keys.");
		buttonCategory6.AddSingleButton("Poison My\nWeapon", BlackoutGame.PoisonMyWeapon, "Poisons the weapon you're holding.");
		buttonCategory6.AddSingleButton("Get\nDrunk", BlackoutGame.GetDrunk, "Drunk effect.");
		ButtonCategory buttonCategory7 = Page.AddCategory("Bring Guns");
		string[] array = new string[5] { "Revolver", "Makarov", "Luger", "Silenced Pistol", "Shotgun" };
		foreach (string g in array)
		{
			buttonCategory7.AddSingleButton(g, () =>
			{
				BlackoutGame.BringGun(g);
			}, "Brings the " + g + " to you (if it's spawned).");
		}
		ButtonCategory buttonCategory8 = Page.AddCategory("Bring Weapons");
		buttonCategory8.AddSingleButton("All\nWeapons", BlackoutGame.BringAllWeapons, "Brings every melee weapon to you.");
		array = new string[16]
		{
			"Knife", "Dagger", "Axe", "Short Sword", "Sickle", "Hammer", "Baseball Bat", "Candlestick", "FireplacePoker", "Wrench",
			"Plumbing Pipe", "Pan", "Pool Cue", "Putter", "Violin", "Binoculars"
		};
		foreach (string w in array)
		{
			buttonCategory8.AddSingleButton(w, () =>
			{
				BlackoutGame.BringWeapon(w);
			}, "Brings a " + w + " to you.");
		}
		ButtonCategory buttonCategory9 = Page.AddCategory("Bring Items");
		buttonCategory9.AddSingleButton("Poison", BlackoutGame.BringPoison, "Brings a poison bottle to you.");
		buttonCategory9.AddSingleButton("Bear Traps", BlackoutGame.BringTraps, "Brings the bear traps to you.");
		buttonCategory9.AddSingleButton("Cookies", BlackoutGame.BringCookies, "Brings the cookies to you.");
		buttonCategory9.AddSingleButton("Wine", BlackoutGame.BringWine, "Brings the wine bottle to you.");
		buttonCategory9.AddSingleButton("Death Diary", BlackoutGame.BringDeathDiary, "Brings a death diary to you.");
		ButtonCategory buttonCategory10 = Page.AddCategory("Teleport");
		buttonCategory10.AddSingleButton("Escape\n(Front Door)", BlackoutGame.TeleportEscape, "Teleports you to the front door's escape trigger.");
		array = BlackoutGame.Rooms;
		foreach (string room in array)
		{
			buttonCategory10.AddSingleButton(room, () =>
			{
				BlackoutGame.TeleportRoom(room);
			}, "Teleports you to the " + room + ".");
		}
		Page.AddCategory("Misc").AddSingleButton("Remove Height\nChecker", BlackoutGame.RemoveHeightChecker, "Turns the avatar height checker off now.");
	}
}
