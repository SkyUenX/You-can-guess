using Il2CppTMPro;
using Karma.ButtonAPI;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class MenuTab
{
	public GameObject GameObject;

	private readonly Image TabIcon;

	private readonly GameObject BadgeGameObject;

	private readonly TextMeshProUGUI BadgeText;

	public MenuTab(string title, Sprite icon = null)
	{
		MenuPage.ByName.TryGetValue(title, out var value);
		Tab tab = new Tab(value?.Page, title, icon);
		GameObject = tab.gameObject;
		((Object)GameObject).name = "[Karma] " + title + "Tab";
		TabIcon = tab.tabIcon;
		BadgeGameObject = tab.badgeGameObject;
		BadgeText = tab.badgeText;
	}

	public void SetBadge(bool show = true, string text = "")
	{
		if (!((Object)(object)BadgeGameObject == (Object)null) && !((Object)(object)BadgeText == (Object)null))
		{
			BadgeGameObject.SetActive(show);
			((TMP_Text)BadgeText).text = text;
		}
	}
}
