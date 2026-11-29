using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Patches;
using UnityEngine;
using VRC;

namespace Karma.Modules;

internal static class PlayerWatcher
{
	private const float PassInterval = 0.25f;

	private static int _count = -1;

	private static float _nextPass;

	private static readonly Dictionary<IntPtr, IntPtr> _avatars = new Dictionary<IntPtr, IntPtr>();

	private static readonly Dictionary<IntPtr, string> _names = new Dictionary<IntPtr, string>();

	private static readonly HashSet<IntPtr> _seen = new HashSet<IntPtr>();

	private static readonly List<IntPtr> _gone = new List<IntPtr>();

	public static void OnSceneLoaded()
	{
		NetActivity.Clear();
		_avatars.Clear();
		_names.Clear();
		_count = -1;
		_nextPass = 0f;
	}

	public static void Tick()
	{
		if (!PlayerList.SafeToRead())
		{
			return;
		}
		PlayerManager val = PlayerManager.Method_Private_Static_get_PlayerManager_0();
		List<Player> val2 = ((val != null) ? val.field_Private_List_1_Player_0 : null);
		if (val2 != null)
		{
			int count = val2.Count;
			float unscaledTime = Time.unscaledTime;
			if (count != _count || !(unscaledTime < _nextPass))
			{
				_count = count;
				_nextPass = unscaledTime + 0.25f;
				Pass(val2);
			}
		}
	}

	private static void Pass(List<Player> list)
	{
		bool flag = false;
		_seen.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			Player val = null;
			try
			{
				val = list[i];
			}
			catch
			{
			}
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			IntPtr pointer = ((Il2CppObjectBase)val).Pointer;
			_seen.Add(pointer);
			IntPtr intPtr = AvatarOf(val);
			if (!_avatars.TryGetValue(pointer, out var value) || value != intPtr)
			{
				SanitizeAvatar(val);
			}
			if (!_avatars.TryGetValue(pointer, out value))
			{
				_avatars[pointer] = intPtr;
				string text = null;
				try
				{
					text = val.GetDisplayName();
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(text))
				{
					_names[pointer] = text;
				}
				flag = true;
				if (Config.JoinLeftLogs && !string.IsNullOrEmpty(text))
				{
					VRConsole.Log(Global.Colorize(text) + " joined.", VRConsole.Type.OnPlayerJoined);
					EventLogs.Chat(text + " joined");
				}
				if (Config.CapsuleEsp)
				{
					val.EnableCapsuleESP();
				}
				if (Config.MeshEsp && intPtr != IntPtr.Zero)
				{
					val.EnableMeshESP();
				}
			}
			else if (value != intPtr)
			{
				_avatars[pointer] = intPtr;
				if (Config.MeshEsp && intPtr != IntPtr.Zero)
				{
					val.EnableMeshESP();
				}
			}
		}
		_gone.Clear();
		foreach (IntPtr key in _avatars.Keys)
		{
			if (!_seen.Contains(key))
			{
				_gone.Add(key);
			}
		}
		foreach (IntPtr item in _gone)
		{
			if (Config.JoinLeftLogs && _names.TryGetValue(item, out var value2))
			{
				VRConsole.Log(Global.Colorize(value2) + " left.", VRConsole.Type.OnPlayerLeft);
				EventLogs.Chat(value2 + " left");
			}
			_avatars.Remove(item);
			_names.Remove(item);
		}
		if (_gone.Count > 0)
		{
			flag = true;
		}
		HighlightESP.RefreshCapsules(list);
		HighlightESP.RefreshMeshes(list);
		if (flag)
		{
			PlayerList.Refresh();
		}
	}

	private static void SanitizeAvatar(Player p)
	{
		try
		{
			GameObject val = (((Object)(object)p._vrcplayer != (Object)null) ? p._vrcplayer.field_Internal_GameObject_0 : null);
			if ((Object)(object)val != (Object)null)
			{
				AvatarSanitizer.OnAvatarChanged(p, val);
			}
		}
		catch
		{
		}
	}

	private static IntPtr AvatarOf(Player p)
	{
		try
		{
			GameObject val = (((Object)(object)p._vrcplayer != (Object)null) ? p._vrcplayer.field_Internal_GameObject_0 : null);
			return ((Object)(object)val != (Object)null) ? ((Il2CppObjectBase)val).Pointer : IntPtr.Zero;
		}
		catch
		{
			return IntPtr.Zero;
		}
	}
}
