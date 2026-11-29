using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Il2CppVRC.SDKBase;
using Karma.Compat;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Api;

internal static class QuickMenuUtils
{
	public static object _selectedUserManagerObject;

	private static QuickMenu _qmCache;

	public static Player lastSelectedPlayer;

	public static MenuStateController MenuStateCtrl => GetQuickMenu().field_Protected_MenuStateController_0;

	internal static QuickMenu GetQuickMenu()
	{
		if ((Object)(object)_qmCache != (Object)null)
		{
			return _qmCache;
		}
		_qmCache = ((IEnumerable<QuickMenu>)Resources.FindObjectsOfTypeAll<QuickMenu>()).FirstOrDefault();
		return _qmCache;
	}

	public static QuickMenu FindQuickMenu()
	{
		return Object.FindObjectOfType<QuickMenu>();
	}

	public static Wing[] GetWings()
	{
		return Il2CppArrayBase<Wing>.op_Implicit(Object.FindObjectsOfType<Wing>());
	}

	public static Wing LeftWing()
	{
		return GetWings().FirstOrDefault((Wing w) => w.field_Public_WingPanel_0 == 0);
	}

	public static Wing RightWing()
	{
		return GetWings().FirstOrDefault((Wing w) => w.field_Public_WingPanel_0 == 1);
	}

	public static Transform GetCameraMenu()
	{
		return GetQuickMenu().field_Public_Transform_0.Find("Window/QMParent/Menu_Camera");
	}

	public static Player GetSelectedPlayer()
	{
		try
		{
			Player val = FromOpenMenu();
			if ((Object)(object)val != (Object)null)
			{
				lastSelectedPlayer = val;
				return val;
			}
		}
		catch
		{
		}
		if (!Alive(lastSelectedPlayer))
		{
			return null;
		}
		return lastSelectedPlayer;
	}

	public static VRCPlayer GetSelectedVRCPlayer()
	{
		Player selectedPlayer = GetSelectedPlayer();
		if (!((Object)(object)selectedPlayer != (Object)null))
		{
			return null;
		}
		return selectedPlayer.Method_Public_get_VRCPlayer_0();
	}

	public static VRCPlayer GetCachedVRCPlayer()
	{
		if (!Alive(lastSelectedPlayer))
		{
			return null;
		}
		return lastSelectedPlayer.Method_Public_get_VRCPlayer_0();
	}

	public static Player CaptureSelected()
	{
		Player val = null;
		try
		{
			val = FromOpenMenu();
		}
		catch
		{
		}
		if ((Object)(object)val != (Object)null)
		{
			lastSelectedPlayer = val;
			string text = null;
			try
			{
				VRCPlayerApi val2 = val.Method_Public_get_VRCPlayerApi_0();
				text = ((val2 != null) ? val2.displayName : null);
			}
			catch
			{
			}
			MelonLogger.Msg("[Karma] Target: " + (text ?? "player"));
		}
		else
		{
			MelonLogger.Warning("[Karma] Target: couldn't read the selected player (open their page in the Quick Menu first)");
		}
		return val;
	}

	private static bool Alive(Player p)
	{
		try
		{
			return (Object)(object)p != (Object)null && (Object)(object)((Component)p).gameObject != (Object)null && p.Method_Public_get_VRCPlayerApi_0() != null;
		}
		catch
		{
			return false;
		}
	}

	private static Player FromOpenMenu()
	{
		Il2CppArrayBase<SelectedUserMenuQM> val = Resources.FindObjectsOfTypeAll<SelectedUserMenuQM>();
		if (val != null)
		{
			foreach (SelectedUserMenuQM item in val)
			{
				if (!((Object)(object)item == (Object)null))
				{
					string userIdFromMenu = GetUserIdFromMenu(item);
					Player val2 = (string.IsNullOrEmpty(userIdFromMenu) ? null : userIdFromMenu.GetPlayerByUserId());
					if ((Object)(object)val2 == (Object)null)
					{
						val2 = FromMenuText(((Component)item).transform);
					}
					if ((Object)(object)val2 != (Object)null)
					{
						return val2;
					}
				}
			}
		}
		GameObject val3 = null;
		try
		{
			QuickMenu quickMenu = GetQuickMenu();
			val3 = ((quickMenu != null) ? ((Component)quickMenu).gameObject : null);
		}
		catch
		{
		}
		if ((Object)(object)val3 == (Object)null)
		{
			val3 = GameObject.Find("Canvas_QuickMenu(Clone)") ?? GameObject.Find("UserInterface/Canvas_QuickMenu(Clone)");
		}
		if ((Object)(object)val3 == (Object)null)
		{
			return null;
		}
		foreach (Transform componentsInChild in val3.GetComponentsInChildren<Transform>(true))
		{
			if (!((Object)(object)componentsInChild == (Object)null) && ((Object)componentsInChild).name.StartsWith("Menu_SelectedUser_", StringComparison.Ordinal))
			{
				SelectedUserMenuQM component = ((Component)componentsInChild).GetComponent<SelectedUserMenuQM>();
				string text = (((Object)(object)component != (Object)null) ? GetUserIdFromMenu(component) : null);
				Player val4 = (string.IsNullOrEmpty(text) ? null : text.GetPlayerByUserId());
				if ((Object)(object)val4 == (Object)null)
				{
					val4 = FromMenuText(componentsInChild);
				}
				if ((Object)(object)val4 != (Object)null)
				{
					return val4;
				}
			}
		}
		return null;
	}

