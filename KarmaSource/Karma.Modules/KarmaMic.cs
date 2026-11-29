using System;
using System.Text;
using System.Text.RegularExpressions;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class KarmaMic
{
	private static readonly Regex MutedName = new Regex("mute|off|slash|disab|cross", RegexOptions.IgnoreCase);

	private static readonly Regex MicWord = new Regex("mic|voice|talk|unmute", RegexOptions.IgnoreCase);

	private static readonly Regex Placeholder = new Regex("^(UnityWhite|UISprite|Background|Knob|None)$", RegexOptions.IgnoreCase);

	private static Sprite _on;

	private static Sprite _off;

	private static Image _img;

	private static IntPtr _decidedFor;

	private static IntPtr _first;

	private static bool _muted;

	private static float _nextFind;

	private static Image _hudImg;

	private static IntPtr _hudDecidedFor;

	private static IntPtr _hudFirst;

	private static bool _hudMuted;

	private static float _nextHudFind;

	private static string _hudBy;

	private static float _nextHudCheck;

	private static int _hudHiddenChecks;

	private static int _hudShownChecks;

	private static readonly Regex MicName = new Regex("voice|mic", RegexOptions.IgnoreCase);

	private static readonly Regex HudPath = new Regex("hud", RegexOptions.IgnoreCase);

	private static bool? _vr;

	public static void Tick()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_on == (Object)null)
		{
			_on = Assets.KarmaIcon;
		}
		if ((Object)(object)_off == (Object)null)
		{
			_off = Assets.LoadSprite("KarmaIconMuted.png");
		}
		TickQm();
		TickHud();
	}

	private static void TickQm()
	{
		if ((Object)(object)_img == (Object)null)
		{
			if (Time.unscaledTime < _nextFind || (Object)(object)KarmaUI.Launchpad == (Object)null)
			{
				return;
			}
			_nextFind = Time.unscaledTime + 2f;
			Transform parent = KarmaUI.Launchpad.parent;
			object obj;
			if (parent == null)
			{
				obj = null;
			}
			else
			{
				Transform parent2 = parent.parent;
				obj = ((parent2 != null) ? parent2.parent : null);
			}
			Transform val = (Transform)obj;
			Transform val2 = (((Object)(object)val != (Object)null) ? val.Find("MicButton/Icon") : null);
			_img = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<Image>() : null);
			if ((Object)(object)_img == (Object)null)
			{
				return;
			}
			_first = (_decidedFor = IntPtr.Zero);
		}
		try
		{
			_muted = DetectMuted(_img, ref _decidedFor, ref _first, _muted);
			ApplySprite(_img, _muted);
			ApplyColor(_img, _muted);
		}
		catch
		{
			_img = null;
		}
	}

	private static void TickHud()
	{
		if ((Object)(object)_hudImg == (Object)null)
		{
			if (Time.unscaledTime < _nextHudFind)
			{
				return;
			}
			_nextHudFind = Time.unscaledTime + 2f;
			_hudImg = FindHudMicImage(out _hudBy);
			if ((Object)(object)_hudImg == (Object)null)
			{
				return;
			}
			_hudFirst = (_hudDecidedFor = IntPtr.Zero);
			_nextHudCheck = Time.unscaledTime + 3f;
			MelonLogger.Msg($"[Karma] HUD mic: logo on {PathOf(((Component)_hudImg).transform)} (found by {_hudBy}, {(IsVr() ? "VR" : "desktop")})");
		}
		try
		{
			if ((Object)(object)_hudImg == (Object)null || ((Il2CppObjectBase)_hudImg).Pointer == IntPtr.Zero)
			{
				_hudImg = null;
				return;
			}
			RevalidateHud();
			if (!((Object)(object)_hudImg == (Object)null))
			{
				_hudMuted = DetectMuted(_hudImg, ref _hudDecidedFor, ref _hudFirst, _hudMuted);
				ApplySprite(_hudImg, _hudMuted);
				ApplyColor(_hudImg, _hudMuted);
			}
		}
		catch
		{
			_hudImg = null;
		}
	}

	private static void RevalidateHud()
	{
		if (Time.unscaledTime < _nextHudCheck)
		{
			return;
		}
		_nextHudCheck = Time.unscaledTime + 3f;
		bool flag = !((Component)_hudImg).gameObject.activeInHierarchy;
		_hudHiddenChecks = (flag ? (_hudHiddenChecks + 1) : 0);
		_hudShownChecks = ((!flag) ? (_hudShownChecks + 1) : 0);
		if ((!flag && (_hudBy == "HudVoiceIndicator" || _hudShownChecks > 5)) || (flag && _hudHiddenChecks < 2))
		{
			return;
		}
		if (_hudBy == "name")
		{
			Image val = FindByName(out var bestScore);
			if ((Object)(object)val != (Object)null && ((Il2CppObjectBase)val).Pointer != ((Il2CppObjectBase)_hudImg).Pointer && bestScore > Score(_hudImg))
			{
				DetachHud();
				return;
			}
		}
		HudVoiceIndicator val2 = BestHudVoice();
		if (!((Object)(object)val2 == (Object)null) && ((Component)val2).gameObject.activeInHierarchy)
		{
			Image val3 = ImageOf(val2);
			if ((Object)(object)val3 != (Object)null && ((Il2CppObjectBase)val3).Pointer != ((Il2CppObjectBase)_hudImg).Pointer && ((Component)val3).gameObject.activeInHierarchy)
			{
				DetachHud();
			}
		}
	}

	private static void DetachHud()
	{
		try
		{
			if ((Object)(object)_hudImg != (Object)null)
			{
				_hudImg.overrideSprite = null;
			}
		}
		catch
		{
		}
		_hudImg = null;
		_hudHiddenChecks = (_hudShownChecks = 0);
		_nextHudFind = 0f;
	}

	private static Image FindHudMicImage(out string how)
	{
		how = null;
		try
		{
			HudVoiceIndicator val = BestHudVoice();
			Image val2 = (((Object)(object)val != (Object)null) ? ImageOf(val) : null);
			if ((Object)(object)val2 != (Object)null)
			{
				how = "HudVoiceIndicator";
				return val2;
			}
			val2 = FindByName(out var _);
			if ((Object)(object)val2 != (Object)null)
			{
				how = "name";
			}
			return val2;
		}
		catch
		{
			return null;
		}
	}

	private static Image ImageOf(HudVoiceIndicator hv)
	{
		Image val = null;
		try
		{
			val = hv.field_Private_Image_0;
		}
		catch
		{
		}
		if (!((Object)(object)val != (Object)null))
		{
			return ((Component)hv).GetComponent<Image>();
		}
		return val;
	}

	private static HudVoiceIndicator BestHudVoice()
	{
		HudVoiceIndicator result = null;
		int num = int.MinValue;
		try
		{
			foreach (HudVoiceIndicator item in Resources.FindObjectsOfTypeAll<HudVoiceIndicator>())
			{
				if (!((Object)(object)item == (Object)null) && InUi(((Component)item).transform))
				{
					int num2 = (((Component)item).gameObject.activeInHierarchy ? 10 : 0) + FitsMode(PathOf(((Component)item).transform));
					if (num2 > num)
					{
						num = num2;
						result = item;
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private static Image FindByName(out int bestScore)
	{
		Image result = null;
		bestScore = 0;
		try
		{
			Transform val = null;
			GameObject val2 = GameObject.Find("UserInterface");
			if ((Object)(object)val2 != (Object)null)
			{
				val = val2.transform.Find("UnscaledUI/HudContent");
			}
			foreach (Image item in ((Object)(object)val != (Object)null) ? ((Component)val).GetComponentsInChildren<Image>(true) : Resources.FindObjectsOfTypeAll<Image>())
			{
				int num = Score(item);
				if (num > bestScore)
				{
					bestScore = num;
					result = item;
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private static int Score(Image img)
	{
		if ((Object)(object)img == (Object)null || !MicName.IsMatch(((Object)img).name) || !InUi(((Component)img).transform))
		{
			return 0;
		}
		string text = PathOf(((Component)img).transform);
		if (!HudPath.IsMatch(text) || text.Contains("QuickMenu") || text.Contains("MainMenu"))
		{
			return 0;
		}
		int num = 1;
		if (((Component)img).gameObject.activeInHierarchy)
		{
			num += 4;
		}
		if (IsShown(((Component)img).transform))
		{
			num += 4;
		}
		string text2 = ((Object)img).name.ToLowerInvariant();
		if (text2.Contains("icon"))
		{
			num += 2;
		}
		if (text2 == "voicedot" || text2.Contains("mic"))
		{
			num += 2;
		}
		if ((Object)(object)img.sprite != (Object)null)
		{
			num++;
		}
		return num + FitsMode(text);
	}

	private static bool IsShown(Transform t)
	{
		if ((Object)(object)t == (Object)null || !((Component)t).gameObject.activeInHierarchy)
		{
			return false;
		}
		try
		{
			foreach (CanvasGroup item in ((Component)t).GetComponentsInParent<CanvasGroup>(false))
			{
				if ((Object)(object)item != (Object)null && item.alpha < 0.02f)
				{
					return false;
				}
			}
			Canvas componentInParent = ((Component)t).GetComponentInParent<Canvas>();
			if ((Object)(object)componentInParent != (Object)null && !((Behaviour)componentInParent).enabled)
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static bool InUi(Transform t)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)t == (Object)null))
		{
			Scene scene = ((Component)t).gameObject.scene;
			if (scene.IsValid())
			{
				string name = ((Object)t.root).name;
				if (!name.StartsWith("_Application"))
				{
					return name.StartsWith("UserInterface");
				}
				return true;
			}
		}
		return false;
	}

	private static string PathOf(Transform t)
	{
		StringBuilder stringBuilder = new StringBuilder(((Object)t).name);
		Transform parent = t.parent;
		while ((Object)(object)parent != (Object)null)
		{
			stringBuilder.Insert(0, ((Object)parent).name + "/");
			parent = parent.parent;
		}
		return stringBuilder.ToString();
	}

	private static int FitsMode(string path)
	{
		bool flag = IsVr();
		bool flag2 = path.IndexOf("VR Canvas", StringComparison.OrdinalIgnoreCase) >= 0 || path.IndexOf("/VR", StringComparison.Ordinal) >= 0;
		bool flag3 = path.IndexOf("Desktop", StringComparison.OrdinalIgnoreCase) >= 0;
		if (flag)
		{
			return (flag2 ? 3 : 0) - (flag3 ? 3 : 0);
		}
		return (flag3 ? 3 : 0) - (flag2 ? 4 : 0);
	}

	private static bool IsVr()
	{
		try
		{
			VRCPlayerApi localPlayer = Networking.LocalPlayer;
			if (localPlayer != null)
			{
				_vr = localPlayer.IsUserInVR();
			}
		}
		catch
		{
		}
		return _vr == true;
	}

	private static bool DetectMuted(Image img, ref IntPtr decidedFor, ref IntPtr first, bool prev)
	{
		Sprite sprite = img.sprite;
		IntPtr intPtr = (((Object)(object)sprite != (Object)null) ? ((Il2CppObjectBase)sprite).Pointer : IntPtr.Zero);
		if ((Object)(object)sprite == (Object)null || intPtr == decidedFor)
		{
			return prev;
		}
		decidedFor = intPtr;
		string name = ((Object)sprite).name;
		bool flag = string.IsNullOrEmpty(name) || Placeholder.IsMatch(name);
		if (first == IntPtr.Zero && !flag)
		{
			first = intPtr;
		}
		if (flag)
		{
			return prev;
		}
		if (MutedName.IsMatch(name))
		{
			return true;
		}
		if (MicWord.IsMatch(name))
		{
			return false;
		}
		if (first != IntPtr.Zero)
		{
			return intPtr != first;
		}
		return false;
	}

	private static void ApplySprite(Image img, bool muted)
	{
		Sprite val = ((muted && (Object)(object)_off != (Object)null) ? _off : _on);
		if ((Object)(object)val != (Object)null && ((Object)(object)img.overrideSprite == (Object)null || ((Il2CppObjectBase)img.overrideSprite).Pointer != ((Il2CppObjectBase)val).Pointer))
		{
			img.overrideSprite = val;
			img.preserveAspect = true;
		}
	}

	private static void ApplyColor(Image img, bool muted)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Color val = ColorScheme.ParseColor(Config.TextColor);
		Color val2 = (muted ? Color.Lerp(val, new Color(0.55f, 0.55f, 0.55f, 1f), 0.5f) : val);
		val2.a = ((Graphic)img).color.a;
		if (((Graphic)img).color != val2)
		{
			((Graphic)img).color = val2;
		}
	}
}
