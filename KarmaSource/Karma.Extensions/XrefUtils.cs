using System;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Common.XrefScans;
using Il2CppSystem;
using Karma.Compat;
using Karma.Core;

namespace Karma.Extensions;

public static class XrefUtils
{
	public static bool CheckMethod(MethodInfo method, string match)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (XrefInstance item in XrefScanner.XrefScan((MethodBase)method))
			{
				if ((int)item.Type == 0 && item.K_ReadAsObject().ToString().Contains(match))
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
		}
		return false;
	}

	public static bool CheckUsedBy(MethodInfo method, string methodName, Type type = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (XrefInstance item in XrefScanner.UsedBy((MethodBase)method))
		{
			if ((int)item.Type != 1)
			{
				continue;
			}
			try
			{
				if ((type == null || item.K_TryResolve().DeclaringType.Equals(type)) && item.K_TryResolve().Name.Contains(methodName))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public static bool CheckUsing(MethodInfo method, string methodName, Type type = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (XrefInstance item in XrefScanner.XrefScan((MethodBase)method))
		{
			if ((int)item.Type != 1)
			{
				continue;
			}
			try
			{
				if ((type == null || item.K_TryResolve().DeclaringType.Equals(type)) && item.K_TryResolve().Name.Contains(methodName))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public static void DumpXRefs(this Type Type)
	{
		Logger.Log(Type.Name + " XRefs:");
		foreach (MethodInfo declaredMethod in AccessTools.GetDeclaredMethods(Type))
		{
			declaredMethod.DumpXRefs(1);
		}
	}

	public static void DumpXRefs(this MethodInfo method, int depth = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		foreach (XrefInstance item in XrefScanner.XrefScan((MethodBase)method))
		{
			if ((int)item.Type == 0)
			{
				Object val = item.K_ReadAsObject();
				Logger.Log(((val != null) ? val.ToString() : null) + " = " + method.Name);
			}
		}
	}
}
