using System.Collections.Generic;
using Karma.Api;
using Karma.Extensions;
using Karma.Modules;
using MelonLoader;

namespace Karma.Menus;

internal static class TagsInteract
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("KarmaTags Interact");
		ButtonCategory buttonCategory = Page.AddCategory("Tag Actions");
		buttonCategory.AddSingleButton("Add Tag", () =>
		{
			string userId = GetSelectedUserId();
			if (userId != null)
			{
				MediaChatbox.AskText("Tag Text", "Add", "Enter tag text", (string tag) =>
				{
					if (!string.IsNullOrWhiteSpace(tag))
					{
						KarmaTags.AddLocalTag(userId, tag.Trim());
					}
				});
			}
		}, "Add a text tag to this player");
		buttonCategory.AddSingleButton("Add Colored\nTag", () =>
		{
			string userId = GetSelectedUserId();
			if (userId != null)
			{
				MediaChatbox.AskText("Tag Text", "Next", "Enter tag text", (string tagText) =>
				{
					if (!string.IsNullOrWhiteSpace(tagText))
					{
						MediaChatbox.AskText("Color Hex", "Add", "ff0000", (string color) =>
						{
							string value = (string.IsNullOrWhiteSpace(color) ? "ffffff" : color.Trim().TrimStart('#'));
							KarmaTags.AddLocalTag(userId, $"<color=#{value}>{tagText.Trim()}</color>");
						});
					}
				});
			}
		}, "Add a tag with custom color to this player");
		buttonCategory.AddSingleButton("Open\nEditor", () =>
		{
			string selectedUserId = GetSelectedUserId();
			if (selectedUserId != null)
			{
				KarmaTags.CurrentEditText = "";
				KarmaTags.CurrentEditColor = "ffffff";
				KarmaTags.CurrentEditEffect = "None";
				KarmaTags.CurrentEditTarget = selectedUserId;
				TagsMenu.Page.Open();
			}
		}, "Open the full tag editor for this player");
		buttonCategory.AddSingleButton("Remove All\nTags", () =>
		{
			string selectedUserId = GetSelectedUserId();
			if (selectedUserId != null)
			{
				KarmaTags.RemoveAllLocalTags(selectedUserId);
			}
		}, "Remove all local tags from this player");
		buttonCategory.AddSingleButton("View Tags", () =>
		{
			string selectedUserId = GetSelectedUserId();
			if (selectedUserId != null)
			{
				List<string> tags = KarmaTags.GetTags(selectedUserId);
				if (tags == null || tags.Count == 0)
				{
					MelonLogger.Msg("[KarmaTags] No tags for this player");
				}
				else
				{
					MelonLogger.Msg("[KarmaTags] Tags: " + string.Join(", ", tags));
				}
			}
		}, "Log this player's tags to console");
		ButtonCategory cat = Page.AddCategory("Quick Tags");
		AddPreset(cat, "Admin", "ff0000");
		AddPreset(cat, "VIP", "ffd700");
		AddPreset(cat, "Friend", "00ff00");
		AddPreset(cat, "Trusted", "8800ff");
		AddPreset(cat, "Mod", "00ccff");
		AddPreset(cat, "Crasher", "ff0000");
		AddPreset(cat, "Bot", "888888");
		AddPreset(cat, "Toxic", "ff4400");
	}

	private static void AddPreset(ButtonCategory cat, string label, string hex)
	{
		cat.AddSingleButton($"<color=#{hex}>{label}</color>", () =>
		{
			string selectedUserId = GetSelectedUserId();
			if (selectedUserId != null)
			{
				KarmaTags.AddLocalTag(selectedUserId, $"<color=#{hex}>{label}</color>");
			}
		}, "Tag this player as " + label);
	}

	private static string GetSelectedUserId()
	{
		try
		{
			return QuickMenuUtils.GetSelectedPlayer()?.GetUserId();
		}
		catch
		{
			return null;
		}
	}
}
