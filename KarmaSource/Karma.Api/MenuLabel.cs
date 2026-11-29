using Il2Cpp;
using Il2CppTMPro;
using Karma.ButtonAPI;
using Karma.ColorApi;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Api;

public class MenuLabel
{
	private readonly TextMeshProUGUI ButtonText;

	public GameObject GameObject;

	public MenuLabel(MenuPage menuPage, string text)
		: this(menuPage.Content, text)
	{
	}

	public MenuLabel(ButtonCategory buttonCategory, string text)
		: this(buttonCategory.ButtonsGroup.transform, text)
	{
	}

	public MenuLabel(Transform parent, string text)
	{
		APIBase.IsReady();
		GameObject = Object.Instantiate<GameObject>(APIBase.ButtonGrpText, parent);
		((Object)GameObject).name = "[Karma] Label";
		ButtonText = GameObject.GetComponentInChildren<TextMeshProUGUI>(true);
		foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component in ((Component)ButtonText).GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
		{
			Object.Destroy((Object)(object)component);
		}
		((TMP_Text)ButtonText).text = text;
		QmTheme.RegisterText((Graphic)(object)ButtonText);
		((TMP_Text)ButtonText).richText = true;
		((TMP_Text)ButtonText).enableAutoSizing = false;
		((TMP_Text)ButtonText).fontSize = 25f;
		((TMP_Text)ButtonText).fontStyle = (FontStyles)0;
		((TMP_Text)ButtonText).alignment = (TextAlignmentOptions)514;
	}

	public void SetText(string text)
	{
		((TMP_Text)ButtonText).text = text;
	}

	public void Stretch()
	{
		Transform parent = GameObject.transform.parent;
		GameObject gameObject = GameObject;
		((TMP_Text)ButtonText).transform.SetParent(parent, false);
		foreach (ContentSizeFitter component in ((Component)ButtonText).GetComponents<ContentSizeFitter>())
		{
			Object.Destroy((Object)(object)component);
		}
		LayoutElement val = ((Component)ButtonText).GetComponent<LayoutElement>() ?? ((Component)ButtonText).gameObject.AddComponent<LayoutElement>();
		val.ignoreLayout = false;
		val.flexibleWidth = 1f;
		float minWidth = (val.preferredWidth = -1f);
		val.minWidth = minWidth;
		((TMP_Text)ButtonText).enableWordWrapping = true;
		((TMP_Text)ButtonText).overflowMode = (TextOverflowModes)0;
		((TMP_Text)ButtonText).alignment = (TextAlignmentOptions)514;
		GameObject = ((Component)ButtonText).gameObject;
		Object.Destroy((Object)(object)gameObject);
	}

	public void SetActive(bool active)
	{
		GameObject.SetActive(active);
	}
}
