using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Controls;
using Karma.ButtonAPI.Extras;
using Karma.ButtonAPI.QM.Controls;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Groups;

public class ButtonGroup : ButtonGroupControl
{
	private readonly GridLayoutGroup Layout;

	public ButtonGroup(Transform parent, string text, bool NoText = false, TextAnchor ButtonAlignment = (TextAnchor)1)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		WasNoText = NoText;
		if (!NoText)
		{
			headerGameObject = Object.Instantiate<GameObject>(APIBase.ButtonGrpText, parent);
			TMProCompnt = headerGameObject.GetComponentInChildren<TextMeshProUGUI>(true);
			((TMP_Text)headerGameObject.GetComponentInChildren<TextMeshProUGUI>()).text = text;
			((TMP_Text)TMProCompnt).text = text;
			((TMP_Text)TMProCompnt).richText = true;
			Text = text;
		}
		gameObject = Object.Instantiate<GameObject>(APIBase.ButtonGrp, parent);
		((Object)gameObject).name = text;
		gameObject.transform.DestroyChildren();
		GroupContents = gameObject;
		transform = gameObject.transform;
		Layout = gameObject.GetComponent<GridLayoutGroup>();
		((LayoutGroup)Layout).childAlignment = ButtonAlignment;
		parentMenuMask = ((Component)parent.parent).GetComponent<RectMask2D>();
	}

	public void ChangeChildAlignment(TextAnchor ButtonAlignment = (TextAnchor)1)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((LayoutGroup)Layout).childAlignment = ButtonAlignment;
	}

	public ButtonGroup(WorldPage page, string text, bool NoText = false, TextAnchor ButtonAlignment = (TextAnchor)1)
		: this(page.MenuContents, text, NoText, ButtonAlignment)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}
}
