using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Patches;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Modules;

internal static class EventLogs
{
	public const byte Moderation = 33;

	private static readonly Dictionary<int, bool> _blockedBy = new Dictionary<int, bool>();

	private static readonly Dictionary<int, bool> _mutedBy = new Dictionary<int, bool>();

	private static string _sender;

	private static bool _named;

	public static bool ToChatbox;

	private const int ChatLines = 4;

	private static readonly List<string> _chat = new List<string>();

	private static readonly List<int> _chatCount = new List<int>();

	private static bool _chatDirty;

	private static float _nextChat;

	private static readonly Dictionary<IntPtr, int> _holders = new Dictionary<IntPtr, int>();

	private static List<VRCPickup> _pickups = new List<VRCPickup>();

	private static float _nextScan;

	private static float _nextCheck;

	private static float _scanGap = 3f;

	public static void OnEvent(EventData e)
	{
		if (e == null || e.Code != 33)
		{
			return;
		}
		try
		{
			Object customData = e.CustomData;
			Dictionary<byte, Object> val = ((customData != null) ? ((Il2CppObjectBase)customData).TryCast<Dictionary<byte, Object>>() : null);
			if (val != null && val.ContainsKey((byte)1))
			{
				int actor = Convert.ToInt32(val[(byte)1]);
				if (val.ContainsKey((byte)10))
				{
					Changed(_blockedBy, actor, Bool(val[(byte)10]), "Blocked", "Unblocked");
				}
				if (val.ContainsKey((byte)11))
				{
					Changed(_mutedBy, actor, Bool(val[(byte)11]), "Muted", "Unmuted");
				}
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				MelonLogger.Warning("[Karma] event 33: " + ex.Message);
			}
		}
	}

	private static bool Bool(Object o)
	{
		try
		{
			return Convert.ToBoolean(o);
		}
		catch
		{
			return false;
		}
	}

	private static void Changed(Dictionary<int, bool> state, int actor, bool now, string on, string off)
	{
		bool num = state.TryGetValue(actor, out var value) & value;
		state[actor] = now;
		if (num == now || !Config.ModerationLogs)
		{
			return;
		}
		string text = NameOf(actor);
		string text2 = (now ? on : off);
		VRConsole.Log(text2 + " by " + Global.Colorize(text) + ".");
		MelonLogger.Msg("[Karma] " + text2 + " by " + text);
		Chat(text2 + " by " + text);
		try
		{
			Types.Karmaplate karmaplate = actor.GetPlayerByActorId()?.GetKarmaplate();
			if ((Object)(object)karmaplate != (Object)null)
			{
				if (on == "Blocked")
				{
					karmaplate.BlockedTag.GameObject.SetActive(now);
				}
				else
				{
					karmaplate.MutedTag.GameObject.SetActive(now);
				}
			}
		}
		catch
		{
		}
	}

	private static string NameOf(int actor)
	{
		try
		{
			VRCPlayerApi playerById = VRCPlayerApi.GetPlayerById(actor);
			if (playerById != null)
			{
				return playerById.displayName;
			}
		}
		catch
		{
		}
		try
		{
			Player playerByActorId = actor.GetPlayerByActorId();
			if ((Object)(object)playerByActorId != (Object)null)
			{
				return playerByActorId.GetDisplayName();
			}
		}
		catch
		{
		}
		return "actor " + actor;
	}

	public static void ReceivePrefix(Player __0)
	{
		_sender = null;
		_named = false;
		if (!Config.UdonLogs)
		{
			return;
		}
		try
		{
			_sender = (((Object)(object)__0 != (Object)null) ? __0.GetDisplayName() : null);
		}
		catch
		{
		}
	}

	public static void ReceivePostfix(Dictionary<byte, Object> __1)
	{
		if (Config.UdonLogs && _sender != null)
		{
			if (!_named)
			{
				Log(_sender + " sent an Udon event", Global.Colorize(_sender) + " sent an Udon event.");
			}
			_sender = null;
		}
	}

	public static void DispatchPrefix(Component __0, string __1)
	{
		if (!Config.UdonLogs || _sender == null || string.IsNullOrEmpty(__1))
		{
			return;
		}
		_named = true;
		string text = "";
		try
		{
			if ((Object)(object)__0 != (Object)null)
			{
				text = " on " + ((Object)__0.gameObject).name;
			}
		}
		catch
		{
		}
		Log(_sender + " sent event " + __1 + text, Global.Colorize(_sender) + " sent event " + Global.Colorize(__1) + text + ".");
	}

