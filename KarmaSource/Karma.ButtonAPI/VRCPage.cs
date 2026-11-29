using System;
using System.Collections.Generic;
using System.Linq;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using Karma.ButtonAPI.Extras;
using Karma.ButtonAPI.QM.Controls;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VRC.UI.Elements;

namespace Karma.ButtonAPI;

public class VRCPage : WorldPage
{
	public static Stack<int> pageStack = new Stack<int>();

	public Action BackButtonPress;

	public TextMeshProUGUI pageTitleText;

	public RectMask2D menuMask;

	internal GameObject extButtonGameObject;

	public bool IsRoot { get; set; }

	public static VRCPage lastOpenedPage { get; private set; }

	public VRCPage(string pageTitle, bool root = false, bool backButton = true, bool expandButton = false, Action expandButtonAction = null, string expandButtonTooltip = "", Sprite expandButtonSprite = null, bool preserveColor = false, string parentMenuName = "QuickMenuDashboard")
	{
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected Obj, but got Unknown
		//IL_022a: Expected Obj, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected Obj, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		if (!APIBase.IsReady())
		{
			throw new Exception();
		}
		if ((Object)(object)APIBase.MenuPage == (Object)null)
		{
			return;
		}
		int num = 0;
		MenuName = $"WorldMenu_{pageTitle}_{Guid.NewGuid()}";
		IsRoot = root;
		try
		{
			Transform val = Object.Instantiate<Transform>(APIBase.MenuPage, ((Component)APIBase.MenuPage).transform.parent);
			((Object)val).name = MenuName;
			((Component)val).transform.SetSiblingIndex(9);
			((Component)val).gameObject.active = false;
			num++;
			UIPage val2 = (Page = ((Component)val).gameObject.AddComponent<UIPage>());
			val2.field_Public_String_0 = MenuName;
			num++;
			Page.field_Private_Boolean_1 = true;
			num++;
			UIPageFactory val4 = ((Il2CppObjectBase)QMUtils.GetMenuStateControllerInstance.field_Private_IUIPageFactory_0).Cast<UIPageFactory>();
			if (val4 != null)
			{
				val4.field_Private_Dictionary_2_String_IUIPage_0.Add(MenuName, ((Il2CppObjectBase)Page).Cast<IUIPage>());
			}
			UIPageFactory val5 = ((Il2CppObjectBase)QMUtils.GetMenuStateControllerInstance.field_Private_IUIPageFactory_0).Cast<UIPageFactory>();
			if (val5 != null)
			{
				val5.field_Private_List_1_IUIPage_0.Add(((Il2CppObjectBase)Page).TryCast<IUIPage>());
			}
			List<UIPage> list = ((IEnumerable<UIPage>)QMUtils.GetMenuStateControllerInstance.field_Public_Il2CppReferenceArray_1_UIPage_0).ToList();
			list.Add(Page);
			QMUtils.GetMenuStateControllerInstance.field_Public_Il2CppReferenceArray_1_UIPage_0 = Il2CppReferenceArray<UIPage>.op_Implicit(list.ToArray());
			num++;
			Transform val6 = (MenuContents = ((Component)val).transform.Find("Scrollrect/Viewport/VerticalLayoutGroup"));
			((Component)val6).GetComponent<HorizontalOrVerticalLayoutGroup>().childControlHeight = true;
			MenuContents.DestroyChildren();
			num++;
			((TMP_Text)(pageTitleText = ((Component)val.Find("Header_Camera/LeftItemContainer/Text_Title")).GetComponent<TextMeshProUGUI>())).fontSize = 54.7f;
			((TMP_Text)pageTitleText).text = pageTitle;
			((TMP_Text)pageTitleText).richText = true;
			num++;
			GameObject val8 = ((Component)((Component)val).transform.GetChild(0).Find("LeftItemContainer/Button_Back")).gameObject;
			val8.SetActive(backButton);
			Button componentInChildren = val8.GetComponentInChildren<Button>();
			ButtonClickedEvent val9 = new ButtonClickedEvent();
			ButtonClickedEvent val10 = val9;
			componentInChildren.onClick = val9;
			((UnityEvent)val10).AddListener(UnityAction.op_Implicit((Action)(() =>
			{
				if (pageStack.Count > 1)
				{
					pageStack.Pop();
					QMUtils.GetMenuStateControllerInstance.Method_Private_Void_Int32_UIContext_Boolean_Boolean_0(pageStack.Peek(), (UIContext)null, true, false);
				}
				else
				{
					QMUtils.GetMenuStateControllerInstance.Method_Private_Void_Int32_UIContext_Boolean_Boolean_0(0, (UIContext)null, true, false);
				}
				BackButtonPress?.Invoke();
			})));
			num++;
			(extButtonGameObject = ((Component)((Component)val).transform.GetChild(0).Find("RightItemContainer/Button_QM_Expand")).gameObject).SetActive(expandButton);
			extButtonGameObject.GetComponentInChildren<Button>().onClick = new ButtonClickedEvent();
			if (expandButtonAction != null)
			{
				((UnityEvent)extButtonGameObject.GetComponentInChildren<Button>().onClick).AddListener(UnityAction.op_Implicit(expandButtonAction));
			}
			for (int num2 = 0; num2 < ((Component)val).transform.GetChild(0).Find("RightItemContainer").childCount; num2++)
			{
				Transform child = ((Component)val).transform.GetChild(0).Find("RightItemContainer").GetChild(num2);
				if (((Object)child).name != "Button_QM_Expand")
				{
					((Component)child).gameObject.SetActive(false);
				}
			}
			if ((Object)(object)expandButtonSprite != (Object)null)
			{
				extButtonGameObject.GetComponentInChildren<Image>().sprite = expandButtonSprite;
				extButtonGameObject.GetComponentInChildren<Image>().overrideSprite = expandButtonSprite;
				if (preserveColor)
				{
					((Graphic)extButtonGameObject.GetComponentInChildren<Image>()).color = Color.white;
					((Behaviour)extButtonGameObject.GetComponentInChildren<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>(true)).enabled = false;
				}
			}
			num++;
			((Behaviour)(menuMask = (RectMask2D)(object)((Component)MenuContents.parent).gameObject.GetOrAddComponent<VRCRectMask2D>())).enabled = true;
			((Behaviour)((Component)val).transform.Find("Scrollrect").GetOrAddComponent<VRCScrollRect>()).enabled = true;
			((Component)val).transform.Find("Scrollrect").GetOrAddComponent<ScrollRect>().verticalScrollbar = ((Component)val).transform.Find("Scrollrect/Scrollbar").GetOrAddComponent<Scrollbar>();
			((Component)val).transform.Find("Scrollrect").GetOrAddComponent<ScrollRect>().verticalScrollbarVisibility = (ScrollbarVisibility)1;
			val.DestroyChildren((Transform where) => ((Object)where).name != "Scrollrect" && ((Object)where).name != "Header_Camera");
			num++;
			((Component)((Component)val).transform.Find("Scrollrect/Viewport")).GetComponent<VRCRectMask2D>().Method_Public_set_Void_Boolean_0(true);
			((Component)((Component)val).transform.Find("Scrollrect")).GetComponent<VRCScrollRect>().field_Public_Boolean_0 = true;
			num++;
			((Behaviour)((Component)Page).GetComponent<Canvas>()).enabled = true;
			((Behaviour)((Component)Page).GetComponent<CanvasGroup>()).enabled = true;
			((Behaviour)((Component)Page).GetComponent<UIPage>()).enabled = true;
			((Behaviour)((Component)Page).GetComponent<GraphicRaycaster>()).enabled = true;
		}
		catch (Exception ex)
		{
			string text = num.ToString();
			string text2 = "\n\n";
			throw new Exception("Exception Caught When Making Page At Region: " + text + text2 + ex);
		}
	}

