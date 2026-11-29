using System.Collections.Generic;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDKBase;
using Karma.Console;
using Karma.Core;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal static class Freecam
{
	public static float Speed = 6f;

	public static bool MoveAudio = true;

	private const float LookSensitivity = 2.2f;

	private static GameObject _go;

	private static Camera _cam;

	private static Camera _view;

	private static Behaviour _locomotion;

	private static bool _locomotionWas;

	private static AudioListener _listener;

	private static bool _listenerWas;

	private static readonly Dictionary<int, float> _origVoiceFar = new Dictionary<int, float>();

	private const float FarVoice = 100000f;

	private static float _nextVoiceScan;

	private static float _yaw;

	private static float _pitch;

	private static Vector3 _velocity;

	private static int _epoch = -1;

	public static bool Enabled { get; private set; }

	public static void Set(bool on)
	{
		if (on)
		{
			Start();
		}
		else
		{
			Stop();
		}
	}

	private static void Start()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		if (Enabled)
		{
			return;
		}
		bool flag = false;
		try
		{
			flag = Networking.LocalPlayer.IsUserInVR();
		}
		catch
		{
		}
		if (flag)
		{
			Say("desktop only");
			return;
		}
		GameObject val = GameObject.Find("Camera (eye)") ?? GameObject.Find("CenterEyeAnchor");
		_view = (((Object)(object)val != (Object)null) ? val.GetComponent<Camera>() : null);
		if ((Object)(object)_view == (Object)null)
		{
			_view = Camera.main;
		}
		if ((Object)(object)_view == (Object)null)
		{
			Say("no view camera");
			return;
		}
		try
		{
			ThirdPerson.SetFirstPerson();
		}
		catch
		{
		}
		_go = new GameObject("[Karma] Freecam");
		Object.DontDestroyOnLoad((Object)(object)_go);
		_go.transform.SetPositionAndRotation(((Component)_view).transform.position, ((Component)_view).transform.rotation);
		_cam = _go.AddComponent<Camera>();
		_cam.CopyFrom(_view);
		_cam.nearClipPlane = Mathf.Max(0.01f, _view.nearClipPlane / 2f);
		Vector3 eulerAngles = ((Component)_view).transform.eulerAngles;
		_yaw = eulerAngles.y;
		_pitch = ((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x);
		_velocity = Vector3.zero;
		((Behaviour)_view).enabled = false;
		((Behaviour)_cam).enabled = true;
		if (MoveAudio)
		{
			AttachAudio();
		}
		try
		{
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			LocomotionInputController val2 = ((field_Internal_Static_VRCPlayer_ != null) ? ((Component)field_Internal_Static_VRCPlayer_).GetComponent<LocomotionInputController>() : null);
			if ((Object)(object)val2 != (Object)null)
			{
				_locomotion = (Behaviour)(object)val2;
				_locomotionWas = ((Behaviour)val2).enabled;
				((Behaviour)val2).enabled = false;
			}
		}
		catch
		{
		}
		_epoch = World.Epoch;
		Enabled = true;
		Say("on - WASD / E / Q to fly, Shift faster, scroll for speed");
	}

	private static void Stop()
	{
		if (!Enabled)
		{
			return;
		}
		Enabled = false;
		RestoreAudio();
		try
		{
			if ((Object)(object)_view != (Object)null)
			{
				((Behaviour)_view).enabled = true;
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)_locomotion != (Object)null)
			{
				_locomotion.enabled = _locomotionWas;
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)_go != (Object)null)
			{
				Object.Destroy((Object)(object)_go);
			}
		}
		catch
		{
		}
		_go = null;
		_cam = null;
		_view = null;
		_locomotion = null;
		Say("off");
	}

	private static void AttachAudio()
	{
		try
		{
			_listener = Object.FindObjectOfType<AudioListener>();
			if ((Object)(object)_listener != (Object)null)
			{
				_listenerWas = ((Behaviour)_listener).enabled;
				((Behaviour)_listener).enabled = false;
			}
			if ((Object)(object)_go.GetComponent<AudioListener>() == (Object)null)
			{
				_go.AddComponent<AudioListener>();
			}
		}
		catch
		{
		}
		BoostVoices();
		_nextVoiceScan = Time.unscaledTime + 1f;
	}

	private static void BoostVoices()
	{
		try
		{
			List<VRCPlayerApi> val = ((Networking.LocalPlayer != null) ? VRCPlayerApi.AllPlayers : null);
			if (val == null)
			{
				return;
			}
			for (int i = 0; i < val.Count; i++)
			{
				VRCPlayerApi val2 = val[i];
				try
				{
					if (val2 != null && !val2.isLocal)
					{
						int playerId = val2.playerId;
						if (!_origVoiceFar.ContainsKey(playerId))
						{
							_origVoiceFar[playerId] = val2.GetVoiceDistanceFar();
						}
						val2.SetVoiceDistanceFar(100000f);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static void RestoreVoices()
	{
		foreach (KeyValuePair<int, float> item in _origVoiceFar)
		{
			try
			{
				VRCPlayerApi playerById = VRCPlayerApi.GetPlayerById(item.Key);
				if (playerById != null)
				{
					playerById.SetVoiceDistanceFar(item.Value);
				}
			}
			catch
			{
			}
		}
		_origVoiceFar.Clear();
	}

	private static void RestoreAudio()
	{
		try
		{
			AudioListener val = (((Object)(object)_go != (Object)null) ? _go.GetComponent<AudioListener>() : null);
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)_listener != (Object)null)
			{
				((Behaviour)_listener).enabled = _listenerWas;
			}
		}
		catch
		{
		}
		_listener = null;
		RestoreVoices();
	}

	public static void Update()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled)
		{
			return;
		}
		if (_epoch != World.Epoch || (Object)(object)_go == (Object)null || (Object)(object)_view == (Object)null)
		{
			Stop();
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Transform transform = _go.transform;
		if ((int)Cursor.lockState == 1)
		{
			_yaw += Input.GetAxis("Mouse X") * 2.2f;
			_pitch = Mathf.Clamp(_pitch - Input.GetAxis("Mouse Y") * 2.2f, -89f, 89f);
		}
		transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			Speed = Mathf.Clamp(Speed * (1f + Mathf.Sign(axis) * 0.15f), 0.5f, 200f);
		}
		Vector3 val = Vector3.zero;
		if (Input.GetKey((KeyCode)119))
		{
			val += transform.forward;
		}
		if (Input.GetKey((KeyCode)115))
		{
			val -= transform.forward;
		}
		if (Input.GetKey((KeyCode)100))
		{
			val += transform.right;
		}
		if (Input.GetKey((KeyCode)97))
		{
			val -= transform.right;
		}
		if (Input.GetKey((KeyCode)101) || Input.GetKey((KeyCode)32))
		{
			val += Vector3.up;
		}
		if (Input.GetKey((KeyCode)113))
		{
			val -= Vector3.up;
		}
		if (val.sqrMagnitude > 1f)
		{
			val.Normalize();
		}
		float num = Speed * (Input.GetKey((KeyCode)304) ? 3f : 1f) * (Input.GetKey((KeyCode)306) ? 0.25f : 1f);
		_velocity = Vector3.Lerp(_velocity, val * num, 1f - Mathf.Exp(-10f * unscaledDeltaTime));
		transform.position += _velocity * unscaledDeltaTime;
		if (((Behaviour)_view).enabled)
		{
			((Behaviour)_view).enabled = false;
		}
		if ((Object)(object)_locomotion != (Object)null && _locomotion.enabled)
		{
			_locomotion.enabled = false;
		}
		if (MoveAudio)
		{
			if ((Object)(object)_listener == (Object)null)
			{
				AttachAudio();
			}
			else if (((Behaviour)_listener).enabled)
			{
				((Behaviour)_listener).enabled = false;
			}
			if (Time.unscaledTime >= _nextVoiceScan)
			{
				_nextVoiceScan = Time.unscaledTime + 1f;
				BoostVoices();
			}
		}
		else if (_origVoiceFar.Count > 0 || (Object)(object)_listener != (Object)null)
		{
			RestoreAudio();
		}
	}

	private static void Say(string s)
	{
		MelonLogger.Msg("[Karma] Freecam: " + s);
		try
		{
			VRConsole.Log("Freecam: " + s);
		}
		catch
		{
		}
	}
}
