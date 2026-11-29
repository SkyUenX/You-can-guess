using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Il2Cpp;
using Il2CppTMPro;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Console;

internal class VRConsole
{
	public enum Type
	{
		Debug,
		OpRaiseEvent,
		Info,
		OnAvatarIsReady,
		OnVRCPlayerAwake,
		OnVRCPlayerDestroy,
		OnPlayerJoined,
		OnPlayerLeft,
		OnAvatarInstantiate,
		Blacklist,
		Warn,
		Kick,
		UdonSyncRunProgramAsRPC,
		Ban,
		Friend,
		OnEvent,
		RPC,
		Empty,
		OnPlayerEnteredRoom,
		OnPlayerLeftRoom,
		OnMasterClientSwitched,
		Crash,
		Moderation,
		Crasher,
		Api,
		Bot
	}

	public static List<TextMeshProUGUI> AllLogsText = new List<TextMeshProUGUI>();

	public static int YPos = 0;

	public static bool Initialized = false;

	public const string ThemeTag = "<color=\u0001>";

	private static readonly string[] _raw = new string[19];

	private static string _themeHex;

	private static int _mainThread;

	private static readonly ConcurrentQueue<(string, Type)> _pending = new ConcurrentQueue<(string, Type)>();

	public static void Initialize(TextMeshProUGUI template)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		if (Initialized || (Object)(object)template == (Object)null || (Object)(object)KarmaUI.Console == (Object)null)
		{
			return;
		}
		RectTransform component = KarmaUI.Console.GetComponent<RectTransform>();
		float num = ((((Object)(object)component != (Object)null && component.sizeDelta.y > 0f) ? component.sizeDelta.y : 560f) - 50f) / 19f;
		for (int i = 0; i < 19; i++)
		{
			GameObject val = Object.Instantiate<GameObject>(((Component)template).gameObject, KarmaUI.Console.transform);
			((Object)val).name = "Log_" + i;
			val.SetActive(true);
			foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component4 in val.GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
			{
				Object.Destroy((Object)(object)component4);
			}
			RectTransform component2 = val.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0f, 0f);
			component2.anchorMax = new Vector2(1f, 0f);
			component2.pivot = new Vector2(0f, 0f);
			component2.offsetMin = new Vector2(30f, 25f + (float)i * num);
			component2.offsetMax = new Vector2(-30f, 25f + (float)(i + 1) * num);
			((Transform)component2).localScale = Vector3.one;
			TextMeshProUGUI component3 = val.GetComponent<TextMeshProUGUI>();
			((Graphic)component3).color = BodyColor();
			((TMP_Text)component3).autoSizeTextContainer = false;
			((TMP_Text)component3).enableAutoSizing = false;
			((TMP_Text)component3).enableWordWrapping = false;
			((TMP_Text)component3).overflowMode = (TextOverflowModes)0;
			((TMP_Text)component3).richText = true;
			((TMP_Text)component3).fontSize = num * 0.7f;
			((TMP_Text)component3).fontStyle = (FontStyles)0;
			((TMP_Text)component3).text = "";
			((TMP_Text)component3).alignment = (TextAlignmentOptions)513;
			((Graphic)component3).raycastTarget = false;
			AllLogsText.Add(component3);
		}
		Initialized = true;
		Log("VR Console was initialized.", Type.Debug);
	}

	private static Color BodyColor()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return Color.Lerp(ColorScheme.ParseColor(Config.TextColor), new Color(0.62f, 0.62f, 0.66f, 1f), 0.6f);
	}

	private static void Show()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		_themeHex = "<color=#" + ColorUtility.ToHtmlStringRGB(ColorScheme.ParseColor(Config.TextColor)) + ">";
		for (int i = 0; i < AllLogsText.Count && i < _raw.Length; i++)
		{
			string text = ((_raw[i] == null) ? "" : _raw[i].Replace("<color=\u0001>", _themeHex));
			if ((Object)(object)AllLogsText[i] != (Object)null && ((TMP_Text)AllLogsText[i]).text != text)
			{
				((TMP_Text)AllLogsText[i]).text = text;
			}
		}
	}

	public static void Recolor()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!Initialized)
		{
			return;
		}
		Color color = BodyColor();
		foreach (TextMeshProUGUI item in AllLogsText)
		{
			if ((Object)(object)item != (Object)null)
			{
				((Graphic)item).color = color;
			}
		}
		Show();
	}

	public static void Pump()
	{
		_mainThread = Thread.CurrentThread.ManagedThreadId;
		for (int i = 0; i < 50; i++)
		{
			if (!_pending.TryDequeue(out var result))
			{
				break;
			}
			Log(result.Item1, result.Item2);
		}
	}

	public static void Log(string message, Type type = Type.Info)
	{
		if (Thread.CurrentThread.ManagedThreadId != _mainThread)
		{
			_pending.Enqueue((message, type));
		}
		else
		{
			MelonCoroutines.Start(Check());
		}
		IEnumerator Check()
		{
			while (!Initialized)
			{
				yield return null;
			}
			if (Config.VRLogs)
			{
				Write(message, type);
			}
		}
	}

	public static void Write(string message, Type type)
	{
		try
		{
			if (Config.VRLogs && type != Type.Debug)
			{
				DateTime now = DateTime.Now;
				for (int num = 18; num > 0; num--)
				{
					_raw[num] = _raw[num - 1];
				}
				string text = $"<color=#575757>[{now.Hour}:{now.Minute}:{now.Second}]</color>";
				switch (type)
				{
				case Type.Crasher:
					_raw[0] = text + " <color=#ff0000>[Crasher]</color><color=#fff700>  " + message + "</color>";
					break;
				case Type.OnAvatarInstantiate:
					_raw[0] = text + " <color=#78ff8e>[OnAvatarInstantiate]</color>  " + message;
					break;
				case Type.OnVRCPlayerDestroy:
					_raw[0] = text + " <color=#020070>[OnVRCPlayerDestroy]</color>  " + message;
					break;
				case Type.OnVRCPlayerAwake:
					_raw[0] = text + " <color=#0400ff>[OnVRCPlayerAwake]</color>  " + message;
					break;
				case Type.UdonSyncRunProgramAsRPC:
					_raw[0] = text + " <color=#00ffb3>[UdonSync]</color>  " + message;
					break;
				case Type.Moderation:
					_raw[0] = text + " <color=#ffea00>[Moderation]</color><color=#fff700>  " + message + "</color>";
					break;
				case Type.Blacklist:
					_raw[0] = text + " <color=#ff0000>[Blacklist]</color><color=#fff700>  " + message + "</color>";
					break;
				case Type.Crash:
					_raw[0] = text + " <color=#ff00e6>[Crash]</color>  " + message;
					break;
				case Type.OnPlayerLeft:
					_raw[0] = text + " <color=#8f0026>[OnPlayerLeft]</color>  " + message;
					break;
				case Type.OnPlayerJoined:
					_raw[0] = text + " <color=#ff0044>[OnPlayerJoined]</color>  " + message;
					break;
				case Type.OnAvatarIsReady:
					_raw[0] = text + " <color=#00FF62>[OnAvatarIsReady]</color>  " + message;
					break;
				case Type.Info:
					_raw[0] = text + " <color=#949494>[Info]</color>  " + message;
					break;
				case Type.RPC:
					_raw[0] = text + " <color=#d900ff>[RPC]</color>  " + message;
					break;
				case Type.Bot:
					_raw[0] = text + " <color=#5900ff>[Bot]</color>  " + message;
					break;
				case Type.Api:
					_raw[0] = text + " <color=#00ffe5>[API]</color>  " + message;
					break;
				case Type.OpRaiseEvent:
					_raw[0] = text + " <color=#00ff88>[OpRaiseEvent]</color>  " + message;
					break;
				case Type.OnPlayerEnteredRoom:
					_raw[0] = text + " <color=#00f7ff>[OnPlayerEnteredRoom]</color>  " + message;
					break;
				case Type.OnMasterClientSwitched:
					_raw[0] = text + " <color=#ffd503>[OnMasterClientSwitched]</color><color=#fff700>  " + message + "</color>";
					break;
				case Type.Empty:
					_raw[0] = message ?? "";
					break;
				case Type.Warn:
					_raw[0] = text + " <color=#ffea00>[Warn]</color><color=#fff700>  " + message + "</color>";
					break;
				case Type.OnEvent:
					_raw[0] = text + " <color=#7700ff>[OnEvent]</color>  " + message;
					break;
				case Type.OnPlayerLeftRoom:
					_raw[0] = text + " <color=#00999e>[OnPlayerLeftRoom]</color>  " + message;
					break;
				}
				Show();
			}
			else if (Config.Debug && type == Type.Debug)
			{
				_raw[0] = $"<color=#575757>[{DateTime.Now.Hour}:{DateTime.Now.Minute}:{DateTime.Now.Second}]</color> <color=#00f7ff>[Debug]</color>  " + message;
				Show();
			}
		}
		catch
		{
		}
	}
}
