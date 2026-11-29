using System;
using System.Collections.Generic;
using System.Text;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using Il2CppVRC.Localization;
using Karma.Console;
using Karma.Patches;
using MelonLoader;
using Photon.Client;
using UnityEngine;

namespace Karma.Modules;

internal static class MediaChatbox
{
	public const int MaxLength = 144;

	public static bool Enabled;

	public static bool Lyrics = true;

	public static bool ProgressBar = true;

	public static bool Decorators;

	public static bool Spinner;

	public static bool AlwaysTyping;

	public static string Effect = "None";

	public static float Interval = 1.5f;

	public static readonly string[] Effects = new string[5] { "None", "Scroll", "Typewriter", "Karaoke", "Wave" };

	private static string _static;

	private static string _lastSent;

	private static float _nextSend;

	private static float _nextTyping;

	private static float _lastSendTime;

	private static float _holdUntil;

	public static bool Rep;

	public const string DefaultRepText = "KΛRMΛ";

	public static string RepText = "KΛRMΛ";

	public static float RepGlitch = 5f;

	private static readonly Random _rng = new Random();

	private static readonly Dictionary<char, string> LookAlike = new Dictionary<char, string>
	{
		{ 'K', "ҜЌҠ₭Ӄ" },
		{ 'Λ', "ΔɅѦΛ" },
		{ 'A', "ΔɅѦ" },
		{ 'R', "ЯƦɌ" },
		{ 'M', "ϺӍʍḾ" }
	};

	private const string Noise = "▓▒░█";

	private static string _song;

	private static float _lastError;

	public static string StaticMessage => _static;

	public static void HoldFor(float seconds)
	{
		_holdUntil = Time.realtimeSinceStartup + seconds;
		_lastSent = null;
	}

	public static void SetStatic(string message)
	{
		_static = (string.IsNullOrWhiteSpace(message) ? null : Clip(message));
		_lastSent = null;
		_nextSend = 0f;
	}

