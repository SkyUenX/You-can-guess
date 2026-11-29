using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using MelonLoader;

namespace Karma.Modules;

internal static class BadApple
{
	private static ChatboxClip _clip;

	private static bool _loadFailed;

	public static bool Playing
	{
		get
		{
			if (ChatboxVideo.Playing && ChatboxVideo.Clip == _clip)
			{
				return _clip != null;
			}
			return false;
		}
	}

	private static ChatboxClip Load()
	{
		if (_clip != null || _loadFailed)
		{
			return _clip;
		}
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Karma.Resources.badapple.bin");
			using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
			using MemoryStream memoryStream = new MemoryStream();
			gZipStream.CopyTo(memoryStream);
			byte[] array = memoryStream.ToArray();
			if (array.Length < 11 || Encoding.ASCII.GetString(array, 0, 4) != "BAPL")
			{
				throw new InvalidDataException("bad header");
			}
			ChatboxClip chatboxClip = new ChatboxClip
			{
				Name = "Bad Apple!!",
				Width = array[4],
				Height = array[5],
				Fps = array[6],
				Count = BitConverter.ToInt32(array, 7),
				DotsOnDark = true
			};
			if (chatboxClip.Width % 2 != 0 || chatboxClip.Height % 2 != 0 || array.Length < 11 + chatboxClip.Count * chatboxClip.FrameBytes)
			{
				throw new InvalidDataException("bad size");
			}
			chatboxClip.Bits = new byte[chatboxClip.Count * chatboxClip.FrameBytes];
			Buffer.BlockCopy(array, 11, chatboxClip.Bits, 0, chatboxClip.Bits.Length);
			_clip = chatboxClip;
		}
		catch (Exception ex)
		{
			_loadFailed = true;
			MelonLogger.Warning("[Karma] bad apple frames: " + ex.Message);
		}
		return _clip;
	}

	public static void Start()
	{
		ChatboxVideo.Play(Load());
	}

	public static void Stop()
	{
		if (Playing)
		{
			ChatboxVideo.Stop();
		}
	}
}
