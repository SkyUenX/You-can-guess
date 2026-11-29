using System;
using MelonLoader;

namespace Karma.ButtonAPI;

internal static class Logs
{
	internal static void Log(string message, ConsoleColor color = ConsoleColor.White)
	{
		MelonLogger.Msg(" [WorldAPI ML] " + message);
	}

	internal static void Error(Exception e, string message)
	{
		Error(message, e);
	}

	internal static void Error(string message, Exception e = null)
	{
		MelonLogger.Error(message + "\n" + e);
	}
}
