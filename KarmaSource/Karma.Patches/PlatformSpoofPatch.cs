using System;
using Karma.Core;

namespace Karma.Patches;

internal class PlatformSpoofPatch
{
	public static void Event(ref string __result)
	{
		try
		{
			if (Config.QuestSpoof)
			{
				__result = "android";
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
