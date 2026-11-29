using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Karma.Compat;
using UnityEngine;
using UnityEngine.XR;

namespace Karma.Extensions;

internal class VRCameraUtils
{
	public static Vector3 GetEyeWorldPosition()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		VRCVrCamera field_Private_Static_VRCVrCamera_ = VRCVrCamera.field_Private_Static_VRCVrCamera_0;
		Type val = field_Private_Static_VRCVrCamera_.K_GetIl2CppType();
		if (!(val == Il2CppType.Of<VRCVrCameraSteam>()))
		{
			if (val == Il2CppType.Of<VRCVrCameraUnity>())
			{
				return ((Component)((VRCVrCamera)((Il2CppObjectBase)field_Private_Static_VRCVrCamera_).Cast<VRCVrCameraUnity>()).field_Public_Camera_0).transform.position;
			}
			if (val == Il2CppType.Of<VRCVrCameraWave>())
			{
				return ((Component)((Il2CppObjectBase)field_Private_Static_VRCVrCamera_).Cast<VRCVrCameraWave>()).transform.position;
			}
		}
		else
		{
			VRCVrCameraSteam vRCVrCameraSteam = ((Il2CppObjectBase)field_Private_Static_VRCVrCamera_).Cast<VRCVrCameraSteam>();
			Transform field_Private_Transform_ = vRCVrCameraSteam.field_Private_Transform_0;
			Transform field_Private_Transform_2 = vRCVrCameraSteam.field_Private_Transform_1;
			if (((Object)field_Private_Transform_).name == "Camera (eye)")
			{
				return field_Private_Transform_.position;
			}
			if (((Object)field_Private_Transform_2).name == "Camera (eye)")
			{
				return field_Private_Transform_2.position;
			}
		}
		return ((Component)field_Private_Static_VRCVrCamera_).transform.parent.TransformPoint(GetEyeLocalPosition());
	}

	public static Vector3 GetEyeLocalPosition()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		VRCVrCamera field_Private_Static_VRCVrCamera_ = VRCVrCamera.field_Private_Static_VRCVrCamera_0;
		Type val = field_Private_Static_VRCVrCamera_.K_GetIl2CppType();
		if (val == Il2CppType.Of<MonoBehaviour1PrivateObInPrInBoInInInInUnique>())
		{
			return ((Component)field_Private_Static_VRCVrCamera_).transform.localPosition;
		}
		if (!(val == Il2CppType.Of<VRCVrCameraSteam>()))
		{
			if (!(val == Il2CppType.Of<VRCVrCameraUnity>()))
			{
				if (!(val == Il2CppType.Of<VRCVrCameraWave>()))
				{
					return Vector3.zero;
				}
				return ((Il2CppObjectBase)field_Private_Static_VRCVrCamera_).Cast<VRCVrCameraWave>().field_Public_Transform_0.InverseTransformPoint(((Component)field_Private_Static_VRCVrCamera_).transform.position);
			}
			if (!XRDevice.isPresent)
			{
				VRCVrCameraUnity val2 = ((Il2CppObjectBase)field_Private_Static_VRCVrCamera_).Cast<VRCVrCameraUnity>();
				return ((Component)field_Private_Static_VRCVrCamera_).transform.parent.InverseTransformPoint(((Component)((VRCVrCamera)val2).field_Public_Camera_0).transform.position);
			}
			return ((Component)field_Private_Static_VRCVrCamera_).transform.localPosition + InputTracking.GetLocalPosition((XRNode)2);
		}
		VRCVrCameraSteam vRCVrCameraSteam = ((Il2CppObjectBase)field_Private_Static_VRCVrCamera_).Cast<VRCVrCameraSteam>();
		Transform field_Private_Transform_ = vRCVrCameraSteam.field_Private_Transform_0;
		Transform field_Private_Transform_2 = vRCVrCameraSteam.field_Private_Transform_1;
		if (!(((Object)field_Private_Transform_).name == "Camera (eye)"))
		{
			if (((Object)field_Private_Transform_2).name == "Camera (eye)")
			{
				return ((Component)field_Private_Static_VRCVrCamera_).transform.parent.InverseTransformPoint(field_Private_Transform_2.position);
			}
			return Vector3.zero;
		}
		return ((Component)field_Private_Static_VRCVrCamera_).transform.parent.InverseTransformPoint(field_Private_Transform_.position);
	}
}
