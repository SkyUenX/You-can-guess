using System;
using System.Collections.Generic;
using System.Linq;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Il2CppVRC.Udon;
using Il2CppVRCSDK2;
using Karma.Compat;
using MelonLoader;
using Photon.Pun;
using UnityEngine;
using VRC;
using VRC.UserCamera;

namespace Karma.Extensions;

internal static class WorldUtils
{
	public static List<VRC_Pickup> PickupsSDK2 = new List<VRC_Pickup>();

	public static List<VRCPickup> PickupsSDK3 = new List<VRCPickup>();

	public static List<VRC_ObjectSync> PickupsSync = new List<VRC_ObjectSync>();

	public static List<VRC_Trigger> Triggers = new List<VRC_Trigger>();

	public static List<UdonBehaviour> UdonBehaviours = new List<UdonBehaviour>();

	public static List<GameObject> AllPickups = new List<GameObject>();

	public static List<GameObject> AllPens = new List<GameObject>();

	public static List<PhotonView> PhotonViews = new List<PhotonView>();

	public static float DefaultJumpValue;

	public static float DefaultSpeedWalkValue;

	public static float DefaultSpeedSprintValue;

	public static float DefaultSpeedSideStepValue;

	public static List<string> WorldIds = new List<string>
	{
		"wrld_dd036610-a246-4f52-bf01-9d7cea3405d7", "wrld_858dfdfc-1b48-4e1e-8a43-f0edc611e5fe", "wrld_4432ea9b-729c-46e3-8eaf-846aa0a37fdd", "wrld_4a65ba53-d8df-40a7-b67d-30c63bff0e95", "wrld_a6e75419-0f76-402b-966e-3dc8b79a6b30", "wrld_7e10376a-29b6-43af-ac5d-6eb72732e90c", "wrld_9c40ca9d-216d-46d1-baa7-e1117df7d026", "wrld_ba913a96-fac4-4048-a062-9aa5db092812", "wrld_88f57d37-bd44-4f04-8900-d1ed4e52758f", "wrld_2c6cdee9-c2b6-4e91-8c57-c5f077b28e3b",
		"wrld_22f799b8-7c8d-4302-aee3-35686dfb2590", "wrld_65ce4a4b-f66f-4844-adfe-072663394514", "wrld_6caf5200-70e1-46c2-b043-e3c4abe69e0f", "wrld_1917b43c-7d1b-4734-87db-2956c2069059", "wrld_4cf554b4-430c-4f8f-b53e-1f294eed230b", "wrld_0c94f734-99b4-45af-89ff-b90e470578b3", "wrld_d29bb0d0-d268-42dc-8365-926f9d485505", "wrld_fae3fa95-bc18-46f0-af57-f0c97c0ca90a", "wrld_e9a31011-8401-4b72-af0f-0d7595328c0c", "wrld_c215101b-8f13-408c-8bc6-1687cf87762f",
		"wrld_c5796060-01b4-49af-a555-1ee3a4af8503", "wrld_58b24425-a355-45d0-be76-9483c4f6fbae", "wrld_fac11e5f-1c73-4436-8936-a70b80961c5a", "wrld_dc124ed6-acec-4d55-9866-54ab66af172d", "wrld_0b4e5774-473d-4943-bb22-aac0c1b706f3", "wrld_cc834611-89aa-4bf9-a3d0-30cc894637ba", "wrld_77f63ac2-2dcf-49e2-8c7e-9cd1e5011d74", "wrld_955ded62-6d09-4b84-999c-05fa97f9238b", "wrld_cacfe6b1-b2c1-40d0-8566-8edd4d96e9fd", "wrld_eb29da5f-a3db-4a35-be57-9bc993d8d156",
		"wrld_6e77e43e-3fdd-447f-9c49-f13351febc0a", "wrld_7487d91a-3ef4-44c6-ad6d-9bdc7dee5efd", "wrld_b36fc6a5-7b8f-4390-a6d1-b49485f4eef0", "wrld_551c30cb-0e56-4c69-9176-10e259a89e2a", "wrld_14a873d0-b4bf-4d52-9d4e-de9be3e3e9b8", "wrld_e34431c3-cfb3-40b4-a084-4d58c39874e9", "wrld_78373831-0109-4808-9b63-27382f4c6975", "wrld_f6c54da0-7c7b-4848-bdf3-880d13b2ba05", "wrld_9c72e56b-d2b0-4c9b-b816-07a857f6ae4e", "wrld_03183583-fbbf-4c6d-a874-457499e2fd3f",
		"wrld_726c8a44-8222-4858-8b33-49e70d495b62", "wrld_ccbf8103-c23e-472f-8efb-38a9a9164357", "wrld_92bf5258-6dd3-4c7d-87da-7ae3c9ecf574", "wrld_b155ff30-0bbf-486c-afc5-e7a05145387b", "wrld_6124f26b-c348-4ef7-bab8-d41fb304c420"
	};

	public static string GetRandomWorldId()
	{
		return WorldIds[new Random().Next(0, WorldIds.Count)];
	}

