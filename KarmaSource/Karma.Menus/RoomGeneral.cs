using System.Collections;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.Console;
using Karma.Core;
using Karma.Exploits;
using Karma.Extensions;
using Karma.Modules;
using Karma.Patches;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal class RoomGeneral
{
	public static MenuPage Page;

	public static ToggleButton CapsuleESP;

	public static void Initialize()
	{
		Page = new MenuPage("Room General");
		ButtonCategory buttonCategory = Page.AddCategory("");
		CapsuleESP = buttonCategory.AddToggleButton("Capsule Esp", () =>
		{
			Config.CapsuleEsp = true;
			HighlightESP.RefreshCapsules();
		}, () =>
		{
			Config.CapsuleEsp = false;
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.DisableCapsuleESP();
			}
		}, "Esp on all players capsule.", saveInConfig: true);
		buttonCategory.AddToggleButton("Capsule Rank", () =>
		{
			Config.CapsuleEspRank = true;
			HighlightESP.RefreshCapsules();
		}, () =>
		{
			Config.CapsuleEspRank = false;
			HighlightESP.RefreshCapsules();
		}, "Colour the capsule esp by each player's trust rank.", saveInConfig: true);
		buttonCategory.AddToggleButton("Skeleton\nESP", () =>
		{
			SkeletonESP.OnToggle(on: true);
		}, () =>
		{
			SkeletonESP.OnToggle(on: false);
		}, "Draws every player's skeleton as glowing bone lines.");
		SingleButton skelFx = null;
		skelFx = buttonCategory.AddSingleButton("Bones: " + SkeletonESP.EffectName, () =>
		{
			skelFx.SetText("Bones: " + SkeletonESP.NextEffect());
		}, "Skeleton effect: Solid, Ghost, Fog, Neon, Rainbow, Blood, Spirit, Fire.");
		buttonCategory.AddToggleButton("Bone\nRank", () =>
		{
			SkeletonESP.RankColors = true;
		}, () =>
		{
			SkeletonESP.RankColors = false;
		}, "Colour each skeleton by the player's trust rank (except Fire / Rainbow, which keep their own look).", saveInConfig: true);
		buttonCategory.AddToggleButton("Mesh Esp", () =>
		{
			Config.MeshEsp = true;
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.EnableMeshESP();
			}
		}, () =>
		{
			Config.MeshEsp = false;
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.DisableMeshESP();
			}
		}, "Esp on all players mesh.", saveInConfig: true);
		buttonCategory.AddToggleButton("Mesh Rank", () =>
		{
			Config.MeshEspRank = true;
			HighlightESP.RefreshMeshes();
		}, () =>
		{
			Config.MeshEspRank = false;
			HighlightESP.RefreshMeshes();
		}, "Colour the mesh esp by each player's trust rank.", saveInConfig: true);
		buttonCategory.AddToggleButton("Pickups Esp", () =>
		{
			Config.PickupsEsp = true;
			MelonCoroutines.Start(Loop());
		}, () =>
		{
			Config.PickupsEsp = false;
			HighlightESP.HighlightPickups(enabled: false);
		}, "Esp on all pickups.", saveInConfig: true);
		buttonCategory.AddToggleButton("Triggers Esp", () =>
		{
			Config.TriggersEsp = true;
			MelonCoroutines.Start(Loop2());
		}, () =>
		{
			Config.TriggersEsp = false;
			HighlightESP.HighlightTriggers(enabled: false);
		}, "Esp on all triggers.", saveInConfig: true);
		buttonCategory.AddToggleButton("Local mute\nnon-friends", () =>
		{
			try
			{
				APIUser currentUser = APIUser.CurrentUser;
				List<string> val = ((currentUser != null) ? currentUser.friendIDs : null);
				Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Player current = enumerator.Current;
					bool flag = false;
					try
					{
						if (val != null)
						{
							flag = val.Contains(current.GetUserId());
						}
					}
					catch
					{
					}
					if (!flag && !current.Method_Public_get_VRCPlayerApi_0().isLocal)
					{
						OnEventPatch.LocalMutes.Add(current.GetActorId());
					}
				}
			}
			catch
			{
			}
		}, () =>
		{
			try
			{
				APIUser currentUser = APIUser.CurrentUser;
				List<string> val = ((currentUser != null) ? currentUser.friendIDs : null);
				Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Player current = enumerator.Current;
					bool flag = false;
					try
					{
						if (val != null)
						{
							flag = val.Contains(current.GetUserId());
						}
					}
					catch
					{
					}
					if (OnEventPatch.LocalMutes.Contains(current.GetActorId()) && !flag)
					{
						OnEventPatch.LocalMutes.Remove(current.GetActorId());
					}
				}
			}
			catch
			{
			}
		}, "Will locally mute non-friend players without them noticing it.", saveInConfig: true);
		buttonCategory.AddSingleButton("Respawn Pickups", () =>
		{
			WorldPickups.Respawn();
		}, "Respawn all of the world's pickups to their original position (takes ownership; held pickups are left alone).");
		buttonCategory.AddSingleButton("Scatter Pickups", () =>
		{
			WorldHostGame.ScatterPickups();
		}, "Throw all the world's pickups to random positions around you.");
		buttonCategory.AddSingleButton("Destroy Portals", () =>
		{
			foreach (PortalInternal item in WorldUtils.FindPortals())
			{
				item.SetPortalTimer(0f);
			}
		}, "Remove all dropped portals from the room.");
		buttonCategory.AddSingleButton("Destroy Pickups", () =>
		{
			WorldPickups.Destroy();
		}, "Remove the world's pickups (for you). Respawn Pickups brings them back.");
		buttonCategory.AddSingleButton("Join ID", () =>
		{
			QuickMenuExtensions.InputText("Karma", "Enter worldID", (string ID) =>
			{
				Networking.GoToRoom(ID);
			});
		}, "Will make you join a room using it's id.");
		buttonCategory.AddSingleButton("Invite All Friends", () =>
		{
			try
			{
				if (APIUser.CurrentUser != null && APIUser.CurrentUser.friendIDs != null)
				{
					QuickMenuUtils.GetQuickMenu().ShowConfirmDialog("Karma", "Are you sure to invite all your friends in that room ?", () =>
					{
						try
						{
							Enumerator<string> enumerator = APIUser.CurrentUser.friendIDs.GetEnumerator();
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								VRChatInvites.SendInvite(current, WorldUtils.GetInstanceId(), WorldUtils.GetWorldName());
								if (Config.ApiLogs)
								{
									VRConsole.Log("Sent invitation to " + current + ".", VRConsole.Type.Api);
									Logger.Log("Sent invitation to " + current + ".", Logger.Type.Api);
								}
							}
						}
						catch
						{
						}
					});
				}
			}
			catch
			{
			}
		}, "Invite all your friends in this room.");
		buttonCategory.AddSingleButton("Rejoin Instance", () =>
		{
			MelonCoroutines.Start(Rejoin());
		}, "Will make you rejoin and bring you back to your last position");
		static IEnumerator Loop()
		{
			while (Config.PickupsEsp)
			{
				HighlightESP.HighlightPickups(enabled: true);
				yield return (object)new WaitForSeconds(0.7f);
			}
			HighlightESP.HighlightPickups(enabled: false);
		}
		static IEnumerator Loop2()
		{
			while (Config.TriggersEsp)
			{
				yield return (object)new WaitForSeconds(0.7f);
				HighlightESP.HighlightTriggers(enabled: true);
			}
			HighlightESP.HighlightTriggers(enabled: false);
		}
		static IEnumerator Rejoin()
		{
			Vector3 Position = ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position;
			Networking.GoToRoom(WorldUtils.GetInstanceId());
			while (Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0))
			{
				yield return null;
			}
			while (!Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0))
			{
				yield return null;
			}
			yield return (object)new WaitForSeconds(1f);
			((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position = Position;
		}
	}
}
