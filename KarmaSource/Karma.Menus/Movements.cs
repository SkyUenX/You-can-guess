using Il2Cpp;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class Movements
{
	public static MenuPage Page;

	public static ToggleButton Fly;

	public static ToggleButton NoClip;

	public static ToggleButton Freecam;

	public static ToggleButton WalkAnim;

	public static ToggleButton RunAnim;

	private static void SyncLoco()
	{
		LocoAnim.Mode current = LocoAnim.Current;
		try
		{
			WalkAnim?.SetToggleState(current == LocoAnim.Mode.Walk, invoke: false);
		}
		catch
		{
		}
		try
		{
			RunAnim?.SetToggleState(current == LocoAnim.Mode.Run, invoke: false);
		}
		catch
		{
		}
	}

	public static void Initialize()
	{
		Page = new MenuPage("Movements");
		ButtonCategory buttonCategory = Page.AddCategory("Toggles");
		Fly = buttonCategory.AddToggleButton("Fly", () =>
		{
			Config.Fly = true;
		}, () =>
		{
			Config.Fly = false;
		}, "Ability to fly.");
		NoClip = buttonCategory.AddToggleButton("No-Clip", () =>
		{
			Config.NoClip = true;
			((Collider)((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).gameObject.GetComponent<CharacterController>()).enabled = false;
			Fly.SetToggleState(state: true, invoke: true);
		}, () =>
		{
			Config.NoClip = false;
			((Collider)((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).gameObject.GetComponent<CharacterController>()).enabled = true;
		}, "Ability to fly.");
		buttonCategory.AddToggleButton("Speed Boost", () =>
		{
			Config.SpeedBoost = true;
		}, () =>
		{
			Config.SpeedBoost = false;
			Movement.LocomotionController.field_Public_Single_0 = WorldUtils.DefaultSpeedSprintValue;
			Movement.LocomotionController.field_Public_Single_1 = WorldUtils.DefaultSpeedSideStepValue;
			Movement.LocomotionController.field_Public_Single_2 = WorldUtils.DefaultSpeedWalkValue;
		}, "Speed boost.");
		buttonCategory.AddToggleButton("Jump Boost", () =>
		{
			Config.JumpBoost = true;
		}, () =>
		{
			Config.JumpBoost = false;
			Movement.LocomotionController.field_Public_Single_3 = 4f;
		}, "Jump boost.");
		Freecam = buttonCategory.AddToggleButton("Freecam", () =>
		{
			Karma.Modules.Freecam.Set(on: true);
		}, () =>
		{
			Karma.Modules.Freecam.Set(on: false);
		}, "Fly your view around while your body stays put (desktop). WASD / E / Q, Shift faster, scroll for speed.");
		buttonCategory.AddToggleButton("Freecam\nAudio", () =>
		{
			Karma.Modules.Freecam.MoveAudio = true;
		}, () =>
		{
			Karma.Modules.Freecam.MoveAudio = false;
		}, "Hear from where the freecam is: fly up to someone and you hear them. On by default.", saveInConfig: true, Karma.Modules.Freecam.MoveAudio, "FreecamAudio");
		WalkAnim = buttonCategory.AddToggleButton("Walk\nAnim", () =>
		{
			LocoAnim.SetWalk(on: true);
			SyncLoco();
		}, () =>
		{
			LocoAnim.SetWalk(on: false);
			SyncLoco();
		}, "Play your avatar's walk animation standing still (WASD keeps it going).");
		RunAnim = buttonCategory.AddToggleButton("Run\nAnim", () =>
		{
			LocoAnim.SetRun(on: true);
			SyncLoco();
		}, () =>
		{
			LocoAnim.SetRun(on: false);
			SyncLoco();
		}, "Play your avatar's run animation standing still (WASD keeps it going).");
		buttonCategory.AddToggleButton("Blink", () =>
		{
			Config.Blink = true;
		}, () =>
		{
			Config.Blink = false;
		}, "You will be invisible while moving, others will see you teleporting around.");
		Page.AddCategory("Values");
		Page.AddSlider("Fly Speed", "Set the fly speed", (float Value) =>
		{
			Config.FlySpeed = Value;
		}, 1f, 100f, Config.FlySpeed, floor: false, percent: false);
		Page.AddSlider("Freecam Speed", "Freecam speed in metres per second (scroll while flying changes it too).", (float Value) =>
		{
			Karma.Modules.Freecam.Speed = Value;
		}, 0.5f, 60f, Karma.Modules.Freecam.Speed, floor: false, percent: false);
		Page.AddSlider("Speed Boost", "Set speed boost value", (float Value) =>
		{
			Config.SpeedBoostValue = Value;
		}, 5f, 100f, Config.SpeedBoostValue, floor: false, percent: false);
		Page.AddSlider("Jump Boost", "Set jump boost value", (float Value) =>
		{
			Config.JumpBoostValue = Value;
		}, 5f, 100f, Config.JumpBoostValue, floor: false, percent: false);
	}
}
