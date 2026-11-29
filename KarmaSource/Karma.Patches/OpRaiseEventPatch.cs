using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using Karma.Modules;
using MelonLoader;
using Newtonsoft.Json;
using Photon.Client;
using UnityEngine;

namespace Karma.Patches;

internal class OpRaiseEventPatch
{
	public static Dictionary<byte, string> EventsToLog = new Dictionary<byte, string>();

	public static List<string> SerilizedUSpeaks = new List<string>();

	public static List<string> SerilizedFlatBuffer = new List<string>();

	public static float LogAllUntil;

	public static bool Event(byte __0, Object __1, RaiseEventOptions __2, SendOptions __3)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__0 == 1 && !MicBoost.Busy)
			{
				MicBoost.OnVoice(__1, __2, __3);
			}
			if (Time.realtimeSinceStartup < LogAllUntil && __0 != 1 && __0 != 7 && __0 != 8 && __0 != 9 && __0 != 12)
			{
				string text;
				try
				{
					text = JsonConvert.SerializeObject(Global.FromIl2Cpp<object>(__1));
				}
				catch (Exception ex)
				{
					text = "<unserializable " + ((__1 == null) ? "null" : ((object)__1).GetType().Name) + ": " + ex.GetType().Name + ">";
				}
				if (text != null && text.Length > 1500)
				{
					text = text.Substring(0, 1500) + "...";
				}
				MelonLogger.Msg($"[Karma] OUT-EVENT {__0}: {text}");
			}
			if (Config.Invisibility && (__0 == 12 || __0 == 7 || __0 == 9 || __0 == 6))
			{
				return false;
			}
			if (Config.NoInstantiate && __0 == 202)
			{
				__2.field_Public_ReceiverGroup_0 = (ReceiverGroup)2;
			}
			if (EventsToLog.ContainsKey(__0))
			{
				if (Config.VRLogs)
				{
					VRConsole.Log("[" + Global.Colorize(__0.ToString()) + "] " + Global.Colorize(EventsToLog[__0]) + " byte[" + Global.Colorize(Global.FromIl2Cpp<byte[]>(__1).Length.ToString()) + "]", VRConsole.Type.OpRaiseEvent);
				}
				if (Config.DesktopLogs)
				{
					Logger.Log($"[{__0}] {EventsToLog[__0]} byte[{Global.FromIl2Cpp<byte[]>(__1).Length}]", Logger.Type.OpRaiseEvent);
				}
				if (Config.Logger)
				{
					Logger.Log($"\n[OpRaiseEvent {__0}]\nData: [{JsonConvert.SerializeObject(Global.FromIl2Cpp<object>(__1), Formatting.Indented)}]\nBytes: {Global.FromIl2Cpp<byte[]>(__1).ToByteString()}", Logger.Type.OpRaiseEvent);
				}
			}
			switch (__0)
			{
			case 210:
				PlayerExtensions.HeldPickup = Global.FromIl2Cpp<int[]>(__1)[0];
				break;
			case 5:
				return !Config.MasterLockRoom;
			case 7:
				if (PhotonAnimations.RecordMyself)
				{
					byte[] value2 = Global.FromIl2Cpp<byte[]>(__1);
					if (BitConverter.ToInt32(value2, 0) == int.Parse(PlayerExtensions.GetLocalPlayer().field_Private_VRCPlayerApi_0.playerId + "00001"))
					{
						string item = JsonConvert.SerializeObject(value2).Replace("\"", "");
						SerilizedFlatBuffer.Add(item);
					}
				}
				break;
			case 1:
				if (PhotonMediaPlayer.RecordMyself)
				{
					object value = Global.FromIl2Cpp<object>(__1);
					SerilizedUSpeaks.Add(JsonConvert.SerializeObject(value).Replace("\"", ""));
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			if (Config.Debug)
			{
				Logger.Log(ex2.ToString(), Logger.Type.Error);
			}
		}
		return true;
	}
}
