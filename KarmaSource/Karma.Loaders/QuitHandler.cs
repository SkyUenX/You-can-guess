using System.Diagnostics;
using Karma.Core;
using Karma.Mcp;
using Karma.Modules;

namespace Karma.Loaders;

internal class QuitHandler
{
	public static void OnApplicationQuit()
	{
		try
		{
			KarmaAuth.Shutdown();
		}
		catch
		{
		}
		try
		{
			KarmaMcp.Shutdown();
		}
		catch
		{
		}
		try
		{
			KarmaDiscord.Stop();
		}
		catch
		{
		}
		Process.GetCurrentProcess().Kill();
	}
}
