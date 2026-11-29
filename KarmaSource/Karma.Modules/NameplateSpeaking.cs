using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class NameplateSpeaking
{
	private sealed class Speak
	{
		public Transform Plate;

		public Transform Karma;

		public GameObject Root;

		public Image Back;

		public Image[] Bars;

		public readonly List<Transform> Voice = new List<Transform>();

		public float NextScan;

		public float Level;

		public float Phase;

		public float LastMotion = -10f;

		public float[] Last;

		public bool Primed;

		public Transform Player;

		public readonly List<AudioSource> Audio = new List<AudioSource>();

		public float NextAudioScan;

		public bool Talking;

		public readonly List<Graphic> VoiceG = new List<Graphic>();

		public readonly List<CanvasRenderer> VoiceCR = new List<CanvasRenderer>();
	}

	private static readonly List<Speak> _all = new List<Speak>();

	private static int _frame;

	private static readonly Regex VoiceName = new Regex("(?i)(voice|talk|speak|^mic)");

	private static bool _layoutLogged;

	private static Sprite _pill;

	private const int BarCount = 5;

	private const float BarW = 7f;

	private const float BarGap = 5f;

	private const float BarMin = 5f;

	private const float BarMax = 24f;

	private static readonly Vector2 PillSize = new Vector2(82f, 34f);

	private const int Samples = 128;

	private const float LoudRms = 0.008f;

	private static Il2CppStructArray<float> _buf;

	private static bool _loggedAudio;

	private static bool _loggedLoud;

	private static readonly string[] Parts = new string[5] { "size", "scale", "colour", "alpha", "shown" };

	private static bool _loggedMotion;

	private static Sprite Pill
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)_pill != (Object)null)
			{
				return _pill;
			}
			Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1
			};
			Color32[] array = new Color32[4096];
			for (int i = 0; i < 64; i++)
			{
				for (int j = 0; j < 64; j++)
				{
					float num = Mathf.Max(Mathf.Max((float)(32 - j) - 0.5f, 0f), (float)j + 0.5f - 32f);
					float num2 = Mathf.Max(Mathf.Max((float)(32 - i) - 0.5f, 0f), (float)i + 0.5f - 32f);
					float num3 = Mathf.Clamp01(32f - Mathf.Sqrt(num * num + num2 * num2));
					array[i * 64 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num3 * 255f));
				}
			}
			val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
			val.Apply(false, true);
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			_pill = Sprite.Create(val, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(31f, 31f, 31f, 31f));
			Sprite pill = _pill;
			((Object)pill).hideFlags = (HideFlags)(((Object)pill).hideFlags | 0x20);
			return _pill;
		}
	}

	public static void Attach(Transform container, Transform plate, VRCPlayer player)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GameObject val = new GameObject("Speaking");
			val.transform.SetParent(container, false);
			RectTransform val2 = val.AddComponent<RectTransform>();
			val.AddComponent<LayoutElement>().ignoreLayout = true;
			Vector2 anchorMin = (val2.anchorMax = new Vector2(0.5f, 1f));
			val2.anchorMin = anchorMin;
			val2.pivot = new Vector2(0.5f, 0f);
			val2.anchoredPosition = new Vector2(0f, 6f);
			val2.sizeDelta = PillSize;
			Image val4 = val.AddComponent<Image>();
			val4.sprite = Pill;
			val4.type = (Type)1;
			((Graphic)val4).raycastTarget = false;
			((Graphic)val4).color = new Color(0.1f, 0.11f, 0.16f, 0f);
			Image[] array = new Image[5];
			float num = -24f;
			for (int i = 0; i < 5; i++)
			{
				GameObject val5 = new GameObject("Bar" + i);
				val5.transform.SetParent(val.transform, false);
				RectTransform val6 = val5.AddComponent<RectTransform>();
				anchorMin = (val6.anchorMax = new Vector2(0.5f, 0.5f));
				val6.anchorMin = anchorMin;
				val6.pivot = new Vector2(0.5f, 0.5f);
				val6.anchoredPosition = new Vector2(num + (float)i * 12f, 0f);
				val6.sizeDelta = new Vector2(7f, 5f);
				Image val8 = val5.AddComponent<Image>();
				val8.sprite = Pill;
				val8.type = (Type)1;
				((Graphic)val8).raycastTarget = false;
				((Graphic)val8).color = new Color(1f, 1f, 1f, 0f);
				array[i] = val8;
			}
			val.SetActive(false);
			Transform player2 = null;
			try
			{
				player2 = (((Object)(object)player != (Object)null) ? ((Component)player).transform : null);
			}
			catch
			{
			}
			Speak speak = new Speak
			{
				Plate = plate,
				Karma = container,
				Player = player2,
				Root = val,
				Back = val4,
				Bars = array,
				Phase = Random.Range(0f, 10f)
			};
			Scan(speak);
			_all.Add(speak);
			if (!_layoutLogged)
			{
				_layoutLogged = true;
				LogLayout(plate, container);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] speaking indicator: " + ex.Message);
		}
	}

	public static void Tick()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		if (_all.Count == 0)
		{
			return;
		}
		_frame++;
		float unscaledTime = Time.unscaledTime;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		bool speakingTag = Config.SpeakingTag;
		Color current = GlowTheme.Current;
		for (int num = _all.Count - 1; num >= 0; num--)
		{
			Speak speak = _all[num];
			try
			{
				if ((Object)(object)speak.Root == (Object)null || (Object)(object)speak.Plate == (Object)null)
				{
					_all.RemoveAt(num);
				}
				else
				{
					if (!((Object)(object)speak.Karma != (Object)null) || !((Component)speak.Karma).gameObject.activeInHierarchy)
					{
						speak.Talking = false;
					}
					else if ((_frame + num) % 3 == 0)
					{
						if (speak.Voice.Count == 0 && unscaledTime >= speak.NextScan)
						{
							Scan(speak);
						}
						speak.Talking = speakingTag && (Loud(speak, unscaledTime) | Talking(speak, unscaledTime));
					}
					bool talking = speak.Talking;
					speak.Level = Mathf.MoveTowards(speak.Level, talking ? 1f : 0f, unscaledDeltaTime * (talking ? 8f : 4f));
					bool flag = speak.Level > 0.01f;
					if (speak.Root.activeSelf != flag)
					{
						speak.Root.SetActive(flag);
					}
					if (flag)
					{
						((Graphic)speak.Back).color = new Color(0.1f, 0.11f, 0.16f, 0.75f * speak.Level);
						for (int i = 0; i < speak.Bars.Length; i++)
						{
							float num2 = 0.5f + 0.5f * Mathf.Sin(unscaledTime * (9f + (float)i * 2.3f) + speak.Phase + (float)i * 1.7f);
							float num3 = 1f - Mathf.Abs((float)i - 2f) / 5f;
							float num4 = 5f + 19f * speak.Level * Mathf.Lerp(0.35f, 1f, num2) * Mathf.Lerp(0.6f, 1f, num3);
							((Graphic)speak.Bars[i]).rectTransform.sizeDelta = new Vector2(7f, num4);
							((Graphic)speak.Bars[i]).color = new Color(current.r, current.g, current.b, speak.Level);
						}
					}
				}
			}
			catch
			{
				_all.RemoveAt(num);
			}
		}
	}

	private static void Scan(Speak s)
	{
		s.NextScan = Time.unscaledTime + 5f;
		s.Voice.Clear();
		s.Last = null;
		Transform val = s.Plate.Find("Canvas/NameplateGroup/NameplateFragment/VoiceGlow");
		if ((Object)(object)val != (Object)null)
		{
			s.Voice.Add(val);
			for (int i = 0; i < val.childCount; i++)
			{
				s.Voice.Add(val.GetChild(i));
			}
		}
		else
		{
			foreach (Transform componentsInChild in ((Component)s.Plate).GetComponentsInChildren<Transform>(true))
			{
				if (!((Object)(object)componentsInChild == (Object)null) && !IsUnder(componentsInChild, s.Karma))
				{
					string name = ((Object)componentsInChild).name;
					if (name.IndexOf("mute", StringComparison.OrdinalIgnoreCase) < 0 && VoiceName.IsMatch(name))
					{
						s.Voice.Add(componentsInChild);
					}
				}
			}
		}
		s.VoiceG.Clear();
		s.VoiceCR.Clear();
		foreach (Transform item3 in s.Voice)
		{
			Graphic item = null;
			CanvasRenderer item2 = null;
			try
			{
				item = ((Component)item3).GetComponent<Graphic>();
				item2 = ((Component)item3).GetComponent<CanvasRenderer>();
			}
			catch
			{
			}
			s.VoiceG.Add(item);
			s.VoiceCR.Add(item2);
		}
	}

	private static bool IsUnder(Transform t, Transform root)
	{
		Transform val = t;
		while ((Object)(object)val != (Object)null)
		{
			if ((Object)(object)root != (Object)null && ((Il2CppObjectBase)val).Pointer == ((Il2CppObjectBase)root).Pointer)
			{
				return true;
			}
			val = val.parent;
		}
		return false;
	}

	private static void ScanAudio(Speak s, float t)
	{
		s.NextAudioScan = t + 5f;
		s.Audio.Clear();
		if ((Object)(object)s.Player == (Object)null)
		{
			return;
		}
		Transform val = s.Player.Find("CameraMount/USpeak");
		if ((Object)(object)val != (Object)null)
		{
			foreach (AudioSource componentsInChild in ((Component)val).GetComponentsInChildren<AudioSource>(true))
			{
				if ((Object)(object)componentsInChild != (Object)null)
				{
					s.Audio.Add(componentsInChild);
				}
			}
		}
		if (s.Audio.Count == 0)
		{
			Transform val2 = s.Player.Find("CameraMount");
			if ((Object)(object)val2 != (Object)null)
			{
				foreach (AudioSource componentsInChild2 in ((Component)val2).GetComponentsInChildren<AudioSource>(true))
				{
					if ((Object)(object)componentsInChild2 != (Object)null)
					{
						s.Audio.Add(componentsInChild2);
					}
				}
			}
		}
		if (s.Audio.Count == 0)
		{
			foreach (AudioSource componentsInChild3 in ((Component)s.Player).GetComponentsInChildren<AudioSource>(true))
			{
				if ((Object)(object)componentsInChild3 != (Object)null && VoiceName.IsMatch(((Object)((Component)componentsInChild3).gameObject).name.Replace("USpeak", "speak")))
				{
					s.Audio.Add(componentsInChild3);
				}
			}
		}
		if (_loggedAudio || s.Audio.Count <= 0)
		{
			return;
		}
		_loggedAudio = true;
		List<string> list = new List<string>();
		foreach (AudioSource item in s.Audio)
		{
			list.Add(((Object)((Component)item).gameObject).name);
		}
		MelonLogger.Msg("[Karma] speaking indicator: voice audio on " + ((Object)s.Player).name + ": " + string.Join(", ", list));
	}

	private unsafe static float SumSquares()
	{
		float* ptr = (float*)((byte*)(void*)((Il2CppObjectBase)_buf).Pointer + 4 * IntPtr.Size);
		float num = 0f;
		for (int i = 0; i < 128; i++)
		{
			float num2 = ptr[i];
			num += num2 * num2;
		}
		return num;
	}

	private static bool Loud(Speak s, float t)
	{
		if (s.Audio.Count == 0 && t >= s.NextAudioScan)
		{
			ScanAudio(s, t);
		}
		if (s.Audio.Count == 0)
		{
			return false;
		}
		if (_buf == null)
		{
			_buf = new Il2CppStructArray<float>(128L);
		}
		for (int i = 0; i < s.Audio.Count; i++)
		{
			AudioSource val = s.Audio[i];
			try
			{
				if ((Object)(object)val == (Object)null)
				{
					s.Audio.RemoveAt(i--);
				}
				else
				{
					if (!val.isPlaying)
					{
						continue;
					}
					val.GetOutputData(_buf, 0);
					float num = Mathf.Sqrt(SumSquares() / 128f);
					if (num > 0.008f)
					{
						if (!_loggedLoud)
						{
							_loggedLoud = true;
							MelonLogger.Msg($"[Karma] speaking indicator: first voice heard ({(((Object)(object)s.Player != (Object)null) ? ((Object)s.Player).name : "?")}, level {num:0.000})");
						}
						return true;
					}
					continue;
				}
			}
			catch
			{
				s.Audio.RemoveAt(i--);
			}
		}
		return false;
	}

	private static bool Talking(Speak s, float t)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		int num = Parts.Length;
		if (s.Last == null || s.Last.Length != s.Voice.Count * num)
		{
			s.Last = new float[s.Voice.Count * num];
			s.Primed = false;
		}
		bool flag = false;
		for (int i = 0; i < s.Voice.Count; i++)
		{
			Transform val = s.Voice[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = (((Component)val).gameObject.activeInHierarchy ? 1f : 0f);
			try
			{
				RectTransform val2 = ((Il2CppObjectBase)val).TryCast<RectTransform>();
				if ((Object)(object)val2 != (Object)null)
				{
					Vector2 sizeDelta = val2.sizeDelta;
					num2 = sizeDelta.x + sizeDelta.y * 0.5f;
				}
			}
			catch
			{
			}
			if (i > 0)
			{
				Vector3 localScale = val.localScale;
				num3 = localScale.x + localScale.y * 0.5f;
			}
			try
			{
				Graphic val3 = ((i < s.VoiceG.Count) ? s.VoiceG[i] : null);
				if ((Object)(object)val3 != (Object)null)
				{
					Color color = val3.color;
					num4 = color.r + color.g * 2f + color.b * 3f + color.a * 4f;
				}
			}
			catch
			{
			}
			try
			{
				CanvasRenderer val4 = ((i < s.VoiceCR.Count) ? s.VoiceCR[i] : null);
				if ((Object)(object)val4 != (Object)null)
				{
					num5 = val4.GetAlpha();
				}
			}
			catch
			{
			}
			float[] array = new float[5] { num2, num3, num4, num5, num6 };
			for (int j = 0; j < num; j++)
			{
				int num7 = i * num + j;
				if (s.Primed && Mathf.Abs(array[j] - s.Last[num7]) > 0.0005f)
				{
					flag = true;
					if (!_loggedMotion)
					{
						_loggedMotion = true;
						MelonLogger.Msg($"[Karma] speaking indicator: first voice seen ({((Object)val).name} {Parts[j]} {s.Last[num7]:0.###} -> {array[j]:0.###})");
					}
				}
				s.Last[num7] = array[j];
			}
		}
		s.Primed = true;
		if (flag)
		{
			s.LastMotion = t;
		}
		return t - s.LastMotion < 0.35f;
	}

	private static void LogLayout(Transform plate, Transform karma)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (Transform componentsInChild in ((Component)plate).GetComponentsInChildren<Transform>(true))
			{
				if (!((Object)(object)componentsInChild == (Object)null) && !IsUnder(componentsInChild, karma))
				{
					if (++num > 120)
					{
						stringBuilder.Append(" ...");
						break;
					}
					string text = ((Object)componentsInChild).name;
					Transform parent = componentsInChild.parent;
					while ((Object)(object)parent != (Object)null && ((Il2CppObjectBase)parent).Pointer != ((Il2CppObjectBase)plate).Pointer)
					{
						text = ((Object)parent).name + "/" + text;
						parent = parent.parent;
					}
					stringBuilder.Append("\n  ").Append(text).Append(((Component)componentsInChild).gameObject.activeSelf ? "" : " [off]");
				}
			}
			List<string> list = new List<string>();
			foreach (Transform componentsInChild2 in ((Component)plate).GetComponentsInChildren<Transform>(true))
			{
				if ((Object)(object)componentsInChild2 != (Object)null && !IsUnder(componentsInChild2, karma) && VoiceName.IsMatch(((Object)componentsInChild2).name) && ((Object)componentsInChild2).name.IndexOf("mute", StringComparison.OrdinalIgnoreCase) < 0)
				{
					list.Add(((Object)componentsInChild2).name);
				}
			}
			MelonLogger.Msg($"[Karma] speaking indicator: watching {list.Count} voice object(s) [{string.Join(", ", list)}]. Nameplate layout:{stringBuilder}");
		}
		catch
		{
		}
	}

	static NameplateSpeaking()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
