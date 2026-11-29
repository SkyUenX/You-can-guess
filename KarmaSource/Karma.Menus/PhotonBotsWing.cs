using Karma.Api;
using Karma.Core;
using Karma.Modules;

namespace Karma.Menus;

internal class PhotonBotsWing
{
	public static WingMenu Page;

	public static void Initialize()
	{
		Page = new WingMenu("Photon Bots", leftWing: false);
		WingButton.Create("Photon Bots", "Photon Bots Menu", () =>
		{
			Page.Open();
		}, Assets.BotsIcon, WingSide.Right, arrow: true, background: true, separator: false, first: true);
		Page.AddButton("Controls", "Controls", () =>
		{
			PhotonBots.Page.Open();
		});
		Page.AddButton("Movements", "Movements", () =>
		{
			PhotonMovements.Page.Open();
		});
		WingMenu wingMenu = Page.AddSubMenu("Exploits", "Photon exploits", null, () =>
		{
			PhotonExploitsGeneral.Page.Open();
		});
		wingMenu.AddButton("General", "General menu", () =>
		{
			PhotonExploitsGeneral.Page.Open();
		});
		wingMenu.AddButton("Event 1", "Event 1 menu", () =>
		{
			PhotonExploits1.Page.Open();
		});
		wingMenu.AddButton("Event 6", "Event 6 menu", () =>
		{
			PhotonExploits6.Page.Open();
		});
		wingMenu.AddButton("Event 7", "Event 7 menu", () =>
		{
			PhotonExploits7.Page.Open();
		});
		wingMenu.AddButton("Event 9", "Event 9 menu", () =>
		{
			PhotonExploits9.Page.Open();
		});
		Page.AddButton("Media Player", "Media Player", () =>
		{
			PhotonMediaPlayer.Page.Open();
		});
		Page.AddButton("Animations", "Animations", () =>
		{
			PhotonAnimations.Page.Open();
		});
		Page.AddButton("Debug", "Debug", () =>
		{
			PhotonDebug.Page.Open();
		});
	}
}
