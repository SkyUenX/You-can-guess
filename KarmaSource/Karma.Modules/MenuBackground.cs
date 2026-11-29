using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.Api;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class MenuBackground
{
	private sealed class Loaded
	{
		public string Name;

		public string Path;

		public Sprite[] Sprites;

		public float[] Delays;

		public bool Animated;
	}

	private static MelonPreferences_Category _cat;

	private static MelonPreferences_Entry<bool> _enabled;

	private static MelonPreferences_Entry<float> _opacity;

	private static MelonPreferences_Entry<string> _current;

	private static readonly string[] Dirs = new string[3]
	{
		"C:\\Program Files (x86)\\Steam\\steamapps\\common\\VRChat - 1936\\Mods\\Sanity\\Backgrounds",
		"C:\\Program Files (x86)\\Steam\\steamapps\\common\\VRChat - 1937\\Mods\\Sanity\\Backgrounds",
		Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "Assets", "Backgrounds")
	};

	private static List<string> _files;

	private static Loaded _loaded;

	private static int _frame;

	private static float _nextFrame;

	private static Image _img;

	private static float _nextFind;

	public static string Folder
	{
		get
		{
			string[] dirs = Dirs;
			foreach (string text in dirs)
			{
				if (Directory.Exists(text))
				{
					return text;
				}
			}
			return Dirs[2];
		}
	}

	public static bool Enabled
	{
		get
		{
			Prefs();
			return _enabled?.Value ?? false;
		}
		set
		{
			Prefs();
			if (_enabled != null)
			{
				_enabled.Value = value;
				Save();
			}
			if (!value)
			{
				Restore();
			}
		}
	}

	public static float Opacity
	{
		get
		{
			Prefs();
			return Mathf.Clamp01(_opacity?.Value ?? 1f);
		}
		set
		{
			Prefs();
			if (_opacity != null)
			{
				_opacity.Value = Mathf.Clamp01(value);
				Save();
			}
		}
	}

	public static List<string> Files
	{
		get
		{
			if (_files == null)
			{
				Rescan();
			}
			return _files;
		}
	}

	public static string CurrentName => _loaded?.Name ?? _current?.Value ?? "";

	private static void Prefs()
	{
		if (_cat != null)
		{
			return;
		}
		try
		{
			_cat = MelonPreferences.CreateCategory("KarmaMenuBackground", "Karma Menu Background");
			_enabled = _cat.CreateEntry<bool>("Enabled", false, "Custom menu background on", (string)null, false, false, (ValueValidator)null, (string)null);
			_opacity = _cat.CreateEntry<float>("Opacity", 1f, "Background opacity 0-1", (string)null, false, false, (ValueValidator)null, (string)null);
			_current = _cat.CreateEntry<string>("File", "", "Current background file name", (string)null, false, false, (ValueValidator)null, (string)null);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Background prefs: " + ex.Message);
		}
	}

	private static void Save()
	{
		try
		{
			MelonPreferences_Category cat = _cat;
			if (cat != null)
			{
				cat.SaveToFile(false);
			}
		}
		catch
		{
		}
	}

	public static void Rescan()
	{
		_files = new List<string>();
		try
		{
			if (Directory.Exists(Folder))
			{
				string[] files = Directory.GetFiles(Folder);
				foreach (string text in files)
				{
					switch (Path.GetExtension(text).ToLowerInvariant())
					{
					case ".png":
					case ".jpg":
					case ".jpeg":
					case ".gif":
						_files.Add(text);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Background scan: " + ex.Message);
		}
		_files.Sort(StringComparer.OrdinalIgnoreCase);
		MelonLogger.Msg($"[Karma] Menu Background: {_files.Count} file(s) in {Folder}");
	}

	public static string Next(int dir = 1)
	{
		List<string> files = Files;
		if (files.Count == 0)
		{
			MelonLogger.Warning("[Karma] Menu Background: no files in " + Folder);
			return "(none)";
		}
		int num = -1;
		if (_loaded != null)
		{
			num = files.FindIndex((string f) => string.Equals(f, _loaded.Path, StringComparison.OrdinalIgnoreCase));
		}
		num = (num + dir + files.Count) % files.Count;
		LoadFile(files[num]);
		if (_loaded == null)
		{
			return "(failed)";
		}
		return _loaded.Name;
	}

	public static void LoadFile(string path)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			FreeLoaded();
			byte[] array = File.ReadAllBytes(path);
			string text = Path.GetExtension(path).ToLowerInvariant();
			Loaded loaded = new Loaded
			{
				Name = Path.GetFileNameWithoutExtension(path),
				Path = path
			};
			if (text == ".gif")
			{
				List<GifDecoder.Frame> list = GifDecoder.Decode(array, 384);
				if (list == null || list.Count == 0)
				{
					MelonLogger.Warning("[Karma] Menu Background: couldn't decode " + loaded.Name);
					return;
				}
				loaded.Sprites = list.Select((GifDecoder.Frame f) => ToSprite(f.Tex)).ToArray();
				loaded.Delays = list.Select((GifDecoder.Frame f) => f.Delay).ToArray();
				loaded.Animated = loaded.Sprites.Length > 1;
			}
			else
			{
				Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false)
				{
					wrapMode = (TextureWrapMode)1,
					filterMode = (FilterMode)1
				};
				((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
				if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(array)))
				{
					MelonLogger.Warning("[Karma] Menu Background: couldn't load " + loaded.Name);
					return;
				}
				loaded.Sprites = new Sprite[1] { ToSprite(val) };
				loaded.Delays = new float[1] { 1f };
			}
			_loaded = loaded;
			_frame = 0;
			_nextFrame = 0f;
			Prefs();
			if (_current != null)
			{
				_current.Value = Path.GetFileName(path);
				Save();
			}
			MelonLogger.Msg($"[Karma] Menu Background: {loaded.Name} ({loaded.Sprites.Length} frame(s){(loaded.Animated ? ", animated" : "")})");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Background load: " + ex.Message);
		}
	}

	private static Sprite ToSprite(Texture2D tex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Sprite val = Sprite.Create(tex, new Rect(0f, 0f, (float)((Texture)tex).width, (float)((Texture)tex).height), new Vector2(0.5f, 0.5f), 100f);
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		return val;
	}

	private static void FreeLoaded()
	{
		if (_loaded?.Sprites == null)
		{
			return;
		}
		Sprite[] sprites = _loaded.Sprites;
		foreach (Sprite val in sprites)
		{
			try
			{
				if ((Object)(object)val != (Object)null)
				{
					Texture2D texture = val.texture;
					Object.Destroy((Object)(object)val);
					if ((Object)(object)texture != (Object)null)
					{
						Object.Destroy((Object)(object)texture);
					}
				}
			}
			catch
			{
			}
		}
		_loaded = null;
	}

	public static void OnUpdate()
	{
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if ((Object)(object)_img == (Object)null && unscaledTime >= _nextFind)
		{
			_nextFind = unscaledTime + 2f;
			EnsureImage();
		}
		if ((Object)(object)_img == (Object)null)
		{
			return;
		}
		if (_loaded == null)
		{
			if (!string.IsNullOrEmpty(_current?.Value))
			{
				string text = Files.FirstOrDefault((string f) => string.Equals(Path.GetFileName(f), _current.Value, StringComparison.OrdinalIgnoreCase));
				if (text != null)
				{
					LoadFile(text);
				}
			}
			if (_loaded == null)
			{
				if (Files.Count <= 0)
				{
					return;
				}
				LoadFile(Files[0]);
			}
			if (_loaded == null)
			{
				return;
			}
		}
		if (_loaded.Animated && _loaded.Sprites.Length > 1 && unscaledTime >= _nextFrame)
		{
			_frame = (_frame + 1) % _loaded.Sprites.Length;
			_nextFrame = unscaledTime + Mathf.Max(0.02f, _loaded.Delays[_frame]);
		}
		Sprite val = _loaded.Sprites[Mathf.Clamp(_frame, 0, _loaded.Sprites.Length - 1)];
		try
		{
			if (!((Component)_img).gameObject.activeSelf)
			{
				((Component)_img).gameObject.SetActive(true);
			}
			if ((Object)(object)_img.sprite == (Object)null || ((Il2CppObjectBase)_img.sprite).Pointer != ((Il2CppObjectBase)val).Pointer)
			{
				_img.sprite = val;
			}
			Color val2 = new Color(1f, 1f, 1f, Opacity);
			if (((Graphic)_img).color != val2)
			{
				((Graphic)_img).color = val2;
			}
		}
		catch
		{
			_img = null;
		}
	}

	private static void Restore()
	{
		if ((Object)(object)_img != (Object)null)
		{
			try
			{
				Object.Destroy((Object)(object)((Component)_img).gameObject);
			}
			catch
			{
			}
			_img = null;
		}
	}

	private static void EnsureImage()
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Transform val = UserInterface();
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			Transform val2 = val.Find("Canvas_QuickMenu(Clone)/CanvasGroup/Container/Window");
			if ((Object)(object)val2 == (Object)null)
			{
				return;
			}
			Transform val3 = val2.Find("QMParent");
			if ((Object)(object)val3 == (Object)null)
			{
				return;
			}
			Transform val4 = FindByName(val3, "[Karma] MenuBg");
			if ((Object)(object)val4 != (Object)null)
			{
				_img = ((Component)val4).GetComponent<Image>();
				return;
			}
			Transform val5 = FindByPrefix(val3, "BackgroundLayer", 4) ?? val3;
			GameObject val6 = new GameObject("[Karma] MenuBg");
			val6.layer = ((Component)val3).gameObject.layer;
			RectTransform val7 = val6.AddComponent<RectTransform>();
			((Transform)val7).SetParent(val5, false);
			val7.anchorMin = Vector2.zero;
			val7.anchorMax = Vector2.one;
			val7.pivot = new Vector2(0.5f, 0.5f);
			val7.offsetMin = Vector2.zero;
			val7.offsetMax = Vector2.zero;
			try
			{
				val6.AddComponent<LayoutElement>().ignoreLayout = true;
			}
			catch
			{
			}
			((Transform)val7).SetAsLastSibling();
			Image val8 = val6.AddComponent<Image>();
			((Graphic)val8).raycastTarget = false;
			val8.type = (Type)0;
			val8.preserveAspect = false;
			((Graphic)val8).color = new Color(1f, 1f, 1f, Opacity);
			_img = val8;
			MelonLogger.Msg("[Karma] Menu Background: image created under " + ((Object)val5).name);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Background create: " + ex.Message);
		}
	}

	private static Transform FindByPrefix(Transform root, string prefix, int maxDepth)
	{
		List<Transform> list = new List<Transform> { root };
		for (int i = 0; i < maxDepth; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			List<Transform> list2 = new List<Transform>();
			foreach (Transform item in list)
			{
				for (int j = 0; j < item.childCount; j++)
				{
					Transform child = item.GetChild(j);
					if (((Object)child).name.StartsWith(prefix, StringComparison.Ordinal))
					{
						return child;
					}
					list2.Add(child);
				}
			}
			list = list2;
		}
		return null;
	}

	private static Transform FindByName(Transform root, string name, int maxDepth = 5)
	{
		if (maxDepth < 0)
		{
			return null;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (((Object)child).name == name)
			{
				return child;
			}
			Transform val = FindByName(child, name, maxDepth - 1);
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
		}
		return null;
	}

	private static Transform UserInterface()
	{
		Transform val = KarmaUI.Launchpad;
		while ((Object)(object)val != (Object)null)
		{
			if (((Object)val).name == "UserInterface")
			{
				return val;
			}
			val = val.parent;
		}
		GameObject val2 = GameObject.Find("UserInterface");
		if (!((Object)(object)val2 != (Object)null))
		{
			return null;
		}
		return val2.transform;
	}

	public static void OpenFolder()
	{
		try
		{
			Directory.CreateDirectory(Folder);
			Process.Start(new ProcessStartInfo(Folder)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Background folder: " + ex.Message);
		}
	}
}
