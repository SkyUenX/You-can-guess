using System.Collections.Generic;
using Il2Cpp;
using UnityEngine;

namespace Karma.Modules;

internal class LewdFilter
{
	internal static List<string> TogglesOff = new List<string>
	{
		"cloth", "shirt", "short", "pant", "under", "undi", "jacket", "pasties", "top", "bra",
		"skirt", "tail", "harness", "underwear", "belt", "jean", "trouser", "boxers", "hoodi", "bottom",
		"dress", "bandage", "bondage", "sweat", "cardig", "corset", "tiddy", "pastie", "google", "glasses",
		"suit", "stocking", "jewel", "frill", "gauze", "cover", "pubic", "sfw", "harn", "biki",
		"off", "disable", "sweater"
	};

	internal static List<string> TogglesOn = new List<string>
	{
		"penis", "dick", "cock", "futa", "dildo", "strap", "shlong", "dong", "vibrat", "lovense",
		"sex", "toy", "butt", "plug", "whip", "cum", "sperm", "facial", "nude", "naked",
		"nsfw", "blindfold", "colar", "pet"
	};

	public static void Apply(VRCPlayer vrcPlayer)
	{
		foreach (Transform componentsInChild in ((Component)vrcPlayer.field_Private_VRCAvatarManager_0).gameObject.GetComponentsInChildren<Transform>(true))
		{
			if (!((Object)componentsInChild).name.ToLower().Contains("avatar"))
			{
				continue;
			}
			foreach (Renderer componentsInChild2 in ((Component)componentsInChild).GetComponentsInChildren<Renderer>(true))
			{
				foreach (string item in TogglesOn)
				{
					if (((Object)componentsInChild2).name.ToLower().Contains(item))
					{
						((Component)componentsInChild2).gameObject.SetActive(true);
					}
				}
				foreach (string item2 in TogglesOff)
				{
					if (((Object)componentsInChild2).name.ToLower().Contains(item2))
					{
						Object.Destroy((Object)(object)((Component)componentsInChild2).gameObject);
					}
				}
			}
		}
	}
}
