using System;
using Karma.Core;

namespace Karma.Patches;

internal class SmoothDeltaTimePatch
{
	public static void Event(ref float __result)
	{
		try
		{
			if (Config.FramesSpoof)
			{
				__result = 1f / Config.FramesSpoofValue;
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}
}
