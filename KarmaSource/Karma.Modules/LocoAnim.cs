using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using MelonLoader;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Karma.Modules;

internal static class LocoAnim
{
	internal enum Mode
	{
		Off,
		Walk,
		Run
	}

	private sealed class Layer
	{
		public AnimatorControllerPlayable Playable;

		public bool VelX;

		public bool VelZ;

		public bool VelMag;

		public bool Grounded;

		public bool Upright;
	}

	private const float WalkSpeed = 2f;

	private const float RunSpeed = 4f;

	private static bool _patched;

	private static bool _loggedWriteErr;

	private static IntPtr _controller;

	private static float _rescanAt;

	private static readonly List<Layer> _layers = new List<Layer>();

	private static readonly int HVelX = Animator.StringToHash("VelocityX");

	private static readonly int HVelZ = Animator.StringToHash("VelocityZ");

	private static readonly int HVelMag = Animator.StringToHash("VelocityMagnitude");

	private static readonly int HGrounded = Animator.StringToHash("Grounded");

	private static readonly int HUpright = Animator.StringToHash("Upright");

	internal static Mode Current { get; private set; }

	internal static void Install(Harmony harmony)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		if (_patched)
		{
			return;
		}
		_patched = true;
		try
		{
			MethodInfo method = typeof(AvatarPlayableController).GetMethod("Update");
			HarmonyMethod val = new HarmonyMethod(typeof(LocoAnim).GetMethod("Postfix", BindingFlags.Static | BindingFlags.NonPublic));
			harmony.Patch((MethodBase)method, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Walk/Run Anim: couldn't hook AvatarPlayableController.Update: " + ex.Message);
		}
	}

	internal static void SetWalk(bool on)
	{
		Set(on ? Mode.Walk : ((Current != Mode.Walk) ? Current : Mode.Off));
	}

	internal static void SetRun(bool on)
	{
		Set(on ? Mode.Run : ((Current != Mode.Run) ? Current : Mode.Off));
	}

	private static void Set(Mode m)
	{
		if (m == Mode.Off && Current != Mode.Off)
		{
			ResetToIdle();
		}
		Current = m;
		MelonLogger.Msg("[Karma] Locomotion anim: " + m);
		if (m == Mode.Off)
		{
			Forget();
		}
	}

