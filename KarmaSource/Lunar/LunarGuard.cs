using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Lunar;

public sealed class LunarGuard : IDisposable
{
	private static class Native
	{
		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr start(string appId, string secret);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void stop(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void host(IntPtr g, string url);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int init(IntPtr g, string? version);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int signup(IntPtr g, string key);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int license(IntPtr g, string key);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int heartbeat(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int variable(IntPtr g, string name, byte[] buf, int cap);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int run(IntPtr g, string name, string input, byte[] buf, int cap);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int guard(IntPtr g, byte[] buf, int cap);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int fetch(IntPtr g, string name, string path);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int load(IntPtr g, string name, byte[]? buf, int cap);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int note(IntPtr g, string message, string type);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int phrase(IntPtr g, string name, byte[] buf, int cap, string? guardValue);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int put_value(IntPtr g, string key, string value);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int get_value(IntPtr g, string key, byte[] buf, int cap);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int gate(IntPtr g, int min);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int ban(IntPtr g, string? reason);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr hwid(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr user(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr rank(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int level(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr session(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr discord_id(IntPtr g);

		[DllImport("LunarGuard.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr fault(IntPtr g);

		public static string s(IntPtr p)
		{
			string text;
			if (!(p == IntPtr.Zero))
			{
				text = Marshal.PtrToStringAnsi(p);
				if (text == null)
				{
					return "";
				}
			}
			else
			{
				text = "";
			}
			return text;
		}
	}

	private const string Dll = "LunarGuard.dll";

	private IntPtr handle;

	public string Hwid => Native.s(Native.hwid(handle));

	public string Username => Native.s(Native.user(handle));

	public string RankName => Native.s(Native.rank(handle));

	public int RankLevel => Native.level(handle);

	public string SessionId => Native.s(Native.session(handle));

	public string DiscordId => Native.s(Native.discord_id(handle));

	public string LastError => Native.s(Native.fault(handle));

	public LunarGuard(string appId, string secret, string? host = null)
	{
		handle = Native.start(appId, secret);
		if (handle == IntPtr.Zero)
		{
			throw new InvalidOperationException("Could not open LunarGuard");
		}
		if (!string.IsNullOrWhiteSpace(host))
		{
			Native.host(handle, host);
		}
	}

	public bool Init(string? version = null)
	{
		return Native.init(handle, version) != 0;
	}

	public bool Register(string key)
	{
		return Native.signup(handle, key) != 0;
	}

	public bool License(string key)
	{
		return Native.license(handle, key) != 0;
	}

	public bool Heartbeat()
	{
		return Native.heartbeat(handle) != 0;
	}

	public string? GetVariable(string name)
	{
		byte[] array = NewBuf();
		if (Native.variable(handle, name, array, array.Length) != 0)
		{
			return Read(array);
		}
		return null;
	}

	public string? Guard()
	{
		byte[] array = NewBuf();
		if (Native.guard(handle, array, array.Length) != 0)
		{
			return Read(array);
		}
		return null;
	}

	public string? Run(string name, string? input = null)
	{
		byte[] array = NewBuf();
		if (Native.run(handle, name, input ?? "", array, array.Length) != 0)
		{
			return Read(array);
		}
		return null;
	}

	private static byte[] NewBuf()
	{
		return new byte[32768];
	}

	private static string Read(byte[] buffer)
	{
		int num = Array.IndexOf(buffer, (byte)0);
		return Encoding.UTF8.GetString(buffer, 0, (num < 0) ? buffer.Length : num);
	}

	public byte[]? Download(string name)
	{
		int num = Native.load(handle, name, null, 0);
		if (num < 0)
		{
			return null;
		}
		byte[] array = new byte[num];
		if (Native.load(handle, name, array, array.Length) >= 0)
		{
			return array;
		}
		return null;
	}

	public bool DownloadFile(string name, string path)
	{
		return Native.fetch(handle, name, path) != 0;
	}

	public bool Log(string message, string type = "client")
	{
		return Native.note(handle, message, type) != 0;
	}

	public string? GetString(string name, string? guard = null)
	{
		byte[] array = NewBuf();
		if (Native.phrase(handle, name, array, array.Length, guard) != 0)
		{
			return Read(array);
		}
		return null;
	}

	public bool Put(string key, string value)
	{
		return Native.put_value(handle, key, value) != 0;
	}

	public string? Get(string key)
	{
		byte[] array = NewBuf();
		if (Native.get_value(handle, key, array, array.Length) != 0)
		{
			return Read(array);
		}
		return null;
	}

	public bool Rank(int min)
	{
		return Native.gate(handle, min) != 0;
	}

	public bool Ban(string? reason = null)
	{
		return Native.ban(handle, reason) != 0;
	}

	public void Dispose()
	{
		if (handle != IntPtr.Zero)
		{
			Native.stop(handle);
		}
		handle = IntPtr.Zero;
	}
}
