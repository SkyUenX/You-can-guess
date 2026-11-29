using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;

namespace Karma.Modules.Rotator;

internal static class Prefs
{
	internal static MelonPreferences_Category Category;

	internal static MelonPreferences_Entry<bool> HotkeysEnabled;

	internal static MelonPreferences_Entry<KeyCode> ToggleKey;

	internal static MelonPreferences_Entry<float> RotationSpeed;

	internal static MelonPreferences_Entry<float> FlightSpeed;

	internal static MelonPreferences_Entry<bool> InvertPitch;

	internal static MelonPreferences_Entry<bool> JanNyaaControls;

	internal static MelonPreferences_Entry<bool> NoClip;

	internal static MelonPreferences_Entry<bool> DisableNearStaff;

	internal static MelonPreferences_Entry<bool> SyncTracking;

	internal static MelonPreferences_Entry<bool> FlightEnabled;

	internal static MelonPreferences_Entry<bool> LockHips;

	internal static MelonPreferences_Entry<bool> HeadLook;

	internal static MelonPreferences_Entry<bool> KeepIk;

	private static MelonPreferences_Entry<bool> _mouseLookMigrated;

	internal static MelonPreferences_Entry<bool> MouseLook;

	internal static MelonPreferences_Entry<bool> MouseTurnsBody;

	internal static MelonPreferences_Entry<float> MouseSensitivity;

	internal static MelonPreferences_Entry<bool> InvertMouseY;

	internal static void Init()
	{
		if (Category == null)
		{
			Category = MelonPreferences.CreateCategory("KarmaPlayerRotator", "Karma Player Rotator");
			HotkeysEnabled = Category.CreateEntry<bool>("HotkeysEnabled", true, "Hotkeys enabled", "Ctrl + ToggleKey toggles rotation, Ctrl + Shift + ToggleKey toggles flying, Ctrl + Shift + B does a barrel roll", false, false, (ValueValidator)null, (string)null);
			ToggleKey = Category.CreateEntry<KeyCode>("ToggleKey", (KeyCode)103, "Toggle key", "Pressed together with Left Ctrl", false, false, (ValueValidator)null, (string)null);
			RotationSpeed = Category.CreateEntry<float>("RotationSpeed", 180f, "Rotation speed", "Degrees per second", false, false, (ValueValidator)null, (string)null);
			FlightEnabled = Category.CreateEntry<bool>("FlightEnabled", true, "Flying while rotating", "false = rotate in place (WASD / Space / Ctrl do nothing). Ctrl + Shift + G toggles it.", false, false, (ValueValidator)null, (string)null);
			FlightSpeed = Category.CreateEntry<float>("FlightSpeed", 5f, "Flight speed", "Meters per second (Shift doubles it)", false, false, (ValueValidator)null, (string)null);
			InvertPitch = Category.CreateEntry<bool>("InvertPitch", false, "Invert pitch", "Invert the pitch axis", false, false, (ValueValidator)null, (string)null);
			JanNyaaControls = Category.CreateEntry<bool>("JanNyaaControls", false, "JanNyaa control scheme", "false = camera based (default), true = local player based", false, false, (ValueValidator)null, (string)null);
			NoClip = Category.CreateEntry<bool>("NoClip", true, "No-clip on desktop", "Disable your collider while rotating on desktop", false, false, (ValueValidator)null, (string)null);
			DisableNearStaff = Category.CreateEntry<bool>("DisableNearStaff", true, "Auto-disable near staff", "Turn rotation off when a VRChat staff/moderator is in the instance", false, false, (ValueValidator)null, (string)null);
			SyncTracking = Category.CreateEntry<bool>("SyncTracking", false, "Sync tracking (rotation.sync)", "Every 100 ms call TeleportTo(position, rotation) so VRChat's tracking follows the rotated body. Try this in VR.", false, false, (ValueValidator)null, (string)null);
			MouseLook = Category.CreateEntry<bool>("MouseLook", true, "Mouse look while rotating", "Desktop: mouse turns your body / tilts your view while rotating. Middle click recenters.", false, false, (ValueValidator)null, (string)null);
			MouseTurnsBody = Category.CreateEntry<bool>("MouseTurnsBody", true, "Mouse turns body", "true = mouse left/right turns your body (like normal VRChat), false = it only turns the camera", false, false, (ValueValidator)null, (string)null);
			MouseSensitivity = Category.CreateEntry<float>("MouseSensitivity", 2f, "Mouse look sensitivity", "Degrees per unit of mouse movement", false, false, (ValueValidator)null, (string)null);
			InvertMouseY = Category.CreateEntry<bool>("InvertMouseY", false, "Invert mouse Y", "Invert vertical mouse look", false, false, (ValueValidator)null, (string)null);
			KeepIk = Category.CreateEntry<bool>("KeepIk", true, "Keep VRChat IK", "Leave AnimationController/HeadAndHandIK on while rotating (head and hands follow you)", false, false, (ValueValidator)null, (string)null);
			HeadLook = Category.CreateEntry<bool>("HeadLook", true, "Head follows view", "While rotating, your head and neck turn to look where you look (up/down and side to side)", false, false, (ValueValidator)null, (string)null);
			LockHips = Category.CreateEntry<bool>("LockHips", true, "Lock hips", "Hold the hips straight with the body while rotating so they don't twist or bend", false, false, (ValueValidator)null, (string)null);
			_mouseLookMigrated = Category.CreateEntry<bool>("MouseLookFixV2", false, "", "", true, false, (ValueValidator)null, (string)null);
			if (!_mouseLookMigrated.Value)
			{
				MouseLook.Value = true;
				_mouseLookMigrated.Value = true;
			}
		}
	}

	internal static void Save()
	{
		MelonPreferences_Category category = Category;
		if (category != null)
		{
			category.SaveToFile(false);
		}
	}
}
