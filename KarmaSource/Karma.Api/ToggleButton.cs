using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Buttons;
using Karma.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class ToggleButton
{
	public readonly TextMeshProUGUI TextComponent;

	public readonly Image IconOn;

	public readonly Image IconOff;

	private readonly Toggle Toggle;

	private readonly VRCToggle Inner;

	public readonly GameObject GameObject;

	public string ConfigName;

	public string ConfigButtonPath;

	public string CategoryName;

	public string PageName;

	public bool ShouldSaveInConfig;

	public bool SetDefaultState;

	private Action OnEnable;

	private Action OnDisable;

	public ToggleButton(MenuPage menuPage, string text, Action onEnable, Action onDisable, string tooltip, bool saveInConfig = false, bool defaultState = false, string configName = null)
		: this(menuPage.Content, text, onEnable, onDisable, tooltip, saveInConfig, defaultState, configName, menuPage.PageName ?? "")
	{
	}

	public ToggleButton(ButtonCategory buttonCategory, string text, Action onEnable, Action onDisable, string tooltip, bool saveInConfig = false, bool defaultState = false, string configName = null)
		: this(buttonCategory.GameObject.transform, text, onEnable, onDisable, tooltip, saveInConfig, defaultState, configName, buttonCategory.PageName + "/" + buttonCategory.CategoryName)
	{
	}

	public ToggleButton(Transform parent, string text, Action onEnable, Action onDisable, string tooltip, bool saveInConfig = false, bool defaultState = false, string configName = null, string configPath = "")
	{
		ConfigButtonPath = Sanitize(configPath, keepSlash: true);
		ConfigName = Sanitize(text, keepSlash: false);
		OnEnable = onEnable;
		OnDisable = onDisable;
		ShouldSaveInConfig = saveInConfig;
		Inner = new VRCToggle(parent, text, Changed, DefaultState: false, tooltip, tooltip);
		GameObject = Inner.gameObject;
		((Object)GameObject).name = "[Karma] " + ConfigName;
		TextComponent = Inner.TMProCompnt;
		IconOn = Inner.OnImage;
		IconOff = Inner.OffImage;
		Toggle = Inner.ToggleCompnt;
		if (saveInConfig)
		{
			if (ConfigFile.File.HasKey(ConfigButtonPath, ConfigName))
			{
				bool flag = ConfigFile.File.GetBool(ConfigButtonPath, ConfigName, false, false);
				SetToggleState(flag, flag);
			}
			else
			{
				SetToggleState(defaultState, invoke: true);
			}
		}
	}

	private static string Sanitize(string s, bool keepSlash)
	{
		s = (s ?? "").Replace("[", "").Replace("]", "").Replace(".", "")
			.Replace(":", "")
			.Replace("(", "")
			.Replace(")", "");
		if (!keepSlash)
		{
			return s.Replace("\n", "").Replace("/", "").Replace(" ", "");
		}
		return s.Replace("\n", " ");
	}

	private void Changed(bool state)
	{
		try
		{
			if (state)
			{
				OnEnable?.Invoke();
			}
			else
			{
				OnDisable?.Invoke();
			}
		}
		catch (Exception ex)
		{
			Logger.Log(ConfigName + " => " + ex.Message, Logger.Type.Debug);
		}
		if (ShouldSaveInConfig)
		{
			ConfigFile.File.SetBool(ConfigButtonPath, ConfigName, state);
		}
	}

	public void SetActions(Action onEnable, Action onDisable)
	{
		OnEnable = onEnable;
		OnDisable = onDisable;
	}

	public void SetText(string text)
	{
		Inner.Text = text;
	}

	public void SetTooltip(string tooltip)
	{
		Inner.SetToolTip(tooltip);
	}

	public void SetIcon(Sprite sprite)
	{
		if (!((Object)(object)sprite == (Object)null))
		{
			IconOn.sprite = sprite;
			IconOn.overrideSprite = sprite;
			((Component)IconOn).gameObject.SetActive(true);
		}
		else
		{
			((Component)IconOn).gameObject.SetActive(false);
		}
	}

	public void SetToggleState(bool state, bool invoke)
	{
		Inner.SoftSetState(state);
		if (invoke)
		{
			Changed(state);
		}
		else if (ShouldSaveInConfig)
		{
			ConfigFile.File.SetBool(ConfigButtonPath, ConfigName, state);
		}
	}

	public void SetInteractable(bool interactable)
	{
		Inner.SetInteractable(interactable);
	}

	public void SetActive(bool active)
	{
		GameObject.SetActive(active);
	}
}
