using System.Collections;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.Exploits;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal class Murder4Interact
{
	public static MenuPage Page;

	public static bool TeleportLoop;

	public static bool BlindLoop;

	public static bool KillLoop;

	public static void Refresh()
	{
		if (Page == null)
		{
			return;
		}
		foreach (ToggleButton toggle in Page.Toggles)
		{
			toggle.SetToggleState(state: false, invoke: true);
		}
	}

	public static void Initialize()
	{
		Page = new MenuPage("Murder 4 Target");
		ButtonCategory buttonCategory = Page.AddCategory("Roles");
		buttonCategory.AddSingleButton("Set Bystander", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.AssignB();
		}, "Set target's role to bystander (pointer write).");
		buttonCategory.AddSingleButton("Set Detective", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.AssignD();
		}, "Set target's role to detective (pointer write).");
		buttonCategory.AddSingleButton("Set Murderer", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.AssignM();
		}, "Set target's role to murderer (pointer write).");
		ButtonCategory buttonCategory2 = Page.AddCategory("Target");
		buttonCategory2.AddSingleButton("Revive", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.ReviveTarget();
		}, "Brings them back to life.");
		buttonCategory2.AddToggleButton("Kill Loop", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.SetTargetKillLoop(on: true);
		}, () =>
		{
			Murder4Extras.SetTargetKillLoop(on: false);
		}, "Kills them every half second.");
		buttonCategory2.AddToggleButton("Explode\nLoop", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.SetTargetExplodeLoop(on: true);
		}, () =>
		{
			Murder4Extras.SetTargetExplodeLoop(on: false);
		}, "Blows them up every 2 seconds.");
		buttonCategory2.AddToggleButton("Homing\nGrenade", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.SetHomingGrenade(on: true);
		}, () =>
		{
			Murder4Extras.SetHomingGrenade(on: false);
		}, "A frag follows them around; press Detonate.");
		buttonCategory2.AddSingleButton("Detonate", Murder4Extras.Detonate, "Blows up the homing grenade.");
		buttonCategory2.AddToggleButton("Homing\nTrap", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.SetHomingTrap(on: true);
		}, () =>
		{
			Murder4Extras.SetHomingTrap(on: false);
		}, "A bear trap follows under their feet.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Give to Target");
		buttonCategory3.AddSingleButton("Frag", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.GiveRewardToTarget("GamePickup Frag");
		}, "Spawns a frag at them.");
		buttonCategory3.AddSingleButton("Shotgun", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.GiveRewardToTarget("GamePickup Shotgun");
		}, "Spawns the shotgun at them.");
		buttonCategory3.AddSingleButton("Smoke", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.GiveRewardToTarget("GamePickup Smoke");
		}, "Spawns a smoke at them.");
		buttonCategory3.AddSingleButton("Luger", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.GiveRewardToTarget("GamePickup Luger");
		}, "Spawns the luger at them.");
		buttonCategory3.AddSingleButton("Knife", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Extras.GiveKnifeToTarget();
		}, "Puts a knife at them.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Actions");
		buttonCategory4.AddSingleButton("Kill\n(Pointer)", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.TargetKill();
		}, "Kill target via unsafe isAlive pointer write.");
		buttonCategory4.AddSingleButton("Blow Up\nTarget", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.ExplodeTarget();
		}, "Teleport a frag grenade to target and detonate.");
		buttonCategory4.AddSingleButton("Finish\nClues", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.FinishClues();
		}, "Send SyncCluesFinished to all nodes as target.");
		buttonCategory4.AddSingleButton("Kill\n(Udon)", () =>
		{
			GameObject val = GameObject.Find("Player Nodes");
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			foreach (Transform componentsInChild in val.GetComponentsInChildren<Transform>())
			{
				if (((Object)componentsInChild).name != ((Object)val).name)
				{
					((Component)componentsInChild).gameObject.SendUdonEvent("SyncKill", QuickMenuUtils.GetSelectedPlayer());
				}
			}
		}, "Kill target with udon events (legacy).");
		buttonCategory4.AddSingleButton("Blind", () =>
		{
			GameObject.Find("Game Logic").SendUdonEvent("OnLocalPlayerFlashbanged", QuickMenuUtils.GetSelectedPlayer());
			GameObject.Find("Game Logic").SendUdonEvent("OnLocalPlayerBlinded", QuickMenuUtils.GetSelectedPlayer());
		}, "Blind target.");
		ButtonCategory buttonCategory5 = Page.AddCategory("Weapons to Target (old map)");
		buttonCategory5.AddSingleButton("Revolver\nto Target", () =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			if (Murder4.ClueSoundSpawn)
			{
				GameObject.Find("Game Logic").SendUdonEvent("OnPlayerUnlockedClues");
			}
			GameObject val = GameObject.Find("Revolver");
			val.TakeOwnership();
			((VRC_Pickup)val.GetComponent<VRCPickup>()).Drop();
			val.transform.position = new Vector3(((Component)QuickMenuUtils.GetSelectedVRCPlayer()).transform.position.x, ((Component)QuickMenuUtils.GetSelectedVRCPlayer()).transform.position.y + 1.3f, ((Component)QuickMenuUtils.GetSelectedVRCPlayer()).transform.position.z);
		}, "TP the revolver to target.");
		buttonCategory5.AddSingleButton("Knife\nto Target", () =>
		{
			Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
			if ((Object)(object)selectedPlayer == (Object)null)
			{
				return;
			}
			using List<GameObject>.Enumerator enumerator = Murder4.GetKnives().GetEnumerator();
			if (enumerator.MoveNext())
			{
				MelonCoroutines.Start(KillTargetKnife(enumerator.Current, selectedPlayer));
			}
		}, "TP a knife to target and stab.");
		ButtonCategory buttonCategory6 = Page.AddCategory("Node Spam");
		buttonCategory6.AddToggleButton("Node Spam\nSelected", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.NodeSpamSelectedEnabled = true;
		}, () =>
		{
			Murder4Game.NodeSpamSelectedEnabled = false;
		}, "Spam all events on target's player node every 0.08s.");
		buttonCategory6.AddToggleButton("Node Crash\nSelected", () =>
		{
			QuickMenuUtils.CaptureSelected();
			Murder4Game.NodeCrashSelectedEnabled = true;
		}, () =>
		{
			Murder4Game.NodeCrashSelectedEnabled = false;
		}, "Set ownership of all player nodes to target and spam kill/assign as Owner every 0.12s.");
		ButtonCategory buttonCategory7 = Page.AddCategory("Loops (old map)");
		buttonCategory7.AddToggleButton("Teleport Loop", () =>
		{
			Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
			TeleportLoop = true;
			MelonCoroutines.Start(TeleportLoopRoutine(selectedPlayer));
		}, () =>
		{
			TeleportLoop = false;
		}, "Teleport loop on target.");
		buttonCategory7.AddToggleButton("Kill Loop", () =>
		{
			Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
			KillLoop = true;
			MelonCoroutines.Start(KillLoopRoutine(selectedPlayer));
		}, () =>
		{
			KillLoop = false;
		}, "Kill loop on target.");
		buttonCategory7.AddToggleButton("Blind Loop", () =>
		{
			Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
			BlindLoop = true;
			MelonCoroutines.Start(BlindLoopRoutine(selectedPlayer));
		}, () =>
		{
			BlindLoop = false;
		}, "Blind loop on target.");
	}

	private static IEnumerator KillTargetKnife(GameObject Knife, Player Target)
	{
		Vector3 OriginalPosition = Knife.transform.position;
		Quaternion OriginalRotation = Knife.transform.rotation;
		Knife.TakeOwnership();
		((VRC_Pickup)Knife.GetComponent<VRCPickup>()).Drop();
		Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).PickupEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
		Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).UseDownEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
		Knife.GetComponent<Rigidbody>().useGravity = false;
		Knife.transform.position = new Vector3(((Component)Target).transform.position.x, ((Component)Target).transform.position.y + 1f, ((Component)Target).transform.position.z);
		yield return (object)new WaitForSeconds(0.1f);
		Knife.GetComponent<Rigidbody>().useGravity = true;
		Knife.transform.position = OriginalPosition;
		Knife.transform.rotation = OriginalRotation;
		Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).UseUpEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
		Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).DropEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
	}

	private static IEnumerator TeleportLoopRoutine(Player Target)
	{
		ProtectionsUdon.BlockAllUdon.SetToggleState(state: true, invoke: true);
		GameObject val = GameObject.Find("Player Nodes");
		Il2CppArrayBase<Transform> Objects = val.GetComponentsInChildren<Transform>(true);
		while (TeleportLoop)
		{
			foreach (Transform item in Objects)
			{
				if (((Object)item).name.Contains("Player Node ("))
				{
					((Component)item).gameObject.SendUdonEvent("SyncAssignM", Target, local: true);
				}
			}
			yield return (object)new WaitForSeconds(0.3f);
		}
	}

	private static IEnumerator KillLoopRoutine(Player Target)
	{
		ProtectionsUdon.BlockAllUdon.SetToggleState(state: true, invoke: true);
		GameObject val = GameObject.Find("Player Nodes");
		Il2CppArrayBase<Transform> Objects = val.GetComponentsInChildren<Transform>(true);
		while (KillLoop)
		{
			foreach (Transform item in Objects)
			{
				if (((Object)item).name.Contains("Player Node ("))
				{
					((Component)item).gameObject.SendUdonEvent("SyncKill", Target, local: true);
				}
			}
			yield return (object)new WaitForSeconds(0.3f);
		}
	}

	private static IEnumerator BlindLoopRoutine(Player Target)
	{
		ProtectionsUdon.BlockAllUdon.SetToggleState(state: true, invoke: true);
		while (BlindLoop)
		{
			GameObject.Find("Game Logic").SendUdonEvent("OnLocalPlayerFlashbanged", Target, local: true);
			GameObject.Find("Game Logic").SendUdonEvent("OnLocalPlayerBlinded", Target, local: true);
			yield return (object)new WaitForSeconds(0.3f);
		}
	}
}
