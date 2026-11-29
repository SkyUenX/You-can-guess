using Karma.Api;
using Karma.Exploits;

namespace Karma.Menus;

internal class BlackoutInteract
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Blackout Target");
		ButtonCategory buttonCategory = Page.AddCategory("Give");
		string[] array = new string[5] { "Revolver", "Makarov", "Luger", "Silenced Pistol", "Shotgun" };
		foreach (string g in array)
		{
			buttonCategory.AddSingleButton(g, () =>
			{
				QuickMenuUtils.CaptureSelected();
				BlackoutGame.Give("Game Area/Items/Guns", g);
			}, "Puts the " + g + " at them.");
		}
		array = new string[4] { "Knife", "Axe", "Short Sword", "Baseball Bat" };
		foreach (string w in array)
		{
			buttonCategory.AddSingleButton(w, () =>
			{
				QuickMenuUtils.CaptureSelected();
				BlackoutGame.Give("Game Area/Items/Weapons", w);
			}, "Puts a " + w + " at them.");
		}
		buttonCategory.AddSingleButton("Poison", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutGame.Give("Game Area/Game Elements/Poison", "PoisonBottle");
		}, "Puts a poison bottle at them.");
		buttonCategory.AddSingleButton("Bear Trap", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutGame.Give("Game Area/Game Elements/Bear Traps", "Bear Trap");
		}, "Puts a bear trap at their feet.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Player");
		buttonCategory2.AddSingleButton("Poison", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutGame.PoisonTarget();
		}, "Poisons them.");
		buttonCategory2.AddToggleButton("Hitbox\nHighlight", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutGame.SetTargetHitbox(on: true);
		}, () =>
		{
			BlackoutGame.SetTargetHitbox(on: false);
		}, "Highlights their hitbox in their team colour.");
		buttonCategory2.AddSingleButton("Role\nInfo", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutGame.TargetInfo();
		}, "Shows their role and whether they're dead in the console.");
		buttonCategory2.AddSingleButton("Teleport\nTo", () =>
		{
			QuickMenuUtils.CaptureSelected();
			BlackoutGame.TeleportToTarget();
		}, "Teleports you to them.");
	}
}
