using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Controls;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Buttons;

public class VRCLable : Root
{
	public readonly VRCButton SButton;

	public readonly TextMeshProUGUI LowerTextUgui;

	public Button ButtonCompnt { get; internal set; }

	public VRCLable(Transform menu, string text, string LowerText, Action onClick = null, bool Bg = true)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		gameObject = (SButton = new VRCButton(menu, text, null, onClick)).gameObject;
		ButtonCompnt = SButton.ButtonCompnt;
		((Behaviour)SButton.ImgCompnt).enabled = false;
		TMProCompnt = SButton.TMProCompnt;
		((TMP_Text)TMProCompnt).richText = true;
		((TMP_Text)TMProCompnt).transform.localPosition = new Vector3(0f, 2f, 0f);
		((TMP_Text)TMProCompnt).fontSize = 38f;
		((TMP_Text)TMProCompnt).enableAutoSizing = true;
		GameObject val = Object.Instantiate<GameObject>(((Component)SButton.TMProCompnt).gameObject, new Vector3(0f, -54.75f, 0f), Quaternion.Euler(0f, 0f, 0f), SButton.transform);
		val.transform.localPosition = new Vector3(0f, -54.75f, 0f);
		val.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		LowerTextUgui = val.GetComponent<TextMeshProUGUI>();
		((TMP_Text)LowerTextUgui).text = LowerText;
		Text = text;
	}

	public VRCLable(ButtonGroupControl grp, string text, string LowerText, Action onClick = null, bool Bg = false)
		: this(grp.GroupContents.transform, text, LowerText, onClick, Bg)
	{
	}
}
