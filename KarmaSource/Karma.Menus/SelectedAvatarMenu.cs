using System;
using System.Collections;
using System.IO;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppVRC.Core;
using Karma.Api;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Modules;
using MelonLoader;
using UnityEngine.Networking;

namespace Karma.Menus;

internal class SelectedAvatarMenu
{
	public static MenuPage Page;

	public static Types.Avatar SelectedAvatar;

	public static ToggleButton Favorite;

	public static ToggleButton Whitelist;

	public static ToggleButton Blacklist;

	private static bool IsBlacklisted;

	private static bool IsWhitelisted;

	private static bool IsFavorite;

	private static IEnumerator DownloadCoroutine(string avatarId, string avatarName, string url)
	{
		string text = Ripping.Source(avatarId);
		if (text != null)
		{
			VRConsole.Log("VRCA already saved: " + text);
			yield break;
		}
		string text2 = Ripping.FindInUnityCache();
		if (text2 != null)
		{
			string text3 = Ripping.SaveBundle(avatarId, avatarName, text2);
			VRConsole.Log((text3 != null) ? ("VRCA saved (from Unity cache): " + text3) : "VRCA copy failed.");
			yield break;
		}
		VRConsole.Log("Downloading VRCA for: " + avatarName);
		UnityWebRequest req = UnityWebRequest.Get(url);
		req.SetRequestHeader("User-Agent", "VRC.Core.BestHTTP");
		try
		{
			string authToken = ApiCredentials.authToken;
			if (!string.IsNullOrEmpty(authToken))
			{
				req.SetRequestHeader("Cookie", "auth=" + authToken);
			}
		}
		catch
		{
		}
		yield return req.SendWebRequest();
		if ((int)req.result == 1)
		{
			try
			{
				string text4 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "rips");
				Directory.CreateDirectory(text4);
				string text5 = string.Concat((avatarName ?? avatarId).Split(Path.GetInvalidFileNameChars()));
				string text6 = Path.Combine(text4, text5 + ".vrca");
				File.WriteAllBytes(text6, Il2CppArrayBase<byte>.op_Implicit((Il2CppArrayBase<byte>)(object)req.downloadHandler.data));
				Ripping.AssetCache[avatarId] = text6;
				MelonLogger.Msg("[Karma] VRCA downloaded: " + text6);
				VRConsole.Log("VRCA downloaded: " + text6);
				yield break;
			}
			catch (Exception ex)
			{
				VRConsole.Log("VRCA save failed: " + ex.Message);
				yield break;
			}
		}
		MelonLogger.Warning("[Karma] VRCA download failed: " + req.error);
		VRConsole.Log("VRCA download failed: " + req.error);
	}

	private static void DownloadVrca(string avatarId, string avatarName, string url)
	{
		Ripping.AddToCache(avatarId, url);
		MelonCoroutines.Start(DownloadCoroutine(avatarId, avatarName, url));
	}

	private static IEnumerator RipAndWearCoroutine(string avatarId, string avatarName, string url, string thumbnailUrl)
	{
		string text = Ripping.Source(avatarId);
		if (text == null)
		{
			VRConsole.Log("Ripping avatar...");
			if (!string.IsNullOrEmpty(url))
			{
				Ripping.AddToCache(avatarId, url);
			}
			string text2 = Ripping.FindInUnityCache();
			if (text2 != null)
			{
				text = Ripping.SaveBundle(avatarId, avatarName, text2);
			}
			else if (!string.IsNullOrEmpty(url))
			{
				UnityWebRequest req = UnityWebRequest.Get(url);
				req.SetRequestHeader("User-Agent", "VRC.Core.BestHTTP");
				try
				{
					string authToken = ApiCredentials.authToken;
					if (!string.IsNullOrEmpty(authToken))
					{
						req.SetRequestHeader("Cookie", "auth=" + authToken);
					}
				}
				catch
				{
				}
				yield return req.SendWebRequest();
				if ((int)req.result != 1)
				{
					VRConsole.Log("Rip failed: " + req.error);
					yield break;
				}
				try
				{
					string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "rips");
					Directory.CreateDirectory(text3);
					string text4 = string.Concat(avatarName.Split(Path.GetInvalidFileNameChars()));
					text = Path.Combine(text3, text4 + ".vrca");
					File.WriteAllBytes(text, Il2CppArrayBase<byte>.op_Implicit((Il2CppArrayBase<byte>)(object)req.downloadHandler.data));
					Ripping.AssetCache[avatarId] = text;
				}
				catch (Exception ex)
				{
					VRConsole.Log("Rip failed: " + ex.Message);
					yield break;
				}
			}
		}
		if (text == null || !File.Exists(text))
		{
			VRConsole.Log("No VRCA — try Download VRCA first.");
		}
		else
		{
			yield return HotswapUploader.RipUploadAndWear(text, avatarId, avatarName, thumbnailUrl);
		}
	}

	public static void Tick()
	{
	}

	public static void Open(Types.Avatar avatar)
	{
		SelectedAvatar = avatar;
		Page.Open();
		IsBlacklisted = AvatarBlacklist.AllAvatars.Any((Types.Avatar Avi) => Avi.id == avatar.id);
		IsWhitelisted = AvatarWhitelist.AllAvatars.Any((Types.Avatar Avi) => Avi.id == avatar.id);
		IsFavorite = AvatarFavorites.KarmaFavorites.Json.Any((Types.AvatarJson Avi) => Avi.Id == avatar.id);
		Blacklist.SetToggleState(IsBlacklisted, invoke: false);
		Whitelist.SetToggleState(IsWhitelisted, invoke: false);
		Favorite.SetToggleState(IsFavorite, invoke: false);
	}

	public static void Initialize()
	{
		Page = new MenuPage("Selected Avatar");
		ButtonCategory buttonCategory = Page.AddCategory("");
		Favorite = buttonCategory.AddToggleButton("Favorite", () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			//IL_0036: Expected Obj, but got Unknown
			ApiAvatar val = new ApiAvatar
			{
				id = SelectedAvatar.id
			};
			((ApiContentModel<ApiAvatar>)val).name = SelectedAvatar.name;
			((ApiContentModel<ApiAvatar>)val).thumbnailImageUrl = SelectedAvatar.thumbnailImageUrl;
			ApiAvatar apiAvatar = val;
			AvatarFavorites.KarmaFavorites.AddOrRemove(apiAvatar);
		}, () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			//IL_0036: Expected Obj, but got Unknown
			ApiAvatar val = new ApiAvatar
			{
				id = SelectedAvatar.id
			};
			((ApiContentModel<ApiAvatar>)val).name = SelectedAvatar.name;
			((ApiContentModel<ApiAvatar>)val).thumbnailImageUrl = SelectedAvatar.thumbnailImageUrl;
			ApiAvatar apiAvatar = val;
			AvatarFavorites.KarmaFavorites.AddOrRemove(apiAvatar);
		}, "Save the avatar in your karma favorite list.");
		Whitelist = buttonCategory.AddToggleButton("Whitelist", () =>
		{
			if (IsBlacklisted)
			{
				Blacklist.SetToggleState(state: false, invoke: true);
			}
			AvatarWhitelist.Add(SelectedAvatar);
			IsWhitelisted = true;
		}, () =>
		{
			AvatarWhitelist.Remove(SelectedAvatar);
			IsWhitelisted = false;
		}, "Whitelist this avatar.");
		Blacklist = buttonCategory.AddToggleButton("Blacklisted", () =>
		{
			if (IsWhitelisted)
			{
				Whitelist.SetToggleState(state: false, invoke: true);
			}
			AvatarBlacklist.Add(SelectedAvatar);
			IsBlacklisted = true;
		}, () =>
		{
			AvatarBlacklist.Remove(SelectedAvatar);
			IsBlacklisted = false;
		}, "Blacklist this avatar.");
		buttonCategory.AddSingleButton("Hotswap\nUpload", () =>
		{
			MelonCoroutines.Start(RipAndWearCoroutine(SelectedAvatar.id, SelectedAvatar.name ?? SelectedAvatar.id, SelectedAvatar.assetUrl, SelectedAvatar.thumbnailImageUrl));
		}, "Rips the avatar's .vrca, uploads it to your VRChat account as a private avatar, then wears it.");
		buttonCategory.AddSingleButton("Download\nVRCA", () =>
		{
			string assetUrl = SelectedAvatar.assetUrl;
			if (string.IsNullOrEmpty(assetUrl))
			{
				VRConsole.Log("No asset URL for this avatar.");
			}
			else
			{
				DownloadVrca(SelectedAvatar.id, SelectedAvatar.name ?? SelectedAvatar.id, assetUrl);
			}
		}, "Downloads the avatar's .vrca asset bundle to %APPDATA%\\Karma\\rips\\.");
	}
}
