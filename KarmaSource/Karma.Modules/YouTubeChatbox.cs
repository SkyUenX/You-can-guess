using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Karma.Console;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

internal static class YouTubeChatbox
{
	public const int Width = 32;

	public const int Height = 16;

	public const int Fps = 10;

	public const double MaxMinutes = 30.0;

	private static CancellationTokenSource _cts;

	private static readonly HttpClient _http = MakeHttp();

	private static readonly ConcurrentQueue<string> _console = new ConcurrentQueue<string>();

	public static string Status { get; private set; } = "";

	public static bool Busy => _cts != null;

	private static HttpClient MakeHttp()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromMinutes(5.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
		return httpClient;
	}

	public static void LoadFromClipboard()
	{
		string text = (GUIUtility.systemCopyBuffer ?? "").Trim();
		if (!text.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			Say("copy a YouTube link first (clipboard has no link)");
		}
		else
		{
			Load(text);
		}
	}

	public static void Load(string url)
	{
		url = (url ?? "").Trim();
		if (url.Length == 0)
		{
			return;
		}
		Cancel();
		CancellationTokenSource cts = new CancellationTokenSource();
		_cts = cts;
		Task.Run(async () =>
		{
			string file = null;
			try
			{
				Say("resolving " + url);
				string url2 = await Resolve(url, cts.Token);
				file = Path.Combine(Path.GetTempPath(), "Karma-chatbox-video-" + Guid.NewGuid().ToString("N") + ".mp4");
				Say("downloading");
				await Download(url2, file, cts.Token);
				Say("decoding");
				int lastPct = -1;
				MfFrames.Result result = MfFrames.Decode(file, 32, 16, 10, 1.3812154696132597, () => cts.IsCancellationRequested || cts.Token.IsCancellationRequested, (double t) =>
				{
					if (t > 1800.0)
					{
						cts.Cancel();
					}
					int num = (int)t / 30;
					if (num != lastPct)
					{
						lastPct = num;
						Status = $"decoding {t / 60.0:0}:{(int)t % 60:00}";
					}
				});
				if (result.Count == 0)
				{
					throw new Exception("no video frames decoded");
				}
				ChatboxClip chatboxClip = new ChatboxClip
				{
					Name = Title(url),
					Width = 32,
					Height = 16,
					Fps = 10,
					Count = result.Count,
					Bits = ChatboxVideo.Dither(result.Frames, 32, 16)
				};
				if (!cts.IsCancellationRequested || !(result.Seconds < 1800.0))
				{
					Say($"ready: {chatboxClip.Count} frames ({chatboxClip.Length / 60f:0}:{(int)chatboxClip.Length % 60:00})");
					ChatboxVideo.PlayFromAnyThread(chatboxClip);
				}
			}
			catch (OperationCanceledException)
			{
				Say("cancelled");
			}
			catch (Exception ex2)
			{
				Say("failed: " + ex2.Message);
			}
			finally
			{
				if (file != null)
				{
					try
					{
						File.Delete(file);
					}
					catch
					{
					}
				}
				Interlocked.CompareExchange(ref _cts, null, cts);
			}
		});
	}

	public static void Cancel()
	{
		CancellationTokenSource cancellationTokenSource = Interlocked.Exchange(ref _cts, null);
		try
		{
			cancellationTokenSource?.Cancel();
		}
		catch
		{
		}
	}

	private static void Say(string s)
	{
		Status = s;
		MelonLogger.Msg("[Karma] youtube chatbox: " + s);
		_console.Enqueue("YouTube chatbox: " + s);
	}

	public static void Pump()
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
	}

	private static string Title(string url)
	{
		int num = url.IndexOf("v=", StringComparison.Ordinal);
		if (num >= 0)
		{
			string text = url.Substring(num + 2);
			int num2 = text.IndexOf('&');
			return "YouTube " + ((num2 > 0) ? text.Substring(0, num2) : text);
		}
		int num3 = url.IndexOf("youtu.be/", StringComparison.OrdinalIgnoreCase);
		if (num3 >= 0)
		{
			string text2 = url.Substring(num3 + 9);
			int num4 = text2.IndexOfAny(new char[3] { '?', '&', '/' });
			return "YouTube " + ((num4 > 0) ? text2.Substring(0, num4) : text2);
		}
		if (url.Length <= 40)
		{
			return url;
		}
		return url.Substring(0, 40) + "...";
	}

	private static string YtDlp()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "LocalLow");
		string text2 = Path.Combine(text, "VRChat", "VRChat", "Tools", "yt-dlp.exe");
		if (File.Exists(text2))
		{
			return text2;
		}
		return "yt-dlp";
	}

	private static async Task<string> Resolve(string url, CancellationToken ct)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(YtDlp())
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		string[] array = new string[5] { "--no-config-locations", "-g", "-f", "18/worst[ext=mp4][vcodec^=avc1]/worst[ext=mp4]", url };
		foreach (string item in array)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		Process p = Process.Start(processStartInfo) ?? throw new Exception("yt-dlp didn't start");
		try
		{
			Task<string> task = p.StandardOutput.ReadToEndAsync();
			Task<string> errors = p.StandardError.ReadToEndAsync();
			using (ct.Register(() =>
			{
				try
				{
					p.Kill();
				}
				catch
				{
				}
			}))
			{
				if (!p.WaitForExit(90000))
				{
					try
					{
						p.Kill();
					}
					catch
					{
					}
					throw new Exception("yt-dlp timed out");
				}
			}
			ct.ThrowIfCancellationRequested();
			string text = (await task).Trim().Split('\n')[0].Trim();
			if (!text.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = (await errors).Trim();
				int num = text2.LastIndexOf('\n');
				throw new Exception("yt-dlp: " + ((num >= 0) ? text2.Substring(num + 1) : text2));
			}
			return text;
		}
		finally
		{
			if (p != null)
			{
				((IDisposable)p).Dispose();
			}
		}
	}

	private static async Task Download(string url, string file, CancellationToken ct)
	{
		using HttpResponseMessage resp = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
		resp.EnsureSuccessStatusCode();
		long? total = resp.Content.Headers.ContentLength;
		using Stream src = await resp.Content.ReadAsStreamAsync(ct);
		using FileStream dst = File.Create(file);
		byte[] buf = new byte[65536];
		long got = 0L;
		int lastPct = -1;
		while (true)
		{
			int num;
			int n = (num = await src.ReadAsync(buf, 0, buf.Length, ct));
			if (num <= 0)
			{
				break;
			}
			await dst.WriteAsync(buf, 0, n, ct);
			got += n;
			int num2 = (int)((total > 0) ? (got * 100 / total.Value) : (got >> 20));
			if (num2 != lastPct)
			{
				lastPct = num2;
				Status = ((total > 0) ? $"downloading {num2}%" : $"downloading {num2} MB");
			}
		}
	}
}
