using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Karma.Console;
using Karma.Core;
using MelonLoader;

namespace Karma.Modules;

internal static class DiscordDeafen
{
	private struct KEYBDINPUT
	{
		public ushort wVk;

		public ushort wScan;

		public uint dwFlags;

		public uint time;

		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct INPUT
	{
		[FieldOffset(0)]
		public uint type;

		[FieldOffset(8)]
		public KEYBDINPUT ki;

		[FieldOffset(8)]
		private MOUSEPAD pad;
	}

	private struct MOUSEPAD
	{
		public int dx;

		public int dy;

		public uint mouseData;

		public uint dwFlags;

		public uint time;

		public IntPtr dwExtraInfo;
	}

	private const string Section = "Discord";

	private const string Key = "DeafenKey";

	private const string DefaultKeys = "Ctrl+Shift+F11";

	public static void Toggle()
	{
		string text = "Ctrl+Shift+F11";
		try
		{
			if (ConfigFile.File.HasKey("Discord", "DeafenKey"))
			{
				text = ConfigFile.File.GetString("Discord", "DeafenKey", "", false);
			}
			else
			{
				ConfigFile.File.SetString("Discord", "DeafenKey", "Ctrl+Shift+F11");
			}
		}
		catch
		{
		}
		List<ushort> list = Parse(text);
		if (list.Count == 0)
		{
			MelonLogger.Warning($"[Karma] Discord deafen: can't read the keys \"{text}\" (Config.ini [{"Discord"}] {"DeafenKey"})");
			return;
		}
		List<INPUT> list2 = new List<INPUT>();
		foreach (ushort item in list)
		{
			list2.Add(KeyInput(item, up: false));
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			list2.Add(KeyInput(list[num], up: true));
		}
		SendInput((uint)list2.Count, list2.ToArray(), Marshal.SizeOf<INPUT>());
		VRConsole.Log("Discord deafen toggled (" + text + ")");
	}

	private static List<ushort> Parse(string combo)
	{
		List<ushort> list = new List<ushort>();
		string[] array = (combo ?? "").Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim().ToUpperInvariant();
			if (text.Length == 0)
			{
				continue;
			}
			switch (text)
			{
			case "CTRL":
			case "CONTROL":
				list.Add(17);
				continue;
			case "SHIFT":
				list.Add(16);
				continue;
			case "ALT":
				list.Add(18);
				continue;
			}
			if (text.Length >= 2 && text[0] == 'F' && int.TryParse(text.Substring(1), out var result) && result >= 1 && result <= 24)
			{
				list.Add((ushort)(112 + result - 1));
				continue;
			}
			if (text.Length == 1 && ((text[0] >= 'A' && text[0] <= 'Z') || (text[0] >= '0' && text[0] <= '9')))
			{
				list.Add(text[0]);
				continue;
			}
			return new List<ushort>();
		}
		return list;
	}

	private static INPUT KeyInput(ushort vk, bool up)
	{
		return new INPUT
		{
			type = 1u,
			ki = new KEYBDINPUT
			{
				wVk = vk,
				dwFlags = (up ? 2u : 0u)
			}
		};
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
}