	private static void ResetToIdle()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		AvatarPlayableController val = LocalController();
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		if (((Il2CppObjectBase)val).Pointer != _controller || _layers.Count == 0)
		{
			Scan(val);
		}
		for (int num = _layers.Count - 1; num >= 0; num--)
		{
			Layer layer = _layers[num];
			try
			{
				if (!PlayableExtensions.IsValid<AnimatorControllerPlayable>(layer.Playable))
				{
					continue;
				}
			}
			catch
			{
				continue;
			}
			if (layer.VelZ)
			{
				Write(layer.Playable, HVelZ, 0f);
			}
			if (layer.VelX)
			{
				Write(layer.Playable, HVelX, 0f);
			}
			if (layer.VelMag)
			{
				Write(layer.Playable, HVelMag, 0f);
			}
		}
	}

	internal static void OnWorldChanged()
	{
		Forget();
	}

	private static void Forget()
	{
		_layers.Clear();
		_controller = IntPtr.Zero;
	}

	internal static void Tick()
	{
		if (Current != Mode.Off)
		{
			Apply(LocalController());
		}
	}

	internal static void LateTick()
	{
		if (Current != Mode.Off)
		{
			Apply(LocalController());
		}
	}

	private static void Postfix(AvatarPlayableController __instance)
	{
		if (Current == Mode.Off || (Object)(object)__instance == (Object)null)
		{
			return;
		}
		try
		{
			AvatarPlayableController val = LocalController();
			if ((Object)(object)val != (Object)null && ((Il2CppObjectBase)val).Pointer == ((Il2CppObjectBase)__instance).Pointer)
			{
				Apply(val);
			}
		}
		catch
		{
		}
	}

	private static void Apply(AvatarPlayableController apc)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)apc == (Object)null)
		{
			return;
		}
		if (((Il2CppObjectBase)apc).Pointer != _controller || (_layers.Count == 0 && Time.unscaledTime >= _rescanAt))
		{
			Scan(apc);
		}
		float v = ((Current == Mode.Run) ? 4f : 2f);
		for (int num = _layers.Count - 1; num >= 0; num--)
		{
			Layer layer = _layers[num];
			try
			{
				if (!PlayableExtensions.IsValid<AnimatorControllerPlayable>(layer.Playable))
				{
					_layers.RemoveAt(num);
					continue;
				}
			}
			catch
			{
				_layers.RemoveAt(num);
				continue;
			}
			if (layer.VelZ)
			{
				Write(layer.Playable, HVelZ, v);
			}
			if (layer.VelX)
			{
				Write(layer.Playable, HVelX, 0f);
			}
			if (layer.VelMag)
			{
				Write(layer.Playable, HVelMag, v);
			}
			if (layer.Grounded)
			{
				WriteBool(layer.Playable, HGrounded, v: true);
			}
			if (layer.Upright)
			{
				Write(layer.Playable, HUpright, 1f);
			}
		}
	}

	private static void Write(AnimatorControllerPlayable acp, int hash, float v)
	{
		try
		{
			acp.SetFloat(hash, v);
		}
		catch (Exception ex)
		{
			if (!_loggedWriteErr)
			{
				_loggedWriteErr = true;
				MelonLogger.Warning("[Karma] Walk/Run Anim: SetFloat failed: " + ex.Message);
			}
		}
	}

	private static void WriteBool(AnimatorControllerPlayable acp, int hash, bool v)
	{
		try
		{
			acp.SetBool(hash, v);
		}
		catch (Exception ex)
		{
			if (!_loggedWriteErr)
			{
				_loggedWriteErr = true;
				MelonLogger.Warning("[Karma] Walk/Run Anim: SetBool failed: " + ex.Message);
			}
		}
	}

	private static AvatarPlayableController LocalController()
	{
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if ((Object)(object)field_Internal_Static_VRCPlayer_ == (Object)null)
		{
			return null;
		}
		Transform val = ((Component)field_Internal_Static_VRCPlayer_).transform.Find("AnimationController/PlayableController");
		if (!((Object)(object)val != (Object)null))
		{
			return ((Component)field_Internal_Static_VRCPlayer_).GetComponentInChildren<AvatarPlayableController>();
		}
		return ((Component)val).GetComponent<AvatarPlayableController>();
	}

	private static void Scan(AvatarPlayableController apc)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		_controller = ((Il2CppObjectBase)apc).Pointer;
		_rescanAt = Time.unscaledTime + 1f;
		_layers.Clear();
		PlayableGraph field_Private_PlayableGraph_;
		try
		{
			field_Private_PlayableGraph_ = apc.field_Private_PlayableGraph_0;
			if (!field_Private_PlayableGraph_.IsValid())
			{
				return;
			}
		}
		catch
		{
			return;
		}
		int rootPlayableCount = field_Private_PlayableGraph_.GetRootPlayableCount();
		HashSet<string> seen = new HashSet<string>();
		for (int i = 0; i < rootPlayableCount; i++)
		{
			Playable rootPlayable = field_Private_PlayableGraph_.GetRootPlayable(i);
			Walk(rootPlayable.GetHandle(), 0, seen);
		}
		MelonLogger.Msg("[Karma] Walk/Run Anim: driving " + _layers.Count + " avatar layer(s).");
	}

	private static void Walk(PlayableHandle h, int depth, HashSet<string> seen)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (depth > 16 || !h.IsValid())
		{
			return;
		}
		Type playableType = h.GetPlayableType();
		if (playableType != (Type)null && playableType.FullName == "UnityEngine.Animations.AnimatorControllerPlayable")
		{
			AnimatorControllerPlayable playable = new AnimatorControllerPlayable(h);
			Layer layer = new Layer
			{
				Playable = playable
			};
			int parameterCount = playable.GetParameterCount();
			for (int i = 0; i < parameterCount; i++)
			{
				switch (playable.GetParameter(i).name)
				{
				case "VelocityX":
					layer.VelX = true;
					break;
				case "VelocityZ":
					layer.VelZ = true;
					break;
				case "VelocityMagnitude":
					layer.VelMag = true;
					break;
				case "Grounded":
					layer.Grounded = true;
					break;
				case "Upright":
					layer.Upright = true;
					break;
				}
			}
			if ((layer.VelX || layer.VelZ || layer.VelMag || layer.Grounded || layer.Upright) && seen.Add(HandleKey(h)))
			{
				_layers.Add(layer);
			}
		}
		int inputCount = h.GetInputCount();
		for (int j = 0; j < inputCount; j++)
		{
			Walk(h.GetInputHandle(j), depth + 1, seen);
		}
	}

	private static string HandleKey(PlayableHandle h)
	{
		try
		{
			return h.m_Handle + ":" + h.m_Version;
		}
		catch
		{
			return Guid.NewGuid().ToString();
		}
	}
}
