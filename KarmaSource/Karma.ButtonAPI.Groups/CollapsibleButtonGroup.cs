using System;
using Il2CppTMPro;
using Karma.ButtonAPI.Controls;
using Karma.ButtonAPI.Extras;
using Karma.ButtonAPI.QM.Controls;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Groups;

public class CollapsibleButtonGroup : ButtonGroupControl
{
	public bool IsOpen { get; internal set; }

	public GameObject headerObj { get; internal set; }

	public ButtonGroup buttonGroup { get; internal set; }

	public Action<bool> OnClose { get; set; }

	public CollapsibleButtonGroup(Transform parent, string text, bool openByDefault = true)
	{
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		headerObj = Object.Instantiate<GameObject>(APIBase.ColpButtonGrp, parent);
		((Object)headerObj).name = text + "_CollapsibleButtonGroup";
		headerObj.transform.Find("QM_Settings_Panel/VerticalLayoutGroup").DestroyChildren();
		TMProCompnt = ((Component)headerObj.transform.Find("QM_Foldout/Label")).GetComponent<TextMeshProUGUI>();
		((TMP_Text)TMProCompnt).richText = true;
		((TMP_Text)TMProCompnt).text = text;
		gameObject = (this.buttonGroup = new ButtonGroup(parent, string.Empty, NoText: true, (TextAnchor)1)).gameObject;
		GroupContents = this.buttonGroup.GroupContents;
		OnClose = (bool val) =>
		{
			this.buttonGroup.gameObject.SetActive(val);
			IsOpen = val;
		};
		Toggle component = ((Component)headerObj.transform.Find("QM_Foldout/Background_Button")).GetComponent<Toggle>();
		component.isOn = openByDefault;
		((UnityEvent<bool>)(object)component.onValueChanged).AddListener(UnityAction<bool>.op_Implicit((Action<bool>)((bool val) =>
		{
			OnClose?.Invoke(val);
		})));
	}

	public CollapsibleButtonGroup(WorldPage page, string text, bool openByDefault = false)
		: this(page.MenuContents, text, openByDefault)
	{
	}
}
