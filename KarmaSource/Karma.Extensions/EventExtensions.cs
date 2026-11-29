using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.SDKBase;
using Il2CppVRC.Udon;
using Il2CppVRC.Udon.Common.Interfaces;
using UnityEngine;
using VRC;

namespace Karma.Extensions;

internal static class EventExtensions
{
	public static VRC_EventHandler EventHandler;

	public static void TriggerEvent(VrcEventType eventType, string name, GameObject parameterObject, int parameterInt, float parameterFloat, string parameterString, VrcBooleanOp boolOp, VrcBroadcastType broadcastType, Il2CppStructArray<byte> parameterBytes = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)EventHandler == (Object)null)
		{
			EventHandler = Resources.FindObjectsOfTypeAll<VRC_EventHandler>()[0];
		}
		VrcEvent val = new VrcEvent
		{
			EventType = eventType,
			Name = name,
			ParameterObject = parameterObject,
			ParameterInt = parameterInt,
			ParameterFloat = parameterFloat,
			ParameterString = parameterString,
			ParameterBoolOp = boolOp,
			ParameterBytes = parameterBytes
		};
		EventHandler.TriggerEvent(val, broadcastType, parameterObject, 0f);
	}

	public static void SendUdonEvent(this GameObject gameObject, string eventName, Player target = null, bool local = false)
	{
		UdonBehaviour component = gameObject.GetComponent<UdonBehaviour>();
		if (!((Object)(object)target != (Object)null))
		{
			if (!local)
			{
				if (!((Object)(object)target == (Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0._player))
				{
					((AbstractUdonBehaviour)component).SendCustomNetworkEvent((NetworkEventTarget)0, eventName);
				}
				else
				{
					((AbstractUdonBehaviour)component).SendCustomEvent(eventName);
				}
			}
		}
		else
		{
			gameObject.SetOwner(target);
			((AbstractUdonBehaviour)component).SendCustomNetworkEvent((NetworkEventTarget)1, eventName);
		}
	}
}
