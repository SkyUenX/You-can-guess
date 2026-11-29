using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Karma.Api;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ColorApi;

public static class GlowTheme
{
	private sealed class Anchor
	{
		public Graphic G;

		public float W;
	}

	private const string QmName = "Canvas_QuickMenu(Clone)";

	private const string MmName = "Canvas_MainMenu(Clone)";

	private const float OpenDelay = 0.12f;

	private const float FullInterval = 2f;

	private const float HueJumpDeg = 20f;

	private const float LogEvery = 1.5f;

	private const int MaxAnchors = 24;

	private static readonly List<Anchor> _anchors;

	private static Transform _qm;

	private static Transform _mm;

	private static GraphicRaycaster _qmRay;

	private static GraphicRaycaster _mmRay;

	private static Transform _root;

	private static float _nextFull;

	private static float _nextFind;

	private static float _lastLog;

	private static string _loggedHex;

	private static string _savedHex;

	private static bool _loaded;

	private static readonly float[] _bins;

	private static readonly Vector3[] _sums;

	private static readonly List<Anchor> _cands;

	private static readonly List<int> _candBins;

	private static Color _loggedCol;

	public static Color Current
	{
		[CompilerGenerated]
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public static string Hex { get; private set; }

	private static string SavePath => Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "glowtheme.txt");

