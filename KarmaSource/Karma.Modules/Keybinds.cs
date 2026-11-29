using System.Collections.Generic;
using System.Linq;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.Compat;
using Karma.Console;
using Karma.Core;
using Karma.Exploits;
using Karma.Menus;
using UnityEngine;

namespace Karma.Modules;

internal class Keybinds
{
	public static void Update()
	{
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		Zoom.Update();
		if (!Config.TeleportCursor || !Input.GetKey((KeyCode)306) || !Input.GetKeyDown((KeyCode)116))
		{
			if (Input.GetKey((KeyCode)306) && Input.GetKeyDown((KeyCode)48))
			{
				((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_0 = !((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_0;
				((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_1 = !((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_1;
				((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_2 = !((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_2;
				((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_3 = !((IEnumerable<DebugLogGui>)Resources.FindObjectsOfTypeAll<DebugLogGui>()).First().field_Public_Boolean_3;
			}
			else if (Input.GetKey((KeyCode)306) && Input.GetKeyDown((KeyCode)57))
			{
				((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_0 = !((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_0;
				((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_1 = !((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_1;
				((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_2 = !((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_2;
				((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_3 = !((IEnumerable<VRCNetworkGUI>)Resources.FindObjectsOfTypeAll<VRCNetworkGUI>()).First().field_Public_Boolean_3;
			}
			else if (Input.GetKey((KeyCode)306) && Input.GetKeyDown((KeyCode)108))
			{
				PrisonEscapeGame.ChaosAll = !PrisonEscapeGame.ChaosAll;
				VRConsole.Log("Prison Escape Chaos: " + (PrisonEscapeGame.ChaosAll ? "ON" : "OFF"));
			}
			else if (!Config.FlyKeybind || !Input.GetKey((KeyCode)306) || !Input.GetKeyDown((KeyCode)102))
			{
				if (!Config.EspKeybind || !Input.GetKey((KeyCode)306) || !Input.GetKeyDown((KeyCode)101))
				{
					if (!Config.ThirsPersonKeybind || !Input.GetKey((KeyCode)306) || !Input.GetKeyDown((KeyCode)9))
					{
						if (!Config.ThirsPersonKeybind || !ThirdPerson.Enabled)
						{
							return;
						}
						float axis = Input.GetAxis("Mouse ScrollWheel");
						if (!Input.GetKey((KeyCode)273))
						{
							if (!Input.GetKey((KeyCode)274))
							{
								if (!Input.GetKey((KeyCode)276))
								{
									if (Input.GetKey((KeyCode)275))
									{
										Transform transform = ThirdPerson.CameraObject1.transform;
										transform.position += ThirdPerson.CameraObject1.transform.right * 0.008f;
										Transform transform2 = ThirdPerson.CameraObject2.transform;
										transform2.position -= ThirdPerson.CameraObject2.transform.right * 0.008f;
									}
								}
								else
								{
									Transform transform3 = ThirdPerson.CameraObject1.transform;
									transform3.position -= ThirdPerson.CameraObject1.transform.right * 0.008f;
									Transform transform4 = ThirdPerson.CameraObject2.transform;
									transform4.position += ThirdPerson.CameraObject2.transform.right * 0.008f;
								}
							}
							else
							{
								Transform transform5 = ThirdPerson.CameraObject1.transform;
								transform5.position -= ThirdPerson.CameraObject1.transform.up * 0.008f;
								Transform transform6 = ThirdPerson.CameraObject2.transform;
								transform6.position -= ThirdPerson.CameraObject2.transform.up * 0.008f;
							}
						}
						else
						{
							Transform transform7 = ThirdPerson.CameraObject1.transform;
							transform7.position += ThirdPerson.CameraObject1.transform.up * 0.008f;
							Transform transform8 = ThirdPerson.CameraObject2.transform;
							transform8.position += ThirdPerson.CameraObject2.transform.up * 0.008f;
						}
						if (!(axis > 0f))
						{
							if (!(axis >= 0f))
							{
								Transform transform9 = ThirdPerson.CameraObject1.transform;
								transform9.position -= ThirdPerson.CameraObject1.transform.forward * 0.08f;
								Transform transform10 = ThirdPerson.CameraObject2.transform;
								transform10.position -= ThirdPerson.CameraObject2.transform.forward * 0.08f;
							}
						}
						else
						{
							Transform transform11 = ThirdPerson.CameraObject1.transform;
							transform11.position += ThirdPerson.CameraObject1.transform.forward * 0.08f;
							Transform transform12 = ThirdPerson.CameraObject2.transform;
							transform12.position += ThirdPerson.CameraObject2.transform.forward * 0.08f;
						}
					}
					else if (ThirdPerson.IsFirst)
					{
						if (!ThirdPerson.IsFirst || ThirdPerson.IsSecond)
						{
							if (ThirdPerson.IsSecond)
							{
								ThirdPerson.SetFirstPerson();
							}
						}
						else
						{
							ThirdPerson.SetFront();
						}
					}
					else
					{
						ThirdPerson.SetBehind();
					}
				}
				else if (Config.CapsuleEsp)
				{
					RoomGeneral.CapsuleESP.SetToggleState(state: false, invoke: true);
				}
				else
				{
					RoomGeneral.CapsuleESP.SetToggleState(state: true, invoke: true);
				}
			}
			else if (Config.Fly)
			{
				Movements.Fly.SetToggleState(state: false, invoke: true);
				Movements.NoClip.SetToggleState(state: false, invoke: true);
			}
			else
			{
				Movements.Fly.SetToggleState(state: true, invoke: true);
				Movements.NoClip.SetToggleState(state: true, invoke: true);
			}
		}
		else
		{
			Il2CppStructArray<RaycastHit> val = Physics.RaycastAll(new Ray(((Component)((Component)Camera.main).transform).transform.position, ((Component)((Component)Camera.main).transform).transform.forward));
			if (((Il2CppArrayBase<RaycastHit>)(object)val).Length > 0)
			{
				Transform transform13 = ((Component)VRCPlayer.field_Internal_Static_VRCPlayer_0).transform;
				RaycastHit val2 = ((Il2CppArrayBase<RaycastHit>)(object)val)[0];
				transform13.position = val2.point;
			}
		}
	}
}
