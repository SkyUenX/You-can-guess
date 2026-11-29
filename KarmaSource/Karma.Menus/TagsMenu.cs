using System;
using System.Collections.Generic;
using Karma.Api;
using Karma.Extensions;
using Karma.Modules;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal static class TagsMenu
{
	public static MenuPage Page;

	private static MenuPage EditorPage;

	private static MenuLabel _previewLabel;

	private static MenuLabel _currentTagsLabel;

	private static SingleButton _effectBtn;

	private static SingleButton _colorBtn;

	private static int _effectIndex;

	private static int _colorIndex;

	private static string _targetUserId;

	private static string _targetName = "Self";

	private static void AskText(string title, string button, string hint, Action<string> onSubmit)
	{
		MediaChatbox.AskText(title, button, hint, onSubmit);
	}

	public static void Initialize()
	{
		Page = new MenuPage("KarmaTags");
		ButtonCategory buttonCategory = Page.AddCategory("Settings");
		buttonCategory.AddToggleButton("Tags\nEnabled", () =>
		{
			KarmaTags.Enabled = true;
			KarmaTags.SaveConfig();
		}, () =>
		{
			KarmaTags.Enabled = false;
			KarmaTags.SaveConfig();
		}, "Toggle tags on/off", saveInConfig: false, KarmaTags.Enabled);
		buttonCategory.AddToggleButton("Show\nTags", () =>
		{
			KarmaTags.ShowTags = true;
			KarmaTags.SaveConfig();
		}, () =>
		{
			KarmaTags.ShowTags = false;
			KarmaTags.SaveConfig();
		}, "Toggle tag visibility", saveInConfig: false, KarmaTags.ShowTags);
		buttonCategory.AddSingleButton("Set Repo\nURL", () =>
		{
			AskText("GitHub Raw URL", "Set", "https://raw.githubusercontent.com/...", (string url) =>
			{
				if (!string.IsNullOrWhiteSpace(url))
				{
					KarmaTags.RepoRawUrl = url.Trim();
					KarmaTags.SaveConfig();
					KarmaTags.ForceRefresh();
				}
			});
		}, "Set the raw GitHub URL for tags");
		buttonCategory.AddSingleButton("Reload\nTags", () =>
		{
			KarmaTags.ForceRefresh();
		}, "Re-fetch from GitHub + reload local");
		ButtonCategory buttonCategory2 = Page.AddCategory("Tag Editor");
		buttonCategory2.AddSingleButton("Create\nTag", () =>
		{
			_targetUserId = GetLocalUserId();
			_targetName = "Self";
			_effectIndex = 0;
			_colorIndex = 0;
			KarmaTags.CurrentEditText = "";
			KarmaTags.CurrentEditColor = "ffffff";
			KarmaTags.CurrentEditEffect = "None";
			EditorPage.Open();
			RefreshEditor();
		}, "Open the tag editor for yourself");
		buttonCategory2.AddSingleButton("Tag\nSelected", () =>
		{
			try
			{
				Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
				if ((Object)(object)selectedPlayer == (Object)null)
				{
					MelonLogger.Warning("[KarmaTags] No player selected");
					return;
				}
				_targetUserId = selectedPlayer.GetUserId();
				_targetName = selectedPlayer.GetDisplayName();
			}
			catch
			{
				_targetUserId = null;
				_targetName = "?";
			}
			if (_targetUserId != null)
			{
				_effectIndex = 0;
				_colorIndex = 0;
				KarmaTags.CurrentEditText = "";
				KarmaTags.CurrentEditColor = "ffffff";
				KarmaTags.CurrentEditEffect = "None";
				EditorPage.Open();
				RefreshEditor();
			}
		}, "Open editor to tag the selected player");
		buttonCategory2.AddSingleButton("Tag by\nName", () =>
		{
			AskText("Player Name", "Next", "Enter player name", (string name) =>
			{
				if (!string.IsNullOrWhiteSpace(name))
				{
					string text = FindUserIdByName(name.Trim());
					if (text == null)
					{
						MelonLogger.Warning("[KarmaTags] Not found: " + name);
					}
					else
					{
						_targetUserId = text;
						_targetName = name.Trim();
						_effectIndex = 0;
						_colorIndex = 0;
						KarmaTags.CurrentEditText = "";
						KarmaTags.CurrentEditColor = "ffffff";
						KarmaTags.CurrentEditEffect = "None";
						EditorPage.Open();
						RefreshEditor();
					}
				}
			});
		}, "Tag a player by name");
		ButtonCategory buttonCategory3 = Page.AddCategory("My Tags");
		buttonCategory3.AddSingleButton("View\nMy Tags", () =>
		{
			string localUserId = GetLocalUserId();
			if (localUserId != null)
			{
				List<string> tags = KarmaTags.GetTags(localUserId);
				if (tags == null || tags.Count == 0)
				{
					MelonLogger.Msg("[KarmaTags] You have no tags");
				}
				else
				{
					MelonLogger.Msg("[KarmaTags] Your tags: " + string.Join(", ", tags));
				}
			}
		}, "Show your tags in console");
		buttonCategory3.AddSingleButton("Clear\nMy Tags", () =>
		{
			string localUserId = GetLocalUserId();
			if (localUserId != null)
			{
				KarmaTags.RemoveAllLocalTags(localUserId);
			}
		}, "Remove all your tags");
		_currentTagsLabel = new MenuLabel(Page, "<color=#888888>Tags will show here</color>");
		_currentTagsLabel.Stretch();
		ButtonCategory cat = Page.AddCategory("Quick Tags (Self)");
		AddPreset(cat, "Admin", "ff0000");
		AddPreset(cat, "VIP", "ffd700");
		AddPreset(cat, "Friend", "00ff00");
		AddPreset(cat, "Trusted", "8800ff");
		AddPreset(cat, "Mod", "00ccff");
		AddPreset(cat, "Bot", "888888");
		ButtonCategory buttonCategory4 = Page.AddCategory("GitHub Sync");
		buttonCategory4.AddSingleButton("Push\nTags", () =>
		{
			AskText("GitHub Token", "Push", "ghp_...", (string token) =>
			{
				if (!string.IsNullOrWhiteSpace(token))
				{
					KarmaTags.PushToGitHub(token.Trim(), "Xanzzlol", "Kunaitagsdb", (bool ok, string msg) =>
					{
						MelonLogger.Msg("[KarmaTags] " + msg);
					});
				}
			});
		}, "Push all tags to Xanzzlol/Kunaitagsdb");
		buttonCategory4.AddSingleButton("Push\nCustom", () =>
		{
			AskText("GitHub Token", "Next", "ghp_...", (string token) =>
			{
				if (!string.IsNullOrWhiteSpace(token))
				{
					AskText("owner/repo", "Push", "Xanzzlol/Kunaitagsdb", (string ownerRepo) =>
					{
						if (!string.IsNullOrWhiteSpace(ownerRepo))
						{
							string[] array = ownerRepo.Trim().Split('/');
							if (array.Length == 2)
							{
								KarmaTags.PushToGitHub(token.Trim(), array[0], array[1], (bool ok, string msg) =>
								{
									MelonLogger.Msg("[KarmaTags] " + msg);
								});
							}
						}
					});
				}
			});
		}, "Push tags to a custom repo");
		BuildEditorPage();
	}

	private static void BuildEditorPage()
	{
		EditorPage = new MenuPage("Tag Editor");
		_previewLabel = new MenuLabel(EditorPage, "<color=#888888>Preview: (empty)</color>");
		_previewLabel.Stretch();
		ButtonCategory buttonCategory = EditorPage.AddCategory("Tag Text");
		buttonCategory.AddSingleButton("Type\nTag Text", () =>
		{
			AskText("Tag Text", "Set", "Enter your tag text", (string text3) =>
			{
				if (text3 != null)
				{
					KarmaTags.CurrentEditText = text3.Trim();
					RefreshEditor();
				}
			});
		}, "Type the text for your tag");
		buttonCategory.AddSingleButton("Paste from\nClipboard", () =>
		{
			string systemCopyBuffer = GUIUtility.systemCopyBuffer;
			if (!string.IsNullOrWhiteSpace(systemCopyBuffer))
			{
				KarmaTags.CurrentEditText = systemCopyBuffer.Trim();
				RefreshEditor();
			}
		}, "Use clipboard text as tag");
		ButtonCategory buttonCategory2 = EditorPage.AddCategory("Color");
		_colorBtn = buttonCategory2.AddSingleButton("<color=#ffffff>White</color>", () =>
		{
			_colorIndex = (_colorIndex + 1) % KarmaTags.ColorPresets.Length;
			KarmaTags.CurrentEditColor = KarmaTags.ColorPresets[_colorIndex].Split(':')[0];
			RefreshEditor();
		}, "Cycle through colors (click to change)");
		buttonCategory2.AddSingleButton("Custom\nColor", () =>
		{
			AskText("Hex Color", "Set", "ff0000", (string hex) =>
			{
				if (!string.IsNullOrWhiteSpace(hex))
				{
					KarmaTags.CurrentEditColor = hex.Trim().TrimStart('#');
					RefreshEditor();
				}
			});
		}, "Enter a custom hex color");
		ButtonCategory buttonCategory3 = EditorPage.AddCategory("Color Presets");
		string[] colorPresets = KarmaTags.ColorPresets;
		foreach (string obj in colorPresets)
		{
			string[] array = obj.Split(':');
			string h = array[0];
			string text = array[1];
			buttonCategory3.AddSingleButton($"<color=#{h}>{text}</color>", () =>
			{
				KarmaTags.CurrentEditColor = h;
				for (int i = 0; i < KarmaTags.ColorPresets.Length; i++)
				{
					if (KarmaTags.ColorPresets[i].StartsWith(h))
					{
						_colorIndex = i;
						break;
					}
				}
				RefreshEditor();
			}, text);
		}
		ButtonCategory buttonCategory4 = EditorPage.AddCategory("Effects");
		_effectBtn = buttonCategory4.AddSingleButton("Effect:\nNone", () =>
		{
			_effectIndex = (_effectIndex + 1) % KarmaTags.Effects.Length;
			KarmaTags.CurrentEditEffect = KarmaTags.Effects[_effectIndex];
			RefreshEditor();
		}, "Cycle through effects");
		colorPresets = KarmaTags.Effects;
		foreach (string text2 in colorPresets)
		{
			if (text2 == "None")
			{
				continue;
			}
			string e = text2;
			buttonCategory4.AddSingleButton(e, () =>
			{
				KarmaTags.CurrentEditEffect = e;
				for (int i = 0; i < KarmaTags.Effects.Length; i++)
				{
					if (KarmaTags.Effects[i] == e)
					{
						_effectIndex = i;
						break;
					}
				}
				RefreshEditor();
			}, "Apply " + e + " effect");
		}
		ButtonCategory buttonCategory5 = EditorPage.AddCategory("Apply");
		buttonCategory5.AddSingleButton("<color=#00ff00>Apply\nTag</color>", () =>
		{
			string text3 = KarmaTags.BuildFinalTag();
			if (text3 != null && _targetUserId != null)
			{
				KarmaTags.AddLocalTag(_targetUserId, text3);
				MelonLogger.Msg("[KarmaTags] Applied '" + text3 + "' to " + _targetName);
			}
		}, "Apply the tag to the target player");
		buttonCategory5.AddSingleButton("<color=#ff4444>Clear\nTarget Tags</color>", () =>
		{
			if (_targetUserId != null)
			{
				KarmaTags.RemoveAllLocalTags(_targetUserId);
			}
		}, "Remove all tags from the target");
		buttonCategory5.AddSingleButton("Apply to\nSelf", () =>
		{
			string localUserId = GetLocalUserId();
			if (localUserId != null)
			{
				string text3 = KarmaTags.BuildFinalTag();
				if (text3 != null)
				{
					KarmaTags.AddLocalTag(localUserId, text3);
					MelonLogger.Msg("[KarmaTags] Applied '" + text3 + "' to self");
				}
			}
		}, "Apply this tag to yourself regardless of target");
	}

	private static void RefreshEditor()
	{
		try
		{
			string text = KarmaTags.BuildTagPreview();
			string text2 = (string.IsNullOrEmpty(_targetName) ? "?" : _targetName);
			_previewLabel?.SetText("Target: <color=#00ccff>" + text2 + "</color>\nPreview: " + text);
			string[] array = KarmaTags.ColorPresets[_colorIndex].Split(':');
			_colorBtn?.SetText($"<color=#{array[0]}>{array[1]}</color>");
			_effectBtn?.SetText("Effect:\n" + KarmaTags.CurrentEditEffect);
		}
		catch
		{
		}
	}

	public static void RefreshCurrentTags()
	{
		try
		{
			string localUserId = GetLocalUserId();
			if (localUserId != null && _currentTagsLabel != null)
			{
				List<string> tags = KarmaTags.GetTags(localUserId);
				if (tags == null || tags.Count == 0)
				{
					_currentTagsLabel.SetText("<color=#888888>No tags set</color>");
				}
				else
				{
					_currentTagsLabel.SetText("Your tags: " + string.Join(", ", tags));
				}
			}
		}
		catch
		{
		}
	}

	private static void AddPreset(ButtonCategory cat, string label, string hex)
	{
		cat.AddSingleButton($"<color=#{hex}>{label}</color>", () =>
		{
			string localUserId = GetLocalUserId();
			if (localUserId != null)
			{
				KarmaTags.AddLocalTag(localUserId, $"<color=#{hex}>{label}</color>");
			}
		}, "Quick-add " + label + " tag to yourself");
	}

	private static string GetLocalUserId()
	{
		try
		{
			return PlayerExtensions.GetLocalPlayer()?.GetUserId();
		}
		catch
		{
			return null;
		}
	}

	private static string FindUserIdByName(string name)
	{
		try
		{
			foreach (Types.Karmaplate allNameplate in Nameplates.AllNameplates)
			{
				if ((Object)(object)allNameplate == (Object)null || (Object)(object)allNameplate.VRCPlayer == (Object)null)
				{
					continue;
				}
				try
				{
					if (allNameplate.VRCPlayer.GetDisplayName().Equals(name, StringComparison.OrdinalIgnoreCase))
					{
						return allNameplate.VRCPlayer.GetUserId();
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
