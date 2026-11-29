using System;
using System.Collections.Generic;
using System.Linq;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.Rendering;

namespace Karma.Patches;

internal class SystemInfoSpoofPatches
{
	public static void DeviceModel(ref string __result)
	{
		List<string> list = new List<string>
		{
			"Windows 11 Home", "Windows 11 Professional", "Windows 11 Family", "Windows 11 Business", "Windows 10 Home", "Windows 10 Professional", "Windows 10 Family", "Windows 10 Business", "Windows 8 Home", "Windows 8 Professional",
			"Windows 8 Family", "Windows 8 Business"
		};
		__result = list[new Random().Next(0, list.Count)];
	}

	public static void DeviceName(ref string __result)
	{
		__result = "DESKTOP-" + Global.RandomAlphanumeric(5);
	}

	public static void DeviceType(ref DeviceType __result)
	{
		try
		{
			__result = (DeviceType)3;
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void DeviceHWID(ref string __result)
	{
		try
		{
			if (!ConfigFile.File.HasKey("HWID Spoof", "ResetTime"))
			{
				byte[] array = new byte["ab570f93576fac1a3fc1f7bec867dc6ac132d2a3".Length / 2];
				new Random(Environment.TickCount).NextBytes(array);
				ConfigFile.File.SetString("HWID Spoof", "SpoofedId", string.Join("", array.Select((byte it) => it.ToString("x2"))));
				ConfigFile.File.SetString("HWID Spoof", "ResetTime", (DateTime.Now + TimeSpan.FromHours(12.0)).ToString());
			}
			if (DateTime.Now > DateTime.Parse(ConfigFile.File.GetString("HWID Spoof", "ResetTime", "", false)))
			{
				byte[] array2 = new byte["ab570f93576fac1a3fc1f7bec867dc6ac132d2a3".Length / 2];
				new Random(Environment.TickCount).NextBytes(array2);
				ConfigFile.File.SetString("HWID Spoof", "SpoofedId", string.Join("", array2.Select((byte it) => it.ToString("x2"))));
				ConfigFile.File.SetString("HWID Spoof", "ResetTime", (DateTime.Now + TimeSpan.FromHours(12.0)).ToString());
			}
			string text = ConfigFile.File.GetString("HWID Spoof", "SpoofedId", "", false);
			__result = text;
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void GraphicVendor(ref string __result)
	{
		try
		{
			__result = "NVIDIA Corporation";
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void GraphicVersion(ref string __result)
	{
		try
		{
			__result = new Random().Next(1, 99).ToString();
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void GraphicVendorID(ref int __result)
	{
		try
		{
			__result = new Random().Next(1, 99);
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void GraphicID(ref int __result)
	{
		try
		{
			__result = 100;
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void GraphicType(ref GraphicsDeviceType __result)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected I4, but got Unknown
		try
		{
			List<GraphicsDeviceType> list = new List<GraphicsDeviceType>
			{
				(GraphicsDeviceType)2,
				(GraphicsDeviceType)18,
				(GraphicsDeviceType)1,
				(GraphicsDeviceType)25,
				(GraphicsDeviceType)24,
				(GraphicsDeviceType)25,
				(GraphicsDeviceType)16,
				(GraphicsDeviceType)19,
				(GraphicsDeviceType)4,
				(GraphicsDeviceType)0,
				(GraphicsDeviceType)17,
				(GraphicsDeviceType)8,
				(GraphicsDeviceType)11,
				(GraphicsDeviceType)3,
				(GraphicsDeviceType)13,
				(GraphicsDeviceType)26,
				(GraphicsDeviceType)15,
				(GraphicsDeviceType)12,
				(GraphicsDeviceType)22,
				(GraphicsDeviceType)21,
				(GraphicsDeviceType)6,
				(GraphicsDeviceType)14,
				(GraphicsDeviceType)23
			};
			__result = (GraphicsDeviceType)(int)list[new Random().Next(0, list.Count)];
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void GraphicName(ref string __result)
	{
		try
		{
			List<string> list = new List<string>
			{
				"Nvidia RTX 3090", "Nvidia RTX 3080 Ti", "Nvidia Quadro RTX A6000", "Nvidia RTX 3080", "Nvidia Quadro RTX A5000", "Nvidia RTX 3070 Ti", "Nvidia Titan V", "Nvidia RTX Titan", "Nvidia RTX 2080 Ti", "Nvidia RTX 3070",
				"Nvidia RTX 3060 Ti", "Nvidia Titan Pascal", "Nvidia RTX 2080 SUPER", "Nvidia GTX 1080 Ti", "Nvidia RTX 2080", "Nvidia RTX 3060", "Nvidia Quadro RTX A4000", "Nvidia RTX 2070 SUPER", "Nvidia RTX 2070", "Nvidia RTX 2060 SUPER"
			};
			__result = list[new Random().Next(0, list.Count)];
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
