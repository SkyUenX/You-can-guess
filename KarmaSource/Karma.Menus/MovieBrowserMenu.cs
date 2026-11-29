using System.Collections.Generic;
using Karma.Api;
using Karma.Console;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class MovieBrowserMenu
{
	public static MenuPage Page;

	private static ButtonCategory _moviesCategory;

	private static int _currentPage;

	private static string _searchQuery = "";

	private static string _currentFilter = "All";

	private const int MoviesPerPage = 30;

	private static SingleButton _prevBtn;

	private static SingleButton _nextBtn;

	private static SingleButton _pageLabel;

	private static MenuPage _detailPage;

	private static ButtonCategory _detailActions;

	private static ButtonCategory _detailInfo;

	private static SingleButton _posterBtn;

	private static VRMApi.Movie _selectedMovie;

	private static readonly string[] Filters = new string[9] { "All", "Movie", "Movie 3D", "Movie 4K", "Series", "Anime Series Sub", "Anime Series Dub", "Anime Movies Sub", "Anime Movies Dub" };

	public static void Initialize()
	{
		VRMApi.LoadFavorites();
		Page = new MenuPage("Movies", addToPageList: true, () =>
		{
			if (!VRMApi.Fetched && !VRMApi.Fetching)
			{
				VRMApi.FetchAsync(RebuildList);
			}
		});
		ButtonCategory buttonCategory = Page.AddCategory("Browse");
		buttonCategory.AddSingleButton("Refresh\nList", () =>
		{
			VRMApi.FetchAsync(RebuildList);
		}, "Fetch latest movie list from vr-m.net");
		buttonCategory.AddSingleButton("Search", () =>
		{
			QuickMenuExtensions.InputText("Search movies by title", "Search", (string query) =>
			{
				_searchQuery = query ?? "";
				_currentPage = 0;
				RebuildList();
			});
		}, "Search for a movie by name.");
		buttonCategory.AddSingleButton("Clear\nSearch", () =>
		{
			_searchQuery = "";
			_currentPage = 0;
			RebuildList();
		}, "Clear search filter and show all movies.");
		buttonCategory.AddSingleButton("Filter\nType", () =>
		{
			CycleFilter();
		}, "Cycle content type filter: All, Movie, Anime, Series, etc.");
		buttonCategory.AddSingleButton("Favorites", () =>
		{
			MovieFavoritesMenu.Page.Open();
		}, "View your favorited movies.", showJumpBadge: true);
		_prevBtn = buttonCategory.AddSingleButton("<< Prev", () =>
		{
			if (_currentPage > 0)
			{
				_currentPage--;
				RebuildList();
			}
		}, "Previous page of movies.");
		_nextBtn = buttonCategory.AddSingleButton("Next >>", () =>
		{
			_currentPage++;
			RebuildList();
		}, "Next page of movies.");
		_pageLabel = buttonCategory.AddSingleButton("Page 1", () =>
		{
		}, "Current page.");
		_moviesCategory = Page.AddCategory("Movies");
		InitDetailPage();
	}

	private static void InitDetailPage()
	{
		_detailPage = new MenuPage("Movie Details");
		_detailInfo = _detailPage.AddCategory("Loading...");
		_detailActions = _detailPage.AddCategory("");
	}

	private static void ClearCategory(ButtonCategory cat)
	{
		foreach (SingleButton single in cat.Singles)
		{
			try
			{
				if ((Object)(object)single.GameObject != (Object)null)
				{
					Object.Destroy((Object)(object)single.GameObject);
				}
			}
			catch
			{
			}
		}
		cat.Singles.Clear();
		foreach (ToggleButton toggle in cat.Toggles)
		{
			try
			{
				if ((Object)(object)toggle.GameObject != (Object)null)
				{
					Object.Destroy((Object)(object)toggle.GameObject);
				}
			}
			catch
			{
			}
		}
		cat.Toggles.Clear();
	}

	public static void OpenDetail(VRMApi.Movie movie)
	{
		_selectedMovie = movie;
		ClearCategory(_detailActions);
		ClearCategory(_detailInfo);
		_posterBtn = null;
		string text = ((movie.Rating > 0.0) ? $"  Rating: {movie.Rating:F1}/10" : "");
		_detailInfo.SetText(movie.Title + text + "  [" + movie.TypeName + "]");
		_posterBtn = _detailInfo.AddSingleButton("Loading\nCover...", () =>
		{
		}, "Movie poster loading...");
		MovieDetails.CachedInfo cachedInfo = MovieDetails.Get(movie.Title);
		if (cachedInfo != null && cachedInfo.Fetched)
		{
			ApplyDetails(cachedInfo);
		}
		else
		{
			MovieDetails.FetchAsync(movie.Title, ApplyDetails);
		}
		bool flag = VRMApi.IsFavorite(movie.Title);
		_detailActions.AddToggleButton(flag ? "Unfavorite" : "Favorite", () =>
		{
			VRMApi.AddFavorite(movie.Title);
			VRConsole.Log("Favorited: " + movie.Title);
		}, () =>
		{
			VRMApi.RemoveFavorite(movie.Title);
			VRConsole.Log("Unfavorited: " + movie.Title);
		}, flag ? "Remove from favorites." : "Add to favorites.", saveInConfig: false, flag);
		_detailActions.AddSingleButton("Back", () =>
		{
			Page.Open();
		}, "Go back to movie list.");
		_detailPage.Open();
	}

	private static void ApplyDetails(MovieDetails.CachedInfo info)
	{
		if (info == null || _selectedMovie == null)
		{
			return;
		}
		string text = ((!string.IsNullOrEmpty(info.Year)) ? (" (" + info.Year + ")") : "");
		string text2 = ((_selectedMovie.Rating > 0.0) ? $"  Rating: {_selectedMovie.Rating:F1}/10" : "");
		_detailInfo.SetText(_selectedMovie.Title + text + text2 + "  [" + _selectedMovie.TypeName + "]");
		if (_posterBtn != null)
		{
			if ((Object)(object)info.PosterSprite != (Object)null)
			{
				_posterBtn.SetText("");
				_posterBtn.SetIcon(info.PosterSprite);
				_posterBtn.SetTooltip(_selectedMovie.Title + " poster");
			}
			else
			{
				_posterBtn.SetText("No\nCover");
			}
		}
		if (!string.IsNullOrEmpty(info.Overview))
		{
			string text3 = info.Overview;
			if (text3.Length > 200)
			{
				text3 = text3.Substring(0, 197) + "...";
			}
			_detailInfo.AddSingleButton("Info", () =>
			{
			}, text3);
		}
	}

	private static void CycleFilter()
	{
		int num = 0;
		for (int i = 0; i < Filters.Length; i++)
		{
			if (Filters[i] == _currentFilter)
			{
				num = i;
				break;
			}
		}
		num = (num + 1) % Filters.Length;
		_currentFilter = Filters[num];
		_currentPage = 0;
		VRConsole.Log("Filter: " + _currentFilter);
		RebuildList();
	}

	private static void RebuildList()
	{
		if (_moviesCategory == null)
		{
			return;
		}
		foreach (SingleButton single in _moviesCategory.Singles)
		{
			try
			{
				single.SetActive(active: false);
				if ((Object)(object)single.GameObject != (Object)null)
				{
					Object.Destroy((Object)(object)single.GameObject);
				}
			}
			catch
			{
			}
		}
		_moviesCategory.Singles.Clear();
		List<VRMApi.Movie> list;
		if (string.IsNullOrWhiteSpace(_searchQuery))
		{
			list = ((!(_currentFilter != "All")) ? VRMApi.Movies : VRMApi.ByType(_currentFilter));
		}
		else
		{
			list = VRMApi.Search(_searchQuery);
		}
		int num = (list.Count + 30 - 1) / 30;
		if (num == 0)
		{
			num = 1;
		}
		if (_currentPage >= num)
		{
			_currentPage = num - 1;
		}
		int num2 = _currentPage * 30;
		int num3 = num2 + 30;
		if (num3 > list.Count)
		{
			num3 = list.Count;
		}
		for (int i = num2; i < num3; i++)
		{
			VRMApi.Movie movie = list[i];
			string text = movie.Title;
			if (text.Length > 18)
			{
				text = text.Substring(0, 16) + "..";
			}
			string text2 = (VRMApi.IsFavorite(movie.Title) ? " *" : "");
			string text3 = ((movie.Rating > 0.0) ? $" ({movie.Rating:F1})" : "");
			_moviesCategory.AddSingleButton(text + text2, () =>
			{
				OpenDetail(movie);
			}, movie.Title + text3 + " - " + movie.TypeName);
		}
		try
		{
			_pageLabel?.SetText($"Page {_currentPage + 1}/{num}\n{_currentFilter}");
		}
		catch
		{
		}
		try
		{
			_prevBtn?.SetActive(_currentPage > 0);
		}
		catch
		{
		}
		try
		{
			_nextBtn?.SetActive(_currentPage < num - 1);
		}
		catch
		{
		}
	}
}
