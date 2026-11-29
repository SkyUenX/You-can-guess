using Il2CppRootMotion.FinalIK;
using Karma.Console;
using Karma.Core;

namespace Karma.Patches;

internal class IKSolverPatch
{
	public static bool IKSolver(IKSolverHeuristic __instance)
	{
		if (Config.AntiIKCrash && __instance.maxIterations > 100)
		{
			if (Config.CrasherLogs)
			{
				VRConsole.Log($"Prevented Ik crash with iterations of {__instance.maxIterations}.");
				Logger.Log($"Prevented Ik crash with iterations of {__instance.maxIterations}.");
			}
			return false;
		}
		return true;
	}
}