	private static string Glitch()
	{
		string text = (string.IsNullOrWhiteSpace(RepText) ? "KΛRMΛ" : RepText.Trim());
		float num = Mathf.Clamp(RepGlitch, 1f, 10f) / 10f;
		double num2 = _rng.NextDouble();
		if (num2 > 0.25 + 0.6 * (double)num)
		{
			return text;
		}
		bool flag = num2 < 0.12 * (double)num;
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			double num3 = (flag ? 0.75 : (0.18 + 0.3 * (double)num));
			string value;
			if (char.IsWhiteSpace(c) || _rng.NextDouble() > num3)
			{
				stringBuilder.Append(c);
			}
			else if (LookAlike.TryGetValue(char.ToUpperInvariant(c), out value) && _rng.NextDouble() < 0.6)
			{
				stringBuilder.Append(value[_rng.Next(value.Length)]);
			}
			else
			{
				stringBuilder.Append("▓▒░█"[_rng.Next("▓▒░█".Length)]);
			}
		}
		return stringBuilder.ToString();
	}

	public static void Tick()
	{
		if ((!Enabled && _static == null && !AlwaysTyping && !Rep) || ChatboxVideo.Playing || Time.realtimeSinceStartup < _holdUntil || !InRoom())
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (AlwaysTyping && realtimeSinceStartup >= _nextTyping)
		{
			_nextTyping = realtimeSinceStartup + 1f;
			Raise(44, BoxByte(0));
		}
		if (realtimeSinceStartup < _nextSend)
		{
			return;
		}
		float num = ((RateLimitPatch.BypassChatbox || RateLimitPatch.LiftAll) ? Math.Max(0.5f, Interval) : Math.Max(2.5f, Interval));
		_nextSend = realtimeSinceStartup + num;
		string text = _static;
		if (text == null)
		{
			string text2 = (Enabled ? Compose() : null);
			if (Rep)
			{
				string text3 = Glitch();
				text = Clip((text2 != null) ? (text3 + "\n" + text2) : text3);
			}
			else
			{
				text = text2;
			}
		}
		if (!string.IsNullOrEmpty(text) && (!(text == _lastSent) || !(realtimeSinceStartup - _lastSendTime < 10f)) && Send(text))
		{
			_lastSent = text;
			_lastSendTime = realtimeSinceStartup;
		}
	}

	private static string Compose()
	{
		if (!MediaLyrics.Available)
		{
			MediaLyrics.Initialize();
			return null;
		}
		MediaLyrics.Tick();
		string text = MediaLyrics.Current(out var title, out var artist);
		if (text == null)
		{
			return null;
		}
		if (text != _song)
		{
			_song = text;
			LyricEffects.ResetState();
		}
		string text2 = "\ud83c\udfb5 " + title + (string.IsNullOrEmpty(artist) ? "" : (" - " + artist));
		double num = MediaLyrics.Now();
		double length = MediaLyrics.Length;
		bool playing = MediaLyrics.Playing;
		string text3 = null;
		if (!playing)
		{
			text3 = "⏸ paused";
		}
		else if (ProgressBar && length > 0.0)
		{
			text3 = LyricEffects.Bar((float)(num / length)) + " " + Clock(num) + "/" + Clock(length);
		}
		if (Spinner & playing)
		{
			text3 = LyricEffects.AddSpinner(text3 ?? "");
		}
		string text4 = null;
		if (Lyrics & playing)
		{
			List<MediaLyrics.Line> list = MediaLyrics.LinesFor(text);
			if (list != null)
			{
				for (int i = 0; i < list.Count && (double)list[i].Time <= num; i++)
				{
					text4 = list[i].Text;
				}
				if (string.IsNullOrWhiteSpace(text4))
				{
					text4 = null;
				}
			}
		}
		string text5 = text2 + ((text3 != null) ? ("\n" + text3) : "");
		if (text4 != null)
		{
			int num2 = 144 - text5.Length - 1;
			if (num2 > 8)
			{
				if (LyricEffects.NeedsAnimationTick(Effect))
				{
					LyricEffects.Tick(text4);
				}
				string text6 = LyricEffects.Apply(text4, Effect, "", num2 + 1).TrimStart();
				text5 = text5 + "\n" + text6;
			}
		}
		if (Decorators)
		{
			text5 = LyricEffects.AddDecorators(text5);
		}
		return Clip(text5);
	}

	private static string Clock(double s)
	{
		int num = Math.Max(0, (int)s);
		return num / 60 + ":" + (num % 60).ToString("00");
	}

	private static string Clip(string s)
	{
		if (s.Length > 144)
		{
			return s.Substring(0, 144);
		}
		return s;
	}

	private static bool InRoom()
	{
		try
		{
			VRCNetworkingClient field_Internal_Static_VRCNetworkingClient_ = VRCNetworkingClient.field_Internal_Static_VRCNetworkingClient_0;
			return field_Internal_Static_VRCNetworkingClient_ != null && ((LoadBalancingClient)field_Internal_Static_VRCNetworkingClient_).Method_Public_get_Room_0() != null;
		}
		catch
		{
			return false;
		}
	}

	public static bool Send(string text)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		return Raise(43, new Object(IL2CPP.ManagedStringToIl2Cpp(Clip(text))));
	}

	private static bool Raise(byte code, Object payload)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			VRCNetworkingClient field_Internal_Static_VRCNetworkingClient_ = VRCNetworkingClient.field_Internal_Static_VRCNetworkingClient_0;
			if (field_Internal_Static_VRCNetworkingClient_ == null)
			{
				return false;
			}
			RaiseEventOptions val = new RaiseEventOptions
			{
				field_Public_ReceiverGroup_0 = (ReceiverGroup)0
			};
			return ((LoadBalancingClient)field_Internal_Static_VRCNetworkingClient_).Method_Public_Virtual_New_Boolean_Byte_Object_RaiseEventOptions_SendOptions_0(code, payload, val, SendOptions.SendReliable);
		}
		catch (Exception ex)
		{
			if (Time.realtimeSinceStartup - _lastError > 10f)
			{
				_lastError = Time.realtimeSinceStartup;
				MelonLogger.Warning("[Karma] chatbox event " + code + " failed: " + ex.Message);
			}
			return false;
		}
	}

	private unsafe static Object BoxByte(byte value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		byte b = value;
		return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<byte>.NativeClassPtr, (IntPtr)(&b)));
	}

	public static void StaticFromClipboard()
	{
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		if (string.IsNullOrWhiteSpace(systemCopyBuffer))
		{
			VRConsole.Log("Copy the message first, then press the button.");
		}
		else
		{
			SetStatic(systemCopyBuffer.Trim());
		}
	}

	public static void AskText(string titleText, string buttonText, string hint, Action<string> onSubmit)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		try
		{
			VRCUiPopupManager val = VRCUiPopupManager.Method_Public_Static_get_VRCUiPopupManager_PDM_0();
			if ((Object)(object)val == (Object)null)
			{
				MelonLogger.Warning("[Karma] popup manager not ready");
				return;
			}
			LocalizableString val2 = new LocalizableString(titleText, titleText, (Object)null, (Object)null, (Object)null);
			LocalizableString val3 = new LocalizableString("", "", (Object)null, (Object)null, (Object)null);
			LocalizableString val4 = new LocalizableString(buttonText, buttonText, (Object)null, (Object)null, (Object)null);
			LocalizableString val5 = new LocalizableString(hint, hint, (Object)null, (Object)null, (Object)null);
			Action<string, List<KeyCode>, TextMeshProUGUIEx> val6 = DelegateSupport.ConvertDelegate<Action<string, List<KeyCode>, TextMeshProUGUIEx>>((Delegate)(Action<string, List<KeyCode>, TextMeshProUGUIEx>)((string text, List<KeyCode> keys, TextMeshProUGUIEx tmp) =>
			{
				onSubmit(text?.ToString());
			}));
			Action val7 = DelegateSupport.ConvertDelegate<Action>((Delegate)(Action)(() =>
			{
			}));
			Action<VRCUiPopup> val8 = DelegateSupport.ConvertDelegate<Action<VRCUiPopup>>((Delegate)(Action<VRCUiPopup>)((VRCUiPopup popup) =>
			{
			}));
			val.Method_Public_Void_LocalizableString_LocalizableString_InputType_Boolean_LocalizableString_Action_3_String_List_1_KeyCode_TextMeshProUGUIEx_Action_LocalizableString_Boolean_Action_1_VRCUiPopup_Boolean_Int32_0(val2, val3, (InputType)0, false, val5, val6, val7, val4, false, val8, false, 256);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] chatbox popup: " + ex.Message);
		}
	}
}
