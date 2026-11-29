using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Text;
using System.Threading;
using MelonLoader;

namespace Karma.Core;

internal static class BlackBox
{
	private const int SlotSize = 64;

	private const int Slots = 64;

	private const int CurrentAt = 64;

	private const int SeqAt = 128;

	private const int RingAt = 256;

	private const int FileSize = 4352;

	private const string Idle = "-";

	private static MemoryMappedFile _mmf;

	private static MemoryMappedViewAccessor _view;

	private unsafe static byte* _p;

	private static long _seq;

	private static int _mainThread;

	private static readonly Stack<string> _stack = new Stack<string>();

	private static readonly Stopwatch _clock = Stopwatch.StartNew();

	public static bool Trace;

	public static string PreviousRun { get; private set; }

	public static bool PreviousRunCrashedInKarma { get; private set; }

	public static string Current
	{
		get
		{
			if (Thread.CurrentThread.ManagedThreadId == _mainThread)
			{
				if (_stack.Count <= 0)
				{
					return "-";
				}
				return _stack.Peek();
			}
			return "(off main thread)";
		}
	}

	public unsafe static void Initialize()
	{
		if (_p != null)
		{
			return;
		}
		try
		{
			_mainThread = Thread.CurrentThread.ManagedThreadId;
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma");
			Directory.CreateDirectory(text);
			string path = Path.Combine(text, "blackbox.bin");
			ReadPrevious(path);
			FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
			fileStream.SetLength(4352L);
			_mmf = MemoryMappedFile.CreateFromFile(fileStream, null, 4352L, MemoryMappedFileAccess.ReadWrite, HandleInheritability.None, leaveOpen: false);
			_view = _mmf.CreateViewAccessor(0L, 4352L, MemoryMappedFileAccess.ReadWrite);
			byte* pointer = null;
			_view.SafeMemoryMappedViewHandle.AcquirePointer(ref pointer);
			_p = pointer;
			Put(0, 64, "KARMA-BLACKBOX started " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			Put(64, 64, "-");
			if (PreviousRunCrashedInKarma)
			{
				MelonLogger.Warning("[Karma] black box: " + PreviousRun.Replace("\n", "\n    "));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] black box off: " + ex.Message);
		}
	}

	public unsafe static void Enter(string step)
	{
		if (_p != null && Thread.CurrentThread.ManagedThreadId == _mainThread)
		{
			_stack.Push(step);
			Put(64, 64, step);
			if (Trace)
			{
				Log("> ", step);
			}
		}
	}

	public unsafe static void FrameStart()
	{
		if (_p != null && _stack.Count != 0)
		{
			_stack.Clear();
			Put(64, 64, "-");
		}
	}

	public unsafe static void Exit()
	{
		if (_p != null && Thread.CurrentThread.ManagedThreadId == _mainThread && _stack.Count != 0)
		{
			_stack.Pop();
			Put(64, 64, (_stack.Count > 0) ? _stack.Peek() : "-");
		}
	}

	private unsafe static void Log(string kind, string step)
	{
		long num = ++_seq;
		((long*)_p)[16] = num;
		int at = 256 + (int)(num % 64) * 64;
		string s = _clock.Elapsed.TotalSeconds.ToString("0.000") + " " + kind + step;
		Put(at, 64, s);
	}

	private unsafe static void Put(int at, int size, string s)
	{
		int num = Math.Min(s.Length, size - 1);
		byte* ptr = _p + at;
		for (int i = 0; i < num; i++)
		{
			char c = s[i];
			ptr[i] = (byte)((c < '\u0080') ? ((byte)c) : 63);
		}
		for (int j = num; j < size; j++)
		{
			ptr[j] = 0;
		}
	}

	private static string Get(byte[] b, int at, int size)
	{
		int i;
		for (i = at; i < at + size && b[i] != 0; i++)
		{
		}
		return Encoding.ASCII.GetString(b, at, i - at);
	}

	private static void ReadPrevious(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return;
			}
			byte[] array = File.ReadAllBytes(path);
			if (array.Length < 4352)
			{
				return;
			}
			string value = Get(array, 0, 64);
			string text = Get(array, 64, 64);
			long num = BitConverter.ToInt64(array, 128);
			StringBuilder stringBuilder = new StringBuilder();
			PreviousRunCrashedInKarma = text.Length > 0 && text != "-";
			stringBuilder.Append(PreviousRunCrashedInKarma ? ("previous run ended INSIDE '" + text + "' (crash in Karma code, or in game code Karma called)") : "previous run ended with Karma idle (if it crashed, it was outside Karma's own steps)");
			stringBuilder.Append(" [").Append(value).Append("]\nlast steps, oldest first:");
			int num2 = (int)Math.Min(num, 64L);
			for (long num3 = num - num2 + 1; num3 <= num; num3++)
			{
				string text2 = Get(array, 256 + (int)(num3 % 64) * 64, 64);
				if (text2.Length > 0)
				{
					stringBuilder.Append('\n').Append(text2);
				}
			}
			PreviousRun = stringBuilder.ToString();
		}
		catch
		{
		}
	}
}
