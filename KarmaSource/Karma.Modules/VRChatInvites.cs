using System;
using System.Net.Http;
using System.Net.Http.Headers;
using Il2CppVRC.Core;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Modules;

internal class VRChatInvites
{
	public static void SendInvite(string userId, string instanceId, string worldName)
	{
		var value = new
		{
			instanceId = instanceId,
			worldId = instanceId,
			worldName = worldName
		};
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseCookies = true;
		httpClientHandler.CookieContainer.SetCookies(new Uri("https://api.vrchat.cloud/api/1/invite/" + userId), "apiKey=JlE5Jldo5Jibnk5O5hTx6XVqsJu4WJ26");
		httpClientHandler.CookieContainer.SetCookies(new Uri("https://api.vrchat.cloud/api/1/invite/" + userId), "auth=" + ApiCredentials.authToken);
		HttpClient httpClient = new HttpClient(httpClientHandler);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
		httpClient.DefaultRequestHeaders.ExpectContinue = true;
		httpRequestMessage.RequestUri = new Uri("https://api.vrchat.cloud/api/1/invite/" + userId);
		httpRequestMessage.Headers.Add("Host", "api.vrchat.cloud");
		httpRequestMessage.Headers.Add("X-Client-Version", "2021.4.2p2-1160--Release");
		httpRequestMessage.Headers.Add("X-Platform", "standalonewindows");
		httpRequestMessage.Headers.Add("User-Agent", "Transmtn-Pipeline");
		httpRequestMessage.Method = HttpMethod.Post;
		httpRequestMessage.Content = new StringContent(JsonConvert.SerializeObject(value, Formatting.Indented));
		httpRequestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
		httpClient.SendAsync(httpRequestMessage);
	}

	public static void RequestInvite(string userId)
	{
		var value = new
		{
			platform = "standalonewindows"
		};
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseCookies = true;
		httpClientHandler.CookieContainer.SetCookies(new Uri("https://api.vrchat.cloud/api/1/requestInvite/" + userId), "apiKey=JlE5Jldo5Jibnk5O5hTx6XVqsJu4WJ26");
		httpClientHandler.CookieContainer.SetCookies(new Uri("https://api.vrchat.cloud/api/1/requestInvite/" + userId), "auth=" + ApiCredentials.authToken);
		HttpClient httpClient = new HttpClient(httpClientHandler);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
		httpClient.DefaultRequestHeaders.ExpectContinue = true;
		httpRequestMessage.RequestUri = new Uri("https://api.vrchat.cloud/api/1/requestInvite/" + userId);
		httpRequestMessage.Headers.Add("Host", "api.vrchat.cloud");
		httpRequestMessage.Headers.Add("X-Client-Version", "2021.4.2p2-1160--Release");
		httpRequestMessage.Headers.Add("X-Platform", "standalonewindows");
		httpRequestMessage.Headers.Add("User-Agent", "Transmtn-Pipeline");
		httpRequestMessage.Method = HttpMethod.Post;
		httpRequestMessage.Content = new StringContent(JsonConvert.SerializeObject(value, Formatting.Indented));
		httpRequestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
		httpClient.SendAsync(httpRequestMessage);
	}

	public static void RespondToInviteRequest(string notificationId, string message)
	{
		var value = new { message };
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseCookies = true;
		httpClientHandler.CookieContainer.SetCookies(new Uri("https://api.vrchat.cloud/api/1/message/" + notificationId + "/requestResponse"), "apiKey=JlE5Jldo5Jibnk5O5hTx6XVqsJu4WJ26");
		httpClientHandler.CookieContainer.SetCookies(new Uri("https://api.vrchat.cloud/api/1/message/" + notificationId + "/requestResponse"), "auth=" + ApiCredentials.authToken);
		HttpClient httpClient = new HttpClient(httpClientHandler);
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
		httpClient.DefaultRequestHeaders.ExpectContinue = true;
		httpRequestMessage.RequestUri = new Uri("https://api.vrchat.cloud/api/1/message/" + notificationId + "/requestResponse");
		httpRequestMessage.Headers.Add("Host", "api.vrchat.cloud");
		httpRequestMessage.Headers.Add("X-Client-Version", "2021.4.2p2-1160--Release");
		httpRequestMessage.Headers.Add("X-Platform", "standalonewindows");
		httpRequestMessage.Headers.Add("X-MacAddress", SystemInfo.deviceUniqueIdentifier);
		httpRequestMessage.Headers.Add("X-Requested-With", "XMLHttpRequest");
		httpRequestMessage.Headers.Add("User-Agent", "Transmtn-Pipeline");
		httpRequestMessage.Method = HttpMethod.Put;
		httpRequestMessage.Content = new StringContent(JsonConvert.SerializeObject(value, Formatting.Indented));
		httpRequestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
		httpClient.SendAsync(httpRequestMessage);
	}
}
