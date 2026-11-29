using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Karma.Compat;
using UnityEngine;
using UnityEngine.Networking;

namespace Karma.Extensions;

internal static class Global
{
	public static byte[] RandomBytes(int kilobytes)
	{
		Random random = new Random();
		byte[] array = new byte[kilobytes * 1024];
		random.NextBytes(array);
		return array;
	}

	public static Object ToIl2CppObject(byte[] bytes)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		Il2CppStructArray<byte> val = new Il2CppStructArray<byte>((long)bytes.Length);
		for (int i = 0; i < bytes.Length; i++)
		{
			((Il2CppArrayBase<byte>)(object)val)[i] = bytes[i];
		}
		return new Object(((Il2CppObjectBase)new Object(((Il2CppObjectBase)val).Pointer)).Pointer);
	}

	public static byte[] Serialize(object obj)
	{
		if (obj != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, obj);
			return memoryStream.ToArray();
		}
		return null;
	}

	public static T FromIl2Cpp<T>(Object obj)
	{
		return Deserialize<T>(SerializeIl2Cpp(obj));
	}

	public static byte[] SerializeIl2Cpp(Object obj)
	{
		if (obj != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, obj);
			return Il2CppArrayBase<byte>.op_Implicit((Il2CppArrayBase<byte>)(object)memoryStream.ToArray());
		}
		return null;
	}

	public static T Deserialize<T>(byte[] bytes)
	{
		if (bytes == null)
		{
			return default;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream serializationStream = new MemoryStream(bytes);
		return (T)binaryFormatter.Deserialize(serializationStream);
	}

	public static T DeserializeIl2Cpp<T>(byte[] bytes)
	{
		if (bytes == null)
		{
			return default;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream serializationStream = new MemoryStream(Il2CppArrayBase<byte>.op_Implicit((Il2CppArrayBase<byte>)(object)Il2CppStructArray<byte>.op_Implicit(bytes)));
		return (T)binaryFormatter.Deserialize(serializationStream);
	}

	public static T ToIl2Cpp<T>(object obj)
	{
		return DeserializeIl2Cpp<T>(Serialize(obj));
	}

	public static string GetResourcePath(string resourceName)
	{
		return Assembly.GetExecutingAssembly().GetManifestResourceNames().Single((string String) => String.EndsWith(resourceName));
	}

	public static byte[] ReadAllBytes(this Stream stream)
	{
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	public static string ReadAllText(this Stream stream)
	{
		return Encoding.UTF8.GetString(stream.ReadAllBytes());
	}

	public static List<string> ReadAllLines(this Stream stream)
	{
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, 4096, leaveOpen: true);
		List<string> list = new List<string>();
		while (!streamReader.EndOfStream)
		{
			list.Add(streamReader.ReadLine());
		}
		return list;
	}

	public static Type GetTypeFromObfuscatedName(string obfuscatedName)
	{
		return AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly assembly) => assembly.GetTypes()).First((Type type) => type.GetCustomAttribute<ObfuscatedNameAttribute>() != null && type.GetCustomAttribute<ObfuscatedNameAttribute>().ObfuscatedName.Equals(obfuscatedName, StringComparison.InvariantCulture));
	}

	public static string ToByteString(this byte[] bytes)
	{
		return "[" + string.Join(", ", bytes) + "]";
	}

	internal static IPAddress ToIPAddress(this uint address)
	{
		return new IPAddress(new byte[4]
		{
			(byte)((address >> 24) & 0xFF),
			(byte)((address >> 16) & 0xFF),
			(byte)((address >> 8) & 0xFF),
			(byte)(address & 0xFF)
		});
	}

	public static bool IsNotPrivate(string ip)
	{
		int[] array = (from s in ip.Split(new string[1] { "." }, StringSplitOptions.RemoveEmptyEntries)
			select int.Parse(s)).ToArray();
		if (array[0] != 10 && (array[0] != 192 || array[1] != 168))
		{
			if (array[0] == 172 && array[1] >= 16)
			{
				return array[1] > 31;
			}
			return true;
		}
		return false;
	}

	public static string RandomZalgo(int length)
	{
		char[] array = " \u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u0369\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a\u033a".ToArray();
		string text = "";
		Random random = new Random(new Random().Next(length));
		for (int i = 0; i < length; i++)
		{
			text += array[random.Next(array.Length)];
		}
		return text;
	}

	public static string Colorize(string text)
	{
		return "<color=\u0001>" + text + "</color>";
	}

	public static string RandomDigits(int length)
	{
		char[] array = "0123456789".ToArray();
		string text = "";
		Random random = new Random(new Random().Next(length));
		for (int i = 0; i < length; i++)
		{
			text += array[random.Next(array.Length)];
		}
		return text;
	}

	public static string RandomAlphanumeric(int length)
	{
		char[] array = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToArray();
		string text = "";
		Random random = new Random(new Random().Next(length));
		for (int i = 0; i < length; i++)
		{
			text += array[random.Next(array.Length)];
		}
		return text;
	}

	public static int RandomNumber(int length)
	{
		char[] array = "0123456789".ToArray();
		string text = "";
		Random random = new Random(new Random().Next(length));
		for (int i = 0; i < length; i++)
		{
			text += array[random.Next(array.Length)];
		}
		return int.Parse(text);
	}

	public static string RandomString(int length)
	{
		char[] array = "abcdefghijklmnopqrstwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToArray();
		string text = "";
		Random random = new Random(new Random().Next(length));
		for (int i = 0; i < length; i++)
		{
			text += array[random.Next(array.Length)];
		}
		return text;
	}

	public static string RandomDigitsUnseeded(int length)
	{
		string text = "";
		for (int i = 0; i < length; i++)
		{
			text += new Random().Next(0, 9);
		}
		return text;
	}

	public static async Task<AudioClip> LoadClip(string path)
	{
		UnityWebRequest Request = UnityWebRequest.Get(path);
		Request.SendWebRequest();
		while (!Request.isDone)
		{
			await Task.Delay(5);
		}
		return WebRequestWWW.InternalCreateAudioClipUsingDH(Request.downloadHandler, Request.url, false, false, (AudioType)0);
	}
}
