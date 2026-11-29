using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using VRC.UI.Controls;
using VRC.UI.Elements;

namespace Karma.ButtonAPI.Extras;

public static class QMUtils
{
	private static QuickMenu _Qm;

	private static Component _MM;

	internal static MenuStateController QuickMenuController;

	internal static MenuStateController MainMenuController;

	internal static MenuStateController WLcontroller;

	internal static MenuStateController WRcontroller;

	public static QuickMenu GetQuickMenuInstance
	{
		get
		{
			QuickMenu result;
			if ((Object)(object)(result = _Qm) == (Object)null)
			{
				result = (_Qm = ((IEnumerable<QuickMenu>)Resources.FindObjectsOfTypeAll<QuickMenu>()).FirstOrDefault());
			}
			return result;
		}
	}

	public static Component GetMainMenuInstance
	{
		get
		{
			Component result;
			if ((Object)(object)(result = _MM) == (Object)null)
			{
				result = (_MM = ((IEnumerable<Component>)Resources.FindObjectsOfTypeAll<Component>()).FirstOrDefault((Component x) => ((Object)x).name == "Canvas_MainMenu(Clone)"));
			}
			return result;
		}
	}

	public static MenuStateController GetMenuStateControllerInstance
	{
		get
		{
			MenuStateController result;
			if ((Object)(object)(result = QuickMenuController) == (Object)null)
			{
				result = (QuickMenuController = ((Component)GetQuickMenuInstance).GetComponent<MenuStateController>());
			}
			return result;
		}
	}

	public static MenuStateController GetMainMenuStateControllerInstance
	{
		get
		{
			MenuStateController result;
			if ((Object)(object)(result = MainMenuController) == (Object)null)
			{
				result = (MainMenuController = GetMainMenuInstance.GetComponent<MenuStateController>());
			}
			return result;
		}
	}

	public static MenuStateController GetWngLMenuStateControllerInstance
	{
		get
		{
			MenuStateController result;
			if ((Object)(object)(result = WLcontroller) == (Object)null)
			{
				result = (WLcontroller = ((Component)((Component)GetQuickMenuInstance).transform.Find("CanvasGroup/Container/Window/Wing_Left")).GetComponent<MenuStateController>());
			}
			return result;
		}
	}

	public static MenuStateController GetWngRMenuStateControllerInstance
	{
		get
		{
			MenuStateController result;
			if ((Object)(object)(result = WRcontroller) == (Object)null)
			{
				result = (WRcontroller = ((Component)((Component)GetQuickMenuInstance).transform.Find("CanvasGroup/Container/Window/Wing_Right")).GetComponent<MenuStateController>());
			}
			return result;
		}
	}

	public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		return gameObject.transform.GetOrAddComponent<T>();
	}

	public static T GetOrAddComponent<T>(this Transform transform) where T : Component
	{
		T component = ((Component)transform).GetComponent<T>();
		if ((Object)(object)component == (Object)null)
		{
			return ((Component)transform).gameObject.AddComponent<T>();
		}
		return component;
	}

	public static void DestroyChildren(this Transform transform, Func<Transform, bool> exclude = null)
	{
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			if (exclude == null || exclude(transform.GetChild(num)))
			{
				Object.DestroyImmediate((Object)(object)((Component)transform.GetChild(num)).gameObject);
			}
		}
	}

	public static void DestroyChildren(this GameObject gameObj, Func<Transform, bool> exclude = null)
	{
		gameObj.transform.DestroyChildren(exclude);
	}

	public static List<GameObject> GetChildren(this Transform transform)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < transform.childCount; i++)
		{
			GameObject gameObject = ((Component)transform.GetChild(i)).gameObject;
			list.Add(gameObject);
		}
		return list;
	}

	internal static bool IsObfuscated(this string str)
	{
		foreach (char c in str)
		{
			if (!char.IsDigit(c) && (c < 'a' || c > 'z') && (c < 'A' || c > 'Z') && c != '_' && c != '`' && c != '.' && c != '<' && c != '>')
			{
				return true;
			}
		}
		return false;
	}

	public static void ResetTransform(Transform transform)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		transform.localScale = new Vector3(1f, 1f, 1f);
		transform.localPosition = Vector3.zero;
	}

	public static void RemoveUnknownComps(GameObject gameObject, Action<string> callBackOnDestroy = null)
	{
		Component[] array = Il2CppArrayBase<Component>.op_Implicit(gameObject.GetComponents<Component>());
		for (int i = 0; i < array.Length; i++)
		{
			string name = ((object)array[i]).GetType().Name;
			if (name.IsObfuscated() && ((object)array[i]).GetType().BaseType.Name != "Il2CppTMPro.TextMeshProUGUI")
			{
				Object.Destroy((Object)(object)array[i]);
				callBackOnDestroy?.Invoke(name);
			}
		}
	}
}
