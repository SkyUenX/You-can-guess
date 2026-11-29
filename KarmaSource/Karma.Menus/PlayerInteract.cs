using System.Collections;
using Il2Cpp;
using Karma.Api;
using Karma.Exploits;
using Karma.Extensions;
using Karma.Modules;
using Karma.Patches;
using MelonLoader;
using UnityEngine;

namespace Karma.Menus;

internal class PlayerInteract
{
	public static MenuPage Page;

	public static ToggleButton LocalBlock;

	public static ToggleButton LocalMute;

	public static bool Attached;

	public static void Initialize()
	{
		Page = new MenuPage("Player Interact");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("Fish Loop", () =>
		{
			FishLoop.SetSelected(on: true);
		}, () =>
		{
			FishLoop.SetSelected(on: false);
		}, "Loops OnMinigameFishCaught at this player's fishing rod (rate: Room Exploits > Fish Rate).");
		LocalMute = buttonCategory.AddToggleButton("Local Mute", () =>
		{
			OnEventPatch.LocalMutes.Add(QuickMenuUtils.GetSelectedVRCPlayer().GetActorId());
		}, () =>
		{
			if (OnEventPatch.LocalMutes.Contains(QuickMenuUtils.GetSelectedVRCPlayer().GetActorId()))
			{
				OnEventPatch.LocalMutes.Remove(QuickMenuUtils.GetSelectedVRCPlayer().GetActorId());
			}
		}, "");
		LocalBlock = buttonCategory.AddToggleButton("Local Block", () =>
		{
			AntiCrash.LocalBlocks.Add(QuickMenuUtils.GetSelectedVRCPlayer().GetActorId());
			((Component)QuickMenuUtils.GetSelectedVRCPlayer()).gameObject.SetActive(false);
		}, () =>
		{
			if (AntiCrash.LocalBlocks.Contains(QuickMenuUtils.GetSelectedVRCPlayer().GetActorId()))
			{
				AntiCrash.LocalBlocks.Remove(QuickMenuUtils.GetSelectedVRCPlayer().GetActorId());
			}
			((Component)QuickMenuUtils.GetSelectedVRCPlayer()).gameObject.SetActive(true);
		}, "");
		buttonCategory.AddSingleButton("Attach to\nhead", () =>
		{
			Attached = false;
			VRCPlayer Target = QuickMenuUtils.GetSelectedVRCPlayer();
			Movements.NoClip.SetToggleState(state: true, invoke: true);
			MelonCoroutines.Start(Loop());
			IEnumerator Loop()
			{
				Attached = true;
				while (Attached)
				{
					if (Input.GetAxis("Horizontal") != 0f || Input.GetAxis("Vertical") != 0f)
					{
						Attached = false;
					}
					((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = Target.Method_Public_get_VRCPlayerApi_0().GetBonePosition((HumanBodyBones)10);
					yield return (object)new WaitForEndOfFrame();
				}
				Movements.NoClip.SetToggleState(state: false, invoke: true);
				Movements.Fly.SetToggleState(state: false, invoke: true);
			}
		}, "");
		buttonCategory.AddSingleButton("Attach to\nhand", () =>
		{
			Attached = false;
			VRCPlayer Target = QuickMenuUtils.GetSelectedVRCPlayer();
			Movements.NoClip.SetToggleState(state: true, invoke: true);
			MelonCoroutines.Start(Loop());
			IEnumerator Loop()
			{
				Attached = true;
				if (!Attached)
				{
					Movements.NoClip.SetToggleState(state: false, invoke: true);
					Movements.Fly.SetToggleState(state: false, invoke: true);
					yield break;
				}
				if (Input.GetAxis("Horizontal") != 0f || Input.GetAxis("Vertical") != 0f)
				{
					Attached = false;
				}
				while (true)
				{
					((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = Target.Method_Public_get_VRCPlayerApi_0().GetBonePosition((HumanBodyBones)18);
					yield return (object)new WaitForEndOfFrame();
				}
			}
		}, "");
		buttonCategory.AddSingleButton("Attach to\nfoot", () =>
		{
			Attached = false;
			VRCPlayer Target = QuickMenuUtils.GetSelectedVRCPlayer();
			Movements.NoClip.SetToggleState(state: true, invoke: true);
			MelonCoroutines.Start(Loop());
			IEnumerator Loop()
			{
				Attached = true;
				while (Attached)
				{
					if (Input.GetAxis("Horizontal") != 0f && Input.GetAxis("Vertical") != 0f)
					{
						Attached = false;
					}
					((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = Target.Method_Public_get_VRCPlayerApi_0().GetBonePosition((HumanBodyBones)6);
					yield return (object)new WaitForEndOfFrame();
				}
				Movements.NoClip.SetToggleState(state: false, invoke: true);
				Movements.Fly.SetToggleState(state: false, invoke: true);
			}
		}, "");
	}

	public static void Refresh()
	{
		if (LocalBlock != null && LocalBlock.GameObject.activeInHierarchy)
		{
			VRCPlayer cachedVRCPlayer = QuickMenuUtils.GetCachedVRCPlayer();
			if (OnEventPatch.LocalMutes.Contains(cachedVRCPlayer.GetActorId()))
			{
				LocalMute.SetToggleState(state: true, invoke: false);
			}
			else
			{
				LocalMute.SetToggleState(state: false, invoke: false);
			}
			if (!AntiCrash.LocalBlocks.Contains(cachedVRCPlayer.GetActorId()))
			{
				LocalBlock.SetToggleState(state: false, invoke: false);
			}
			else
			{
				LocalBlock.SetToggleState(state: true, invoke: false);
			}
		}
	}
}
