using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace Karma.Patches;

[HarmonyPatch]
public static class VRCPlusSpoofPatch
{
	private static PropertyInfo _cachedProp;

	private static FieldInfo _cachedField;

	private static bool _vrcPlusCacheAttempted;

	private static Type ResolveStatusType()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			string name = assembly.GetName().Name;
			if (!(name != "Assembly-CSharp") || !(name != "Il2CppVRC.Core"))
			{
				Type type = assembly.GetType("Il2Cpp.VRCPlusStatus") ?? assembly.GetType("VRC.Core.VRCPlusStatus") ?? assembly.GetType("Il2CppVRC.Core.VRCPlusStatus");
				if (type != null)
				{
					return type;
				}
			}
		}
		return null;
	}

	private static MethodBase ResolveTarget()
	{
		Type type = ResolveStatusType();
		if (type == null)
		{
			return null;
		}
		return type.GetProperties().FirstOrDefault((PropertyInfo p) => (p.Name.Contains("ReactiveProperty") || p.Name.Contains("Object1Public")) && p.Name.Contains("Boolean"))?.GetGetMethod();
	}

	public static bool Prepare()
	{
		return ResolveTarget() != null;
	}

	public static MethodBase TargetMethod()
	{
		return ResolveTarget();
	}

	[HarmonyPostfix]
	public static void Postfix(ref object __result)
	{
		if (__result == null)
		{
			return;
		}
		try
		{
			if (!_vrcPlusCacheAttempted)
			{
				Type type = __result.GetType();
				_cachedProp = type.GetProperty("prop_T_0");
				_cachedField = type.GetField("field_Protected_T_0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				_vrcPlusCacheAttempted = true;
			}
			if (_cachedProp != null)
			{
				_cachedProp.SetValue(__result, true);
			}
			if (_cachedField != null)
			{
				_cachedField.SetValue(__result, true);
			}
		}
		catch
		{
		}
	}
}
