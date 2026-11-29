using Il2Cpp;
using Il2CppRealisticEyeMovements;
using Il2CppRootMotion.FinalIK;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal class PlayerGeneral
{
	public static MenuPage Page;

	internal static GameObject Clone;

	public static GameObject Mirror;

	private static Shader ResolveMirrorShader()
	{
		string[] array = new string[3] { "FX/MirrorReflection", "VRChat/Mirror", "Hidden/MirrorReflection" };
		for (int i = 0; i < array.Length; i++)
		{
			Shader val = Shader.Find(array[i]);
			if ((Object)(object)val != (Object)null)
			{
				MelonLogger.Msg("[Karma] mirror shader: " + ((Object)val).name);
				return val;
			}
		}
		Shader val2 = null;
		foreach (Shader item in Resources.FindObjectsOfTypeAll<Shader>())
		{
			if ((Object)(object)item == (Object)null)
			{
				continue;
			}
			string name = ((Object)item).name;
			if (!string.IsNullOrEmpty(name))
			{
				string text = name.ToLowerInvariant();
				if (text == "fx/mirrorreflection")
				{
					MelonLogger.Msg("[Karma] mirror shader (scan): " + name);
					return item;
				}
				if ((Object)(object)val2 == (Object)null && text.Contains("mirror") && !text.Contains("chatbubble"))
				{
					val2 = item;
				}
			}
		}
		if ((Object)(object)val2 != (Object)null)
		{
			MelonLogger.Msg("[Karma] mirror shader (scan, fuzzy): " + ((Object)val2).name);
		}
		else
		{
			MelonLogger.Warning("[Karma] no mirror shader found; mirror will show its base colour, not a reflection");
		}
		return val2;
	}

	public static void Initialize()
	{
		Page = new MenuPage("Player General");
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddToggleButton("Invisibility", () =>
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Config.Invisibility = true;
				Clone = Object.Instantiate<GameObject>(VRCPlayer.field_Internal_Static_VRCPlayer_0.Method_Public_get_VRCAvatarManager_0().Method_Public_get_GameObject_0(), (Transform)null, true);
				((Object)Clone).name = "[Karma] Clone";
				try
				{
					((Behaviour)Clone.GetComponent<FullBodyBipedIK>()).enabled = false;
				}
				catch
				{
				}
				try
				{
					((Behaviour)Clone.GetComponent<LimbIK>()).enabled = false;
				}
				catch
				{
				}
				try
				{
					((Behaviour)Clone.GetComponent<VRIK>()).enabled = false;
				}
				catch
				{
				}
				try
				{
					((Behaviour)Clone.GetComponent<LookTargetController>()).enabled = false;
				}
				catch
				{
				}
				Clone.transform.position = ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.position;
				Clone.transform.rotation = ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform.rotation;
				Animator component = Clone.GetComponent<Animator>();
				if ((Object)(object)component != (Object)null && component.isHuman)
				{
					Transform boneTransform = component.GetBoneTransform((HumanBodyBones)10);
					if ((Object)(object)boneTransform != (Object)null)
					{
						boneTransform.localScale = Vector3.one;
					}
				}
				if ((Object)(object)component != (Object)null)
				{
					((Behaviour)component).enabled = false;
				}
			}
			catch
			{
			}
		}, () =>
		{
			Config.Invisibility = false;
			if ((Object)(object)Clone != (Object)null)
			{
				Object.Destroy((Object)(object)Clone);
			}
		}, "Ability to move without being seen.\nWill freeze your player's position from peoples point of view.");
		buttonCategory.AddToggleButton("Clipping\nDistance Fix", () =>
		{
			Config.ClippingFix = true;
			WorldUtils.FixNearClipping();
		}, () =>
		{
			Config.ClippingFix = false;
		}, "Fixes clipping distance in some worlds", saveInConfig: true);
		buttonCategory.AddToggleButton("Avatars\nDistance", () =>
		{
			Config.AvatarsDistance = true;
		}, () =>
		{
			Config.AvatarsDistance = false;
			Enumerator<Player> enumerator = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.GetEnumerator();
			while (enumerator.MoveNext())
			{
				((Component)enumerator.Current.GetAvatarManager()).gameObject.SetActive(true);
			}
		}, "Avatars will disapear from a distance", saveInConfig: true);
		buttonCategory.AddSlider("Avatar\nDistance", "How far away (metres) other avatars stay visible when Avatars Distance is on. Lower hides more and gives more FPS.", (float v) =>
		{
			Config.AvatarDistanceMeters = v;
		}, 5f, 100f, Config.AvatarDistanceMeters, floor: true, percent: false);
		buttonCategory.AddToggleButton("Mirror", () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			Vector3 position = ((Component)field_Internal_Static_VRCPlayer_).transform.position + ((Component)field_Internal_Static_VRCPlayer_).transform.forward;
			position.y += 1.4705882f;
			Mirror = GameObject.CreatePrimitive((PrimitiveType)5);
			Mirror.transform.position = position;
			Mirror.transform.rotation = ((Component)field_Internal_Static_VRCPlayer_).transform.rotation;
			Mirror.transform.localScale = new Vector3(3f, 2f, 1f);
			((Object)Mirror).name = "Custom Mirror";
			MeshRenderer component = Mirror.GetComponent<MeshRenderer>();
			Shader val = ResolveMirrorShader();
			((Renderer)component).material = new Material(((Object)(object)val != (Object)null) ? val : Shader.Find("Standard"));
			VRCMirrorReflection val2 = Mirror.AddComponent<VRCMirrorReflection>();
			LayerMask reflectLayers = default;
			reflectLayers.value = 263680;
			((VRC_MirrorReflection)val2).m_ReflectLayers = reflectLayers;
			Mirror.AddComponent<VRCPickup>();
			((VRC_Pickup)Mirror.GetComponent<VRCPickup>()).proximity = 0.3f;
			((VRC_Pickup)Mirror.GetComponent<VRCPickup>()).pickupable = true;
			((VRC_Pickup)Mirror.GetComponent<VRCPickup>()).allowManipulationWhenEquipped = false;
			Mirror.AddComponent<Rigidbody>();
			Mirror.GetComponent<Rigidbody>().useGravity = false;
			Mirror.GetComponent<Rigidbody>().isKinematic = true;
			Object.Destroy((Object)(object)Mirror.GetComponent<Collider>());
			Mirror.AddComponent<BoxCollider>().size = new Vector3(1f, 1f, 0.05f);
			((Collider)Mirror.GetComponent<BoxCollider>()).isTrigger = true;
		}, () =>
		{
			if ((Object)(object)Mirror != (Object)null)
			{
				Object.Destroy((Object)(object)Mirror);
				Mirror = null;
			}
		}, "Spawn a mirror locally");
		buttonCategory.AddSingleButton("Change\nAvatar\nBy ID", () =>
		{
			QuickMenuExtensions.InputText("Karma", "Enter the avatar id", (string ID) =>
			{
				AvatarExtensions.ChangeAvatar(ID);
			});
		}, "Change your avatar using an id");
	}
}
