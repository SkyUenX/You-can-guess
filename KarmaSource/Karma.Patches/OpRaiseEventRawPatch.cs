using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Karma.Patches;

internal class OpRaiseEventRawPatch
{
	public static Dictionary<byte, string> EventsToLog = new Dictionary<byte, string>();

	public static bool Event(Il2CppStructArray<byte> __0, Il2CppStructArray<byte> __1)
	{
		return true;
	}
}
