using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Immutable;
using Il2CppSystem.Reflection;
using Il2CppVRC.SDK3.Components;
using Il2CppVRC.Udon;
using Il2CppVRC.Udon.Common.Interfaces;
using Karma.Core;
using Karma.Exploits;
using Karma.Modules;
using Karma.Patches;
using MelonLoader;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Karma.Mcp;

internal static class KarmaMcp
{
	private sealed class Job
	{
		public string Method = "";

		public JsonElement Params;

		public object Result;

		public string Error;

		public readonly ManualResetEventSlim Done = new ManualResetEventSlim(initialState: false);
	}

	private const int DefaultPort = 8931;

	private const int MaxJobsPerFrame = 8;

	private const int CallTimeoutMs = 15000;

	private static HttpListener _listener;

	private static Thread _accept;

	private static volatile bool _running;

	private static string _token = "";

	private static int _port = 8931;

	private static readonly ConcurrentQueue<Job> _jobs = new ConcurrentQueue<Job>();

	private static readonly HashSet<string> PlainTypes = new HashSet<string>
	{
		"System.Boolean", "System.Int32", "System.UInt32", "System.Int64", "System.Int16", "System.Byte", "System.SByte", "System.Single", "System.Double", "System.String",
		"UnityEngine.Vector3", "UnityEngine.Vector2", "UnityEngine.Color"
	};

	private const BindingFlags BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly Dictionary<string, Type> _proxyCache = new Dictionary<string, Type>();

