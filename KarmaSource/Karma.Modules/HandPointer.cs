using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppVRC.SDKBase;
using Karma.ColorApi;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal static class HandPointer
{
	private enum FingerPart
	{
		Thumb,
		Middle,
		Ring,
		Little
	}

	public static bool Enabled;

	public static float LerpSpeed = 14f;

	public static bool UseLeftHand;

	public static bool PointFinger = true;

	public static bool ShowLine = true;

	public static bool Follow;

	public static float FollowSpeed = 1.2f;

	public static float FollowDistance = 1.5f;

	public static float FollowAimSpeed = 3f;

	public static float FaceSpeed = 4f;

	private static bool _following;

	private static VRCPlayer _target;

	private static Animator _avatarAnimator;

	private static GameObject _avatarObj;

	private static bool _wasActive;

	private static bool _lateUpdateOk;

	private static Vector3 _aimBlend;

	private static bool _haveBlend;

	private static LineRenderer _line;

	private static Material _lineMat;

	private static readonly float[] FingerCurl = new float[3] { 50f, 62f, 45f };

	private static readonly float[] ThumbCurl = new float[3] { 28f, 28f, 22f };

	private static bool Active => Enabled;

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

	public static void SetTarget(VRCPlayer player)
	{
		_target = player;
		string text = "player";
		try
		{
			object obj;
			if (!((Object)(object)player != (Object)null))
			{
				obj = "player";
			}
			else
			{
				VRCPlayerApi val = player.Method_Public_get_VRCPlayerApi_0();
				obj = ((val != null) ? val.displayName : null) ?? "player";
			}
			text = (string)obj;
		}
		catch
		{
		}
		MelonLogger.Msg("[Karma] Hand pointer target: " + text);
	}

	public static void Update()
	{
		_lateUpdateOk = false;
		if (!Active)
		{
			StopFollow();
			if (_wasActive)
			{
				Cleanup();
			}
			_wasActive = false;
			return;
		}
		if (!IsNativeValid((Object)(object)_target))
		{
			StopFollow();
			return;
		}
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if (!IsNativeValid((Object)(object)field_Internal_Static_VRCPlayer_))
		{
			return;
		}
		FollowStep();
		FaceStep(field_Internal_Static_VRCPlayer_);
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
		_wasActive = true;
		_lateUpdateOk = true;
	}

	public static void LateUpdate()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (!_lateUpdateOk || !Active || !IsNativeValid((Object)(object)_target))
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
		if (!IsNativeValid((Object)(object)val2) || (Object)(object)_avatarObj == (Object)null || ((Il2CppObjectBase)_avatarObj).Pointer != ((Il2CppObjectBase)val2).Pointer)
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
		Vector3 val3 = TargetPoint();
		if (!(val3 == Vector3.zero))
		{
			if (Enabled)
			{
				AimArm(component, val3);
			}
			else
			{
				_haveBlend = false;
			}
			if (ShowLine && Enabled)
			{
				DrawLine(component, val3);
			}
			else
			{
				HideLine();
			}
		}
	}

	private static void DrawLine(Animator anim, Vector3 targetPos)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Transform val = null;
		if (Enabled)
		{
			val = Bone(anim, (HumanBodyBones)(UseLeftHand ? 17 : 18));
		}
		if ((Object)(object)val == (Object)null)
		{
			val = Bone(anim, (HumanBodyBones)10);
		}
		if ((Object)(object)val == (Object)null)
		{
			HideLine();
			return;
		}
		try
		{
			if ((Object)(object)_line == (Object)null)
			{
				if ((Object)(object)_lineMat == (Object)null)
				{
					_lineMat = new Material(Shader.Find("Unlit/Color"));
					Material lineMat = _lineMat;
					((Object)lineMat).hideFlags = (HideFlags)(((Object)lineMat).hideFlags | 0x20);
				}
				GameObject val2 = new GameObject("[Karma] HandPointer Line");
				Object.DontDestroyOnLoad((Object)val2);
				_line = val2.AddComponent<LineRenderer>();
				_line.positionCount = 2;
				_line.useWorldSpace = true;
				LineRenderer line = _line;
				float startWidth = (_line.endWidth = 0.01f);
				line.startWidth = startWidth;
				((Renderer)_line).material = _lineMat;
			}
			Color color;
			try
			{
				color = GlowTheme.Current;
			}
			catch
			{
				color = Color.cyan;
			}
			_lineMat.color = color;
			_line.SetPosition(0, val.position);
			_line.SetPosition(1, targetPos);
			if (!((Component)_line).gameObject.activeSelf)
			{
				((Component)_line).gameObject.SetActive(true);
			}
		}
		catch
		{
		}
	}

	private static void HideLine()
	{
		try
		{
			if ((Object)(object)_line != (Object)null && ((Component)_line).gameObject.activeSelf)
			{
				((Component)_line).gameObject.SetActive(false);
			}
		}
		catch
		{
		}
	}

	private static void AimArm(Animator anim, Vector3 targetPos)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		bool useLeftHand = UseLeftHand;
		Transform val = Bone(anim, (HumanBodyBones)(useLeftHand ? 13 : 14));
		Transform val2 = Bone(anim, (HumanBodyBones)(useLeftHand ? 15 : 16));
		Transform val3 = Bone(anim, (HumanBodyBones)(useLeftHand ? 17 : 18));
		if ((Object)(object)val == (Object)null || (Object)(object)val3 == (Object)null)
		{
			return;
		}
		try
		{
			if (!((Component)val).gameObject.activeInHierarchy)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		Vector3 val4 = targetPos - val.position;
		if (val4.sqrMagnitude < 1E-06f)
		{
			return;
		}
		val4.Normalize();
		if (!_haveBlend)
		{
			_aimBlend = val4;
			_haveBlend = true;
		}
		else
		{
			_aimBlend = Vector3.Slerp(_aimBlend, val4, Mathf.Clamp01(Time.deltaTime * (Follow ? FollowAimSpeed : LerpSpeed)));
		}
		try
		{
			if ((Object)(object)val2 != (Object)null)
			{
				Vector3 val5 = val2.position - val.position;
				Vector3 val6 = val3.position - val2.position;
				if (val5.sqrMagnitude > 1E-08f && val6.sqrMagnitude > 1E-08f)
				{
					val2.rotation = Quaternion.FromToRotation(val6, val5) * val2.rotation;
				}
			}
			Vector3 val7 = val3.position - val.position;
			if (val7.sqrMagnitude > 1E-06f)
			{
				val.rotation = Quaternion.FromToRotation(val7, _aimBlend) * val.rotation;
			}
			Transform[] array = new Transform[3]
			{
				Bone(anim, (HumanBodyBones)(useLeftHand ? 27 : 42)),
				Bone(anim, (HumanBodyBones)(useLeftHand ? 28 : 43)),
				Bone(anim, (HumanBodyBones)(useLeftHand ? 29 : 44))
			};
			if ((Object)(object)array[0] != (Object)null && (Object)(object)array[1] != (Object)null)
			{
				Vector3 val8 = array[1].position - array[0].position;
				if ((Object)(object)array[2] != (Object)null)
				{
					Vector3 val9 = array[2].position - array[1].position;
					if (val8.sqrMagnitude > 1E-08f && val9.sqrMagnitude > 1E-08f)
					{
						array[1].rotation = Quaternion.FromToRotation(val9, val8) * array[1].rotation;
					}
				}
				Vector3 val10 = array[1].position - array[0].position;
				Vector3 val11 = targetPos - array[0].position;
				if (val10.sqrMagnitude > 1E-08f && val11.sqrMagnitude > 1E-06f)
				{
					val3.rotation = Quaternion.FromToRotation(val10, val11) * val3.rotation;
				}
			}
		}
		catch
		{
		}
		if (PointFinger)
		{
			PoseFingers(anim);
		}
	}

	private static Transform Bone(Animator anim, HumanBodyBones b)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Transform val = null;
		try
		{
			val = anim.GetBoneTransform(b);
		}
		catch
		{
			return null;
		}
		if (!IsNativeValid((Object)(object)val))
		{
			return null;
		}
		return val;
	}

	private static void PoseFingers(Animator anim)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		bool useLeftHand = UseLeftHand;
		Transform val = Bone(anim, (HumanBodyBones)(useLeftHand ? 17 : 18));
		Transform val2 = Bone(anim, (HumanBodyBones)(useLeftHand ? 27 : 42));
		Transform val3 = Bone(anim, (HumanBodyBones)(useLeftHand ? 36 : 51));
		if (!((Object)(object)val == (Object)null) && !((Object)(object)val2 == (Object)null) && !((Object)(object)val3 == (Object)null))
		{
			Vector3 palmN = Vector3.Cross(val2.position - val.position, val3.position - val.position);
			if (!(palmN.sqrMagnitude < 1E-08f))
			{
				palmN.Normalize();
				float sign = CurlSign(anim, useLeftHand, palmN, val.position);
				CurlFinger(anim, useLeftHand, FingerPart.Middle, palmN, sign, FingerCurl);
				CurlFinger(anim, useLeftHand, FingerPart.Ring, palmN, sign, FingerCurl);
				CurlFinger(anim, useLeftHand, FingerPart.Little, palmN, sign, FingerCurl);
				CurlFinger(anim, useLeftHand, FingerPart.Thumb, palmN, sign, ThumbCurl);
			}
		}
	}

	private static void FingerBones(Animator anim, bool left, FingerPart f, Transform[] outJoints)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		HumanBodyBones b;
		HumanBodyBones b2;
		HumanBodyBones b3;
		switch (f)
		{
		case FingerPart.Thumb:
			b = (HumanBodyBones)(left ? 24 : 39);
			b2 = (HumanBodyBones)(left ? 25 : 40);
			b3 = (HumanBodyBones)(left ? 26 : 41);
			break;
		case FingerPart.Ring:
			b = (HumanBodyBones)(left ? 33 : 48);
			b2 = (HumanBodyBones)(left ? 34 : 49);
			b3 = (HumanBodyBones)(left ? 35 : 50);
			break;
		case FingerPart.Little:
			b = (HumanBodyBones)(left ? 36 : 51);
			b2 = (HumanBodyBones)(left ? 37 : 52);
			b3 = (HumanBodyBones)(left ? 38 : 53);
			break;
		default:
			b = (HumanBodyBones)(left ? 30 : 45);
			b2 = (HumanBodyBones)(left ? 31 : 46);
			b3 = (HumanBodyBones)(left ? 32 : 47);
			break;
		}
		outJoints[0] = Bone(anim, b);
		outJoints[1] = Bone(anim, b2);
		outJoints[2] = Bone(anim, b3);
	}

	private static float CurlSign(Animator anim, bool left, Vector3 palmN, Vector3 wrist)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		Transform[] array = new Transform[3];
		FingerBones(anim, left, FingerPart.Middle, array);
		if ((Object)(object)array[0] == (Object)null)
		{
			return 1f;
		}
		Transform val = (((Object)(object)array[2] != (Object)null) ? array[2] : array[1]);
		if ((Object)(object)val == (Object)null)
		{
			return 1f;
		}
		Vector3 position = array[0].position;
		Vector3 val2 = Vector3.Cross((((Object)(object)array[1] != (Object)null) ? array[1].position : val.position) - position, palmN);
		if (val2.sqrMagnitude < 1E-08f)
		{
			return 1f;
		}
		val2.Normalize();
		Vector3 position2 = val.position;
		Vector3 val3 = position + Quaternion.AngleAxis(FingerCurl[0], val2) * (position2 - position);
		Vector3 val4 = position + Quaternion.AngleAxis(0f - FingerCurl[0], val2) * (position2 - position);
		if (!(Vector3.Distance(val3, wrist) <= Vector3.Distance(val4, wrist)))
		{
			return -1f;
		}
		return 1f;
	}

	private static void CurlFinger(Animator anim, bool left, FingerPart f, Vector3 palmN, float sign, float[] angles)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		Transform[] array = new Transform[3];
		FingerBones(anim, left, f, array);
		for (int i = 0; i < 3; i++)
		{
			Transform val = array[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			Vector3 val2;
			if (i + 1 < 3 && (Object)(object)array[i + 1] != (Object)null)
			{
				val2 = array[i + 1].position - val.position;
			}
			else
			{
				if (i <= 0 || !((Object)(object)array[i - 1] != (Object)null))
				{
					continue;
				}
				val2 = val.position - array[i - 1].position;
			}
			if (val2.sqrMagnitude < 1E-08f)
			{
				continue;
			}
			Vector3 val3 = Vector3.Cross(val2, palmN);
			if (!(val3.sqrMagnitude < 1E-08f))
			{
				val3.Normalize();
				try
				{
					val.rotation = Quaternion.AngleAxis(angles[i] * sign, val3) * val.rotation;
				}
				catch
				{
				}
			}
		}
	}

	private static Vector3 TargetPoint()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		HumanBodyBones[] array;
		try
		{
			VRCAvatarManager val = _target.Method_Public_get_VRCAvatarManager_0();
			GameObject val2 = ((val != null) ? val.Method_Public_get_GameObject_0() : null);
			Animator val3 = (IsNativeValid((Object)(object)val2) ? val2.GetComponent<Animator>() : null);
			if (IsNativeValid((Object)(object)val3) && val3.isHuman)
			{
				Transform val4 = Bone(val3, (HumanBodyBones)10);
				Transform val5 = Bone(val3, (HumanBodyBones)9);
				if ((Object)(object)val4 != (Object)null)
				{
					return HeadCentre(val4.position, ((Object)(object)val5 != (Object)null) ? val5.position : Vector3.zero);
				}
				array = new HumanBodyBones[2]
				{
					(HumanBodyBones)8,
					default
				};
				foreach (HumanBodyBones b in array)
				{
					Transform val6 = Bone(val3, b);
					if ((Object)(object)val6 != (Object)null)
					{
						return val6.position;
					}
				}
			}
		}
		catch
		{
		}
		VRCPlayerApi val7;
		try
		{
			val7 = _target.Method_Public_get_VRCPlayerApi_0();
		}
		catch
		{
			return Vector3.zero;
		}
		if (val7 == null)
		{
			return Vector3.zero;
		}
		try
		{
			Vector3 bonePosition = val7.GetBonePosition((HumanBodyBones)10);
			if (bonePosition != Vector3.zero)
			{
				return HeadCentre(bonePosition, val7.GetBonePosition((HumanBodyBones)9));
			}
		}
		catch
		{
		}
		array = new HumanBodyBones[2]
		{
			(HumanBodyBones)8,
			default
		};
		foreach (HumanBodyBones val8 in array)
		{
			Vector3 bonePosition2;
			try
			{
				bonePosition2 = val7.GetBonePosition(val8);
			}
			catch
			{
				continue;
			}
			if (bonePosition2 != Vector3.zero)
			{
				return bonePosition2;
			}
		}
		return Vector3.zero;
	}

	private static Vector3 HeadCentre(Vector3 head, Vector3 neck)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (neck == Vector3.zero)
		{
			return head;
		}
		Vector3 val = head - neck;
		float magnitude = val.magnitude;
		if (magnitude < 0.01f || magnitude > 0.5f)
		{
			return head;
		}
		return head + val * 0.5f;
	}

	private static void FollowStep()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!Follow)
		{
			StopFollow();
			return;
		}
		try
		{
			VRCPlayerApi localPlayer = Networking.LocalPlayer;
			VRCPlayerApi val = _target.Method_Public_get_VRCPlayerApi_0();
			if (localPlayer == null || val == null)
			{
				StopFollow();
				return;
			}
			Vector3 val2 = val.GetPosition() - localPlayer.GetPosition();
			val2.y = 0f;
			Vector3 velocity = localPlayer.GetVelocity();
			if (val2.magnitude > FollowDistance)
			{
				Vector3 val3 = val2.normalized * FollowSpeed;
				localPlayer.SetVelocity(new Vector3(val3.x, velocity.y, val3.z));
				_following = true;
			}
			else if (_following)
			{
				localPlayer.SetVelocity(new Vector3(0f, velocity.y, 0f));
				_following = false;
			}
		}
		catch
		{
		}
	}

	private static void FaceStep(VRCPlayer me)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!Follow)
		{
			return;
		}
		try
		{
			VRCPlayerApi val = _target.Method_Public_get_VRCPlayerApi_0();
			if (val != null)
			{
				Transform transform = ((Component)me).transform;
				Vector3 val2 = val.GetPosition() - transform.position;
				val2.y = 0f;
				if (!(val2.sqrMagnitude < 0.01f))
				{
					Quaternion val3 = Quaternion.LookRotation(val2.normalized, Vector3.up);
					Quaternion val4 = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
					transform.rotation = Quaternion.Slerp(val4, val3, Mathf.Clamp01(Time.deltaTime * FaceSpeed));
				}
			}
		}
		catch
		{
		}
	}

	private static void StopFollow()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!_following)
		{
			return;
		}
		_following = false;
		try
		{
			VRCPlayerApi localPlayer = Networking.LocalPlayer;
			if (localPlayer != null)
			{
				Vector3 velocity = localPlayer.GetVelocity();
				localPlayer.SetVelocity(new Vector3(0f, velocity.y, 0f));
			}
		}
		catch
		{
		}
	}

	public static void Cleanup()
	{
		StopFollow();
		_avatarAnimator = null;
		_avatarObj = null;
		_lateUpdateOk = false;
		_haveBlend = false;
		HideLine();
	}

	public static void OnSceneLoaded()
	{
		Cleanup();
	}
}
