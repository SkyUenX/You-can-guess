using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Karma.Core;
using MelonLoader;

namespace Karma.Modules;

internal static class UrlResolver
{
	private static string _ytdlpPath;

	private static bool _checked;

	private static readonly HttpClient _http = MakeHttp();

	private static readonly Regex VideoUrlPattern = new Regex("(?:src|href|url|source|file)\\s*[=:]\\s*[\"']?(https?://[^\\s\"'<>]+\\.(?:mp4|m3u8|webm|mpd|ts)(?:\\?[^\\s\"'<>]*)?)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex VideoSrcPattern = new Regex("<(?:source|video)[^>]+src\\s*=\\s*[\"'](https?://[^\\s\"'<>]+)[\"']", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex JsonUrlPattern = new Regex("\"(https?://[^\"\\\\]+\\.(?:mp4|m3u8|webm|mpd)(?:\\?[^\"\\\\]*)?)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static string _pendingResult;

	private static Action<string> _pendingSuccess;

	private static string _pendingErrorMsg;

	private static Action<string> _pendingError;

	private static string YtDlpPath
	{
		get
		{
			if (!_checked)
			{
				_checked = true;
				string text = Path.Combine(Directory.GetCurrentDirectory(), "UserData", "Karma", "Native", "yt-dlp.exe");
				if (File.Exists(text))
				{
					_ytdlpPath = text;
				}
				else
				{
					string text2 = Path.Combine(Directories.KarmaPath, "Native", "yt-dlp.exe");
					if (File.Exists(text2))
					{
						_ytdlpPath = text2;
					}
				}
				if (_ytdlpPath != null)
				{
					MelonLogger.Msg("[Karma] yt-dlp found: " + _ytdlpPath);
				}
				else
				{
					MelonLogger.Warning("[Karma] yt-dlp not found");
				}
			}
			return _ytdlpPath;
		}
	}

	public static bool Available => true;

	private static HttpClient MakeHttp()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = true,
			MaxAutomaticRedirections = 10
		});
		httpClient.Timeout = TimeSpan.FromSeconds(20.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
		return httpClient;
	}

	public static bool NeedsResolve(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		if (url.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) || url.EndsWith(".webm", StringComparison.OrdinalIgnoreCase) || url.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase) || url.EndsWith(".mpd", StringComparison.OrdinalIgnoreCase) || url.EndsWith(".ts", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	public static void ResolveAsync(string url, Action<string> onSuccess, Action<string> onError)
	{
		Task.Run(async () =>
		{
			try
			{
				string text = TryVrcResolver(url);
				if (!string.IsNullOrEmpty(text))
				{
					_pendingResult = text;
					_pendingSuccess = onSuccess;
				}
				else
				{
					text = await TryHttpScrape(url);
					if (!string.IsNullOrEmpty(text))
					{
						_pendingResult = text;
						_pendingSuccess = onSuccess;
					}
					else
					{
						if (YtDlpPath != null)
						{
							text = TryYtDlp(url);
							if (!string.IsNullOrEmpty(text))
							{
								_pendingResult = text;
								_pendingSuccess = onSuccess;
								return;
							}
						}
						_pendingErrorMsg = "Could not resolve video URL";
						_pendingError = onError;
					}
				}
			}
			catch (Exception ex)
			{
				_pendingErrorMsg = ex.Message;
				_pendingError = onError;
			}
		});
	}

	private static string TryVrcResolver(string url)
	{
		return null;
	}

	private static async Task<string> TryHttpScrape(string url)
	{
		_ = 1;
		try
		{
			HttpResponseMessage httpResponseMessage = await _http.GetAsync(url);
			string text = httpResponseMessage.RequestMessage?.RequestUri?.AbsoluteUri;
			if (!string.IsNullOrEmpty(text) && text != url && IsDirectVideo(text))
			{
				MelonLogger.Msg("[Karma] HTTP redirect to video: " + text.Substring(0, Math.Min(80, text.Length)));
				return text;
			}
			string text2 = httpResponseMessage.Content.Headers.ContentType?.MediaType ?? "";
			if (text2.StartsWith("video/") || text2 == "application/x-mpegURL" || text2 == "application/vnd.apple.mpegurl")
			{
				string result = httpResponseMessage.RequestMessage?.RequestUri?.AbsoluteUri ?? url;
				MelonLogger.Msg("[Karma] Direct video content-type: " + text2);
				return result;
			}
			if (!text2.Contains("text") && !text2.Contains("html") && !text2.Contains("json"))
			{
				return null;
			}
			string text3 = await httpResponseMessage.Content.ReadAsStringAsync();
			if (string.IsNullOrEmpty(text3))
			{
				return null;
			}
			Match match = VideoUrlPattern.Match(text3);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				MelonLogger.Msg("[Karma] Scraped video URL: " + value.Substring(0, Math.Min(80, value.Length)));
				return value;
			}
			match = VideoSrcPattern.Match(text3);
			if (match.Success)
			{
				string value2 = match.Groups[1].Value;
				MelonLogger.Msg("[Karma] Scraped <source> URL: " + value2.Substring(0, Math.Min(80, value2.Length)));
				return value2;
			}
			match = JsonUrlPattern.Match(text3);
			if (match.Success)
			{
				string value3 = match.Groups[1].Value;
				MelonLogger.Msg("[Karma] Scraped JSON video URL: " + value3.Substring(0, Math.Min(80, value3.Length)));
				return value3;
			}
			MelonLogger.Warning("[Karma] HTTP scrape: no video URL found in page (" + text3.Length + " chars)");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] HTTP scrape failed: " + ex.Message);
		}
		return null;
	}

	private static bool IsDirectVideo(string url)
	{
		string text = url.ToLowerInvariant();
		int num = text.IndexOf('?');
		string text2 = ((num >= 0) ? text.Substring(0, num) : text);
		if (!text2.EndsWith(".mp4") && !text2.EndsWith(".m3u8") && !text2.EndsWith(".webm") && !text2.EndsWith(".mpd"))
		{
			return text2.EndsWith(".ts");
		}
		return true;
	}

	private static string TryYtDlp(string url)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = YtDlpPath,
				Arguments = "--get-url --no-warnings --no-playlist -f \"best[ext=mp4]/best\" \"" + url.Replace("\"", "") + "\"",
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			});
			string text = process.StandardOutput.ReadToEnd().Trim();
			string text2 = process.StandardError.ReadToEnd().Trim();
			process.WaitForExit(30000);
			if (process.ExitCode == 0 && !string.IsNullOrEmpty(text))
			{
				string text3 = text.Split('\n')[0].Trim();
				if (text3.StartsWith("http"))
				{
					MelonLogger.Msg("[Karma] yt-dlp resolved: " + text3.Substring(0, Math.Min(80, text3.Length)));
					return text3;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				MelonLogger.Warning("[Karma] yt-dlp: " + text2.Substring(0, Math.Min(200, text2.Length)));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] yt-dlp failed: " + ex.Message);
		}
		return null;
	}

	public static void FlushCallback()
	{
		if (_pendingSuccess != null)
		{
			Action<string> pendingSuccess = _pendingSuccess;
			string pendingResult = _pendingResult;
			_pendingSuccess = null;
			_pendingResult = null;
			try
			{
				pendingSuccess(pendingResult);
			}
			catch
			{
			}
		}
		if (_pendingError != null)
		{
			Action<string> pendingError = _pendingError;
			string pendingErrorMsg = _pendingErrorMsg;
			_pendingError = null;
			_pendingErrorMsg = null;
			try
			{
				pendingError(pendingErrorMsg);
			}
			catch
			{
			}
		}
	}
}
