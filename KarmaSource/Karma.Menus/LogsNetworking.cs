using Karma.Api;
using Karma.Core;

namespace Karma.Menus;

internal class LogsNetworking
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Logs Networking");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("Master Client\nSwitched", () =>
		{
			Config.OnMasterClientSwitchedLogs = true;
		}, () =>
		{
			Config.OnMasterClientSwitchedLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Player\nEntered Room", () =>
		{
			Config.OnPlayerEnteredRoomLogs = true;
		}, () =>
		{
			Config.OnPlayerEnteredRoomLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Player\nLeft Room", () =>
		{
			Config.OnPlayerLeftRoomLogs = true;
		}, () =>
		{
			Config.OnPlayerLeftRoomLogs = false;
		}, "", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("VRCPlayer\nAwake", () =>
		{
			Config.OnVRCPlayerAwakeLogs = true;
		}, () =>
		{
			Config.OnVRCPlayerAwakeLogs = false;
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("VRCPlayer\nDestroy", () =>
		{
			Config.OnVRCPlayerDestroyLogs = true;
		}, () =>
		{
			Config.OnVRCPlayerDestroyLogs = false;
		}, "", saveInConfig: true);
	}
}
