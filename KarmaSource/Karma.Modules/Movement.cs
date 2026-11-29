using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppRealisticEyeMovements;
using Il2CppRootMotion.FinalIK;
using Il2CppVRC.SDKBase;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;

namespace Karma.Modules;

internal class Movement
{
	private static VRCPlayer Player;

	private static GameObject Clone;

	public static LocomotionInputController LocomotionController;

	private static Transform CameraTransform;

	private static bool isInVR;

	private static bool ShouldSkipAction;

	private static AudioClip BlinkStart;

	private static AudioClip BlinkStop;

	private static GameObject SourceStart;

	private static GameObject SourceStop;

	private static bool _wasFlying;

	private static float _savedGravity;

	private static float _savedWalkSpeed;

	private static float _savedRunSpeed;

	private static float _savedStrafeSpeed;

	private static CharacterController _flyCC;

	private static Collider _flyCol;

	private static Vector3 _flyVelocity;

	private static float _headTiltAngle;

	private static float _headTiltTarget;

	private static bool _wasHeadTilting;

	private static Animator _flyAnim;

	private static GameObject _flyAnimAvatar;

	public static void Update()
	{
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)Player == (Object)null || (Object)(object)CameraTransform == (Object)null || (Object)(object)LocomotionController == (Object)null || (Object)(object)SourceStart == (Object)null)
			{
				Player = VRCPlayer.field_Internal_Static_VRCPlayer_0;
				if ((Object)(object)Player == (Object)null || ((Il2CppObjectBase)Player).Pointer == IntPtr.Zero)
				{
					return;
				}
				Camera main = Camera.main;
				if ((Object)(object)main == (Object)null)
				{
					return;
				}
				CameraTransform = ((Component)main).transform;
				isInVR = Player.IsInVR();
				LocomotionController = ((Component)Player).GetComponent<LocomotionInputController>();
				WorldUtils.SaveDefaultLocomotion();
				SourceStart = new GameObject("BlinkStart");
				SourceStart.AddComponent<AudioSource>();
				SourceStart.GetComponent<AudioSource>().clip = BlinkStart;
				SourceStart.transform.parent = CameraTransform;
				SourceStop = new GameObject("BlinkStop");
				SourceStop.AddComponent<AudioSource>();
				SourceStop.GetComponent<AudioSource>().clip = BlinkStop;
				SourceStop.transform.parent = CameraTransform;
			}
			if (Config.JumpBoost)
			{
				LocomotionController.field_Public_Single_3 = Config.JumpBoostValue;
			}
			if (Config.SpeedBoost)
			{
				LocomotionController.field_Public_Single_0 = Config.SpeedBoostValue * 2f;
				if (!Input.GetKey((KeyCode)304))
				{
					LocomotionController.field_Public_Single_1 = Config.SpeedBoostValue;
				}
				else
				{
					LocomotionController.field_Public_Single_1 = Config.SpeedBoostValue * 2f;
				}
				LocomotionController.field_Public_Single_2 = Config.SpeedBoostValue;
			}
			if (Config.Blink)
			{
				if (Input.GetAxis("Horizontal") == 0f && Input.GetAxis("Vertical") == 0f)
				{
					if (ShouldSkipAction)
					{
						Config.Invisibility = false;
						ShouldSkipAction = false;
						if ((Object)(object)Clone != (Object)null)
						{
							Object.Destroy((Object)(object)Clone);
						}
						SourceStart.GetComponent<AudioSource>().Stop();
						SourceStop.GetComponent<AudioSource>().Play();
					}
				}
				else
				{
					SourceStart.transform.parent = CameraTransform;
					SourceStop.transform.parent = CameraTransform;
					if (!ShouldSkipAction)
					{
						Config.Invisibility = true;
						ShouldSkipAction = true;
						SourceStart.GetComponent<AudioSource>().Play();
						SourceStop.GetComponent<AudioSource>().Stop();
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
				}
			}
		}
		catch
		{
		}
		try
		{
			UpdateFly();
		}
		catch
		{
		}
		try
		{
			UpdateHeadTilt();
		}
		catch
		{
		}
	}

	private static void SetCC(bool v)
	{
		if ((Object)(object)_flyCC == (Object)null)
		{
			return;
		}
		try
		{
			((Collider)_flyCC).enabled = v;
		}
		catch
		{
			_flyCC = null;
		}
	}

	private static void SetCol(bool v)
	{
		if ((Object)(object)_flyCol == (Object)null)
		{
			return;
		}
		try
		{
			_flyCol.enabled = v;
		}
		catch
		{
			_flyCol = null;
		}
	}

	private static void UpdateHeadTilt()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Config.HeadTilt && (Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)305));
		if (flag)
		{
			_headTiltTarget = Mathf.Clamp(_headTiltTarget + Input.GetAxis("Mouse ScrollWheel") * Config.HeadTiltSpeed * 10f, -180f, 180f);
		}
		else
		{
			_headTiltTarget = 0f;
		}
		if (!flag && !_wasHeadTilting)
		{
			return;
		}
		_headTiltAngle = Mathf.Lerp(_headTiltAngle, _headTiltTarget, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
		int num;
		if (!flag)
		{
			num = ((Mathf.Abs(_headTiltAngle) < 0.05f) ? 1 : 0);
			if (num != 0)
			{
				_headTiltAngle = 0f;
			}
		}
		else
		{
			num = 0;
		}
		_wasHeadTilting = num == 0;
		Camera main = Camera.main;
		if (!((Object)(object)main == (Object)null))
		{
			Vector3 localEulerAngles = ((Component)main).transform.localEulerAngles;
			localEulerAngles.z = _headTiltAngle;
			((Component)main).transform.localEulerAngles = localEulerAngles;
		}
	}

	private static void UpdateFly()
	{
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.Fly)
		{
			if (!_wasFlying)
			{
				return;
			}
			_wasFlying = false;
			_flyVelocity = Vector3.zero;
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
			if ((Object)(object)LocomotionController != (Object)null)
			{
				try
				{
					LocomotionController.field_Public_Single_0 = _savedWalkSpeed;
					LocomotionController.field_Public_Single_1 = _savedRunSpeed;
					LocomotionController.field_Public_Single_2 = _savedStrafeSpeed;
				}
				catch
				{
				}
			}
		}
		else
		{
			if ((Object)(object)Player == (Object)null || ((Il2CppObjectBase)Player).Pointer == IntPtr.Zero || (Object)(object)CameraTransform == (Object)null)
			{
				return;
			}
			if (!_wasFlying)
			{
				_wasFlying = true;
				_flyVelocity = Vector3.zero;
				try
				{
					_savedGravity = Networking.LocalPlayer.GetGravityStrength();
				}
				catch
				{
					_savedGravity = 1f;
				}
				if ((Object)(object)_flyCC == (Object)null)
				{
					_flyCC = ((Component)Player).GetComponent<CharacterController>();
				}
				if ((Object)(object)_flyCol == (Object)null)
				{
					_flyCol = ((Component)Player).GetComponent<Collider>();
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
				if ((Object)(object)LocomotionController != (Object)null)
				{
					try
					{
						_savedWalkSpeed = LocomotionController.field_Public_Single_0;
						_savedRunSpeed = LocomotionController.field_Public_Single_1;
						_savedStrafeSpeed = LocomotionController.field_Public_Single_2;
					}
					catch
					{
					}
				}
			}
			if ((Object)(object)_flyCC == (Object)null)
			{
				_flyCC = ((Component)Player).GetComponent<CharacterController>();
			}
			if ((Object)(object)_flyCol == (Object)null)
			{
				_flyCol = ((Component)Player).GetComponent<Collider>();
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
			Vector3 val = Vector3.zero;
			float num = Config.FlySpeed;
			if (!isInVR)
			{
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				if (Input.GetKey((KeyCode)119))
				{
					num2++;
				}
				if (Input.GetKey((KeyCode)115))
				{
					num2--;
				}
				if (Input.GetKey((KeyCode)100))
				{
					num3++;
				}
				if (Input.GetKey((KeyCode)97))
				{
					num3--;
				}
				if (Input.GetKey((KeyCode)101) || Input.GetKey((KeyCode)32))
				{
					num4++;
				}
				if (Input.GetKey((KeyCode)113))
				{
					num4--;
				}
				if (Input.GetKey((KeyCode)304))
				{
					num *= 2f;
				}
				val = CameraTransform.forward * num2 + CameraTransform.right * num3 + CameraTransform.up * num4;
			}
			else
			{
				float axisRaw = Input.GetAxisRaw("Vertical");
				float axisRaw2 = Input.GetAxisRaw("Horizontal");
				float axisRaw3 = Input.GetAxisRaw("Oculus_CrossPlatform_SecondaryThumbstickVertical");
				val = CameraTransform.forward * axisRaw + CameraTransform.right * axisRaw2 + CameraTransform.up * axisRaw3;
			}
			if (val.sqrMagnitude > 1f)
			{
				val.Normalize();
			}
			Vector3 val2 = val * num;
			float num5 = ((val == Vector3.zero) ? 14f : 9f);
			_flyVelocity = Vector3.Lerp(_flyVelocity, val2, 1f - Mathf.Exp((0f - num5) * Time.deltaTime));
			if (_flyVelocity.sqrMagnitude > 0.0001f)
			{
				Transform transform = ((Component)Player).transform;
				transform.position += _flyVelocity * Time.deltaTime;
			}
			HoldStandingPose(val);
		}
	}

	private static void HoldStandingPose(Vector3 wanted)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)Player == (Object)null || ((Il2CppObjectBase)Player).Pointer == IntPtr.Zero)
			{
				return;
			}
			GameObject val = null;
			try
			{
				VRCAvatarManager val2 = Player.Method_Public_get_VRCAvatarManager_0();
				if ((Object)(object)val2 != (Object)null && ((Il2CppObjectBase)val2).Pointer != IntPtr.Zero)
				{
					val = val2.Method_Public_get_GameObject_0();
				}
			}
			catch
			{
			}
			if (!((Object)(object)val == (Object)null))
			{
				if ((Object)(object)_flyAnim == (Object)null || (Object)(object)_flyAnimAvatar == (Object)null || ((Il2CppObjectBase)_flyAnimAvatar).Pointer != ((Il2CppObjectBase)val).Pointer)
				{
					_flyAnimAvatar = val;
					_flyAnim = val.GetComponent<Animator>();
				}
				Animator flyAnim = _flyAnim;
				if (!((Object)(object)flyAnim == (Object)null) && ((Behaviour)flyAnim).isActiveAndEnabled)
				{
					Vector3 val3 = (((Object)(object)CameraTransform != (Object)null) ? CameraTransform.InverseTransformDirection(wanted) : Vector3.zero);
					float num = Mathf.Clamp01(Time.deltaTime * 10f);
					Set(flyAnim, "Grounded", v: true);
					Set(flyAnim, "Upright", 1f);
					Set(flyAnim, "VelocityY", 0f);
					Set(flyAnim, "AngularY", 0f);
					Set(flyAnim, "Vertical", Mathf.Lerp(Get(flyAnim, "Vertical"), Mathf.Clamp(val3.z, -1f, 1f), num));
					Set(flyAnim, "Horizontal", Mathf.Lerp(Get(flyAnim, "Horizontal"), Mathf.Clamp(val3.x, -1f, 1f), num));
				}
			}
		}
		catch
		{
			_flyAnim = null;
		}
	}

	private static void Set(Animator a, string p, bool v)
	{
		try
		{
			a.SetBool(p, v);
		}
		catch
		{
		}
	}

	private static void Set(Animator a, string p, float v)
	{
		try
		{
			a.SetFloat(p, v);
		}
		catch
		{
		}
	}

	private static float Get(Animator a, string p)
	{
		try
		{
			return a.GetFloat(p);
		}
		catch
		{
			return 0f;
		}
	}
}
