using System;
using Il2CppTMPro;
using Karma.ButtonAPI.QM.Extras;
using Karma.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class MenuSlider
{
	public TextMeshProUGUI SliderText;

	public TextMeshProUGUI SliderPercentText;

	public Slider SliderComponent;

	public Image Image;

	private readonly bool Floor;

	private readonly bool Percent;

	private readonly bool Save;

	private Action<float> OnChanged;

	public string ConfigName;

	public string ConfigButtonPath;

	public string CategoryName;

	public string PageName;

	public bool SetDefaultState;

	public GameObject GameObject;

	public MenuSlider(MenuPage menuPage, string text, string tooltip, Action<float> onChanged, float min = 0f, float max = 100f, float defaultValue = 50f, bool floor = false, bool percent = true)
		: this(menuPage.Content, text, tooltip, onChanged, min, max, defaultValue, floor, percent, saveInConfig: false, menuPage.PageName ?? "")
	{
	}

	public MenuSlider(ButtonCategory buttonCategory, string text, string tooltip, Action<float> onChanged, float min = 0f, float max = 100f, float defaultValue = 50f, bool floor = false, bool percent = true)
		: this(buttonCategory.GameObject.transform.parent, text, tooltip, onChanged, min, max, defaultValue, floor, percent, saveInConfig: true, buttonCategory.PageName + "/" + buttonCategory.CategoryName)
	{
	}

	public MenuSlider(Transform parent, string text, string tooltip, Action<float> onChanged, float min = 0f, float max = 100f, float defaultValue = 50f, bool floor = false, bool percent = true, bool saveInConfig = false, string configPath = "")
	{
		Floor = floor;
		Percent = percent;
		Save = saveInConfig;
		OnChanged = onChanged;
		ConfigButtonPath = (configPath ?? "").Replace("\n", " ").Replace("[", "").Replace("]", "")
			.Replace(".", "")
			.Replace(":", "")
			.Replace("(", "")
			.Replace(")", "");
		ConfigName = (text ?? "").Replace("\n", "").Replace("[", "").Replace("]", "")
			.Replace(".", "")
			.Replace("/", "")
			.Replace(":", "")
			.Replace(" ", "")
			.Replace("(", "")
			.Replace(")", "");
		VRCSlider vRCSlider = new VRCSlider(parent, text, tooltip, (float v, VRCSlider _) =>
		{
			Changed(v);
		}, defaultValue, min, max);
		GameObject = vRCSlider.gameObject;
		((Object)GameObject).name = "[Karma] " + ConfigName;
		SliderText = vRCSlider.TextMeshPro;
		SliderComponent = (Slider)(object)vRCSlider.snapSlider;
		Transform val = vRCSlider.slider.parent.Find("Text_MM_H3");
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.SetActive(true);
			SliderPercentText = ((Component)val).GetComponent<TextMeshProUGUI>();
		}
		Transform val2 = vRCSlider.slider.Find("Fill Area/Fill");
		Image = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<Image>() : null);
		if (Save && ConfigFile.File.HasKey(ConfigButtonPath, ConfigName))
		{
			SetValue(ConfigFile.File.GetFloat(ConfigButtonPath, ConfigName, 0f, false), invoke: true);
		}
		else
		{
			SetValue(defaultValue, invoke: true);
		}
	}

	private void Changed(float val)
	{
		if ((Object)(object)SliderPercentText != (Object)null)
		{
			((TMP_Text)SliderPercentText).text = (Floor ? Mathf.Floor(val).ToString() : val.ToString("0")) + (Percent ? "%" : "");
		}
		try
		{
			OnChanged?.Invoke(val);
		}
		catch
		{
		}
		if (Save)
		{
			ConfigFile.File.SetFloat(ConfigButtonPath, ConfigName, val);
		}
	}

	public void SetAction(Action<float> onChanged)
	{
		OnChanged = onChanged;
	}

	public void SetText(string text)
	{
		((TMP_Text)SliderText).text = text;
	}

	public void SetTooltip(string tooltip)
	{
	}

	public void SetInteractable(bool interactable)
	{
		((Selectable)SliderComponent).interactable = interactable;
	}

	public void SetActive(bool active)
	{
		GameObject.SetActive(active);
	}

	public void SetValue(float value, bool invoke = false)
	{
		try
		{
			SliderComponent.SetValueWithoutNotify(value);
			if (invoke)
			{
				Changed(value);
			}
			else if ((Object)(object)SliderPercentText != (Object)null)
			{
				((TMP_Text)SliderPercentText).text = (Floor ? Mathf.Floor(value).ToString() : value.ToString("0")) + (Percent ? "%" : "");
			}
		}
		catch
		{
		}
	}
}
