using System;
using Il2Cpp;
using Karma.ButtonAPI.Buttons;
using MelonLoader;
using UnityEngine;

namespace Karma.ButtonAPI;

public class APIBase
{
	public class Events
	{
		public static Action<VRCToggle, bool> onVRCToggleValChange = (VRCToggle er, bool str) =>
		{
		};
	}

	public static Sprite DefaultButtonSprite;

	public static Sprite OffSprite;

	public static Sprite OnSprite;

	public static GameObject QuickMenu;

	public static GameObject ColpButtonGrp;

	public static GameObject ButtonGrp;

	public static GameObject ButtonGrpText;

	public static Transform Button;

	public static Transform Tab;

	public static Transform MenuPage;

	public static Transform Slider;

	public static GameObject MMM;

	public static GameObject MMMpageTemplate;

	public static GameObject MMMCarouselPageTemplate;

	public static GameObject MMMCarouselButtonTemplate;

	public static GameObject MMMTabTemplate;

	public static GameObject MMCTgl;

	public static GameObject MMBtnGRP;

	private static bool HasChecked;

	public static Action<Exception, string> ErrorCallBack { get; set; } = (Exception er, string str) =>
	{
		Logs.Error("The ButtonAPI had an Error At " + str, er);
	};

	internal static Transform UserInterface
	{
		get
		{
			VRCUiManager field_Private_Static_VRCUiManager_ = VRCUiManager.field_Private_Static_VRCUiManager_0;
			if (!((Object)(object)field_Private_Static_VRCUiManager_ != (Object)null))
			{
				return null;
			}
			return ((Component)field_Private_Static_VRCUiManager_).transform;
		}
	}

	public static bool IsReady()
	{
		if (HasChecked)
		{
			return true;
		}
		Transform val = UserInterface.Find("Canvas_QuickMenu(Clone)");
		if ((Object)(object)(QuickMenu = (((Object)(object)val != (Object)null) ? ((Component)val).gameObject : null)) == (Object)null)
		{
			throw new NullReferenceException("QuickMenu Is Null!");
		}
		GameObject quickMenu = QuickMenu;
		if ((Object)(object)(Button = (((Object)(object)quickMenu != (Object)null) ? quickMenu.transform.Find("CanvasGroup/Container/Window/QMParent/Body/Menu_Here/ScrollRect/Viewport/VerticalLayoutGroup/Buttons_WorldActions/Button_NewInstance") : null)) == (Object)null)
		{
			throw new NullReferenceException("Button Is Null!");
		}
		GameObject quickMenu2 = QuickMenu;
		if ((Object)(object)(MenuPage = (((Object)(object)quickMenu2 != (Object)null) ? quickMenu2.transform.Find("CanvasGroup/Container/Window/QMParent/Body/Menu_Camera") : null)) == (Object)null)
		{
			throw new NullReferenceException("MenuTab Is Null!");
		}
		GameObject quickMenu3 = QuickMenu;
		if ((Object)(object)(Tab = (((Object)(object)quickMenu3 != (Object)null) ? quickMenu3.transform.Find("CanvasGroup/Container/Window/Page_Buttons_QM/HorizontalLayoutGroup/Page_DevTools") : null)) == (Object)null)
		{
			throw new NullReferenceException("Tab Is Null!");
		}
		GameObject quickMenu4 = QuickMenu;
		GameObject buttonGrp;
		if ((Object)(object)quickMenu4 == (Object)null)
		{
			buttonGrp = null;
		}
		else
		{
			Transform val2 = quickMenu4.transform.Find("CanvasGroup/Container/Window/QMParent/Body/Menu_Camera/Scrollrect/Viewport/VerticalLayoutGroup/Buttons");
			buttonGrp = (((Object)(object)val2 != (Object)null) ? ((Component)val2).gameObject : null);
		}
		if ((Object)(object)(ButtonGrp = buttonGrp) == (Object)null)
		{
			throw new NullReferenceException("ButtonGrp Is Null!");
		}
		GameObject quickMenu5 = QuickMenu;
		GameObject buttonGrpText;
		if ((Object)(object)quickMenu5 == (Object)null)
		{
			buttonGrpText = null;
		}
		else
		{
			Transform val3 = quickMenu5.transform.Find("CanvasGroup/Container/Window/QMParent/Body/Menu_Camera/Scrollrect/Viewport/VerticalLayoutGroup/Header_H3");
			buttonGrpText = (((Object)(object)val3 != (Object)null) ? ((Component)val3).gameObject : null);
		}
		if ((Object)(object)(ButtonGrpText = buttonGrpText) == (Object)null)
		{
			throw new NullReferenceException("ButtonGrpText Is Null!");
		}
		GameObject quickMenu6 = QuickMenu;
		GameObject colpButtonGrp;
		if ((Object)(object)quickMenu6 == (Object)null)
		{
			colpButtonGrp = null;
		}
		else
		{
			Transform val4 = quickMenu6.transform.Find("CanvasGroup/Container/Window/QMParent/Body/Menu_QM_GeneralSettings/Panel_QM_ScrollRect/Viewport/VerticalLayoutGroup/UIElements");
			colpButtonGrp = (((Object)(object)val4 != (Object)null) ? ((Component)val4).gameObject : null);
		}
		if ((Object)(object)(ColpButtonGrp = colpButtonGrp) == (Object)null)
		{
			throw new NullReferenceException("ColpButtonGrp Is Null!");
		}
		GameObject quickMenu7 = QuickMenu;
		if ((Object)(object)(Slider = (((Object)(object)quickMenu7 != (Object)null) ? quickMenu7.transform.Find("CanvasGroup/Container/Window/QMParent/Body/Menu_QM_GeneralSettings/Panel_QM_ScrollRect/Viewport/VerticalLayoutGroup/DisplayAndVisualAdjustments/QM_Settings_Panel/VerticalLayoutGroup/ScreenBrightness") : null)) == (Object)null)
		{
			throw new NullReferenceException("Slider Is Null!");
		}
		GetToglSprites();
		return HasChecked = true;
	}

	private static void GetToglSprites()
	{
		foreach (Sprite item in Resources.FindObjectsOfTypeAll<Sprite>())
		{
			if (!((Object)(object)item == (Object)null))
			{
				if ((Object)(object)OffSprite == (Object)null && ((Object)item).name == "Decline")
				{
					OffSprite = item;
				}
				else if ((Object)(object)OnSprite == (Object)null && ((Object)item).name == "Checkmark")
				{
					OnSprite = item;
				}
				if ((Object)(object)OffSprite != (Object)null && (Object)(object)OnSprite != (Object)null)
				{
					break;
				}
			}
		}
		if ((Object)(object)OffSprite == (Object)null || (Object)(object)OnSprite == (Object)null)
		{
			MelonLogger.Warning($"[Karma] toggle sprites not found (Decline={(Object)(object)OffSprite != (Object)null}, Checkmark={(Object)(object)OnSprite != (Object)null})");
		}
	}

	internal static void SafelyInvolk(Action action, string name)
	{
		MelonLogger.Msg("[Karma] button: " + name);
		try
		{
			action();
		}
		catch (Exception arg)
		{
			ErrorCallBack(arg, name);
		}
	}

	internal static void SafelyInvolk(bool state, Action<bool> action, string name)
	{
		MelonLogger.Msg("[Karma] toggle: " + name + " = " + state);
		try
		{
			action(state);
		}
		catch (Exception arg)
		{
			ErrorCallBack(arg, name);
		}
	}
}
