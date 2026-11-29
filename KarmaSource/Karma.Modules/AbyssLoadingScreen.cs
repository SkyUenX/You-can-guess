using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.ColorApi;
using Karma.Core;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.Modules;

internal static class AbyssLoadingScreen
{
	private sealed class Bit
	{
		public RectTransform Rt;

		public Image Img;

		public float A;

		public float R;

		public float Speed;

		public float Size;

		public float Phase;

		public Vector2 Home;
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr LoadFromFileFn(IntPtr path, uint crc, ulong offset);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr LoadAssetFn(IntPtr bundle, IntPtr name, IntPtr type);

	private const float Distance = 9f;

	private const float UnitsPerMetre = 100f;

	private const int EnvCount = 256;

	private const int MoteCount = 96;

	private const float EmblemSize = 720f;

	private static GameObject _root;

	private static float _born;

	private static float _nextPulse;

	private static float _pulseStart = -100f;

	private static float _nextGlitch;

	private static float _glitchEnd;

	private static readonly Random _rng = new Random();

	private static Image _field;

	private static Image _shock;

	private static Image _corona;

	private static Image _halo;

	private static Image _emblem;

	private static Image _glitchA;

	private static Image _glitchB;

	private static RectTransform _emblemGroup;

	private static RectTransform _canvasRt;

	private static readonly Image[] _strata = new Image[3];

	private static readonly Image[] _rings = new Image[4];

	private static readonly float[] StrataSpin = new float[3] { 2.2f, -3.4f, 4.6f };

	private static readonly float[] StrataSize = new float[3] { 2400f, 1800f, 1350f };

	private static readonly float[] StrataAlpha = new float[3] { 0.32f, 0.26f, 0.22f };

	private static readonly float[] RingSpin = new float[4] { -6f, 4.5f, -8.5f, 7f };

	private static readonly float[] RingSize = new float[4] { 1220f, 1040f, 900f, 790f };

	private static readonly List<Bit> _env = new List<Bit>();

	private static readonly List<Bit> _motes = new List<Bit>();

	private static Sprite _dot;

	private static Sprite _abyss;

	private static Sprite _rupture;

	private static Sprite _ring;

	private static Sprite _shockSprite;

	private static Sprite _emblemSprite;

	private static Sprite _haloSprite;

	private static List<Vector2> _contour;

	private const string PrefabPath = "Assets/KARMA_AbyssProtocol/Prefabs/Karma_AbyssProtocol.prefab";

	private const float AuthoredDistance = 12f;

	private static GameObject _prefab;

	private static bool _bundleTried;

	private const int HaloRes = 256;

	private const int HaloPad = 48;

	private static string BundlePath => Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "Assets", "Abyss", "karmaabyss");

	private static float HaloScale => 1.375f;

