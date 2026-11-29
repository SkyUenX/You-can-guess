using System;
using Karma.Core;

namespace Karma.Patches;

internal class RoundTripTimePatch
{
	public static void Event(ref int __result)
	{
		try
		{
			if (Config.PingSpoof)
			{
				__result = (int)Config.PingSpoofValue;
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
