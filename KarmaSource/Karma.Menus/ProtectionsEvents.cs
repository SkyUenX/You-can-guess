using Karma.Api;
using Karma.Core;
using Karma.Patches;

namespace Karma.Menus;

internal class ProtectionsEvents
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Protections Events");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("Filter", () =>
		{
			Config.EventsFilter = true;
		}, () =>
		{
			Config.EventsFilter = false;
		}, "Will filter events and block malicious ones.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti Spam\nTargetted", () =>
		{
			Config.AntiEventSpamTargetted = true;
		}, () =>
		{
			Config.AntiEventSpamTargetted = false;
		}, "Will block all events above the spam limit from a target.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti Spam\nGlobal", () =>
		{
			Config.AntiEventSpamGlobal = true;
		}, () =>
		{
			Config.AntiEventSpamGlobal = false;
		}, "Will block all events above the spam limit.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Block\nSimillar Events", () =>
		{
			Config.BlockSmillarEvents = true;
		}, () =>
		{
			Config.BlockSmillarEvents = false;
		}, "Will block events that was already been sent.", saveInConfig: true, defaultState: true);
		ButtonCategory cat = Page.AddCategory("Perma block");
		AddPermaBlock(cat, "USpeak\nEvent: 1", 1, "USpeak");
		AddPermaBlock(cat, "Mod Popups\nEvent: 2", 2, "Moderation Popups");
		AddPermaBlock(cat, "RPC\nEvent: 6", 6, "RPC");
		AddPermaBlock(cat, "FlatBuffer\nEvent: 7", 7, "FlatBufferSerializer");
		AddPermaBlock(cat, "Unknown\nEvent: 9", 9, "Unknown");
		AddPermaBlock(cat, "Moderation\nEvent: 33", 33, "Moderation");
		AddPermaBlock(cat, "Instantiate\nEvent: 202", 202, "Instantiate");
		AddPermaBlock(cat, "Request Ownership\nEvent: 209", 209, "Request Ownership");
		AddPermaBlock(cat, "Transfer Ownership\nEvent: 210", 210, "Transfer Ownership");
		AddPermaBlock(cat, "Unknown\nEvent: 211", 211, "Unknown");
	}

	private static void AddPermaBlock(ButtonCategory cat, string label, byte code, string name)
	{
		cat.AddToggleButton(label, () =>
		{
			OnEventPatch.PermaBlockedEvents[code] = name;
		}, () =>
		{
			OnEventPatch.PermaBlockedEvents.Remove(code);
		}, "", saveInConfig: true);
	}
}
