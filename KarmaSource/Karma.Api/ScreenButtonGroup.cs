using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

internal class ScreenButtonGroup
{
	public enum Menu
	{
		VRCPlus,
		Worlds,
		Social,
		Avatar,
		Settings,
		Safety,
		UserInfo,
		WorldInfo
	}

	public Text Title;

	public GameObject GameObject;

	public List<ScreenButton> Buttons = new List<ScreenButton>();

	public static ScreenButtonGroup Create(Menu menu, string name)
	{
		GameObject val = GameObject.Find("UserInterface/MenuContent/Screens");
		return menu switch
		{
			Menu.VRCPlus => new ScreenButtonGroup(val.transform.Find("VRC+"), name), 
			Menu.Worlds => new ScreenButtonGroup(val.transform.Find("Worlds"), name), 
			Menu.Social => new ScreenButtonGroup(val.transform.Find("Social"), name), 
			Menu.Avatar => new ScreenButtonGroup(val.transform.Find("Avatar"), name), 
			Menu.Settings => new ScreenButtonGroup(val.transform.Find("Settings"), name), 
			Menu.Safety => new ScreenButtonGroup(val.transform.Find("Settings_Safety"), name), 
			Menu.UserInfo => new ScreenButtonGroup(val.transform.Find("UserInfo"), name), 
			Menu.WorldInfo => new ScreenButtonGroup(val.transform.Find("WorldInfo"), name), 
			_ => null, 
		};
	}

	public ScreenButtonGroup(Transform parent, string name)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(GameObject.Find("UserInterface/MenuContent/Backdrop/Backdrop/Background"), parent);
		val.transform.localScale = new Vector3(0.15f, 0.7f, 1f);
		val.transform.localPosition = new Vector3(-877f, 0.5f, 0f);
		GameObject = new GameObject("Buttons");
		GameObject.transform.parent = val.transform;
		GameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		GameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
		GameObject.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
		((HorizontalOrVerticalLayoutGroup)GameObject.gameObject.AddComponent<VerticalLayoutGroup>()).spacing = 0f;
		((HorizontalOrVerticalLayoutGroup)GameObject.gameObject.GetComponent<VerticalLayoutGroup>()).childControlHeight = false;
		((HorizontalOrVerticalLayoutGroup)GameObject.gameObject.GetComponent<VerticalLayoutGroup>()).childControlWidth = false;
		((HorizontalOrVerticalLayoutGroup)GameObject.gameObject.GetComponent<VerticalLayoutGroup>()).childForceExpandHeight = false;
		((HorizontalOrVerticalLayoutGroup)GameObject.gameObject.GetComponent<VerticalLayoutGroup>()).childForceExpandWidth = false;
		((LayoutGroup)GameObject.gameObject.GetComponent<VerticalLayoutGroup>()).childAlignment = (TextAnchor)4;
		GameObject.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 330f);
		GameObject val2 = Object.Instantiate<GameObject>(GameObject.Find("UserInterface/MenuContent/Screens/Avatar/TitlePanel (1)/TitleText"), val.transform);
		Title = val2.GetComponent<Text>();
		Title.text = name;
		val2.transform.localScale = new Vector3(5f, 0.8f, 1f);
		val2.transform.localPosition = new Vector3(0f, 450f, 0f);
	}

	public ScreenButton AddButton(string text, Action onClick = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ScreenButton screenButton = new ScreenButton(this, text, onClick);
		Buttons.Add(screenButton);
		screenButton.GameObject.transform.localScale = new Vector3(5f, 1.2f, 1f);
		screenButton.GameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(230f, 110f);
		return screenButton;
	}
}
