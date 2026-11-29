using System;
using Il2Cpp;
using Karma.Api;
using Karma.Extensions;
using Photon.Pun;
using UnityEngine;
using WebSocketSharp;

namespace Karma.Modules;

internal class PhotonBots
{
	public static MenuPage Page;

	public static WebSocket WSClient;

	public static bool CopyUSpeak;

	public static bool CopyMovements;

	public static VRCPlayer Target;

	public static int TargetID;

	public static void Send(string message)
	{
		try
		{
			WSClient.Send(message);
		}
		catch
		{
		}
	}

	public static void Connect()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		WSClient = new WebSocket("ws://localhost:99/Bots", Array.Empty<string>());
		WSClient.Log.Level = (LogLevel)4;
		WSClient.Connect();
	}

	public static void SyncPickups()
	{
		foreach (GameObject allPickup in WorldUtils.AllPickups)
		{
			if ((Object)(object)allPickup.gameObject.GetComponent<PhotonView>() != (Object)null)
			{
				Send($"AddPickup>{allPickup.gameObject.GetComponent<PhotonView>().viewIdField}");
			}
		}
	}

	public static void Initialize()
	{
		Page = new MenuPage("Photon Controls");
		ButtonCategory buttonCategory = Page.AddCategory("Main");
		buttonCategory.AddSingleButton("Start", () =>
		{
			QuickMenuExtensions.InputText("Amount of bots", "Start", (string Amount) =>
			{
				Send("Start>" + Amount);
			});
		}, "Join me");
		buttonCategory.AddSingleButton("Stop", () =>
		{
			Send("Stop>");
		}, "Join me");
		buttonCategory.AddSingleButton("Sync to\nserver", () =>
		{
			Connect();
		}, "Sync to server");
		ButtonCategory buttonCategory2 = Page.AddCategory("Room");
		buttonCategory2.AddSingleButton("Join me", () =>
		{
			Send("Join>" + WorldUtils.GetInstanceId());
		}, "Join me");
		buttonCategory2.AddSingleButton("Send to ID", () =>
		{
			QuickMenuExtensions.InputText("World ID", "Send", (string WorldID) =>
			{
				Send("Join>" + WorldID);
			});
		}, "Send to ID");
		buttonCategory2.AddSingleButton("Instantiate", () =>
		{
			Send("Instantiate>");
		}, "Instantiate");
		buttonCategory2.AddSingleButton("Leave", () =>
		{
			Send("Leave>");
		}, "Leave room");
		buttonCategory2.AddSingleButton("Log players", () =>
		{
			Send("PlayersList>");
		}, "Log players");
		buttonCategory2.AddSingleButton("Target me", () =>
		{
			VRCPlayer.field_Internal_Static_VRCPlayer_0.SetBotTarget();
		}, "Sync to server");
		buttonCategory2.AddSingleButton("Change Avatar", () =>
		{
			QuickMenuExtensions.InputText("AvatarID", "Start", (string AvatarID) =>
			{
				Send("Avatar>" + AvatarID);
			});
		}, "Sync to server");
		ButtonCategory buttonCategory3 = Page.AddCategory("Modes");
		buttonCategory3.AddSingleButton("Idle", () =>
		{
			Send("Mode>Idle");
		}, "");
		buttonCategory3.AddSingleButton("Search", () =>
		{
			Send("Mode>Search");
		}, "");
		buttonCategory3.AddSingleButton("Null Instances", () =>
		{
			Send("Mode>NullInstances");
		}, "");
	}
}
