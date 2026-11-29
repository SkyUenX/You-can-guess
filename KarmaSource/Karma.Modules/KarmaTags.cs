using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using Karma.Extensions;
using MelonLoader;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Modules;

internal static class KarmaTags
{
	public class TagRecord
	{
		[JsonProperty("userId")]
		public string UserId;

		[JsonProperty("tags")]
		public List<string> Tags = new List<string>();
	}

	private static readonly object _lock = new object();

	private static Dictionary<string, List<string>> _remoteTags = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private static Dictionary<string, List<string>> _localTags = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	public static bool Enabled = true;

	public static bool ShowTags = true;

	public static string RepoRawUrl = "https://raw.githubusercontent.com/Xanzzlol/Kunaitagsdb/main/Tags";

	private static readonly string TagsDir = Path.Combine("KarmaTags");

	private static readonly string LocalTagsFile = Path.Combine("KarmaTags", "LocalTags.txt");

	private static readonly string ConfigFile = Path.Combine("KarmaTags", "config.txt");

	private static readonly HttpClient _http = MakeHttp();

	private static string _etag;

	private static float _lastFetch;

	private static float _fetchInterval = 120f;

	private static volatile bool _fetching;

	public static string CurrentEditText = "";

	public static string CurrentEditColor = "ffffff";

	public static string CurrentEditEffect = "None";

	public static string CurrentEditTarget = "Self";

	public static readonly string[] ColorPresets = new string[14]
	{
		"ff0000:Red", "ff4400:Orange", "ffd700:Gold", "ffff00:Yellow", "00ff00:Green", "00ffaa:Mint", "00ccff:Cyan", "0088ff:Blue", "8800ff:Purple", "ff00ff:Pink",
		"ff69b4:HotPink", "ffffff:White", "888888:Grey", "000000:Black"
	};

	public static readonly string[] Effects = new string[5] { "None", "Rainbow", "Pulse", "Blink", "Glitch" };

