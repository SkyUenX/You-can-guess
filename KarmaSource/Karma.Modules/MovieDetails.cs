using System;
using System.Collections;
using System.Collections.Generic;
using MelonLoader;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace Karma.Modules;

internal static class MovieDetails
{
	public class CachedInfo
	{
		public string Overview;

		public string Year;

		public string PosterUrl;

		public Texture2D PosterTex;

		public Sprite PosterSprite;

		public bool Fetched;

		public bool Fetching;
	}

	private static readonly Dictionary<string, CachedInfo> _cache = new Dictionary<string, CachedInfo>(StringComparer.OrdinalIgnoreCase);

	public static CachedInfo Get(string title)
	{
		if (!_cache.TryGetValue(title, out var value))
		{
			return null;
		}
		return value;
	}

	public static void FetchAsync(string title, Action<CachedInfo> onDone)
	{
		if (_cache.TryGetValue(title, out var value))
		{
			if (value.Fetched)
			{
				onDone?.Invoke(value);
				return;
			}
			if (value.Fetching)
			{
				return;
			}
		}
		CachedInfo cachedInfo = new CachedInfo
		{
			Fetching = true
		};
		_cache[title] = cachedInfo;
		MelonCoroutines.Start(FetchCoroutine(title, cachedInfo, onDone));
	}

	private static IEnumerator FetchCoroutine(string title, CachedInfo info, Action<CachedInfo> onDone)
	{
		string text = title.Replace("[4K]", "").Replace("[3D]", "").Trim();
		string encoded = UnityWebRequest.EscapeURL(text);
		UnityWebRequest searchReq = UnityWebRequest.Get("https://itunes.apple.com/search?term=" + encoded + "&media=movie&limit=1");
		yield return searchReq.SendWebRequest();
		if ((int)searchReq.result == 1)
		{
			try
			{
				if (JObject.Parse(searchReq.downloadHandler.text)["results"] is JArray { Count: >0 } jArray)
				{
					JToken jToken = jArray[0];
					info.Overview = jToken["longDescription"]?.ToString() ?? jToken["shortDescription"]?.ToString() ?? "";
					info.Year = jToken["releaseDate"]?.ToString();
					if (!string.IsNullOrEmpty(info.Year) && info.Year.Length >= 4)
					{
						info.Year = info.Year.Substring(0, 4);
					}
					string text2 = jToken["artworkUrl100"]?.ToString();
					if (!string.IsNullOrEmpty(text2))
					{
						info.PosterUrl = text2.Replace("100x100bb", "600x600bb");
					}
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(info.PosterUrl))
		{
			UnityWebRequest omdbReq = UnityWebRequest.Get("https://www.omdbapi.com/?t=" + encoded + "&apikey=bf2db76c");
			yield return omdbReq.SendWebRequest();
			if ((int)omdbReq.result == 1)
			{
				try
				{
					JObject jObject = JObject.Parse(omdbReq.downloadHandler.text);
					if (jObject["Response"]?.ToString() == "True")
					{
						if (string.IsNullOrEmpty(info.Overview))
						{
							info.Overview = jObject["Plot"]?.ToString() ?? "";
						}
						if (string.IsNullOrEmpty(info.Year))
						{
							info.Year = jObject["Year"]?.ToString() ?? "";
						}
						string text3 = jObject["Poster"]?.ToString();
						if (!string.IsNullOrEmpty(text3) && text3 != "N/A")
						{
							info.PosterUrl = text3;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (!string.IsNullOrEmpty(info.PosterUrl))
		{
			UnityWebRequest omdbReq = UnityWebRequestTexture.GetTexture(info.PosterUrl);
			yield return omdbReq.SendWebRequest();
			if ((int)omdbReq.result == 1)
			{
				Texture2D content = DownloadHandlerTexture.GetContent(omdbReq);
				if ((Object)(object)content != (Object)null)
				{
					info.PosterTex = content;
					info.PosterSprite = Sprite.Create(content, new Rect(0f, 0f, (float)((Texture)content).width, (float)((Texture)content).height), new Vector2(0.5f, 0.5f));
				}
			}
		}
		info.Fetched = true;
		info.Fetching = false;
		try
		{
			onDone?.Invoke(info);
		}
		catch
		{
		}
	}
}
