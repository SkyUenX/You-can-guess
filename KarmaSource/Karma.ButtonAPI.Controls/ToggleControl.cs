using System;
using Il2Cpp;
using Il2CppTMPro;
using Karma.ButtonAPI.Buttons;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Controls;

public class ToggleControl : Root
{
	internal VRCToggle inst;

	public bool IsHalf { get; internal set; }

	public Image OnImage { get; internal set; }

	public Image OffImage { get; internal set; }

	public Toggle ToggleCompnt { get; internal set; }

	public ToolTip TipComp { get; internal set; }

	internal Action<bool, VRCToggle> Listener { get; set; }

	public bool State
	{
		get
		{
			return ToggleCompnt.isOn;
		}
		set
		{
			ToggleCompnt.isOn = value;
		}
	}

	public void SetAction(Action<bool> newAction)
	{
		Listener = (bool val, VRCToggle _) =>
		{
			newAction(val);
		};
	}

	public void SetAction(Action<bool, VRCToggle> newAction)
	{
		Listener = newAction;
	}

	public void SoftSetState(bool value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		ToggleCompnt.onValueChanged = new ToggleEvent();
		State = value;
		((UnityEvent<bool>)(object)ToggleCompnt.onValueChanged).AddListener(UnityAction<bool>.op_Implicit((Action<bool>)((bool val) =>
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			APIBase.SafelyInvolk(val, (bool va) =>
			{
				Listener(va, inst);
			}, Text);
			APIBase.Events.onVRCToggleValChange?.Invoke(inst, val);
			if ((Object)(object)OnImage != (Object)null)
			{
				((Graphic)OnImage).color = new Color(((Graphic)OnImage).color.r, ((Graphic)OnImage).color.g, ((Graphic)OnImage).color.b, val ? 1f : 0.17f);
			}
			if ((Object)(object)OffImage != (Object)null)
			{
				((Graphic)OffImage).color = new Color(((Graphic)OffImage).color.r, ((Graphic)OffImage).color.g, ((Graphic)OffImage).color.b, val ? 0.17f : 1f);
			}
			if (IsHalf)
			{
				if ((Object)(object)OffImage != (Object)null)
				{
					((Component)OffImage).gameObject.active = !val;
				}
				if ((Object)(object)OnImage != (Object)null)
				{
					((Component)OnImage).gameObject.active = val;
				}
			}
		})));
		if ((Object)(object)OnImage != (Object)null)
		{
			((Graphic)OnImage).color = new Color(((Graphic)OnImage).color.r, ((Graphic)OnImage).color.g, ((Graphic)OnImage).color.b, value ? 1f : 0.17f);
		}
		if ((Object)(object)OffImage != (Object)null)
		{
			((Graphic)OffImage).color = new Color(((Graphic)OffImage).color.r, ((Graphic)OffImage).color.g, ((Graphic)OffImage).color.b, value ? 0.17f : 1f);
		}
	}

	public void Toggle()
	{
		State = !State;
	}

	public (Sprite, Sprite) SetImages(Sprite onSprite = null, Sprite offSprite = null)
	{
		OffImage.sprite = offSprite;
		OnImage.sprite = onSprite;
		return (onSprite, offSprite);
	}

	public void SetInteractable(bool val)
	{
		((Selectable)ToggleCompnt).interactable = val;
	}

	public (Sprite, Sprite) SetImages(bool checkForNull, Sprite onSprite = null, Sprite offSprite = null)
	{
		if (checkForNull)
		{
			if ((Object)(object)onSprite == (Object)null)
			{
				onSprite = APIBase.OnSprite;
			}
			if ((Object)(object)offSprite == (Object)null)
			{
				offSprite = APIBase.OffSprite;
			}
		}
		if ((Object)(object)offSprite != (Object)null)
		{
			OffImage.sprite = offSprite;
		}
		if ((Object)(object)onSprite != (Object)null)
		{
			OnImage.sprite = onSprite;
		}
		return (onSprite, offSprite);
	}

	public void TurnHalf(Vector3 TogglePoz, float FontSize = 24f)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		gameObject.transform.localPosition = TogglePoz;
		TurnHalf(FontSize);
	}

	public void TurnHalf(float FontSize = 24f)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if (IsHalf)
		{
			throw new Exception("Toggle is ALREADY half!");
		}
		IsHalf = true;
		((Component)OnImage).transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
		((Component)OnImage).transform.localPosition = new Vector3(-52f, -5f, 0f);
		((Component)OnImage).gameObject.SetActive(State);
		((Component)OffImage).transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
		((Component)OffImage).transform.localPosition = new Vector3(-52f, -5f, 0f);
		((Component)OffImage).gameObject.SetActive(!State);
		((TMP_Text)TMProCompnt).fontSize = FontSize;
		((TMP_Text)TMProCompnt).transform.localPosition = new Vector3(34.5f, 33f, 0f);
		((Behaviour)((Component)((TMP_Text)TMProCompnt).transform.parent).GetComponent<LayoutElement>()).enabled = false;
		((Component)TMProCompnt).GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 50f);
		((Component)gameObject.transform.Find("Background")).GetComponent<RectTransform>().sizeDelta = new Vector2(0f, -80f);
		Listener = (Action<bool, VRCToggle>)Delegate.Combine(Listener, (Action<bool, VRCToggle>)((bool val, VRCToggle _) =>
		{
			((Component)OffImage).gameObject.active = !val;
			((Component)OnImage).gameObject.active = val;
		}));
	}
}