	public static string GetRandomInstanceId()
	{
		return $"{WorldIds[new Random().Next(0, WorldIds.Count)]}:{new Random().Next(10000, 99999)}";
	}

	public static RoomManager GetRoomManager()
	{
		return RoomManager.field_Private_Static_RoomManager_0;
	}

	public static ApiWorldInstance GetCurrentInstance()
	{
		return RoomManager.Method_Internal_Static_get_ApiWorldInstance_0();
	}

	public static string GetInstanceId()
	{
		return ((ApiModel)RoomManager.Method_Internal_Static_get_ApiWorldInstance_0()).id;
	}

	public static string GetWorldId()
	{
		return ((ApiModel)RoomManager.field_Internal_Static_ApiWorld_0).id;
	}

	public static string GetWorldName()
	{
		return RoomManager.field_Internal_Static_ApiWorld_0.name;
	}

	public static string GetWorldAuthorName()
	{
		return RoomManager.field_Internal_Static_ApiWorld_0.authorName;
	}

	public static string GetWorldAuthorId()
	{
		return RoomManager.field_Internal_Static_ApiWorld_0.authorId;
	}

	public static string GetInstanceNumber()
	{
		return ((ApiModel)RoomManager.field_Internal_Static_ApiWorld_0).id.Split(':')[1];
	}

	public static void FindPens()
	{
		List<string> list = new List<string> { "pen", "marker", "grip" };
		List<GameObject> list2 = new List<GameObject>();
		foreach (GameObject allPickup in AllPickups)
		{
			if (list.Contains(((Object)allPickup).name.ToLower()))
			{
				list2.Add(allPickup);
			}
		}
		AllPens = list2;
	}

	public static ApiWorld GetSelectedWorld()
	{
		return ((Component)((Component)GameObject.Find("Screens").transform.Find("WorldInfo")).transform).GetComponentInChildren<PageWorldInfo>().field_Private_ApiWorld_0;
	}

	public static ApiWorldInstance GetSelectedWorldInstance()
	{
		return ((Component)((Component)GameObject.Find("Screens").transform.Find("WorldInfo")).transform).GetComponentInChildren<PageWorldInfo>().field_Public_ApiWorldInstance_0;
	}

	public static List<VRC_Trigger> FindTriggers()
	{
		return ((IEnumerable<VRC_Trigger>)Resources.FindObjectsOfTypeAll<VRC_Trigger>()).ToList();
	}

	public static List<UdonBehaviour> FindUdonBehaviours()
	{
		return ((IEnumerable<UdonBehaviour>)Resources.FindObjectsOfTypeAll<UdonBehaviour>()).ToList();
	}

	public static List<PhotonView> FindPhotonViews()
	{
		return ((IEnumerable<PhotonView>)Resources.FindObjectsOfTypeAll<PhotonView>()).ToList();
	}

	public static List<VRC_Pickup> FindPickupsSDK2()
	{
		return ((IEnumerable<VRC_Pickup>)Resources.FindObjectsOfTypeAll<VRC_Pickup>()).ToList();
	}

	public static List<VRCPickup> FindPickupsSDK3()
	{
		return ((IEnumerable<VRCPickup>)Resources.FindObjectsOfTypeAll<VRCPickup>()).ToList();
	}

	public static List<VRC_ObjectSync> FindObjectSyncs()
	{
		return ((IEnumerable<VRC_ObjectSync>)Resources.FindObjectsOfTypeAll<VRC_ObjectSync>()).ToList();
	}

