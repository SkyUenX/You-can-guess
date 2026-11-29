using Karma.Api;
using Karma.Modules.Rotator;
using MelonLoader;

namespace Karma.Menus;

internal class PlayerRotatorMenu
{
	public static MenuPage Page;

	private static ToggleButton _rotate;

	public static void Initialize()
	{
		RotatorModule.EnsureInit();
		Page = new MenuPage("Player Rotator");
		ButtonCategory buttonCategory = Page.AddCategory("Player Rotator");
		_rotate = buttonCategory.AddToggleButton("Rotation", () =>
		{
			RotatorModule.SetRotating(on: true);
		}, () =>
		{
			RotatorModule.SetRotating(on: false);
		}, "Rotate and fly your whole body (Ctrl+G).", saveInConfig: false, RotationSystem.Rotating);
		RotationSystem.RotatingChanged += (bool r) =>
		{
			try
			{
				_rotate.SetToggleState(r, invoke: false);
			}
			catch
			{
			}
		};
		buttonCategory.AddToggleButton("Flying", () =>
		{
			RotatorModule.SetFlight(on: true);
		}, () =>
		{
			RotatorModule.SetFlight(on: false);
		}, "WASD / Space / Ctrl fly while rotating (Ctrl+Shift+G).", saveInConfig: false, Prefs.FlightEnabled.Value);
		buttonCategory.AddSingleButton("Barrel\nRoll", () =>
		{
			RotatorModule.BarrelRoll();
		}, "Do a barrel roll (Ctrl+Shift+B).");
		buttonCategory.AddSingleButton("Snap\nUpright", () =>
		{
			RotationSystem.Instance.SnapUpright();
		}, "Level your body again.");
		buttonCategory.AddToggleButton("Lock\nRotation", () =>
		{
			RotationSystem.LockRotation = true;
		}, () =>
		{
			RotationSystem.LockRotation = false;
		}, "Keep the current angle; only fly.", saveInConfig: false, RotationSystem.LockRotation);
		ButtonCategory cat = Page.AddCategory("Options");
		Pref(cat, "Mouse\nLook", Prefs.MouseLook, "Desktop: the mouse turns / tilts while rotating (middle click recenters).");
		Pref(cat, "VRChat\nIK", Prefs.KeepIk, "Keep HeadAndHandIK on while rotating (head / hands follow you).");
		Pref(cat, "Head\nIK", Prefs.HeadLook, "Your head and neck follow where you look while rotating.");
		Pref(cat, "Lock\nHips", Prefs.LockHips, "Hips stay straight with your body while rotating.");
		Pref(cat, "Mouse\nTurns Body", Prefs.MouseTurnsBody, "Mouse left / right turns your body (off: only the camera).");
		Pref(cat, "Invert\nPitch", Prefs.InvertPitch, "Invert the pitch keys / stick.");
		Pref(cat, "Invert\nMouse Y", Prefs.InvertMouseY, "Invert vertical mouse look.");
		Pref(cat, "JanNyaa\nControls", Prefs.JanNyaaControls, "Fly relative to your body (off: relative to the camera).");
		Pref(cat, "No-Clip\n(Desktop)", Prefs.NoClip, "Turn your collider off while rotating on desktop.");
		Pref(cat, "Sync\nTracking", Prefs.SyncTracking, "Every 100 ms re-sync VRChat's tracking to the rotated body (try in VR).");
		Pref(cat, "Off Near\nStaff", Prefs.DisableNearStaff, "Turn rotation off when VRChat staff are in the instance.");
		Pref(cat, "Hotkeys", Prefs.HotkeysEnabled, "Ctrl+G / Ctrl+Shift+G / Ctrl+Shift+B.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Speed");
		buttonCategory2.AddSlider("Rotation Speed", "Degrees per second.", (float v) =>
		{
			Prefs.RotationSpeed.Value = v;
			RotatorModule.Changed();
		}, 10f, 720f, Prefs.RotationSpeed.Value, floor: true, percent: false);
		buttonCategory2.AddSlider("Flight Speed", "Meters per second (Shift doubles it).", (float v) =>
		{
			Prefs.FlightSpeed.Value = v;
			RotatorModule.Changed();
		}, 0.5f, 50f, Prefs.FlightSpeed.Value, floor: false, percent: false);
		buttonCategory2.AddSlider("Mouse Sensitivity", "Degrees per unit of mouse movement.", (float v) =>
		{
			Prefs.MouseSensitivity.Value = v;
			RotatorModule.Changed();
		}, 0.1f, 10f, Prefs.MouseSensitivity.Value, floor: false, percent: false);
		Movements.Page.AddCategory("Player Rotator").AddSingleButton("Player\nRotator", () =>
		{
			Page.Open();
		}, "Rotate your whole body in any direction and fly (the PlayerRotator mod).", showJumpBadge: true);
	}

	private static void Pref(ButtonCategory cat, string text, MelonPreferences_Entry<bool> entry, string tooltip)
	{
		cat.AddToggleButton(text, () =>
		{
			entry.Value = true;
			RotatorModule.Changed();
		}, () =>
		{
			entry.Value = false;
			RotatorModule.Changed();
		}, tooltip, saveInConfig: false, entry.Value);
	}
}
