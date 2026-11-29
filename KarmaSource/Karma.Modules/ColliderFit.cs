using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Karma.Core;
using UnityEngine;

namespace Karma.Modules;

internal static class ColliderFit
{
	private static bool _wasEnabled;

	private static float _savedHeight;

	private static float _savedRadius;

	private static Vector3 _savedCenter;

	private static float _lastSetHeight;

	private static bool IsNativeValid(Object obj)
	{
		try
		{
			return obj != (Object)null && ((Il2CppObjectBase)obj).Pointer != IntPtr.Zero;
		}
		catch
		{
			return false;
		}
	}

	public static void Update()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.ColliderFit)
		{
			if (_wasEnabled)
			{
				Restore();
			}
			_wasEnabled = false;
			return;
		}
		try
		{
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			if (!IsNativeValid((Object)(object)field_Internal_Static_VRCPlayer_))
			{
				return;
			}
			CharacterController component = ((Component)field_Internal_Static_VRCPlayer_).GetComponent<CharacterController>();
			if (!IsNativeValid((Object)(object)component))
			{
				return;
			}
			if (!_wasEnabled)
			{
				_savedHeight = component.height;
				_savedRadius = component.radius;
				_savedCenter = component.center;
				_wasEnabled = true;
				_lastSetHeight = 0f;
			}
			float avatarHeight = GetAvatarHeight(field_Internal_Static_VRCPlayer_);
			if (!(avatarHeight <= 0.05f) && !float.IsNaN(avatarHeight) && !float.IsInfinity(avatarHeight) && !(Mathf.Abs(avatarHeight - _lastSetHeight) < 0.01f))
			{
				CharacterController component2 = ((Component)field_Internal_Static_VRCPlayer_).GetComponent<CharacterController>();
				if (IsNativeValid((Object)(object)component2))
				{
					_lastSetHeight = avatarHeight;
					component2.height = avatarHeight;
					component2.radius = Mathf.Min(avatarHeight * 0.25f, 0.4f);
					component2.center = new Vector3(0f, avatarHeight * 0.5f, 0f);
				}
			}
		}
		catch
		{
		}
	}

	private static float GetAvatarHeight(VRCPlayer me)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			VRCAvatarManager val = me.Method_Public_get_VRCAvatarManager_0();
			GameObject val2 = ((val != null) ? val.Method_Public_get_GameObject_0() : null);
			if (!IsNativeValid((Object)(object)val2))
			{
				return 0f;
			}
			if (!val2.activeInHierarchy)
			{
				return 0f;
			}
			Animator component = val2.GetComponent<Animator>();
			if (!IsNativeValid((Object)(object)component))
			{
				return 0f;
			}
			if (!component.isHuman)
			{
				return 0f;
			}
			Transform boneTransform = component.GetBoneTransform((HumanBodyBones)10);
			if (!IsNativeValid((Object)(object)boneTransform))
			{
				return 0f;
			}
			if (!((Component)boneTransform).gameObject.activeInHierarchy)
			{
				return 0f;
			}
			float num = boneTransform.position.y - ((Component)me).transform.position.y;
			if (float.IsNaN(num) || float.IsInfinity(num))
			{
				return 0f;
			}
			return Mathf.Max(num + 0.1f, 0.1f);
		}
		catch
		{
			return 0f;
		}
	}

	private static void Restore()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			if (IsNativeValid((Object)(object)field_Internal_Static_VRCPlayer_))
			{
				CharacterController component = ((Component)field_Internal_Static_VRCPlayer_).GetComponent<CharacterController>();
				if (IsNativeValid((Object)(object)component))
				{
					component.height = _savedHeight;
					component.radius = _savedRadius;
					component.center = _savedCenter;
				}
			}
		}
		catch
		{
		}
	}

	public static void OnSceneLoaded()
	{
		_wasEnabled = false;
		_lastSetHeight = 0f;
	}
}
