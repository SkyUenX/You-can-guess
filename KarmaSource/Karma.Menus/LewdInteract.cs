using Il2Cpp;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.Console;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class LewdInteract
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Lewd Interact");
		Page.AddCategory("Main").AddSingleButton("Lewdify", () =>
		{
			LewdFilter.Apply(QuickMenuUtils.GetSelectedVRCPlayer());
		}, "Will remove clothes of the avatar.");
		Page.AddCategory("Lovense").AddSingleButton("Give\nVoice Control", () =>
		{
			VRCPlayer selectedVRCPlayer = QuickMenuUtils.GetSelectedVRCPlayer();
			if (!((Object)(object)selectedVRCPlayer == (Object)null))
			{
				Lovense.VoiceTarget = selectedVRCPlayer;
				VRCPlayerApi val = selectedVRCPlayer.Method_Public_get_VRCPlayerApi_0();
				VRConsole.Log("Lovense voice control: " + ((val != null) ? val.displayName : null));
			}
		}, "Their voice drives your Lovense toy (Voice Control on the Lewd page).");
	}
}
