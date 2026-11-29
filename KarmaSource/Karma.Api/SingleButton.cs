using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Buttons;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class SingleButton
{
	public TextMeshProUGUI ButtonText;

	private readonly Image Image;

	private readonly Button Button;

	private readonly VRCButton Inner;

	public readonly GameObject GameObject;

	public bool HasIcon;

	public SingleButton(MenuPage menuPage, string text, Action onClick, string tooltip, bool showJumpBadge = false, Sprite icon = null, bool half = false)
		: this(menuPage.Content, text, onClick, tooltip, showJumpBadge, icon, half)
	{
	}

	public SingleButton(ButtonCategory buttonCategory, string text, Action onClick, string tooltip, bool showJumpBadge = false, Sprite icon = null, bool half = false)
		: this(buttonCategory.GameObject.transform, text, onClick, tooltip, showJumpBadge, icon, half)
	{
	}

	public SingleButton(Transform parent, string text, Action onClick, string tooltip, bool showJumpBadge = false, Sprite icon = null, bool half = false)
	{
		Inner = new VRCButton(parent, text, tooltip ?? "", onClick ?? ((Action)(() =>
		{
		})), half, showJumpBadge, icon);
		GameObject = Inner.gameObject;
		((Object)GameObject).name = "[Karma] Button_" + text;
		ButtonText = Inner.TMProCompnt;
		Button = Inner.ButtonCompnt;
		Image = Inner.ImgCompnt;
		HasIcon = (Object)(object)icon != (Object)null;
	}

	public void SetAction(Action onClick)
	{
		Inner.SetAction(onClick ?? ((Action)(() =>
		{
		})));
	}

	public void SetText(string text)
	{
		Inner.Text = text;
	}

	public void SetTooltip(string tooltip)
	{
		Inner.SetToolTip(tooltip);
	}

	public void SetIcon(Sprite sprite, bool resetColor = false)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Image == (Object)null)
		{
			return;
		}
		if (!((Object)(object)sprite == (Object)null))
		{
			Image.sprite = sprite;
			Image.overrideSprite = sprite;
			((Component)Image).gameObject.SetActive(true);
			if (resetColor)
			{
				((Graphic)Image).color = Color.white;
			}
			HasIcon = true;
		}
		else
		{
			((Component)Image).gameObject.SetActive(false);
		}
	}

	public void SetIconColor(Color color)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Image != (Object)null)
		{
			((Graphic)Image).color = color;
		}
	}

	public void SetInteractable(bool interactable)
	{
		((Selectable)Button).interactable = interactable;
	}

	public void SetActive(bool active)
	{
		GameObject.SetActive(active);
	}
}
