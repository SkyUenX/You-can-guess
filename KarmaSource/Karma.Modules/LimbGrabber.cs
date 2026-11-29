using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDKBase;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Modules;

internal static class LimbGrabber
{
	private class GrabState
	{
		public VRCPlayerApi Grabber;

		public HumanBodyBones GrabberHand;

		public Vector3 CurrentPos;
	}

	public static bool Enabled;

	public static float GrabRadius = 0.3f;

	public static float LerpSpeed = 12f;

	private static readonly HumanBodyBones[] _limbs;

	private static readonly HumanBodyBones[] _remoteHands;

	private static readonly Dictionary<HumanBodyBones, GrabState> _grabbed;

	private static Animator _avatarAnimator;

	private static GameObject _avatarObj;

	private static bool _wasEnabled;

	private static bool _lateUpdateOk;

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
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		_lateUpdateOk = false;
		if (!Enabled)
		{
			if (_wasEnabled)
			{
				Cleanup();
			}
			_wasEnabled = false;
			return;
		}
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if (!IsNativeValid((Object)(object)field_Internal_Static_VRCPlayer_))
		{
			return;
		}
		VRCAvatarManager val = field_Internal_Static_VRCPlayer_.Method_Public_get_VRCAvatarManager_0();
		GameObject val2 = ((val != null) ? val.Method_Public_get_GameObject_0() : null);
		if (!IsNativeValid((Object)(object)val2))
		{
			Cleanup();
			return;
		}
		if ((Object)(object)_avatarObj == (Object)null || ((Il2CppObjectBase)_avatarObj).Pointer != ((Il2CppObjectBase)val2).Pointer)
		{
			Cleanup();
			_avatarObj = val2;
			try
			{
				_avatarAnimator = val2.GetComponent<Animator>();
			}
			catch
			{
				_avatarObj = null;
				return;
			}
			if ((Object)(object)_avatarAnimator == (Object)null || !_avatarAnimator.isHuman)
			{
				_avatarObj = null;
				_avatarAnimator = null;
				return;
			}
		}
		if (!IsNativeValid((Object)(object)_avatarAnimator))
		{
			Cleanup();
			return;
		}
		try
		{
			if (!_avatarAnimator.isHuman)
			{
				Cleanup();
				return;
			}
		}
		catch
		{
			Cleanup();
			return;
		}
		_wasEnabled = true;
		PlayerManager val3 = PlayerManager.Method_Private_Static_get_PlayerManager_0();
		List<Player> val4 = ((val3 != null) ? val3.field_Private_List_1_Player_0 : null);
		if (val4 == null)
		{
			return;
		}
		List<HumanBodyBones> list = new List<HumanBodyBones>();
		HumanBodyBones[] limbs = _limbs;
		foreach (HumanBodyBones val5 in limbs)
		{
			Transform val6 = null;
			try
			{
				val6 = _avatarAnimator.GetBoneTransform(val5);
			}
			catch
			{
				continue;
			}
			if (!IsNativeValid((Object)(object)val6))
			{
				continue;
			}
			if (_grabbed.TryGetValue(val5, out var value))
			{
				Vector3 bonePosition;
				try
				{
					bonePosition = value.Grabber.GetBonePosition(value.GrabberHand);
				}
				catch
				{
					list.Add(val5);
					continue;
				}
				if (bonePosition == Vector3.zero)
				{
					list.Add(val5);
					continue;
				}
				Vector3 val7;
				try
				{
					val7 = value.Grabber.GetBonePosition((HumanBodyBones)0);
				}
				catch
				{
					val7 = Vector3.zero;
				}
				if (val7 != Vector3.zero)
				{
					float num = Vector3.Distance(bonePosition, val7);
					if (num < 0.3f)
					{
						list.Add(val5);
						continue;
					}
					Vector3 val8;
					try
					{
						val8 = value.Grabber.GetBonePosition((HumanBodyBones)8);
					}
					catch
					{
						val8 = Vector3.zero;
					}
					if (val8 == Vector3.zero)
					{
						val8 = val7 + Vector3.up * 0.3f;
					}
					if (bonePosition.y < val8.y && num < 0.45f)
					{
						list.Add(val5);
						continue;
					}
				}
				float num2 = Mathf.Clamp01(Time.deltaTime * LerpSpeed);
				value.CurrentPos = Vector3.Lerp(value.CurrentPos, bonePosition, num2);
				continue;
			}
			Enumerator<Player> enumerator = val4.GetEnumerator();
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
				HumanBodyBones[] remoteHands = _remoteHands;
				foreach (HumanBodyBones val9 in remoteHands)
				{
					Vector3 bonePosition2;
					try
					{
						bonePosition2 = field_Private_VRCPlayerApi_.GetBonePosition(val9);
					}
					catch
					{
						continue;
					}
					if (!(bonePosition2 == Vector3.zero) && Vector3.Distance(val6.position, bonePosition2) < GrabRadius)
					{
						_grabbed[val5] = new GrabState
						{
							Grabber = field_Private_VRCPlayerApi_,
							GrabberHand = val9,
							CurrentPos = val6.position
						};
						MelonLogger.Msg($"[KarmaLimbGrabber] {val5} grabbed!");
						break;
					}
				}
				if (_grabbed.ContainsKey(val5))
				{
					break;
				}
			}
		}
		foreach (HumanBodyBones item in list)
		{
			_grabbed.Remove(item);
		}
		if (_grabbed.Count > 0)
		{
			_lateUpdateOk = true;
		}
	}

	public static void LateUpdate()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (!_lateUpdateOk || _grabbed.Count == 0)
		{
			return;
		}
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if (!IsNativeValid((Object)(object)field_Internal_Static_VRCPlayer_))
		{
			return;
		}
		VRCAvatarManager val = field_Internal_Static_VRCPlayer_.Method_Public_get_VRCAvatarManager_0();
		GameObject val2;
		try
		{
			val2 = ((val != null) ? val.Method_Public_get_GameObject_0() : null);
		}
		catch
		{
			return;
		}
		if (!IsNativeValid((Object)(object)val2) || (Object)(object)_avatarObj == (Object)null || ((Il2CppObjectBase)_avatarObj).Pointer != ((Il2CppObjectBase)val2).Pointer || !IsNativeValid((Object)(object)_avatarAnimator))
		{
			return;
		}
		try
		{
			if (!val2.activeInHierarchy)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		Animator component;
		try
		{
			component = val2.GetComponent<Animator>();
		}
		catch
		{
			return;
		}
		if (!IsNativeValid((Object)(object)component) || ((Il2CppObjectBase)component).Pointer != ((Il2CppObjectBase)_avatarAnimator).Pointer)
		{
			return;
		}
		try
		{
			if (!component.isHuman)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		foreach (KeyValuePair<HumanBodyBones, GrabState> item in _grabbed)
		{
			Transform val3 = null;
			try
			{
				val3 = component.GetBoneTransform(item.Key);
			}
			catch
			{
				continue;
			}
			if (!IsNativeValid((Object)(object)val3))
			{
				continue;
			}
			try
			{
				if (!((Component)val3).gameObject.activeInHierarchy)
				{
					continue;
				}
			}
			catch
			{
				continue;
			}
			try
			{
				val3.position = item.Value.CurrentPos;
			}
			catch
			{
			}
		}
	}

	public static void Cleanup()
	{
		_grabbed.Clear();
		_avatarAnimator = null;
		_avatarObj = null;
		_lateUpdateOk = false;
	}

	public static void OnSceneLoaded()
	{
		Cleanup();
	}

	static LimbGrabber()
	{
		HumanBodyBones[] array = new HumanBodyBones[8];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.EDFCAB09F6C30C5A04ACFE2DBBDCB5E00DEE4CFB1FC846FE9B219A451AA4DC4F));
		_limbs = array;
		_remoteHands = new HumanBodyBones[2]
		{
			(HumanBodyBones)17,
			(HumanBodyBones)18
		};
		_grabbed = new Dictionary<HumanBodyBones, GrabState>();
	}
}
