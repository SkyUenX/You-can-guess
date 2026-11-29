using System.Collections.Generic;
using UnityEngine;

namespace Karma.Modules;

internal static class NetActivity
{
	internal sealed class Info
	{
		public float LastAny;

		public float LastMove;

		public float Interval;

		public float Baseline;

		public int Moves;
	}

	public enum State
	{
		Unknown,
		Good,
		Slow,
		Lagging,
		Crashed
	}

	public const byte Movement = 12;

	private static readonly Dictionary<int, Info> _players = new Dictionary<int, Info>();

	public const float CrashedAfter = 3f;

	public static void Seen(int actor, byte code)
	{
		if (actor <= 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!_players.TryGetValue(actor, out var value))
		{
			value = (_players[actor] = new Info());
		}
		value.LastAny = realtimeSinceStartup;
		if (code != 12)
		{
			return;
		}
		if (value.Moves > 0)
		{
			float num = realtimeSinceStartup - value.LastMove;
			if (num < 1f)
			{
				value.Interval = ((value.Interval <= 0f) ? num : Mathf.Lerp(value.Interval, num, 0.2f));
			}
			float num2 = Rate(value);
			value.Baseline = ((num2 > value.Baseline) ? num2 : Mathf.Max(num2, value.Baseline - 0.2f * num));
		}
		value.LastMove = realtimeSinceStartup;
		value.Moves++;
	}

	public static Info Get(int actor)
	{
		if (!_players.TryGetValue(actor, out var value))
		{
			return null;
		}
		return value;
	}

	public static void Forget(int actor)
	{
		_players.Remove(actor);
	}

	public static void Clear()
	{
		_players.Clear();
	}

	public static float Silence(Info info)
	{
		return Time.realtimeSinceStartup - ((info.Moves > 1) ? info.LastMove : info.LastAny);
	}

	public static State Status(Info info)
	{
		if (info == null)
		{
			return State.Unknown;
		}
		if (Crashed(info))
		{
			return State.Crashed;
		}
		if (info.Moves < 10 || info.Baseline <= 0f)
		{
			return State.Good;
		}
		float num = Silence(info);
		if (num > Mathf.Max(0.5f, info.Interval * 5f))
		{
			return State.Lagging;
		}
		float num2 = 1f / Mathf.Max(info.Interval, num);
		if (num2 < info.Baseline * 0.5f)
		{
			return State.Lagging;
		}
		if (num2 < info.Baseline * 0.8f)
		{
			return State.Slow;
		}
		return State.Good;
	}

	public static bool Lagging(Info info)
	{
		return Status(info) == State.Lagging;
	}

	public static bool Crashed(Info info)
	{
		if (info == null)
		{
			return false;
		}
		if (Time.realtimeSinceStartup - info.LastAny >= 3f)
		{
			return Silence(info) >= 3f;
		}
		return false;
	}

	public static float Rate(Info info)
	{
		if (info == null || !(info.Interval > 0f))
		{
			return 0f;
		}
		return 1f / info.Interval;
	}
}