	public static List<GameObject> FindAllPickups()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (VRC_Pickup item in FindPickupsSDK2())
		{
			list.Add(((Component)item).gameObject);
		}
		foreach (VRCPickup item2 in FindPickupsSDK3())
		{
			list.Add(((Component)item2).gameObject);
		}
		foreach (VRC_ObjectSync item3 in FindObjectSyncs())
		{
			list.Add(((Component)item3).gameObject);
		}
		return list;
	}

	public static void SaveDefaultLocomotion()
	{
		LocomotionInputController component = ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).GetComponent<LocomotionInputController>();
		DefaultSpeedSprintValue = component.field_Public_Single_0;
		DefaultSpeedSideStepValue = component.field_Public_Single_1;
		DefaultSpeedWalkValue = component.field_Public_Single_2;
		DefaultJumpValue = component.field_Public_Single_3;
	}

	public static void TakeOwnership(this GameObject gameObject)
	{
		if ((Object)(object)gameObject.GetOwner() != (Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0._player)
		{
			Networking.SetOwner(VRCPlayer.field_Internal_Static_VRCPlayer_0.Method_Public_get_VRCPlayerApi_0(), gameObject);
		}
	}

	public static void SetOwner(this GameObject gameObject, VRCPlayer vrcPlayer)
	{
		if ((Object)(object)gameObject.GetOwner() != (Object)(object)vrcPlayer._player)
		{
			Networking.SetOwner(vrcPlayer.field_Private_VRCPlayerApi_0, gameObject);
		}
	}

	public static void SetOwner(this GameObject gameObject, Player player)
	{
		if ((Object)(object)gameObject.GetOwner() != (Object)(object)player)
		{
			Networking.SetOwner(player.field_Private_VRCPlayerApi_0, gameObject);
		}
	}

	public static Player GetOwner(this GameObject gameObject)
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		Player current;
		do
		{
			if (enumerator.MoveNext())
			{
				current = enumerator.Current;
				continue;
			}
			return null;
		}
		while (!current.field_Private_VRCPlayerApi_0.IsOwner(gameObject));
		return current;
	}

	public static bool IsLocalOwner(this GameObject gameObject)
	{
		return Networking.IsOwner(VRCPlayer.field_Internal_Static_VRCPlayer_0.field_Private_VRCPlayerApi_0, gameObject);
	}

	public static VRCPlayer GetOwnerVRCPlayer(this GameObject gameObject)
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		Player current;
		do
		{
			if (enumerator.MoveNext())
			{
				current = enumerator.Current;
				continue;
			}
			return null;
		}
		while (!Networking.IsOwner(current.field_Private_VRCPlayerApi_0, gameObject));
		return current._vrcplayer;
	}

	public static Player GetOwnerPlayer(this GameObject gameObject)
	{
		Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Player current = enumerator.Current;
			if (Networking.IsOwner(current.field_Private_VRCPlayerApi_0, gameObject))
			{
				return current;
			}
		}
		return null;
	}

	public static bool IsOwnerOf(this Player player, GameObject gameObject)
	{
		return Networking.IsOwner(player.field_Private_VRCPlayerApi_0, gameObject);
	}

	public static bool IsOwnerOf(this VRCPlayer vrcPlayer, GameObject gameObject)
	{
		return Networking.IsOwner(vrcPlayer.field_Private_VRCPlayerApi_0, gameObject);
	}

	public static List<PortalInternal> FindPortals()
	{
		return ((IEnumerable<PortalInternal>)Resources.FindObjectsOfTypeAll<PortalInternal>()).ToList();
	}

	public static void FixNearClipping()
	{
		try
		{
			VRCVrCamera field_Private_Static_VRCVrCamera_ = VRCVrCamera.field_Private_Static_VRCVrCamera_0;
			UserCameraController field_Public_Static_UserCameraController_ = UserCameraController.field_Public_Static_UserCameraController_0;
			if ((Object)(object)field_Public_Static_UserCameraController_ != (Object)null && (Object)(object)((Component)field_Public_Static_UserCameraController_.K_field_Internal_UserCameraIndicator_0()).GetComponent<Camera>() != (Object)null)
			{
				((Component)field_Public_Static_UserCameraController_.K_field_Internal_UserCameraIndicator_0()).GetComponent<Camera>().nearClipPlane = 0.01f;
			}
			if ((Object)(object)field_Private_Static_VRCVrCamera_ != (Object)null)
			{
				field_Private_Static_VRCVrCamera_.field_Public_Camera_0.nearClipPlane = 0.02f;
			}
		}
		catch
		{
		}
	}

	private unsafe static Object BoxInt(int v)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<int>.NativeClassPtr, (IntPtr)(&v)));
	}

	private unsafe static Object BoxFloat(float v)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<float>.NativeClassPtr, (IntPtr)(&v)));
	}

	public static PortalInternal SpawnPortal(string worldId, string instanceId, int playerCount, Vector3 position, Quaternion rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Networking.Instantiate((VrcBroadcastType)0, "Portals/PortalInternalDynamic", position, rotation);
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Warning("[Karma] SpawnPortal: Networking.Instantiate returned null (prefab/delegate unavailable)");
			return null;
		}
		Networking.RPC((Destination)7, val, "ConfigurePortal", Il2CppReferenceArray<Object>.op_Implicit(new Object[3]
		{
			Object.op_Implicit(worldId),
			Object.op_Implicit(instanceId),
			BoxInt(playerCount)
		}));
		return val.GetComponent<PortalInternal>();
	}

	public static PortalInternal SpawnPortal(this ApiWorldInstance instance, string instanceId, int playerCount, Vector3 position, Quaternion rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Networking.Instantiate((VrcBroadcastType)0, "Portals/PortalInternalDynamic", position, rotation);
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Warning("[Karma] SpawnPortal: Networking.Instantiate returned null (prefab/delegate unavailable)");
			return null;
		}
		Networking.RPC((Destination)7, val, "ConfigurePortal", Il2CppReferenceArray<Object>.op_Implicit(new Object[3]
		{
			Object.op_Implicit(((ApiModel)instance).id),
			Object.op_Implicit(instanceId),
			BoxInt(playerCount)
		}));
		return val.GetComponent<PortalInternal>();
	}

	public static void SetPortalTimer(this PortalInternal portal, float seconds)
	{
		Object val = BoxFloat(30f - seconds);
		Networking.RPC((Destination)7, ((Component)portal).gameObject, "SetTimerRPC", Il2CppReferenceArray<Object>.op_Implicit(new Object[1] { val }));
	}
}