	private static GameObject Prefab()
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_prefab != (Object)null || _bundleTried)
		{
			return _prefab;
		}
		_bundleTried = true;
		string bundlePath = BundlePath;
		if (!File.Exists(bundlePath))
		{
			MelonLogger.Msg("[Karma] Abyss: no bundle at " + bundlePath + " (using the runtime recreation)");
			return null;
		}
		try
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IL2CPP.il2cpp_resolve_icall("UnityEngine.AssetBundle::LoadFromFile_Internal(System.String,System.UInt32,System.UInt64)");
			if (intPtr2 != IntPtr.Zero)
			{
				intPtr = Marshal.GetDelegateForFunctionPointer<LoadFromFileFn>(intPtr2)(IL2CPP.ManagedStringToIl2Cpp(bundlePath), 0u, 0uL);
			}
			if (intPtr == IntPtr.Zero)
			{
				MelonLogger.Warning("[Karma] Abyss: Unity didn't open the bundle");
				return null;
			}
			IntPtr intPtr3 = IL2CPP.il2cpp_resolve_icall("UnityEngine.AssetBundle::LoadAsset_Internal(System.String,System.Type)");
			if (intPtr3 == IntPtr.Zero)
			{
				MelonLogger.Warning("[Karma] Abyss: no native LoadAsset");
				return null;
			}
			IntPtr pointer = ((Il2CppObjectBase)Il2CppType.Of<GameObject>()).Pointer;
			IntPtr intPtr4 = Marshal.GetDelegateForFunctionPointer<LoadAssetFn>(intPtr3)(intPtr, IL2CPP.ManagedStringToIl2Cpp("Assets/KARMA_AbyssProtocol/Prefabs/Karma_AbyssProtocol.prefab"), pointer);
			if (intPtr4 == IntPtr.Zero)
			{
				MelonLogger.Warning("[Karma] Abyss: the bundle has no Assets/KARMA_AbyssProtocol/Prefabs/Karma_AbyssProtocol.prefab");
				return null;
			}
			_prefab = ((Il2CppObjectBase)new Object(intPtr4)).TryCast<GameObject>();
			if ((Object)(object)_prefab != (Object)null)
			{
				GameObject prefab = _prefab;
				((Object)prefab).hideFlags = (HideFlags)(((Object)prefab).hideFlags | 0x20);
				MelonLogger.Msg("[Karma] Abyss: loaded Karma_AbyssProtocol from the package bundle");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Abyss: bundle: " + ex.Message);
		}
		return _prefab;
	}

	private static bool MountPackage(GameObject bg, Transform view)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Prefab();
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		GameObject val2 = ((Il2CppObjectBase)Object.Instantiate<GameObject>(val)).TryCast<GameObject>();
		if ((Object)(object)val2 == (Object)null)
		{
			return false;
		}
		val2.SetActive(false);
		((Object)val2).name = "[Karma] Abyss Protocol";
		val2.transform.SetParent(bg.transform, true);
		val2.transform.position = view.position + view.forward * 12f;
		val2.transform.rotation = Quaternion.LookRotation(view.forward, Vector3.up);
		SetLayer(val2.transform, bg.layer);
		val2.SetActive(true);
		_root = null;
		MelonLogger.Msg("[Karma] Abyss Protocol (package) up");
		return true;
	}

	public static void Attach(GameObject bg)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)bg == (Object)null)
		{
			return;
		}
		try
		{
			HideVrchatBackground(bg.transform);
			Transform view = (((Object)(object)Camera.main != (Object)null) ? ((Component)Camera.main).transform : bg.transform);
			if (MountPackage(bg, view) || !Assets())
			{
				return;
			}
			HideVrchatBackground(bg.transform);
			Camera main = Camera.main;
			Transform val = (((Object)(object)main != (Object)null) ? ((Component)main).transform : bg.transform);
			_root = new GameObject("[Karma] Abyss");
			_root.layer = bg.layer;
			_root.transform.SetParent(bg.transform, false);
			_root.AddComponent<Canvas>().renderMode = (RenderMode)2;
			_canvasRt = _root.GetComponent<RectTransform>();
			_canvasRt.sizeDelta = new Vector2(2600f, 1500f);
			((Transform)_canvasRt).position = val.position + val.forward * 9f;
			((Transform)_canvasRt).rotation = Quaternion.LookRotation(val.forward, Vector3.up);
			Vector3 lossyScale = bg.transform.lossyScale;
			((Transform)_canvasRt).localScale = new Vector3(0.01f / Mathf.Max(0.0001f, lossyScale.x), 0.01f / Mathf.Max(0.0001f, lossyScale.y), 0.01f / Mathf.Max(0.0001f, lossyScale.z));
			_field = Img("Abyss", _root.transform, _abyss, new Vector2(4200f, 4200f));
			for (int i = 0; i < 3; i++)
			{
				_strata[i] = Img("Rupture " + i, _root.transform, _rupture, Vector2.one * StrataSize[i]);
			}
			_env.Clear();
			for (int j = 0; j < 256; j++)
			{
				Bit bit = NewBit(_root.transform);
				Respawn(bit, anywhere: true);
				_env.Add(bit);
			}
			for (int k = 0; k < 4; k++)
			{
				_rings[k] = Img("Containment " + k, _root.transform, _ring, Vector2.one * RingSize[k]);
				((Transform)((Graphic)_rings[k]).rectTransform).localEulerAngles = new Vector3(0f, 0f, (float)k * 37f);
			}
			_shock = Img("Shockwave", _root.transform, _shockSprite, Vector2.one * 700f);
			_emblemGroup = new GameObject("Emblem")
			{
				layer = bg.layer
			}.AddComponent<RectTransform>();
			((Transform)_emblemGroup).SetParent(_root.transform, false);
			_emblemGroup.sizeDelta = Vector2.one * 720f;
			_corona = Img("Corona", (Transform)(object)_emblemGroup, _dot, Vector2.one * 720f * 1.9f);
			_halo = Img("Halo", (Transform)(object)_emblemGroup, _haloSprite, Vector2.one * 720f * HaloScale);
			_glitchA = Img("Fracture A", (Transform)(object)_emblemGroup, _emblemSprite, Vector2.one * 720f);
			_glitchB = Img("Fracture B", (Transform)(object)_emblemGroup, _emblemSprite, Vector2.one * 720f);
			_emblem = Img("Emblem", (Transform)(object)_emblemGroup, _emblemSprite, Vector2.one * 720f);
			_motes.Clear();
			for (int l = 0; l < 96; l++)
			{
				if (_contour.Count <= 0)
				{
					break;
				}
				Bit bit2 = NewBit((Transform)(object)_emblemGroup);
				bit2.Home = _contour[_rng.Next(_contour.Count)];
				bit2.Size = Rand(9f, 22f);
				bit2.Phase = Rand(0f, 6.3f);
				bit2.Speed = Rand(0.6f, 1.6f);
				_motes.Add(bit2);
			}
			float num = (_born = Time.unscaledTime);
			_pulseStart = -100f;
			_nextPulse = num + Rand(7f, 11f);
			_nextGlitch = num + Rand(5f, 9f);
			SetLayer(_root.transform, bg.layer);
			Tick();
			MelonLogger.Msg("[Karma] Abyss loading screen up");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Abyss loading screen: " + ex.Message);
		}
	}

	public static void Tick()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_root == (Object)null)
		{
			return;
		}
		try
		{
			if (!_root.activeInHierarchy)
			{
				return;
			}
		}
		catch
		{
			_root = null;
			return;
		}
		float unscaledTime = Time.unscaledTime;
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
		Color current = GlowTheme.Current;
		float num2 = Smooth(Mathf.Clamp01((unscaledTime - _born) / 2f));
		if (unscaledTime >= _nextPulse)
		{
			_pulseStart = unscaledTime;
			_nextPulse = unscaledTime + Rand(25f, 49f);
		}
		float num3 = unscaledTime - _pulseStart;
		float num4;
		if (num3 < 0f)
		{
			num4 = 0f;
		}
		else if (num3 < 3f)
		{
			num4 = Smooth(num3 / 3f);
		}
		else if (num3 < 4.2f)
		{
			num4 = 1f;
		}
		else if (num3 < 6.5f)
		{
			num4 = 1f - 0.7f * (num3 - 4.2f) / 2.3f;
		}
		else
		{
			num4 = ((num3 < 8.5f) ? (0.3f * (1f - (num3 - 6.5f) / 2f)) : 0f);
		}
		float num5 = ((num3 >= 3f && num3 < 4.2f) ? Mathf.Sin((num3 - 3f) / 1.2f * (float)Math.PI) : 0f);
		float num6 = ((num3 >= 4.2f && num3 < 6.5f) ? ((num3 - 4.2f) / 2.3f) : (-1f));
		((Graphic)_field).color = new Color(current.r * 0.22f, current.g * 0.22f, current.b * 0.22f, num2);
		for (int i = 0; i < 3; i++)
		{
			RectTransform rectTransform = ((Graphic)_strata[i]).rectTransform;
			((Transform)rectTransform).localEulerAngles = new Vector3(0f, 0f, unscaledTime * StrataSpin[i]);
			float num7 = (0.85f + 0.15f * num2) * (1f - 0.06f * num4 * (float)(i + 1) / 3f);
			((Transform)rectTransform).localScale = new Vector3(num7, num7, 1f);
			((Graphic)_strata[i]).color = new Color(current.r, current.g, current.b, StrataAlpha[i] * num2 * (1f + 0.8f * num4));
		}
		for (int j = 0; j < 4; j++)
		{
			RectTransform rectTransform2 = ((Graphic)_rings[j]).rectTransform;
			((Transform)rectTransform2).localEulerAngles = new Vector3(0f, 0f, (float)j * 37f + unscaledTime * RingSpin[j] + Mathf.Sin(unscaledTime * 0.4f + (float)j) * 2f);
			float num8 = ((num6 >= 0f) ? (0.05f * Mathf.Sin(num6 * (float)Math.PI)) : 0f);
			float num9 = (0.7f + 0.3f * num2) * (1f - 0.05f * num4 + num8);
			((Transform)rectTransform2).localScale = new Vector3(num9, num9, 1f);
			float num10 = (0.55f + 0.35f * num4) * num2;
			((Graphic)_rings[j]).color = new Color(Mathf.Lerp(current.r, 1f, 0.15f * num4), Mathf.Lerp(current.g, 1f, 0.15f * num4), Mathf.Lerp(current.b, 1f, 0.15f * num4), num10);
		}
		if (num6 >= 0f)
		{
			float num11 = 700f + num6 * 2400f;
			((Graphic)_shock).rectTransform.sizeDelta = new Vector2(num11, num11);
			((Graphic)_shock).color = new Color(current.r, current.g, current.b, Mathf.Pow(1f - num6, 1.5f) * 0.85f);
		}
		else if (((Graphic)_shock).color.a != 0f)
		{
			((Graphic)_shock).color = new Color(0f, 0f, 0f, 0f);
		}
		float num12 = 1f + 3f * num4;
		for (int k = 0; k < _env.Count; k++)
		{
			Bit bit = _env[k];
			bit.R -= bit.Speed * num12 * num;
			bit.A += 55f / Mathf.Max(60f, bit.R) * num12 * num;
			if (bit.R < 330f)
			{
				Respawn(bit, anywhere: false);
			}
			bit.Rt.anchoredPosition = new Vector2(Mathf.Cos(bit.A) * bit.R, Mathf.Sin(bit.A) * bit.R);
			float num13 = Mathf.Clamp01((1500f - bit.R) / 250f);
			float num14 = Mathf.Clamp01((bit.R - 330f) / 160f);
			float num15 = 0.6f + 0.4f * Mathf.Sin(unscaledTime * 3f + bit.Phase);
			((Graphic)bit.Img).color = new Color(current.r, current.g, current.b, num13 * num14 * num15 * num2 * 0.8f);
		}
		float num16 = Mathf.Sin(unscaledTime * 0.7f) * 16f;
		float num17 = Mathf.Sin(unscaledTime * 0.37f) * 7f;
		_emblemGroup.anchoredPosition = new Vector2(num17, num16);
		((Transform)_emblemGroup).localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(unscaledTime * 0.29f) * 1.8f);
		float num18 = (0.85f + 0.15f * num2) * (1f - 0.05f * num5) * ((num6 >= 0f) ? (1f + 0.03f * Mathf.Sin(num6 * (float)Math.PI)) : 1f);
		((Transform)_emblemGroup).localScale = new Vector3(num18, num18, 1f);
		((Graphic)_emblem).color = new Color(1f, 1f, 1f, num2);
		float num19 = ((num6 >= 0f) ? Mathf.Pow(1f - num6, 2f) : 0f);
		((Graphic)_halo).color = new Color(current.r, current.g, current.b, (0.55f + 0.3f * Mathf.Sin(unscaledTime * 1.1f) * 0.5f + 0.35f * num4 + 0.4f * num19) * num2);
		((Graphic)_corona).color = new Color(current.r, current.g, current.b, (0.28f + 0.2f * num4 + 0.3f * num19) * num2);
		for (int l = 0; l < _motes.Count; l++)
		{
			Bit bit2 = _motes[l];
			float num20 = 0.5f + 0.5f * Mathf.Sin(unscaledTime * bit2.Speed + bit2.Phase);
			float num21 = 1f + 0.06f * num20 - 0.1f * num4 + ((num6 >= 0f) ? (0.35f * Mathf.Sin(num6 * (float)Math.PI)) : 0f);
			bit2.Rt.anchoredPosition = bit2.Home * num21;
			float num22 = bit2.Size * (0.7f + 0.5f * num20 + 0.6f * num4);
			bit2.Rt.sizeDelta = new Vector2(num22, num22);
			((Graphic)bit2.Img).color = new Color(Mathf.Lerp(current.r, 1f, 0.35f), Mathf.Lerp(current.g, 1f, 0.35f), Mathf.Lerp(current.b, 1f, 0.35f), (0.35f + 0.65f * num20) * num2);
		}
		if (unscaledTime >= _nextGlitch)
		{
			_glitchEnd = unscaledTime + Rand(0.12f, 0.35f);
			_nextGlitch = unscaledTime + Rand(6f, 15f);
		}
		if (unscaledTime < _glitchEnd)
		{
			((Graphic)_glitchA).rectTransform.anchoredPosition = new Vector2(Rand(-22f, 22f), Rand(-6f, 6f));
			((Graphic)_glitchB).rectTransform.anchoredPosition = new Vector2(Rand(-22f, 22f), Rand(-6f, 6f));
			((Graphic)_glitchA).color = new Color(1f, 0.1f, 0.35f, 0.45f * num2);
			((Graphic)_glitchB).color = new Color(0.2f, 0.9f, 1f, 0.35f * num2);
			((Graphic)_emblem).rectTransform.anchoredPosition = new Vector2(Rand(-5f, 5f), 0f);
		}
		else if (((Graphic)_glitchA).color.a != 0f)
		{
			Image glitchA = _glitchA;
			Color color = (((Graphic)_glitchB).color = new Color(0f, 0f, 0f, 0f));
			((Graphic)glitchA).color = color;
			((Graphic)_emblem).rectTransform.anchoredPosition = Vector2.zero;
		}
	}

	private static void HideVrchatBackground(Transform bg)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		foreach (ParticleSystem componentsInChild in ((Component)bg).GetComponentsInChildren<ParticleSystem>(true))
		{
			if ((Object)(object)componentsInChild != (Object)null)
			{
				((Component)componentsInChild).gameObject.SetActive(false);
			}
		}
		foreach (MeshRenderer componentsInChild2 in ((Component)bg).GetComponentsInChildren<MeshRenderer>(true))
		{
			if ((Object)(object)componentsInChild2 == (Object)null)
			{
				continue;
			}
			if (((Object)componentsInChild2).name.IndexOf("SkyCube", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				try
				{
					((Renderer)componentsInChild2).material.SetColor("_Tint", Color.black);
				}
				catch
				{
				}
				try
				{
					((Renderer)componentsInChild2).material.SetColor("_Color", Color.black);
				}
				catch
				{
				}
			}
			else
			{
				((Renderer)componentsInChild2).enabled = false;
			}
		}
	}

	private static Image Img(string name, Transform parent, Sprite sprite, Vector2 size)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		RectTransform val2 = val.AddComponent<RectTransform>();
		((Transform)val2).SetParent(parent, false);
		val2.sizeDelta = size;
		Image val3 = val.AddComponent<Image>();
		val3.sprite = sprite;
		((Graphic)val3).raycastTarget = false;
		((Graphic)val3).color = new Color(0f, 0f, 0f, 0f);
		return val3;
	}

	private static Bit NewBit(Transform parent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Image val = Img("Mote", parent, _dot, Vector2.one * 10f);
		return new Bit
		{
			Rt = ((Graphic)val).rectTransform,
			Img = val
		};
	}

	private static void Respawn(Bit b, bool anywhere)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		b.A = Rand(0f, 6.2832f);
		b.R = (anywhere ? Rand(360f, 1500f) : Rand(1250f, 1500f));
		b.Speed = Rand(28f, 75f);
		b.Size = Rand(5f, 16f);
		b.Phase = Rand(0f, 6.3f);
		b.Rt.sizeDelta = new Vector2(b.Size, b.Size);
	}

	private static void SetLayer(Transform t, int layer)
	{
		((Component)t).gameObject.layer = layer;
		for (int i = 0; i < t.childCount; i++)
		{
			SetLayer(t.GetChild(i), layer);
		}
	}

	private static float Rand(float a, float b)
	{
		return a + (float)_rng.NextDouble() * (b - a);
	}

	private static float Smooth(float x)
	{
		return x * x * (3f - 2f * x);
	}

	private static bool Assets()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_emblemSprite != (Object)null)
		{
			return true;
		}
		_emblemSprite = Karma.Core.Assets.LoadSprite("AbyssEmblem.png");
		if ((Object)(object)_emblemSprite == (Object)null)
		{
			MelonLogger.Warning("[Karma] Abyss loading screen: AbyssEmblem.png missing");
			return false;
		}
		_dot = Make(64, (int x, int y) =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			float num = Dist(x, y, 64);
			float num2 = Mathf.Pow(Mathf.Clamp01(1f - num), 2.2f);
			return new Color(1f, 1f, 1f, num2);
		});
		_abyss = Make(256, (int x, int y) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			float num = Dist(x, y, 256);
			float num2 = Mathf.Pow(Mathf.Clamp01(1f - num), 1.6f);
			return new Color(num2, num2, num2, 1f);
		});
		float seed = Rand(0f, 100f);
		_rupture = Make(512, (int x, int y) =>
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			float num = Dist(x, y, 512);
			float num2 = Mathf.Atan2((float)y - 256f, (float)x - 256f);
			float num3 = Mathf.Clamp01(1f - Mathf.Abs(num - 0.68f) / 0.3f);
			float num4 = Mathf.PerlinNoise(seed + Mathf.Cos(num2) * 3f + num * 9f, seed + Mathf.Sin(num2) * 3f + num * 4f);
			float num5 = Mathf.Pow(Mathf.PerlinNoise(seed * 2f + num2 * 4f, num * 30f), 3f);
			return new Color(1f, 1f, 1f, Mathf.Clamp01(num3 * (num4 * num4 * 0.9f + num5 * 0.8f)));
		});
		_ring = Make(512, (int x, int y) =>
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			float num = Dist(x, y, 512);
			float num2 = Mathf.Atan2((float)y - 256f, (float)x - 256f);
			if (Mathf.PerlinNoise(seed + Mathf.Cos(num2) * 2.2f, seed + Mathf.Sin(num2) * 2.2f) > 0.66f)
			{
				return new Color(0f, 0f, 0f, 0f);
			}
			float num3 = ((num > 0.9f && num < 0.98f) ? 0.85f : 0f);
			float num4 = Mathf.Clamp01(1f - Mathf.Abs(num - 0.935f) / 0.008f);
			float num5 = Mathf.Clamp01(1f - Mathf.Abs(num - 0.9f) / 0.006f) + Mathf.Clamp01(1f - Mathf.Abs(num - 0.98f) / 0.006f);
			float num6 = 0f;
			float num7 = Mathf.PerlinNoise(seed * 3f + num2 * 9f, seed);
			if (num7 > 0.72f && num > 0.9f && num < 0.98f)
			{
				num6 = (num7 - 0.72f) / 0.28f;
			}
			float num8 = Mathf.Clamp01(num4 + num5 * 0.6f + num6);
			float num9 = Mathf.Max(num3, num8);
			return (!(num9 <= 0f)) ? new Color(num8, num8, num8, num9) : new Color(0f, 0f, 0f, 0f);
		});
		_shockSprite = Make(256, (int x, int y) =>
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			float num = Dist(x, y, 256);
			float num2 = Mathf.Clamp01(1f - Mathf.Abs(num - 0.9f) / 0.08f);
			return new Color(1f, 1f, 1f, num2 * num2);
		});
		BuildHaloAndContour();
		return true;
	}

	private static float Dist(int x, int y, int size)
	{
		float num = (float)size * 0.5f;
		float num2 = ((float)x + 0.5f - num) / num;
		float num3 = ((float)y + 0.5f - num) / num;
		return Mathf.Sqrt(num2 * num2 + num3 * num3);
	}

	private static Sprite Make(int size, Func<int, int, Color> f)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(size, size, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		Color32[] array = new Color32[size * size];
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				array[i * size + j] = Color32.op_Implicit(f(j, i));
			}
		}
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
		val.Apply(false, true);
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)size, (float)size), new Vector2(0.5f, 0.5f), 100f);
		((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
		return val2;
	}

	private static void BuildHaloAndContour()
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected Obj, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = _emblemSprite.texture;
		int width = ((Texture)texture).width;
		int height = ((Texture)texture).height;
		Color32[] array = Il2CppArrayBase<Color32>.op_Implicit((Il2CppArrayBase<Color32>)(object)texture.GetPixels32());
		float[] array2 = new float[65536];
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				int num = j * width / 256;
				int num2 = i * height / 256;
				int num3 = Math.Max(1, width / 256);
				int num4 = 0;
				int num5 = 0;
				for (int k = 0; k < num3; k += 2)
				{
					for (int l = 0; l < num3; l += 2)
					{
						num4 += array[Math.Min(height - 1, num2 + k) * width + Math.Min(width - 1, num + l)].a;
						num5++;
					}
				}
				array2[i * 256 + j] = (float)num4 / (255f * (float)Math.Max(1, num5));
			}
		}
		_contour = new List<Vector2>();
		for (int m = 1; m < 255; m++)
		{
			for (int n = 1; n < 255; n++)
			{
				if (!(array2[m * 256 + n] < 0.5f) && (array2[m * 256 + n - 1] < 0.5f || array2[m * 256 + n + 1] < 0.5f || array2[(m - 1) * 256 + n] < 0.5f || array2[(m + 1) * 256 + n] < 0.5f))
				{
					_contour.Add(new Vector2(((float)n + 0.5f) / 256f - 0.5f, ((float)m + 0.5f) / 256f - 0.5f) * 720f);
				}
			}
		}
		int num6 = 352;
		float[] array3 = new float[num6 * num6];
		for (int num7 = 0; num7 < 256; num7++)
		{
			for (int num8 = 0; num8 < 256; num8++)
			{
				array3[(num7 + 48) * num6 + num8 + 48] = array2[num7 * 256 + num8];
			}
		}
		float[] array4 = Blur(Blur(array3, num6, 12), num6, 12);
		Color32[] array5 = new Color32[num6 * num6];
		for (int num9 = 0; num9 < array5.Length; num9++)
		{
			float num10 = Mathf.Clamp01(array4[num9] * 2f);
			num10 = num10 * num10 * (3f - 2f * num10);
			float num11 = Mathf.Clamp01(num10 * (1f - array3[num9] * 0.55f));
			array5[num9] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num11 * 255f));
		}
		Texture2D val = new Texture2D(num6, num6, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array5));
		val.Apply(false, true);
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		_haloSprite = Sprite.Create(val, new Rect(0f, 0f, (float)num6, (float)num6), new Vector2(0.5f, 0.5f), 100f);
		Sprite haloSprite = _haloSprite;
		((Object)haloSprite).hideFlags = (HideFlags)(((Object)haloSprite).hideFlags | 0x20);
	}

	private static float[] Blur(float[] src, int W, int r)
	{
		float[] array = new float[W * W];
		float[] array2 = new float[W * W];
		float num = 2 * r + 1;
		for (int i = 0; i < W; i++)
		{
			float num2 = 0f;
			int num3 = i * W;
			for (int j = -r; j <= r; j++)
			{
				num2 += src[num3 + Math.Clamp(j, 0, W - 1)];
			}
			for (int k = 0; k < W; k++)
			{
				array[num3 + k] = num2 / num;
				num2 += src[num3 + Math.Min(W - 1, k + r + 1)] - src[num3 + Math.Max(0, k - r)];
			}
		}
		for (int l = 0; l < W; l++)
		{
			float num4 = 0f;
			for (int m = -r; m <= r; m++)
			{
				num4 += array[Math.Clamp(m, 0, W - 1) * W + l];
			}
			for (int n = 0; n < W; n++)
			{
				array2[n * W + l] = num4 / num;
				num4 += array[Math.Min(W - 1, n + r + 1) * W + l] - array[Math.Max(0, n - r) * W + l];
			}
		}
		return array2;
	}
}