	private static string TokenPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "mcp.json");

	internal static void Init()
	{
		if (_running)
		{
			return;
		}
		_token = Guid.NewGuid().ToString("N");
		Exception ex = null;
		for (int i = 8931; i < 8936; i++)
		{
			if (_running)
			{
				break;
			}
			try
			{
				_listener = new HttpListener();
				_listener.Prefixes.Add($"http://127.0.0.1:{i}/");
				_listener.Start();
				_port = i;
				_running = true;
			}
			catch (Exception ex2)
			{
				ex = ex2;
				try
				{
					_listener?.Close();
				}
				catch
				{
				}
				_listener = null;
			}
		}
		if (!_running)
		{
			MelonLogger.Warning("[Karma][MCP] no port available: " + ex?.Message);
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(TokenPath));
			File.WriteAllText(TokenPath, $"{{\"url\":\"http://127.0.0.1:{_port}/rpc\",\"token\":\"{_token}\"}}");
		}
		catch (Exception ex3)
		{
			MelonLogger.Warning("[Karma][MCP] handshake write failed: " + ex3.Message);
		}
		_accept = new Thread(AcceptLoop)
		{
			IsBackground = true,
			Name = "KarmaMcp"
		};
		_accept.Start();
		MelonLogger.Msg($"[Karma][MCP] listening on http://127.0.0.1:{_port}/rpc (token in {TokenPath})");
	}

	internal static void Shutdown()
	{
		_running = false;
		try
		{
			_listener?.Stop();
		}
		catch
		{
		}
		try
		{
			_listener?.Close();
		}
		catch
		{
		}
	}

	internal static void Pump()
	{
		if (!_running)
		{
			return;
		}
		int num = 0;
		Job result;
		while (num++ < 8 && _jobs.TryDequeue(out result))
		{
			try
			{
				result.Result = Dispatch(result.Method, result.Params);
			}
			catch (Exception ex)
			{
				result.Error = ex.Message;
			}
			result.Done.Set();
		}
	}

	private static void AcceptLoop()
	{
		while (_running)
		{
			HttpListenerContext context;
			try
			{
				context = _listener.GetContext();
			}
			catch
			{
				if (!_running)
				{
					break;
				}
				continue;
			}
			try
			{
				Handle(context);
			}
			catch
			{
				try
				{
					context.Response.Abort();
				}
				catch
				{
				}
			}
		}
	}

	private static void Handle(HttpListenerContext ctx)
	{
		HttpListenerRequest request = ctx.Request;
		HttpListenerResponse response = ctx.Response;
		response.AddHeader("Content-Type", "application/json");
		if (request.Headers["X-Karma-Token"] != _token)
		{
			Write(response, 401, "{\"error\":\"unauthorized\"}");
			return;
		}
		string text;
		using (StreamReader streamReader = new StreamReader(request.InputStream, Encoding.UTF8))
		{
			text = streamReader.ReadToEnd();
		}
		string method = "";
		JsonElement jsonElement = default;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(string.IsNullOrEmpty(text) ? "{}" : text);
			if (jsonDocument.RootElement.TryGetProperty("method", out var value))
			{
				method = value.GetString() ?? "";
			}
			if (jsonDocument.RootElement.TryGetProperty("params", out var value2))
			{
				jsonElement = value2.Clone();
			}
		}
		catch (Exception ex)
		{
			Write(response, 400, Err("bad json: " + ex.Message));
			return;
		}
		Job job = new Job
		{
			Method = method,
			Params = jsonElement
		};
		_jobs.Enqueue(job);
		if (!job.Done.Wait(15000))
		{
			Write(response, 504, Err("timeout"));
		}
		else if (job.Error != null)
		{
			Write(response, 500, Err(job.Error));
		}
		else
		{
			Write(response, 200, JsonConvert.SerializeObject(new
			{
				ok = true,
				result = job.Result
			}));
		}
	}

	private static void Write(HttpListenerResponse res, int code, string json)
	{
		try
		{
			res.StatusCode = code;
			byte[] bytes = Encoding.UTF8.GetBytes(json);
			res.ContentLength64 = bytes.Length;
			res.OutputStream.Write(bytes, 0, bytes.Length);
			res.OutputStream.Close();
		}
		catch
		{
		}
	}

	private static string Err(string m)
	{
		return JsonConvert.SerializeObject(new
		{
			ok = false,
			error = m
		});
	}

	private static object Dispatch(string method, JsonElement p)
	{
		switch (method)
		{
		case "ping":
			return "ok";
		case "tree":
			return Tree(Str(p, "path"), Int(p, "depth", 2));
		case "find":
			return Find(Str(p, "text"), Bool(p, "exact"), Bool(p, "inactive"));
		case "components":
			return Components(Str(p, "path"));
		case "fields":
			return Fields(Str(p, "path"), Str(p, "component"));
		case "member_get":
			return MemberGet(Str(p, "path"), Str(p, "component"), Str(p, "member"));
		case "walk":
			return Walk(Str(p, "path"), Str(p, "component"), StrArr(p, "members"));
		case "read_text":
			return ReadText(Str(p, "path"));
		case "perf":
			return Perf.Snapshot();
		case "capsule_esp":
			return HighlightPool.Diag();
		case "perf_reset":
			Perf.Reset();
			return "ok";
		case "patches":
			return Patches();
		case "unity_events":
			return UnityEventGuard.Report();
		case "blackbox":
			return BlackBox.PreviousRun ?? "no record from a previous run";
		case "udon":
			return Udon(Str(p, "path"));
		case "udon_dump":
			return UdonDump(Str(p, "root"));
		case "udon_symbols":
			return UdonSymbols(Str(p, "path"), Str(p, "filter"));
		case "heap":
			return Heap(Str(p, "path"), StrArr(p, "names"));
		case "pixelgun":
			return PixelGun.Diag();
		case "pixelgun_give":
			PixelGun.Give(Str(p, "what"), Int(p, "amount", 0));
			return Heap("Systems/Profile", new string[2] { "coins", "gems" });
		case "fish_give_all":
			FishUnlocks.GrantAll();
			return "started";
		case "fish_titles":
			FishUnlocks.UnlockAllTitles();
			return "started";
		case "fish_auto":
		{
			FishAuto.SetRunning(Bool(p, "on"));
			if (p.TryGetProperty("rate", out var value) && value.ValueKind == JsonValueKind.Number)
			{
				FishAuto.SetRate(value.GetSingle());
			}
			return new
			{
				running = FishAuto.Running,
				rate = FishAuto.Rate
			};
		}
		case "fish_stats":
			if (Int(p, "luck", 0) > 0)
			{
				FishStats.Luck = Int(p, "luck", 9999);
			}
			if (Int(p, "strength", 0) > 0)
			{
				FishStats.Strength = Int(p, "strength", 9999);
			}
			if (Int(p, "bigcatch", 0) > 0)
			{
				FishStats.BigCatchRate = Int(p, "bigcatch", 9999);
			}
			if (Int(p, "expertise", 0) > 0)
			{
				FishStats.Expertise = Int(p, "expertise", 9999);
			}
			if (Int(p, "attraction", 0) > 0)
			{
				FishStats.AttractionRate = Int(p, "attraction", 9999);
			}
			FishStats.Apply();
			return "applied";
		case "voxel":
			return VoxelCraft.Diag();
		case "voxel_items":
		{
			List<VoxelCraft.Item> list = VoxelCraft.Items();
			List<string> list2 = new List<string>();
			{
				foreach (VoxelCraft.Item item in list)
				{
					list2.Add(item.Id + "=" + item.Name);
				}
				return list2;
			}
		}
		case "udon_call":
			return UdonCall(Str(p, "path"), Str(p, "event"), p);
		case "garden":
			return GrowGarden.Diag();
		case "egg":
			return StealAnEgg.Diag();
		case "crates":
			return CratesGame.Diag();
		case "garden_money":
			GrowGarden.AddMoney(Int(p, "amount", 0));
			return GrowGarden.Diag();
		case "deflect":
			return Deflect.Diag();
		case "deflect_give":
			Deflect.Give(Str(p, "what"), Int(p, "amount", 0));
			return Deflect.Diag();
		case "deflect_set":
			return DeflectSet(Str(p, "flag"), Bool(p, "on"));
		case "deflect_stats":
			return Deflect.Stats();
		case "deflect_target":
			return Deflect.TargetByName(Str(p, "name"));
		case "deflect_target_stats":
			return Deflect.TargetStats();
		case "deflect_freeze":
			Deflect.FreezeTarget(Int(p, "ms", 3000));
			return Deflect.Diag();
		case "deflect_pull":
			Deflect.PullBall();
			return Deflect.Diag();
		case "deflect_edit":
			Deflect.EditStats(Str(p, "text"));
			return Deflect.Stats();
		case "deflect_stat":
			if (Str(p, "what") == "level")
			{
				Deflect.SetLevel(Int(p, "value", 1));
			}
			else
			{
				Deflect.SetStat(Str(p, "what"), Int(p, "value", 0));
			}
			return Deflect.Stats();
		case "pixelgun_wallbang":
			PixelGun.SetWallbang(Bool(p, "on"));
			return Heap("Systems/Weapons", new string[1] { "worldMask" });
		case "pixelgun_save":
			PixelGun.Save();
			return Heap("Systems/Profile", new string[2] { "coins", "gems" });
		default:
			throw new Exception("unknown method: " + method);
		}
	}

	private static object DeflectSet(string flag, bool on)
	{
		switch (flag)
		{
		case "AutoParry":
			Deflect.SetAutoParry(on);
			break;
		case "AimDeflect":
			Deflect.SetAimDeflect(on);
			break;
		case "LegitParry":
			Deflect.SetLegitParry(on);
			break;
		case "FreezeLoop":
			Deflect.SetFreezeLoop(on);
			break;
		case "HuntTarget":
			Deflect.SetHuntTarget(on);
			break;
		case "Godmode":
			Deflect.SetGodmode(on);
			break;
		case "NoSwingCooldown":
			Deflect.SetNoSwingCooldown(on);
			break;
		case "LongParryWindow":
			Deflect.SetLongParryWindow(on);
			break;
		case "NoDashCooldown":
			Deflect.SetNoDashCooldown(on);
			break;
		case "SuperDash":
			Deflect.SetSuperDash(on);
			break;
		case "NoAbilityCooldown":
			Deflect.SetNoAbilityCooldown(on);
			break;
		case "LongGuard":
			Deflect.SetLongGuard(on);
			break;
		default:
			throw new Exception("unknown flag: " + flag);
		}
		return Deflect.Diag();
	}

	private unsafe static object Heap(string path, string[] names)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		Il2CppArrayBase<UdonBehaviour> components = val.GetComponents<UdonBehaviour>();
		if (components == null || components.Length == 0)
		{
			throw new Exception("no UdonBehaviour on " + path);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string text in names)
		{
			UdonBehaviour val2 = components[0];
			foreach (UdonBehaviour item in components)
			{
				try
				{
					IUdonProgram program = item._program;
					if (((program != null) ? program.SymbolTable : null) != null && item._program.SymbolTable.HasAddressForSymbol(text))
					{
						val2 = item;
						break;
					}
				}
				catch
				{
				}
			}
			IUdonProgram program2 = val2._program;
			IUdonSymbolTable val3 = ((program2 != null) ? program2.SymbolTable : null);
			IUdonProgram program3 = val2._program;
			IUdonHeap val4 = ((program3 != null) ? program3.Heap : null);
			if (val3 == null || val4 == null)
			{
				dictionary[text] = "no program";
				continue;
			}
			try
			{
				uint addressFromSymbol = val3.GetAddressFromSymbol(text);
				string text2 = "";
				try
				{
					Type symbolType = val3.GetSymbolType(text);
					text2 = ((symbolType != null) ? symbolType.FullName : null) ?? "";
				}
				catch
				{
				}
				Object heapVariable = val4.GetHeapVariable(addressFromSymbol);
				if (heapVariable == null)
				{
					dictionary[text] = text2 + " = null";
					continue;
				}
				byte* ptr = (byte*)(void*)((Il2CppObjectBase)heapVariable).Pointer + 16;
				string text3;
				switch (text2)
				{
				case "System.Single":
					text3 = ((float*)ptr)->ToString("0.###");
					break;
				case "System.Double":
					text3 = ((double*)ptr)->ToString("0.###");
					break;
				case "System.Int64":
					text3 = ((long*)ptr)->ToString();
					break;
				case "System.Int32":
					text3 = ((int*)ptr)->ToString();
					break;
				case "System.Boolean":
					text3 = (*ptr != 0).ToString();
					break;
				case "System.Single[]":
				{
					Il2CppStructArray<float> val7 = new Il2CppStructArray<float>(((Il2CppObjectBase)heapVariable).Pointer);
					List<string> list3 = new List<string>();
					for (int l = 0; l < ((Il2CppArrayBase<float>)(object)val7).Length && l < 64; l++)
					{
						list3.Add(((Il2CppArrayBase<float>)(object)val7)[l].ToString("0.###"));
					}
					text3 = "[" + string.Join(", ", list3) + "]";
					break;
				}
				case "System.Int32[]":
				{
					Il2CppStructArray<int> val6 = new Il2CppStructArray<int>(((Il2CppObjectBase)heapVariable).Pointer);
					List<string> list2 = new List<string>();
					for (int k = 0; k < ((Il2CppArrayBase<int>)(object)val6).Length && k < 64; k++)
					{
						list2.Add(((Il2CppArrayBase<int>)(object)val6)[k].ToString());
					}
					text3 = "[" + string.Join(", ", list2) + "]";
					break;
				}
				case "System.Boolean[]":
				{
					Il2CppStructArray<bool> val5 = new Il2CppStructArray<bool>(((Il2CppObjectBase)heapVariable).Pointer);
					List<string> list = new List<string>();
					for (int j = 0; j < ((Il2CppArrayBase<bool>)(object)val5).Length && j < 64; j++)
					{
						list.Add(((Il2CppArrayBase<bool>)(object)val5)[j] ? "1" : "0");
					}
					text3 = "[" + string.Join(",", list) + "]";
					break;
				}
				default:
					text3 = heapVariable.ToString();
					break;
				}
				dictionary[text] = text2 + " = " + text3;
			}
			catch (Exception ex)
			{
				dictionary[text] = "error: " + ex.Message;
			}
		}
		return dictionary;
	}

	private static List<string> UdonEvents(UdonBehaviour ub)
	{
		List<string> list = new List<string>();
		try
		{
			IUdonProgram program = ub._program;
			IUdonSymbolTable val = ((program != null) ? program.EntryPoints : null);
			if (val == null)
			{
				return list;
			}
			ImmutableArray<string> exportedSymbols = val.GetExportedSymbols();
			for (int i = 0; i < exportedSymbols.Length; i++)
			{
				list.Add(exportedSymbols[i]);
			}
		}
		catch
		{
		}
		list.Sort(StringComparer.Ordinal);
		return list;
	}

	private static List<string> UdonVariables(UdonBehaviour ub)
	{
		List<string> list = new List<string>();
		try
		{
			IUdonProgram program = ub._program;
			IUdonSymbolTable val = ((program != null) ? program.SymbolTable : null);
			if (val == null)
			{
				return list;
			}
			ImmutableArray<string> exportedSymbols = val.GetExportedSymbols();
			for (int i = 0; i < exportedSymbols.Length; i++)
			{
				string text = exportedSymbols[i];
				string text2 = "?";
				string text3 = "";
				try
				{
					Type symbolType = val.GetSymbolType(text);
					if (symbolType != (Type)null)
					{
						text2 = ((MemberInfo)symbolType).Name;
						if (PlainTypes.Contains(symbolType.FullName))
						{
							Object programVariable = ((AbstractUdonBehaviour)ub).GetProgramVariable(text);
							text3 = " = " + ((programVariable == null) ? "null" : programVariable.ToString());
						}
					}
				}
				catch
				{
				}
				if (text3.Length > 80)
				{
					text3 = text3.Substring(0, 80) + "...";
				}
				list.Add(text2 + " " + text + text3);
			}
		}
		catch (Exception ex)
		{
			list.Add("(variables unreadable: " + ex.Message + ")");
		}
		list.Sort(StringComparer.Ordinal);
		return list;
	}

	private static object UdonSymbols(string path, string filter)
	{
		GameObject val = Resolve(path) ?? throw new Exception("not found: " + path);
		List<string> list = new List<string>();
		foreach (UdonBehaviour component in val.GetComponents<UdonBehaviour>())
		{
			IUdonProgram program = component._program;
			IUdonSymbolTable val2 = ((program != null) ? program.SymbolTable : null);
			if (val2 == null)
			{
				continue;
			}
			ImmutableArray<string> symbols = val2.GetSymbols();
			for (int i = 0; i < symbols.Length; i++)
			{
				string text = symbols[i];
				if (string.IsNullOrEmpty(filter) || text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					string text2 = "?";
					try
					{
						Type symbolType = val2.GetSymbolType(text);
						text2 = ((symbolType != null) ? ((MemberInfo)symbolType).Name : null) ?? "?";
					}
					catch
					{
					}
					list.Add(text2 + " " + text);
				}
			}
		}
		list.Sort(StringComparer.Ordinal);
		return list;
	}

	private static object Udon(string path)
	{
		GameObject val = Resolve(path) ?? throw new Exception("not found: " + path);
		List<object> list = new List<object>();
		foreach (UdonBehaviour component in val.GetComponents<UdonBehaviour>())
		{
			list.Add(new
			{
				events = UdonEvents(component),
				variables = UdonVariables(component)
			});
		}
		return list;
	}

	private static object UdonDump(string root)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (UdonBehaviour item in Resources.FindObjectsOfTypeAll<UdonBehaviour>())
		{
			try
			{
				if ((Object)(object)item == (Object)null || (Object)(object)((Component)item).gameObject == (Object)null)
				{
					continue;
				}
				Scene scene = ((Component)item).gameObject.scene;
				if (!scene.IsValid() || item._program == null)
				{
					continue;
				}
				string text = FullPath(((Component)item).transform);
				if (!string.IsNullOrEmpty(root) && !text.StartsWith(root, StringComparison.Ordinal))
				{
					continue;
				}
				stringBuilder.Append("### ").Append(text).Append(((Component)item).gameObject.activeInHierarchy ? "" : "  (inactive)")
					.AppendLine();
				stringBuilder.Append("  events: ").Append(string.Join(", ", UdonEvents(item))).AppendLine();
				foreach (string item2 in UdonVariables(item))
				{
					stringBuilder.Append("  ").Append(item2).AppendLine();
				}
				num++;
			}
			catch
			{
			}
		}
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Karma", "udon_dump.txt");
		File.WriteAllText(text2, stringBuilder.ToString());
		return new
		{
			behaviours = num,
			file = text2
		};
	}

	private static object Patches()
	{
		List<string> list = new List<string>();
		foreach (MethodBase patchedMethod in HarmonyPatches.Instance.GetPatchedMethods())
		{
			list.Add(((patchedMethod.DeclaringType != null) ? (patchedMethod.DeclaringType.FullName + ".") : "") + patchedMethod.Name);
		}
		list.Sort(StringComparer.Ordinal);
		return new
		{
			count = list.Count,
			methods = list
		};
	}

	private static object UdonCall(string path, string ev, JsonElement p)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		UdonBehaviour val2 = null;
		foreach (UdonBehaviour component in val.GetComponents<UdonBehaviour>())
		{
			try
			{
				IUdonProgram program = component._program;
				if (((program != null) ? program.EntryPoints : null) != null && component._program.EntryPoints.HasExportedSymbol(ev))
				{
					val2 = component;
					break;
				}
			}
			catch
			{
			}
		}
		if ((Object)(object)val2 == (Object)null)
		{
			throw new Exception("no program with event " + ev);
		}
		IUdonSymbolTable st = val2._program.SymbolTable;
		IUdonHeap heap = val2._program.Heap;
		if (p.TryGetProperty("ints", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value.EnumerateObject())
			{
				Put<int>(item.Name, item.Value.GetInt32());
			}
		}
		if (p.TryGetProperty("floats", out var value2) && value2.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item2 in value2.EnumerateObject())
			{
				Put<float>(item2.Name, item2.Value.GetSingle());
			}
		}
		if (p.TryGetProperty("bools", out var value3) && value3.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item3 in value3.EnumerateObject())
			{
				Put<bool>(item3.Name, item3.Value.ValueKind == JsonValueKind.True);
			}
		}
		((AbstractUdonBehaviour)val2).SendCustomEvent(ev);
		string[] array = StrArr(p, "read");
		if (array.Length == 0)
		{
			return "ran " + ev;
		}
		return Heap(path, array);
		unsafe void Put<T>(string name, T val4) where T : unmanaged
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			if (!st.HasAddressForSymbol(name))
			{
				throw new Exception("no symbol " + name);
			}
			T val3 = val4;
			Object val5 = new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<T>.NativeClassPtr, (IntPtr)(&val3)));
			heap.SetHeapVariable(st.GetAddressFromSymbol(name), val5, Il2CppType.Of<T>());
		}
	}

	private static string Str(JsonElement p, string k)
	{
		if (p.ValueKind != JsonValueKind.Object || !p.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static bool Bool(JsonElement p, string k)
	{
		if (p.ValueKind == JsonValueKind.Object && p.TryGetProperty(k, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	private static int Int(JsonElement p, string k, int d)
	{
		if (p.ValueKind != JsonValueKind.Object || !p.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.Number)
		{
			return d;
		}
		return value.GetInt32();
	}

	private static string[] StrArr(JsonElement p, string k)
	{
		if (p.ValueKind != JsonValueKind.Object || !p.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return new string[0];
		}
		List<string> list = new List<string>();
		foreach (JsonElement item in value.EnumerateArray())
		{
			if (item.ValueKind == JsonValueKind.String)
			{
				list.Add(item.GetString());
			}
		}
		return list.ToArray();
	}

	private static object Proxy(object obj)
	{
		Il2CppObjectBase val = (Il2CppObjectBase)((obj is Il2CppObjectBase) ? obj : null);
		if (val == null)
		{
			return obj;
		}
		string text;
		try
		{
			text = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(IL2CPP.il2cpp_object_get_class(val.Pointer)));
		}
		catch
		{
			return obj;
		}
		if (string.IsNullOrEmpty(text))
		{
			return obj;
		}
		if (!_proxyCache.TryGetValue(text, out var value))
		{
			value = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type[] array;
				try
				{
					array = assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					array = ex.Types.Where((Type x) => x != null).ToArray();
				}
				catch
				{
					continue;
				}
				Type[] array2 = array;
				foreach (Type type in array2)
				{
					if (type.Name == text && typeof(Il2CppObjectBase).IsAssignableFrom(type))
					{
						value = type;
						break;
					}
				}
				if (value != null)
				{
					break;
				}
			}
			_proxyCache[text] = value;
		}
		if (value == null)
		{
			return obj;
		}
		try
		{
			return Activator.CreateInstance(value, val.Pointer) ?? obj;
		}
		catch
		{
			return obj;
		}
	}

	private static object DumpMembers(object obj)
	{
		obj = Proxy(obj);
		Type type = obj.GetType();
		List<object> list = new List<object>();
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo f in fields)
		{
			list.Add(new
			{
				kind = "field",
				name = f.Name,
				type = f.FieldType.Name,
				value = Safe(() => f.GetValue(obj))
			});
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo pr in properties)
		{
			if (pr.CanRead && pr.GetIndexParameters().Length == 0)
			{
				list.Add(new
				{
					kind = "prop",
					name = pr.Name,
					type = pr.PropertyType.Name,
					value = Safe(() => pr.GetValue(obj))
				});
			}
		}
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo mi in methods)
		{
			if (mi.GetParameters().Length == 0 && !(mi.ReturnType == typeof(void)) && (mi.Name.StartsWith("get_") || mi.Name.Contains("_get_")))
			{
				list.Add(new
				{
					kind = "getter",
					name = mi.Name,
					type = mi.ReturnType.Name,
					value = Safe(() => mi.Invoke(obj, null))
				});
			}
		}
		return new
		{
			type = type.FullName,
			members = list
		};
	}

	private static object Walk(string path, string component, string[] members)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		object obj = Proxy(FindComponent(val, component));
		if (obj == null)
		{
			throw new Exception("component not found: " + component);
		}
		foreach (string text in members)
		{
			if (obj == null)
			{
				throw new Exception("null before member: " + text);
			}
			Type type = obj.GetType();
			FieldInfo field = type.GetField(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			PropertyInfo propertyInfo = ((field == null) ? type.GetProperty(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : null);
			MethodInfo methodInfo = ((field == null && propertyInfo == null) ? type.GetMethod(text, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null) : null);
			object obj2;
			if (field != null)
			{
				obj2 = field.GetValue(obj);
			}
			else if (propertyInfo != null && propertyInfo.CanRead)
			{
				obj2 = propertyInfo.GetValue(obj);
			}
			else
			{
				if (!(methodInfo != null))
				{
					throw new Exception("member not found on " + type.Name + ": " + text);
				}
				obj2 = methodInfo.Invoke(obj, null);
			}
			obj = Proxy(obj2);
		}
		if (obj == null)
		{
			return null;
		}
		return DumpMembers(obj);
	}

	private static GameObject Resolve(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		GameObject val = GameObject.Find(path);
		if ((Object)(object)val != (Object)null)
		{
			return val;
		}
		foreach (Transform item in Resources.FindObjectsOfTypeAll<Transform>())
		{
			try
			{
				if (FullPath(item) == path)
				{
					return ((Component)item).gameObject;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static string FullPath(Transform t)
	{
		StringBuilder stringBuilder = new StringBuilder(((Object)t).name);
		Transform parent = t.parent;
		while ((Object)(object)parent != (Object)null)
		{
			stringBuilder.Insert(0, ((Object)parent).name + "/");
			parent = parent.parent;
		}
		return stringBuilder.ToString();
	}

	private static object Tree(string path, int depth)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(path))
		{
			List<object> list = new List<object>();
			{
				foreach (Transform item in Resources.FindObjectsOfTypeAll<Transform>())
				{
					try
					{
						if ((Object)(object)item.parent == (Object)null && (int)((Object)item).hideFlags == 0)
						{
							list.Add(Node(item, depth));
						}
					}
					catch
					{
					}
				}
				return list;
			}
		}
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		return Node(val.transform, depth);
	}

	private static object Node(Transform t, int depth)
	{
		List<object> list = new List<object>();
		if (depth > 0)
		{
			for (int i = 0; i < t.childCount; i++)
			{
				try
				{
					list.Add(Node(t.GetChild(i), depth - 1));
				}
				catch
				{
				}
			}
		}
		return new
		{
			name = ((Object)t).name,
			active = ((Component)t).gameObject.activeInHierarchy,
			children = list,
			childCount = t.childCount
		};
	}

	private static object Find(string text, bool exact, bool inactive)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		foreach (Transform item in Resources.FindObjectsOfTypeAll<Transform>())
		{
			try
			{
				if (!inactive && !((Component)item).gameObject.activeInHierarchy)
				{
					continue;
				}
				string name = ((Object)item).name;
				if (exact ? (name == text) : (name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					list.Add(FullPath(item));
					if (list.Count >= 200)
					{
						break;
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private static string RealTypeName(Component c)
	{
		try
		{
			return ((Object)(object)c == (Object)null) ? "<null>" : (((Object)c).GetIl2CppType().FullName ?? "<unknown>");
		}
		catch
		{
			return "<unknown>";
		}
	}

	private static object Components(string path)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		List<string> list = new List<string>();
		foreach (Component component in val.GetComponents<Component>())
		{
			try
			{
				list.Add(RealTypeName(component));
			}
			catch
			{
			}
		}
		return list;
	}

	private static Component FindComponent(GameObject go, string component)
	{
		int result = 0;
		int num = component?.LastIndexOf('#') ?? (-1);
		if (num > 0 && int.TryParse(component.Substring(num + 1), out result))
		{
			component = component.Substring(0, num);
		}
		foreach (Component component2 in go.GetComponents<Component>())
		{
			try
			{
				if (!((Object)(object)component2 == (Object)null))
				{
					Type il2CppType = ((Object)component2).GetIl2CppType();
					if (il2CppType != (Type)null && (((MemberInfo)il2CppType).Name == component || il2CppType.FullName == component || (il2CppType.FullName != null && il2CppType.FullName.EndsWith("." + component))) && result-- <= 0)
					{
						return component2;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static object Fields(string path, string component)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		Component val2 = FindComponent(val, component);
		if ((Object)(object)val2 == (Object)null)
		{
			throw new Exception("component not found: " + component);
		}
		return DumpMembers(val2);
	}

	private static object MemberGet(string path, string component, string member)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		object c = Proxy(FindComponent(val, component));
		if (c == null)
		{
			throw new Exception("component not found: " + component);
		}
		Type type = c.GetType();
		FieldInfo f = type.GetField(member, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (f != null)
		{
			return Safe(() => f.GetValue(c));
		}
		PropertyInfo pr = type.GetProperty(member, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (pr != null)
		{
			return Safe(() => pr.GetValue(c));
		}
		MethodInfo mi = type.GetMethod(member, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
		if (mi != null)
		{
			return Safe(() => mi.Invoke(c, null));
		}
		throw new Exception("member not found: " + member);
	}

	private static object ReadText(string path)
	{
		GameObject val = Resolve(path);
		if ((Object)(object)val == (Object)null)
		{
			throw new Exception("not found: " + path);
		}
		List<object> list = new List<object>();
		foreach (Component componentsInChild in val.GetComponentsInChildren<Component>(true))
		{
			try
			{
				object c = Proxy(componentsInChild);
				Type type = c.GetType();
				PropertyInfo pr = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
				if (pr != null && pr.PropertyType == typeof(string))
				{
					list.Add(new
					{
						type = type.Name,
						text = Safe(() => pr.GetValue(c))
					});
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private static string Safe(Func<object> get)
	{
		try
		{
			return get()?.ToString();
		}
		catch (Exception ex)
		{
			return "<err: " + ex.Message + ">";
		}
	}
}
