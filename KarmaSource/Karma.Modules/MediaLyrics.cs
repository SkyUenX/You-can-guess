using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MelonLoader;
using Windows.Foundation;
using Windows.Media.Control;
using Windows.Storage.Streams;

namespace Karma.Modules;

internal static class MediaLyrics
{
	internal sealed class Line
	{
		public float Time;

		public string Text;
	}

	private static GlobalSystemMediaTransportControlsSessionManager _manager;

	private static readonly object _lock = new object();

	private static bool _polling;

	private static DateTime _nextPoll;

	private static string _key;

	private static string _title = "";

	private static string _artist = "";

	private static double _pos;

	private static double _length;

	private static DateTimeOffset _stamp;

	private static bool _playing;

	private static string _wantKey;

	private static DateTime _retryAt;

	private static string _coverWant;

	private static string _coverKey;

	private static byte[] _coverBytes;

	private static int _coverVersion;

	private static string _linesKey;

	private static List<Line> _lines = new List<Line>();

	private static readonly Dictionary<string, List<Line>> _cache = new Dictionary<string, List<Line>>();

	private static readonly HttpClient _http = MakeHttp();

	private static readonly Regex Stamp = new Regex("\\[(\\d{1,3}):(\\d{1,2}(?:[.:]\\d{1,3})?)\\]");

	private static readonly Regex Meta = new Regex("^\\s*\\[[a-zA-Z#]+:.*\\]\\s*$");

	private static bool _initStarted;

	public static bool Available => _manager != (GlobalSystemMediaTransportControlsSessionManager)null;

	public static bool Playing
	{
		get
		{
			lock (_lock)
			{
				return _key != null && _playing;
			}
		}
	}

	public static double Length
	{
		get
		{
			lock (_lock)
			{
				return (_key != null) ? _length : 0.0;
			}
		}
	}

	private static HttpClient MakeHttp()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(8.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Karma-VRChat-Mod/1.0 (QM media player)");
		return httpClient;
	}

