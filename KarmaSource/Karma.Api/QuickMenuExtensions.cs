using System;
using System.Linq;
using System.Reflection;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppVRC.Core;
using Karma.Compat;
using Karma.Extensions;
using UnityEngine;

namespace Karma.Api;

internal static class QuickMenuExtensions
{
	internal static Type _selectedUserManagerType;

	internal static object _selectedUserManagerObject;

	private static MethodInfo _selectUserMethod;

	public static MethodInfo SelectUserMethod
	{
		get
		{
			if (_selectUserMethod == null)
			{
				_selectedUserManagerObject = GameObject.Find("_Application/UIManager/SelectedUserManager").GetComponents<MonoBehaviour>()[0];
				_selectedUserManagerType = Global.GetTypeFromObfuscatedName(((MemberInfo)_selectedUserManagerObject.K_GetIl2CppType()).Name);
				_selectUserMethod = _selectedUserManagerType.GetMethods().First((MethodInfo method) => method.Name.StartsWith("Method_Public_Void_APIUser_") && !method.Name.Contains("_PDM_") && XrefUtils.CheckUsedBy(method, "Method_Public_Virtual_Final_New_Void_IUser_"));
			}
			return _selectUserMethod;
		}
	}

	public static void ShowAlert(this QuickMenu quickMenu, string message)
	{
		quickMenu.Method_Public_Virtual_Final_New_Void_String_4(message);
	}

	public static void ShowOKDialog(this QuickMenu quickMenu, string title, string body, Action onOk = null)
	{
		quickMenu.Method_Public_Void_String_String_Action_PDM_0(title, body, null);
	}

	public static void ShowConfirmDialog(this QuickMenu quickMenu, string title, string body, Action onYes = null, Action onNo = null)
	{
		quickMenu.Method_Public_Void_String_String_Action_Action_PDM_0(title, body, null, null);
	}

	public static void ShowNotification(this QuickMenu quickMenu, string message)
	{
		quickMenu.Method_Public_Virtual_Final_New_Void_String_3(message);
	}

	public static void InputText(string title, string buttonText, Action<string> onSubmit)
	{
	}

	public static void HidePopup()
	{
		VRCUiManager.Method_Internal_Static_get_VRCUiManager_PDM_0().HideScreen("POPUP");
	}

	public static void OpenProfile(string userId)
	{
		APIUser.FetchUser(userId, DelegateSupport.ConvertDelegate<Action<APIUser>>((Delegate)(Action<APIUser>)((APIUser User) =>
		{
			SelectUserMethod.Invoke(UserSelectionManager.prop_UserSelectionManager_0, new object[1] { User });
		})), (Action<string>)null);
	}
}
