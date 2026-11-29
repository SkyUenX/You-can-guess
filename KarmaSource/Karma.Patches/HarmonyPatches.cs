using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using HarmonyLib;
using Il2Cpp;
using Il2CppAmplitudeSDKWrapper;
using Il2CppPhoton.Client;
using Il2CppRootMotion.FinalIK;
using Il2CppVRC.Core;
using Il2CppVRC.Udon;
using Karma.Compat;
using Karma.Core;
using Karma.Exploits;
using Karma.Menus;
using Karma.Modules;
using MelonLoader;
using UnityEngine;

namespace Karma.Patches;

internal class HarmonyPatches
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void VoidDelegate(IntPtr thisPtr, IntPtr nativeMethodInfo);

	public static bool Success = false;

	public static Harmony Instance = new Harmony("[Karma Instance]");

	private static List<object> ourPinnedDelegates = new List<object>();

	private static readonly Dictionary<MethodBase, string> _traceNames = new Dictionary<MethodBase, string>();

	private static readonly HashSet<string> _untraced = new HashSet<string> { "SendCustomEvent", "RunEvent", "RunProgram", "PrepareInvoke", "DirtyPersistentCalls" };

	private static MethodInfo _runProgram;

	private static bool _runProgramHooked;

	private static bool _pixelGunHooked;

	private static MethodInfo _runProgramAddr;

	private static bool _deflectHooked;

	private const int LastBuildWithPlayerHooks = 1903;

	private static bool _patreonHooked;

	private static bool _clueHooked;

	private static bool _smoothHooked;

	public static void TraceHooks()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		ValidateHooks();
		HarmonyMethod val = new HarmonyMethod(typeof(HarmonyPatches), "TracePre", (Type[])null)
		{
			priority = 800
		};
		HarmonyMethod val2 = new HarmonyMethod(typeof(HarmonyPatches), "TracePost", (Type[])null)
		{
			priority = 0
		};
		int num = 0;
		foreach (MethodBase item in Instance.GetPatchedMethods().ToList())
		{
			if (!_untraced.Contains(item.Name))
			{
				try
				{
					_traceNames[item] = "hook " + ((item.DeclaringType != null) ? (item.DeclaringType.Name + ".") : "") + item.Name;
					Instance.Patch(item, val, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num++;
				}
				catch
				{
				}
			}
		}
		MelonLogger.Msg($"[Karma] black box: tracing {num} hooks");
	}

	private static void ValidateHooks()
	{
		int num = 0;
		foreach (MethodBase item in Instance.GetPatchedMethods().ToList())
		{
			Patches patchInfo = Harmony.GetPatchInfo(item);
			if (patchInfo == null)
			{
				continue;
			}
			foreach (Patch item2 in patchInfo.Prefixes.Concat(patchInfo.Postfixes))
			{
				if (item2.owner != Instance.Id)
				{
					continue;
				}
				string text = Mismatch(item2.PatchMethod, item);
				if (text != null)
				{
					try
					{
						Instance.Unpatch(item, item2.PatchMethod);
						num++;
						MelonLogger.Warning($"[Karma] hook removed: {item2.PatchMethod.DeclaringType?.Name}.{item2.PatchMethod.Name} on {item.DeclaringType?.Name}.{item.Name} ({text})");
					}
					catch (Exception ex)
					{
						MelonLogger.Warning("[Karma] couldn't remove mismatched hook on " + item.Name + ": " + ex.Message);
					}
				}
			}
		}
		MelonLogger.Msg($"[Karma] hooks checked, {num} mismatched removed");
	}

	private static string Mismatch(MethodInfo patch, MethodBase target)
	{
		ParameterInfo[] parameters = target.GetParameters();
		ParameterInfo[] parameters2 = patch.GetParameters();
		foreach (ParameterInfo parameterInfo in parameters2)
		{
			Type type = (parameterInfo.ParameterType.IsByRef ? parameterInfo.ParameterType.GetElementType() : parameterInfo.ParameterType);
			string n = parameterInfo.Name ?? "";
			if (n == "__instance")
			{
				if (target.IsStatic)
				{
					return "__instance on a static method";
				}
				if (!Fits(type, target.DeclaringType))
				{
					return "__instance is " + target.DeclaringType?.Name + ", hook wants " + type.Name;
				}
			}
			else if (n.StartsWith("__") && n.Length > 2 && char.IsDigit(n[2]))
			{
				if (!int.TryParse(n.Substring(2), out var result) || result >= parameters.Length)
				{
					return $"{n}: the method has {parameters.Length} argument(s)";
				}
				Type type2 = (parameters[result].ParameterType.IsByRef ? parameters[result].ParameterType.GetElementType() : parameters[result].ParameterType);
				if (!Fits(type, type2))
				{
					return $"{n} is {type2.Name}, hook wants {type.Name}";
				}
			}
			else if (!n.StartsWith("__"))
			{
				ParameterInfo parameterInfo2 = parameters.FirstOrDefault((ParameterInfo a) => a.Name == n);
				if (parameterInfo2 == null)
				{
					return "no argument named '" + n + "'";
				}
				Type type3 = (parameterInfo2.ParameterType.IsByRef ? parameterInfo2.ParameterType.GetElementType() : parameterInfo2.ParameterType);
				if (!Fits(type, type3))
				{
					return $"'{n}' is {type3.Name}, hook wants {type.Name}";
				}
			}
		}
		return null;
	}

	private static bool Fits(Type want, Type have)
	{
		if (want == null || have == null)
		{
			return false;
		}
		if (want == typeof(object) || want == typeof(IntPtr))
		{
			return true;
		}
		return want.IsAssignableFrom(have);
	}

	private static void TracePre(MethodBase __originalMethod)
	{
		BlackBox.Enter((__originalMethod != null && _traceNames.TryGetValue(__originalMethod, out var value)) ? value : "hook ?");
	}

	private static void TracePost()
	{
		BlackBox.Exit();
	}

	public static void Apply()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		try
		{
			UnityEventGuard.Patch(Instance);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] UnityEvent guard failed: " + ex.Message);
		}
		try
		{
			PatchAnalytics();
		}
		catch (Exception)
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "deviceName").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "DeviceName", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "deviceModel").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "DeviceModel", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "deviceUniqueIdentifier").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "DeviceHWID", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "deviceType").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "DeviceType", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "graphicsDeviceName").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "GraphicName", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "graphicsDeviceType").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "GraphicType", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "graphicsDeviceVendor").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "GraphicVendor", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(SystemInfo), "graphicsDeviceVersion").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SystemInfoSpoofPatches), "GraphicVersion", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			PatchPhoton();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchDeviceInfo();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchFinalIK();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchAmplitude();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchUdonSync();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchNetworkManager();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchVRCPlayer();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchVRCSDK2();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchAssetManagement();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchVRCApi();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchVRCUiManager();
		}
		catch (Exception)
		{
		}
		try
		{
			PatchPortalInternal();
		}
		catch (Exception)
		{
		}
		try
		{
			KarmaActionMenu.Patch(Instance);
		}
		catch (Exception)
		{
		}
		try
		{
			EcoSpoofPatch.Patch(Instance);
		}
		catch (Exception ex16)
		{
			MelonLogger.Warning("[Karma] eco spoof hook failed: " + ex16.Message);
		}
		try
		{
			LocoAnim.Install(Instance);
		}
		catch (Exception)
		{
		}
		Success = true;
	}

	private static void PatchAnalytics()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		foreach (MethodInfo item in from it in typeof(Analytics).GetMethods()
			where it.Name.StartsWith("Method_Private_Static_Void_")
			select it)
		{
			try
			{
				Instance.Patch((MethodBase)item, new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
		}
		foreach (MethodInfo item2 in from it in typeof(Analytics).GetMethods()
			where it.Name.StartsWith("Method_Public_Static_Void_")
			select it)
		{
			try
			{
				Instance.Patch((MethodBase)item2, new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
		}
	}

	private static void PatchPhoton()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)AccessTools.Property(typeof(PhotonPeer), "RoundTripTime").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(RoundTripTimePatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("Method_Public_Virtual_New_Boolean_Byte_Object_RaiseEventOptions_SendOptions_0"), new HarmonyMethod(typeof(OpRaiseEventPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("OnEvent"), new HarmonyMethod(typeof(OnEventPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(VRCNetworkingClient).GetMethod("OnEvent", new Type[1] { typeof(EventData) }), new HarmonyMethod(typeof(RateLimitPatch), "Event", (Type[])null)
			{
				priority = 800
			}, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			MelonLogger.Msg("[Karma] event 34 rate-limit hook on");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] event 34 rate-limit hook failed: " + ex.Message);
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("Method_Public_Boolean_EnterRoomParams_0"), new HarmonyMethod(typeof(EnterRoomPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("Method_FamOrAssem_Boolean_Hashtable_Hashtable_WebFlags_0"), new HarmonyMethod(typeof(OpSetPropertiesPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("Method_Public_Boolean_Hashtable_Hashtable_WebFlags_PDM_0"), new HarmonyMethod(typeof(OpSetPropertiesPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("Method_FamOrAssem_Boolean_Byte_Object_PDM_0"), new HarmonyMethod(typeof(OpRaiseEventBytePatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(PhotonPeer).GetMethod("SendOperation"), new HarmonyMethod(typeof(SendOperationPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(LoadBalancingClient).GetMethod("Method_Public_Virtual_New_Boolean_ArrayOf_Byte_ArrayOf_Byte_0"), new HarmonyMethod(typeof(OpRaiseEventRawPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(PeerBase).Assembly.GetType("Il2CppPhoton.Client.EnetPeer").GetMethod("EnqueueOperation"), new HarmonyMethod(typeof(EnqueueOperationPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchDeviceInfo()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(DeviceInfo).GetMethod("CacheValues"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchFinalIK()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(Settings).GetMethod("WriteToStorage"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(Settings).GetMethod("LoadFromStorage"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)(from Method in typeof(IKSolverHeuristic).GetMethods()
				where Method.Name.Equals("IsValid") && Method.GetParameters().Length == 1
				select Method).First(), new HarmonyMethod(typeof(IKSolverPatch), "IKSolver", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchAmplitude()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("AddEvent"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("GetCacheFilePath"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("GetEventCount"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("GetEvents"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("LoadFromCache"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("RemoveEvents"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("RemoveEventsUpTo"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(DatabaseHelper).GetMethod("SaveToCache"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchUdonSync()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0097: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(UdonSync).GetMethod("UdonSyncRunProgramAsRPC"), new HarmonyMethod(typeof(UdonSyncRunProgramAsRPCPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Type typeFromHandle = typeof(ObjectPrivateAbstractSealedByInFlInByObLiInOb1Unique);
			MethodInfo method = typeFromHandle.GetMethod("Method_Public_Static_Void_Player_Dictionary_2_Byte_Object_0");
			MethodInfo method2 = typeFromHandle.GetMethod("Method_Private_Static_Void_AbstractUdonBehaviour_String_NetworkCallingEntrypointMetadata_Span_1_Object_PDM_0");
			Instance.Patch((MethodBase)method, new HarmonyMethod(typeof(EventLogs), "ReceivePrefix", (Type[])null), new HarmonyMethod(typeof(EventLogs), "ReceivePostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			if (method2 != null)
			{
				Instance.Patch((MethodBase)method2, new HarmonyMethod(typeof(EventLogs), "DispatchPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MelonLogger.Msg("[Karma] Udon event log hooks on" + ((method2 == null) ? " (no dispatch: names unknown)" : ""));
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Udon event log hooks: " + ex.Message);
		}
	}

	public static void SetRunProgramHook(bool on)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		try
		{
			if ((object)_runProgram == null)
			{
				_runProgram = typeof(UdonBehaviour).GetMethod("RunProgram", new Type[1] { typeof(string) });
			}
			if (!(_runProgram == null) && on != _runProgramHooked)
			{
				MethodInfo method = typeof(Murder4Extras).GetMethod("OnRunProgram");
				if (on)
				{
					Instance.Patch((MethodBase)_runProgram, new HarmonyMethod(method), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					Instance.Unpatch((MethodBase)_runProgram, method);
				}
				_runProgramHooked = on;
				MelonLogger.Msg("[Karma] Udon RunProgram hook " + (on ? "on" : "off"));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Udon RunProgram hook: " + ex.Message);
		}
	}

	public static void SetPixelGunHook(bool on)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_00f9: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got Unknown
		try
		{
			if ((object)_runProgram == null)
			{
				_runProgram = typeof(UdonBehaviour).GetMethod("RunProgram", new Type[1] { typeof(string) });
			}
			if (_runProgram == null || on == _pixelGunHooked)
			{
				return;
			}
			MethodInfo method = typeof(PixelGun).GetMethod("Prefix");
			MethodInfo method2 = typeof(PixelGun).GetMethod("Postfix");
			if ((object)_runProgramAddr == null)
			{
				_runProgramAddr = typeof(UdonBehaviour).GetMethod("RunProgram", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(uint) }, null);
			}
			MethodInfo method3 = typeof(PixelGun).GetMethod("PrefixAddr");
			MethodInfo method4 = typeof(PixelGun).GetMethod("PostfixAddr");
			if (on)
			{
				Instance.Patch((MethodBase)_runProgram, new HarmonyMethod(method), new HarmonyMethod(method2), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				if (_runProgramAddr != null)
				{
					Instance.Patch((MethodBase)_runProgramAddr, new HarmonyMethod(method3), new HarmonyMethod(method4), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					MelonLogger.Warning("[Karma] Pixel Gun: RunProgram(uint) not found");
				}
			}
			else
			{
				Instance.Unpatch((MethodBase)_runProgram, method);
				Instance.Unpatch((MethodBase)_runProgram, method2);
				if (_runProgramAddr != null)
				{
					Instance.Unpatch((MethodBase)_runProgramAddr, method3);
					Instance.Unpatch((MethodBase)_runProgramAddr, method4);
				}
			}
			_pixelGunHooked = on;
			MelonLogger.Msg("[Karma] Pixel Gun RunProgram hook " + (on ? "on" : "off"));
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Pixel Gun hook: " + ex.Message);
		}
	}

	public static void SetDeflectHook(bool on)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_0098: Expected Obj, but got Unknown
		try
		{
			if ((object)_runProgram == null)
			{
				_runProgram = typeof(UdonBehaviour).GetMethod("RunProgram", new Type[1] { typeof(string) });
			}
			if (!(_runProgram == null) && on != _deflectHooked)
			{
				MethodInfo method = typeof(Deflect).GetMethod("Prefix");
				MethodInfo method2 = typeof(Deflect).GetMethod("Postfix");
				if (on)
				{
					Instance.Patch((MethodBase)_runProgram, new HarmonyMethod(method), new HarmonyMethod(method2), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					Instance.Unpatch((MethodBase)_runProgram, method);
					Instance.Unpatch((MethodBase)_runProgram, method2);
				}
				_deflectHooked = on;
				MelonLogger.Msg("[Karma] Deflect RunProgram hook " + (on ? "on" : "off"));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Deflect hook: " + ex.Message);
		}
	}

	internal static int GameBuild()
	{
		try
		{
			Match match = Regex.Match(Application.version ?? "", "-(\\d{3,5})-");
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
			{
				return result;
			}
		}
		catch
		{
		}
		return -1;
	}

	private static void PatchNetworkManager()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		int num = GameBuild();
		if (num > 0 && num <= 1903)
		{
			try
			{
				Instance.Patch((MethodBase)typeof(NetworkManager).GetMethod("Method_Public_Void_Player_0"), new HarmonyMethod(typeof(OnPlayerJoinedPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
			try
			{
				Instance.Patch((MethodBase)typeof(NetworkManager).GetMethod("Method_Public_Void_Player_1"), new HarmonyMethod(typeof(OnPlayerLeftPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
			try
			{
				Instance.Patch((MethodBase)typeof(NetworkManager).GetMethod("Method_Public_Virtual_Final_New_Void_Player_1"), new HarmonyMethod(typeof(OnPlayerEnteredRoomPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
			try
			{
				Instance.Patch((MethodBase)typeof(NetworkManager).GetMethod("Method_Public_Virtual_Final_New_Void_Player_0"), new HarmonyMethod(typeof(OnPlayerLeftRoomPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
		}
		else
		{
			MelonLogger.Msg($"[Karma] build {num}: player join/leave hooks off (tracked by polling)");
		}
		try
		{
			Instance.Patch((MethodBase)typeof(NetworkManager).GetMethod("OnMasterClientSwitched"), new HarmonyMethod(typeof(OnMasterClientSwitchedPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(NetworkManager).GetMethod("OnConnectedToMaster"), new HarmonyMethod(typeof(OnConnectedToMasterPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchVRCPlayer()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(VRCPlayer).GetMethod("Awake"), new HarmonyMethod(typeof(VRCPlayerAwakePatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(VRCPlayer).GetMethod("OnDestroy"), new HarmonyMethod(typeof(VRCPlayerDestroyPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	public static bool AvatarManagerWearPrefix(ref ApiAvatar __0)
	{
		try
		{
			if (__0 == null)
			{
				return true;
			}
			string text = Ripping.Source(((ApiModel)__0).id);
			if (text == null)
			{
				return true;
			}
			((ApiContentModel<ApiAvatar>)(object)__0).assetUrl = new Uri(text).AbsoluteUri;
			MelonLogger.Msg("[Karma] AvatarManager: redirected " + ((ApiModel)__0).id + " → " + ((ApiContentModel<ApiAvatar>)(object)__0).assetUrl);
		}
		catch
		{
		}
		return true;
	}

	private static void PatchVRCSDK2()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(VRC_EventDispatcherRFC).GetMethod("Method_Public_Void_Player_VrcEvent_VrcBroadcastType_Int32_Single_0"), new HarmonyMethod(typeof(RPCPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchAssetManagement()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(AssetManagement).GetMethod("Method_Public_Boolean_APIUser_byref_EnumPublicSealedva5vUnique_0"), new HarmonyMethod(typeof(HarmonyPatches), "ReturnFalse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchVRCApi()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(API).GetMethod("SendPutRequest"), new HarmonyMethod(typeof(ApiSendPutRequestPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(API).GetMethod("SendGetRequest"), new HarmonyMethod(typeof(ApiSendGetRequestPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(API).GetMethod("SendRequest"), new HarmonyMethod(typeof(ApiSendRequestPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(APIUser).GetMethod("SendGetRequest"), new HarmonyMethod(typeof(ApiSendGetRequestPatch), "Send", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
		try
		{
			Instance.Patch((MethodBase)typeof(VRCAvatarManager).GetMethod("Method_Public_UniTask_1_Boolean_ApiAvatar_Single_PDM_0"), new HarmonyMethod(typeof(HarmonyPatches), "AvatarManagerWearPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchVRCUiManager()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(VRCUiManager).GetMethod("Method_Public_Void_Boolean_Boolean_1"), new HarmonyMethod(typeof(ScreenMenuFixPatch), "ScreenMenuFix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	private static void PatchPortalInternal()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		try
		{
			Instance.Patch((MethodBase)typeof(PortalInternal).GetMethod("Method_Public_Void_0"), new HarmonyMethod(typeof(PortalInternalPatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch
		{
		}
	}

	public static void TickLazyHooks()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		if (!_smoothHooked && Config.FramesSpoof)
		{
			_smoothHooked = true;
			try
			{
				Instance.Patch((MethodBase)AccessTools.Property(typeof(Time), "smoothDeltaTime").GetMethod, (HarmonyMethod)null, new HarmonyMethod(typeof(SmoothDeltaTimePatch), "Event", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("[Karma] hook on: smoothDeltaTime (FPS spoof)");
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] smoothDeltaTime hook: " + ex.Message);
			}
		}
		if (!_patreonHooked && PatreonExploit.BlockEnabled && AmongUsGame.IsAmongUsWorld())
		{
			_patreonHooked = true;
			try
			{
				PatchPatreonBlock();
				MelonLogger.Msg("[Karma] hook on: Udon RunEvent (Among Us)");
			}
			catch (Exception ex2)
			{
				MelonLogger.Warning("[Karma] RunEvent hook: " + ex2.Message);
			}
		}
		if (!_clueHooked && Murder4Game.IsMurder4World())
		{
			_clueHooked = true;
			try
			{
				PatchClueTracker();
				MelonLogger.Msg("[Karma] hook on: Udon SendCustomEvent (Murder 4)");
			}
			catch (Exception ex3)
			{
				MelonLogger.Warning("[Karma] SendCustomEvent hook: " + ex3.Message);
			}
		}
	}

	private static void PatchPatreonBlock()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		MethodInfo method = typeof(UdonBehaviour).GetMethod("RunEvent", new Type[1] { typeof(string) });
		if (method != null)
		{
			Instance.Patch((MethodBase)method, new HarmonyMethod(typeof(PatreonRunEventPatch), "Prefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
	}

	private static void PatchClueTracker()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		MethodInfo method = typeof(UdonBehaviour).GetMethod("SendCustomEvent", new Type[1] { typeof(string) });
		if (method != null)
		{
			Instance.Patch((MethodBase)method, new HarmonyMethod(typeof(ClueEventPatch), "Prefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
	}

	private static bool ReturnFalse()
	{
		return false;
	}

	private static bool ReturnTrue()
	{
		return true;
	}

	static HarmonyPatches()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
	}
}
