using System.Collections.Generic;
using Karma.Api;
using Karma.Modules;
using UnityEngine;

namespace Karma.Menus;

internal class MovieFavoritesMenu
{
	public static MenuPage Page;

	private static ButtonCategory _favCategory;

	public static void Initialize()
	{
		Page = new MenuPage("Favorite Movies", addToPageList: true, RebuildList);
		ButtonCategory buttonCategory = Page.AddCategory("");
		buttonCategory.AddSingleButton("Refresh", () =>
		{
			RebuildList();
		}, "Refresh favorites list.");
		buttonCategory.AddSingleButton("Back to\nMovies", () =>
		{
			MovieBrowserMenu.Page.Open();
		}, "Go back to the movie browser.", showJumpBadge: true);
		_favCategory = Page.AddCategory("Favorites");
	}

	public static void RebuildList()
	{
		if (_favCategory == null)
		{
			return;
		}
		foreach (SingleButton single in _favCategory.Singles)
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
		_favCategory.Singles.Clear();
		List<VRMApi.Movie> favorites = VRMApi.GetFavorites();
		if (favorites.Count == 0)
		{
			_favCategory.SetText("No favorites yet - browse movies and add some!");
			return;
		}
		_favCategory.SetText($"Favorites ({favorites.Count})");
		foreach (VRMApi.Movie movie in favorites)
		{
			string text = movie.Title;
			if (text.Length > 18)
			{
				text = text.Substring(0, 16) + "..";
			}
			string text2 = ((movie.Rating > 0.0) ? $" ({movie.Rating:F1})" : "");
			_favCategory.AddSingleButton(text, () =>
			{
				MovieBrowserMenu.OpenDetail(movie);
			}, movie.Title + text2);
		}
	}
}
