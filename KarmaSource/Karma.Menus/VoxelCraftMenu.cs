using System.Collections.Generic;
using Karma.Api;
using Karma.Console;
using Karma.Exploits;

namespace Karma.Menus;

internal class VoxelCraftMenu
{
	public static MenuPage Page;

	public static MenuPage ItemsPage;

	private static readonly List<SingleButton> _itemButtons = new List<SingleButton>();

	private static int _count = 1;

	private const int MaxItems = 160;

	private static List<VoxelCraft.Item> _shown;

	public static void Initialize()
	{
		Page = new MenuPage("Minecraft");
		ButtonCategory buttonCategory = Page.AddCategory("You");
		buttonCategory.AddToggleButton("Godmode", () =>
		{
			VoxelCraft.SetGodmode(on: true);
		}, () =>
		{
			VoxelCraft.SetGodmode(on: false);
		}, "Health kept full.");
		buttonCategory.AddToggleButton("Never\nHungry", () =>
		{
			VoxelCraft.SetNoHunger(on: true);
		}, () =>
		{
			VoxelCraft.SetNoHunger(on: false);
		}, "Hunger and saturation kept full.");
		buttonCategory.AddToggleButton("Infinite\nAir", () =>
		{
			VoxelCraft.SetInfiniteAir(on: true);
		}, () =>
		{
			VoxelCraft.SetInfiniteAir(on: false);
		}, "Never drown.");
		buttonCategory.AddSingleButton("Heal", () =>
		{
			VoxelCraft.Heal();
		}, "Full health, food and air now.");
		buttonCategory.AddSingleButton("Respawn", () =>
		{
			VoxelCraft.Respawn();
		}, "Respawn now.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Items");
		buttonCategory2.AddSingleButton("Diamond\nKit", () =>
		{
			VoxelCraft.GiveKit();
		}, "Diamond tools, sword, armour, a bow, arrows, steak and coal.");
		buttonCategory2.AddSingleButton("Give Any\nItem", OpenItems, "Pick any item the game allows.", showJumpBadge: true);
		ItemsPage = new MenuPage("Minecraft Items");
		ButtonCategory buttonCategory3 = ItemsPage.AddCategory("Amount per press");
		buttonCategory3.AddSingleButton("x1", () =>
		{
			SetCount(1);
		}, "Give one.");
		buttonCategory3.AddSingleButton("x16", () =>
		{
			SetCount(16);
		}, "Give 16.");
		buttonCategory3.AddSingleButton("x64", () =>
		{
			SetCount(64);
		}, "Give a stack.");
		ButtonCategory buttonCategory4 = ItemsPage.AddCategory("Items", scrollable: false, 40);
		for (int num = 0; num < 160; num++)
		{
			int idx = num;
			_itemButtons.Add(buttonCategory4.AddSingleButton("Item", () =>
			{
				GiveAt(idx);
			}, "Give this item."));
		}
	}

	private static void SetCount(int n)
	{
		_count = n;
		try
		{
			VRConsole.Log($"Minecraft: giving x{n} per press");
		}
		catch
		{
		}
	}

	private static void OpenItems()
	{
		_shown = VoxelCraft.Items();
		for (int i = 0; i < _itemButtons.Count; i++)
		{
			bool flag = i < _shown.Count;
			_itemButtons[i].GameObject.SetActive(flag);
			if (flag)
			{
				_itemButtons[i].SetText(_shown[i].Name);
			}
		}
		if (_shown.Count == 0)
		{
			try
			{
				VRConsole.Log("Minecraft: no items found (are you in a world, not the lobby?)");
			}
			catch
			{
			}
		}
		ItemsPage.Open();
	}

	private static void GiveAt(int i)
	{
		if (_shown != null && i < _shown.Count)
		{
			VoxelCraft.Give(_shown[i].Id, (VoxelCraft.Items().Count <= 0) ? 1 : _count);
		}
	}
}
