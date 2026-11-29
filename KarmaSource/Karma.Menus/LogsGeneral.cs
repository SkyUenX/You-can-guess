using Karma.Api;
using Karma.Core;

namespace Karma.Menus;

internal class LogsGeneral
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Logs General");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("VR Console", () =>
		{
			Config.VRLogs = true;
		}, () =>
		{
			Config.VRLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Desktop Console\n(Laggy)", () =>
		{
			Config.DesktopLogs = true;
		}, () =>
		{
			Config.DesktopLogs = false;
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Player\nJoin/Left", () =>
		{
			Config.JoinLeftLogs = true;
		}, () =>
		{
			Config.JoinLeftLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Avatars\nchange", () =>
		{
			Config.OnAvatarInstantiateLogs = true;
		}, () =>
		{
			Config.OnAvatarInstantiateLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("API", () =>
		{
			Config.ApiLogs = true;
		}, () =>
		{
			Config.ApiLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Moderation", () =>
		{
			Config.ModerationLogs = true;
		}, () =>
		{
			Config.ModerationLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Crashers", () =>
		{
			Config.CrasherLogs = true;
		}, () =>
		{
			Config.CrasherLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("RPC", () =>
		{
			Config.RPCLogs = true;
		}, () =>
		{
			Config.RPCLogs = false;
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Udon", () =>
		{
			Config.UdonLogs = true;
		}, () =>
		{
			Config.UdonLogs = false;
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Blocked\nPhoton Events", () =>
		{
			Config.BlockedEventsLogs = true;
		}, () =>
		{
			Config.BlockedEventsLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Blocked\nRPC", () =>
		{
			Config.BlockedRPCsLogs = true;
		}, () =>
		{
			Config.BlockedRPCsLogs = false;
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Blocked\nUdon Events", () =>
		{
			Config.BlockedUdonEventsLogs = true;
		}, () =>
		{
			Config.BlockedUdonEventsLogs = false;
		}, "", saveInConfig: true);
		ButtonCategory buttonCategory2 = Page.AddCategory("Staff");
		buttonCategory2.AddToggleButton("Events\nSerializer", () =>
		{
			Config.Logger = true;
		}, () =>
		{
			Config.Logger = false;
		}, "");
		buttonCategory2.AddToggleButton("Send Operations", () =>
		{
			Config.SendOperationLogs = true;
		}, () =>
		{
			Config.SendOperationLogs = false;
		}, "");
	}
}
