using System;
using Il2Cpp;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Karma.Extensions;
using UnityEngine;

namespace Karma.Modules;

internal static class MicBoost
{
	public static bool LoudMic;

	public static bool XboxMic;

	public static int Copies = 2;

	[ThreadStatic]
	private static bool _busy;

	public static bool Busy => _busy;

	public static void OnVoice(Object payload, RaiseEventOptions opts, SendOptions send)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (payload == null || (!LoudMic && !XboxMic))
		{
			return;
		}
		VRCNetworkingClient field_Internal_Static_VRCNetworkingClient_;
		try
		{
			field_Internal_Static_VRCNetworkingClient_ = VRCNetworkingClient.field_Internal_Static_VRCNetworkingClient_0;
		}
		catch
		{
			return;
		}
		if (field_Internal_Static_VRCNetworkingClient_ == null)
		{
			return;
		}
		Object val = payload;
		if (XboxMic)
		{
			Object val2 = Crush(payload);
			if (val2 != null)
			{
				val = val2;
			}
		}
		int num = Mathf.Clamp(Copies, 1, 8);
		_busy = true;
		try
		{
			for (int i = 0; i < num; i++)
			{
				((LoadBalancingClient)field_Internal_Static_VRCNetworkingClient_).Method_Public_Virtual_New_Boolean_Byte_Object_RaiseEventOptions_SendOptions_0((byte)1, val, opts, send);
			}
		}
		catch
		{
		}
		finally
		{
			_busy = false;
		}
	}

	private static Object Crush(Object payload)
	{
		try
		{
			byte[] array = Global.FromIl2Cpp<byte[]>(payload);
			if (array == null || array.Length < 8)
			{
				return null;
			}
			byte[] array2 = (byte[])array.Clone();
			for (int i = 4; i < array2.Length; i++)
			{
				array2[i] &= 0xC0;
			}
			return Global.ToIl2CppObject(array2);
		}
		catch
		{
			return null;
		}
	}
}
