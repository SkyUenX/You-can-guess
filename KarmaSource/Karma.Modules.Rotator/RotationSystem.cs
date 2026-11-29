using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppVRC.SDKBase;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules.Rotator;

public sealed class RotationSystem
{
	internal static readonly RotationSystem Instance = new RotationSystem();

	internal static IControlScheme CurrentControlScheme = new DefaultControlScheme();

	internal static bool BarrelRolling;

	internal static bool LockRotation;

	[CompilerGenerated]
	private static Action<bool> m_RotatingChanged;

	private const float SyncInterval = 0.1f;

	private bool _rotating;

	private bool _armed;

	private bool _holdingShift;

	private bool _preCullHooked;

	private int _lastAppliedFrame = -1;

	private float _nextSync;

	private Transform _root;

	private Transform _forward;

	private Transform _pivot;

	private Vector3 _hipsLocalPos;

	private Quaternion _hipsLocalRot = Quaternion.identity;

	private bool _hipsCaptured;

	private bool _cursorLocked;

	private Animator _anim;

	private Transform _head;

	private Transform _neck;

	private Quaternion _headRest = Quaternion.identity;

	private Quaternion _neckRest = Quaternion.identity;

	private Quaternion _bodyRot = Quaternion.identity;

	private Quaternion _forwardRel = Quaternion.identity;

	private Quaternion _forwardLocalSaved = Quaternion.identity;

	private Transform _camera;

	private Vector3 _cameraOffset;

	private Quaternion _cameraRel = Quaternion.identity;

	private float _lookYaw;

	private float _lookPitch;

	private Vector3 _cameraLocalPosSaved;

	private Quaternion _cameraLocalRotSaved = Quaternion.identity;

	private readonly List<Behaviour> _disabled = new List<Behaviour>();

	private Behaviour _ikBehaviour;

	private Vector3 _originalGravity;

	private Vector3 _currentFlyingDirection = Vector3.zero;

	private const float Rad2Deg = 57.29578f;

	private const float MaxPitch = 89f;

	public static bool Rotating => Instance._rotating;

	private float Step => Prefs.RotationSpeed.Value * Time.deltaTime * (_holdingShift ? 2f : 1f);

