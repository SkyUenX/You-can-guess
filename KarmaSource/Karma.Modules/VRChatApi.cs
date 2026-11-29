using System;
using System.Collections;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppVRC.Core;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Models;
using MelonLoader;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Modules;

internal class VRChatApi
{
	private static ClientWebSocket _ws;

	private static CancellationTokenSource _cts;

	private static PipelineContent WebSocketData;

	private static PipelineMessage WebSocketRawData;

	public static string Cache = "";

	public static void Initialize()
	{
		MelonCoroutines.Start(Connect());
		MelonCoroutines.Start(GetLog());
	}

	private static IEnumerator Connect()
	{
		while (APIUser.CurrentUser == null)
		{
			yield return null;
		}
		while (string.IsNullOrWhiteSpace(ApiCredentials.authToken))
		{
			yield return (object)new WaitForSeconds(0.2f);
		}
		StartWebSocket(ApiCredentials.authToken);
	}

	private static void StartWebSocket(string authToken)
	{
		_cts?.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		Task.Run(async () =>
		{
			while (!token.IsCancellationRequested)
			{
				try
				{
					using ClientWebSocket ws = new ClientWebSocket();
					ws.Options.SetRequestHeader("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
					_ws = ws;
					Uri uri = new Uri("wss://pipeline.vrchat.cloud/?authToken=" + authToken);
					await ws.ConnectAsync(uri, token);
					byte[] buf = new byte[8192];
					StringBuilder sb = new StringBuilder();
					while (ws.State == WebSocketState.Open && !token.IsCancellationRequested)
					{
						WebSocketReceiveResult webSocketReceiveResult = await ws.ReceiveAsync(new ArraySegment<byte>(buf), token);
						if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
						{
							break;
						}
						sb.Append(Encoding.UTF8.GetString(buf, 0, webSocketReceiveResult.Count));
						if (webSocketReceiveResult.EndOfMessage)
						{
							OnMessage(sb.ToString());
							sb.Clear();
						}
					}
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2)
				{
					MelonLogger.Warning("[Karma][VRChatApi] WS error: " + ex2.Message);
				}
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (Config.ApiLogs)
				{
					VRConsole.Log("Reconnecting...", VRConsole.Type.Api);
					Logger.Log("Reconnecting...", Logger.Type.Api);
				}
				await Task.Delay(3000, token).ConfigureAwait(continueOnCapturedContext: false);
			}
		});
	}

	private static void OnMessage(string data)
	{
		if (!Config.ApiLogs)
		{
			return;
		}
		try
		{
			WebSocketRawData = JsonConvert.DeserializeObject<PipelineMessage>(data);
			WebSocketData = JsonConvert.DeserializeObject<PipelineContent>(WebSocketRawData.content);
			string type = WebSocketRawData.type;
			if (type != null)
			{
				Cache = type;
			}
		}
		catch
		{
		}
	}

	private static IEnumerator GetLog()
	{
		while (true)
		{
			if (Cache != "")
			{
				try
				{
					Types.User user = WebSocketData.user;
					Types.World world = WebSocketData.world;
					if (!(Cache == "friend-location"))
					{
						if (Cache == "friend-online")
						{
							APIUser.FetchUser(WebSocketData.userId, DelegateSupport.ConvertDelegate<Action<APIUser>>((Delegate)(Action<APIUser>)((APIUser val) =>
							{
								VRConsole.Log(Global.Colorize(val.displayName) + " is now " + Global.Colorize("online") + ".", VRConsole.Type.Api);
								Logger.Log(val.displayName + " is now online.", Logger.Type.Api);
							})), (Action<string>)null);
							Cache = "";
						}
						else if (!(Cache == "friend-offline"))
						{
							if (!(Cache == "friend-add"))
							{
								if (Cache == "friend-delete")
								{
									VRConsole.Log(Global.Colorize(user.displayName) + " is no longer your friend.", VRConsole.Type.Api);
									Logger.Log(user.displayName + " is no longer your friend.", Logger.Type.Api);
									Cache = "";
								}
								else if (Cache == "friend-active")
								{
									VRConsole.Log(Global.Colorize(user.displayName) + " is now " + Global.Colorize("active") + ".", VRConsole.Type.Api);
									Logger.Log(user.displayName + " is now active.", Logger.Type.Api);
									Cache = "";
								}
							}
							else
							{
								VRConsole.Log(Global.Colorize(user.displayName) + " is now your friend.", VRConsole.Type.Api);
								Logger.Log(user.displayName + " is now your friend.", Logger.Type.Api);
								Cache = "";
							}
						}
						else
						{
							APIUser.FetchUser(WebSocketData.userId, DelegateSupport.ConvertDelegate<Action<APIUser>>((Delegate)(Action<APIUser>)((APIUser val) =>
							{
								VRConsole.Log(Global.Colorize(val.displayName) + " is now " + Global.Colorize("offline") + ".", VRConsole.Type.Api);
								Logger.Log(val.displayName + " is now offline.", Logger.Type.Api);
							})), (Action<string>)null);
							Cache = "";
						}
					}
					else
					{
						if (world.name.Length > 1)
						{
							VRConsole.Log(Global.Colorize(user.displayName) + " went to " + Global.Colorize(world.name) + ".", VRConsole.Type.Api);
							Logger.Log(user.displayName + " went to " + world.name + ".", Logger.Type.Api);
						}
						else
						{
							VRConsole.Log(Global.Colorize(user.displayName) + " changed world.", VRConsole.Type.Api);
							Logger.Log(user.displayName + " changed world.", Logger.Type.Api);
						}
						Cache = "";
					}
				}
				catch
				{
				}
			}
			yield return (object)new WaitForSeconds(0.5f);
		}
	}
}
