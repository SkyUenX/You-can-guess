using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using Karma.Api;
using Karma.Console;
using Karma.Core;
using Karma.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Menus;

internal class Music
{
	public static MenuPage Page;

	private static MenuLabel _song;

	private static MenuLabel _status;

	private static ToggleButton _panelToggle;

	private static float _next;

	private const uint KeyExtended = 1u;

	private const uint KeyUp = 2u;

	private const byte VolumeMute = 173;

	private const byte VolumeDown = 174;

	private const byte VolumeUp = 175;

	private const byte Next = 176;

	private const byte Previous = 177;

	private const byte Stop = 178;

	private const byte PlayPause = 179;

	private const int LinesBefore = 2;

	private const int LinesAfter = 3;

	private const string Sung = "#FF5CCB";

	private static MenuLabel _lyrics;

	private static int _lyricIndex = -2;

	private static string _lyricKey;

	private static Image _cover;

	private static Texture2D _coverTex;

	private static int _coverSeen = -1;

	private static string _coverFor;

	private static readonly List<RectTransform> _boxes = new List<RectTransform>();

	private static float _fitWidth;

	private static MenuSlider _seek;

	private static float _seekAt = -1f;

	private static float _dragUntil;

	private static float _seekWant;

	private static int _lyricFill = -1;

