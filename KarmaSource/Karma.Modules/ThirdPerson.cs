using Il2CppVRC.SDKBase;
using UnityEngine;
using UnityEngine.XR;

namespace Karma.Modules;

internal class ThirdPerson
{
	public static GameObject CameraObject1;

	public static GameObject CameraObject2;

	public static Camera MainCamera;

	public static bool IsFirst = false;

	public static bool IsSecond = false;

	public static float Speed = 0.1f;

	public static float Time = 0.1f;

	public static bool Enabled = false;

	public static void Initialize()
	{
		try
		{
			Ensure();
		}
		catch
		{
		}
	}

	private static bool InVR()
	{
		try
		{
			VRCPlayerApi localPlayer = Networking.LocalPlayer;
			if (localPlayer != null && localPlayer.IsValid())
			{
				return localPlayer.IsUserInVR();
			}
		}
		catch
		{
		}
		try
		{
			return XRSettings.isDeviceActive;
		}
		catch
		{
			return false;
		}
	}

	private static Camera ViewCamera()
	{
		GameObject val = GameObject.Find("Camera (eye)") ?? GameObject.Find("CenterEyeAnchor");
		Camera val2 = (((Object)(object)val != (Object)null) ? val.GetComponent<Camera>() : null);
		if (!((Object)(object)val2 != (Object)null))
		{
			return Camera.main;
		}
		return val2;
	}

	private static bool Ensure()
	{
		if (InVR())
		{
			return false;
		}
		Camera val = ViewCamera();
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		if ((Object)(object)MainCamera == (Object)(object)val && (Object)(object)CameraObject1 != (Object)null && (Object)(object)CameraObject2 != (Object)null)
		{
			return true;
		}
		if ((Object)(object)CameraObject1 != (Object)null)
		{
			Object.Destroy((Object)(object)CameraObject1);
		}
		if ((Object)(object)CameraObject2 != (Object)null)
		{
			Object.Destroy((Object)(object)CameraObject2);
		}
		MainCamera = val;
		CameraObject1 = Make(val, "Behind", -2f, turnAround: false);
		CameraObject2 = Make(val, "Front", 2f, turnAround: true);
		return true;
	}

	private static GameObject Make(Camera source, string name, float distance, bool turnAround)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		GameObject val = new GameObject("[Karma] ThirdPerson_" + name);
		val.transform.SetParent(((Component)source).transform, false);
		val.transform.localPosition = new Vector3(0f, 0f, distance);
		val.transform.localRotation = (turnAround ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity);
		Camera val2 = val.AddComponent<Camera>();
		val2.CopyFrom(source);
		val2.nearClipPlane = source.nearClipPlane / 4f;
		((Behaviour)val2).enabled = false;
		return val;
	}

	public static void SetBehind()
	{
		if (Ensure())
		{
			Enabled = true;
			IsFirst = true;
			((Behaviour)MainCamera).enabled = false;
			((Behaviour)CameraObject1.GetComponent<Camera>()).enabled = true;
			((Behaviour)CameraObject2.GetComponent<Camera>()).enabled = false;
		}
	}

	public static void SetFront()
	{
		if (Ensure())
		{
			Enabled = true;
			IsSecond = true;
			((Behaviour)MainCamera).enabled = false;
			((Behaviour)CameraObject1.GetComponent<Camera>()).enabled = false;
			((Behaviour)CameraObject2.GetComponent<Camera>()).enabled = true;
		}
	}

	public static void SetFirstPerson()
	{
		Enabled = false;
		IsFirst = false;
		IsSecond = false;
		if ((Object)(object)MainCamera != (Object)null)
		{
			((Behaviour)MainCamera).enabled = true;
		}
		if ((Object)(object)CameraObject1 != (Object)null)
		{
			((Behaviour)CameraObject1.GetComponent<Camera>()).enabled = false;
		}
		if ((Object)(object)CameraObject2 != (Object)null)
		{
			((Behaviour)CameraObject2.GetComponent<Camera>()).enabled = false;
		}
	}
}
