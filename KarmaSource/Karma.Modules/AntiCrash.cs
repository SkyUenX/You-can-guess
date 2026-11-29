using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDKBase;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using UnityEngine;

namespace Karma.Modules;

internal class AntiCrash
{
	public static List<int> LocalBlocks = new List<int>();

	private static Vector3 _lastGood;

	private static bool _haveGood;

	private static bool Bad(float v)
	{
		if (!float.IsNaN(v) && !float.IsInfinity(v) && !(v > 2000f))
		{
			return v < -2000f;
		}
		return true;
	}

	private static string GetClosestPlayerName()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		VRCPlayerApi localPlayer = Networking.LocalPlayer;
		if (localPlayer == null)
		{
			return null;
		}
		Vector3 position = localPlayer.GetPosition();
		float num = float.MaxValue;
		string result = null;
		List<VRCPlayerApi> allPlayers = VRCPlayerApi.AllPlayers;
		if (allPlayers == null)
		{
			return null;
		}
		for (int i = 0; i < allPlayers.Count; i++)
		{
			VRCPlayerApi val = allPlayers[i];
			if (val != null && val.IsValid() && !val.isLocal)
			{
				float num2 = Vector3.Distance(val.GetPosition(), position);
				if (num2 < num)
				{
					num = num2;
					result = val.displayName;
				}
			}
		}
		return result;
	}

	public static void Update()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		VRCPlayerApi localPlayer = Networking.LocalPlayer;
		if (localPlayer == null || !localPlayer.IsValid())
		{
			return;
		}
		if (Config.AntiTheft && (Object)(object)PlayerExtensions.GetHeldPickup() != (Object)null)
		{
			PlayerExtensions.GetHeldPickup().TakeOwnership();
		}
		if (!Config.AntiInfinity)
		{
			return;
		}
		try
		{
			Vector3 velocity = localPlayer.GetVelocity();
			if (Bad(velocity.x) || Bad(velocity.y) || Bad(velocity.z) || velocity.magnitude > 1000f)
			{
				localPlayer.SetVelocity(Vector3.zero);
			}
		}
		catch
		{
		}
		Vector3 position = localPlayer.GetPosition();
		if (!Bad(position.x) && !Bad(position.y) && !Bad(position.z))
		{
			_lastGood = position;
			_haveGood = true;
			return;
		}
		try
		{
			KarmaInteract.Attached = false;
		}
		catch
		{
		}
		Vector3 val = (_haveGood ? _lastGood : Vector3.zero);
		localPlayer.TeleportTo(val, localPlayer.GetRotation());
		try
		{
			localPlayer.SetVelocity(Vector3.zero);
		}
		catch
		{
		}
		string closestPlayerName = GetClosestPlayerName();
		if (closestPlayerName != null)
		{
			if (Config.CrasherLogs)
			{
				VRConsole.Log(Global.Colorize(closestPlayerName) + " tried to crash you by sending you to infinity.", VRConsole.Type.Crasher);
				Logger.Log(closestPlayerName + " tried to crash you by sending you to infinity.", Logger.Type.Crasher);
			}
		}
		else if (Config.CrasherLogs)
		{
			VRConsole.Log("Prevented a player from crashing you by sending you to infinity.", VRConsole.Type.Crasher);
			Logger.Log("Prevented a player from crashing you by sending you to infinity.", Logger.Type.Crasher);
		}
	}
}
