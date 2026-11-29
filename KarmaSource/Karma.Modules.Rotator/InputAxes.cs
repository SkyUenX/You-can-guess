using System;
using System.Collections.Generic;
using UnityEngine;

namespace Karma.Modules.Rotator;

internal static class InputAxes
{
	public const string LeftHorizontal = "Horizontal";

	public const string LeftVertical = "Vertical";

	public const string LeftTrigger = "Oculus_CrossPlatform_PrimaryIndexTrigger";

	public const string RightHorizontal = "Oculus_CrossPlatform_SecondaryThumbstickHorizontal";

	public const string RightVertical = "Oculus_CrossPlatform_SecondaryThumbstickVertical";

	public const string RightTrigger = "Oculus_CrossPlatform_SecondaryIndexTrigger";

	public const string MouseX = "Mouse X";

	public const string MouseY = "Mouse Y";

	private static readonly HashSet<string> BrokenAxes = new HashSet<string>();

	internal static float Get(string axis)
	{
		if (BrokenAxes.Contains(axis))
		{
			return 0f;
		}
		try
		{
			return Input.GetAxis(axis);
		}
		catch (Exception ex)
		{
			BrokenAxes.Add(axis);
			Utilities.Logger.Warning($"Input axis '{axis}' is not available, ignoring it ({ex.Message})");
			return 0f;
		}
	}
}
