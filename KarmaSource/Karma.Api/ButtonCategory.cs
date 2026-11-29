using System;
using System.Collections.Generic;
using Il2CppTMPro;
using Karma.ButtonAPI.Groups;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class ButtonCategory
{
	private readonly TextMeshProUGUI HeaderText;

	private readonly ButtonGroup Group;

	public readonly GameObject ButtonsGroup;

	public GameObject GameObject;

	public GameObject HeaderGameObject;

	public readonly RectMask2D ParentMenuMask;

	public string PageName;

	public string CategoryName;

	public List<ToggleButton> Toggles = new List<ToggleButton>();

	public List<SingleButton> Singles = new List<SingleButton>();

	public List<MenuSlider> Sliders = new List<MenuSlider>();

	public ButtonCategory(Transform parent, string title, bool scrollable = false, int rows = 1)
	{
		Group = new ButtonGroup(parent, title ?? "", string.IsNullOrEmpty(title), (TextAnchor)1);
		HeaderGameObject = Group.headerGameObject;
		HeaderText = (Group.WasNoText ? null : Group.TMProCompnt);
		ButtonsGroup = Group.gameObject;
		((Object)ButtonsGroup).name = "[Karma] Category_" + title;
		GameObject = ButtonsGroup;
		ParentMenuMask = Group.parentMenuMask;
	}

	public ButtonCategory(MenuPage menuPage, string title, bool scrollable = false, int rows = 1)
		: this(menuPage.Content, title, scrollable, rows)
	{
		PageName = menuPage.PageName;
		CategoryName = title;
	}

	public SingleButton AddSingleButton(string text, Action onClick, string tooltip, bool showJumpBadge = false, Sprite icon = null, bool half = false)
	{
		SingleButton singleButton = new SingleButton(this, text, onClick, tooltip, showJumpBadge, icon, half);
		Singles.Add(singleButton);
		return singleButton;
	}

	public ToggleButton AddToggleButton(string text, Action onEnable, Action onDisable, string tooltip, bool saveInConfig = false, bool defaultState = false, string configName = null)
	{
		ToggleButton toggleButton = new ToggleButton(this, text, onEnable, onDisable, tooltip, saveInConfig, defaultState, configName);
		Toggles.Add(toggleButton);
		return toggleButton;
	}

	public MenuSlider AddSlider(string text, string tooltip, Action<float> onChanged, float min = 0f, float max = 100f, float defaultValue = 50f, bool floor = false, bool percent = true)
	{
		MenuSlider menuSlider = new MenuSlider(this, text, tooltip, onChanged, min, max, defaultValue, floor, percent);
		Sliders.Add(menuSlider);
		return menuSlider;
	}

	public void SetText(string text)
	{
		if ((Object)(object)HeaderText != (Object)null)
		{
			((TMP_Text)HeaderText).text = text;
		}
	}

	public void Destroy()
	{
		if ((Object)(object)HeaderGameObject != (Object)null)
		{
			Object.Destroy((Object)(object)HeaderGameObject);
		}
		Object.Destroy((Object)(object)ButtonsGroup);
	}

	public void SetActive(bool active)
	{
		if ((Object)(object)HeaderGameObject != (Object)null)
		{
			HeaderGameObject.SetActive(active);
		}
		ButtonsGroup.SetActive(active);
	}
}
