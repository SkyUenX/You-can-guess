using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Il2CppVRC.SDKBase;
using Karma.Compat;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using Karma.Modules;
using Newtonsoft.Json;
using VRC;

namespace Karma.Patches;

internal class OnEventPatch
{
	private delegate int LoadFrameDelegate(Object Container, Il2CppStructArray<byte> Source, int Offset);

	public static List<string> SerilizedUSpeaks = new List<string>();

	public static List<string> SerilizedFlatBuffer = new List<string>();

	public static Dictionary<byte, string> EventsToLog = new Dictionary<byte, string>();

	public static Dictionary<string, byte[]> LastEventBytes = new Dictionary<string, byte[]>();

	public static Dictionary<byte, string> PermaBlockedEvents = new Dictionary<byte, string>();

	public static Dictionary<string, DateTime> TargetLastEvent = new Dictionary<string, DateTime>();

	public static Dictionary<string, int> TargetSpamAmount = new Dictionary<string, int>();

	public static Dictionary<string, DateTime> TargetBlockedSpam = new Dictionary<string, DateTime>();

	public static Dictionary<byte, DateTime> LastEvent = new Dictionary<byte, DateTime>();

	public static Dictionary<byte, int> SpamAmount = new Dictionary<byte, int>();

	public static Dictionary<byte, DateTime> BlockedSpam = new Dictionary<byte, DateTime>();

	public static Dictionary<int, DateTime> TargetLastEventCrashCheck = new Dictionary<int, DateTime>();

	public static Dictionary<int, Dictionary<byte, object>> Moderations = new Dictionary<int, Dictionary<byte, object>>();

	private static readonly LoadFrameDelegate LoadFrame;

	public static List<int> LocalMutes = new List<int>();

