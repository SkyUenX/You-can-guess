using Karma.Api;
using Karma.Patches;

namespace Karma.Menus;

internal class LogsOnEvent
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Logs OnEvent");
		ButtonCategory buttonCategory = Page.AddCategory("Events received");
		buttonCategory.AddToggleButton("USpeak\nEvent: 1", () =>
		{
			OnEventPatch.EventsToLog.Add(1, "USpeak");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(1);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Mod Popups\nEvent: 2", () =>
		{
			OnEventPatch.EventsToLog.Add(2, "Moderation Popups");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(2);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 3", () =>
		{
			OnEventPatch.EventsToLog.Add(3, "Unknown");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(3);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Master stuff\nEvent: 4", () =>
		{
			OnEventPatch.EventsToLog.Add(4, "Cached Events");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(4);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Master stuff\nEvent: 5", () =>
		{
			OnEventPatch.EventsToLog.Add(5, "Unknown");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(5);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("RPC\nEvent: 6", () =>
		{
			OnEventPatch.EventsToLog.Add(6, "RPC");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(6);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("FlatBuffer\nEvent: 7", () =>
		{
			OnEventPatch.EventsToLog.Add(7, "FlatBufferSerializer");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(7);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 9", () =>
		{
			OnEventPatch.EventsToLog.Add(9, "Unknown");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(9);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Moderation\nEvent: 33", () =>
		{
			OnEventPatch.EventsToLog.Add(33, "Moderation");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(33);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 34", () =>
		{
			OnEventPatch.EventsToLog.Add(34, "Unknown");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(34);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 35", () =>
		{
			OnEventPatch.EventsToLog.Add(35, "Unknown");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(35);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Instantiate\nEvent: 202", () =>
		{
			OnEventPatch.EventsToLog.Add(202, "Instantiate");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(202);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Request Ownership\nEvent: 209", () =>
		{
			OnEventPatch.EventsToLog.Add(209, "Request Ownership");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(209);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Transfer Ownership\nEvent: 210", () =>
		{
			OnEventPatch.EventsToLog.Add(210, "Transfer Ownership");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(210);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 211", () =>
		{
			OnEventPatch.EventsToLog.Add(211, "Unknown");
		}, () =>
		{
			OnEventPatch.EventsToLog.Remove(211);
		}, "", saveInConfig: true);
	}
}
