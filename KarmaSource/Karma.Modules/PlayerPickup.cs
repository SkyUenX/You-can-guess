using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDKBase;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Modules;

internal static class PlayerPickup
{
	public static bool Enabled;

	public static float GrabRadius = 0.5f;

	public static float FollowSpeed = 14f;

	private static bool _wasEnabled;

	private static bool _isHeld;

	private static VRCPlayerApi _grabber;

	private static HumanBodyBones _grabberHand;

	private static CharacterController _cc;

	private static Collider _col;

	private static float _savedGravity = 1f;

	private static readonly HumanBodyBones[] _hands = new HumanBodyBones[2]
	{
		(HumanBodyBones)17,
		(HumanBodyBones)18
	};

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
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled)
		{
			if (_wasEnabled)
			{
				Release();
			}
			_wasEnabled = false;
			return;
		}
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if (!IsNativeValid((Object)(object)field_Internal_Static_VRCPlayer_) || Networking.LocalPlayer == null)
		{
			return;
		}
		_wasEnabled = true;
		if (_isHeld)
		{
			Vector3 bonePosition;
			try
			{
				bonePosition = _grabber.GetBonePosition(_grabberHand);
			}
			catch
			{
				Release();
				return;
			}
			if (bonePosition == Vector3.zero)
			{
				Release();
				return;
			}
			if (ShouldRelease(bonePosition))
			{
				MelonLogger.Msg("[KarmaPlayerPickup] Grabber relaxed arm, releasing.");
				Release();
				return;
			}
			try
			{
				Networking.LocalPlayer.SetVelocity(Vector3.zero);
			}
			catch
			{
			}
			((Component)field_Internal_Static_VRCPlayer_).transform.position = Vector3.Lerp(((Component)field_Internal_Static_VRCPlayer_).transform.position, bonePosition - Vector3.up * 0.8f, Time.deltaTime * FollowSpeed);
			return;
		}
		PlayerManager val = PlayerManager.Method_Private_Static_get_PlayerManager_0();
		List<Player> val2 = ((val != null) ? val.field_Private_List_1_Player_0 : null);
		if (val2 == null)
		{
			return;
		}
		Vector3 val3 = ((Component)field_Internal_Static_VRCPlayer_).transform.position + Vector3.up * 0.8f;
		Enumerator<Player> enumerator = val2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Player current = enumerator.Current;
			if ((Object)(object)current == (Object)null)
			{
				continue;
			}
			VRCPlayerApi field_Private_VRCPlayerApi_;
			try
			{
				field_Private_VRCPlayerApi_ = current.field_Private_VRCPlayerApi_0;
			}
			catch
			{
				continue;
			}
			if (field_Private_VRCPlayerApi_ == null || field_Private_VRCPlayerApi_.isLocal)
			{
				continue;
			}
			HumanBodyBones[] hands = _hands;
			foreach (HumanBodyBones val4 in hands)
			{
				Vector3 bonePosition2;
				try
				{
					bonePosition2 = field_Private_VRCPlayerApi_.GetBonePosition(val4);
				}
				catch
				{
					continue;
				}
				if (!(bonePosition2 == Vector3.zero) && Vector3.Distance(val3, bonePosition2) < GrabRadius)
				{
					_grabber = field_Private_VRCPlayerApi_;
					_grabberHand = val4;
					_isHeld = true;
					try
					{
						_savedGravity = Networking.LocalPlayer.GetGravityStrength();
					}
					catch
					{
						_savedGravity = 1f;
					}
					if ((Object)(object)_cc == (Object)null)
					{
						_cc = ((Component)field_Internal_Static_VRCPlayer_).GetComponent<CharacterController>();
					}
					if ((Object)(object)_col == (Object)null)
					{
						_col = ((Component)field_Internal_Static_VRCPlayer_).GetComponent<Collider>();
					}
					SetCC(v: false);
					SetCol(v: false);
					try
					{
						Networking.LocalPlayer.SetGravityStrength(0f);
					}
					catch
					{
					}
					try
					{
						Networking.LocalPlayer.SetVelocity(Vector3.zero);
					}
					catch
					{
					}
					MelonLogger.Msg("[KarmaPlayerPickup] Someone grabbed you!");
					return;
				}
			}
		}
	}

	private static bool ShouldRelease(Vector3 handPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Vector3 bonePosition;
		try
		{
			bonePosition = _grabber.GetBonePosition((HumanBodyBones)0);
		}
		catch
		{
			return false;
		}
		if (bonePosition == Vector3.zero)
		{
			return false;
		}
		float num = Vector3.Distance(handPos, bonePosition);
		if (num < 0.3f)
		{
			return true;
		}
		Vector3 val = Vector3.zero;
		try
		{
			val = _grabber.GetBonePosition((HumanBodyBones)8);
		}
		catch
		{
		}
		if (val == Vector3.zero)
		{
			val = bonePosition + Vector3.up * 0.3f;
		}
		if (handPos.y < val.y && num < 0.45f)
		{
			return true;
		}
		return false;
	}

	private static void Release()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (_isHeld)
		{
			SetCC(v: true);
			SetCol(v: true);
			try
			{
				Networking.LocalPlayer.SetGravityStrength(_savedGravity);
			}
			catch
			{
			}
			try
			{
				Networking.LocalPlayer.SetVelocity(Vector3.zero);
			}
			catch
			{
			}
		}
		_isHeld = false;
		_grabber = null;
	}

	private static void SetCC(bool v)
	{
		if ((Object)(object)_cc == (Object)null)
		{
			return;
		}
		try
		{
			((Collider)_cc).enabled = v;
		}
		catch
		{
			_cc = null;
		}
	}

	private static void SetCol(bool v)
	{
		if ((Object)(object)_col == (Object)null)
		{
			return;
		}
		try
		{
			_col.enabled = v;
		}
		catch
		{
			_col = null;
		}
	}

	public static void Cleanup()
	{
		Release();
		_cc = null;
		_col = null;
	}

	public static void OnSceneLoaded()
	{
		Cleanup();
	}
}
