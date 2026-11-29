using System.Collections.Generic;
using Karma.Api;
using Karma.Console;
using Karma.Exploits;

namespace Karma.Menus;

internal class GrowGardenMenu
{
	private class Items
	{
		public MenuPage Page;

		public readonly List<SingleButton> Buttons = new List<SingleButton>();
	}

	public static MenuPage Page;

	private static Items GearPage;

	private static Items EggPage;

	private static Items SeedPage;

	private static Items PetPage;

	private static float _petKg = 2f;

	public static void Initialize()
	{
		Page = new MenuPage("Grow Your Garden");
		ButtonCategory buttonCategory = Page.AddCategory("Farm");
		buttonCategory.AddToggleButton("Auto\nHarvest", () =>
		{
			GrowGarden.SetAutoHarvest(on: true);
		}, () =>
		{
			GrowGarden.SetAutoHarvest(on: false);
		}, "Harvests everything ripe every 2 s (the game's own Harvest All).");
		buttonCategory.AddToggleButton("Auto\nSell", () =>
		{
			GrowGarden.SetAutoSell(on: true);
		}, () =>
		{
			GrowGarden.SetAutoSell(on: false);
		}, "Sells your fruit every 10 s (the game's own Sell All; favourites are kept).");
		buttonCategory.AddSingleButton("Harvest\nAll", () =>
		{
			GrowGarden.HarvestAll();
		}, "Harvest everything ripe now.");
		buttonCategory.AddSingleButton("Sell\nAll", () =>
		{
			GrowGarden.SellAll();
		}, "Sell your fruit now.");
		buttonCategory.AddSingleButton("Go To My\nGarden", () =>
		{
			GrowGarden.TeleportHome();
		}, "Teleport to your plot.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Sheckles (risky)");
		buttonCategory2.AddSingleButton("+1K", () =>
		{
			GrowGarden.AddMoney(1000.0);
		}, "Add 1,000 sheckles. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory2.AddSingleButton("+100K", () =>
		{
			GrowGarden.AddMoney(100000.0);
		}, "Add 100,000 sheckles. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory2.AddSingleButton("+10M", () =>
		{
			GrowGarden.AddMoney(10000000.0);
		}, "Add 10,000,000 sheckles. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory2.AddSingleButton("+1B", () =>
		{
			GrowGarden.AddMoney(1000000000.0);
		}, "Add 1,000,000,000 sheckles. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Items (risky)");
		buttonCategory3.AddSingleButton("+10 Every\nSeed", () =>
		{
			GrowGarden.GiveSeeds(10);
		}, "10 more of every seed. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory3.AddSingleButton("+100 Every\nSeed", () =>
		{
			GrowGarden.GiveSeeds(100);
		}, "100 more of every seed. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory3.AddSingleButton("+1 Every\nEgg", () =>
		{
			GrowGarden.GiveEggs(1);
		}, "One more of every egg. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory3.AddSingleButton("+10 Every\nEgg", () =>
		{
			GrowGarden.GiveEggs(10);
		}, "Ten more of every egg. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory3.AddSingleButton("+1K Event\nCurrency", () =>
		{
			GrowGarden.GiveEventCurrency(1000);
		}, "1,000 more of each event currency. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory3.AddSingleButton("+1 Every\nGear", () =>
		{
			GrowGarden.GiveGear(1);
		}, "One more of every gear. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		buttonCategory3.AddSingleButton("+10 Every\nGear", () =>
		{
			GrowGarden.GiveGear(10);
		}, "Ten more of every gear. The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		GearPage = ItemPage("Gear", "gear", 12, 1, " The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		EggPage = ItemPage("Eggs", "eggs", 12, 1, " The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		SeedPage = ItemPage("Seeds", "seeds", 36, 10, " The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		BuildPetPage(" The world reports money, harvests and purchases to its server and can trade-ban you for odd numbers.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Pick One (risky)");
		buttonCategory4.AddSingleButton("Gear", () =>
		{
			OpenItems(GearPage, "gear");
		}, "Give yourself any gear.", showJumpBadge: true);
		buttonCategory4.AddSingleButton("Pets", () =>
		{
			OpenItems(PetPage, "pets");
		}, "Give yourself any pet.", showJumpBadge: true);
		buttonCategory4.AddSingleButton("Eggs", () =>
		{
			OpenItems(EggPage, "eggs");
		}, "Give yourself any egg.", showJumpBadge: true);
		buttonCategory4.AddSingleButton("Seeds", () =>
		{
			OpenItems(SeedPage, "seeds");
		}, "Give yourself any seed.", showJumpBadge: true);
	}

	private static Items ItemPage(string title, string array, int count, int step, string risk)
	{
		Items items = new Items
		{
			Page = new MenuPage("Garden " + title)
		};
		ButtonCategory buttonCategory = items.Page.AddCategory($"+{step} each press", scrollable: false, (count + 3) / 4);
		for (int i = 0; i < count; i++)
		{
			int idx = i;
			items.Buttons.Add(buttonCategory.AddSingleButton($"{title} {i + 1}", () =>
			{
				GrowGarden.GiveOne(array, idx, step);
			}, $"+{step}." + risk));
		}
		return items;
	}

	private static void BuildPetPage(string risk)
	{
		PetPage = new Items
		{
			Page = new MenuPage("Garden Pets")
		};
		ButtonCategory buttonCategory = PetPage.Page.AddCategory("Weight");
		buttonCategory.AddSingleButton("Normal\n2 kg", () =>
		{
			SetKg(2f);
		}, "New pets weigh 2 kg.");
		buttonCategory.AddSingleButton("Big\n10 kg", () =>
		{
			SetKg(10f);
		}, "New pets weigh 10 kg.");
		buttonCategory.AddSingleButton("Huge\n50 kg", () =>
		{
			SetKg(50f);
		}, "New pets weigh 50 kg.");
		ButtonCategory buttonCategory2 = PetPage.Page.AddCategory("Give one", scrollable: false, 16);
		for (int num = 0; num < 64; num++)
		{
			int idx = num;
			PetPage.Buttons.Add(buttonCategory2.AddSingleButton($"Pet {num + 1}", () =>
			{
				GrowGarden.GivePet(idx, _petKg);
			}, "Adds one of this pet." + risk));
		}
	}

	private static void SetKg(float kg)
	{
		_petKg = kg;
		try
		{
			VRConsole.Log($"Garden: new pets weigh {kg:0} kg");
		}
		catch
		{
		}
	}

	private static void OpenItems(Items it, string list)
	{
		string[] array = GrowGarden.Names(list);
		for (int i = 0; i < it.Buttons.Count; i++)
		{
			bool flag = array == null || i < array.Length;
			it.Buttons[i].GameObject.SetActive(flag);
			if (flag && array != null && !string.IsNullOrEmpty(array[i]))
			{
				it.Buttons[i].SetText(array[i]);
			}
		}
		it.Page.Open();
	}
}
