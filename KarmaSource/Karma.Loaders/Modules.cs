using System;
using System.Collections;
using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using Karma.Modules;
using MelonLoader;
using UnityEngine;

namespace Karma.Loaders;

internal class Modules
{
	public static IEnumerator Initialize()
	{
		while ((Object)(object)VRCUiManager.Method_Internal_Static_get_VRCUiManager_PDM_0() == (Object)null)
		{
			yield return null;
		}
		Step("assets", Assets.Load);
		Step("loading music", LoadingMusics.Initialize);
		Step("screen edits", KarmaUI.ColorsAndScreenEdits);
		Step("third person", ThirdPerson.Initialize);
		Step("karmaplate", (Action)ClassInjector.RegisterTypeInIl2Cpp<Types.Karmaplate>);
		Step("avatar favorites", AvatarFavorites.Initialize);
		Step("vrchat api", VRChatApi.Initialize);
		yield return null;
	}

	private static void Step(string name, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] module '" + name + "' failed: " + ex.Message);
		}
	}
}
