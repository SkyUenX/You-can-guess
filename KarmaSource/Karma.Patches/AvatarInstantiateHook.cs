using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine;

namespace Karma.Patches;

internal class AvatarInstantiateHook
{
	public delegate IntPtr InstantiateDelegate(IntPtr Asset, Vector3 Position, Quaternion Rotation, byte AllowCustomShaders, byte IsUI, byte Validate, IntPtr NativeMethodPointer);

	public readonly struct AvatarManagerCookie(VRCAvatarManager avatarManager) : IDisposable
	{
		internal static VRCAvatarManager CurrentManager = avatarManager;

		private readonly VRCAvatarManager myLastManager = CurrentManager;

		public void Dispose()
		{
			CurrentManager = myLastManager;
		}
	}

	public static IntPtr Instantiate(IntPtr Asset, Vector3 Position, Quaternion Rotation, byte AllowCustomShader, byte IsUI, byte Validate, IntPtr NativeMethodPointer, InstantiateDelegate OriginalInstantiateDelegate)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		if (!((Object)(object)AvatarManagerCookie.CurrentManager == (Object)null) && !(Asset == IntPtr.Zero))
		{
			if (!((Object)(object)AvatarManagerCookie.CurrentManager.field_Private_VRCPlayer_0 == (Object)null))
			{
				GameObject val = ((Il2CppObjectBase)new Object(Asset)).TryCast<GameObject>();
				if (!((Object)(object)val == (Object)null))
				{
					bool activeSelf = val.activeSelf;
					val.SetActive(false);
					IntPtr intPtr = OriginalInstantiateDelegate(Asset, Position, Rotation, AllowCustomShader, IsUI, Validate, NativeMethodPointer);
					val.SetActive(activeSelf);
					if (!(intPtr == IntPtr.Zero))
					{
						GameObject val2 = new GameObject(intPtr);
						AvatarSanitizer.Event(AvatarManagerCookie.CurrentManager, val2);
						return intPtr;
					}
					return intPtr;
				}
				return OriginalInstantiateDelegate(Asset, Position, Rotation, AllowCustomShader, IsUI, Validate, NativeMethodPointer);
			}
			return OriginalInstantiateDelegate(Asset, Position, Rotation, AllowCustomShader, IsUI, Validate, NativeMethodPointer);
		}
		return OriginalInstantiateDelegate(Asset, Position, Rotation, AllowCustomShader, IsUI, Validate, NativeMethodPointer);
	}
}