	public static void Initialize()
	{
		if (_initStarted)
		{
			return;
		}
		_initStarted = true;
		Task.Run(async () =>
		{
			try
			{
				TaskAwaiter<GlobalSystemMediaTransportControlsSessionManager> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<GlobalSystemMediaTransportControlsSessionManager>(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<GlobalSystemMediaTransportControlsSessionManager> taskAwaiter2 = default;
					taskAwaiter = taskAwaiter2;
				}
				_manager = taskAwaiter.GetResult();
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] media session unavailable: " + ex.Message);
			}
		});
	}

	public static string Current(out string title, out string artist)
	{
		lock (_lock)
		{
			title = _title;
			artist = _artist;
			return _key;
		}
	}

	public static List<Line> LinesFor(string key)
	{
		lock (_lock)
		{
			return (key != null && key == _linesKey) ? _lines : null;
		}
	}

	public static double Now()
	{
		lock (_lock)
		{
			double num = _pos;
			if (_playing && _stamp != default(DateTimeOffset))
			{
				num += Math.Max(0.0, (DateTimeOffset.Now - _stamp).TotalSeconds);
			}
			return (_length > 0.0) ? Math.Min(num, _length) : num;
		}
	}

	public static void Seek(double seconds)
	{
		if (_manager == (GlobalSystemMediaTransportControlsSessionManager)null)
		{
			return;
		}
		Task.Run(async () =>
		{
			try
			{
				GlobalSystemMediaTransportControlsSession currentSession = _manager.GetCurrentSession();
				if (!(currentSession == (GlobalSystemMediaTransportControlsSession)null))
				{
					GlobalSystemMediaTransportControlsSessionTimelineProperties timelineProperties = currentSession.GetTimelineProperties();
					long num = ((timelineProperties != (GlobalSystemMediaTransportControlsSessionTimelineProperties)null) ? timelineProperties.StartTime.Ticks : 0) + (long)(Math.Max(0.0, seconds) * 10000000.0);
					TaskAwaiter<bool> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<bool>(currentSession.TryChangePlaybackPositionAsync(num));
					if (!taskAwaiter.IsCompleted)
					{
						await taskAwaiter;
						TaskAwaiter<bool> taskAwaiter2 = default;
						taskAwaiter = taskAwaiter2;
					}
					if (!taskAwaiter.GetResult())
					{
						MelonLogger.Msg("[Karma] media: this player doesn't allow seeking");
					}
					lock (_lock)
					{
						_pos = Math.Max(0.0, seconds);
						_stamp = DateTimeOffset.Now;
					}
					Poke();
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] media seek: " + ex.Message);
			}
		});
	}

	public static void Poke()
	{
		_nextPoll = DateTime.MinValue;
	}

	public static bool TakeCover(string key, ref int seen, out byte[] bytes)
	{
		lock (_lock)
		{
			bytes = null;
			if (key == null || key != _coverKey || _coverVersion == seen)
			{
				return false;
			}
			seen = _coverVersion;
			bytes = _coverBytes;
			return true;
		}
	}

	private static async Task ReadCover(GlobalSystemMediaTransportControlsSession session, string key, int delayMs)
	{
		_ = 3;
		try
		{
			if (delayMs > 0)
			{
				await Task.Delay(delayMs);
			}
			if (_coverWant != key)
			{
				return;
			}
			TaskAwaiter<GlobalSystemMediaTransportControlsSessionMediaProperties> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<GlobalSystemMediaTransportControlsSessionMediaProperties>(session.TryGetMediaPropertiesAsync());
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter<GlobalSystemMediaTransportControlsSessionMediaProperties> taskAwaiter2 = default;
				taskAwaiter = taskAwaiter2;
			}
			GlobalSystemMediaTransportControlsSessionMediaProperties result = taskAwaiter.GetResult();
			if (result == (GlobalSystemMediaTransportControlsSessionMediaProperties)null || result.Artist + "\n" + result.Title != key || _coverWant != key)
			{
				return;
			}
			byte[] bytes = null;
			if (result.Thumbnail != null)
			{
				TaskAwaiter<IRandomAccessStreamWithContentType> taskAwaiter3 = WindowsRuntimeSystemExtensions.GetAwaiter<IRandomAccessStreamWithContentType>(result.Thumbnail.OpenReadAsync());
				if (!taskAwaiter3.IsCompleted)
				{
					await taskAwaiter3;
					TaskAwaiter<IRandomAccessStreamWithContentType> taskAwaiter4 = default;
					taskAwaiter3 = taskAwaiter4;
				}
				IRandomAccessStreamWithContentType result2 = taskAwaiter3.GetResult();
				IRandomAccessStreamWithContentType stream = result2;
				try
				{
					uint size = (uint)((IRandomAccessStream)stream).Size;
					if (size != 0)
					{
						DataReader reader = new DataReader((IInputStream)(object)stream);
						try
						{
							TaskAwaiter<uint> taskAwaiter5 = WindowsRuntimeSystemExtensions.GetAwaiter<uint>((IAsyncOperation<uint>)(object)reader.LoadAsync(size));
							if (!taskAwaiter5.IsCompleted)
							{
								await taskAwaiter5;
								TaskAwaiter<uint> taskAwaiter6 = default;
								taskAwaiter5 = taskAwaiter6;
							}
							taskAwaiter5.GetResult();
							bytes = new byte[size];
							reader.ReadBytes(bytes);
						}
						finally
						{
							((IDisposable)reader)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)stream)?.Dispose();
				}
			}
			lock (_lock)
			{
				if (_coverWant != key || (_coverKey == key && (bytes == null || (_coverBytes != null && Enumerable.SequenceEqual(_coverBytes, bytes)))))
				{
					return;
				}
				_coverKey = key;
				_coverBytes = bytes;
				_coverVersion++;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] media cover: " + ex.Message);
			lock (_lock)
			{
				if (delayMs == 0 && _coverWant == key && _coverKey != key)
				{
					_coverKey = key;
					_coverBytes = null;
					_coverVersion++;
				}
			}
		}
	}

	public static void Tick()
	{
		if (_manager == (GlobalSystemMediaTransportControlsSessionManager)null || _polling || DateTime.Now < _nextPoll)
		{
			return;
		}
		_nextPoll = DateTime.Now.AddMilliseconds(300.0);
		_polling = true;
		Task.Run(async () =>
		{
			try
			{
				GlobalSystemMediaTransportControlsSession session = _manager.GetCurrentSession();
				if (session == (GlobalSystemMediaTransportControlsSession)null)
				{
					lock (_lock)
					{
						_key = null;
						_playing = false;
						return;
					}
				}
				TaskAwaiter<GlobalSystemMediaTransportControlsSessionMediaProperties> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<GlobalSystemMediaTransportControlsSessionMediaProperties>(session.TryGetMediaPropertiesAsync());
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<GlobalSystemMediaTransportControlsSessionMediaProperties> taskAwaiter2 = default;
					taskAwaiter = taskAwaiter2;
				}
				GlobalSystemMediaTransportControlsSessionMediaProperties result = taskAwaiter.GetResult();
				GlobalSystemMediaTransportControlsSessionTimelineProperties timelineProperties = session.GetTimelineProperties();
				GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = session.GetPlaybackInfo();
				if (result == (GlobalSystemMediaTransportControlsSessionMediaProperties)null || timelineProperties == (GlobalSystemMediaTransportControlsSessionTimelineProperties)null || string.IsNullOrWhiteSpace(result.Title))
				{
					lock (_lock)
					{
						_key = null;
						_playing = false;
						return;
					}
				}
				string text = result.Artist ?? "";
				string title = result.Title;
				double totalSeconds = (timelineProperties.EndTime - timelineProperties.StartTime).TotalSeconds;
				string text2 = text + "\n" + title;
				lock (_lock)
				{
					_key = text2;
					_title = title;
					_artist = text;
					_length = Math.Max(0.0, totalSeconds);
					_pos = (timelineProperties.Position - timelineProperties.StartTime).TotalSeconds;
					_stamp = timelineProperties.LastUpdatedTime;
					_playing = playbackInfo != (GlobalSystemMediaTransportControlsSessionPlaybackInfo)null && (int)playbackInfo.PlaybackStatus == 4;
				}
				if (text2 != _coverWant)
				{
					_coverWant = text2;
					ReadCover(session, text2, 0);
					ReadCover(session, text2, 1500);
				}
				if (text2 != _wantKey && DateTime.Now >= _retryAt)
				{
					_wantKey = text2;
					Lookup(text2, text, title, totalSeconds);
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] media session: " + ex.Message);
			}
			finally
			{
				_polling = false;
			}
		});
	}

	private static async Task Lookup(string key, string artist, string title, double length)
	{
		List<Line> value;
		lock (_lock)
		{
			_cache.TryGetValue(key, out value);
		}
		if (value == null)
		{
			try
			{
				value = (await FetchLrclib(artist, title, length)) ?? new List<Line>();
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] lyrics: lrclib.net: " + ex.Message + " (retrying in 5 s)");
				_retryAt = DateTime.Now.AddSeconds(5.0);
				_wantKey = null;
				return;
			}
			lock (_lock)
			{
				_cache[key] = value;
			}
		}
		lock (_lock)
		{
			_lines = value;
			_linesKey = key;
		}
	}

	private static string CleanTitle(string t)
	{
		t = t.Split('(')[0].Split('[')[0];
		int num = t.IndexOf(" - ", StringComparison.Ordinal);
		if (num > 0)
		{
			t = t.Substring(0, num);
		}
		return t.Trim();
	}

	private static async Task<List<Line>> FetchLrclib(string artist, string title, double length)
	{
		string clean = CleanTitle(title);
		List<Line> list = await FromRecord("https://lrclib.net/api/get?artist_name=" + Uri.EscapeDataString(artist) + "&track_name=" + Uri.EscapeDataString(clean) + ((length > 0.0) ? ("&duration=" + ((int)Math.Round(length)).ToString(CultureInfo.InvariantCulture)) : ""), length, single: true);
		if (list != null && list.Count > 0)
		{
			return list;
		}
		return await FromRecord("https://lrclib.net/api/search?track_name=" + Uri.EscapeDataString(clean) + ((artist.Length > 0) ? ("&artist_name=" + Uri.EscapeDataString(artist)) : ""), length, single: false);
	}

	private static async Task<List<Line>> FromRecord(string url, double length, bool single)
	{
		using HttpResponseMessage resp = await _http.GetAsync(url);
		int statusCode = (int)resp.StatusCode;
		if (statusCode == 429 || statusCode >= 500)
		{
			throw new HttpRequestException("HTTP " + statusCode);
		}
		if (!resp.IsSuccessStatusCode)
		{
			return null;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
		JsonElement jsonElement = default;
		bool flag = false;
		if (single)
		{
			jsonElement = jsonDocument.RootElement;
			flag = jsonElement.ValueKind == JsonValueKind.Object;
		}
		else if (jsonDocument.RootElement.ValueKind == JsonValueKind.Array)
		{
			double num = double.MaxValue;
			foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
			{
				bool flag2 = item.TryGetProperty("syncedLyrics", out var value) && value.ValueKind == JsonValueKind.String && value.GetString().Length > 0;
				double num2 = ((item.TryGetProperty("duration", out var value2) && value2.ValueKind == JsonValueKind.Number) ? value2.GetDouble() : 0.0);
				double num3 = ((length > 0.0 && num2 > 0.0) ? Math.Abs(num2 - length) : 0.0) + (double)((!flag2) ? 1000 : 0);
				if (num3 < num)
				{
					num = num3;
					jsonElement = item;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return null;
		}
		if (jsonElement.TryGetProperty("syncedLyrics", out var value3) && value3.ValueKind == JsonValueKind.String && value3.GetString().Length > 0)
		{
			return Parse(value3.GetString().Split('\n'), (float)length);
		}
		if (jsonElement.TryGetProperty("plainLyrics", out var value4) && value4.ValueKind == JsonValueKind.String && value4.GetString().Length > 0)
		{
			return Parse(value4.GetString().Split('\n'), (float)length);
		}
		return null;
	}

	private static List<Line> Parse(string[] raw, float length)
	{
		List<Line> list = new List<Line>();
		bool flag = false;
		string[] array = raw;
		foreach (string input in array)
		{
			if (Meta.IsMatch(input))
			{
				continue;
			}
			MatchCollection matchCollection = Stamp.Matches(input);
			if (matchCollection.Count == 0)
			{
				continue;
			}
			flag = true;
			string text = Stamp.Replace(input, "").Trim();
			foreach (Match item in matchCollection)
			{
				float num = float.Parse(item.Groups[1].Value, CultureInfo.InvariantCulture);
				float num2 = float.Parse(item.Groups[2].Value.Replace(':', '.'), CultureInfo.InvariantCulture);
				list.Add(new Line
				{
					Time = num * 60f + num2,
					Text = text
				});
			}
		}
		if (flag)
		{
			list.Sort((Line a, Line b) => a.Time.CompareTo(b.Time));
			return list;
		}
		List<string> list2 = new List<string>();
		array = raw;
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length > 0 && !Meta.IsMatch(text2))
			{
				list2.Add(text2);
			}
		}
		float num3 = ((length > 10f && list2.Count > 0) ? (length * 0.9f / (float)list2.Count) : 3.5f);
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			list.Add(new Line
			{
				Time = (float)num4 * num3,
				Text = list2[num4]
			});
		}
		return list;
	}
}
