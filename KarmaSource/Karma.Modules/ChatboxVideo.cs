using System.Collections.Generic;
using System.Text;
using Karma.Console;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal static class ChatboxVideo
{
	public static bool Loop;

	public static bool Invert = true;

	public static float SendRate = 2f;

	private static float _start;

	private static float _nextSend;

	private static int _lastFrame = -1;

	private static volatile ChatboxClip _pending;

	private const string Quad = "\u3000▘▝▀▖▌▞▛▗▚▐▜▄▙▟█";

	public static ChatboxClip Clip { get; private set; }

	public static bool Playing { get; private set; }

	public static void PlayFromAnyThread(ChatboxClip clip)
	{
		_pending = clip;
	}

	public static void Play(ChatboxClip clip)
	{
		if (clip != null && clip.Count != 0)
		{
			Clip = clip;
			Playing = true;
			_start = Time.realtimeSinceStartup;
			_nextSend = 0f;
			_lastFrame = -1;
			MelonLogger.Msg($"[Karma] chatbox video: {clip.Name} ({clip.Count} frames, {clip.Length:0}s, {SendRate:0.#} msg/s)");
			VRConsole.Log("Chatbox video: " + clip.Name);
		}
	}

	public static void Stop()
	{
		Playing = false;
	}

	public static void Tick()
	{
		YouTubeChatbox.Pump();
		ChatboxClip pending = _pending;
		if (pending != null)
		{
			_pending = null;
			Play(pending);
		}
		if (!Playing || Clip == null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < _nextSend)
		{
			return;
		}
		_nextSend = realtimeSinceStartup + 1f / Mathf.Clamp(SendRate, 0.2f, 15f);
		int num = (int)((realtimeSinceStartup - _start) * (float)Clip.Fps);
		if (num >= Clip.Count)
		{
			if (!Loop)
			{
				Playing = false;
				return;
			}
			_start = realtimeSinceStartup;
			num = 0;
		}
		if (num != _lastFrame && MediaChatbox.Send(Frame(Clip, num)))
		{
			_lastFrame = num;
		}
	}

	public static string Frame(ChatboxClip clip, int n)
	{
		int width = clip.Width;
		int num = width / 2;
		int num2 = clip.Height / 2;
		int num3 = n * clip.FrameBytes;
		bool flag = !clip.DotsOnDark ^ Invert;
		StringBuilder stringBuilder = new StringBuilder(num * num2 + num2);
		for (int i = 0; i < num2; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('\n');
			}
			for (int j = 0; j < num; j++)
			{
				int num4 = 0;
				for (int k = 0; k < 4; k++)
				{
					int num5 = (i * 2 + (k >> 1)) * width + j * 2 + (k & 1);
					if (((clip.Bits[num3 + (num5 >> 3)] >> (num5 & 7)) & 1) != 0 == flag)
					{
						num4 |= 1 << k;
					}
				}
				stringBuilder.Append("\u3000▘▝▀▖▌▞▛▗▚▐▜▄▙▟█"[num4]);
			}
		}
		return stringBuilder.ToString();
	}

	public static byte[] Dither(List<byte[]> frames, int w, int h)
	{
		int num = (w * h + 7) / 8;
		byte[] array = new byte[frames.Count * num];
		float[] array2 = new float[w * h];
		for (int i = 0; i < frames.Count; i++)
		{
			byte[] array3 = frames[i];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = (int)array3[j];
			}
			int num2 = i * num;
			for (int k = 0; k < h; k++)
			{
				for (int l = 0; l < w; l++)
				{
					int num3 = k * w + l;
					float num4 = array2[num3];
					bool flag = num4 >= 128f;
					if (flag)
					{
						array[num2 + (num3 >> 3)] |= (byte)(1 << (num3 & 7));
					}
					float num5 = num4 - (flag ? 255f : 0f);
					if (l + 1 < w)
					{
						array2[num3 + 1] += num5 * 7f / 16f;
					}
					if (k + 1 < h)
					{
						if (l > 0)
						{
							array2[num3 + w - 1] += num5 * 3f / 16f;
						}
						array2[num3 + w] += num5 * 5f / 16f;
						if (l + 1 < w)
						{
							array2[num3 + w + 1] += num5 * 1f / 16f;
						}
					}
				}
			}
		}
		return array;
	}
}
