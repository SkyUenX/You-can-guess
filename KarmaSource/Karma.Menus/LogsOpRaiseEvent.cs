using Karma.Api;
using Karma.Patches;

namespace Karma.Menus;

internal class LogsOpRaiseEvent
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Logs OpRaiseEvent");
		ButtonCategory buttonCategory = Page.AddCategory("Your events");
		buttonCategory.AddToggleButton("USpeak\nEvent: 1", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(1, "USpeak");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(1);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Mod Popups\nEvent: 2", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(2, "Moderation Popups");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(2);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 3", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(3, "Unknown");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(3);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Master stuff\nEvent: 4", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(4, "Cached Events");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(4);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Master stuff\nEvent: 5", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(5, "Unknown");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(5);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("RPC\nEvent: 6", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(6, "RPC");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(6);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("FlatBuffer\nEvent: 7", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(7, "FlatBufferSerializer");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(7);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 8", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(8, "Unknown");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(8);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 9", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(9, "Unknown");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(9);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Moderation\nEvent: 33", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(33, "Moderation");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(33);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 34", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(34, "Unknown");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(34);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Unknown\nEvent: 35", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(35, "Unknown");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(35);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Instantiate\nEvent: 202", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(202, "Instantiate");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(202);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Request Ownership\nEvent: 209", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(209, "Request Ownership");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(209);
		}, "", saveInConfig: true);
		buttonCategory.AddToggleButton("Transfer Ownership\nEvent: 210", () =>
		{
			OpRaiseEventPatch.EventsToLog.Add(210, "Transfer Ownership");
		}, () =>
		{
			OpRaiseEventPatch.EventsToLog.Remove(210);
		}, "", saveInConfig: true);
	}
}
