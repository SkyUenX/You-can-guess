using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Karma.Console;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal static class Lovense
{
	public sealed class Device
	{
		public string name;

		public string id;

		public string battery;
	}

	public static bool Enabled;

	public static bool Random;

	public static bool Voice;

	public static int Vibration;

	public static int Rotation;

	public static int Contraction;

	public static int MaxVibration = 20;

	public static VRCPlayer VoiceTarget;

	private static string _token;

	private static readonly HttpClient _http = MakeHttp();

	private static readonly Random _rng = new Random();

	private static readonly Stopwatch _tick = Stopwatch.StartNew();

	private static string _lastSent;

	private static DateTime _lastSentAt;

	private static volatile bool _busy;

	private static readonly ConcurrentQueue<string> _console = new ConcurrentQueue<string>();

	private static readonly Il2CppStructArray<float> _samples = new Il2CppStructArray<float>(256L);

	public static Device Toy { get; private set; }

	public static string Status { get; private set; } = "Not connected";

	public static bool HasRotation
	{
		get
		{
			bool flag = Toy == null;
			if (!flag)
			{
				string text = Toy.name.ToLower();
				bool flag2 = ((text == "nora" || (text != null && text.Length == 0)) ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return !Known(Toy.name);
			}
			return true;
		}
	}

	public static bool HasContraction
	{
		get
		{
			if (Toy != null && !(Toy.name.ToLower() == "max"))
			{
				return !Known(Toy.name);
			}
			return true;
		}
	}

	private static HttpClient MakeHttp()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = false
		});
		httpClient.Timeout = TimeSpan.FromSeconds(10.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
		return httpClient;
	}

	private static void Say(string s)
	{
		Status = s;
		MelonLogger.Msg("[Karma] Lovense: " + s);
		_console.Enqueue("Lovense: " + s);
	}

	public static void ConnectFromClipboard()
	{
		string text = (GUIUtility.systemCopyBuffer ?? "").Trim();
		Match match = Regex.Match(text, "c\\.lovense\\.com/(?:c|v2)/([A-Za-z0-9]+)");
		string text2;
		if (match.Success)
		{
			text2 = match.Groups[1].Value;
		}
		else
		{
			text2 = (Regex.IsMatch(text, "^[A-Za-z0-9]{4,10}$") ? text : null);
		}
		if (text2 == null)
		{
			Say("copy a Lovense control link (or its code) first");
		}
		else
		{
			Connect(text2);
		}
	}

	public static void Connect(string code)
	{
		Say("connecting " + code + "...");
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				using HttpResponseMessage resp = await _http.GetAsync("https://c.lovense.com/c/" + code);
				string text = resp.Headers.Location?.ToString();
				if (string.IsNullOrEmpty(text) || text.EndsWith("/redirect"))
				{
					throw new Exception("link expired or invalid");
				}
				string token = text.Split('/').Last();
				Match match = Regex.Match(await _http.GetStringAsync("https://c.lovense.com/app/ws2/play/" + token), "JSON\\.parse\\('(.*?)'\\)", RegexOptions.Singleline);
				Device device = null;
				if (match.Success)
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(match.Groups[1].Value.Replace("\\\"", "\""));
					foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
					{
						if (item.Value.ValueKind == JsonValueKind.Object && item.Value.TryGetProperty("name", out var value))
						{
							device = new Device
							{
								name = value.GetString(),
								id = (item.Value.TryGetProperty("id", out var value2) ? value2.ToString() : item.Name),
								battery = (item.Value.TryGetProperty("battery", out var value3) ? value3.ToString() : "?")
							};
							break;
						}
					}
				}
				if (device == null || string.IsNullOrEmpty(device.name))
				{
					throw new Exception("no toy on that link (is it still active?)");
				}
				_token = token;
				Toy = device;
				bool flag;
				switch (device.name.ToLower())
				{
				case "hush":
				case "lush":
				case "xmachine":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				MaxVibration = (flag ? 20 : 10);
				Say($"connected to {device.name} ({device.battery}%)");
			}
			catch (Exception ex)
			{
				Toy = null;
				Say("couldn't connect: " + ex.Message);
			}
		});
	}

	private static bool Known(string name)
	{
		switch (name.ToLower())
		{
		case "hush":
		case "lush":
		case "nora":
		case "ambi":
		case "edge":
		case "gush":
		case "domi":
		case "osci":
		case "diamo":
		case "ferri":
		case "max":
		case "xmachine":
			return true;
		default:
			return false;
		}
	}

	public static void Stop()
	{
		Vibration = (Rotation = (Contraction = 0));
		Send(0, 0, 0, force: true);
	}

	public static void Update()
	{
		string result;
		while (_console.TryDequeue(out result))
		{
			try
			{
				VRConsole.Log(result);
			}
			catch
			{
			}
		}
		if (Enabled && Toy != null && !(_tick.Elapsed.TotalSeconds < 0.1))
		{
			_tick.Restart();
			int v = Vibration;
			int r = Rotation;
			int p = Contraction;
			if (Random)
			{
				v = _rng.Next(0, MaxVibration + 1);
				r = _rng.Next(0, 11);
				p = _rng.Next(0, 11);
			}
			if (Voice && !Speaking(VoiceTarget ?? VRCPlayer.field_Internal_Static_VRCPlayer_0))
			{
				v = (r = (p = 0));
			}
			Send(v, r, p, force: false);
		}
	}

	private static void Send(int v, int r, int p, bool force)
	{
		if (Toy == null || _token == null)
		{
			return;
		}
		string text = v + "," + r + "," + p;
		if (!force && (_busy || (text == _lastSent && (DateTime.UtcNow - _lastSentAt).TotalSeconds < 2.0)))
		{
			return;
		}
		_lastSent = text;
		_lastSentAt = DateTime.UtcNow;
		_busy = true;
		string id = Toy.id;
		string token = _token.Split('?')[0];
		Task.Run(async () =>
		{
			try
			{
				string stringToEscape = "{\"cate\":\"id\",\"id\":{\"" + id + "\":{\"v\":" + v + ",\"v1\":" + v + ",\"v2\":" + v + ",\"p\":" + p + ",\"r\":" + r + "}}}";
				StringContent content = new StringContent("order=" + Uri.EscapeDataString(stringToEscape), Encoding.UTF8, "application/x-www-form-urlencoded");
				using (await _http.PostAsync("https://c.lovense.com/app/ws/command/" + token, content))
				{
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] Lovense send: " + ex.Message);
			}
			finally
			{
				_busy = false;
			}
		});
	}

	private static bool Speaking(VRCPlayer player)
	{
		if ((Object)(object)player == (Object)null)
		{
			return false;
		}
		try
		{
			foreach (AudioSource componentsInChild in ((Component)player).GetComponentsInChildren<AudioSource>(true))
			{
				if ((Object)(object)componentsInChild == (Object)null || !componentsInChild.isPlaying)
				{
					continue;
				}
				GameObject field_Internal_GameObject_ = player.field_Internal_GameObject_0;
				if (!((Object)(object)field_Internal_GameObject_ != (Object)null) || !((Component)componentsInChild).transform.IsChildOf(field_Internal_GameObject_.transform))
				{
					componentsInChild.GetOutputData(_samples, 0);
					float num = 0f;
					for (int i = 0; i < ((Il2CppArrayBase<float>)(object)_samples).Length; i++)
					{
						num += ((Il2CppArrayBase<float>)(object)_samples)[i] * ((Il2CppArrayBase<float>)(object)_samples)[i];
					}
					if (Mathf.Sqrt(num / (float)((Il2CppArrayBase<float>)(object)_samples).Length) > 0.01f)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
