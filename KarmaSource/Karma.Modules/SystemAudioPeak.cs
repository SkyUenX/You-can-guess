using System;
using System.Runtime.InteropServices;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal static class SystemAudioPeak
{
	[ComImport]
	[Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
	private class MMDeviceEnumerator
	{
	}

	[ComImport]
	[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMMDeviceEnumerator
	{
		int NotUsed1();

		int GetDefaultAudioEndpoint(int dataFlow, int role, out IntPtr device);
	}

	[ComImport]
	[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMMDevice
	{
		int Activate(ref Guid iid, uint ctx, IntPtr parms, out IntPtr iface);
	}

	[ComImport]
	[Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IAudioMeterInformation
	{
		int GetPeakValue(out float peak);
	}

	private static IntPtr _meter;

	private static bool _failed;

	private static float _nextRetry;

	private static readonly Guid IID_IAudioMeterInformation = new Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064");

	private static IAudioMeterInformation _meterObj;

	private static int _lastFrame = -1;

	private static float _lastLevel;

	[DllImport("ole32.dll")]
	private static extern int CoCreateInstance(ref Guid clsid, IntPtr outer, uint ctx, ref Guid iid, out IntPtr obj);

	public static float GetLevel()
	{
		int frameCount = Time.frameCount;
		if (frameCount == _lastFrame)
		{
			return _lastLevel;
		}
		_lastFrame = frameCount;
		if (_failed && Time.unscaledTime < _nextRetry)
		{
			return _lastLevel = 0f;
		}
		try
		{
			if (_meter == IntPtr.Zero)
			{
				if (((IMMDeviceEnumerator)new MMDeviceEnumerator()).GetDefaultAudioEndpoint(0, 1, out var device) != 0 || device == IntPtr.Zero)
				{
					Fail();
					return _lastLevel = 0f;
				}
				IMMDevice iMMDevice = (IMMDevice)Marshal.GetObjectForIUnknown(device);
				Marshal.Release(device);
				Guid iid = IID_IAudioMeterInformation;
				if (iMMDevice.Activate(ref iid, 23u, IntPtr.Zero, out _meter) != 0 || _meter == IntPtr.Zero)
				{
					Fail();
					return _lastLevel = 0f;
				}
				_meterObj = (IAudioMeterInformation)Marshal.GetObjectForIUnknown(_meter);
				MelonLogger.Msg("[Karma] watermark: system audio meter connected");
			}
			if (_meterObj == null)
			{
				_meterObj = (IAudioMeterInformation)Marshal.GetObjectForIUnknown(_meter);
			}
			if (_meterObj.GetPeakValue(out var peak) != 0)
			{
				return _lastLevel = 0f;
			}
			return _lastLevel = peak;
		}
		catch
		{
			Fail();
			return _lastLevel = 0f;
		}
	}

	private static void Fail()
	{
		_failed = true;
		_nextRetry = Time.unscaledTime + 30f;
		_meter = IntPtr.Zero;
		_meterObj = null;
	}

	public static void Release()
	{
		_meterObj = null;
		if (_meter != IntPtr.Zero)
		{
			try
			{
				Marshal.Release(_meter);
			}
			catch
			{
			}
			_meter = IntPtr.Zero;
		}
	}
}
