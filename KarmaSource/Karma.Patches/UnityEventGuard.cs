using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Karma.Core;
using MelonLoader;
using UnityEngine.Events;

namespace Karma.Patches;

internal static class UnityEventGuard
{
	private static int _callsOffset = -1;

	private static int _persistentOffset = -1;

	private static readonly List<string> _hits = new List<string>();

	private static int _total;

	private static IntPtr _eventClass;

	private static IntPtr _callListClass;

	private static IntPtr _listOffset;

	private static readonly HashSet<IntPtr> _goodEventClasses = new HashSet<IntPtr>();

	public static object Report()
	{
		lock (_hits)
		{
			return new
			{
				total = _total,
				recent = _hits.ToArray()
			};
		}
	}

	public static void Patch(Harmony harmony)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		IntPtr nativeClassPtr = Il2CppClassPointerStore<UnityEventBase>.NativeClassPtr;
		_callsOffset = (int)IL2CPP.il2cpp_field_get_offset(IL2CPP.GetIl2CppField(nativeClassPtr, "m_Calls"));
		_persistentOffset = (int)IL2CPP.il2cpp_field_get_offset(IL2CPP.GetIl2CppField(nativeClassPtr, "m_PersistentCalls"));
		Type typeFromHandle = typeof(UnityEventBase);
		harmony.Patch((MethodBase)AccessTools.Method(typeFromHandle, "DirtyPersistentCalls", (Type[])null, (Type[])null), new HarmonyMethod(typeof(UnityEventGuard), "DirtyPrefix", (Type[])null)
		{
			priority = 800
		}, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		harmony.Patch((MethodBase)AccessTools.Method(typeFromHandle, "PrepareInvoke", (Type[])null, (Type[])null), new HarmonyMethod(typeof(UnityEventGuard), "PreparePrefix", (Type[])null)
		{
			priority = 800
		}, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		MelonLogger.Msg($"[Karma] UnityEvent guard on (m_Calls @{_callsOffset}, m_PersistentCalls @{_persistentOffset})");
	}

	private static bool DirtyPrefix(UnityEventBase __instance)
	{
		return Check(__instance, "DirtyPersistentCalls");
	}

	private static bool PreparePrefix(UnityEventBase __instance)
	{
		return Check(__instance, "PrepareInvoke");
	}

	private unsafe static bool IsA(IntPtr p, IntPtr baseClass, HashSet<IntPtr> cache)
	{
		IntPtr intPtr = *(IntPtr*)(void*)p;
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		if (intPtr == baseClass)
		{
			return true;
		}
		lock (cache)
		{
			if (cache.Contains(intPtr))
			{
				return true;
			}
		}
		if (!IL2CPP.il2cpp_class_is_subclass_of(intPtr, baseClass, false))
		{
			return false;
		}
		lock (cache)
		{
			cache.Add(intPtr);
		}
		return true;
	}

	private unsafe static bool Check(UnityEventBase ev, string where)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		IntPtr intPtr = ((ev != null) ? ((Il2CppObjectBase)ev).Pointer : IntPtr.Zero);
		if (intPtr == IntPtr.Zero)
		{
			Record(where, "null event (call skipped)");
			return false;
		}
		if (_eventClass == IntPtr.Zero)
		{
			_eventClass = Il2CppClassPointerStore<UnityEventBase>.NativeClassPtr;
			_callListClass = Il2CppClassPointerStore<InvokableCallList>.NativeClassPtr;
			_listOffset = (IntPtr)(int)IL2CPP.il2cpp_field_get_offset(IL2CPP.GetIl2CppField(_callListClass, "m_PersistentCalls"));
		}
		if (!IsA(intPtr, _eventClass, _goodEventClasses))
		{
			Record(where, $"not a UnityEvent any more (freed object 0x{intPtr.ToInt64():X}) - call skipped");
			return false;
		}
		IntPtr intPtr2 = *(IntPtr*)((byte*)(void*)intPtr + _callsOffset);
		if (intPtr2 != IntPtr.Zero && (*(IntPtr*)(void*)intPtr2 != _callListClass || *(IntPtr*)((byte*)(void*)intPtr2 + (int)_listOffset) == IntPtr.Zero))
		{
			string text;
			try
			{
				text = ((Object)ev).GetIl2CppType().FullName;
			}
			catch
			{
				text = "?";
			}
			Record(where, text + ": call list is garbage (freed) - replaced");
			try
			{
				ev.m_Calls = new InvokableCallList();
			}
			catch
			{
				return false;
			}
		}
		bool flag = *(IntPtr*)((byte*)(void*)intPtr + _callsOffset) == IntPtr.Zero;
		bool flag2 = *(IntPtr*)((byte*)(void*)intPtr + _persistentOffset) == IntPtr.Zero;
		if (!flag && !flag2)
		{
			return true;
		}
		try
		{
			if (flag)
			{
				ev.m_Calls = new InvokableCallList();
			}
			if (flag2)
			{
				ev.m_PersistentCalls = new PersistentCallGroup();
			}
		}
		catch (Exception ex)
		{
			Record(where, "repair failed: " + ex.Message);
			return false;
		}
		string text2;
		try
		{
			text2 = ((Object)ev).GetIl2CppType().FullName;
		}
		catch
		{
			text2 = "?";
		}
		Record(where, text2 + ": repaired" + (flag ? " m_Calls" : "") + (flag2 ? " m_PersistentCalls" : ""));
		return true;
	}

	private static void Record(string where, string what)
	{
		string value;
		try
		{
			value = BlackBox.Current;
		}
		catch
		{
			value = "?";
		}
		string text = $"{DateTime.Now:HH:mm:ss.fff} {where}: {what} | karma: {value}";
		int num;
		lock (_hits)
		{
			num = ++_total;
			if (_hits.Count >= 50)
			{
				_hits.RemoveAt(0);
			}
			_hits.Add(text);
		}
		if (num <= 30 || num % 100 == 0)
		{
			MelonLogger.Warning("[Karma] UnityEvent guard #" + num + ": " + text);
		}
	}
}
