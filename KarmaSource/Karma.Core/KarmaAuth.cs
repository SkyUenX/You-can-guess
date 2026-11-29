using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Lunar;
using MelonLoader;

namespace Karma.Core;

internal static class KarmaAuth
{
	private const string AppId = "cmvu7mhjz0003558mxu01c0w5";

	private const string Secret = "fc6fe93fcee8692ec8ca10890348253916ca16f256e6ecaf";

	private const string Version = "1.0.0";

	private static LunarGuard _guard;

	private static Thread _heartbeatThread;

	private static volatile bool _running;

	public static volatile bool Revoked;

	private static bool _nativeReady;

	public static bool Authenticated { get; private set; }

	public static string Username => _guard?.Username ?? "";

	public static string RankName => _guard?.RankName ?? "";

	public static int RankLevel
	{
		get
		{
			if (_guard == null)
			{
				return 0;
			}
			return _guard.RankLevel;
		}
	}

	public static DateTime LoginUtc { get; private set; }

	public static DateTime? ExpiryUtc { get; private set; }

	public static bool IsLifetime { get; private set; }

	public static string ExpiryRaw { get; private set; } = "";

	private static string KeyPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "license.key");

	private static string OkPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "lastok");

	public static string GameHash { get; private set; } = "";

	[DllImport("kernel32", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetModuleHandleA(string name);

	[DllImport("kernel32", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetProcAddress(IntPtr mod, string proc);

	internal static bool IsWine()
	{
		try
		{
			IntPtr moduleHandleA = GetModuleHandleA("ntdll.dll");
			return moduleHandleA != IntPtr.Zero && GetProcAddress(moduleHandleA, "wine_get_version") != IntPtr.Zero;
		}
		catch
		{
			return false;
		}
	}

	private static void TryReadExpiry()
	{
		try
		{
			if (IsLifetimeWord(RankName))
			{
				IsLifetime = true;
				ExpiryRaw = RankName;
				return;
			}
			string[] array = new string[10] { "expiry", "expires", "expiration", "subscription", "sub", "plan", "tier", "type", "duration", "key_expiry" };
			foreach (string text in array)
			{
				string text2 = _guard?.GetVariable(text);
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = _guard?.Get(text);
				}
				if (string.IsNullOrWhiteSpace(text2))
				{
					continue;
				}
				text2 = text2.Trim();
				if (string.IsNullOrEmpty(ExpiryRaw))
				{
					ExpiryRaw = text2;
				}
				if (IsLifetimeWord(text2))
				{
					IsLifetime = true;
					break;
				}
				if (long.TryParse(text2, out var result))
				{
					if (result > 100000000000L)
					{
						result /= 1000;
					}
					try
					{
						DateTime utcDateTime = DateTimeOffset.FromUnixTimeSeconds(result).UtcDateTime;
						if (utcDateTime > DateTime.UtcNow.AddYears(30))
						{
							IsLifetime = true;
						}
						else
						{
							ExpiryUtc = utcDateTime;
						}
						break;
					}
					catch
					{
					}
				}
				if (DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result2))
				{
					if (result2 > DateTime.UtcNow.AddYears(30))
					{
						IsLifetime = true;
					}
					else
					{
						ExpiryUtc = result2;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	private static void DumpAuthVars()
	{
		try
		{
			string[] array = new string[14]
			{
				"expiry", "expires", "expiration", "subscription", "subscriptions", "sub", "plan", "tier", "type", "duration",
				"key_expiry", "lifetime", "level", "role"
			};
			StringBuilder stringBuilder = new StringBuilder();
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = null;
				try
				{
					text2 = _guard?.GetVariable(text);
				}
				catch
				{
				}
				if (string.IsNullOrWhiteSpace(text2))
				{
					try
					{
						text2 = _guard?.Get(text);
					}
					catch
					{
					}
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					stringBuilder.Append(text).Append('=').Append(text2.Trim())
						.Append("  ");
				}
			}
			MelonLogger.Msg("[Karma] auth vars: " + ((stringBuilder.Length > 0) ? stringBuilder.ToString() : "(none exposed by backend)") + $"| rank={RankName} lvl={RankLevel} lifetime={IsLifetime} expiry={ExpiryUtc?.ToString("u") ?? "?"} raw={ExpiryRaw}");
		}
		catch
		{
		}
	}

	private static bool IsLifetimeWord(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return false;
		}
		s = s.ToLowerInvariant();
		if (!s.Contains("lifetime") && !s.Contains("permanent") && !s.Contains("perm") && !s.Contains("forever") && !s.Contains("unlimited"))
		{
			return s.Contains("never");
		}
		return true;
	}

	public static string LicenseLine()
	{
		if (!Authenticated)
		{
			return "not authenticated";
		}
		if (IsLifetime)
		{
			return "LIFETIME ∞";
		}
		if (ExpiryUtc.HasValue)
		{
			TimeSpan timeSpan = ExpiryUtc.Value - DateTime.UtcNow;
			if (timeSpan.TotalSeconds <= 0.0)
			{
				return "license EXPIRED";
			}
			if (!(timeSpan.TotalDays >= 1.0))
			{
				return $"{timeSpan.Hours}h {timeSpan.Minutes}m left";
			}
			return $"{(int)timeSpan.TotalDays}d {timeSpan.Hours}h left";
		}
		if (!string.IsNullOrWhiteSpace(Config.LicenseLabel))
		{
			return Config.LicenseLabel;
		}
		TimeSpan timeSpan2 = DateTime.UtcNow - LoginUtc;
		return $"session {(int)timeSpan2.TotalHours:00}:{timeSpan2.Minutes:00}:{timeSpan2.Seconds:00}";
	}

	public static bool CanOptimistic()
	{
		try
		{
			if (!File.Exists(KeyPath) || !File.Exists(OkPath))
			{
				return false;
			}
			if (long.TryParse(File.ReadAllText(OkPath).Trim(), out var result))
			{
				TimeSpan timeSpan = DateTime.UtcNow - new DateTime(result, DateTimeKind.Utc);
				return timeSpan.TotalDays >= 0.0 && timeSpan.TotalDays < 7.0;
			}
		}
		catch
		{
		}
		return false;
	}

	private static void MarkOk()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(OkPath));
			File.WriteAllText(OkPath, DateTime.UtcNow.Ticks.ToString());
		}
		catch
		{
		}
	}

	public static bool Connect()
	{
		try
		{
			EnsureNativeGuard();
			_guard = new LunarGuard("cmvu7mhjz0003558mxu01c0w5", "fc6fe93fcee8692ec8ca10890348253916ca16f256e6ecaf");
			if (!_guard.Init())
			{
				MelonLogger.Error("[Karma] Auth init failed: " + _guard.LastError);
				return Fail();
			}
			string text = LoadKey();
			if (string.IsNullOrWhiteSpace(text))
			{
				MelonLogger.Msg("[Karma] No license key found. Enter your key:");
				System.Console.ForegroundColor = ConsoleColor.Cyan;
				System.Console.Write("  Key: ");
				System.Console.ForegroundColor = ConsoleColor.White;
				text = System.Console.ReadLine()?.Trim();
				if (string.IsNullOrWhiteSpace(text))
				{
					MelonLogger.Error("[Karma] No key entered.");
					return Fail();
				}
			}
			bool flag = _guard.Register(text);
			if (!flag)
			{
				flag = _guard.License(text);
			}
			if (!flag)
			{
				MelonLogger.Error("[Karma] License failed: " + _guard.LastError);
				DeleteKey();
				return Fail();
			}
			SaveKey(text);
			MarkOk();
			Authenticated = true;
			Revoked = false;
			LoginUtc = DateTime.UtcNow;
			KarmaServer.CanLoadClient = true;
			KarmaServer.Authorized = true;
			TryReadExpiry();
			DumpAuthVars();
			MelonLogger.Msg($"[Karma] Authenticated as {_guard.Username} ({_guard.RankName} lvl {_guard.RankLevel}) - {LicenseLine()}");
			ReportGameHash();
			_running = true;
			_heartbeatThread = new Thread(HeartbeatLoop)
			{
				IsBackground = true,
				Name = "KarmaHeartbeat"
			};
			_heartbeatThread.Start();
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[Karma] Auth error: " + ex.Message);
			return Fail();
		}
	}

	private static void EnsureNativeGuard()
	{
		if (_nativeReady)
		{
			return;
		}
		_nativeReady = true;
		try
		{
			string text = Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "Native");
			Directory.CreateDirectory(text);
			string path = Path.Combine(text, "LunarGuard.dll");
			bool flag = IsWine();
			string text2 = (flag ? "Karma.LunarGuard.linux.dll" : "Karma.LunarGuard.dll");
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text2))
			{
				if (stream == null)
				{
					MelonLogger.Warning("[Karma] " + text2 + " isn't embedded; relying on a copy on disk.");
				}
				else if (!File.Exists(path) || new FileInfo(path).Length != stream.Length)
				{
					using FileStream destination = File.Create(path);
					stream.CopyTo(destination);
					MelonLogger.Msg($"[Karma] LunarGuard guard written to {path} ({(flag ? "Linux/Proton" : "Windows")} build)");
				}
			}
			NativeLibrary.SetDllImportResolver(typeof(LunarGuard).Assembly, (string name, Assembly asm, DllImportSearchPath? search) => ((name == "LunarGuard.dll" || name == "LunarGuard") && File.Exists(path) && NativeLibrary.TryLoad(path, out var handle)) ? handle : IntPtr.Zero);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] LunarGuard native setup failed: " + ex.Message);
		}
	}

	private static bool Fail()
	{
		Authenticated = false;
		KarmaServer.CanLoadClient = false;
		return false;
	}

	private static void ReportGameHash()
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				string text = GameExePath();
				if (string.IsNullOrEmpty(text) || !File.Exists(text))
				{
					MelonLogger.Warning("[Karma] Game hash: could not locate the game executable.");
					return;
				}
				string text2;
				using (SHA256 sHA = SHA256.Create())
				{
					using FileStream inputStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					text2 = BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
				}
				GameHash = text2;
				string fileName = Path.GetFileName(text);
				MelonLogger.Msg("[Karma] Game hash (" + fileName + "): " + text2);
				try
				{
					_guard?.Put("game_hash", text2);
				}
				catch
				{
				}
				try
				{
					_guard?.Log("game=" + fileName + " sha256=" + text2, "game_hash");
				}
				catch
				{
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] Game hash failed: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Name = "KarmaGameHash";
		thread.Start();
	}

	private static string GameExePath()
	{
		try
		{
			string text = Process.GetCurrentProcess().MainModule?.FileName;
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				return text;
			}
		}
		catch
		{
		}
		try
		{
			string text2 = Path.Combine(Directory.GetCurrentDirectory(), "VRChat.exe");
			if (File.Exists(text2))
			{
				return text2;
			}
		}
		catch
		{
		}
		return null;
	}

	private static void HeartbeatLoop()
	{
		while (_running)
		{
			Thread.Sleep(60000);
			if (!_running)
			{
				break;
			}
			try
			{
				if (!_guard.Heartbeat())
				{
					MelonLogger.Warning("[Karma] Heartbeat failed: " + _guard.LastError);
				}
			}
			catch
			{
			}
		}
	}

	public static void Shutdown()
	{
		_running = false;
		try
		{
			_guard?.Dispose();
		}
		catch
		{
		}
		_guard = null;
	}

	private static string LoadKey()
	{
		try
		{
			return File.Exists(KeyPath) ? File.ReadAllText(KeyPath).Trim() : null;
		}
		catch
		{
			return null;
		}
	}

	private static void SaveKey(string key)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(KeyPath));
			File.WriteAllText(KeyPath, key);
		}
		catch
		{
		}
	}

	private static void DeleteKey()
	{
		try
		{
			if (File.Exists(KeyPath))
			{
				File.Delete(KeyPath);
			}
		}
		catch
		{
		}
	}
}
