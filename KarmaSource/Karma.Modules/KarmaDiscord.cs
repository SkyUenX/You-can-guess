using System;
using System.IO;
using System.Runtime.InteropServices;
using Il2Cpp;
using Il2CppVRC.SDKBase;
using Karma.Extensions;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;

namespace Karma.Modules;

internal static class KarmaDiscord
{
	private struct RichPresence
	{
		public IntPtr state;

		public IntPtr details;

		public long startTimestamp;

		public long endTimestamp;

		public IntPtr largeImageKey;

		public IntPtr largeImageText;

		public IntPtr smallImageKey;

		public IntPtr smallImageText;

		public IntPtr partyId;

		public int partySize;

		public int partyMax;

		public IntPtr matchSecret;

		public IntPtr joinSecret;

		public IntPtr spectateSecret;

		public sbyte instance;
	}

	private struct DiscordUser
	{
		public IntPtr userId;

		public IntPtr username;

		public IntPtr discriminator;

		public IntPtr avatar;
	}

	private struct EventHandlers
	{
		public IntPtr ready;

		public IntPtr disconnected;

		public IntPtr errored;

		public IntPtr joinGame;

		public IntPtr spectateGame;

		public IntPtr joinRequest;
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void ReadyFn(ref DiscordUser user);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void ErrorFn(int code, IntPtr message);

	private const string Lib = "discord-rpc";

	private static MelonPreferences_Category _cat;

	private static MelonPreferences_Entry<bool> _enabled;

	private static MelonPreferences_Entry<bool> _hideWorld;

	private static MelonPreferences_Entry<string> _appId;

	private static bool _loaded;

	private static bool _running;

	private static bool _loggedNoId;

	private static float _nextTry;

	private static float _nextSend;

	private static string _lastKey;

	private static string _worldKey;

	private static long _since;

	private static EventHandlers _handlers;

	private static ReadyFn _ready;

	private static ErrorFn _disconnected;

	private static ErrorFn _errored;

	public static bool Enabled
	{
		get
		{
			Prefs();
			return _enabled.Value;
		}
		set
		{
			Prefs();
			_enabled.Value = value;
			_cat.SaveToFile(false);
			if (!value)
			{
				Stop();
			}
			else
			{
				_nextTry = 0f;
			}
		}
	}

	public static bool HideWorld
	{
		get
		{
			Prefs();
			return _hideWorld.Value;
		}
		set
		{
			Prefs();
			_hideWorld.Value = value;
			_cat.SaveToFile(false);
			_lastKey = null;
			_nextSend = 0f;
		}
	}

	private static string DllPath => Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "Native", "discord-rpc.dll");

	[DllImport("discord-rpc", CallingConvention = CallingConvention.Cdecl)]
	private static extern void Discord_Initialize([MarshalAs(UnmanagedType.LPUTF8Str)] string applicationId, ref EventHandlers handlers, int autoRegister, IntPtr optionalSteamId);

	[DllImport("discord-rpc", CallingConvention = CallingConvention.Cdecl)]
	private static extern void Discord_Shutdown();

	[DllImport("discord-rpc", CallingConvention = CallingConvention.Cdecl)]
	private static extern void Discord_RunCallbacks();

	[DllImport("discord-rpc", CallingConvention = CallingConvention.Cdecl)]
	private static extern void Discord_UpdatePresence(ref RichPresence presence);

	[DllImport("discord-rpc", CallingConvention = CallingConvention.Cdecl)]
	private static extern void Discord_ClearPresence();

	private static void Prefs()
	{
		if (_cat == null)
		{
			_cat = MelonPreferences.CreateCategory("KarmaDiscord", "Karma Discord Rich Presence");
			_enabled = _cat.CreateEntry<bool>("Enabled", true, "Show Karma on your Discord profile", (string)null, false, false, (ValueValidator)null, (string)null);
			_hideWorld = _cat.CreateEntry<bool>("HideWorld", false, "Don't show which world you're in", (string)null, false, false, (ValueValidator)null, (string)null);
			_appId = _cat.CreateEntry<string>("ApplicationId", "", "Your Discord application's id (discord.com/developers/applications)", (string)null, false, false, (ValueValidator)null, (string)null);
		}
	}

	public static void Tick()
	{
		if (!Enabled)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (!_running)
		{
			if (unscaledTime < _nextTry)
			{
				return;
			}
			_nextTry = unscaledTime + 30f;
			Start();
			if (!_running)
			{
				return;
			}
		}
		try
		{
			Discord_RunCallbacks();
		}
		catch
		{
		}
		if (!(unscaledTime < _nextSend))
		{
			SendIfChanged(unscaledTime);
		}
	}