	private static readonly Dictionary<string, string> _effectMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "RAIN", "Rainbow" },
		{ "Rainbow", "Rainbow" },
		{ "PULSE", "Pulse" },
		{ "Pulse", "Pulse" },
		{ "BLINK", "Blink" },
		{ "Blink", "Blink" },
		{ "GLITCH", "Glitch" },
		{ "Glitch", "Glitch" }
	};

	private static HttpClient MakeHttp()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(15.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("KarmaTags/1.0");
		return httpClient;
	}

	public static void Init()
	{
		try
		{
			Directory.CreateDirectory(TagsDir);
			LoadConfig();
			LoadLocalTags();
			if (!string.IsNullOrEmpty(RepoRawUrl))
			{
				FetchRemoteAsync();
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[KarmaTags] Init: " + ex.Message);
		}
	}

	public static void Update()
	{
		if (Enabled && !string.IsNullOrEmpty(RepoRawUrl) && Time.unscaledTime - _lastFetch > _fetchInterval && !_fetching)
		{
			FetchRemoteAsync();
		}
	}

	public static void OnSceneLoaded()
	{
		_lastFetch = 0f;
	}

	public static List<string> GetTags(string userId)
	{
		if (string.IsNullOrEmpty(userId))
		{
			return null;
		}
		lock (_lock)
		{
			List<string> list = new List<string>();
			if (_remoteTags.TryGetValue(userId, out var value))
			{
				list.AddRange(value);
			}
			if (_localTags.TryGetValue(userId, out var value2))
			{
				foreach (string item in value2)
				{
					if (!list.Contains(item, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(item);
					}
				}
			}
			return (list.Count > 0) ? list : null;
		}
	}

	public static string GetTagString(string userId)
	{
		List<string> tags = GetTags(userId);
		if (tags == null || tags.Count == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string item in tags)
		{
			if (ResolveEffectPrefix(item, out var effectName, out var text) != null)
			{
				list.Add(ApplyEffect(text, effectName, "ffffff"));
			}
			else
			{
				list.Add(item);
			}
		}
		return string.Join(", ", list);
	}

	public static Dictionary<string, List<string>> GetAllLocal()
	{
		lock (_lock)
		{
			return new Dictionary<string, List<string>>(_localTags, StringComparer.OrdinalIgnoreCase);
		}
	}

	public static void AddLocalTag(string userId, string tag)
	{
		if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(tag))
		{
			return;
		}
		lock (_lock)
		{
			if (!_localTags.TryGetValue(userId, out var value))
			{
				value = new List<string>();
				_localTags[userId] = value;
			}
			if (!value.Contains(tag, StringComparer.OrdinalIgnoreCase))
			{
				value.Add(tag);
			}
		}
		SaveLocalTags();
		RefreshNameplateFor(userId);
		MelonLogger.Msg("[KarmaTags] Added tag '" + tag + "' for " + userId);
	}

	public static void RemoveLocalTag(string userId, string tag)
	{
		lock (_lock)
		{
			if (!_localTags.TryGetValue(userId, out var value))
			{
				return;
			}
			value.RemoveAll((string t) => t.Equals(tag, StringComparison.OrdinalIgnoreCase));
			if (value.Count == 0)
			{
				_localTags.Remove(userId);
			}
		}
		SaveLocalTags();
		RefreshNameplateFor(userId);
	}

	public static void RemoveAllLocalTags(string userId)
	{
		lock (_lock)
		{
			_localTags.Remove(userId);
		}
		SaveLocalTags();
		RefreshNameplateFor(userId);
	}

	public static void SetLocalTags(string userId, List<string> tags)
	{
		lock (_lock)
		{
			if (tags == null || tags.Count == 0)
			{
				_localTags.Remove(userId);
			}
			else
			{
				_localTags[userId] = new List<string>(tags);
			}
		}
		SaveLocalTags();
		RefreshNameplateFor(userId);
	}

	private static void LoadConfig()
	{
		try
		{
			if (!File.Exists(ConfigFile))
			{
				File.WriteAllText(ConfigFile, "# KarmaTags Config\n# Set your GitHub raw URL below:\nRepoRawUrl=\nFetchInterval=120\nEnabled=true\nShowTags=true\n");
				return;
			}
			string[] array = File.ReadAllLines(ConfigFile);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.StartsWith("#") || !text.Contains("="))
				{
					continue;
				}
				string[] array2 = text.Split(new char[1] { '=' }, 2);
				string text2 = array2[0].Trim();
				string text3 = array2[1].Trim();
				switch (text2)
				{
				case "RepoRawUrl":
					RepoRawUrl = text3;
					break;
				case "FetchInterval":
				{
					if (float.TryParse(text3, out var result2))
					{
						_fetchInterval = Math.Max(30f, result2);
					}
					break;
				}
				case "Enabled":
				{
					if (bool.TryParse(text3, out var result3))
					{
						Enabled = result3;
					}
					break;
				}
				case "ShowTags":
				{
					if (bool.TryParse(text3, out var result))
					{
						ShowTags = result;
					}
					break;
				}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[KarmaTags] LoadConfig: " + ex.Message);
		}
	}

	public static void SaveConfig()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("# KarmaTags Config");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral("RepoRawUrl=");
			handler.AppendFormatted(RepoRawUrl);
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
			handler.AppendLiteral("FetchInterval=");
			handler.AppendFormatted(_fetchInterval);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("Enabled=");
			handler.AppendFormatted(Enabled);
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("ShowTags=");
			handler.AppendFormatted(ShowTags);
			stringBuilder6.AppendLine(ref handler);
			File.WriteAllText(ConfigFile, stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[KarmaTags] SaveConfig: " + ex.Message);
		}
	}

	private static void LoadLocalTags()
	{
		lock (_lock)
		{
			_localTags.Clear();
		}
		try
		{
			if (!File.Exists(LocalTagsFile))
			{
				return;
			}
			string[] array = File.ReadAllLines(LocalTagsFile);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (string.IsNullOrEmpty(text) || text.StartsWith("#"))
				{
					continue;
				}
				int num = text.LastIndexOf(':');
				if (num <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num);
				string text3 = text.Substring(num + 1).Trim();
				if (string.IsNullOrEmpty(text3))
				{
					continue;
				}
				List<string> list = (from t in text2.Split(',')
					select t.Trim() into t
					where t.Length > 0
					select t).ToList();
				if (list.Count > 0)
				{
					lock (_lock)
					{
						_localTags[text3] = list;
					}
				}
			}
			MelonLogger.Msg($"[KarmaTags] Loaded {_localTags.Count} local tagged users");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[KarmaTags] LoadLocalTags: " + ex.Message);
		}
	}

	private static void SaveLocalTags()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("# KarmaTags Local Tags");
			stringBuilder.AppendLine("# Format: tag1,tag2:userId");
			lock (_lock)
			{
				foreach (KeyValuePair<string, List<string>> localTag in _localTags)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
					handler.AppendFormatted(string.Join(",", localTag.Value));
					handler.AppendLiteral(":");
					handler.AppendFormatted(localTag.Key);
					stringBuilder2.AppendLine(ref handler);
				}
			}
			File.WriteAllText(LocalTagsFile, stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[KarmaTags] SaveLocalTags: " + ex.Message);
		}
	}

	private static void FetchRemoteAsync()
	{
		if (_fetching || string.IsNullOrEmpty(RepoRawUrl))
		{
			return;
		}
		_fetching = true;
		_lastFetch = Time.unscaledTime;
		ThreadPool.QueueUserWorkItem((object? _) =>
		{
			try
			{
				HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, RepoRawUrl);
				if (!string.IsNullOrEmpty(_etag))
				{
					httpRequestMessage.Headers.TryAddWithoutValidation("If-None-Match", _etag);
				}
				HttpResponseMessage result = _http.SendAsync(httpRequestMessage).GetAwaiter().GetResult();
				if (result.StatusCode == HttpStatusCode.NotModified)
				{
					MelonLogger.Msg("[KarmaTags] Remote tags unchanged");
				}
				else if (!result.IsSuccessStatusCode)
				{
					MelonLogger.Warning($"[KarmaTags] Fetch failed: {(int)result.StatusCode}");
				}
				else
				{
					if (result.Headers.ETag != null)
					{
						_etag = result.Headers.ETag.ToString();
					}
					Dictionary<string, List<string>> dictionary = ParseTagsBody(result.Content.ReadAsStringAsync().GetAwaiter().GetResult());
					if (dictionary != null)
					{
						lock (_lock)
						{
							_remoteTags = dictionary;
						}
						MelonLogger.Msg($"[KarmaTags] Fetched {dictionary.Count} tagged users from remote");
					}
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[KarmaTags] FetchRemote: " + ex.Message);
			}
			finally
			{
				_fetching = false;
			}
		});
	}

	private static Dictionary<string, List<string>> ParseTagsBody(string body)
	{
		if (string.IsNullOrWhiteSpace(body))
		{
			return null;
		}
		string text = body.TrimStart();
		if (text.StartsWith("[") || text.StartsWith("{"))
		{
			try
			{
				List<TagRecord> list = JsonConvert.DeserializeObject<List<TagRecord>>(body);
				if (list == null)
				{
					return null;
				}
				Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
				foreach (TagRecord item in list)
				{
					if (!string.IsNullOrEmpty(item.UserId) && item.Tags != null && item.Tags.Count != 0)
					{
						dictionary[item.UserId] = item.Tags;
					}
				}
				return dictionary;
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[KarmaTags] JSON parse failed: " + ex.Message);
				return null;
			}
		}
		Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		string[] array = body.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (string.IsNullOrEmpty(text2) || text2.StartsWith("#"))
			{
				continue;
			}
			int num = text2.LastIndexOf(':');
			if (num <= 0)
			{
				continue;
			}
			string text3 = text2.Substring(0, num);
			string text4 = text2.Substring(num + 1).Trim();
			if (!string.IsNullOrEmpty(text4))
			{
				List<string> list2 = (from t in text3.Split(',')
					select t.Trim() into t
					where t.Length > 0
					select t).ToList();
				if (list2.Count > 0)
				{
					dictionary2[text4] = list2;
				}
			}
		}
		if (dictionary2.Count <= 0)
		{
			return null;
		}
		return dictionary2;
	}

	public static string SerializeAllTags()
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		lock (_lock)
		{
			foreach (KeyValuePair<string, List<string>> remoteTag in _remoteTags)
			{
				dictionary[remoteTag.Key] = new List<string>(remoteTag.Value);
			}
			foreach (KeyValuePair<string, List<string>> localTag in _localTags)
			{
				if (!dictionary.TryGetValue(localTag.Key, out var value))
				{
					value = new List<string>();
					dictionary[localTag.Key] = value;
				}
				foreach (string item in localTag.Value)
				{
					if (!value.Contains(item, StringComparer.OrdinalIgnoreCase))
					{
						value.Add(item);
					}
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("# KarmaTags");
		stringBuilder.AppendLine("# Format: tag1,tag2,...:userId");
		foreach (KeyValuePair<string, List<string>> item2 in dictionary)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(string.Join(",", item2.Value));
			handler.AppendLiteral(":");
			handler.AppendFormatted(item2.Key);
			stringBuilder2.AppendLine(ref handler);
		}
		return stringBuilder.ToString();
	}

	public static void ForceRefresh()
	{
		_lastFetch = 0f;
		_etag = null;
		LoadLocalTags();
		if (!string.IsNullOrEmpty(RepoRawUrl))
		{
			FetchRemoteAsync();
		}
	}

	public static void PushToGitHub(string token, string owner, string repo, Action<bool, string> callback, string filePath = "Tags")
	{
		ThreadPool.QueueUserWorkItem((object? _) =>
		{
			try
			{
				string s = SerializeAllTags();
				string value = Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
				string requestUri = $"https://api.github.com/repos/{owner}/{repo}/contents/{filePath}";
				string value2 = null;
				try
				{
					HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri);
					httpRequestMessage.Headers.TryAddWithoutValidation("Authorization", "token " + token);
					httpRequestMessage.Headers.TryAddWithoutValidation("User-Agent", "KarmaTags/1.0");
					HttpResponseMessage result = _http.SendAsync(httpRequestMessage).GetAwaiter().GetResult();
					if (result.IsSuccessStatusCode)
					{
						value2 = JsonConvert.DeserializeAnonymousType(result.Content.ReadAsStringAsync().GetAwaiter().GetResult(), new
						{
							sha = ""
						})?.sha;
					}
				}
				catch
				{
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					["message"] = "Update tags via KarmaTags",
					["content"] = value
				};
				if (!string.IsNullOrEmpty(value2))
				{
					dictionary["sha"] = value2;
				}
				HttpRequestMessage httpRequestMessage2 = new HttpRequestMessage(HttpMethod.Put, requestUri);
				httpRequestMessage2.Headers.TryAddWithoutValidation("Authorization", "token " + token);
				httpRequestMessage2.Headers.TryAddWithoutValidation("User-Agent", "KarmaTags/1.0");
				httpRequestMessage2.Content = new StringContent(JsonConvert.SerializeObject(dictionary), Encoding.UTF8, "application/json");
				HttpResponseMessage result2 = _http.SendAsync(httpRequestMessage2).GetAwaiter().GetResult();
				if (result2.IsSuccessStatusCode)
				{
					callback?.Invoke(arg1: true, "Tags pushed to GitHub");
				}
				else
				{
					callback?.Invoke(arg1: false, $"Push failed: {(int)result2.StatusCode}");
				}
			}
			catch (Exception ex)
			{
				callback?.Invoke(arg1: false, "Push error: " + ex.Message);
			}
		});
	}

	private static void RefreshNameplateFor(string userId)
	{
		try
		{
			foreach (Types.Karmaplate allNameplate in Nameplates.AllNameplates)
			{
				if (!((Object)(object)allNameplate == (Object)null) && !((Object)(object)allNameplate.VRCPlayer == (Object)null))
				{
					string text = null;
					try
					{
						text = allNameplate.VRCPlayer.GetUserId();
					}
					catch
					{
						continue;
					}
					if (string.Equals(text, userId, StringComparison.OrdinalIgnoreCase))
					{
						UpdateNameplateTag(allNameplate);
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	public static string BuildTagPreview()
	{
		if (string.IsNullOrWhiteSpace(CurrentEditText))
		{
			return "<color=#888888>(empty)</color>";
		}
		string currentEditText = CurrentEditText;
		string text = CurrentEditEffect ?? "None";
		string value = (string.IsNullOrWhiteSpace(CurrentEditColor) ? "ffffff" : CurrentEditColor);
		switch (text)
		{
		case "Rainbow":
			return BuildRainbow(currentEditText);
		case "Pulse":
		{
			float num2 = (Mathf.Sin(Time.unscaledTime * 3f) + 1f) * 0.5f;
			byte value4 = (byte)(55 + (int)(200f * num2));
			return $"<color=#{value}{value4:x2}>{currentEditText}</color>";
		}
		case "Blink":
			if ((int)(Time.unscaledTime * 2f) % 2 == 0)
			{
				return $"<color=#{value}>{currentEditText}</color>";
			}
			return $"<color=#{value}44>{currentEditText}</color>";
		case "Glitch":
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < currentEditText.Length; i++)
			{
				float num = Mathf.PerlinNoise((float)i * 0.5f, Time.unscaledTime * 5f);
				int value2 = Mathf.Clamp((int)(num * 255f), 0, 255);
				int value3 = Mathf.Clamp((int)((1f - num) * 255f), 0, 255);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 3, stringBuilder2);
				handler.AppendLiteral("<color=#");
				handler.AppendFormatted(value2, "x2");
				handler.AppendFormatted(value3, "x2");
				handler.AppendLiteral("ff>");
				handler.AppendFormatted(currentEditText[i]);
				handler.AppendLiteral("</color>");
				stringBuilder2.Append(ref handler);
			}
			return stringBuilder.ToString();
		}
		default:
			return $"<color=#{value}>{currentEditText}</color>";
		}
	}

	public static string BuildFinalTag()
	{
		if (string.IsNullOrWhiteSpace(CurrentEditText))
		{
			return null;
		}
		string currentEditText = CurrentEditText;
		string text = CurrentEditEffect ?? "None";
		string value = (string.IsNullOrWhiteSpace(CurrentEditColor) ? "ffffff" : CurrentEditColor);
		if (text == "Rainbow")
		{
			return ".RAIN." + currentEditText;
		}
		if (text != "None")
		{
			return "." + text.ToUpper() + "." + currentEditText;
		}
		return $"<color=#{value}>{currentEditText}</color>";
	}

	private static string BuildRainbow(string text)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		float unscaledTime = Time.unscaledTime;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			Color val = Color.HSVToRGB((unscaledTime * 0.5f + (float)i * 0.08f) % 1f, 1f, 1f);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 2, stringBuilder2);
			handler.AppendLiteral("<color=#");
			handler.AppendFormatted(ColorUtility.ToHtmlStringRGB(val));
			handler.AppendLiteral(">");
			handler.AppendFormatted(text[i]);
			handler.AppendLiteral("</color>");
			stringBuilder2.Append(ref handler);
		}
		return stringBuilder.ToString();
	}

	public static string ApplyEffect(string text, string effect, string hex)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		switch (effect)
		{
		case "Rainbow":
			return BuildRainbow(text);
		case "Pulse":
		{
			float num2 = (Mathf.Sin(Time.unscaledTime * 3f) + 1f) * 0.5f;
			byte value3 = (byte)(55 + (int)(200f * num2));
			return $"<color=#{hex}{value3:x2}>{text}</color>";
		}
		case "Blink":
			if ((int)(Time.unscaledTime * 2f) % 2 != 0)
			{
				return "";
			}
			return $"<color=#{hex}>{text}</color>";
		case "Glitch":
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < text.Length; i++)
			{
				float num = Mathf.PerlinNoise((float)i * 0.5f, Time.unscaledTime * 5f);
				int value = Mathf.Clamp((int)(num * 255f), 0, 255);
				int value2 = Mathf.Clamp((int)((1f - num) * 255f), 0, 255);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 3, stringBuilder2);
				handler.AppendLiteral("<color=#");
				handler.AppendFormatted(value, "x2");
				handler.AppendFormatted(value2, "x2");
				handler.AppendLiteral("ff>");
				handler.AppendFormatted(text[i]);
				handler.AppendLiteral("</color>");
				stringBuilder2.Append(ref handler);
			}
			return stringBuilder.ToString();
		}
		default:
			return $"<color=#{hex}>{text}</color>";
		}
	}

	private static string ResolveEffectPrefix(string tag, out string effectName, out string text)
	{
		effectName = null;
		text = null;
		if (!tag.StartsWith("."))
		{
			return null;
		}
		int num = tag.IndexOf('.', 1);
		if (num <= 1)
		{
			return null;
		}
		string key = tag.Substring(1, num - 1);
		text = tag.Substring(num + 1);
		if (_effectMap.TryGetValue(key, out effectName))
		{
			return effectName;
		}
		return null;
	}

	public static bool HasAnimatedTags(string userId)
	{
		List<string> tags = GetTags(userId);
		if (tags == null)
		{
			return false;
		}
		foreach (string item in tags)
		{
			if (ResolveEffectPrefix(item, out var _, out var _) != null)
			{
				return true;
			}
		}
		return false;
	}

	public static string GetAnimatedTagString(string userId)
	{
		List<string> tags = GetTags(userId);
		if (tags == null || tags.Count == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string item in tags)
		{
			if (ResolveEffectPrefix(item, out var effectName, out var text) != null)
			{
				list.Add(ApplyEffect(text, effectName, "ffffff"));
			}
			else
			{
				list.Add(item);
			}
		}
		return string.Join(", ", list);
	}

	public static void UpdateNameplateTag(Types.Karmaplate kp)
	{
		if ((Object)(object)kp == (Object)null || (Object)(object)kp.VRCPlayer == (Object)null)
		{
			return;
		}
		try
		{
			string userId = kp.VRCPlayer.GetUserId();
			if (!ShowTags || !Enabled)
			{
				if ((Object)(object)kp.KarmaTagObj != (Object)null && kp.KarmaTagObj.activeSelf)
				{
					kp.KarmaTagObj.SetActive(false);
				}
				return;
			}
			bool flag = HasAnimatedTags(userId);
			string text = (flag ? GetAnimatedTagString(userId) : GetTagString(userId));
			if ((Object)(object)kp.KarmaTagObj == (Object)null)
			{
				return;
			}
			if (string.IsNullOrEmpty(text))
			{
				if (kp.KarmaTagObj.activeSelf)
				{
					kp.KarmaTagObj.SetActive(false);
				}
				return;
			}
			if (!kp.KarmaTagObj.activeSelf)
			{
				kp.KarmaTagObj.SetActive(true);
			}
			if (flag || kp.KarmaTagText != text)
			{
				kp.KarmaTagText = text;
				kp.KarmaTag.SetText(text);
			}
		}
		catch
		{
		}
	}
}
