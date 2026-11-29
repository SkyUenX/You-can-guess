using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Buttons;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Controls;

public class ExtentedControl : Root
{
	public enum HalfType
	{
		Top,
		Normal,
		Bottom
	}

	internal VRCButton inst;

	public Button ButtonCompnt { get; internal set; }

	public Image ImgCompnt { get; internal set; }

	public Action onClickAction { get; set; }

	public string ToolTip { get; internal set; }

	public void SetSprite(Sprite sprite)
	{
		ImgCompnt.sprite = sprite;
	}

	public Sprite GetSprite()
	{
		return ImgCompnt.sprite;
	}

	public void ShowSubMenuIcon(bool state)
	{
		((Component)gameObject.transform.Find("Badge_MMJump")).gameObject.SetActive(state);
	}

	public void SetIconColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)ImgCompnt).color = color;
	}

	public override string SetToolTip(string tip)
	{
		ToolTip = tip;
		return base.SetToolTip(tip);
	}

	public void SetAction(Action newAction)
	{
		SetAction((VRCButton _) =>
		{
			newAction();
		});
	}

	public void SetAction(Action<VRCButton> newAction)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		ButtonCompnt.onClick = new ButtonClickedEvent();
		onClickAction = () =>
		{
			newAction(inst);
		};
		((UnityEvent)ButtonCompnt.onClick).AddListener(UnityAction.op_Implicit((Action)(() =>
		{
			APIBase.SafelyInvolk(onClickAction, Text);
		})));
	}

	public void SetBackgroundImage(Sprite newImg)
	{
		((Component)gameObject.transform.Find("Background")).GetComponent<Image>().sprite = newImg;
		((Component)gameObject.transform.Find("Background")).GetComponent<Image>().overrideSprite = newImg;
	}

	public void InvokeAction()
	{
		onClickAction();
	}

	internal void ResetTextPox()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)TMProCompnt).transform.localPosition = new Vector3(0f, 0f, 0f);
	}

	public void TurnHalf(HalfType Type, bool IsGroup)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		((Component)ImgCompnt).gameObject.active = false;
		((TMP_Text)TMProCompnt).fontSize = 22f;
		Transform val = gameObject.transform.Find("Badge_MMJump");
		val.localPosition = new Vector3(val.localPosition.x, val.localPosition.y - 34f, val.localPosition.z);
		if (IsGroup)
		{
			((Component)gameObject.transform.Find("Background")).GetComponent<RectTransform>().sizeDelta = new Vector2(0f, -115f);
		}
		else
		{
			((Component)gameObject.transform.Find("Background")).GetComponent<RectTransform>().sizeDelta = new Vector2(0f, -80f);
		}
		switch (Type)
		{
		case HalfType.Top:
			((Component)ImgCompnt).transform.localPosition = new Vector3(0f, 0f, 0f);
			((TMP_Text)TMProCompnt).transform.localPosition = new Vector3(0f, 90f, 0f);
			gameObject.transform.Find("Background").localPosition = new Vector3(0f, 53f, 0f);
			break;
		case HalfType.Normal:
			((Component)ImgCompnt).transform.localPosition = new Vector3(0f, 0f, 0f);
			((TMP_Text)TMProCompnt).transform.localPosition = new Vector3(0f, 35f, 0f);
			break;
		case HalfType.Bottom:
			((Component)ImgCompnt).transform.localPosition = new Vector3(0f, 0f, 0f);
			((TMP_Text)TMProCompnt).transform.localPosition = new Vector3(0f, -5f, 0f);
			gameObject.transform.Find("Background").localPosition = new Vector3(0f, -53f, 0f);
			break;
		}
	}
}
