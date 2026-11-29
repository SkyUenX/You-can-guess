using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Controls;
using Karma.ButtonAPI.Extras;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Buttons;

public class VRCToggle : ToggleControl
{
	private static Transform ToggleTemplate;

	public VRCToggle(Transform menu, string text, Action<bool, VRCToggle> listener, bool DefaultState = false, string OffTooltip = null, string OnToolTip = null, Sprite onimage = null, Sprite offimage = null, bool half = false)
	{
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		if (OffTooltip == null)
		{
			OffTooltip = "Turn On " + text.Replace("\n", string.Empty);
		}
		if (OnToolTip == null)
		{
			OnToolTip = "Turn Off " + text.Replace("\n", string.Empty);
		}
		if ((Object)(object)ToggleTemplate == (Object)null)
		{
			VRCButton vRCButton = new VRCButton(APIBase.ButtonGrp.transform, text, string.Empty, () =>
			{
			});
			ToggleTemplate = vRCButton.transform;
			Object.DestroyImmediate((Object)(object)((Component)ToggleTemplate).GetComponent<Button>());
			Object.DestroyImmediate((Object)(object)ToggleTemplate.Find("Icons/Icon_Secondary"));
			Object.DestroyImmediate((Object)(object)ToggleTemplate.Find("Badge_Close"));
			Object.DestroyImmediate((Object)(object)ToggleTemplate.Find("Badge_MMJump"));
			((Component)ToggleTemplate).gameObject.AddComponent<Toggle>();
			Transform val = ((Component)vRCButton.ImgCompnt).transform;
			((Object)val).name = "Icon_Off";
			Transform val2 = Object.Instantiate<Transform>(val, val.parent);
			((Object)val2).name = "Icon_On";
			((Component)val).gameObject.active = true;
			((Component)val2).gameObject.active = true;
			((Component)val).transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
			((Component)ToggleTemplate).gameObject.SetActive(false);
		}
		gameObject = ((Component)(transform = Object.Instantiate<Transform>(ToggleTemplate, menu))).gameObject;
		gameObject.SetActive(true);
		((Object)gameObject).name = text;
		ToggleCompnt = transform.GetOrAddComponent<Toggle>();
		TMProCompnt = ((Component)transform).GetComponentInChildren<TextMeshProUGUI>();
		Text = text;
		((TMP_Text)TMProCompnt).text = text;
		((TMP_Text)TMProCompnt).richText = true;
		OnImage = ((Component)gameObject.transform.Find("Icons/Icon_On")).GetComponent<Image>();
		OffImage = ((Component)gameObject.transform.Find("Icons/Icon_Off")).GetComponent<Image>();
		((Component)OffImage).transform.localPosition = new Vector3(-46f, 0f, 0f);
		((Component)OnImage).transform.localPosition = new Vector3(49f, 0f, 0f);
		Listener = listener;
		SoftSetState(DefaultState);
		SetImages(checkForNull: true, onimage, offimage);
		SetToolTip(DefaultState ? OnToolTip : OffTooltip);
		if (half)
		{
			TurnHalf();
		}
		inst = this;
	}

	public VRCToggle RSetActive(bool val)
	{
		SetActive(val);
		return this;
	}

	public VRCToggle(ButtonGroupControl buttonGroup, string text, Action<bool, VRCToggle> stateChanged, bool DefaultState = false, string OffTooltip = "Off", string OnToolTip = "On", Sprite onimage = null, Sprite offimage = null, bool half = false)
		: this(buttonGroup.GroupContents.transform, text, stateChanged, DefaultState, OffTooltip, OnToolTip, onimage, offimage, half)
	{
		buttonGroup._toggles.Add(this);
	}

	public VRCToggle(ButtonGroupControl buttonGroup, string text, Action<bool> stateChanged, bool DefaultState = false, string OffTooltip = "Off", string OnToolTip = "On", Sprite onimage = null, Sprite offimage = null, bool half = false)
		: this(buttonGroup, text, (bool val, VRCToggle _) =>
		{
			stateChanged(val);
		}, DefaultState, OffTooltip, OnToolTip, onimage, offimage, half)
	{
	}

	public VRCToggle(Transform menu, string text, Action<bool> stateChanged, bool DefaultState = false, string OffTooltip = "Off", string OnToolTip = "On", Sprite onimage = null, Sprite offimage = null, bool half = false)
		: this(menu, text, (bool val, VRCToggle _) =>
		{
			stateChanged(val);
		}, DefaultState, OffTooltip, OnToolTip, onimage, offimage, half)
	{
	}
}
