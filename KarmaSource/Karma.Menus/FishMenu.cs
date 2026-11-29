using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class FishMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("FISH!");
		ButtonCategory buttonCategory = Page.AddCategory("Give Yourself");
		buttonCategory.AddSingleButton("Give\nEverything", () =>
		{
			FishUnlocks.GrantAll();
		}, "Every rod, line, bobber, handle, AFK pet, boat, boat skin and quest item (saved).");
		buttonCategory.AddSingleButton("All Rods &\nTackle", () =>
		{
			FishUnlocks.GrantGear();
		}, "Every rod, line, bobber and handle.");
		buttonCategory.AddSingleButton("All AFK\nPets", () =>
		{
			FishUnlocks.GrantPets();
		}, "Every AFK pet.");
		buttonCategory.AddSingleButton("All Boats\n& Skins", () =>
		{
			FishUnlocks.GrantBoats();
		}, "Every boat and boat skin.");
		buttonCategory.AddSingleButton("All Quest\nItems", () =>
		{
			FishUnlocks.GrantQuestItems();
		}, "Some of every quest item (amount below).");
		buttonCategory.AddSlider("Quest Item Amount", "How many of each quest item.", (float v) =>
		{
			FishUnlocks.QuestItemQty = (int)v;
		}, 1f, 100f, FishUnlocks.QuestItemQty, floor: true, percent: false);
		ButtonCategory buttonCategory2 = Page.AddCategory("Titles");
		buttonCategory2.AddSingleButton("Unlock All\nTitles", () =>
		{
			FishUnlocks.UnlockAllTitles();
		}, "Completes every story quest and unlocks every achievement (titles come from both). Skips what you already have.");
		buttonCategory2.AddSingleButton("Complete All\nQuests", () =>
		{
			FishUnlocks.CompleteAllQuests();
		}, "Completes every story quest you haven't turned in.");
		buttonCategory2.AddSingleButton("Unlock All\nAchievements", () =>
		{
			FishUnlocks.UnlockAllAchievements();
		}, "Unlocks every achievement you don't have.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Auto Fish");
		buttonCategory3.AddToggleButton("Auto Fish", () =>
		{
			FishAuto.SetRunning(on: true);
		}, () =>
		{
			FishAuto.SetRunning(on: false);
		}, "Auto-catches fish on YOUR rod. Pick up a rod first.");
		buttonCategory3.AddSlider("Rate", "Catches per second.", (float v) =>
		{
			FishAuto.SetRate(v);
		}, 1f, 50f, FishAuto.Rate, floor: true, percent: false);
		ButtonCategory buttonCategory4 = Page.AddCategory("Stat Boost");
		buttonCategory4.AddSingleButton("Boost\nAll Stats", () =>
		{
			FishStats.Apply();
		}, "Sets luck, strength, big catch, expertise, attraction and max weight to their boosted values.");
		buttonCategory4.AddSlider("Luck", "Luck stat value.", (float v) =>
		{
			FishStats.Luck = (int)v;
		}, 1f, 99999f, FishStats.Luck, floor: true, percent: false);
		buttonCategory4.AddSlider("Strength", "Strength stat value.", (float v) =>
		{
			FishStats.Strength = (int)v;
		}, 1f, 99999f, FishStats.Strength, floor: true, percent: false);
		buttonCategory4.AddSlider("Big Catch", "Big catch rate value.", (float v) =>
		{
			FishStats.BigCatchRate = (int)v;
		}, 1f, 99999f, FishStats.BigCatchRate, floor: true, percent: false);
		buttonCategory4.AddSlider("Expertise", "Expertise stat value.", (float v) =>
		{
			FishStats.Expertise = (int)v;
		}, 1f, 99999f, FishStats.Expertise, floor: true, percent: false);
		buttonCategory4.AddSlider("Attraction", "Attraction rate value.", (float v) =>
		{
			FishStats.AttractionRate = (int)v;
		}, 1f, 99999f, FishStats.AttractionRate, floor: true, percent: false);
		Page.AddCategory("Fish Loop").AddToggleButton("Fish Loop\nEveryone", () =>
		{
			FishLoop.SetEveryone(on: true);
		}, () =>
		{
			FishLoop.SetEveryone(on: false);
		}, "Loops 'fish caught' at every player's rod.");
	}
}
