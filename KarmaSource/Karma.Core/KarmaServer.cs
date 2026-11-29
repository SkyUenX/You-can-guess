using System;
using System.Collections.Generic;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Karma.Api;
using Newtonsoft.Json;
using UnityEngine;
using WebSocketSharp;

namespace Karma.Core;

internal class KarmaServer
{
	private static string Key = null;

	public static bool CanLoadClient = true;

	public static bool ShouldReconnect = true;

	public static bool ClientOnline = false;

	public static bool Authorized = false;

	private static int Level = 1;

	private static int UsersAmount = 0;

	public static string Expiration = "Unknown";

	private static WebSocket Client;

	private static Dictionary<string, object> Authorization = null;

	private static DateTime Timer = DateTime.Now + TimeSpan.FromSeconds(30.0);

	public static void Connect(string key)
	{
		CanLoadClient = true;
		Authorized = true;
		ShouldReconnect = false;
	}

	private static void Send(object request)
	{
		try
		{
			string text = JsonConvert.SerializeObject(request);
			Client.Send(text);
		}
		catch
		{
			Logger.Log("Something went wrong while sending request to the server.", Logger.Type.Error);
		}
	}

	private static void OnClose(object sender, CloseEventArgs e)
	{
		try
		{
			Logger.Log("Disconnected from Karma!");
			if (ShouldReconnect)
			{
				Logger.Log("Reconnecting...");
				Client.Connect();
			}
		}
		catch
		{
		}
	}

	private static void OnMessage(object sender, MessageEventArgs e)
	{
		try
		{
			string data = e.Data;
			switch (data)
			{
			case "Unknown Request":
				Close();
				return;
			case "Bad Request":
				Close();
				return;
			case "Unauthorized":
				Authorized = false;
				CanLoadClient = false;
				Close();
				return;
			case "Authorized":
				Authorized = true;
				CanLoadClient = true;
				return;
			case null:
				return;
			case "ClientIsOffline":
				ClientOnline = false;
				if ((Object)(object)KarmaUI.ClientStatus != (Object)null)
				{
					((TMP_Text)KarmaUI.ClientStatus).text = "Client: Offline";
				}
				Logger.Log("The client is currently offline, try again later.", Logger.Type.Error);
				Logger.Log("For more information get on our discord server: Null for now.");
				Logger.Log("Closing game in 5 seconds...");
				Close(delayed: true, 5);
				return;
			case "ClientIsOnline":
				ClientOnline = true;
				if ((Object)(object)KarmaUI.ClientStatus != (Object)null)
				{
					((TMP_Text)KarmaUI.ClientStatus).text = "Client: Online";
				}
				return;
			}
			if (data.Contains("AccessLevel"))
			{
				Level = int.Parse(e.Data.Split(':')[1].Replace(" ", ""));
			}
			else if (!data.Contains("Your key expires in:"))
			{
				if (data.Contains("Users count:"))
				{
					UsersAmount = int.Parse(e.Data.Split(':')[1].Replace(" ", ""));
					if ((Object)(object)KarmaUI.UsersAmount != (Object)null)
					{
						((TMP_Text)KarmaUI.UsersAmount).text = $"Users: {UsersAmount}";
					}
				}
			}
			else
			{
				Expiration = e.Data.Split(':')[1].Replace(" ", "");
			}
		}
		catch
		{
		}
	}

	private static void RequestAuthorization()
	{
		Send(BuildRequest("Authorization"));
	}

	private static void RequestClientStatus()
	{
		Send(BuildRequest("Client Status"));
	}

	private static void RequestAccessLevel()
	{
		Send(BuildRequest("Access Level"));
	}

	private static void RequestExpirationDate()
	{
		Send(BuildRequest("Expiration Date"));
	}

	private static void RequestUsersCount()
	{
		Send(BuildRequest("Users Count"));
	}

	public static bool HasAccessLevel(int level)
	{
		return Level == level;
	}

	public static bool IsAuthorized()
	{
		return Authorized;
	}

	private static Dictionary<string, object> BuildRequest(string request, Dictionary<string, object> extra = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			if (Authorization == null)
			{
				Close();
				return null;
			}
			if (APIUser.CurrentUser != null && ((ApiModel)APIUser.CurrentUser).id != null && Authorization["accountId"] != ((ApiModel)APIUser.CurrentUser).id)
			{
				Authorization["accountId"] = ((ApiModel)APIUser.CurrentUser).id;
			}
			dictionary = new Dictionary<string, object>
			{
				{ "request", request },
				{ "authorization", Authorization }
			};
			if (extra != null)
			{
				foreach (KeyValuePair<string, object> item in extra)
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		catch
		{
			Logger.Log("Something went wrong while building request.", Logger.Type.Error);
		}
		return dictionary;
	}

	public static void Update()
	{
	}

	private static void Exit()
	{
		Close();
	}

	private static void Close(bool delayed = false, int seconds = 3)
	{
		ShouldReconnect = false;
	}
}
