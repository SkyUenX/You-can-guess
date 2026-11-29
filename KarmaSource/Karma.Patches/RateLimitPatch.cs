using System;
using System.Collections.Generic;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Karma.Modules;
using MelonLoader;

namespace Karma.Patches;

internal static class RateLimitPatch
{
	public const byte EventLimits = 34;

	public const byte Chatbox = 43;

	public const byte Typing = 44;

	public const int Lifted = 1000;

	public static bool BypassChatbox = true;

	public static bool LiftAll;

	public static string LastTable = "";

	public static bool Event(EventData __0)
	{
		try
		{
			if (__0 != null)
			{
				NetActivity.Seen(__0.Sender, __0.Code);
			}
		}
		catch
		{
		}
		try
		{
			EventLogs.OnEvent(__0);
		}
		catch
		{
		}
		try
		{
			if (__0 == null || __0.Code != 34)
			{
				return true;
			}
			Dictionary<byte, int> val = Table(__0.CustomData);
			if (val == null)
			{
				MelonLogger.Warning("[Karma] event 34: no limit table found, left as sent");
				return true;
			}
			LastTable = Describe(val);
			MelonLogger.Msg("[Karma] event 34 server limits: " + LastTable);
			if (!BypassChatbox && !LiftAll)
			{
				return true;
			}
			List<byte> list = new List<byte>();
			Enumerator<byte, int> enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<byte, int> current = enumerator.Current;
				if ((LiftAll || current.Key == 43 || current.Key == 44) && current.Value < 1000)
				{
					list.Add(current.Key);
				}
			}
			foreach (byte item in list)
			{
				val[item] = 1000;
			}
			MelonLogger.Msg("[Karma] event 34: " + ((list.Count == 0) ? "nothing to lift" : ("lifted " + string.Join(",", list) + " to " + 1000)));
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] event 34 left as sent: " + ex.Message);
		}
		return true;
	}

	private static Dictionary<byte, int> Table(Object data)
	{
		if (data == null)
		{
			return null;
		}
		Dictionary<byte, Object> val = ((Il2CppObjectBase)data).TryCast<Dictionary<byte, Object>>();
		if (val != null)
		{
			Enumerator<byte, Object> enumerator = val.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Object value = enumerator.Current.Value;
				Dictionary<byte, int> val2 = ((value != null) ? ((Il2CppObjectBase)value).TryCast<Dictionary<byte, int>>() : null);
				if (val2 != null)
				{
					return val2;
				}
			}
			return null;
		}
		return ((Il2CppObjectBase)data).TryCast<Dictionary<byte, int>>();
	}

	private static string Describe(Dictionary<byte, int> table)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Enumerator<byte, int> enumerator = table.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<byte, int> current = enumerator.Current;
			stringBuilder.Append(current.Key).Append('=').Append(current.Value)
				.Append(' ');
		}
		return stringBuilder.ToString().Trim();
	}
}
