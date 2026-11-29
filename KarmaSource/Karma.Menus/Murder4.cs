using System.Collections;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Il2CppVRC.Udon;
using Il2CppVRC.Udon.Common.Interfaces;
using Karma.Api;
using Karma.Exploits;
using Karma.Extensions;
using Karma.Patches;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal class Murder4
{
	public static MenuPage Page;

	public static bool GoldenGun = false;

	public static bool TeleportLoop = false;

	public static bool BlindLoop = false;

	public static bool KillLoop = false;

	public static bool AbortLoop = false;

	public static bool ClueSoundSpawn = false;

	public static bool NoBlindKill = false;

	public static bool Miniguntoggle = false;

	public static bool IsHoldingDGun = false;

	public static bool FreeForAll = false;

	public static bool KnifeShield = false;

	public static bool EarrapeMode = false;

	public static bool Epileptic = false;

	public static bool Godmode = false;

	public static bool DravenModeToggle = false;

	public static int Kills = 0;

	public static int Death = 0;

	public static List<GameObject> MurdersList = new List<GameObject>();

	public static List<GameObject> GetKnives()
	{
		List<GameObject> list = new List<GameObject>();
		try
		{
			list.Add(GameObject.Find("Knife (0)"));
			list.Add(GameObject.Find("Knife (1)"));
			list.Add(GameObject.Find("Knife (2)"));
			list.Add(GameObject.Find("Knife (3)"));
			list.Add(GameObject.Find("Knife (4)"));
			list.Add(GameObject.Find("Knife (5)"));
		}
		catch
		{
		}
		return list;
	}

	public static List<GameObject> GetDoors()
	{
		List<GameObject> list = new List<GameObject>();
		try
		{
			list.Add(((Component)GameObject.Find("Door").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (3)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (4)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (5)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (6)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (7)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (8)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (13)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (14)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (15)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (16)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (17)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (18)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (19)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (20)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (21)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (22)").transform.Find("Door Anim/Hinge")).gameObject);
			list.Add(((Component)GameObject.Find("Door (23)").transform.Find("Door Anim/Hinge")).gameObject);
		}
		catch
		{
		}
		return list;
	}

	public static void DisableAll()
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
		Page = new MenuPage("Murder 4");
		ButtonCategory buttonCategory = Page.AddCategory("Main");
		buttonCategory.AddToggleButton("Godmode", () =>
		{
			Godmode = true;
			Murder4Extras.Godmode = true;
			HarmonyPatches.SetRunProgramHook(on: true);
		}, () =>
		{
			Godmode = false;
			Murder4Extras.Godmode = false;
			HarmonyPatches.SetRunProgramHook(on: false);
		}, "Kill / damage events on your player node are blocked and you're revived if anything still marks you dead.");
		buttonCategory.AddToggleButton("Golden Gun", () =>
		{
			GoldenGun = true;
			Murder4Extras.GoldenGun = true;
		}, () =>
		{
			GoldenGun = false;
			Murder4Extras.GoldenGun = false;
		}, "Patron (golden) skin on the revolver while you hold it.");
		buttonCategory.AddToggleButton("Weapons\nspawn sound", () =>
		{
			ClueSoundSpawn = true;
		}, () =>
		{
			ClueSoundSpawn = false;
		}, "Will make a sound when spawning a weapon.");
		buttonCategory.AddToggleButton("No blind", () =>
		{
			NoBlindKill = true;
			Murder4Extras.NoBlind = true;
		}, () =>
		{
			NoBlindKill = false;
			Murder4Extras.NoBlind = false;
		}, "Keeps the blind / flashbang / death overlays off.");
		buttonCategory.AddSingleButton("Teleport\nin game", () =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = new Vector3(0.455f, 0.504f, 115f);
		}, "Teleport in game");
		buttonCategory.AddSingleButton("TP Bedroom", () =>
		{
			Murder4Game.TeleportToBedroom();
		}, "Teleport to the bedroom.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Game State");
		buttonCategory2.AddSingleButton("Start", () =>
		{
			Murder4Game.Start();
		}, "Force start the game.");
		buttonCategory2.AddSingleButton("Abort", () =>
		{
			Murder4Game.Abort();
		}, "Abort the game.");
		buttonCategory2.AddSingleButton("Bystander\nWin", () =>
		{
			Murder4Game.WinBystander();
		}, "Force bystander victory.");
		buttonCategory2.AddSingleButton("Murderer\nWin", () =>
		{
			Murder4Game.WinMurderer();
		}, "Force murderer victory.");
		buttonCategory2.AddSingleButton("Force\nGame Master", () =>
		{
			Murder4Game.ForceGameMaster();
		}, "Take game master ownership.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Roles");
		buttonCategory3.AddSingleButton("Be Bystander", () =>
		{
			Murder4Game.SetRole(Murder4Game.myNode, 1);
		}, "Set your role to bystander (pointer write).");
		buttonCategory3.AddSingleButton("Be Detective", () =>
		{
			Murder4Game.SetRole(Murder4Game.myNode, 2);
		}, "Set your role to detective (pointer write).");
		buttonCategory3.AddSingleButton("Be Murderer", () =>
		{
			Murder4Game.SetRole(Murder4Game.myNode, 3);
		}, "Set your role to murderer (pointer write).");
		buttonCategory3.AddSingleButton("All Bystander", () =>
		{
			Murder4Game.SetAllRoles(1);
		}, "Set everyone's role to bystander.");
		buttonCategory3.AddSingleButton("All Murderer", () =>
		{
			Murder4Game.SetAllRoles(3);
		}, "Set everyone's role to murderer.");
		buttonCategory3.AddSingleButton("Scan Nodes", () =>
		{
			Murder4Game.ScanNodes();
			MelonLogger.Msg($"[Murder4] Scanned {Murder4Game.nodeCache.Count} player nodes.");
		}, "Refresh the player node cache.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Self");
		buttonCategory4.AddSingleButton("Kill Self", Murder4Extras.KillSelf, "Kills you.");
		buttonCategory4.AddSingleButton("Revive Self", Murder4Extras.ReviveSelf, "Brings you back to life.");
		ButtonCategory buttonCategory5 = Page.AddCategory("Everyone");
		buttonCategory5.AddSingleButton("All Detective", Murder4Extras.AllDetective, "Set everyone's role to detective.");
		buttonCategory5.AddSingleButton("Revive All", Murder4Extras.ReviveAll, "Brings everyone back to life.");
		buttonCategory5.AddSingleButton("Finish Clues\nAll", Murder4Extras.FinishCluesAll, "Finishes everyone's clues.");
		buttonCategory5.AddToggleButton("Kill All\nLoop", () =>
		{
			Murder4Extras.KillAllLoop = true;
		}, () =>
		{
			Murder4Extras.KillAllLoop = false;
		}, "Kills everyone every half second.");
		ButtonCategory buttonCategory6 = Page.AddCategory("ESP");
		buttonCategory6.AddToggleButton("Role ESP", () =>
		{
			Murder4Extras.SetRoleESP(on: true);
		}, () =>
		{
			Murder4Extras.SetRoleESP(on: false);
		}, "Highlights everyone by role: murderer red, detective blue, bystander green.");
		buttonCategory6.AddToggleButton("Clue ESP", () =>
		{
			Murder4Extras.SetClueESP(on: true);
		}, () =>
		{
			Murder4Extras.SetClueESP(on: false);
		}, "Highlights the clues green.");
		buttonCategory6.AddToggleButton("Weapon ESP", () =>
		{
			Murder4Extras.SetWeaponESP(on: true);
		}, () =>
		{
			Murder4Extras.SetWeaponESP(on: false);
		}, "Highlights every weapon yellow.");
		ButtonCategory buttonCategory7 = Page.AddCategory("Map");
		buttonCategory7.AddToggleButton("Walk Through\nDoors", () =>
		{
			Murder4Extras.SetDoorCollision(off: true);
		}, () =>
		{
			Murder4Extras.SetDoorCollision(off: false);
		}, "Turns the doors' collision off for you.");
		buttonCategory7.AddToggleButton("Extend Game\nArea", () =>
		{
			Murder4Extras.SetGameAreaExtended(on: true);
		}, () =>
		{
			Murder4Extras.SetGameAreaExtended(on: false);
		}, "Scales the game area bounds out so leaving the map doesn't count.");
		ButtonCategory buttonCategory8 = Page.AddCategory("Weapons");
		buttonCategory8.AddSingleButton("Sheriff Gun", () =>
		{
			Murder4Game.BringRevolver();
		}, "TP the sheriff's revolver to you.");
		buttonCategory8.AddSingleButton("Closest Knife", () =>
		{
			Murder4Game.BringKnife();
		}, "Grab the closest knife.");
		buttonCategory8.AddSingleButton("Bear Trap", () =>
		{
			Murder4Game.BringBeartrap();
		}, "Grab a bear trap.");
		buttonCategory8.AddSingleButton("All Knives", Murder4Extras.BringAllKnives, "Brings every knife to you.");
		buttonCategory8.AddSingleButton("All Traps", Murder4Extras.BringAllTraps, "Brings every bear trap to you.");
		buttonCategory8.AddSingleButton("TP Unlocked\nRewards", () =>
		{
			Murder4Game.TpUnlockedReward();
		}, "TP all unlocked reward weapons to you.");
		buttonCategory8.AddSingleButton("Force Frag", () =>
		{
			Murder4Game.ForceSpawnReward("GamePickup Frag");
		}, "Force spawn a frag grenade.");
		buttonCategory8.AddSingleButton("Force Shotgun", () =>
		{
			Murder4Game.ForceSpawnReward("GamePickup Shotgun");
		}, "Force spawn the shotgun.");
		buttonCategory8.AddSingleButton("Force Smoke", () =>
		{
			Murder4Game.ForceSpawnReward("GamePickup Smoke");
		}, "Force spawn a smoke grenade.");
		buttonCategory8.AddSingleButton("Force Luger", () =>
		{
			Murder4Game.ForceSpawnReward("GamePickup Luger");
		}, "Force spawn the luger.");
		buttonCategory8.AddSingleButton("Grab Poison\nPowerup", () =>
		{
			Murder4Game.GrabPoisonPowerup();
		}, "Grab the poison powerup.");
		Page.AddCategory("Clues").AddSingleButton("Auto Claim\nClues", () =>
		{
			if (!Murder4Game.IsClaiming)
			{
				MelonCoroutines.Start(Murder4Game.ClaimClues());
			}
		}, "Automatically collect all live clues.");
		ButtonCategory buttonCategory9 = Page.AddCategory("Environment");
		buttonCategory9.AddSingleButton("Lights Off", () =>
		{
			Murder4Game.SetLights(on: false);
		}, "Turn off all lights.");
		buttonCategory9.AddSingleButton("Lights On", () =>
		{
			Murder4Game.SetLights(on: true);
		}, "Turn on all lights.");
		buttonCategory9.AddSingleButton("Open Doors", () =>
		{
			Murder4Game.Doors("open");
		}, "Open all doors (Sanity paths).");
		buttonCategory9.AddSingleButton("Close Doors", () =>
		{
			Murder4Game.Doors("close");
			Murder4Game.Doors("lock");
		}, "Close and lock all doors.");
		buttonCategory9.AddSingleButton("Open Snake\nBox", () =>
		{
			Murder4Game.OpenSnakeBox();
		}, "Open the snake box (murderer power-up).");
		buttonCategory9.AddSingleButton("Poison Wine", () =>
		{
			Murder4Game.PoisonWine();
		}, "Poison the wine.");
		ButtonCategory buttonCategory10 = Page.AddCategory("Modifiers");
		buttonCategory10.AddToggleButton("Squads", () =>
		{
			Murder4Game.SetModifier("Squads", enabled: true);
		}, () =>
		{
			Murder4Game.SetModifier("Squads", enabled: false);
		}, "Toggle Squads modifier.");
		buttonCategory10.AddToggleButton("Single Unlock", () =>
		{
			Murder4Game.SetModifier("Single Unlock", enabled: true);
		}, () =>
		{
			Murder4Game.SetModifier("Single Unlock", enabled: false);
		}, "Toggle Single Unlock modifier.");
		buttonCategory10.AddToggleButton("Invisible\nKnives", () =>
		{
			Murder4Game.SetModifier("Invisible Knives", enabled: true);
		}, () =>
		{
			Murder4Game.SetModifier("Invisible Knives", enabled: false);
		}, "Toggle Invisible Knives modifier.");
		buttonCategory10.AddToggleButton("Scrambled\nSpawns", () =>
		{
			Murder4Game.SetModifier("Scrambled Spawns", enabled: true);
		}, () =>
		{
			Murder4Game.SetModifier("Scrambled Spawns", enabled: false);
		}, "Toggle Scrambled Spawns modifier.");
		buttonCategory10.AddToggleButton("Duos", () =>
		{
			Murder4Game.SetModifier("Duos", enabled: true);
		}, () =>
		{
			Murder4Game.SetModifier("Duos", enabled: false);
		}, "Toggle Duos modifier.");
		ButtonCategory buttonCategory11 = Page.AddCategory("Node Spam");
		buttonCategory11.AddToggleButton("Node Spam\nAll", () =>
		{
			Murder4Game.NodeSpamAllEnabled = true;
		}, () =>
		{
			Murder4Game.NodeSpamAllEnabled = false;
		}, "Spam all events on every player node every 0.15s.");
		buttonCategory11.AddToggleButton("Node Crash\nAll", () =>
		{
			Murder4Game.NodeCrashAllEnabled = true;
		}, () =>
		{
			Murder4Game.NodeCrashAllEnabled = false;
		}, "Set ownership of player nodes to every other player and spam kill/assign as Owner every 0.12s.");
		ButtonCategory buttonCategory12 = Page.AddCategory("Exploits (Kill All Pointer works; the rest are for the old map)");
		buttonCategory12.AddSingleButton("Kill All\n(Pointer)", () =>
		{
			Murder4Game.KillAll();
		}, "Kill everyone via unsafe isAlive pointer write.");
		buttonCategory12.AddSingleButton("Kill All\n(Udon)", () =>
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
					((Component)componentsInChild).gameObject.SendUdonEvent("SyncKill");
				}
			}
		}, "Kill everyone with udon events (legacy).");
		buttonCategory12.AddSingleButton("Kill All\n(Pickup)", () =>
		{
			foreach (GameObject knife in GetKnives())
			{
				MelonCoroutines.Start(KillLobbyTimer(knife));
			}
		}, "Kill everyone with pickups (legacy).");
		buttonCategory12.AddToggleButton("Mini gun", () =>
		{
			Miniguntoggle = true;
			MelonCoroutines.Start(MinigunLoop());
		}, () =>
		{
			Miniguntoggle = false;
		}, "Brrrrrrr");
		buttonCategory12.AddToggleButton("Draven Mode", () =>
		{
			DravenModeToggle = true;
			MelonCoroutines.Start(DravenLoop());
		}, () =>
		{
			DravenModeToggle = false;
		}, "Make your knifes spin really fast when holding them.");
		buttonCategory12.AddToggleButton("Knife Shield", () =>
		{
			KnifeShield = true;
			MelonCoroutines.Start(KnifeShieldLoop());
		}, () =>
		{
			KnifeShield = false;
		}, "Knife Shield");
		buttonCategory12.AddToggleButton("Ear Rape", () =>
		{
			EarrapeMode = true;
			MelonCoroutines.Start(EarrapeLoop());
		}, () =>
		{
			EarrapeMode = false;
		}, "Ear rape via udon Play events.");
		buttonCategory12.AddToggleButton("Epileptic\nSeizure", () =>
		{
			Epileptic = true;
			MelonCoroutines.Start(EpilepticLoop());
		}, () =>
		{
			Epileptic = false;
		}, "Flash lights on and off rapidly.");
		ButtonCategory buttonCategory13 = Page.AddCategory("Loops (old map)");
		buttonCategory13.AddToggleButton("Kill Loop", () =>
		{
			KillLoop = true;
			MelonCoroutines.Start(KillLoopRoutine());
		}, () =>
		{
			KillLoop = false;
		}, "Kill loop");
		buttonCategory13.AddToggleButton("Abort Loop", () =>
		{
			AbortLoop = true;
			MelonCoroutines.Start(AbortLoopRoutine());
		}, () =>
		{
			AbortLoop = false;
		}, "Abort loop");
		ButtonCategory buttonCategory14 = Page.AddCategory("Legacy Doors");
		buttonCategory14.AddSingleButton("Open", () =>
		{
			foreach (GameObject door in GetDoors())
			{
				((Component)door.transform.Find("Interact open")).gameObject.TakeOwnership();
				((VRC_Interactable)((Component)door.transform.Find("Interact open")).GetComponent<UdonBehaviour>()).Interact();
			}
		}, "Open all doors (legacy)");
		buttonCategory14.AddSingleButton("Unlock", () =>
		{
			for (int i = 0; i < 4; i++)
			{
				foreach (GameObject door2 in GetDoors())
				{
					((Component)door2.transform.Find("Interact shove")).gameObject.TakeOwnership();
					((VRC_Interactable)((Component)door2.transform.Find("Interact shove")).GetComponent<UdonBehaviour>()).Interact();
				}
			}
		}, "Unlock all doors (legacy)");
		buttonCategory14.AddSingleButton("Close", () =>
		{
			foreach (GameObject door3 in GetDoors())
			{
				((Component)door3.transform.Find("Interact close")).gameObject.TakeOwnership();
				((VRC_Interactable)((Component)door3.transform.Find("Interact close")).GetComponent<UdonBehaviour>()).Interact();
			}
		}, "Close all doors (legacy)");
		buttonCategory14.AddSingleButton("Lock", () =>
		{
			foreach (GameObject door4 in GetDoors())
			{
				((Component)door4.transform.Find("Interact lock")).gameObject.TakeOwnership();
				((VRC_Interactable)((Component)door4.transform.Find("Interact lock")).GetComponent<UdonBehaviour>()).Interact();
			}
		}, "Lock all doors (legacy)");
		ButtonCategory buttonCategory15 = Page.AddCategory("Legacy Weapons");
		buttonCategory15.AddSingleButton("Get\nRevolver", () =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			if (ClueSoundSpawn)
			{
				GameObject.Find("Game Logic").SendUdonEvent("OnPlayerUnlockedClues");
			}
			GameObject val = GameObject.Find("Revolver");
			val.TakeOwnership();
			((VRC_Pickup)val.GetComponent<VRCPickup>()).Drop();
			val.transform.position = new Vector3(((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.x, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.y + 1.3f, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.z);
		}, "Get the detective's gun (legacy)");
		buttonCategory15.AddSingleButton("Get\n2 Knifes", () =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			GameObject val = GameObject.Find("Knife (0)");
			val.TakeOwnership();
			((VRC_Pickup)val.GetComponent<VRCPickup>()).Drop();
			val.transform.position = new Vector3(((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.x, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.y + 1.3f, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.z);
			GameObject val2 = GameObject.Find("Knife (1)");
			val2.TakeOwnership();
			((VRC_Pickup)val2.GetComponent<VRCPickup>()).Drop();
			val2.transform.position = new Vector3(((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.x, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.y + 1.3f, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.z);
		}, "Get 2 knifes (legacy)");
	}

	private static IEnumerator GetSupporterGun()
	{
		VRCPickup Pickup = GameObject.Find("Revolver").GetComponent<VRCPickup>();
		while (GoldenGun)
		{
			yield return (object)new WaitForSeconds(0.6f);
			if (!((VRC_Pickup)Pickup).IsHeld || !((Component)Pickup).gameObject.IsLocalOwner())
			{
				IsHoldingDGun = false;
				continue;
			}
			IsHoldingDGun = true;
			((Component)Pickup).gameObject.SendUdonEvent("PatronSkin");
			yield return null;
		}
	}

	private static IEnumerator KillLobbyTimer(GameObject Knife)
	{
		Vector3 OriginalPosition = Knife.transform.position;
		Quaternion OriginalRotation = Knife.transform.rotation;
		for (int I = 0; I < PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.Count; I++)
		{
			Player val = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0[I];
			if ((Object)(object)val != (Object)(object)PlayerExtensions.GetLocalPlayer())
			{
				Knife.TakeOwnership();
				((VRC_Pickup)Knife.GetComponent<VRCPickup>()).Drop();
				Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).PickupEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
				Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).UseDownEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
				Knife.GetComponent<Rigidbody>().useGravity = false;
				Knife.transform.position = new Vector3(((Component)val).transform.position.x, ((Component)val).transform.position.y + 1f, ((Component)val).transform.position.z);
				yield return (object)new WaitForSeconds(0.1f);
			}
		}
		Knife.GetComponent<Rigidbody>().useGravity = true;
		Knife.transform.position = OriginalPosition;
		Knife.transform.rotation = OriginalRotation;
		Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).UseUpEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
		Networking.RPC((Destination)0, Knife.gameObject, ((VRC_Pickup)Knife.GetComponent<VRCPickup>()).DropEventName, Il2CppReferenceArray<Object>.op_Implicit(new Object[0]));
	}

	private static IEnumerator MinigunLoop()
	{
		VRCPickup DetectiveGun = GameObject.Find("Revolver").GetComponent<VRCPickup>();
		while (Miniguntoggle)
		{
			yield return (object)new WaitForSeconds(0.02f);
			if (((VRC_Pickup)DetectiveGun).IsHeld && ((Component)DetectiveGun).gameObject.IsLocalOwner())
			{
				((Component)DetectiveGun).gameObject.SendUdonEvent("Fire", PlayerExtensions.GetLocalPlayer());
			}
		}
	}

	private static IEnumerator DravenLoop()
	{
		List<GameObject> AllKnifes = GetKnives();
		while (DravenModeToggle)
		{
			yield return (object)new WaitForSeconds(0.3f);
			foreach (GameObject item in AllKnifes)
			{
				if (((VRC_Pickup)item.GetComponent<VRCPickup>()).IsHeld && item.IsLocalOwner())
				{
					item.SendUdonEvent("_onPickupUseDown", PlayerExtensions.GetLocalPlayer());
				}
			}
		}
	}

	private static IEnumerator KnifeShieldLoop()
	{
		List<GameObject> AllKnifes = GetKnives();
		while (KnifeShield)
		{
			GameObject val = new GameObject();
			val.transform.position = ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position + new Vector3(0f, 0.35f, 0f);
			val.transform.Rotate(new Vector3(0f, 360f * Time.time, 0f));
			foreach (GameObject item in AllKnifes)
			{
				item.TakeOwnership();
				item.transform.position = val.transform.position + val.transform.forward;
				item.transform.LookAt(((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform);
				val.transform.Rotate(new Vector3(0f, (float)(360 / AllKnifes.Count), 0f));
			}
			Object.Destroy((Object)(object)val);
			yield return null;
		}
	}

	private static IEnumerator EarrapeLoop()
	{
		while (EarrapeMode)
		{
			yield return (object)new WaitForSeconds(0.3f);
			foreach (UdonBehaviour udonBehaviour in WorldUtils.UdonBehaviours)
			{
				((AbstractUdonBehaviour)udonBehaviour).SendCustomNetworkEvent((NetworkEventTarget)0, "Play");
			}
		}
	}

	private static IEnumerator EpilepticLoop()
	{
		GameObject obj = GameObject.Find("Switchbox (0)");
		while (Epileptic)
		{
			yield return (object)new WaitForSeconds(0.3f);
			obj.SendUdonEvent("SwitchUp");
			yield return (object)new WaitForSeconds(0.3f);
			obj.SendUdonEvent("SwitchDown");
		}
	}

	private static IEnumerator KillLoopRoutine()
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
					((Component)item).gameObject.SendUdonEvent("SyncKill");
				}
			}
			yield return (object)new WaitForSeconds(0.3f);
		}
	}

	private static IEnumerator AbortLoopRoutine()
	{
		ProtectionsUdon.BlockAllUdon.SetToggleState(state: true, invoke: true);
		while (AbortLoop)
		{
			GameObject.Find("Game Logic").SendUdonEvent("SyncAbort");
			yield return (object)new WaitForSeconds(0.3f);
		}
	}
}
