using UnityEngine;

namespace Karma.Modules.Rotator;

internal sealed class JanNyaaControlScheme : IControlScheme
{
	bool IControlScheme.HandleInput(Transform playerTransform, Transform cameraTransform)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		RotationSystem instance = RotationSystem.Instance;
		if (!Utilities.IsInVR)
		{
			if (Input.GetKey((KeyCode)119))
			{
				instance.Fly(1f, playerTransform.forward);
			}
			if (Input.GetKey((KeyCode)97))
			{
				instance.Fly(1f, -playerTransform.right);
			}
			if (Input.GetKey((KeyCode)115))
			{
				instance.Fly(1f, -playerTransform.forward);
			}
			if (Input.GetKey((KeyCode)100))
			{
				instance.Fly(1f, playerTransform.right);
			}
			if (Input.GetKey((KeyCode)32))
			{
				instance.Fly(1f, playerTransform.up);
			}
			if (Input.GetKey((KeyCode)306) && !Input.GetKey((KeyCode)276) && !Input.GetKey((KeyCode)275))
			{
				instance.Fly(1f, -playerTransform.up);
			}
			if (!RotationSystem.LockRotation)
			{
				if (Input.GetKey((KeyCode)113))
				{
					instance.Roll(-1f);
				}
				if (Input.GetKey((KeyCode)101))
				{
					instance.Roll(1f);
				}
			}
			if (!RotationSystem.LockRotation)
			{
				if (Input.GetKey((KeyCode)273))
				{
					instance.Pitch(1f);
				}
				if (Input.GetKey((KeyCode)274))
				{
					instance.Pitch(-1f);
				}
				bool key = Input.GetKey((KeyCode)306);
				if (Input.GetKey((KeyCode)275))
				{
					if (key)
					{
						instance.Yaw(1f);
					}
					else
					{
						instance.Roll(1f);
					}
				}
				if (Input.GetKey((KeyCode)276))
				{
					if (key)
					{
						instance.Yaw(-1f);
					}
					else
					{
						instance.Roll(-1f);
					}
				}
			}
			return true;
		}
		bool result = false;
		float num = InputAxes.Get("Vertical");
		float num2 = InputAxes.Get("Horizontal");
		float num3 = InputAxes.Get("Oculus_CrossPlatform_SecondaryThumbstickVertical");
		float num4 = InputAxes.Get("Oculus_CrossPlatform_SecondaryThumbstickHorizontal");
		bool flag = InputAxes.Get("Oculus_CrossPlatform_PrimaryIndexTrigger") >= 0.4f;
		bool flag2 = InputAxes.Get("Oculus_CrossPlatform_SecondaryIndexTrigger") >= 0.4f;
		if (Mathf.Abs(num) >= 0.1f)
		{
			instance.Fly(num, flag ? playerTransform.up : playerTransform.forward);
			result = true;
		}
		if (Mathf.Abs(num2) >= 0.1f)
		{
			instance.Fly(num2, playerTransform.right);
			result = true;
		}
		if (!RotationSystem.LockRotation)
		{
			if (flag2 && Mathf.Abs(num3) >= 0.1f)
			{
				instance.Pitch(num3);
				result = true;
			}
			if (Mathf.Abs(num4) >= 0.1f)
			{
				if (flag2)
				{
					instance.Roll(num4);
				}
				else
				{
					instance.Yaw(num4);
				}
				result = true;
			}
		}
		return result;
	}
}