	public static bool Event(EventData __0)
	{
		//IL_11d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d8: Expected Obj, but got Unknown
		string text = "";
		int num = 0;
		try
		{
			if (Config.Logger && EventsToLog.ContainsKey(__0.Code))
			{
				Logger.Log($"\n[OnEvent {__0.Code}]\nSerialized: [{JsonConvert.SerializeObject(Global.FromIl2Cpp<object>(__0.CustomData), Formatting.Indented)}]\nBytes: {Global.FromIl2Cpp<byte[]>(__0.CustomData).ToByteString()}", Logger.Type.OnEvent);
				goto IL_134a;
			}
			if (!TargetLastEventCrashCheck.ContainsKey(__0.Sender))
			{
				TargetLastEventCrashCheck.Add(__0.Sender, DateTime.Now);
			}
			TargetLastEventCrashCheck[__0.Sender] = DateTime.Now;
			byte b = __0.Code;
			if (b != 1)
			{
				goto IL_110e;
			}
			if (LocalMutes.Contains(__0.Sender))
			{
				return false;
			}
			if (!PhotonMediaPlayer.RecordTarget || __0.Sender != PhotonBots.TargetID)
			{
				goto IL_0ad8;
			}
			goto IL_1242;
			IL_025a:
			b = __0.Code;
			if (b == 1)
			{
				if (PhotonMediaPlayer.RecordTarget && PhotonBots.Target.field_Private_VRCPlayerApi_0.playerId == __0.Sender)
				{
					string text2 = JsonConvert.SerializeObject(Global.FromIl2Cpp<object>(__0.CustomData)).Replace("\"", "");
					File.AppendAllText(Directories.KarmaPath + "\\Bots\\Sounds\\Bytes.txt", text2 + "\n");
				}
			}
			else if (b == 33)
			{
				Dictionary<byte, object> dictionary = null;
				try
				{
					dictionary = Global.FromIl2Cpp<Dictionary<byte, object>>(__0.CustomData);
				}
				catch
				{
				}
				if (dictionary == null)
				{
					try
					{
						dictionary = Global.FromIl2Cpp<Dictionary<byte, object>>((Object)(object)__0.Parameters)[245] as Dictionary<byte, object>;
					}
					catch
					{
					}
				}
				if (dictionary == null)
				{
					if (Config.AntiBlock)
					{
						return false;
					}
				}
				else if (dictionary.ContainsKey(0) && dictionary.ContainsKey(1) && dictionary.ContainsKey(10) && dictionary.ContainsKey(11))
				{
					bool flag = (bool)dictionary[10];
					bool flag2 = (bool)dictionary[11];
					int num2 = (int)dictionary[1];
					Player playerByActorId = num2.GetPlayerByActorId();
					Logger.Log(playerByActorId.GetDisplayName());
					if (Moderations.ContainsKey(num2))
					{
						bool flag3 = (bool)Moderations[num2][10];
						bool flag4 = (bool)Moderations[num2][11];
						Moderations[num2] = dictionary;
						if (flag && !flag3)
						{
							if (Config.ModerationLogs)
							{
								VRConsole.Log("Blocked by " + Global.Colorize(playerByActorId.GetDisplayName()) + ".");
								Logger.Log("Blocked by " + playerByActorId.GetDisplayName() + ".");
							}
							try
							{
								playerByActorId.GetKarmaplate().BlockedTag.GameObject.SetActive(true);
							}
							catch
							{
							}
							ModerationsHistory.Add(new Types.Moderation
							{
								targetName = "you",
								targetUserId = PlayerExtensions.GetLocalPlayer().GetUserId(),
								senderId = playerByActorId.GetUserId(),
								senderName = playerByActorId.GetDisplayName(),
								type = "blocked"
							});
							return !Config.AntiBlock;
						}
						if (!flag & flag3)
						{
							if (Config.ModerationLogs)
							{
								VRConsole.Log("Unblocked by " + Global.Colorize(playerByActorId.GetDisplayName()) + ".");
							}
							try
							{
								playerByActorId.GetKarmaplate().BlockedTag.GameObject.SetActive(false);
							}
							catch
							{
							}
							ModerationsHistory.Add(new Types.Moderation
							{
								targetName = "you",
								targetUserId = PlayerExtensions.GetLocalPlayer().GetUserId(),
								senderId = playerByActorId.GetUserId(),
								senderName = playerByActorId.GetDisplayName(),
								type = "unblocked"
							});
						}
						if (flag2 && !flag4)
						{
							if (Config.ModerationLogs)
							{
								VRConsole.Log("Muted by " + Global.Colorize(playerByActorId.GetDisplayName()) + ".");
								goto IL_1274;
							}
							try
							{
								playerByActorId.GetKarmaplate().MutedTag.GameObject.SetActive(true);
							}
							catch
							{
							}
							ModerationsHistory.Add(new Types.Moderation
							{
								targetName = "you",
								targetUserId = PlayerExtensions.GetLocalPlayer().GetUserId(),
								senderId = playerByActorId.GetUserId(),
								senderName = playerByActorId.GetDisplayName(),
								type = "muted"
							});
							return !Config.AntiMute;
						}
						if (!flag2 & flag4)
						{
							if (Config.ModerationLogs)
							{
								VRConsole.Log("Unmuted by " + Global.Colorize(playerByActorId.GetDisplayName()) + ".");
								Logger.Log("Unmuted by " + playerByActorId.GetDisplayName() + ".");
							}
							try
							{
								playerByActorId.GetKarmaplate().MutedTag.GameObject.SetActive(false);
							}
							catch
							{
							}
							ModerationsHistory.Add(new Types.Moderation
							{
								targetName = "you",
								targetUserId = PlayerExtensions.GetLocalPlayer().GetUserId(),
								senderId = playerByActorId.GetUserId(),
								senderName = playerByActorId.GetDisplayName(),
								type = "unmuted"
							});
						}
					}
					else
					{
						Moderations.Add(num2, dictionary);
						Logger.Log("Added to moderations");
						if (flag)
						{
							if (Config.ModerationLogs)
							{
								VRConsole.Log("Blocked by " + Global.Colorize(playerByActorId.GetDisplayName()) + ".");
								Logger.Log("Blocked by " + playerByActorId.GetDisplayName() + ".");
							}
							try
							{
								playerByActorId.GetKarmaplate().BlockedTag.GameObject.SetActive(true);
							}
							catch
							{
							}
							ModerationsHistory.Add(new Types.Moderation
							{
								targetName = "you",
								targetUserId = PlayerExtensions.GetLocalPlayer().GetUserId(),
								senderId = playerByActorId.GetUserId(),
								senderName = playerByActorId.GetDisplayName(),
								type = "blocked"
							});
							return !Config.AntiBlock;
						}
						if (flag2)
						{
							if (Config.ModerationLogs)
							{
								VRConsole.Log("Muted by " + Global.Colorize(playerByActorId.GetDisplayName()) + ".");
								Logger.Log("Muted by " + playerByActorId.GetDisplayName() + ".");
							}
							try
							{
								playerByActorId.GetKarmaplate().MutedTag.GameObject.SetActive(true);
							}
							catch
							{
							}
							ModerationsHistory.Add(new Types.Moderation
							{
								targetName = "you",
								targetUserId = PlayerExtensions.GetLocalPlayer().GetUserId(),
								senderId = playerByActorId.GetUserId(),
								senderName = playerByActorId.GetDisplayName(),
								type = "muted"
							});
							return !Config.AntiMute;
						}
					}
				}
			}
			if (EventsToLog.ContainsKey(__0.Code))
			{
				if (Config.VRLogs)
				{
					VRConsole.Log("[" + Global.Colorize(__0.Code.ToString()) + "] " + Global.Colorize(EventsToLog[__0.Code]) + " byte[" + Global.Colorize(Global.FromIl2Cpp<byte[]>(__0.CustomData).Length.ToString()) + "] received from " + Global.Colorize(__0.Sender.GetPlayerByActorId().GetDisplayName()), VRConsole.Type.OnEvent);
				}
				if (Config.DesktopLogs)
				{
					Logger.Log($"[{__0.Code}] {EventsToLog[__0.Code]} byte[{Global.FromIl2Cpp<byte[]>(__0.CustomData).Length}] received from {__0.Sender.GetPlayerByActorId().GetDisplayName()}");
				}
			}
			goto end_IL_0008;
			IL_0190:
			byte value = 0;
			bool flag5;
			if (flag5)
			{
				if (Config.BlockedEventsLogs)
				{
					VRConsole.Log("[" + Global.Colorize(value.ToString()) + "] Blocked event from " + Global.Colorize(num.GetPlayerByActorId().GetDisplayName()) + ": " + text, VRConsole.Type.OnEvent);
					Logger.Log($"[{value}] Blocked event from {num.GetPlayerByActorId().GetDisplayName()}: {text}", Logger.Type.OnEvent);
				}
				return false;
			}
			goto IL_025a;
			IL_1242:
			object value2 = Global.FromIl2Cpp<object>(__0.CustomData);
			SerilizedUSpeaks.Add(JsonConvert.SerializeObject(value2).Replace("\"", ""));
			goto IL_0ad8;
			IL_1274:
			byte code = __0.Code;
			if ((code == 1) | (code == 6) | (code == 7) | (code == 8) | (code == 9) | (code == 209) | (code == 210) | (code == 211))
			{
				byte[] array = Global.FromIl2Cpp<byte[]>(__0.CustomData);
				int sender = __0.Sender;
				string key = $"{code}:{sender}";
				if (LastEventBytes.ContainsKey(key))
				{
					if (!array.SequenceEqual(LastEventBytes[key]))
					{
						return false;
					}
					goto IL_110e;
				}
				LastEventBytes.Add(key, array);
			}
			goto IL_09bd;
			IL_0aa8:
			byte[] array2;
			if (array2.Length >= 10)
			{
				if (BitConverter.ToInt32(array2, 5) != num)
				{
					flag5 = true;
					text = "Actor ID didn't match the sender.";
				}
			}
			else
			{
				flag5 = true;
				text = "Byte array was too small";
			}
			goto IL_0190;
			IL_110e:
			if (b != 7)
			{
				if (b == 210)
				{
					if (Config.AntiTheft && Global.FromIl2Cpp<int[]>(__0.CustomData)[0] == PlayerExtensions.HeldPickup)
					{
						return false;
					}
				}
				else if (b != 209)
				{
				}
			}
			else if (PhotonAnimations.RecordTarget && __0.Sender == PhotonBots.TargetID)
			{
				Global.FromIl2Cpp<byte[]>(__0.CustomData);
				goto IL_1242;
			}
			goto IL_0ad8;
			IL_09bd:
			int num3;
			int serverTimeInMilliseconds;
			if (Config.EventsFilter)
			{
				value = __0.Code;
				if ((value == 1) | (value == 6) | (value == 7) | (value == 8) | (value == 9) | (value == 209) | (value == 210) | (value == 211))
				{
					num = __0.Sender;
					_ = $"{value}:{num}";
					array2 = Global.FromIl2Cpp<byte[]>(__0.CustomData);
					flag5 = false;
					text = "Unknown";
					num3 = BitConverter.ToInt32(array2, 4);
					serverTimeInMilliseconds = Networking.GetServerTimeInMilliseconds();
					switch (value)
					{
					case 7:
						break;
					default:
						goto IL_0190;
					case 9:
						if (array2.Length < 20)
						{
							text = "Invalid data size";
							flag5 = true;
						}
						goto IL_0190;
					case 6:
						goto IL_0aa8;
					case 1:
						goto IL_117e;
					}
					if (array2.Length < 20)
					{
						flag5 = true;
						text = "Invalid data size";
					}
					else if (!Enumerable.Range(num3 - 5000, num3 + 5000).Contains(serverTimeInMilliseconds))
					{
						flag5 = true;
						text = "Invalid server time.";
					}
					else if (array2.Length > 150 && BitConverter.ToInt32(array2, 0) != int.Parse(num + "00001"))
					{
						flag5 = true;
						text = "View ID didn't match the sender.";
					}
					goto IL_0190;
				}
			}
			goto IL_025a;
			IL_0ad8:
			if (!PermaBlockedEvents.ContainsKey(__0.Code))
			{
				if (Config.AntiEventSpamTargetted)
				{
					byte code2 = __0.Code;
					if ((code2 == 1) | (code2 == 6) | (code2 == 9) | (code2 == 209) | (code2 == 210))
					{
						int sender2 = __0.Sender;
						string key2 = $"{code2}:{sender2}";
						if (TargetBlockedSpam.ContainsKey(key2))
						{
							if (DateTime.Now.TimeOfDay > TargetBlockedSpam[key2].TimeOfDay)
							{
								TargetBlockedSpam.Remove(key2);
								if (TargetSpamAmount.ContainsKey(key2))
								{
									TargetSpamAmount[key2] = 0;
								}
							}
							return false;
						}
						if (TargetLastEvent.ContainsKey(key2))
						{
							if (!TargetSpamAmount.ContainsKey(key2))
							{
								TargetSpamAmount.Add(key2, 0);
							}
							TargetSpamAmount[key2]++;
							if (DateTime.Now.Subtract(TargetLastEvent[key2]).TotalSeconds >= 1.0 && !TargetBlockedSpam.ContainsKey(key2))
							{
								int num4 = 0;
								switch (code2)
								{
								case 1:
									num4 = 50;
									break;
								case 6:
									num4 = 40;
									break;
								case 209:
									num4 = 90;
									break;
								case 210:
									num4 = 90;
									break;
								case 9:
									num4 = 35;
									break;
								}
								if (TargetSpamAmount[key2] > num4)
								{
									int num5 = TargetSpamAmount[key2];
									DateTime value3 = DateTime.Now.AddSeconds(num5);
									TargetBlockedSpam.Add(key2, value3);
									if (Config.BlockedEventsLogs)
									{
										VRConsole.Log("[" + Global.Colorize(code2.ToString()) + "] Blocked spam from " + Global.Colorize(sender2.GetPlayerByActorId().GetDisplayName()) + " for " + Global.Colorize(num5.ToString()) + " seconds.", VRConsole.Type.OnEvent);
										Logger.Log($"[{code2}] Blocked spam from {sender2.GetPlayerByActorId().GetDisplayName()} for {num5} seconds.", Logger.Type.OnEvent);
									}
									return false;
								}
								TargetSpamAmount[key2] = 0;
								TargetLastEvent[key2] = DateTime.Now;
							}
						}
						else
						{
							TargetLastEvent.Add(key2, DateTime.Now);
						}
					}
				}
				if (Config.AntiEventSpamGlobal)
				{
					byte code3 = __0.Code;
					if ((code3 == 1) | (code3 == 6) | (code3 == 7) | (code3 == 9) | (code3 == 209) | (code3 == 210))
					{
						if (BlockedSpam.ContainsKey(code3))
						{
							if (DateTime.Now.TimeOfDay > BlockedSpam[code3].TimeOfDay)
							{
								BlockedSpam.Remove(code3);
								if (SpamAmount.ContainsKey(code3))
								{
									SpamAmount[code3] = 0;
								}
							}
							return false;
						}
						if (LastEvent.ContainsKey(code3))
						{
							if (!SpamAmount.ContainsKey(code3))
							{
								SpamAmount.Add(code3, 0);
							}
							Dictionary<byte, int> spamAmount = SpamAmount;
							b = code3;
							spamAmount[b]++;
							if (DateTime.Now.Subtract(LastEvent[code3]).TotalSeconds >= 1.0 && !BlockedSpam.ContainsKey(code3))
							{
								float num6 = 1f;
								int num7 = 0;
								switch (code3)
								{
								case 210:
									num7 = 90;
									num6 = 2.5f;
									break;
								case 9:
									num7 = 10 * WorldUtils.PhotonViews.Count;
									num6 = 5f;
									break;
								case 6:
									num7 = 400;
									num6 = SpamAmount[code3] - 400;
									break;
								case 7:
									num7 = 11 * WorldUtils.PhotonViews.Count;
									num6 = 1.25f;
									break;
								case 1:
									num7 = 20 * PlayerExtensions.TotalPlayers;
									num6 = 1.2f;
									break;
								case 209:
									num7 = 90;
									num6 = 2.5f;
									break;
								}
								if (SpamAmount[code3] > num7)
								{
									DateTime value4 = DateTime.Now.AddSeconds(num6);
									BlockedSpam.Add(code3, value4);
									if (Config.BlockedEventsLogs)
									{
										VRConsole.Log("[" + Global.Colorize(code3.ToString()) + "] Blocked spam for " + Global.Colorize(num6.ToString()) + " seconds.", VRConsole.Type.OnEvent);
										Logger.Log($"[{code3}] Blocked spam for {num6} seconds.", Logger.Type.OnEvent);
									}
									return false;
								}
								SpamAmount[code3] = 0;
								LastEvent[code3] = DateTime.Now;
							}
						}
						else
						{
							LastEvent.Add(code3, DateTime.Now);
						}
					}
				}
				if (!Config.BlockSmillarEvents)
				{
					goto IL_09bd;
				}
				goto IL_1274;
			}
			return false;
			IL_117e:
			if (array2.Length < 10)
			{
				flag5 = true;
				text = "Byte array was too small";
			}
			else if (BitConverter.ToInt32(array2, 0) == num)
			{
				if (Enumerable.Range(num3 - 5000, num3 + 5000).Contains(serverTimeInMilliseconds))
				{
					int num8 = 4;
					byte[] array3 = array2.Skip(4).ToArray();
					while (num8 < array3.Length)
					{
						Object val = new Object();
						if (LoadFrame(val, Il2CppStructArray<byte>.op_Implicit(array3), num8) != -1)
						{
							val.K_Method_Public_Void_0();
							num8 += LoadFrame(val, Il2CppStructArray<byte>.op_Implicit(array3), num8);
							continue;
						}
						goto IL_134a;
					}
				}
				else
				{
					flag5 = true;
					text = "Invalid server time.";
				}
			}
			else
			{
				flag5 = true;
				text = "Actor ID didn't match the sender.";
			}
			goto IL_0190;
			IL_134a:
			flag5 = true;
			goto IL_0190;
			end_IL_0008:;
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
		return true;
	}
}