	public void AddExtButton(UnityAction onClick, string tooltip, Sprite icon)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		GameObject val = Object.Instantiate<GameObject>(extButtonGameObject, extButtonGameObject.transform.parent);
		val.transform.SetSiblingIndex(0);
		val.SetActive(true);
		val.GetComponentInChildren<Button>().onClick = new ButtonClickedEvent();
		((UnityEvent)val.GetComponentInChildren<Button>().onClick).AddListener(onClick);
		val.GetComponentInChildren<Image>().sprite = icon;
		val.GetComponentInChildren<Image>().overrideSprite = icon;
	}

	public void OpenMenu()
	{
		try
		{
			((Component)Page).gameObject.active = true;
			Il2CppReferenceArray<UIPage> field_Public_Il2CppReferenceArray_1_UIPage_ = QMUtils.GetMenuStateControllerInstance.field_Public_Il2CppReferenceArray_1_UIPage_0;
			int num = 0;
			for (int i = 0; i < ((Il2CppArrayBase<UIPage>)(object)field_Public_Il2CppReferenceArray_1_UIPage_).Count; i++)
			{
				if (((Il2CppArrayBase<UIPage>)(object)field_Public_Il2CppReferenceArray_1_UIPage_)[i].field_Public_String_0.Equals(Page.field_Public_String_0))
				{
					num = i;
				}
			}
			pageStack.Push(num);
			QMUtils.GetMenuStateControllerInstance.Method_Private_Void_Int32_UIContext_Boolean_Boolean_0(num, (UIContext)null, true, false);
			OnMenuOpen?.Invoke();
			lastOpenedPage = this;
		}
		catch (Exception)
		{
		}
	}

	public void SetTitle(string text)
	{
		((TMP_Text)pageTitleText).text = text;
	}

	public void CloseMenu()
	{
		Page.Method_Protected_Virtual_New_Void_0();
	}

	public void SetExpandButtonActive(bool active)
	{
		GameObject val = extButtonGameObject;
		if ((Object)(object)val != (Object)null)
		{
			val.SetActive(active);
		}
	}

	public void SetExpandButtonAction(UnityAction action)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		if ((Object)(object)extButtonGameObject != (Object)null && (Object)(object)extButtonGameObject.GetComponentInChildren<Button>() != (Object)null)
		{
			extButtonGameObject.GetComponentInChildren<Button>().onClick = new ButtonClickedEvent();
			((UnityEvent)extButtonGameObject.GetComponentInChildren<Button>().onClick).AddListener(action);
		}
	}

	public void SetExpandButtonTooltip(string tooltip)
	{
	}

	public void SetExpandButtonSprite(Sprite sprite)
	{
		if ((Object)(object)extButtonGameObject != (Object)null && (Object)(object)extButtonGameObject.GetComponentInChildren<Image>() != (Object)null)
		{
			extButtonGameObject.GetComponentInChildren<Image>().sprite = sprite;
			extButtonGameObject.GetComponentInChildren<Image>().overrideSprite = sprite;
		}
	}
}
