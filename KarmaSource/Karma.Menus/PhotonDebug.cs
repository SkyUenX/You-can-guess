using Karma.Api;
using Karma.Extensions;
using Karma.Modules;

namespace Karma.Menus;

internal class PhotonDebug
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Photon Debug");
		ButtonCategory buttonCategory = Page.AddCategory("Debug");
		buttonCategory.AddSingleButton("Reverse Event", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[]", "Reverse", (string Bytes) =>
			{
				PhotonBots.Send("Reverse>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Test 6", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[] for event 6", "Spam", (string Bytes) =>
			{
				PhotonBots.Send("Test6>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Test 7", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[] for event 7", "Spam", (string Bytes) =>
			{
				PhotonBots.Send("Test7>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Test 9", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[] for event 9", "Spam", (string Bytes) =>
			{
				PhotonBots.Send("Test9>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Exploit\nFinder 1", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[] for event 1", "Find", (string Bytes) =>
			{
				PhotonBots.Send("ExploitFinder1>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Exploit\nFinder 9", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[] for event 9", "Find", (string Bytes) =>
			{
				PhotonBots.Send("ExploitFinder9>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Exploit\nFinder 7", () =>
		{
			QuickMenuExtensions.InputText("Enter byte[] for event 7", "Find", (string Bytes) =>
			{
				PhotonBots.Send("ExploitFinder7>" + Bytes);
			});
		}, "");
		buttonCategory.AddSingleButton("Block me", () =>
		{
			PhotonBots.Send("Block>" + PlayerExtensions.GetLocalPlayer().GetUserId());
		}, "");
		buttonCategory.AddSingleButton("Unblock me", () =>
		{
			PhotonBots.Send("Unblock>" + PlayerExtensions.GetLocalPlayer().GetUserId());
		}, "");
	}
}