	private static void Log(string plain, string coloured)
	{
		VRConsole.Log(coloured, VRConsole.Type.UdonSyncRunProgramAsRPC);
		MelonLogger.Msg("[Karma] " + plain);
		Chat(plain);
	}

	public static void Chat(string line)
	{
		if (!ToChatbox || string.IsNullOrEmpty(line))
		{
			return;
		}
		int num = _chat.Count - 1;
		if (num >= 0 && _chat[num] == line)
		{
			_chatCount[num]++;
		}
		else
		{
			_chat.Add(line);
			_chatCount.Add(1);
			while (_chat.Count > 4)
			{
				_chat.RemoveAt(0);
				_chatCount.RemoveAt(0);
			}
		}
		_chatDirty = true;
	}

	private static void FlushChat()
	{
		if (!ToChatbox || !_chatDirty)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < _nextChat)
		{
			return;
		}
		_nextChat = realtimeSinceStartup + ((RateLimitPatch.BypassChatbox || RateLimitPatch.LiftAll) ? 1f : 2.5f);
		List<string> list = new List<string>();
		int num = 0;
		for (int num2 = _chat.Count - 1; num2 >= 0; num2--)
		{
			string text = ((_chatCount[num2] > 1) ? (_chat[num2] + " x" + _chatCount[num2]) : _chat[num2]);
			if (num + text.Length + 1 > 144 && list.Count > 0)
			{
				break;
			}
			list.Insert(0, text);
			num += text.Length + 1;
		}
		if (MediaChatbox.Send(string.Join("\n", list)))
		{
			_chatDirty = false;
			MediaChatbox.HoldFor(10f);
		}
	}

	public static void Tick()
	{
		FlushChat();
		if (!Config.PickupLogs)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < _nextCheck)
		{
			return;
		}
		_nextCheck = unscaledTime + 0.25f;
		if (unscaledTime >= _nextScan)
		{
			_nextScan = unscaledTime + _scanGap;
			_scanGap = Mathf.Min(_scanGap * 1.6f, 30f);
			List<VRCPickup> list = new List<VRCPickup>();
			try
			{
				foreach (VRCPickup item in Object.FindObjectsOfType<VRCPickup>(false))
				{
					if ((Object)(object)item != (Object)null)
					{
						list.Add(item);
					}
				}
			}
			catch
			{
			}
			_pickups = list;
		}
		foreach (VRCPickup pickup in _pickups)
		{
			int num = -1;
			string text = null;
			IntPtr pointer;
			try
			{
				if ((Object)(object)pickup == (Object)null || ((Il2CppObjectBase)pickup).Pointer == IntPtr.Zero)
				{
					continue;
				}
				pointer = ((Il2CppObjectBase)pickup).Pointer;
				VRCPlayerApi val = (((VRC_Pickup)pickup).IsHeld ? ((VRC_Pickup)pickup).currentPlayer : null);
				if (val != null)
				{
					num = val.playerId;
					text = val.displayName;
				}
				goto IL_011e;
			}
			catch
			{
			}
			continue;
			IL_011e:
			if (!_holders.TryGetValue(pointer, out var value))
			{
				_holders[pointer] = num;
			}
			else
			{
				if (value == num)
				{
					continue;
				}
				_holders[pointer] = num;
				string text2 = "a pickup";
				try
				{
					text2 = ((Object)((Component)pickup).gameObject).name;
				}
				catch
				{
				}
				if (value != -1 && (num == -1 || num != value))
				{
					string text3 = NameOf(value);
					if (num == -1)
					{
						Log(text3 + " dropped " + text2, Global.Colorize(text3) + " dropped " + Global.Colorize(text2) + ".");
					}
				}
				if (num != -1)
				{
					Log(text + " grabbed " + text2, Global.Colorize(text) + " grabbed " + Global.Colorize(text2) + ".");
				}
			}
		}
	}

	public static void OnSceneLoaded()
	{
		_blockedBy.Clear();
		_mutedBy.Clear();
		_chat.Clear();
		_chatCount.Clear();
		_chatDirty = false;
		_holders.Clear();
		_pickups = new List<VRCPickup>();
		_nextScan = 0f;
		_scanGap = 3f;
	}
}
