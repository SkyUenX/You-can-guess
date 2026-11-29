using System;
using Il2Cpp;
using Il2CppTMPro;
using Karma.ButtonAPI.Buttons;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.ButtonAPI.QM.Extras;

public class VRCSlider
{
	public GameObject gameObject { get; private set; }

	public TextMeshProUGUI TextMeshPro { get; private set; }

	public Transform transform { get; private set; }

	public Transform slider { get; private set; }

	public SnapSliderExtendedCallbacks snapSlider { get; private set; }

	public VRCSlider(Transform menu, string text, string tooltip, Action<float, VRCSlider> listener, float defaultValue = 0f, float minValue = 0f, float maxValue = 100f)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		VRCSlider _this = this;
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		transform = Object.Instantiate<Transform>(APIBase.Slider, menu);
		gameObject = ((Component)transform).gameObject;
		((Object)gameObject).name = text;
		((TMP_Text)(TextMeshPro = ((Component)gameObject.transform.Find("LeftItemContainer/Title")).GetComponent<TextMeshProUGUI>())).text = text;
		((TMP_Text)TextMeshPro).richText = true;
		slider = gameObject.transform.Find("RightItemContainer/Slider");
		snapSlider = ((Component)slider).GetComponent<SnapSliderExtendedCallbacks>();
		snapSlider.field_Private_UnityEvent_0 = new UnityEvent();
		((Slider)snapSlider).onValueChanged = new SliderEvent();
		((Slider)snapSlider).minValue = minValue;
		((Slider)snapSlider).maxValue = maxValue;
		((Slider)snapSlider).value = defaultValue;
		((UnityEvent<float>)(object)((Slider)snapSlider).onValueChanged).AddListener(UnityAction<float>.op_Implicit((Action<float>)((float va) =>
		{
			listener(va, _this);
		})));
		((Component)slider.parent.Find("Text_MM_H3")).gameObject.active = false;
	}

	public VRCSlider PercentEnding(string ending = "%")
	{
		TextMeshProUGUI perst = ((Component)slider.parent.Find("Text_MM_H3")).GetComponent<TextMeshProUGUI>();
		((Component)perst).gameObject.active = true;
		((UnityEvent<float>)(object)((Slider)snapSlider).onValueChanged).AddListener(UnityAction<float>.op_Implicit((Action<float>)((float va) =>
		{
			((TMP_Text)perst).text = va.ToString("0.00") + ending;
		})));
		return this;
	}

	public VRCSlider Button(Action onClick, string toolTip = "", Sprite Icon = null)
	{
		return Button((VRCSlider tgl) =>
		{
			onClick?.Invoke();
		}, toolTip, Icon);
	}

	public VRCSlider Button(Action<VRCSlider> onClick, string toolTip = "", Sprite Icon = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003c: Expected Obj, but got Unknown
		Transform val = slider.parent.Find("Button");
		Button component = ((Component)val).GetComponent<Button>();
		ButtonClickedEvent val2 = new ButtonClickedEvent();
		ButtonClickedEvent val3 = val2;
		component.onClick = val2;
		((UnityEvent)val3).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			onClick?.Invoke(this);
		})));
		((Component)val).gameObject.active = true;
		if ((Object)(object)Icon != (Object)null)
		{
			((Component)val.Find("Icon")).GetComponent<Image>().sprite = Icon;
		}
		return this;
	}

	public VRCToggle Toggle(string text, Action<bool> listenr, bool defaultState = false, string OffTooltip = null, string OnToolTip = null, Sprite onimage = null, Sprite offimage = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		VRCToggle vRCToggle = new VRCToggle(slider.parent, text, listenr, defaultState, OffTooltip, OnToolTip, onimage, offimage);
		((Component)vRCToggle.OnImage).transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		((Component)vRCToggle.OnImage).transform.localPosition = new Vector3(21.5f, 35f, 0f);
		((Component)vRCToggle.OffImage).transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
		((Component)vRCToggle.OffImage).transform.localPosition = new Vector3(-22.5f, 24.5f, 0f);
		((TMP_Text)vRCToggle.TMProCompnt).transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		((TMP_Text)vRCToggle.TMProCompnt).transform.localPosition = new Vector3(0f, -35f, 0f);
		vRCToggle.GetTransform().Find("Background").localScale = new Vector3(1f, 0.5f, 1f);
		return vRCToggle;
	}

	public VRCSlider(VRCPage menu, string text, string tooltip, Action<float> listener, float defaultValue = 0f, float minValue = 0f, float maxValue = 100f)
		: this(menu.MenuContents, text, tooltip, (float va, VRCSlider _) =>
		{
			listener(va);
		}, defaultValue, minValue, maxValue)
	{
	}

	public VRCSlider(VRCPage menu, string text, string tooltip, Action<float, VRCSlider> listener, float defaultValue = 0f, float minValue = 0f, float maxValue = 100f)
		: this(menu.MenuContents, text, tooltip, listener, defaultValue, minValue, maxValue)
	{
	}
}
