using System;
using System.Collections.Generic;
using Karma.ButtonAPI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.Api;

public class MenuPage
{
	internal static readonly Dictionary<string, MenuPage> ByName = new Dictionary<string, MenuPage>();

	internal readonly VRCPage Page;

	public readonly GameObject GameObject;

	public readonly Transform Content;

	public GameObject BackButton;

	public readonly RectMask2D Mask;

	public string PageName;

	public List<ButtonCategory> Categories = new List<ButtonCategory>();

	public List<ToggleButton> Toggles = new List<ToggleButton>();

	public List<SingleButton> Singles = new List<SingleButton>();

	public List<MenuSlider> Sliders = new List<MenuSlider>();

	public MenuPage(string title, bool addToPageList = true, Action onOpen = null)
	{
		PageName = title;
		Page = new VRCPage(title, root: false, backButton: true, onOpen != null, onOpen);
		GameObject = ((Component)Page.Page).gameObject;
		Content = Page.MenuContents;
		Mask = Page.menuMask;
		Transform val = GameObject.transform.GetChild(0).Find("LeftItemContainer/Button_Back");
		BackButton = (((Object)(object)val != (Object)null) ? ((Component)val).gameObject : null);
		ByName[title] = this;
	}

	public void AddExtButton(Action onClick, string tooltip, Sprite icon)
	{
		Page.AddExtButton(UnityAction.op_Implicit(onClick), tooltip, icon);
	}

	public ButtonCategory AddCategory(string title, bool scrollable = false, int rows = 1)
	{
		ButtonCategory buttonCategory = new ButtonCategory(this, title, scrollable, rows);
		Categories.Add(buttonCategory);
		return buttonCategory;
	}

	public SingleButton AddSingleButton(string text, Action onClick, string tooltip, bool showJumpBadge = false, Sprite icon = null)
	{
		SingleButton singleButton = new SingleButton(this, text, onClick, tooltip, showJumpBadge, icon);
		Singles.Add(singleButton);
		return singleButton;
	}

	public ToggleButton AddToggleButton(string text, Action onEnable, Action onDisable, string tooltip, bool saveInConfig = false, bool defaultState = false, string configName = null)
	{
		ToggleButton toggleButton = new ToggleButton(this, text, onEnable, onDisable, tooltip, saveInConfig, defaultState, configName);
		Toggles.Add(toggleButton);
		return toggleButton;
	}

	public MenuSlider AddSlider(string text, string tooltip, Action<float> onChanged, float min = 100f, float max = 100f, float defaultValue = 50f, bool floor = false, bool percent = true)
	{
		MenuSlider menuSlider = new MenuSlider(this, text, tooltip, onChanged, min, max, defaultValue, floor, percent);
		Sliders.Add(menuSlider);
		return menuSlider;
	}

	public void Open()
	{
		Page.OpenMenu();
	}

	public void Close()
	{
		Page.CloseMenu();
	}
}
