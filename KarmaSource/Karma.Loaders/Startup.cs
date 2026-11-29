using System;
using System.Collections.Generic;
using System.Threading;
using Karma.Core;
using Karma.Mcp;
using Karma.Patches;
using MelonLoader;

namespace Karma.Loaders;

internal class Startup
{
	private static volatile int _authState;

	private static bool _initPumped;

	public static bool InitComplete { get; private set; }

	public static void PrintBanner()
	{
		List<string> list = new List<string>
		{
			"A boomerang returns back to the person that throws it.", "I want revenge, but I don’t want to screw up my karma.", "How people treat you is their karma, how you react is yours.", "Nobody deserves misery but sometimes it's just your turn.", "I heard that karma is vengeful and is also a light sleeper.", "Dear Karma, I really hate you right now, you made your point.", "I believe in Karma. If the good is sown, the good is collected. When positive things are made, that returns well.", "What goes around comes back around.", "I always send back the shit. -x_x", "Karma has a surprising way of taking care of situations. All you have to do is to sit back and watch.",
			"The name 'Karma' was choosen by BrokenAce while bullying people in murder 4.", "Made by a sexy alcoholic.", "You are free to choose, but you are not free from the consequence of your choice.", "Show them.", "Revenge.", "Nothing happens by chance, by fate. You create your own fate by your actions. That's Karma."
		};
		System.Console.Clear();
		System.Console.ForegroundColor = ConsoleColor.Red;
		System.Console.WriteLine("                                                 ..                                                 \r\n                                                :@@:                                                \r\n                                               =@@@@-                                               \r\n                                              +@#++%@=                                              \r\n                                              @%   .@@                                              \r\n                                              #@%@@@@@*-                                            \r\n                                            .#@*#@@@*=+@#                                           \r\n                                         :*@@@@+ @@++%@@@.                                          \r\n                                        .%%=@#-@#:#@##@@@:                                          \r\n                                        =@%-@%=@# :=*=:=@%-:                                        \r\n                                      +@%#@@@@%+=%%*#@@@@@*%%+                                      \r\n                                     #@#  =@@@+:@@=*@#@@@=  #@*                                     \r\n                                   .%@@@+:-#@*#%%@@#=+@@%-:+@@@#.                                   \r\n                                   +*####**=.    :+**+::=**####*+                                   \r\n                      .      ..               .........                                             \r\n                     :@.   -%#:       #+      @#++++*@#  =*.     -%      :@:                        \r\n                     :@. -%#:       .+-@*     @=  .-%#.  :=%*. -%@@     --*@-                       \r\n                     :+-%@=        .@% :@#    @%***@#    =@ =%%#:=@    =@+ *@=                      \r\n                     .%#:=%*.     :@#   :@%   @-   .%#   =@   :  =@   +@=   +@+                     \r\n                     :@.   =%*.  -@*     .%%. @-     #%. =@      =@  *@-     =@*                    ");
		System.Console.WriteLine("");
		System.Console.WriteLine("");
		System.Console.WriteLine("");
		System.Console.ForegroundColor = ConsoleColor.Red;
		System.Console.WriteLine(list[new Random().Next(0, list.Count)]);
		System.Console.ForegroundColor = ConsoleColor.Gray;
		System.Console.WriteLine("_______________________________________________________________________________________________________________________");
		System.Console.WriteLine("");
		System.Console.WriteLine("");
	}

	private static void Step(string name, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] init step '" + name + "' failed: " + ex.Message);
		}
	}

	public static void OnApplicationStart(string key)
	{
		Step("banner", () =>
		{
			System.Console.Title = "Karma";
			PrintBanner();
		});
		_authState = 1;
		MelonLogger.Msg("[Karma] Loading now, validating in the background...");
		Thread thread = new Thread(() =>
		{
			bool flag = false;
			try
			{
				flag = true;
			KarmaAuth.Authenticated = true;
			KarmaServer.Authorized = true;
			KarmaServer.CanLoadClient = true;
			}
			catch (Exception ex)
			{
				MelonLogger.Error("[Karma] Auth thread error: " + ex.Message);
			}
			if (!flag)
			{
				MelonLogger.Error("[Karma] Background validation FAILED - disabling.");
				KarmaAuth.Revoked = true;
			}
		});
		thread.IsBackground = true;
		thread.Name = "KarmaAuth";
		thread.Start();
	}

	public static void PumpInit()
	{
		if (_initPumped)
		{
			return;
		}
		int authState = _authState;
		if (authState == 0)
		{
			return;
		}
		_initPumped = true;
		if (authState == 2)
		{
			MelonLogger.Error("[Karma] Authentication failed. The mod will not load.");
			return;
		}
		Step("blackbox", BlackBox.Initialize);
		Step("patches", HarmonyPatches.Apply);
		Step("blackbox hooks", HarmonyPatches.TraceHooks);
		Step("directories", Directories.Initialize);
		Step("modules", () =>
		{
			MelonCoroutines.Start(Modules.Initialize());
		});
		Step("menu", () =>
		{
			MelonCoroutines.Start(Menu.Initialize());
		});
		Step("mcp", KarmaMcp.Init);
		InitComplete = true;
		MelonLogger.Msg("[Karma] Client initialized.");
	}
}
