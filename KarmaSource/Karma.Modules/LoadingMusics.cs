using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.Core;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal class LoadingMusics
{
	private struct Decoded
	{
		public string Name;

		public float[] Samples;

		public int Channels;

		public int Rate;
	}

	public static List<AudioClip> Musics = new List<AudioClip>();

	private static readonly ConcurrentQueue<Decoded> _decoded = new ConcurrentQueue<Decoded>();

	private static readonly string[] AudioExts = new string[3] { ".wav", ".ogg", ".mp3" };

	private static bool _started;

	public static void Initialize()
	{
		if (_started)
		{
			return;
		}
		_started = true;
		Task.Run(() =>
		{
			bool flag = false;
			try
			{
				string[] files = Directory.GetFiles(Directories.LoadingScreen);
				foreach (string text in files)
				{
					if (Array.IndexOf(AudioExts, Path.GetExtension(text).ToLowerInvariant()) >= 0)
					{
						try
						{
							Enqueue(Path.GetFileNameWithoutExtension(text), DecodeAudio(text, out var channels, out var rate), channels, rate);
							flag = true;
						}
						catch (Exception ex)
						{
							MelonLogger.Warning("[Karma] loading music: couldn't read " + Path.GetFileName(text) + ": " + ex.Message);
						}
					}
				}
			}
			catch
			{
			}
			if (flag)
			{
				return;
			}
			try
			{
				using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Karma.Resources.LoadingMusic.wav");
				if (stream != null)
				{
					using MemoryStream memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
					Enqueue("Karma", DecodeWav(memoryStream.ToArray(), out var channels2, out var rate2), channels2, rate2);
				}
			}
			catch (Exception ex2)
			{
				MelonLogger.Warning("[Karma] loading music: built-in song failed: " + ex2.Message);
			}
			try
			{
				string[] files = Directory.GetFiles(Directories.Musics);
				foreach (string text2 in files)
				{
					if (Array.IndexOf(AudioExts, Path.GetExtension(text2).ToLowerInvariant()) >= 0)
					{
						try
						{
							Enqueue(Path.GetFileNameWithoutExtension(text2), DecodeAudio(text2, out var channels3, out var rate3), channels3, rate3);
						}
						catch (Exception ex3)
						{
							MelonLogger.Warning("[Karma] loading music: couldn't read " + Path.GetFileName(text2) + ": " + ex3.Message);
						}
					}
				}
			}
			catch
			{
			}
		});
	}

	private static void Enqueue(string name, float[] samples, int channels, int rate)
	{
		_decoded.Enqueue(new Decoded
		{
			Name = name,
			Samples = samples,
			Channels = channels,
			Rate = rate
		});
	}

	public static void Pump()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!_decoded.TryDequeue(out var result))
		{
			return;
		}
		try
		{
			int num = result.Samples.Length / result.Channels;
			AudioClip val = AudioClip.Create(result.Name, num, result.Channels, result.Rate, false);
			val.SetData(new Il2CppStructArray<float>(result.Samples), 0);
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			Musics.Add(val);
			MelonLogger.Msg($"[Karma] loading music: {result.Name} ({(float)num / (float)result.Rate:0}s)");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] loading music: couldn't create clip: " + ex.Message);
		}
	}

	public static AudioClip Random()
	{
		if (Musics.Count <= 0)
		{
			return null;
		}
		return Musics[new Random().Next(0, Musics.Count)];
	}

	public static void ShuffleMusic()
	{
		KarmaLoadingScreen.Reshuffle();
	}

	private static float[] DecodeAudio(string file, out int channels, out int rate)
	{
		string text = Path.GetExtension(file).ToLowerInvariant();
		return text switch
		{
			".wav" => DecodeWav(File.ReadAllBytes(file), out channels, out rate), 
			".ogg" => DecodeWithReader("NVorbis", "NVorbis.VorbisReader", file, out channels, out rate), 
			".mp3" => DecodeWithReader("NLayer", "NLayer.MpegFile", file, out channels, out rate), 
			_ => throw new NotSupportedException(text), 
		};
	}

	private static float[] DecodeWav(byte[] b, out int channels, out int rate)
	{
		if (b.Length < 44 || b[0] != 82 || b[1] != 73 || b[2] != 70 || b[3] != 70 || b[8] != 87 || b[9] != 65 || b[10] != 86 || b[11] != 69)
		{
			throw new InvalidDataException("not a WAV file");
		}
		int num = 12;
		int num2 = 0;
		int num3 = 0;
		int num4 = -1;
		int num5 = 0;
		channels = 0;
		rate = 0;
		while (num + 8 <= b.Length)
		{
			string text = Encoding.ASCII.GetString(b, num, 4);
			int num6 = BitConverter.ToInt32(b, num + 4);
			int num7 = num + 8;
			if (text == "fmt ")
			{
				num2 = BitConverter.ToUInt16(b, num7);
				channels = BitConverter.ToUInt16(b, num7 + 2);
				rate = BitConverter.ToInt32(b, num7 + 4);
				num3 = BitConverter.ToUInt16(b, num7 + 14);
				if (num2 == 65534 && num6 >= 26)
				{
					num2 = BitConverter.ToUInt16(b, num7 + 24);
				}
			}
			else if (text == "data")
			{
				num4 = num7;
				num5 = Math.Min((num6 < 0) ? int.MaxValue : num6, b.Length - num7);
				break;
			}
			num = num7 + num6 + (num6 & 1);
		}
		if (num4 < 0 || channels <= 0 || rate <= 0)
		{
			throw new InvalidDataException("WAV has no fmt/data chunk");
		}
		int num8 = num3 / 8;
		int num9 = num5 / num8;
		float[] array = new float[num9 - num9 % channels];
		int num10 = 0;
		int num11 = num4;
		while (num10 < array.Length)
		{
			switch (num3)
			{
			case 8:
				array[num10] = (float)(b[num11] - 128) / 128f;
				break;
			case 16:
				array[num10] = (float)BitConverter.ToInt16(b, num11) / 32768f;
				break;
			case 24:
				array[num10] = (float)(b[num11] | (b[num11 + 1] << 8) | ((sbyte)b[num11 + 2] << 16)) / 8388608f;
				break;
			case 32:
				array[num10] = ((num2 == 3) ? BitConverter.ToSingle(b, num11) : ((float)BitConverter.ToInt32(b, num11) / 2.1474836E+09f));
				break;
			default:
				throw new NotSupportedException(num3 + "-bit WAV");
			}
			num10++;
			num11 += num8;
		}
		return array;
	}

	private static float[] DecodeWithReader(string asmName, string typeName, string file, out int channels, out int rate)
	{
		Type type = null;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (assembly.GetName().Name == asmName)
			{
				type = assembly.GetType(typeName);
				break;
			}
		}
		if (type == null)
		{
			try
			{
				string text = Path.Combine(Environment.CurrentDirectory, "UserLibs", asmName + ".dll");
				if (File.Exists(text))
				{
					type = Assembly.LoadFrom(text).GetType(typeName);
				}
			}
			catch
			{
			}
		}
		if (type == null)
		{
			throw new NotSupportedException(asmName + ".dll isn't in UserLibs; use a .wav instead");
		}
		object obj2 = Activator.CreateInstance(type, file);
		try
		{
			channels = Convert.ToInt32(type.GetProperty("Channels").GetValue(obj2));
			rate = Convert.ToInt32(type.GetProperty("SampleRate").GetValue(obj2));
			MethodInfo method = type.GetMethod("ReadSamples", new Type[3]
			{
				typeof(float[]),
				typeof(int),
				typeof(int)
			});
			List<float> list = new List<float>(rate * channels * 120);
			float[] array = new float[rate * channels];
			while (true)
			{
				int num = Convert.ToInt32(method.Invoke(obj2, new object[3] { array, 0, array.Length }));
				if (num <= 0)
				{
					break;
				}
				for (int j = 0; j < num; j++)
				{
					list.Add(array[j]);
				}
			}
			float[] array2 = list.ToArray();
			return (array2.Length % channels == 0) ? array2 : array2[..(array2.Length - array2.Length % channels)];
		}
		finally
		{
			(obj2 as IDisposable)?.Dispose();
		}
	}
}
