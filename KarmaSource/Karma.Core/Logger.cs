using System;

namespace Karma.Core;

internal class Logger
{
	public enum Type
	{
		Debug,
		Info,
		Error,
		Warn,
		OnEvent,
		Blacklist,
		OpRaiseEvent,
		Api,
		UdonSyncRunProgramAsRPC,
		RPC,
		OnPlayerJoined,
		OnPlayerLeft,
		OnAvatarIsReady,
		OnVRCPlayerAwake,
		OnVRCPlayerDestroy,
		OnPlayerEnteredRoom,
		OnPlayerLeftRoom,
		OnMasterClientSwitched,
		OnAvatarInstantiate,
		Crasher,
		SendOperation
	}

	public static void Log(object message, Type type = Type.Info)
	{
		if (!Config.DesktopLogs)
		{
			if (type == Type.Debug && Config.Debug)
			{
				Write(ConsoleColor.Cyan, "Debug", message.ToString());
			}
			return;
		}
		switch (type)
		{
		case Type.Blacklist:
			Write(ConsoleColor.Red, "Blacklist", message.ToString());
			break;
		case Type.Crasher:
			Write(ConsoleColor.Red, "Crasher", message.ToString());
			break;
		case Type.SendOperation:
			Write(ConsoleColor.DarkMagenta, "SendOperation", message.ToString());
			break;
		case Type.OnAvatarInstantiate:
			Write(ConsoleColor.Green, "OnAvatarInstantiate", message.ToString());
			break;
		case Type.OnMasterClientSwitched:
			Write(ConsoleColor.Yellow, "OnMasterClientSwitched", message.ToString());
			break;
		case Type.OnPlayerLeftRoom:
			Write(ConsoleColor.DarkCyan, "OnPlayerLeftRoom", message.ToString());
			break;
		case Type.OnPlayerEnteredRoom:
			Write(ConsoleColor.Cyan, "OnPlayerEnteredRoom", message.ToString());
			break;
		case Type.OnVRCPlayerDestroy:
			Write(ConsoleColor.DarkBlue, "OnVRCPlayerDestroy", message.ToString());
			break;
		case Type.OnVRCPlayerAwake:
			Write(ConsoleColor.Blue, "OnVRCPlayerAwake", message.ToString());
			break;
		case Type.OnAvatarIsReady:
			Write(ConsoleColor.Green, "OnAvatarIsReady", message.ToString());
			break;
		case Type.OnPlayerLeft:
			Write(ConsoleColor.DarkRed, "OnPlayerLeft", message.ToString());
			break;
		case Type.OnPlayerJoined:
			Write(ConsoleColor.Red, "OnPlayerJoin", message.ToString());
			break;
		case Type.RPC:
			Write(ConsoleColor.Red, "RPC", message.ToString());
			break;
		case Type.UdonSyncRunProgramAsRPC:
			Write(ConsoleColor.DarkRed, "UdonSyncRunProgramAsRPC", message.ToString());
			break;
		case Type.Api:
			Write(ConsoleColor.Cyan, "Api", message.ToString());
			break;
		case Type.OpRaiseEvent:
			Write(ConsoleColor.DarkMagenta, "OpRaiseEvent", message.ToString());
			break;
		case Type.OnEvent:
			Write(ConsoleColor.Magenta, "OnEvent", message.ToString());
			break;
		case Type.Warn:
			Write(ConsoleColor.Yellow, "Warn", message.ToString());
			break;
		case Type.Error:
			Write(ConsoleColor.Red, "Error", message.ToString());
			break;
		default:
			Write(ConsoleColor.DarkGray, "Info", message.ToString());
			break;
		}
	}

	public static void Write(ConsoleColor color, string tag, string message)
	{
		System.Console.ForegroundColor = ConsoleColor.Red;
		System.Console.Write("[");
		System.Console.ForegroundColor = ConsoleColor.DarkGray;
		System.Console.Write(DateTime.Now.ToString("h:mm:ss"));
		System.Console.ForegroundColor = ConsoleColor.Red;
		System.Console.Write("] ");
		System.Console.ForegroundColor = ConsoleColor.DarkGray;
		System.Console.Write("[");
		System.Console.ForegroundColor = ConsoleColor.Red;
		System.Console.Write("Karma");
		System.Console.ForegroundColor = ConsoleColor.DarkGray;
		System.Console.Write("] ");
		System.Console.ForegroundColor = ConsoleColor.DarkGray;
		System.Console.Write("[");
		System.Console.ForegroundColor = color;
		System.Console.Write(tag);
		System.Console.ForegroundColor = ConsoleColor.DarkGray;
		System.Console.Write("] ");
		System.Console.ForegroundColor = ConsoleColor.DarkGray;
		System.Console.WriteLine(message);
		System.Console.ResetColor();
	}
}
