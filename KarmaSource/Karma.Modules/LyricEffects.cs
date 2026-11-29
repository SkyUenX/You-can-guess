using System;
using System.Text;

namespace Karma.Modules;

internal static class LyricEffects
{
	private static int _scrollOffset;

	private static int _typewriterPos;

	private static string _lastBaseLine;

	private static int _phase;

	internal static void ResetState()
	{
		_scrollOffset = 0;
		_typewriterPos = 0;
		_phase = 0;
		_lastBaseLine = null;
	}

	internal static void Tick(string baseLine)
	{
		if (baseLine != _lastBaseLine)
		{
			_lastBaseLine = baseLine;
			_scrollOffset = 0;
			_typewriterPos = 0;
		}
		_phase++;
	}

	internal static bool NeedsAnimationTick(string effect)
	{
		if (!string.IsNullOrEmpty(effect))
		{
			return !effect.Equals("None", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static string Apply(string line, string effect, string prefix, int maxLen = 144)
	{
		if (string.IsNullOrEmpty(line))
		{
			return Truncate(prefix, maxLen);
		}
		return (effect ?? "").ToLowerInvariant() switch
		{
			"scroll" => ApplyScroll(line, prefix, maxLen), 
			"typewriter" => ApplyTypewriter(line, prefix, maxLen), 
			"karaoke" => ApplyKaraoke(line, prefix, maxLen), 
			"wave" => ApplyWave(line, prefix, maxLen), 
			_ => Truncate(prefix + " " + line, maxLen), 
		};
	}

	private static string ApplyScroll(string line, string prefix, int maxLen)
	{
		string text = prefix + " ";
		int num = maxLen - text.Length;
		if (num <= 0)
		{
			return Truncate(text, maxLen);
		}
		if (line.Length <= num)
		{
			_scrollOffset = 0;
			return Truncate(text + line, maxLen);
		}
		string text2 = line + "  ✦  " + line;
		int num2 = line.Length + 5;
		int num3 = _scrollOffset % num2;
		int num4 = Math.Min(num, text2.Length - num3);
		if (num4 <= 0)
		{
			_scrollOffset = 0;
			num4 = Math.Min(num, text2.Length);
			num3 = 0;
		}
		string text3 = text2.Substring(num3, num4);
		_scrollOffset += 2;
		return Truncate(text + text3, maxLen);
	}

	private static string ApplyTypewriter(string line, string prefix, int maxLen)
	{
		string text = prefix + " ";
		_typewriterPos = Math.Min(_typewriterPos + 3, line.Length);
		string text2 = line.Substring(0, _typewriterPos);
		if (_typewriterPos < line.Length)
		{
			text2 += "▌";
		}
		return Truncate(text + text2, maxLen);
	}

	private static string ApplyKaraoke(string line, string prefix, int maxLen)
	{
		string text = prefix + " ";
		string[] array = line.Split(' ');
		if (array.Length == 0)
		{
			return Truncate(text + line, maxLen);
		}
		int num = _phase / 2 % array.Length;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(' ');
			}
			if (i == num)
			{
				stringBuilder.Append('【').Append(array[i]).Append('】');
			}
			else
			{
				stringBuilder.Append(array[i]);
			}
		}
		return Truncate(text + stringBuilder.ToString(), maxLen);
	}

	private static string ApplyWave(string line, string prefix, int maxLen)
	{
		string text = prefix + " ";
		StringBuilder stringBuilder = new StringBuilder(line.Length);
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			if (c == ' ')
			{
				stringBuilder.Append(' ');
				continue;
			}
			int num = Math.Abs((_phase * 2 + i) % (line.Length + 4) - i);
			stringBuilder.Append((num < 3) ? char.ToUpperInvariant(c) : char.ToLowerInvariant(c));
		}
		return Truncate(text + stringBuilder.ToString(), maxLen);
	}

	internal static string AddDecorators(string message, int maxLen = 144)
	{
		string text = "♪ " + message + " ♪";
		if (text.Length > maxLen)
		{
			return message;
		}
		return text;
	}

	internal static string Bar(float progress)
	{
		progress = Math.Max(0f, Math.Min(1f, progress));
		int num = (int)(progress * 10f);
		return new string('▰', num) + new string('▱', 10 - num);
	}

	internal static string AddProgressBar(string message, float progress, int maxLen = 144)
	{
		progress = Math.Max(0f, Math.Min(1f, progress));
		int num = (int)(progress * 10f);
		string text = new string('▰', num) + new string('▱', 10 - num);
		string text2 = message + " " + text;
		if (text2.Length > maxLen)
		{
			return message;
		}
		return text2;
	}

	internal static string AddSpinner(string message, int maxLen = 144)
	{
		char[] array = new char[4] { '♪', '♫', '♬', '♩' };
		char c = array[_phase % array.Length];
		string text = message + " " + c;
		if (text.Length > maxLen)
		{
			return message;
		}
		return text;
	}

	private static string Truncate(string text, int maxLen)
	{
		if (text.Length > maxLen)
		{
			return text.Substring(0, maxLen);
		}
		return text;
	}
}
