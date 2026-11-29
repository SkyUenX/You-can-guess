using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Karma.Core;
using MelonLoader;
using Newtonsoft.Json.Linq;

namespace Karma.Modules;

internal static class VRMApi
{
	public class Movie
	{
		public string Title { get; set; }

		public double Rating { get; set; }

		public int Type { get; set; }

		public string TypeName
		{
			get
			{
				if (Type >= 0 && Type < ContentTypeNames.Length)
				{
					return ContentTypeNames[Type];
				}
				return "Unknown";
			}
		}

		public string StreamUrl => "https://vr-m.net/" + Uri.EscapeDataString(Title);
	}

	private static readonly HttpClient _http = MakeHttp();

	private static List<Movie> _movies = new List<Movie>();

	private static List<string> _categories = new List<string>();

	private static HashSet<string> _favorites = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static bool _fetched;

	private static bool _fetching;

	private static readonly string[] ContentTypeNames = new string[9] { "Movie", "Movie 3D", "Movie 4K", "Series", "Anime Series Sub", "Anime Series Dub", "Anime Movies Sub", "Anime Movies Dub", "Audio Books" };

	private static Action _pendingCallback;

	private static string FavoritesPath => Path.Combine(Directories.KarmaPath, "favorites.txt");

	public static List<Movie> Movies => _movies;

	public static List<string> Categories => _categories;

	public static bool Fetched => _fetched;

	public static bool Fetching => _fetching;

	private static HttpClient MakeHttp()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(20.0);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
		return httpClient;
	}

	public static void FetchAsync(Action onDone = null)
	{
		if (_fetching)
		{
			return;
		}
		_fetching = true;
		Task.Run(async () =>
		{
			try
			{
				JObject jObject = JObject.Parse(await _http.GetStringAsync("https://vr-m.net"));
				List<string> list = new List<string>();
				if (jObject["availableContentTypes"] is JArray jArray)
				{
					foreach (JToken item in jArray)
					{
						list.Add(item.ToString());
					}
				}
				List<Movie> list2 = new List<Movie>();
				if (jObject["results"] is JArray jArray2)
				{
					foreach (JToken item2 in jArray2)
					{
						list2.Add(new Movie
						{
							Title = (item2["title"]?.ToString() ?? ""),
							Rating = (item2["rating"]?.Value<double>() ?? 0.0),
							Type = (item2["type"]?.Value<int>() ?? 0)
						});
					}
				}
				_categories = list;
				_movies = list2;
				_fetched = true;
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] VR-M fetch failed: " + ex.Message);
			}
			finally
			{
				_fetching = false;
				_pendingCallback = onDone;
			}
		});
	}

	public static void FlushCallback()
	{
		Action pendingCallback = _pendingCallback;
		if (pendingCallback == null)
		{
			return;
		}
		_pendingCallback = null;
		try
		{
			pendingCallback();
		}
		catch
		{
		}
	}

	public static List<Movie> Search(string query)
	{
		if (string.IsNullOrWhiteSpace(query))
		{
			return _movies;
		}
		string value = query.ToLowerInvariant();
		List<Movie> list = new List<Movie>();
		foreach (Movie movie in _movies)
		{
			if (movie.Title.ToLowerInvariant().Contains(value))
			{
				list.Add(movie);
			}
		}
		return list;
	}

	public static List<Movie> ByType(string typeName)
	{
		if (string.IsNullOrWhiteSpace(typeName) || typeName == "All")
		{
			return _movies;
		}
		List<Movie> list = new List<Movie>();
		foreach (Movie movie in _movies)
		{
			if (movie.TypeName == typeName)
			{
				list.Add(movie);
			}
		}
		return list;
	}

	public static void LoadFavorites()
	{
		_favorites.Clear();
		try
		{
			if (!File.Exists(FavoritesPath))
			{
				return;
			}
			string[] array = File.ReadAllLines(FavoritesPath);
			foreach (string text in array)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					_favorites.Add(text.Trim());
				}
			}
		}
		catch
		{
		}
	}

	private static void SaveFavorites()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FavoritesPath));
			File.WriteAllLines(FavoritesPath, _favorites);
		}
		catch
		{
		}
	}

	public static bool IsFavorite(string title)
	{
		return _favorites.Contains(title);
	}

	public static void AddFavorite(string title)
	{
		_favorites.Add(title);
		SaveFavorites();
	}

	public static void RemoveFavorite(string title)
	{
		_favorites.Remove(title);
		SaveFavorites();
	}

	public static void ToggleFavorite(string title)
	{
		if (_favorites.Contains(title))
		{
			_favorites.Remove(title);
		}
		else
		{
			_favorites.Add(title);
		}
		SaveFavorites();
	}

	public static List<Movie> GetFavorites()
	{
		List<Movie> list = new List<Movie>();
		foreach (Movie movie in _movies)
		{
			if (_favorites.Contains(movie.Title))
			{
				list.Add(movie);
			}
		}
		foreach (string favorite in _favorites)
		{
			bool flag = false;
			foreach (Movie movie2 in _movies)
			{
				if (string.Equals(movie2.Title, favorite, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new Movie
				{
					Title = favorite,
					Rating = 0.0,
					Type = 0
				});
			}
		}
		return list;
	}
}