	[DllImport("user32.dll")]
	private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, IntPtr extraInfo);

	public static void Initialize()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Page = new MenuPage("Music");
		Transform val = Box("[Karma] Music Header", 360f, null);
		GameObject val2 = new GameObject("[Karma] Album Cover");
		val2.transform.SetParent(val, false);
		val2.AddComponent<RectTransform>();
		_cover = val2.AddComponent<Image>();
		_cover.preserveAspect = true;
		((Graphic)_cover).raycastTarget = false;
		((Graphic)_cover).color = new Color(1f, 1f, 1f, 0.08f);
		LayoutElement val3 = val2.AddComponent<LayoutElement>();
		float minHeight = (val3.preferredHeight = 200f);
		val3.minHeight = minHeight;
		val3.flexibleHeight = 0f;
		_song = new MenuLabel(val, "Not playing");
		_status = new MenuLabel(val, "");
		_song.Stretch();
		_status.Stretch();
		_seek = new MenuSlider(Page, "Seek", "Drag to jump to that part of the song.", OnSeek, 0f, 1000f, 0f, floor: true, percent: false);
		ButtonCategory buttonCategory = Page.AddCategory("Controller");
		buttonCategory.AddSingleButton("Previous", () =>
		{
			Press(177);
		}, "Previous song.");
		buttonCategory.AddSingleButton("Play /\nPause", () =>
		{
			Press(179);
		}, "Play or pause.");
		buttonCategory.AddSingleButton("Next", () =>
		{
			Press(176);
		}, "Next song.");
		buttonCategory.AddSingleButton("Stop", () =>
		{
			Press(178);
		}, "Stop playback.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Volume (Windows)");
		buttonCategory2.AddSingleButton("Volume\nDown", () =>
		{
			for (int i = 0; i < 5; i++)
			{
				Press(174);
			}
		}, "Windows volume down a step.");
		buttonCategory2.AddSingleButton("Volume\nUp", () =>
		{
			for (int i = 0; i < 5; i++)
			{
				Press(175);
			}
		}, "Windows volume up a step.");
		buttonCategory2.AddSingleButton("Mute", () =>
		{
			Press(173);
		}, "Mute / unmute Windows.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Show");
		_panelToggle = buttonCategory3.AddToggleButton("QM Media\nPlayer", () =>
		{
			SetPanel(on: true);
		}, () =>
		{
			SetPanel(on: false);
		}, "The now-playing panel above the Quick Menu (cover, song, lyrics).");
		buttonCategory3.AddSingleButton("Chatbox\nSettings", () =>
		{
			Chatbox.Page?.Open();
		}, "Now playing / lyrics in your chatbox.", showJumpBadge: true);
		buttonCategory3.AddSingleButton("Copy\nSong", CopySong, "Copy \"title - artist\" to the clipboard.");
		bool state = !ConfigFile.File.HasKey("MediaPlayer", "Enabled") || ConfigFile.File.GetBool("MediaPlayer", "Enabled", false, false);
		_panelToggle.SetToggleState(state, invoke: false);
		BuildLyricsConsole();
		MediaLyrics.Initialize();
	}

	private static void BuildLyricsConsole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		Page.AddCategory("Lyrics");
		Transform val = Box("[Karma] Lyrics Console", 460f, new Color(0f, 0f, 0f, 0.55f));
		((Component)val).gameObject.AddComponent<RectMask2D>();
		((LayoutGroup)((Component)val).GetComponent<VerticalLayoutGroup>()).padding = new RectOffset(24, 24, 28, 20);
		_lyrics = new MenuLabel(val, "<color=#888888>lyrics show here while a song plays</color>");
		_lyrics.Stretch();
	}

	private static void UpdateCover(string key)
	{
		if (!((Object)(object)_cover == (Object)null))
		{
			if (key != _coverFor)
			{
				_coverFor = key;
				_coverSeen = -1;
				SetCover(null);
			}
			if (key != null && MediaLyrics.TakeCover(key, ref _coverSeen, out var bytes))
			{
				SetCover(bytes);
			}
		}
	}

	private static void SetCover(byte[] image)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = null;
		if (image != null)
		{
			val = new Texture2D(2, 2, (TextureFormat)4, false);
			if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(image)))
			{
				Object.Destroy((Object)(object)val);
				val = null;
			}
			else
			{
				((Texture)val).wrapMode = (TextureWrapMode)1;
			}
		}
		Sprite sprite = _cover.sprite;
		Texture2D coverTex = _coverTex;
		_coverTex = val;
		_cover.sprite = (((Object)(object)val != (Object)null) ? Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f)) : null);
		((Graphic)_cover).color = (Color)(((Object)(object)val != (Object)null) ? Color.white : new Color(1f, 1f, 1f, 0.08f));
		if ((Object)(object)sprite != (Object)null)
		{
			Object.Destroy((Object)(object)sprite);
		}
		if ((Object)(object)coverTex != (Object)null)
		{
			Object.Destroy((Object)(object)coverTex);
		}
	}

	private static Transform Box(string name, float height, Color? background)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(Page.Content, false);
		RectTransform item = val.AddComponent<RectTransform>();
		if (background.HasValue)
		{
			Image val2 = val.AddComponent<Image>();
			((Graphic)val2).color = background.Value;
			((Graphic)val2).raycastTarget = false;
		}
		LayoutElement val3 = val.AddComponent<LayoutElement>();
		float minHeight = (val3.preferredHeight = height);
		val3.minHeight = minHeight;
		VerticalLayoutGroup val4 = val.AddComponent<VerticalLayoutGroup>();
		((LayoutGroup)val4).padding = new RectOffset(24, 24, 12, 12);
		((LayoutGroup)val4).childAlignment = (TextAnchor)4;
		bool childControlWidth = (((HorizontalOrVerticalLayoutGroup)val4).childControlHeight = true);
		((HorizontalOrVerticalLayoutGroup)val4).childControlWidth = childControlWidth;
		childControlWidth = (((HorizontalOrVerticalLayoutGroup)val4).childForceExpandHeight = true);
		((HorizontalOrVerticalLayoutGroup)val4).childForceExpandWidth = childControlWidth;
		_boxes.Add(item);
		return val.transform;
	}

	private static void Fit()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Transform content = Page.Content;
		RectTransform val = (RectTransform)(((object)((content is RectTransform) ? content : null)) ?? ((object)((Component)Page.Content).GetComponent<RectTransform>()));
		float num;
		if (!((Object)(object)val != (Object)null))
		{
			num = 0f;
		}
		else
		{
			Rect rect = val.rect;
			num = rect.width;
		}
		float num2 = num;
		if (num2 < 50f || Mathf.Abs(num2 - _fitWidth) < 1f)
		{
			return;
		}
		_fitWidth = num2;
		foreach (RectTransform box in _boxes)
		{
			box.sizeDelta = new Vector2(num2 - 40f, box.sizeDelta.y);
			LayoutElement component = ((Component)box).GetComponent<LayoutElement>();
			if ((Object)(object)component != (Object)null)
			{
				float minWidth = (component.preferredWidth = num2 - 40f);
				component.minWidth = minWidth;
			}
		}
	}

	private static void OnSeek(float v)
	{
		_seekWant = v / 1000f;
		_seekAt = Time.unscaledTime + 0.25f;
		_dragUntil = Time.unscaledTime + 1.5f;
	}

	private static void UpdateSeek(double pos, double len)
	{
		if (_seek == null)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (_seekAt > 0f && unscaledTime >= _seekAt)
		{
			_seekAt = -1f;
			if (len > 0.0)
			{
				MediaLyrics.Seek((double)_seekWant * len);
				_lyricIndex = -9;
			}
		}
		_seek.SetInteractable(len > 0.0);
		if (unscaledTime >= _dragUntil)
		{
			_seek.SetValue((len > 0.0) ? ((float)(1000.0 * pos / len)) : 0f);
		}
		if ((Object)(object)_seek.SliderPercentText != (Object)null)
		{
			((TMP_Text)_seek.SliderPercentText).text = ((len > 0.0) ? Clock((unscaledTime < _dragUntil) ? ((double)_seekWant * len) : pos) : "");
		}
	}

	private static void UpdateLyrics(string key)
	{
		if (_lyrics == null)
		{
			return;
		}
		if (key == null)
		{
			Show(-2, null, "<color=#888888>nothing playing</color>");
			return;
		}
		List<MediaLyrics.Line> list = MediaLyrics.LinesFor(key);
		if (list == null)
		{
			Show(-3, key, "<color=#888888>looking up lyrics...</color>");
			return;
		}
		if (list.Count == 0)
		{
			Show(-4, key, "<color=#888888>no lyrics found for this song</color>");
			return;
		}
		double num = MediaLyrics.Now();
		int num2 = -1;
		for (int i = 0; i < list.Count && (double)list[i].Time <= num; i++)
		{
			num2 = i;
		}
		int num3 = 0;
		if (num2 >= 0)
		{
			double num4 = list[num2].Time;
			double num5 = ((num2 + 1 < list.Count) ? ((double)list[num2 + 1].Time) : (num4 + 4.0));
			num3 = (int)Math.Round(Math.Clamp(((num5 > num4) ? ((num - num4) / (num5 - num4)) : 1.0) * 1.15, 0.0, 1.0) * 40.0);
		}
		if (num2 == _lyricIndex && key == _lyricKey && num3 == _lyricFill)
		{
			return;
		}
		_lyricFill = num3;
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = Math.Max(0, num2 - 2); j <= Math.Min(list.Count - 1, num2 + 3); j++)
		{
			string text = (string.IsNullOrWhiteSpace(list[j].Text) ? "~" : list[j].Text);
			if (j == num2)
			{
				int num6 = (int)Math.Round((double)(text.Length * num3) / 40.0);
				stringBuilder.Append("<size=118%><b><color=").Append("#FF5CCB").Append('>')
					.Append(Esc(text.Substring(0, num6)))
					.Append("</color>")
					.Append(Esc(text.Substring(num6)))
					.Append("</b></size>");
				stringBuilder.Append('\n');
				continue;
			}
			text = Esc(text);
			if (j < num2)
			{
				stringBuilder.Append("<color=#9a9a9a>").Append(text).Append("</color>");
			}
			else
			{
				stringBuilder.Append("<color=#cfcfcf><size=90%>").Append(text).Append("</size></color>");
			}
			stringBuilder.Append('\n');
		}
		if (num2 < 0)
		{
			stringBuilder.Insert(0, "<color=#888888>~ ~ ~</color>\n");
		}
		Show(num2, key, stringBuilder.ToString().TrimEnd('\n'));
	}

	private static void Show(int index, string key, string text)
	{
		if (index >= 0 || index != _lyricIndex || !(key == _lyricKey))
		{
			_lyricIndex = index;
			_lyricKey = key;
			_lyrics.SetText(text);
		}
	}

	private static void Press(byte key)
	{
		keybd_event(key, 0, 1u, IntPtr.Zero);
		keybd_event(key, 0, 3u, IntPtr.Zero);
		MediaLyrics.Poke();
		_next = 0f;
	}

	private static void SetPanel(bool on)
	{
		ConfigFile.File.SetBool("MediaPlayer", "Enabled", on);
		try
		{
			if ((Object)(object)KarmaUI.MediaPanel != (Object)null)
			{
				KarmaUI.MediaPanel.SetActive(on);
			}
		}
		catch
		{
		}
	}

	private static void CopySong()
	{
		if (MediaLyrics.Current(out var title, out var artist) == null)
		{
			VRConsole.Log("Music: nothing playing");
			return;
		}
		GUIUtility.systemCopyBuffer = (string.IsNullOrEmpty(artist) ? title : (title + " - " + artist));
		VRConsole.Log("Music: copied " + GUIUtility.systemCopyBuffer);
	}

	public static void Tick()
	{
		if (_song == null || !_song.GameObject.activeInHierarchy)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < _next)
		{
			return;
		}
		_next = unscaledTime + 0.08f;
		Fit();
		if (!MediaLyrics.Available)
		{
			MediaLyrics.Initialize();
			_song.SetText("Waiting for Windows' media session...");
			_status.SetText("");
			return;
		}
		MediaLyrics.Tick();
		string text = MediaLyrics.Current(out var title, out var artist);
		UpdateLyrics(text);
		UpdateCover(text);
		if (text == null)
		{
			_song.SetText("Not playing");
			_status.SetText("Start something in Spotify / your browser");
			return;
		}
		_song.SetText("<b>" + Esc(title) + "</b>" + (string.IsNullOrEmpty(artist) ? "" : ("\n<size=80%>" + Esc(artist) + "</size>")));
		double num = MediaLyrics.Now();
		double length = MediaLyrics.Length;
		UpdateSeek(num, length);
		string text2 = (MediaLyrics.Playing ? "Playing" : "Paused");
		_status.SetText((length > 0.0) ? $"{text2}  {Clock(num)} / {Clock(length)}  ({(int)(100.0 * num / length)}%)" : text2);
	}

	private static string Clock(double s)
	{
		int num = Math.Max(0, (int)s);
		return num / 60 + ":" + (num % 60).ToString("00");
	}

	private static string Esc(string s)
	{
		return (s ?? "").Replace("<", "‹").Replace(">", "›");
	}
}
