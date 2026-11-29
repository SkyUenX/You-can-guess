using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MelonLoader;

namespace Karma.Core;

internal static class Ripping
{
	internal static readonly Dictionary<string, string> AssetCache = new Dictionary<string, string>();

	internal static string PendingWearId;

	internal static string PendingWearPath;

	internal static string PendingWearName;

	private static string RipsDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "rips");

	private static string VrcCacheDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "..", "LocalLow", "VRChat", "VRChat", "Cache-WindowsPlayer");

	internal static string Source(string avatarId)
	{
		if (AssetCache.TryGetValue(avatarId, out var value) && !string.IsNullOrEmpty(value) && File.Exists(value))
		{
			return value;
		}
		try
		{
			string text = Path.Combine(RipsDir, avatarId + ".vrca");
			if (File.Exists(text))
			{
				AssetCache[avatarId] = text;
				return text;
			}
		}
		catch
		{
		}
		return null;
	}

	internal static void AddToCache(string id, string url)
	{
		if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(url))
		{
			AssetCache.TryAdd(id, url);
		}
	}

	internal static string FindInUnityCache()
	{
		try
		{
			if (!Directory.Exists(VrcCacheDir))
			{
				return null;
			}
			DateTime cutoff = DateTime.UtcNow.AddMinutes(-10.0);
			return (from f in Directory.GetFiles(VrcCacheDir, "__data", SearchOption.AllDirectories).Where((string f) =>
				{
					try
					{
						FileInfo fileInfo = new FileInfo(f);
						return fileInfo.Length > 2000000 && fileInfo.LastAccessTimeUtc >= cutoff && IsUnityBundle(f);
					}
					catch
					{
						return false;
					}
				})
				orderby new FileInfo(f).LastAccessTimeUtc descending
				select f).FirstOrDefault();
		}
		catch
		{
			return null;
		}
	}

	internal static string SaveBundle(string avatarId, string avatarName, string sourcePath)
	{
		try
		{
			Directory.CreateDirectory(RipsDir);
			string text = Clean(avatarName ?? avatarId);
			string text2 = Path.Combine(RipsDir, text + ".vrca");
			File.Copy(sourcePath, text2, overwrite: true);
			AssetCache[avatarId] = text2;
			MelonLogger.Msg("[Karma] VRCA saved: " + text2);
			return text2;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] SaveBundle failed: " + ex.Message);
			return null;
		}
	}

	private static bool IsUnityBundle(string path)
	{
		try
		{
			byte[] array = new byte[8];
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			if (fileStream.Read(array, 0, 8) < 7)
			{
				return false;
			}
			string text = Encoding.ASCII.GetString(array, 0, 7);
			return text == "UnityFS" || text == "UnityRa" || text == "UnityWe";
		}
		catch
		{
			return false;
		}
	}

	private static string Clean(string name)
	{
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			name = name.Replace(oldChar, '_');
		}
		return name.Trim();
	}
}
