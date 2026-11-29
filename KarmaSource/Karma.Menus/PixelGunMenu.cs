using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class PixelGunMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Pixel Gun");
		ButtonCategory buttonCategory = Page.AddCategory("Aim");
		buttonCategory.AddToggleButton("Magic\nBullet", () =>
		{
			PixelGun.SetMagicBullet(on: true);
		}, () =>
		{
			PixelGun.SetMagicBullet(on: false);
		}, "Every shot hits the target's head, wherever you aim.");
		buttonCategory.AddToggleButton("Silent\nAim", () =>
		{
			PixelGun.SetSilentAim(on: true);
		}, () =>
		{
			PixelGun.SetSilentAim(on: false);
		}, "Shots land on a target near your crosshair (inside Silent Aim FOV); your view never moves.");
		buttonCategory.AddSlider("Silent Aim FOV", "How far from your crosshair (degrees) Silent Aim reaches.", (float v) =>
		{
			PixelGun.SilentFov = v;
		}, 2f, 45f, PixelGun.SilentFov, floor: true, percent: false);
		buttonCategory.AddToggleButton("Target\nNearest", () =>
		{
			PixelGun.NearestTarget = true;
		}, () =>
		{
			PixelGun.NearestTarget = false;
		}, "Magic Bullet picks the player nearest to you (off: nearest to your crosshair).");
		buttonCategory.AddToggleButton("Big\nHeads", () =>
		{
			PixelGun.SetBigHeads(on: true);
		}, () =>
		{
			PixelGun.SetBigHeads(on: false);
		}, "Everyone's head hitbox 3x bigger.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Gun");
		buttonCategory2.AddToggleButton("Infinite\nAmmo", () =>
		{
			PixelGun.SetInfiniteAmmo(on: true);
		}, () =>
		{
			PixelGun.SetInfiniteAmmo(on: false);
		}, "Your ammo is refilled twice a second.");
		buttonCategory2.AddToggleButton("Rapid\nFire", () =>
		{
			PixelGun.SetRapidFire(on: true);
		}, () =>
		{
			PixelGun.SetRapidFire(on: false);
		}, "Every gun fires 4x faster.");
		buttonCategory2.AddToggleButton("No\nSpread", () =>
		{
			PixelGun.SetNoSpread(on: true);
		}, () =>
		{
			PixelGun.SetNoSpread(on: false);
		}, "Every gun shoots dead straight.");
		buttonCategory2.AddToggleButton("Instant\nReload", () =>
		{
			PixelGun.SetInstantReload(on: true);
		}, () =>
		{
			PixelGun.SetInstantReload(on: false);
		}, "Reloads take no time.");
		buttonCategory2.AddToggleButton("One\nShot", () =>
		{
			PixelGun.SetOneShot(on: true);
		}, () =>
		{
			PixelGun.SetOneShot(on: false);
		}, "50x damage on every gun.");
		buttonCategory2.AddToggleButton("Shoot Through\nWalls", () =>
		{
			PixelGun.SetWallbang(on: true);
		}, () =>
		{
			PixelGun.SetWallbang(on: false);
		}, "Walls don't stop your shots.");
		buttonCategory2.AddToggleButton("Long\nRange", () =>
		{
			PixelGun.SetLongRange(on: true);
		}, () =>
		{
			PixelGun.SetLongRange(on: false);
		}, "Every gun reaches 1 km.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Economy");
		buttonCategory3.AddSingleButton("+1,000\nCoins", () =>
		{
			PixelGun.Give("coins", 1000);
		}, "Add 1,000 coins (press Save Balance to keep).");
		buttonCategory3.AddSingleButton("+10,000\nCoins", () =>
		{
			PixelGun.Give("coins", 10000);
		}, "Add 10,000 coins (press Save Balance to keep).");
		buttonCategory3.AddSingleButton("+100\nGems", () =>
		{
			PixelGun.Give("gems", 100);
		}, "Add 100 gems (press Save Balance to keep).");
		buttonCategory3.AddSingleButton("+1,000\nGems", () =>
		{
			PixelGun.Give("gems", 1000);
		}, "Add 1,000 gems (press Save Balance to keep).");
		buttonCategory3.AddSingleButton("Give\nCoins…", () =>
		{
			QuickMenuExtensions.InputText("How many coins to add?", "Give", (string s) =>
			{
				if (int.TryParse(s?.Replace(",", "").Trim(), out var result))
				{
					PixelGun.Give("coins", result);
				}
			});
		}, "Type how many coins to add.");
		buttonCategory3.AddSingleButton("Give\nGems…", () =>
		{
			QuickMenuExtensions.InputText("How many gems to add?", "Give", (string s) =>
			{
				if (int.TryParse(s?.Replace(",", "").Trim(), out var result))
				{
					PixelGun.Give("gems", result);
				}
			});
		}, "Type how many gems to add.");
		buttonCategory3.AddSingleButton("Save\nBalance", () =>
		{
			PixelGun.Save();
		}, "Run the world's save so the coins/gems stick. Can crash: test without it first.");
		ButtonCategory buttonCategory4 = Page.AddCategory("You");
		buttonCategory4.AddToggleButton("Godmode", () =>
		{
			PixelGun.SetGodmode(on: true);
		}, () =>
		{
			PixelGun.SetGodmode(on: false);
		}, "Hits and deaths aimed at you are skipped.");
		buttonCategory4.AddSingleButton("Respawn", () =>
		{
			PixelGun.Respawn();
		}, "Respawn yourself now.");
	}
}
