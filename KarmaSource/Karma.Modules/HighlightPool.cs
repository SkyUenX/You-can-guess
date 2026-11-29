using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal sealed class HighlightPool
{
	private sealed class Entry
	{
		public Renderer[] Rs;

		public Renderer BoundsR;

		public Color C;

		public int Group = -1;

		public float Dist;

		public Rect Screen;

		public bool OnScreen;
	}

	public static readonly HighlightPool Capsules = new HighlightPool("capsule");

	public static readonly HighlightPool Meshes = new HighlightPool("mesh");

	private const int Groups = 4;

	private const float RegroupInterval = 0.1f;

	private readonly string _name;

	private readonly Dictionary<IntPtr, Entry> _entries = new Dictionary<IntPtr, Entry>();

	private readonly List<Entry> _order = new List<Entry>();

	private readonly List<IntPtr> _dead = new List<IntPtr>();

	private readonly HighlightsFX[] _fx = new HighlightsFX[4];

	private bool _ownFx;

	private bool _setupLogged;

	private float _nextRegroup;

	private float _nextSetup;

	private HighlightPool(string name)
	{
		_name = name;
	}

	public void Set(IntPtr key, Renderer[] rs, Renderer boundsR, Color c)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Entry value;
		if (rs == null || rs.Length == 0)
		{
			Remove(key);
		}
		else if (_entries.TryGetValue(key, out value))
		{
			int num = value.Group;
			Take(value);
			value.Rs = rs;
			value.BoundsR = boundsR ?? rs[0];
			value.C = c;
			if (num >= 0)
			{
				Add(value, num);
			}
		}
		else
		{
			_entries[key] = new Entry
			{
				Rs = rs,
				BoundsR = (boundsR ?? rs[0]),
				C = c
			};
			_nextRegroup = 0f;
		}
	}

	public void Recolor(IntPtr key, Color c)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (_entries.TryGetValue(key, out var value) && !(value.C == c))
		{
			value.C = c;
			if (value.Group >= 0)
			{
				Add(value, value.Group);
			}
		}
	}

	public bool Has(IntPtr key)
	{
		return _entries.ContainsKey(key);
	}

	public void Remove(IntPtr key)
	{
		if (_entries.TryGetValue(key, out var value))
		{
			Take(value);
			_entries.Remove(key);
		}
	}

	public void Keep(HashSet<IntPtr> keys)
	{
		_dead.Clear();
		foreach (KeyValuePair<IntPtr, Entry> entry in _entries)
		{
			if (!keys.Contains(entry.Key))
			{
				_dead.Add(entry.Key);
			}
		}
		foreach (IntPtr item in _dead)
		{
			Take(_entries[item]);
			_entries.Remove(item);
		}
	}

	public void Clear()
	{
		foreach (Entry value in _entries.Values)
		{
			Take(value);
		}
		_entries.Clear();
	}

	public static void TickAll()
	{
		Capsules.Tick();
		Meshes.Tick();
	}

	private void Tick()
	{
		if (_entries.Count != 0 && !(Time.unscaledTime < _nextRegroup))
		{
			_nextRegroup = Time.unscaledTime + 0.1f;
			EnsureFx();
			Camera main = Camera.main;
			if (!((Object)(object)main == (Object)null))
			{
				Regroup(main);
			}
		}
	}

	private void Regroup(Camera cam)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		_order.Clear();
		_dead.Clear();
		Vector3 position = ((Component)cam).transform.position;
		foreach (KeyValuePair<IntPtr, Entry> entry3 in _entries)
		{
			Entry value = entry3.Value;
			try
			{
				if ((Object)(object)value.BoundsR == (Object)null)
				{
					_dead.Add(entry3.Key);
					continue;
				}
				Bounds bounds = value.BoundsR.bounds;
				Vector3 val = bounds.center - position;
				value.Dist = val.sqrMagnitude;
				value.OnScreen = ScreenRect(cam, bounds, out value.Screen);
				_order.Add(value);
			}
			catch
			{
				_dead.Add(entry3.Key);
			}
		}
		foreach (IntPtr item in _dead)
		{
			Take(_entries[item]);
			_entries.Remove(item);
		}
		_order.Sort((Entry a, Entry b) => a.Dist.CompareTo(b.Dist));
		int num = ((!_ownFx) ? 1 : 4);
		for (int num2 = 0; num2 < _order.Count; num2++)
		{
			Entry entry = _order[num2];
			int num3 = 0;
			if (num > 1 && entry.OnScreen)
			{
				int num4 = 0;
				for (int num5 = 0; num5 < num2; num5++)
				{
					Entry entry2 = _order[num5];
					if (entry2.OnScreen && entry2.Group >= 0 && entry2.Screen.Overlaps(entry.Screen))
					{
						num4 |= 1 << entry2.Group;
					}
				}
				num3 = -1;
				for (int num6 = 0; num6 < num; num6++)
				{
					if ((num4 & (1 << num6)) == 0)
					{
						num3 = num6;
						break;
					}
				}
				if (num3 < 0)
				{
					num3 = ((entry.Group >= 0) ? entry.Group : (num2 % num));
				}
			}
			if (num3 != entry.Group)
			{
				Take(entry);
				Add(entry, num3);
			}
		}
	}

	private static bool ScreenRect(Camera cam, Bounds b, out Rect rect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		rect = default;
		Vector3 center = b.center;
		Vector3 extents = b.extents;
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		for (int i = 0; i < 8; i++)
		{
			Vector3 val = new Vector3(center.x + (((i & 1) != 0) ? extents.x : (0f - extents.x)), center.y + (((i & 2) != 0) ? extents.y : (0f - extents.y)), center.z + (((i & 4) != 0) ? extents.z : (0f - extents.z)));
			Vector3 val2 = cam.WorldToScreenPoint(val);
			if (val2.z <= 0f)
			{
				return false;
			}
			num = Mathf.Min(num, val2.x);
			num3 = Mathf.Max(num3, val2.x);
			num2 = Mathf.Min(num2, val2.y);
			num4 = Mathf.Max(num4, val2.y);
		}
		rect = Rect.MinMaxRect(num - 12f, num2 - 12f, num3 + 12f, num4 + 12f);
		return true;
	}

	private void Add(Entry e, int group)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		HighlightsFX val = FxFor(group);
		if ((Object)(object)val == (Object)null)
		{
			e.Group = -1;
			return;
		}
		Renderer[] rs = e.Rs;
		foreach (Renderer val2 in rs)
		{
			if (!((Object)(object)val2 == (Object)null))
			{
				try
				{
					val.Method_Public_Void_Renderer_Color_Boolean_0(val2, e.C, true);
				}
				catch
				{
				}
			}
		}
		e.Group = group;
	}

	private void Take(Entry e)
	{
		if (e.Group < 0)
		{
			return;
		}
		HighlightsFX val = FxFor(e.Group);
		if ((Object)(object)val != (Object)null)
		{
			Renderer[] rs = e.Rs;
			foreach (Renderer val2 in rs)
			{
				try
				{
					if ((Object)(object)val2 != (Object)null)
					{
						val.Method_Public_Void_Renderer_0(val2);
					}
				}
				catch
				{
				}
			}
		}
		e.Group = -1;
	}

	private HighlightsFX FxFor(int group)
	{
		if (_ownFx && group >= 0 && group < 4 && (Object)(object)_fx[group] != (Object)null)
		{
			return _fx[group];
		}
		try
		{
			return HighlightsFX.Method_Public_Static_get_HighlightsFX_PDM_0();
		}
		catch
		{
			return null;
		}
	}

	private void EnsureFx()
	{
		HighlightsFX val = null;
		try
		{
			if (_ownFx && (Object)(object)_fx[0] != (Object)null && ((Behaviour)_fx[0]).enabled)
			{
				return;
			}
			if (_ownFx)
			{
				_ownFx = false;
				foreach (Entry value2 in _entries.Values)
				{
					value2.Group = -1;
				}
			}
			if (Time.unscaledTime < _nextSetup)
			{
				return;
			}
			_nextSetup = Time.unscaledTime + 5f;
			val = HighlightsFX.Method_Public_Static_get_HighlightsFX_PDM_0();
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			foreach (Entry value3 in _entries.Values)
			{
				Take(value3);
			}
			GameObject gameObject = ((Component)val).gameObject;
			for (int i = 0; i < 4; i++)
			{
				HighlightsFX.Method_Protected_Static_set_Void_HighlightsFX_PDM_0((HighlightsFX)null);
				HighlightsFXStandalone val2 = gameObject.AddComponent<HighlightsFXStandalone>();
				if ((Object)(object)val2 == (Object)null)
				{
					throw new Exception("AddComponent returned null");
				}
				if (((HighlightsFX)val2).field_Protected_CommandBuffer_0 == null)
				{
					HighlightsFX.Method_Protected_Static_set_Void_HighlightsFX_PDM_0((HighlightsFX)(object)val2);
					((Behaviour)val2).enabled = false;
					((Behaviour)val2).enabled = true;
				}
				((Behaviour)val2).enabled = true;
				_fx[i] = (HighlightsFX)(object)val2;
			}
			HighlightsFX.Method_Protected_Static_set_Void_HighlightsFX_PDM_0(val);
			_ownFx = (Object)(object)_fx[0] != (Object)null && ((Behaviour)_fx[0]).enabled;
			if (!_setupLogged)
			{
				_setupLogged = true;
				string value = string.Join(",", Array.ConvertAll(_fx, (HighlightsFX f) => (!((Object)(object)f != (Object)null) || f.field_Protected_CommandBuffer_0 == null) ? "none" : "ok"));
				MelonLogger.Msg($"[Karma] {_name} ESP: {4} highlighters on {((Object)gameObject).name} ({(_ownFx ? "on" : "off, using VRChat's")}; buffers {value})");
			}
		}
		catch (Exception ex)
		{
			_ownFx = false;
			try
			{
				if ((Object)(object)val != (Object)null)
				{
					HighlightsFX.Method_Protected_Static_set_Void_HighlightsFX_PDM_0(val);
				}
			}
			catch
			{
			}
			if (!_setupLogged)
			{
				_setupLogged = true;
				MelonLogger.Warning("[Karma] " + _name + " ESP: own highlighters failed, using VRChat's: " + ex.Message);
			}
		}
	}

	public static object Diag()
	{
		HighlightsFX fx = null;
		try
		{
			fx = HighlightsFX.Method_Public_Static_get_HighlightsFX_PDM_0();
		}
		catch
		{
		}
		return new
		{
			vrchat = DescribeFx("vrchat", fx),
			capsules = Capsules.DiagPool(),
			meshes = Meshes.DiagPool()
		};
	}

	private object DiagPool()
	{
		List<object> list = new List<object>();
		for (int i = 0; i < 4; i++)
		{
			list.Add(DescribeFx(_name + " " + i, _fx[i]));
		}
		int[] array = new int[5];
		foreach (Entry value in _entries.Values)
		{
			array[(value.Group < 0) ? 4 : value.Group]++;
		}
		return new
		{
			own_fx = _ownFx,
			entries = _entries.Count,
			per_group = array,
			highlighters = list
		};
	}

	private static object DescribeFx(string label, HighlightsFX fx)
	{
		if ((Object)(object)fx == (Object)null)
		{
			return new
			{
				label = label,
				alive = false
			};
		}
		return new
		{
			label = label,
			alive = true,
			enabled = S(() => ((Behaviour)fx).isActiveAndEnabled),
			renderers = S(() => fx.field_Protected_Dictionary_2_Renderer_ValueTypeNProtectedSealedReInCoUnique_0?.Count),
			buffer = S(() => (fx.field_Protected_CommandBuffer_0 != null) ? (fx.field_Protected_CommandBuffer_0.sizeInBytes + "B") : null),
			materials = S(() => ((PostEffectsBase)fx).field_Private_List_1_Material_0?.Count)
		};
		static object S(Func<object> f)
		{
			try
			{
				return f();
			}
			catch (Exception ex)
			{
				return "! " + ex.Message;
			}
		}
	}
}
