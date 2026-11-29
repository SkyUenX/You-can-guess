using Karma.Api;
using Karma.Modules;

namespace Karma.Menus;

internal static class GrabberMenu
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Grabber");
		Page.AddCategory("Limb Grabber").AddToggleButton("Limb\nGrabber", () =>
		{
			LimbGrabber.Enabled = true;
		}, () =>
		{
			LimbGrabber.Enabled = false;
		}, "Let others grab and move your limbs (head, hands, feet, hips, arms)");
		ButtonCategory buttonCategory = Page.AddCategory("Player Pickup");
		buttonCategory.AddToggleButton("Player\nPickup", () =>
		{
			PlayerPickup.Enabled = true;
		}, () =>
		{
			PlayerPickup.Enabled = false;
		}, "Let others pick you up and carry you around");
		buttonCategory.AddSingleButton("Reset\nPosition", () =>
		{
			PlayerPickup.Cleanup();
		}, "Destroy pickup and reset your position");
	}
}
