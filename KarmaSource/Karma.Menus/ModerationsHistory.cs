using System.Collections.Generic;
using System.IO;
using Il2CppTMPro;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Menus;

internal class ModerationsHistory
{
	public static MenuPage Page;

	public static ButtonCategory Moderations;

	public static List<Types.Moderation> AllModerations = new List<Types.Moderation>();

	public static bool Loaded = false;

	public static void Initialize()
	{
		if (JsonConvert.DeserializeObject<List<Types.Moderation>>(File.ReadAllText(Files.ModerationsFile)) != null)
		{
			AllModerations = JsonConvert.DeserializeObject<List<Types.Moderation>>(File.ReadAllText(Files.ModerationsFile));
		}
		Page = new MenuPage("Moderations history");
		Moderations = Page.AddCategory("");
		Refresh();
		Loaded = true;
	}

	public static void Refresh()
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Page.Categories.Remove(Moderations);
		foreach (SingleButton single in Moderations.Singles)
		{
			Object.Destroy((Object)(object)single.GameObject);
		}
		Moderations.Singles.Clear();
		foreach (Types.Moderation Moderation in AllModerations)
		{
			((TMP_Text)Moderations.AddSingleButton(Moderation.senderName + " " + Moderation.type + " " + Moderation.targetName, () =>
			{
				QuickMenuExtensions.OpenProfile(Moderation.senderId);
			}, "Press to select " + Moderation.senderName).ButtonText).transform.localPosition = new Vector3(0f, -35f, 0f);
		}
		Page.Categories.Add(Moderations);
	}

	public static void Add(Types.Moderation moderation)
	{
		if (Loaded)
		{
			if (AllModerations.Count > 31)
			{
				AllModerations.RemoveAt(AllModerations.Count - 1);
			}
			AllModerations.Insert(0, moderation);
			File.WriteAllText(Files.ModerationsFile, JsonConvert.SerializeObject(AllModerations, Formatting.Indented));
			Refresh();
		}
	}
}