	private static void Start()
	{
		Prefs();
		string text = (_appId.Value ?? "").Trim();
		if (text.Length == 0)
		{
			if (!_loggedNoId)
			{
				_loggedNoId = true;
				MelonLogger.Msg("[Karma] Discord: no application id - set [KarmaDiscord] ApplicationId in UserData\\MelonPreferences.cfg");
			}
			return;
		}
		if (!_loaded)
		{
			if (!File.Exists(DllPath))
			{
				MelonLogger.Warning("[Karma] Discord: missing " + DllPath);
				return;
			}
			try
			{
				NativeLibrary.Load(DllPath);
				_loaded = true;
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] Discord: couldn't load discord-rpc.dll: " + ex.Message);
				return;
			}
		}
		try
		{
			_ready = delegate(ref DiscordUser u)
			{
				MelonLogger.Msg("[Karma] Discord: connected as " + (Marshal.PtrToStringUTF8(u.username) ?? "?"));
			};
			_disconnected = (int code, IntPtr msg) =>
			{
				MelonLogger.Msg($"[Karma] Discord: disconnected ({code}) {Marshal.PtrToStringUTF8(msg)}");
			};
			_errored = (int code, IntPtr msg) =>
			{
				MelonLogger.Warning($"[Karma] Discord: error ({code}) {Marshal.PtrToStringUTF8(msg)}");
			};
			_handlers = new EventHandlers
			{
				ready = Marshal.GetFunctionPointerForDelegate(_ready),
				disconnected = Marshal.GetFunctionPointerForDelegate(_disconnected),
				errored = Marshal.GetFunctionPointerForDelegate(_errored)
			};
			Discord_Initialize(text, ref _handlers, 0, IntPtr.Zero);
			_running = true;
			_lastKey = null;
			_nextSend = 0f;
			MelonLogger.Msg("[Karma] Discord: rich presence started");
		}
		catch (Exception ex2)
		{
			MelonLogger.Warning("[Karma] Discord: " + ex2.Message);
		}
	}

	public static void Stop()
	{
		if (_running)
		{
			_running = false;
			try
			{
				Discord_ClearPresence();
				Discord_Shutdown();
			}
			catch
			{
			}
			MelonLogger.Msg("[Karma] Discord: rich presence stopped");
		}
	}

	private static void SendIfChanged(float now)
	{
		string text = null;
		string text2 = null;
		int num = 0;
		int num2 = 0;
		try
		{
			text = WorldUtils.GetWorldName();
		}
		catch
		{
		}
		try
		{
			text2 = WorldUtils.GetInstanceId();
		}
		catch
		{
		}
		try
		{
			num = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0.Count;
		}
		catch
		{
		}
		try
		{
			num2 = RoomManager.field_Internal_Static_ApiWorld_0.capacity;
		}
		catch
		{
		}
		bool flag = false;
		try
		{
			flag = Networking.LocalPlayer.IsUserInVR();
		}
		catch
		{
		}
		string text3 = text2 ?? "";
		if (text3 != _worldKey)
		{
			_worldKey = text3;
			_since = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		}
		string text4;
		string text5;
		if (string.IsNullOrEmpty(text))
		{
			text4 = "Loading";
			text5 = "KΛRMΛ";
		}
		else
		{
			text4 = (HideWorld ? "In a world" : Clip(text, 120));
			text5 = InstanceType(text2) + ((num > 0) ? ($" · {num}" + ((num2 > 0) ? $"/{num2}" : "") + ((num == 1) ? " player" : " players")) : "");
		}
		string text6 = text4 + "|" + text5 + "|" + _since + "|" + flag;
		if (text6 == _lastKey)
		{
			return;
		}
		_lastKey = text6;
		_nextSend = now + 15f;
		IntPtr[] array = new IntPtr[6];
		try
		{
			RichPresence presence = new RichPresence
			{
				details = (array[0] = Utf8(text4)),
				state = (array[1] = Utf8(text5)),
				startTimestamp = _since,
				largeImageKey = (array[2] = Utf8("logo")),
				largeImageText = (array[3] = Utf8("KΛRMΛ Client")),
				smallImageKey = (array[4] = Utf8(flag ? "vr" : "desktop")),
				smallImageText = (array[5] = Utf8(flag ? "VR" : "Desktop"))
			};
			Discord_UpdatePresence(ref presence);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Discord: update: " + ex.Message);
		}
		finally
		{
			IntPtr[] array2 = array;
			foreach (IntPtr intPtr in array2)
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
		}
	}

	private static string InstanceType(string instance)
	{
		if (string.IsNullOrEmpty(instance))
		{
			return "Online";
		}
		if (instance.Contains("~private"))
		{
			if (!instance.Contains("~canRequestInvite"))
			{
				return "Invite";
			}
			return "Invite+";
		}
		if (instance.Contains("~friends"))
		{
			return "Friends";
		}
		if (instance.Contains("~hidden"))
		{
			return "Friends+";
		}
		if (instance.Contains("~group"))
		{
			return "Group";
		}
		return "Public";
	}

	private static string Clip(string s, int max)
	{
		if (s.Length > max)
		{
			return s.Substring(0, max - 1) + "…";
		}
		return s;
	}

	private static IntPtr Utf8(string s)
	{
		return Marshal.StringToCoTaskMemUTF8(s ?? "");
	}
}
