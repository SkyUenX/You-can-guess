using System;
using System.Reflection;
using HarmonyLib;
using Karma.Core;
using MelonLoader;

namespace Karma.Patches;

internal static class EcoSpoofPatch
{
	private static readonly string[] Targets = new string[2] { "Method_Private_Boolean_VRCPlayerApi_IProduct_PDM_0", "Method_Private_Boolean_IProduct_PDM_0" };

	public static void Patch(Harmony harmony)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		Type type = AccessTools.TypeByName("VRC.Economy.Internal.Store") ?? AccessTools.TypeByName("Il2CppVRC.Economy.Internal.Store");
		if (type == null)
		{
			MelonLogger.Warning("[Karma] eco spoof: Store type not found, skipping");
			return;
		}
		HarmonyMethod val = new HarmonyMethod(typeof(EcoSpoofPatch).GetMethod("OwnershipPrefix", BindingFlags.Static | BindingFlags.NonPublic));
		int num = 0;
		string[] targets = Targets;
		foreach (string text in targets)
		{
			MethodInfo method = type.GetMethod(text, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				MelonLogger.Warning("[Karma] eco spoof: " + text + " not found");
				continue;
			}
			harmony.Patch((MethodBase)method, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			num++;
		}
		MelonLogger.Msg($"[Karma] eco spoof: {num}/{Targets.Length} ownership checks hooked");
	}

	private static bool OwnershipPrefix(ref bool __result)
	{
		if (!Config.EcoSpoof)
		{
			return true;
		}
		__result = true;
		return false;
	}
}