	private static Player FromMenuText(Transform menu)
	{
		try
		{
			foreach (TextMeshProUGUI componentsInChild in ((Component)menu).GetComponentsInChildren<TextMeshProUGUI>(true))
			{
				if ((Object)(object)componentsInChild == (Object)null)
				{
					continue;
				}
				string text = StripTags(((TMP_Text)componentsInChild).text);
				if (!string.IsNullOrEmpty(text) && text.Length >= 2)
				{
					Player val = ReturnPlayerByName(text);
					if ((Object)(object)val != (Object)null)
					{
						return val;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string StripTags(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		return Regex.Replace(s, "<[^>]*>", "").Trim();
	}

	private static Player ReturnPlayerByName(string name)
	{
		if (string.IsNullOrEmpty(name) || PlayerManager.Method_Private_Static_get_PlayerManager_0() == null || PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0 == null)
		{
			return null;
		}
		foreach (Player item in PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.ToArray())
		{
			if ((Object)(object)item == (Object)null)
			{
				continue;
			}
			try
			{
				if (item.Method_Public_get_VRCPlayerApi_0() != null && string.Equals(item.Method_Public_get_VRCPlayerApi_0().displayName, name, StringComparison.OrdinalIgnoreCase))
				{
					return item;
				}
			}
			catch
			{
			}
			try
			{
				APIUser val = item.K_field_Private_APIUser_0();
				if (val != null && string.Equals(val.displayName, name, StringComparison.OrdinalIgnoreCase))
				{
					return item;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static string GetUserIdFromMenu(SelectedUserMenuQM menu)
	{
		try
		{
			string userIdDirect_ = GetUserIdDirect_1921(menu);
			if (!string.IsNullOrEmpty(userIdDirect_))
			{
				return userIdDirect_;
			}
		}
		catch
		{
		}
		try
		{
			string userIdDirect_Infinium = GetUserIdDirect_Infinium(menu);
			if (!string.IsNullOrEmpty(userIdDirect_Infinium))
			{
				return userIdDirect_Infinium;
			}
		}
		catch
		{
		}
		try
		{
			PropertyInfo[] properties = ((object)menu).GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.GetIndexParameters().Length == 0 && (propertyInfo.Name.Contains("IUser") || propertyInfo.Name.Contains("Interface") || propertyInfo.Name.Contains("APIUser") || propertyInfo.PropertyType == typeof(string)))
				{
					object value;
					try
					{
						value = propertyInfo.GetValue(menu, null);
					}
					catch
					{
						continue;
					}
					string text = ExtractUserId(value);
					if (text != null)
					{
						return text;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string GetUserIdDirect_1921(SelectedUserMenuQM menu)
	{
		IUser field_Private_IUser_ = menu.field_Private_IUser_0;
		if (field_Private_IUser_ == null)
		{
			return null;
		}
		return field_Private_IUser_.Method_Public_Abstract_Virtual_New_get_String_0();
	}

	private static string GetUserIdDirect_Infinium(SelectedUserMenuQM menu)
	{
		PropertyInfo[] properties = ((object)menu).GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!propertyInfo.Name.StartsWith("field_Private_Interface", StringComparison.Ordinal))
			{
				continue;
			}
			object value = propertyInfo.GetValue(menu, null);
			if (value == null)
			{
				continue;
			}
			MethodInfo[] methods = value.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!(methodInfo.ReturnType != typeof(string)) && methodInfo.GetParameters().Length == 0 && (methodInfo.Name.StartsWith("prop_String", StringComparison.Ordinal) || methodInfo.Name.Contains("get_String")) && methodInfo.Invoke(value, null) is string text && text.StartsWith("usr_", StringComparison.Ordinal))
				{
					return text;
				}
			}
		}
		return null;
	}

	private static string ExtractUserId(object val)
	{
		if (val == null)
		{
			return null;
		}
		if (val is string text)
		{
			if (!text.StartsWith("usr_", StringComparison.Ordinal))
			{
				return null;
			}
			return text;
		}
		APIUser val2 = (APIUser)((val is APIUser) ? val : null);
		if (val2 != null)
		{
			if (!string.IsNullOrEmpty(((ApiModel)val2).id))
			{
				return ((ApiModel)val2).id;
			}
			return null;
		}
		MethodInfo[] methods = val.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.ReturnType != typeof(string) || methodInfo.GetParameters().Length != 0 || (!methodInfo.Name.Contains("get_String") && !(methodInfo.Name == "get_id") && !methodInfo.Name.StartsWith("prop_String", StringComparison.Ordinal)))
			{
				continue;
			}
			try
			{
				if (methodInfo.Invoke(val, null) is string text2 && text2.StartsWith("usr_", StringComparison.Ordinal))
				{
					return text2;
				}
			}
			catch
			{
			}
		}
		return null;
	}
}
