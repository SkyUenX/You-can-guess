using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Karma.Core;

internal static class Perf
{
	private sealed class Stat
	{
		public long Calls;

		public long Ticks;

		public long MaxTicks;
	}

	private static readonly Dictionary<string, Stat> _stats = new Dictionary<string, Stat>();

	private static long _since = Stopwatch.GetTimestamp();

	private static long _frames;

	public static void Frame()
	{
		_frames++;
	}

	public static void Run(string name, Action job)
	{
		long timestamp = Stopwatch.GetTimestamp();
		try
		{
			job();
		}
		finally
		{
			Add(name, Stopwatch.GetTimestamp() - timestamp);
		}
	}

	public static void Add(string name, long ticks)
	{
		if (!_stats.TryGetValue(name, out var value))
		{
			value = (_stats[name] = new Stat());
		}
		value.Calls++;
		value.Ticks += ticks;
		if (ticks > value.MaxTicks)
		{
			value.MaxTicks = ticks;
		}
	}

	public static void Reset()
	{
		_stats.Clear();
		_frames = 0L;
		_since = Stopwatch.GetTimestamp();
	}

	public static object Snapshot()
	{
		double num = Math.Max(0.001, (double)(Stopwatch.GetTimestamp() - _since) / (double)Stopwatch.Frequency);
		double num2 = 1000.0 / (double)Stopwatch.Frequency;
		List<(string, double, double, double, long)> list = new List<(string, double, double, double, long)>();
		double num3 = 0.0;
		foreach (KeyValuePair<string, Stat> stat in _stats)
		{
			Stat value = stat.Value;
			double num4 = (double)value.Ticks * num2 / num;
			num3 += num4;
			list.Add((stat.Key, num4, (value.Calls > 0) ? ((double)value.Ticks * num2 / (double)value.Calls) : 0.0, (double)value.MaxTicks * num2, value.Calls));
		}
		list.Sort(((string name, double perSec, double avg, double max, long calls) a, (string name, double perSec, double avg, double max, long calls) b) => b.perSec.CompareTo(a.perSec));
		List<object> list2 = new List<object>();
		foreach (var item in list)
		{
			list2.Add(new
			{
				job = item.Item1,
				ms_per_sec = Math.Round(item.Item2, 3),
				avg_ms = Math.Round(item.Item3, 4),
				max_ms = Math.Round(item.Item4, 3),
				calls = item.Item5
			});
		}
		return new
		{
			window_s = Math.Round(num, 1),
			fps = Math.Round((double)_frames / num, 1),
			karma_ms_per_sec = Math.Round(num3, 3),
			karma_ms_per_frame = ((_frames > 0) ? Math.Round(num3 * num / (double)_frames, 4) : 0.0),
			jobs = list2
		};
	}
}
