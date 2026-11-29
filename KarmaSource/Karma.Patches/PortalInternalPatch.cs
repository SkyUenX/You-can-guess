using System;
using Karma.Core;

namespace Karma.Patches;

internal class PortalInternalPatch
{
	public static bool Event()
	{
		try
		{
			if (Config.PortalSpam)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
		return true;
	}
}
