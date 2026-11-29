using Il2CppVRC.SDKBase;
using UnityEngine;

namespace Karma.Modules.Rotator;

internal static class RotatorModule
{
	private const float StaffCheckInterval = 2f;

	private static bool _init;

	private static float _nextStaffCheck;

	private static int _lastPlayerCount = -1;

	internal static void EnsureInit()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (_init)
		{
			return;
		}
		_init = true;
		Prefs.Init();
		RotationSystem.ApplyControlSchemePreference();
		RotationSystem.RotatingChanged += (bool r) =>
		{
			if (!r)
			{
				_lastPlayerCount = -1;
			}
		};
		Utilities.Logger.Msg($"Player Rotator ready. Ctrl+{Prefs.ToggleKey.Value} toggles rotation, Ctrl+Shift+{Prefs.ToggleKey.Value} flying, Ctrl+Shift+B barrel roll.");
	}

	internal static void OnUpdate()
	{
		EnsureInit();
		HandleHotkeys();
		RotationSystem.Instance.OnUpdate();
		CheckForStaff();
	}

	internal static void OnLateUpdate()
	{
		if (_init)
		{
			RotationSystem.Instance.OnLateUpdate();
		}
	}

	internal static void OnSceneLoaded()
	{
		if (_init)
		{
			RotationSystem.Instance.OnLeftWorld();
			RotationSystem.LockRotation = false;
			_lastPlayerCount = -1;
		}
	}

	internal static void SetRotating(bool on)
	{
		EnsureInit();
		RotationSystem.Instance.Toggle(on);
	}

	internal static void SetFlight(bool on)
	{
		EnsureInit();
		Prefs.FlightEnabled.Value = on;
		Prefs.Save();
		Utilities.Logger.Msg("Rotator flying " + (on ? "on" : "off"));
	}

	internal static void BarrelRoll()
	{
		EnsureInit();
		if (!RotationSystem.BarrelRolling)
		{
			RotationSystem.Instance.BarrelRoll();
		}
	}

	internal static void Changed()
	{
		EnsureInit();
		Prefs.Save();
		RotationSystem.ApplyControlSchemePreference();
		RotationSystem.Instance.UpdateSettings();
	}

	private static void HandleHotkeys()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!Prefs.HotkeysEnabled.Value || !Input.GetKey((KeyCode)306))
		{
			return;
		}
		bool key = Input.GetKey((KeyCode)304);
		if (Input.GetKeyDown(Prefs.ToggleKey.Value))
		{
			if (key)
			{
				SetFlight(!Prefs.FlightEnabled.Value);
			}
			else
			{
				RotationSystem.Instance.Toggle(!RotationSystem.Rotating);
			}
		}
		if ((!RotationSystem.BarrelRolling & key) && Input.GetKeyDown((KeyCode)98))
		{
			RotationSystem.Instance.BarrelRoll();
		}
	}

	private static void CheckForStaff()
	{
		if (!RotationSystem.Rotating || !Prefs.DisableNearStaff.Value || Time.unscaledTime < _nextStaffCheck)
		{
			return;
		}
		_nextStaffCheck = Time.unscaledTime + 2f;
		int num;
		try
		{
			num = VRCPlayerApi.AllPlayers?.Count ?? 0;
		}
		catch
		{
			return;
		}
		if (num != _lastPlayerCount)
		{
			_lastPlayerCount = num;
			if (Utilities.AnyStaffInInstance())
			{
				Utilities.Logger.Warning("VRChat staff in the instance, turning rotation off.");
				RotationSystem.LockRotation = false;
				RotationSystem.Instance.Toggle(state: false);
			}
		}
	}
}