	internal static event Action<bool> RotatingChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = m_RotatingChanged;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref m_RotatingChanged, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = m_RotatingChanged;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref m_RotatingChanged, value2, action2);
			}
			while (action != action2);
		}
	}

	private RotationSystem()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
	}

	internal void Pitch(float inputAmount)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (Prefs.InvertPitch.Value)
		{
			inputAmount *= -1f;
		}
		RotateLocal(Vector3.right, inputAmount * Step);
	}

	internal void Yaw(float inputAmount)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RotateLocal(Vector3.up, inputAmount * Step);
	}

	internal void Roll(float inputAmount)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RotateLocal(-Vector3.forward, inputAmount * Step);
	}

	internal void Fly(float inputAmount, Vector3 direction)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Prefs.FlightEnabled.Value)
		{
			_currentFlyingDirection += direction * inputAmount;
		}
	}

	private void RotateLocal(Vector3 localAxis, float degrees)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (_armed && degrees != 0f)
		{
			Quaternion val = Quaternion.AngleAxis(degrees, _bodyRot * localAxis);
			Vector3 val2 = (((Object)_pivot != (Object)null) ? _pivot.position : _root.position);
			_root.position = val2 + val * (_root.position - val2);
			_bodyRot = Quaternion.Normalize(val * _bodyRot);
		}
	}

	internal void SnapUpright()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (_armed)
		{
			_bodyRot = Upright(_bodyRot);
			Apply();
		}
	}

	internal static void ApplyControlSchemePreference()
	{
		IControlScheme currentControlScheme = (Prefs.JanNyaaControls.Value ? ((IControlScheme)new JanNyaaControlScheme()) : ((IControlScheme)new DefaultControlScheme()));
		CurrentControlScheme = currentControlScheme;
	}

	internal void Toggle(bool state)
	{
		if (state == _rotating)
		{
			m_RotatingChanged?.Invoke(_rotating);
			return;
		}
		if (state)
		{
			bool flag;
			try
			{
				flag = Arm();
			}
			catch (Exception ex)
			{
				Utilities.Logger.Error("Rotation: failed to start", ex);
				_armed = (_rotating = true);
				Disarm(restore: true);
				flag = false;
			}
			if (!flag)
			{
				Utilities.Logger.Warning("Rotation: local player not ready, join a world first.");
				m_RotatingChanged?.Invoke(obj: false);
				return;
			}
			_rotating = true;
			Utilities.Logger.Msg("Rotation on");
		}
		else
		{
			Disarm(restore: true);
			Utilities.Logger.Msg("Rotation off");
		}
		m_RotatingChanged?.Invoke(_rotating);
	}

	private bool Arm()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected Obj, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected Obj, but got Unknown
		VRCPlayer localVRCPlayer = Utilities.GetLocalVRCPlayer();
		if ((Object)localVRCPlayer == (Object)null)
		{
			return false;
		}
		_root = ((Component)localVRCPlayer).transform;
		if ((Object)_root == (Object)null)
		{
			return false;
		}
		HookPreCull();
		_bodyRot = _root.rotation;
		Quaternion val = Quaternion.Inverse(_bodyRot);
		_forward = _root.Find("ForwardDirection");
		if ((Object)_forward != (Object)null)
		{
			_forwardRel = val * _forward.rotation;
			_forwardLocalSaved = _forward.localRotation;
		}
		else
		{
			Utilities.Logger.Warning("Rotation: ForwardDirection not found under the player");
		}
		Camera main = Camera.main;
		_camera = (((Object)main != (Object)null) ? ((Component)main).transform : null);
		if ((Object)_camera != (Object)null)
		{
			_cameraRel = val * _camera.rotation;
			_cameraOffset = val * (_camera.position - _root.position);
			SeedLookFromCamera();
			_cameraLocalPosSaved = _camera.localPosition;
			_cameraLocalRotSaved = _camera.localRotation;
		}
		else
		{
			Utilities.Logger.Warning("Rotation: main camera not found, view will not follow");
		}
		FindPivot();
		CaptureHips();
		DisableInput(((Component)localVRCPlayer).gameObject);
		if (!Prefs.KeepIk.Value)
		{
			DisableIk();
		}
		_originalGravity = Physics.gravity;
		Physics.gravity = Vector3.zero;
		SetCollider(restore: false);
		_armed = true;
		_nextSync = 0f;
		if (Prefs.MouseLook.Value && Prefs.MouseTurnsBody.Value && !Utilities.IsInVR)
		{
			TurnBodyToView();
		}
		Apply();
		Utilities.Logger.Msg($"Rotation armed: forward {(((Object)_forward != (Object)null) ? "held" : "missing")}, camera {(((Object)_camera != (Object)null) ? "held" : "free")}, input {((_disabled.Count > 0) ? "off" : "untouched")}, ik {(((Object)_ikBehaviour != (Object)null) ? "off" : "untouched")}");
		return true;
	}

	private void Disarm(bool restore)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		Quaternion val2 = Quaternion.identity;
		bool flag = false;
		if (restore && _armed)
		{
			try
			{
				if ((Object)_root != (Object)null)
				{
					val2 = Upright(_bodyRot);
					val = UprightPosition(val2);
					_bodyRot = val2;
					_root.SetPositionAndRotation(val, val2);
					flag = true;
				}
				if ((Object)_forward != (Object)null)
				{
					_forward.localRotation = _forwardLocalSaved;
				}
				if ((Object)_camera != (Object)null)
				{
					_camera.localPosition = _cameraLocalPosSaved;
					_camera.localRotation = _cameraLocalRotSaved;
				}
			}
			catch (Exception ex)
			{
				Utilities.Logger.Error("Rotation: restore failed", ex);
			}
		}
		if (_rotating && _originalGravity != Vector3.zero)
		{
			Physics.gravity = _originalGravity;
		}
		if (restore && _armed)
		{
			foreach (Behaviour item in _disabled)
			{
				try
				{
					if ((Object)item != (Object)null)
					{
						item.enabled = true;
					}
				}
				catch
				{
				}
			}
			SetCollider(restore: true);
			if (Utilities.IsInVR)
			{
				try
				{
					VRCPlayerApi localPlayerApi = Utilities.LocalPlayerApi;
					if (localPlayerApi != null)
					{
						localPlayerApi.Immobilize(false);
					}
				}
				catch
				{
				}
			}
			if (flag)
			{
				MelonCoroutines.Start(Settle(val, val2));
			}
		}
		_disabled.Clear();
		_ikBehaviour = null;
		_hipsCaptured = false;
		_cursorLocked = false;
		_head = (_neck = null);
		_anim = null;
		_armed = false;
		_rotating = false;
		_root = (_forward = (_pivot = (_camera = null)));
		_currentFlyingDirection = Vector3.zero;
	}

	private Vector3 UprightPosition(Quaternion upright)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Transform val = (((Object)_camera != (Object)null) ? _camera : _pivot);
		if ((Object)val == (Object)null)
		{
			return _root.position;
		}
		Vector3 position = val.position;
		Vector3 val2 = Quaternion.Inverse(_bodyRot) * (position - _root.position);
		Vector3 val3 = position - upright * val2;
		float distance = Mathf.Max(val2.magnitude, 0.5f) + 1.5f;
		if (TryFindGround(position, distance, out var point) && point.y > val3.y - 0.05f)
		{
			val3.y = point.y + 0.02f;
		}
		return val3;
	}

	private bool TryFindGround(Vector3 from, float distance, out Vector3 point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		point = Vector3.zero;
		try
		{
			Il2CppStructArray<RaycastHit> val = Physics.RaycastAll(from, Vector3.down, distance, -1, (QueryTriggerInteraction)1);
			float num = float.MaxValue;
			foreach (RaycastHit item in (Il2CppArrayBase<RaycastHit>)(object)val)
			{
				RaycastHit current = item;
				Collider collider = current.collider;
				if (!((Object)collider == (Object)null) && !collider.isTrigger && (!((Object)_root != (Object)null) || !((Component)collider).transform.IsChildOf(_root)) && current.distance < num)
				{
					num = current.distance;
					point = current.point;
				}
			}
			return num < float.MaxValue;
		}
		catch (Exception ex)
		{
			Utilities.LogDebug("Ground check failed: " + ex.Message);
			return false;
		}
	}

	private static IEnumerator Settle(Vector3 pos, Quaternion rot)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		VRCPlayerApi localPlayerApi = Utilities.LocalPlayerApi;
		try
		{
			VRCPlayerApi val = localPlayerApi;
			if (val != null)
			{
				val.TeleportTo(pos, rot);
			}
			VRCPlayerApi val2 = localPlayerApi;
			if (val2 != null)
			{
				val2.SetVelocity(Vector3.zero);
			}
		}
		catch (Exception ex)
		{
			Utilities.LogDebug("Settle teleport failed: " + ex.Message);
		}
		yield return null;
		try
		{
			VRCPlayerApi val3 = localPlayerApi;
			if (val3 != null)
			{
				val3.SetVelocity(Vector3.zero);
			}
		}
		catch
		{
		}
	}

	internal void OnUpdate()
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		if (!_rotating)
		{
			return;
		}
		try
		{
			if ((Object)_root == (Object)null)
			{
				OnLeftWorld();
				return;
			}
			if ((Object)_pivot == (Object)null)
			{
				FindPivot();
				CaptureHips();
			}
			if (!Prefs.KeepIk.Value && (Object)_ikBehaviour == (Object)null)
			{
				DisableIk();
			}
			else if (Prefs.KeepIk.Value && (Object)_ikBehaviour != (Object)null)
			{
				try
				{
					_ikBehaviour.enabled = true;
				}
				catch
				{
				}
				_disabled.Remove(_ikBehaviour);
				_ikBehaviour = null;
			}
			_holdingShift = Input.GetKey((KeyCode)304);
			HandleMouseLook();
			if (!Utilities.IsInVR && Input.GetKeyDown((KeyCode)48) && !Input.GetKey((KeyCode)306))
			{
				SnapUpright();
				return;
			}
			Transform cameraTransform = (((Object)_camera != (Object)null) ? _camera : _root);
			if (!BarrelRolling && CurrentControlScheme.HandleInput(_root, cameraTransform))
			{
				float num = Mathf.Clamp01(_currentFlyingDirection.magnitude) * Prefs.FlightSpeed.Value * Time.deltaTime * (_holdingShift ? 2f : 1f);
				Transform root = _root;
				root.position += _currentFlyingDirection.normalized * num;
			}
			Apply();
			SyncTracking(force: false);
		}
		catch (Exception ex)
		{
			Utilities.Logger.Error("Rotation update failed, turning rotation off", ex);
			Toggle(state: false);
		}
		finally
		{
			_currentFlyingDirection = Vector3.zero;
		}
	}

	private void Apply()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (_armed && !((Object)_root == (Object)null))
		{
			_root.rotation = _bodyRot;
			if ((Object)_forward != (Object)null)
			{
				_forward.rotation = _bodyRot * _forwardRel;
			}
			if ((Object)_camera != (Object)null)
			{
				_camera.position = _root.position + _bodyRot * _cameraOffset;
				_camera.rotation = _bodyRot * Quaternion.Euler(_lookPitch, _lookYaw, 0f);
			}
			LockHipsNow();
			HeadLookNow();
		}
	}

	private void CaptureHips()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		_hipsCaptured = false;
		try
		{
			if ((Object)_pivot != (Object)null)
			{
				_hipsLocalPos = _pivot.localPosition;
				_hipsLocalRot = _pivot.localRotation;
				_hipsCaptured = true;
			}
		}
		catch
		{
		}
		_head = (_neck = null);
		try
		{
			if ((Object)_anim != (Object)null)
			{
				_head = _anim.GetBoneTransform((HumanBodyBones)10);
				_neck = _anim.GetBoneTransform((HumanBodyBones)9);
				ViewAngles(out var pitch, out var yaw);
				if ((Object)_head != (Object)null)
				{
					_headRest = Quaternion.Inverse(_bodyRot * Quaternion.Euler(pitch, yaw, 0f)) * _head.rotation;
				}
				if ((Object)_neck != (Object)null)
				{
					_neckRest = Quaternion.Inverse(_bodyRot * Quaternion.Euler(pitch * 0.4f, yaw * 0.4f, 0f)) * _neck.rotation;
				}
			}
		}
		catch
		{
			_head = (_neck = null);
		}
	}

	private void ViewAngles(out float pitch, out float yaw)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		pitch = (yaw = 0f);
		if (!((Object)_camera == (Object)null))
		{
			Vector3 val = Quaternion.Inverse(_bodyRot) * _camera.forward;
			yaw = Mathf.Atan2(val.x, val.z) * 57.29578f;
			pitch = (0f - Mathf.Asin(Mathf.Clamp(val.y, -1f, 1f))) * 57.29578f;
		}
	}

	private void HeadLookNow()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!Prefs.HeadLook.Value || Prefs.KeepIk.Value || (Object)_head == (Object)null)
		{
			return;
		}
		try
		{
			ViewAngles(out var pitch, out var yaw);
			pitch = Mathf.Clamp(pitch, -80f, 80f);
			yaw = Mathf.Clamp(yaw, -85f, 85f);
			if ((Object)_neck != (Object)null)
			{
				_neck.rotation = _bodyRot * Quaternion.Euler(pitch * 0.4f, yaw * 0.4f, 0f) * _neckRest;
			}
			_head.rotation = _bodyRot * Quaternion.Euler(pitch, yaw, 0f) * _headRest;
		}
		catch
		{
			_head = (_neck = null);
		}
	}

	private void LockHipsNow()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!_hipsCaptured || !Prefs.LockHips.Value || (Object)_pivot == (Object)null)
		{
			return;
		}
		try
		{
			_pivot.localPosition = _hipsLocalPos;
			_pivot.localRotation = _hipsLocalRot;
		}
		catch
		{
			_hipsCaptured = false;
		}
	}

	private void SeedLookFromCamera()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = _cameraRel * Vector3.forward;
		_lookYaw = Mathf.Atan2(val.x, val.z) * 57.29578f;
		_lookPitch = Mathf.Clamp((0f - Mathf.Asin(Mathf.Clamp(val.y, -1f, 1f))) * 57.29578f, -89f, 89f);
	}

	private void HandleMouseLook()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (!Prefs.MouseLook.Value || Utilities.IsInVR || (Object)_camera == (Object)null)
		{
			return;
		}
		if (Utilities.IsMenuOpen())
		{
			if (_cursorLocked)
			{
				Cursor.lockState = (CursorLockMode)0;
				Cursor.visible = true;
				_cursorLocked = false;
			}
			return;
		}
		if ((int)Cursor.lockState != 1)
		{
			Cursor.lockState = (CursorLockMode)1;
			Cursor.visible = false;
		}
		_cursorLocked = true;
		if (Input.GetMouseButtonDown(2))
		{
			if (Prefs.MouseTurnsBody.Value)
			{
				TurnBodyToView();
			}
			_lookYaw = 0f;
			_lookPitch = 0f;
			return;
		}
		float value = Prefs.MouseSensitivity.Value;
		float num = InputAxes.Get("Mouse X");
		float num2 = InputAxes.Get("Mouse Y");
		if (num != 0f)
		{
			if (Prefs.MouseTurnsBody.Value && !LockRotation)
			{
				RotateLocal(Vector3.up, num * value);
			}
			else
			{
				_lookYaw = Mathf.Repeat(_lookYaw + num * value + 180f, 360f) - 180f;
			}
		}
		if (num2 != 0f)
		{
			_lookPitch = Mathf.Clamp(_lookPitch + (Prefs.InvertMouseY.Value ? num2 : (0f - num2)) * value, -89f, 89f);
		}
	}

	private void TurnBodyToView()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (_lookYaw != 0f)
		{
			RotateLocal(Vector3.up, _lookYaw);
			_lookYaw = 0f;
		}
	}

	private void HookPreCull()
	{
		if (_preCullHooked)
		{
			return;
		}
		try
		{
			Camera.onPreCull += CameraCallback.op_Implicit((Action<Camera>)OnPreCull);
			_preCullHooked = true;
		}
		catch (Exception ex)
		{
			Utilities.Logger.Warning("Rotation: couldn't hook Camera.onPreCull, applying from OnLateUpdate only (" + ex.Message + ")");
		}
	}

	private void OnPreCull(Camera _)
	{
		if (!_rotating || _lastAppliedFrame == Time.frameCount)
		{
			return;
		}
		_lastAppliedFrame = Time.frameCount;
		try
		{
			Apply();
		}
		catch
		{
		}
	}

	internal void OnLateUpdate()
	{
		if (_rotating && !_preCullHooked)
		{
			Apply();
		}
	}

	private void SyncTracking(bool force)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!Prefs.SyncTracking.Value || (Object)_root == (Object)null || (!force && Time.unscaledTime < _nextSync))
		{
			return;
		}
		_nextSync = Time.unscaledTime + 0.1f;
		try
		{
			VRCPlayerApi localPlayerApi = Utilities.LocalPlayerApi;
			if (localPlayerApi != null)
			{
				localPlayerApi.TeleportTo(_root.position, _bodyRot);
			}
		}
		catch (Exception ex)
		{
			Utilities.LogDebug("TeleportTo failed: " + ex.Message);
		}
	}

	internal void UpdateSettings()
	{
		if (_rotating)
		{
			SetCollider(restore: false);
		}
	}

	internal void OnLeftWorld()
	{
		bool rotating = _rotating;
		Disarm(restore: false);
		LockRotation = false;
		if (rotating)
		{
			m_RotatingChanged?.Invoke(obj: false);
		}
	}

	private void SetCollider(bool restore)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if ((Object)_root == (Object)null)
		{
			return;
		}
		CharacterController component = ((Component)_root).GetComponent<CharacterController>();
		if (!((Object)component == (Object)null))
		{
			if (restore)
			{
				((Collider)component).enabled = true;
			}
			else if (!Utilities.IsInVR)
			{
				((Collider)component).enabled = !Prefs.NoClip.Value;
			}
		}
	}

	private void FindPivot()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		_pivot = null;
		try
		{
			foreach (Animator componentsInChild in ((Component)_root).GetComponentsInChildren<Animator>(true))
			{
				if (!((Object)componentsInChild == (Object)null) && componentsInChild.isHuman)
				{
					Transform boneTransform = componentsInChild.GetBoneTransform((HumanBodyBones)0);
					if (!((Object)boneTransform == (Object)null))
					{
						_pivot = boneTransform;
						_anim = componentsInChild;
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Utilities.LogDebug("Animator lookup failed: " + ex.Message);
		}
	}

	private void DisableInput(GameObject playerObject)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		try
		{
			foreach (InputStateController component in playerObject.GetComponents<InputStateController>())
			{
				DisableBehaviour((Behaviour)component, "input");
			}
			if (_disabled.Count == 0)
			{
				Il2CppArrayBase<Component> components = playerObject.GetComponents<Component>();
				if (components.Length > 0)
				{
					DisableBehaviour(((Il2CppObjectBase)components[components.Length - 1]).TryCast<Behaviour>(), "input (last slot)");
				}
			}
		}
		catch (Exception ex)
		{
			Utilities.Logger.Warning("Rotation: couldn't disable input: " + ex.Message);
		}
		if (!Utilities.IsInVR)
		{
			return;
		}
		try
		{
			VRCPlayerApi localPlayerApi = Utilities.LocalPlayerApi;
			if (localPlayerApi != null)
			{
				localPlayerApi.Immobilize(true);
			}
		}
		catch
		{
		}
	}

	private void DisableIk()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if ((Object)_root == (Object)null)
		{
			return;
		}
		try
		{
			Transform val = FindDescendant(_root, "headandhand") ?? FindDescendant(_root, "ik");
			if ((Object)val == (Object)null)
			{
				Utilities.LogDebug("Rotation: no ik object found under the player");
				return;
			}
			Il2CppArrayBase<Component> components = ((Component)val).gameObject.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 5);
				defaultInterpolatedStringHandler.AppendLiteral("Rotation: ");
				defaultInterpolatedStringHandler.AppendFormatted(((Object)val).name);
				defaultInterpolatedStringHandler.AppendLiteral(" component ");
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral("/");
				defaultInterpolatedStringHandler.AppendFormatted(components.Length);
				defaultInterpolatedStringHandler.AppendLiteral(": ");
				Component val2 = components[i];
				defaultInterpolatedStringHandler.AppendFormatted(((Object)(object)val2 != (Object)null) ? ((MemberInfo)((Object)val2).GetIl2CppType()).Name : null);
				defaultInterpolatedStringHandler.AppendFormatted((i == 2) ? "  <- target" : "");
				Utilities.LogDebug(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (components.Length > 2)
			{
				_ikBehaviour = DisableBehaviour(((Il2CppObjectBase)components[2]).TryCast<Behaviour>(), "ik " + ((Object)val).name);
			}
		}
		catch (Exception ex)
		{
			Utilities.Logger.Warning("Rotation: couldn't disable IK: " + ex.Message);
		}
	}

	private Behaviour DisableBehaviour(Behaviour b, string what)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		if ((Object)b == (Object)null || !b.enabled)
		{
			return null;
		}
		b.enabled = false;
		_disabled.Add(b);
		Utilities.LogDebug("Rotation: disabled " + what + ": " + ((MemberInfo)((Object)b).GetIl2CppType()).Name);
		return b;
	}

	private static Transform FindDescendant(Transform root, string nameContains)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		Stack<Transform> stack = new Stack<Transform>();
		for (int i = 0; i < root.childCount; i++)
		{
			stack.Push(root.GetChild(i));
		}
		int num = 0;
		while (stack.Count > 0 && num++ < 512)
		{
			Transform val = stack.Pop();
			if (!((Object)val == (Object)null))
			{
				if (((Object)val).name.IndexOf(nameContains, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return val;
				}
				for (int j = 0; j < val.childCount; j++)
				{
					stack.Push(val.GetChild(j));
				}
			}
		}
		return null;
	}

	private static Quaternion Upright(Quaternion q)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Sqrt(q.y * q.y + q.w * q.w);
		if (!(num > 0.0001f))
		{
			return Quaternion.identity;
		}
		return new Quaternion(0f, q.y / num, 0f, q.w / num);
	}

	private IEnumerator BarrelRollCoroutine()
	{
		BarrelRolling = true;
		bool rotating = _rotating;
		if (!rotating)
		{
			Toggle(state: true);
		}
		if (!_rotating)
		{
			BarrelRolling = false;
			yield break;
		}
		float num = 0f;
		while (num < 720f)
		{
			yield return null;
			if (!_rotating || (Object)_root == (Object)null)
			{
				break;
			}
			float num2 = Mathf.Min(720f * Time.deltaTime, 720f - num);
			num += num2;
			RotateLocal(-Vector3.forward, num2);
			Apply();
		}
		yield return null;
		if (!rotating)
		{
			Toggle(state: false);
		}
		BarrelRolling = false;
	}

	public void BarrelRoll()
	{
		if (!BarrelRolling)
		{
			MelonCoroutines.Start(BarrelRollCoroutine());
		}
	}
}