	public static void OnUpdate()
	{
		if (!_loaded)
		{
			_loaded = true;
			LoadSaved();
		}
		float unscaledTime = Time.unscaledTime;
		Transform val = OpenMenu(unscaledTime);
		if ((Object)(object)val == (Object)null)
		{
			_root = null;
			_anchors.Clear();
			FlushLog(unscaledTime);
			return;
		}
		if ((Object)(object)_root == (Object)null || ((Il2CppObjectBase)val).Pointer != ((Il2CppObjectBase)_root).Pointer)
		{
			_root = val;
			_anchors.Clear();
			_nextFull = unscaledTime + 0.12f;
		}
		if (unscaledTime >= _nextFull)
		{
			_nextFull = unscaledTime + 2f;
			FullSample(val);
		}
		else
		{
			TrackAnchors(unscaledTime);
		}
		FlushLog(unscaledTime);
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

	private static Transform OpenMenu(float t)
	{
		try
		{
			if (((Object)(object)_qm == (Object)null || (Object)(object)_mm == (Object)null) && t >= _nextFind)
			{
				_nextFind = t + 1f;
				Transform val = UserInterface();
				if ((Object)(object)val != (Object)null)
				{
					if ((Object)(object)_qm == (Object)null)
					{
						_qm = val.Find("Canvas_QuickMenu(Clone)");
						_qmRay = (((Object)(object)_qm != (Object)null) ? ((Component)_qm).GetComponent<GraphicRaycaster>() : null);
					}
					if ((Object)(object)_mm == (Object)null)
					{
						_mm = val.Find("Canvas_MainMenu(Clone)");
						_mmRay = (((Object)(object)_mm != (Object)null) ? ((Component)_mm).GetComponent<GraphicRaycaster>() : null);
					}
				}
			}
			if ((Object)(object)_qm != (Object)null && ((Component)_qm).gameObject.activeInHierarchy && ((Object)(object)_qmRay == (Object)null || ((Behaviour)_qmRay).enabled))
			{
				return _qm;
			}
			if ((Object)(object)_mm != (Object)null && ((Component)_mm).gameObject.activeInHierarchy && ((Object)(object)_mmRay == (Object)null || ((Behaviour)_mmRay).enabled))
			{
				return _mm;
			}
		}
		catch
		{
			_qm = (_mm = null);
			_qmRay = (_mmRay = null);
		}
		return null;
	}

	private static bool Ours(string n)
	{
		if (!n.StartsWith("Karma", StringComparison.Ordinal))
		{
			return n.StartsWith("[Karma]", StringComparison.Ordinal);
		}
		return true;
	}

	private static bool IsOurs(Graphic gr)
	{
		if (Ours(((Object)gr).name))
		{
			return true;
		}
		Transform parent = ((Component)gr).transform.parent;
		if ((Object)(object)parent == (Object)null)
		{
			return false;
		}
		if (Ours(((Object)parent).name))
		{
			return true;
		}
		parent = parent.parent;
		if ((Object)(object)parent != (Object)null)
		{
			return Ours(((Object)parent).name);
		}
		return false;
	}

	private static void FullSample(Transform root)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Array.Clear(_bins, 0, 36);
			Array.Clear(_sums, 0, 36);
			_cands.Clear();
			_candBins.Clear();
			float num = default;
			float num2 = default;
			float num3 = default;
			foreach (Graphic componentsInChild in ((Component)root).GetComponentsInChildren<Graphic>(false))
			{
				if ((Object)(object)componentsInChild == (Object)null || !((Behaviour)componentsInChild).enabled)
				{
					continue;
				}
				Color color = componentsInChild.color;
				if (color.a < 0.5f)
				{
					continue;
				}
				Color.RGBToHSV(color, ref num, ref num2, ref num3);
				if (num2 < 0.45f || num3 < 0.45f || IsOurs(componentsInChild))
				{
					continue;
				}
				Rect rect = componentsInChild.rectTransform.rect;
				float num4 = Mathf.Clamp(Math.Abs(rect.width * rect.height), 50f, 20000f);
				try
				{
					if ((Object)(object)((Component)componentsInChild).GetComponent<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>() != (Object)null)
					{
						num4 *= 4f;
					}
				}
				catch
				{
				}
				int num5 = Math.Min(35, Math.Max(0, (int)(num * 36f)));
				_bins[num5] += num4;
				ref Vector3 reference = ref _sums[num5];
				reference += new Vector3(color.r, color.g, color.b) * num4;
				_cands.Add(new Anchor
				{
					G = componentsInChild,
					W = num4
				});
				_candBins.Add(num5);
			}
			int num6 = -1;
			float num7 = 0f;
			for (int i = 0; i < 36; i++)
			{
				float num8 = _bins[i] + 0.5f * (_bins[(i + 35) % 36] + _bins[(i + 1) % 36]);
				if (num8 > num7)
				{
					num7 = num8;
					num6 = i;
				}
			}
			if (num6 < 0 || _bins[num6] <= 0f)
			{
				_anchors.Clear();
				_cands.Clear();
				return;
			}
			_anchors.Clear();
			for (int j = 0; j < _cands.Count; j++)
			{
				int num9 = Math.Abs(_candBins[j] - num6);
				num9 = Math.Min(num9, 36 - num9);
				if (num9 <= 1)
				{
					_anchors.Add(_cands[j]);
				}
			}
			_anchors.Sort((Anchor a, Anchor b) => b.W.CompareTo(a.W));
			if (_anchors.Count > 24)
			{
				_anchors.RemoveRange(24, _anchors.Count - 24);
			}
			_cands.Clear();
			Vector3 val = _sums[num6] / _bins[num6];
			Set(Boost(new Color(val.x, val.y, val.z, 1f)));
		}
		catch
		{
			_anchors.Clear();
			_cands.Clear();
		}
	}

	private static void TrackAnchors(float t)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_anchors.Count == 0)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		int num5 = 0;
		for (int i = 0; i < _anchors.Count; i++)
		{
			Anchor anchor = _anchors[i];
			try
			{
				if (!((Object)(object)anchor.G == (Object)null) && ((Behaviour)anchor.G).enabled && ((Component)anchor.G).gameObject.activeInHierarchy)
				{
					Color color = anchor.G.color;
					if (!(color.a < 0.3f))
					{
						num += color.r * anchor.W;
						num2 += color.g * anchor.W;
						num3 += color.b * anchor.W;
						num4 += anchor.W;
						num5++;
					}
				}
			}
			catch
			{
			}
		}
		if (num5 * 2 < _anchors.Count || num4 <= 0f)
		{
			_nextFull = t;
			return;
		}
		Color val = new Color(num / num4, num2 / num4, num3 / num4, 1f);
		float num6 = default;
		float num7 = default;
		float num8 = default;
		Color.RGBToHSV(val, ref num6, ref num7, ref num8);
		if (num7 < 0.3f || num8 < 0.3f)
		{
			_nextFull = t;
			return;
		}
		val = Boost(val);
		float num9 = default;
		float num10 = default;
		Color.RGBToHSV(val, ref num9, ref num6, ref num10);
		float num11 = default;
		Color.RGBToHSV(Current, ref num11, ref num10, ref num6);
		Set(val);
		if (Mathf.Abs(Mathf.DeltaAngle(num11 * 360f, num9 * 360f)) > 20f)
		{
			_nextFull = t + 0.25f;
		}
	}

	private static Color Boost(Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		float num = default;
		float val = default;
		float val2 = default;
		Color.RGBToHSV(c, ref num, ref val, ref val2);
		Color result = Color.HSVToRGB(num, Math.Max(val, 0.7f), Math.Max(val2, 0.95f));
		result.a = 1f;
		return result;
	}

	private static void Set(Color col)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		col.a = 1f;
		if (!(Math.Max(Math.Abs(col.r - Current.r), Math.Max(Math.Abs(col.g - Current.g), Math.Abs(col.b - Current.b))) < 0.006f))
		{
			Current = col;
			Hex = "#" + ColorUtility.ToHtmlStringRGB(col);
		}
	}

	private static void FlushLog(float t)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Hex == _loggedHex || t - _lastLog < 1.5f || Math.Max(Math.Abs(Current.r - _loggedCol.r), Math.Max(Math.Abs(Current.g - _loggedCol.g), Math.Abs(Current.b - _loggedCol.b))) < 0.06f)
		{
			return;
		}
		_lastLog = t;
		_loggedHex = Hex;
		_loggedCol = Current;
		MelonLogger.Msg("[Karma] Menu Glow colour " + Hex);
		if (!(Hex != _savedHex))
		{
			return;
		}
		_savedHex = Hex;
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
			File.WriteAllText(SavePath, Hex);
		}
		catch
		{
		}
	}

	private static void LoadSaved()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Color col = default;
			if (File.Exists(SavePath) && ColorUtility.TryParseHtmlString(File.ReadAllText(SavePath).Trim(), ref col))
			{
				Set(col);
				_loggedHex = (_savedHex = Hex);
			}
		}
		catch
		{
		}
	}

	static GlowTheme()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Current = new Color(1f, 0f, 0.27f);
		Hex = "#FF0045";
		_anchors = new List<Anchor>();
		_lastLog = -100f;
		_bins = new float[36];
		_sums = new Vector3[36];
		_cands = new List<Anchor>();
		_candBins = new List<int>();
		_loggedCol = new Color(-1f, -1f, -1f);
	}
}
