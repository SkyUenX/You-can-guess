using System.Collections;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.Modules;
using MelonLoader;
using UnityEngine;

namespace Karma.Menus;

internal class PhotonMovements
{
	public static MenuPage Page;

	public static bool HipsFocus = true;

	public static bool HandsControl = true;

	public static string PhotonFollowType = "Stop";

	public static List<GameObject> AllSpheres = new List<GameObject>();

	public static void Initialize()
	{
		Page = new MenuPage("Photon Movements");
		ButtonCategory buttonCategory = Page.AddCategory("Types");
		buttonCategory.AddSingleButton("Orbit", () =>
		{
			PhotonBots.Send("Movements>Orbit");
			if (AllSpheres.Count != 0)
			{
				foreach (GameObject allSphere in AllSpheres)
				{
					Object.Destroy((Object)(object)allSphere);
				}
			}
			PhotonFollowType = "Orbit";
		}, "Orbit");
		buttonCategory.AddSingleButton("Hold", () =>
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected Obj, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Expected Obj, but got Unknown
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			if (AllSpheres.Count != 0)
			{
				foreach (GameObject allSphere2 in AllSpheres)
				{
					Object.Destroy((Object)(object)allSphere2);
				}
				AllSpheres.Clear();
			}
			for (int i = 0; i < 3; i++)
			{
				GameObject val = new GameObject($"Pickup{i + 1}");
				val.AddComponent<MeshFilter>();
				val.AddComponent<MeshRenderer>();
				val.AddComponent<VRCPickup>();
				val.AddComponent<SphereCollider>();
				val.AddComponent<Rigidbody>();
				MeshFilter component = val.GetComponent<MeshFilter>();
				MeshRenderer component2 = val.GetComponent<MeshRenderer>();
				VRCPickup component3 = val.GetComponent<VRCPickup>();
				Rigidbody component4 = val.GetComponent<Rigidbody>();
				foreach (Mesh item in Resources.FindObjectsOfTypeAll<Mesh>())
				{
					if (((Object)item).name == "Sphere")
					{
						component.mesh = item;
					}
				}
				component4.mass = 0f;
				component4.drag = 0f;
				component4.isKinematic = true;
				component4.angularDrag = 0f;
				Material val2 = new Material(Shader.Find("Standard"));
				val2.color = Color.red;
				((Renderer)component2).material = val2;
				((VRC_Pickup)component3).pickupable = true;
				((VRC_Pickup)component3).AutoHold = (AutoHoldMode)1;
				val.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
				val.transform.position = new Vector3(((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.x, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.y + 1f, ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position.z);
				AllSpheres.Add(val);
			}
			MelonCoroutines.Start(Positions());
			PhotonBots.Send("Movements>Pickup");
		}, "Orbit");
		buttonCategory.AddSingleButton("Stop", () =>
		{
			PhotonBots.Send("Movements>Stop");
			if (AllSpheres.Count != 0)
			{
				foreach (GameObject allSphere3 in AllSpheres)
				{
					Object.Destroy((Object)(object)allSphere3);
				}
			}
			PhotonFollowType = "Stop";
		}, "Stop");
		Page.AddToggleButton("Hand Controls", () =>
		{
			HandsControl = true;
			MelonCoroutines.Start(Loop());
		}, () =>
		{
			HandsControl = false;
		}, "");
		Page.AddToggleButton("Focus Hips", () =>
		{
			HipsFocus = true;
			PhotonBots.Send("FocusHips>true");
			MelonCoroutines.Start(Loop2());
		}, () =>
		{
			HipsFocus = false;
			PhotonBots.Send("YPos>0");
			PhotonBots.Send("FocusHips>false");
		}, "", saveInConfig: true);
		Page.AddSlider("Speed", "Orbit speed", (float Value) =>
		{
			PhotonBots.Send($"SetSpeed>{Value}");
		}, 0f, 3f, 0.15f, floor: false, percent: false);
		Page.AddSlider("Distance", "Orbit distance", (float Value) =>
		{
			PhotonBots.Send($"SetDistance>{Value}");
		}, 0f, 10f, 0.75f, floor: false, percent: false);
		static IEnumerator Loop()
		{
			while (HandsControl)
			{
				try
				{
					if (Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0))
					{
						float value = Vector3.Distance(VRCPlayer.field_Internal_Static_VRCPlayer_0.field_Private_VRCPlayerApi_0.GetBonePosition((HumanBodyBones)17), VRCPlayer.field_Internal_Static_VRCPlayer_0.field_Private_VRCPlayerApi_0.GetBonePosition((HumanBodyBones)18));
						PhotonBots.Send($"HandsDistance>{value}");
					}
				}
				catch
				{
				}
				yield return (object)new WaitForSeconds(0.05f);
			}
		}
		static IEnumerator Loop2()
		{
			while (HipsFocus)
			{
				yield return (object)new WaitForSeconds(0.1f);
				if ((Object)(object)PhotonBots.Target == (Object)null)
				{
					yield return null;
				}
				try
				{
					PhotonBots.Send($"YPos>{PhotonBots.Target.field_Private_VRCPlayerApi_0.GetBonePosition((HumanBodyBones)0).y}");
				}
				catch
				{
				}
			}
		}
		static IEnumerator Positions()
		{
			PhotonFollowType = "Pickup";
			while (PhotonFollowType == "Pickup")
			{
				yield return (object)new WaitForSeconds(0.2f);
				if (Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0))
				{
					try
					{
						if (AllSpheres != null && AllSpheres.Count > 0)
						{
							foreach (GameObject allSphere4 in AllSpheres)
							{
								PhotonBots.Send($"{((Object)allSphere4).name}>{allSphere4.transform.position.x},{allSphere4.transform.position.y},{allSphere4.transform.position.z}");
							}
						}
					}
					catch
					{
					}
				}
			}
		}
	}
}
