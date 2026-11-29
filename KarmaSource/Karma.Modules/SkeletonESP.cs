using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDKBase;
using Karma.ColorApi;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace Karma.Modules;

internal static class SkeletonESP
{
	public sealed class Effect
	{
		public string Name;

		public float Width;

		public float Alpha;

		public bool Theme;

		public Color Color;

		public bool Rainbow;

		public float Pulse;

		public bool Additive;

		public bool Fire;
	}

	private sealed class Skel
	{
		public VRCPlayerApi Api;

		public GameObject Root;

		public LineRenderer[] Lines;

		public Color RankColor = Color.gray;

		public Skel()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		}
	}

	public static readonly Effect[] Effects = new Effect[8]
	{
		new Effect
		{
			Name = "Solid",
			Width = 0.012f,
			Alpha = 1f,
			Theme = true
		},
		new Effect
		{
			Name = "Ghost",
			Width = 0.022f,
			Alpha = 0.4f,
			Color = new Color(0.65f, 0.85f, 1f),
			Pulse = 0.4f,
			Additive = true
		},
		new Effect
		{
			Name = "Fog",
			Width = 0.06f,
			Alpha = 0.18f,
			Theme = true,
			Pulse = 0.25f,
			Additive = true
		},
		new Effect
		{
			Name = "Neon",
			Width = 0.015f,
			Alpha = 1f,
			Theme = true,
			Additive = true
		},
		new Effect
		{
			Name = "Rainbow",
			Width = 0.016f,
			Alpha = 1f,
			Rainbow = true,
			Additive = true
		},
		new Effect
		{
			Name = "Blood",
			Width = 0.018f,
			Alpha = 0.85f,
			Color = new Color(0.8f, 0.04f, 0.04f),
			Additive = true
		},
		new Effect
		{
			Name = "Spirit",
			Width = 0.035f,
			Alpha = 0.3f,
			Color = new Color(0.4f, 1f, 0.7f),
			Pulse = 0.5f,
			Additive = true
		},
		new Effect
		{
			Name = "Fire",
			Width = 0.045f,
			Alpha = 1f,
			Additive = true,
			Fire = true
		}
	};

	public static int EffectIndex;

	public static bool Enabled;

	public static bool RankColors;

	private static readonly HumanBodyBones[] Pairs;

	private static readonly List<Skel> _skels;

	private static Material _matAlpha;

	private static Material _matAdd;

	private static float _nextScan;

	private static int _builtFor;

	private static int _frame;

	private static int _lastCount;

	private static bool _loggedShader;

	public static Effect Current => Effects[EffectIndex % Effects.Length];

	public static string EffectName => Current.Name;

	private static int Segments => Pairs.Length / 2;

	public static void OnToggle(bool on)
	{
		Enabled = on;
		if (!on)
		{
			ClearAll();
		}
		else
		{
			_nextScan = 0f;
		}
		MelonLogger.Msg("[Karma] Skeleton ESP: " + (on ? ("ON (" + EffectName + ")") : "OFF"));
	}

	public static string NextEffect(int dir = 1)
	{
		EffectIndex = (EffectIndex + dir + Effects.Length) % Effects.Length;
		_builtFor = -1;
		MelonLogger.Msg("[Karma] Skeleton effect: " + EffectName);
		return EffectName;
	}

	public static void Update()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime >= _nextScan)
		{
			_nextScan = unscaledTime + 2f;
			Scan();
		}
		Effect current = Current;
		Color col = ColorFor(current, unscaledTime);
		_frame++;
		bool flag = _builtFor != EffectIndex;
		if (flag)
		{
			_builtFor = EffectIndex;
		}
		bool flag2 = flag || current.Fire;
		for (int num = _skels.Count - 1; num >= 0; num--)
		{
			Skel skel = _skels[num];
			bool flag3 = false;
			try
			{
				flag3 = skel.Api == null || !skel.Api.IsValid();
			}
			catch
			{
				flag3 = true;
			}
			if (flag3)
			{
				Destroy(skel);
				_skels.RemoveAt(num);
			}
			else if (flag2 || ((_frame + num) & 1) == 0)
			{
				UpdateSkel(skel, current, col, flag);
			}
		}
	}

	private static void UpdateSkel(Skel s, Effect fx, Color col, bool rebuild)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Segments; i++)
		{
			LineRenderer val = s.Lines[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			Vector3 val2;
			Vector3 val3;
			try
			{
				val2 = s.Api.GetBonePosition(Pairs[i * 2]);
				val3 = s.Api.GetBonePosition(Pairs[i * 2 + 1]);
			}
			catch
			{
				val2 = (val3 = Vector3.zero);
			}
			bool flag = val2 != Vector3.zero && val3 != Vector3.zero;
			if (((Component)val).gameObject.activeSelf != flag)
			{
				((Component)val).gameObject.SetActive(flag);
			}
			if (!flag)
			{
				continue;
			}
			if (rebuild)
			{
				val.positionCount = (fx.Fire ? 3 : 2);
				float startWidth = (val.endWidth = fx.Width);
				val.startWidth = startWidth;
				((Renderer)val).material = (fx.Additive ? MatAdd() : MatAlpha());
			}
			if (fx.Fire)
			{
				Vector3 val4 = val3 - val2;
				Vector3 val5 = Vector3.Cross((val4.sqrMagnitude > 0.0001f) ? val4.normalized : Vector3.forward, Vector3.up);
				val5 = ((val5.sqrMagnitude < 0.0001f) ? Vector3.right : val5.normalized);
				float num = Mathf.PerlinNoise(Time.unscaledTime * 6f, (float)i * 3.1f) - 0.5f;
				Vector3 val6 = (val2 + val3) * 0.5f + val5 * (num * 0.09f) + Vector3.up * (Mathf.Abs(num) * 0.05f);
				val.SetPosition(0, val2);
				val.SetPosition(1, val6);
				val.SetPosition(2, val3);
				float num2 = 0.5f + 0.5f * Mathf.PerlinNoise(Time.unscaledTime * 10f, (float)i * 2.37f);
				float num3 = 0.6f + 0.4f * Mathf.PerlinNoise(Time.unscaledTime * 14f + 5f, (float)i * 1.11f);
				Color val7 = new Color(1f, 0.55f + 0.4f * num2, 0.12f * num3, 1f);
				Color val8 = new Color(0.9f * num3, 0.16f * num2, 0.02f, 0.85f);
				if (val2.y >= val3.y)
				{
					val.startColor = val7;
					val.endColor = val8;
				}
				else
				{
					val.startColor = val8;
					val.endColor = val7;
				}
			}
			else
			{
				val.SetPosition(0, val2);
				val.SetPosition(1, val3);
				Color val9 = col;
				if (RankColors && !fx.Rainbow)
				{
					val9 = s.RankColor;
					val9.a = col.a;
				}
				Color startColor = (val.endColor = val9);
				val.startColor = startColor;
			}
		}
	}

	private static Color ColorFor(Effect fx, float t)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Color result;
		if (fx.Rainbow)
		{
			result = Color.HSVToRGB(t * 0.15f % 1f, 0.85f, 1f);
		}
		else if (fx.Theme)
		{
			try
			{
				result = GlowTheme.Current;
			}
			catch
			{
				result = Color.cyan;
			}
		}
		else
		{
			result = fx.Color;
		}
		float num = fx.Alpha;
		if (fx.Pulse > 0f)
		{
			num *= 1f - fx.Pulse * (0.5f + 0.5f * Mathf.Sin(t * 2.5f));
		}
		result.a = Mathf.Clamp01(num);
		return result;
	}

	private static void Scan()
	{
		List<VRCPlayerApi> allPlayers = VRCPlayerApi.AllPlayers;
		if (allPlayers == null)
		{
			return;
		}
		for (int i = 0; i < allPlayers.Count; i++)
		{
			VRCPlayerApi val = allPlayers[i];
			try
			{
				if (val == null || val.isLocal || !val.IsValid())
				{
					continue;
				}
				goto IL_0033;
			}
			catch
			{
			}
			continue;
			IL_0033:
			bool flag = false;
			foreach (Skel skel in _skels)
			{
				if (skel.Api != null && skel.Api.playerId == val.playerId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_skels.Add(Build(val));
			}
		}
		if (_skels.Count != _lastCount)
		{
			_lastCount = _skels.Count;
			MelonLogger.Msg($"[Karma] Skeleton ESP: {_skels.Count} skeleton(s) (players={allPlayers.Count})");
		}
	}

	private static Skel Build(VRCPlayerApi api)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("[Karma] Skeleton");
		Object.DontDestroyOnLoad((Object)(object)val);
		LineRenderer[] array = new LineRenderer[Segments];
		Effect current = Current;
		for (int i = 0; i < Segments; i++)
		{
			GameObject val2 = new GameObject("bone" + i);
			val2.transform.SetParent(val.transform, false);
			LineRenderer val3 = val2.AddComponent<LineRenderer>();
			val3.positionCount = (current.Fire ? 3 : 2);
			val3.useWorldSpace = true;
			val3.numCapVertices = 2;
			val3.alignment = (LineAlignment)0;
			float startWidth = (val3.endWidth = current.Width);
			val3.startWidth = startWidth;
			((Renderer)val3).material = (current.Additive ? MatAdd() : MatAlpha());
			((Renderer)val3).receiveShadows = false;
			try
			{
				((Renderer)val3).shadowCastingMode = (ShadowCastingMode)0;
			}
			catch
			{
			}
			array[i] = val3;
		}
		Color rankColor = Color.gray;
		try
		{
			VRCPlayer vRCPlayerByActorId = api.playerId.GetVRCPlayerByActorId();
			if ((Object)(object)vRCPlayerByActorId != (Object)null)
			{
				rankColor = vRCPlayerByActorId.GetRankColor();
			}
		}
		catch
		{
		}
		return new Skel
		{
			Api = api,
			Root = val,
			Lines = array,
			RankColor = rankColor
		};
	}

	private static Material MakeMat(bool additive)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Sprites/Default");
		Material val2 = new Material(val)
		{
			hideFlags = (HideFlags)32
		};
		SetF(val2, "_ZTest", 8f);
		SetF(val2, "_ZWrite", 0f);
		SetF(val2, "_Cull", 0f);
		SetF(val2, "_SrcBlend", additive ? 1f : 5f);
		SetF(val2, "_DstBlend", additive ? 1f : 10f);
		val2.renderQueue = 5000;
		if (!_loggedShader)
		{
			_loggedShader = true;
			MelonLogger.Msg("[Karma] Skeleton ESP shader: " + (((Object)(object)val != (Object)null) ? ((Object)val).name : "NULL"));
		}
		return val2;
	}

	private static void SetF(Material m, string prop, float v)
	{
		try
		{
			m.SetFloat(prop, v);
		}
		catch
		{
		}
	}

	private static Material MatAlpha()
	{
		return _matAlpha ?? (_matAlpha = MakeMat(additive: false));
	}

	private static Material MatAdd()
	{
		return _matAdd ?? (_matAdd = MakeMat(additive: true));
	}

	private static void Destroy(Skel s)
	{
		try
		{
			if ((Object)(object)s.Root != (Object)null)
			{
				Object.Destroy((Object)(object)s.Root);
			}
		}
		catch
		{
		}
	}

	private static void ClearAll()
	{
		foreach (Skel skel in _skels)
		{
			Destroy(skel);
		}
		_skels.Clear();
	}

	static SkeletonESP()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		HumanBodyBones[] array = new HumanBodyBones[30];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.BEBF89055B8952DAC419F532BC0122897925CC27B7B3572E150BAE3AE670BE46));
		Pairs = array;
		_skels = new List<Skel>();
		_builtFor = -1;
		_lastCount = -1;
	}
}
