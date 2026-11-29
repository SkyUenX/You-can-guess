using System.Linq;
using System.Reflection;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using UnityEngine;

namespace Karma.Api;

public static class UiVRCListExtensions
{
	private static MethodInfo renderElementMethod;

	internal static void SetAvatars(this UiVRCList list, List<ApiAvatar> avatars)
	{
		if (!((Component)list).gameObject.activeInHierarchy || !((Behaviour)list).isActiveAndEnabled || list.isOffScreen || !((Behaviour)list).enabled)
		{
			return;
		}
		if (renderElementMethod == null)
		{
			renderElementMethod = typeof(UiVRCList).GetMethods().FirstOrDefault((MethodInfo a) => a.Name.Contains("Method_Protected_Void_List_1_T_Int32_Boolean")).MakeGenericMethod(typeof(ApiAvatar));
		}
		renderElementMethod.Invoke(list, new object[4] { avatars, 0, true, null });
	}

	internal static void SetAvatarIds(this UiVRCList list, List<string> avatarIds)
	{
		if (!((Component)list).gameObject.activeInHierarchy || !((Behaviour)list).isActiveAndEnabled || list.isOffScreen || !((Behaviour)list).enabled)
		{
			return;
		}
		if (renderElementMethod == null)
		{
			renderElementMethod = typeof(UiVRCList).GetMethods().FirstOrDefault((MethodInfo a) => a.Name.Contains("Method_Protected_Void_List_1_T_Int32_Boolean")).MakeGenericMethod(typeof(ApiAvatar));
		}
		renderElementMethod.Invoke(list, new object[4] { avatarIds, 0, true, null });
	}
}
