using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Il2CppVRC.Core;
using Karma.Console;
using Karma.Extensions;
using MelonLoader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Karma.Core;

internal static class HotswapUploader
{
	private const string ApiBase = "https://api.vrchat.cloud/api/1";

	private const long MAX_DECLARED_SIZE = 200000000L;

	internal static IEnumerator RipUploadAndWear(string localPath, string originalAvatarId, string avatarName, string thumbnailUrl)
	{
		if (!File.Exists(localPath))
		{
			Log("VRCA not found: " + localPath);
			yield break;
		}
		string auth = null;
		try
		{
			auth = ApiCredentials.authToken;
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(auth))
		{
			Log("Not logged in");
			yield break;
		}
		byte[] bytes;
		try
		{
			bytes = File.ReadAllBytes(localPath);
		}
		catch (Exception ex)
		{
			Log("Read failed: " + ex.Message);
			yield break;
		}
		Log($"Uploading {bytes.Length / 1024}KB...");
		MelonLogger.Msg($"[Karma][Hotswap] file={localPath} size={bytes.Length}");
		string jsonBody = JsonConvert.SerializeObject(new
		{
			name = "karma-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
			mimeType = "application/x-avatar",
			extension = ".vrca"
		});
		string fileRespText = null;
		yield return HttpPost("https://api.vrchat.cloud/api/1/file", jsonBody, auth, (string r) =>
		{
			fileRespText = r;
		});
		if (fileRespText == null)
		{
			Log("Create file record failed");
			yield break;
		}
		string fileId;
		try
		{
			fileId = JObject.Parse(fileRespText)["id"]?.ToString();
		}
		catch
		{
			fileId = null;
		}
		if (string.IsNullOrEmpty(fileId))
		{
			Log("No file ID");
			MelonLogger.Warning("[Karma][Hotswap] " + fileRespText);
			yield break;
		}
		MelonLogger.Msg("[Karma][Hotswap] fileId=" + fileId);
		string fileMd5 = ComputeMd5Base64(bytes);
		byte[] sigBytes = GenerateRsyncSignature(bytes);
		string sigMd5 = ComputeMd5Base64(sigBytes);
		MelonLogger.Msg($"[Karma][Hotswap] size={bytes.Length} sig={sigBytes.Length}B");
		long actualSize = bytes.Length;
		long declaredSize = Math.Min(actualSize, 200000000L);
		bool spoofed = declaredSize < actualSize;
		if (spoofed)
		{
			MelonLogger.Msg($"[Karma][Hotswap] Spoofing size: {actualSize} → {declaredSize}");
		}
		int numParts = Math.Max(1, (int)((actualSize + 10485760 - 1) / 10485760));
		string text = JsonConvert.SerializeObject((numParts > 1) ? ((object)new
		{
			fileMd5 = fileMd5,
			fileSizeInBytes = declaredSize,
			signatureMd5 = sigMd5,
			signatureSizeInBytes = sigBytes.Length,
			multipartUpload = true,
			parts = numParts
		}) : ((object)new
		{
			fileMd5 = fileMd5,
			fileSizeInBytes = declaredSize,
			signatureMd5 = sigMd5,
			signatureSizeInBytes = sigBytes.Length
		}));
		MelonLogger.Msg("[Karma][Hotswap] version req: " + text.Substring(0, Math.Min(200, text.Length)));
		string versionRespText = null;
		yield return HttpPost("https://api.vrchat.cloud/api/1/file/" + fileId, text, auth, (string r) =>
		{
			versionRespText = r;
		});
		if ((versionRespText == null) & spoofed)
		{
			int num = Math.Max(1, (int)((declaredSize + 10485760 - 1) / 10485760));
			MelonLogger.Msg($"[Karma][Hotswap] Retrying with {num} declared parts (real data split across fewer URLs)");
			numParts = num;
			text = JsonConvert.SerializeObject((numParts > 1) ? ((object)new
			{
				fileMd5 = fileMd5,
				fileSizeInBytes = declaredSize,
				signatureMd5 = sigMd5,
				signatureSizeInBytes = sigBytes.Length,
				multipartUpload = true,
				parts = numParts
			}) : ((object)new
			{
				fileMd5 = fileMd5,
				fileSizeInBytes = declaredSize,
				signatureMd5 = sigMd5,
				signatureSizeInBytes = sigBytes.Length
			}));
			yield return HttpPost("https://api.vrchat.cloud/api/1/file/" + fileId, text, auth, (string r) =>
			{
				versionRespText = r;
			});
		}
		if (versionRespText == null)
		{
			Log("Create version failed");
			yield break;
		}
		MelonLogger.Msg("[Karma][Hotswap] versionResp=" + versionRespText.Substring(0, Math.Min(2000, versionRespText.Length)));
		int versionNum = 1;
		string uploadId = null;
		try
		{
			JObject jObject = JObject.Parse(versionRespText);
			JToken jToken;
			if (jObject["versions"] is JArray { Count: >0 } jArray)
			{
				jToken = jArray[jArray.Count - 1];
				versionNum = jToken["version"]?.Value<int>() ?? 1;
			}
			else
			{
				jToken = jObject;
				versionNum = jObject["version"]?.Value<int>() ?? 1;
			}
			JToken jToken2 = jToken?["file"];
			jToken?["signature"]?["url"]?.ToString();
			if (jToken2 != null)
			{
				jToken2["url"]?.ToString();
				JToken jToken3 = jToken2["multipartUpload"] ?? jToken2;
				uploadId = jToken3["uploadId"]?.ToString();
				_ = (jToken3["parts"] as JArray) ?? (jToken2["parts"] as JArray);
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Warning("[Karma][Hotswap] Parse version resp: " + ex2.Message);
		}
		string fileUploadUrl = null;
		JArray multipartParts = null;
		if (numParts == 1)
		{
			string startResp = null;
			yield return HttpPutJson("https://api.vrchat.cloud/api/1" + $"/file/{fileId}/{versionNum}/file?partNumber=1", "{}", auth, (string r) =>
			{
				startResp = r;
			});
			MelonLogger.Msg("[Karma][Hotswap] startFile(1)=" + (startResp ?? "FAILED").Substring(0, Math.Min(800, (startResp ?? "FAILED").Length)));
			if (!string.IsNullOrEmpty(startResp))
			{
				try
				{
					fileUploadUrl = JObject.Parse(startResp)["url"]?.ToString();
				}
				catch
				{
				}
			}
		}
		else
		{
			List<JObject> parts = new List<JObject>();
			for (int p = 1; p <= numParts; p++)
			{
				string partResp = null;
				yield return HttpPutJson("https://api.vrchat.cloud/api/1" + $"/file/{fileId}/{versionNum}/file?partNumber={p}", "{}", auth, (string r) =>
				{
					partResp = r;
				});
				MelonLogger.Msg($"[Karma][Hotswap] startFile({p})=" + (partResp ?? "FAILED").Substring(0, Math.Min(400, (partResp ?? "FAILED").Length)));
				if (string.IsNullOrEmpty(partResp))
				{
					continue;
				}
				try
				{
					string text2 = JObject.Parse(partResp)["url"]?.ToString();
					if (!string.IsNullOrEmpty(text2))
					{
						parts.Add(new JObject
						{
							["url"] = text2,
							["partNumber"] = p
						});
					}
				}
				catch
				{
				}
			}
			if (parts.Count > 0)
			{
				multipartParts = new JArray(parts);
			}
		}
		string sigUploadUrl = null;
		string sigStartResp = null;
		yield return HttpPutJson("https://api.vrchat.cloud/api/1" + $"/file/{fileId}/{versionNum}/signature?partNumber=1", "{}", auth, (string r) =>
		{
			sigStartResp = r;
		});
		MelonLogger.Msg("[Karma][Hotswap] startSig=" + (sigStartResp ?? "FAILED").Substring(0, Math.Min(400, (sigStartResp ?? "FAILED").Length)));
		if (!string.IsNullOrEmpty(sigStartResp))
		{
			try
			{
				sigUploadUrl = JObject.Parse(sigStartResp)["url"]?.ToString();
			}
			catch
			{
			}
		}
		MelonLogger.Msg($"[Karma][Hotswap] fileUploadUrl={fileUploadUrl?.Substring(0, Math.Min(80, fileUploadUrl?.Length ?? 0))} parts={multipartParts?.Count} sigUrl={((sigUploadUrl != null) ? "OK" : "null")}");
		string _ign = null;
		if (multipartParts != null && multipartParts.Count > 0)
		{
			int p = multipartParts.Count;
			int realPartSize = (int)((actualSize + p - 1) / p);
			MelonLogger.Msg($"[Karma][Hotswap] Multipart: {p} URLs, ~{realPartSize / 1024}KB each, uploadId={uploadId}");
			Log($"Uploading {p} parts ({bytes.Length / 1024}KB)...");
			List<string> etags = new List<string>();
			for (int i = 0; i < p; i++)
			{
				string text3 = multipartParts[i]["url"]?.ToString();
				if (string.IsNullOrEmpty(text3))
				{
					Log($"Part {i + 1} has no URL");
					yield break;
				}
				int num2 = i * realPartSize;
				int len = Math.Min(realPartSize, bytes.Length - num2);
				if (len <= 0)
				{
					break;
				}
				byte[] array = new byte[len];
				Array.Copy(bytes, num2, array, 0, len);
				string etag = null;
				bool partOk = false;
				yield return HttpPutBytesGetEtag(text3, array, (bool ok, string e) =>
				{
					partOk = ok;
					etag = e;
				});
				if (!partOk)
				{
					Log($"Part {i + 1} upload failed");
					yield break;
				}
				etags.Add(etag ?? "");
				MelonLogger.Msg($"[Karma][Hotswap] Part {i + 1}/{p} OK ({len / 1024}KB) etag={etag}");
				if (i % 5 == 4)
				{
					Log($"Part {i + 1}/{p} uploaded...");
				}
			}
			string jsonBody2 = JsonConvert.SerializeObject(new { etags });
			yield return HttpPut("https://api.vrchat.cloud/api/1" + $"/file/{fileId}/{versionNum}/file/finish", jsonBody2, auth, (string r) =>
			{
				_ign = r;
			});
			MelonLogger.Msg("[Karma][Hotswap] multipart/finish: " + (_ign ?? "null"));
		}
		else
		{
			if (string.IsNullOrEmpty(fileUploadUrl))
			{
				Log("No upload URL in response");
				yield break;
			}
			MelonLogger.Msg($"[Karma][Hotswap] Direct upload ({bytes.Length / 1024}KB): {fileUploadUrl.Substring(0, Math.Min(80, fileUploadUrl.Length))}...");
			Log($"Uploading {bytes.Length / 1024}KB to CDN...");
			bool s3Ok = false;
			yield return HttpPutBytes(fileUploadUrl, bytes, (bool r) =>
			{
				s3Ok = r;
			});
			if (!s3Ok)
			{
				Log("S3 upload failed");
				yield break;
			}
			MelonLogger.Msg("[Karma][Hotswap] Direct upload OK");
			yield return HttpPut("https://api.vrchat.cloud/api/1" + $"/file/{fileId}/{versionNum}/file/finish", "{}", auth, (string r) =>
			{
				_ign = r;
			});
			MelonLogger.Msg("[Karma][Hotswap] file/finish: " + (_ign ?? "null"));
		}
		if (!string.IsNullOrEmpty(sigUploadUrl))
		{
			yield return HttpPutBytes(sigUploadUrl, sigBytes, (bool r) =>
			{
			});
		}
		yield return HttpPut("https://api.vrchat.cloud/api/1" + $"/file/{fileId}/{versionNum}/signature/finish", "{}", auth, (string r) =>
		{
			_ign = r;
		});
		MelonLogger.Msg("[Karma][Hotswap] sig/finish: " + (_ign ?? "null"));
		Log("Bundle uploaded! Creating avatar...");
		string assetUrl = $"{"https://api.vrchat.cloud/api/1"}/file/{fileId}/{versionNum}/file";
		string text4 = (string.IsNullOrEmpty(avatarName) ? "Hotswap" : avatarName).Replace("\\", "").Replace("\"", "").Replace("\n", "")
			.Replace("\r", "");
		string imageUrl = thumbnailUrl ?? "";
		string jsonBody3 = JsonConvert.SerializeObject(new
		{
			name = "Karma: " + text4,
			description = "Hotswapped via Karma",
			imageUrl = imageUrl,
			releaseStatus = "private",
			assetUrl = assetUrl,
			assetVersion = 3,
			unityVersion = "2022.3.22f1",
			tags = Array.Empty<string>()
		});
		string avatarRespText = null;
		yield return HttpPost("https://api.vrchat.cloud/api/1/avatars", jsonBody3, auth, (string r) =>
		{
			avatarRespText = r;
		});
		if (avatarRespText == null)
		{
			Log("Avatar creation failed");
			yield break;
		}
		string text5;
		try
		{
			text5 = JObject.Parse(avatarRespText)["id"]?.ToString();
		}
		catch
		{
			text5 = null;
		}
		if (string.IsNullOrEmpty(text5))
		{
			Log("No avatar ID in response");
			MelonLogger.Warning("[Karma][Hotswap] avatarResp=" + avatarRespText);
		}
		else
		{
			MelonLogger.Msg("[Karma][Hotswap] Created avatar: " + text5);
			Log("Switching to hotswapped avatar...");
			AvatarExtensions.ChangeAvatar(text5);
		}
	}

	private static IEnumerator HttpPost(string url, string jsonBody, string auth, Action<string> onDone)
	{
		string result = null;
		bool done = false;
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				using HttpClient client = MakeClient(auth);
				StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
				HttpResponseMessage resp = await client.PostAsync(url, content);
				result = await resp.Content.ReadAsStringAsync();
				if (!resp.IsSuccessStatusCode)
				{
					MelonLogger.Warning($"[Karma][Hotswap] POST {url} → {(int)resp.StatusCode}: {result}");
					result = null;
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma][Hotswap] POST ex: " + ex.Message);
			}
			finally
			{
				done = true;
			}
		});
		while (!done)
		{
			yield return null;
		}
		onDone(result);
	}

	private static IEnumerator HttpPutJson(string url, string jsonBody, string auth, Action<string> onDone)
	{
		string result = null;
		bool done = false;
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				using HttpClient client = MakeClient(auth);
				StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
				HttpResponseMessage resp = await client.PutAsync(url, content);
				result = await resp.Content.ReadAsStringAsync();
				if (!resp.IsSuccessStatusCode)
				{
					MelonLogger.Warning($"[Karma][Hotswap] PutJson {url} → {(int)resp.StatusCode}: {result}");
					result = null;
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma][Hotswap] PutJson ex: " + ex.Message);
			}
			finally
			{
				done = true;
			}
		});
		while (!done)
		{
			yield return null;
		}
		onDone(result);
	}

	private static IEnumerator HttpPut(string url, string jsonBody, string auth, Action<string> onDone)
	{
		string result = null;
		bool done = false;
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				using HttpClient client = MakeClient(auth);
				StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
				HttpResponseMessage resp = await client.PutAsync(url, content);
				result = await resp.Content.ReadAsStringAsync();
				if (!resp.IsSuccessStatusCode)
				{
					MelonLogger.Warning($"[Karma][Hotswap] PUT {url} → {(int)resp.StatusCode}");
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma][Hotswap] PUT ex: " + ex.Message);
			}
			finally
			{
				done = true;
			}
		});
		while (!done)
		{
			yield return null;
		}
		onDone(result);
	}

	private static IEnumerator HttpPutBytesGetEtag(string url, byte[] data, Action<bool, string> onDone)
	{
		bool ok = false;
		string etag = null;
		bool done = false;
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				using HttpClient client = new HttpClient
				{
					Timeout = TimeSpan.FromMinutes(10.0)
				};
				client.DefaultRequestHeaders.Add("User-Agent", "VRC.Core.BestHTTP");
				ByteArrayContent byteArrayContent = new ByteArrayContent(data);
				byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
				HttpResponseMessage httpResponseMessage = await client.PutAsync(url, byteArrayContent);
				ok = httpResponseMessage.IsSuccessStatusCode || httpResponseMessage.StatusCode == HttpStatusCode.NoContent;
				if (httpResponseMessage.Headers.ETag != null)
				{
					etag = httpResponseMessage.Headers.ETag.Tag?.Trim('"');
				}
				if (!ok)
				{
					string text = $"[Karma][Hotswap] Part PUT → {(int)httpResponseMessage.StatusCode}: ";
					MelonLogger.Warning(text + await httpResponseMessage.Content.ReadAsStringAsync());
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma][Hotswap] Part PUT ex: " + ex.Message);
			}
			finally
			{
				done = true;
			}
		});
		while (!done)
		{
			yield return null;
		}
		onDone(ok, etag);
	}

	private static IEnumerator HttpPutBytes(string url, byte[] data, Action<bool> onDone)
	{
		bool ok = false;
		bool done = false;
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				using HttpClient client = new HttpClient
				{
					Timeout = TimeSpan.FromMinutes(10.0)
				};
				client.DefaultRequestHeaders.Add("User-Agent", "VRC.Core.BestHTTP");
				ByteArrayContent byteArrayContent = new ByteArrayContent(data);
				byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
				HttpResponseMessage httpResponseMessage = await client.PutAsync(url, byteArrayContent);
				ok = httpResponseMessage.IsSuccessStatusCode || httpResponseMessage.StatusCode == HttpStatusCode.NoContent;
				if (!ok)
				{
					string text = $"[Karma][Hotswap] S3 PUT → {(int)httpResponseMessage.StatusCode}: ";
					MelonLogger.Warning(text + await httpResponseMessage.Content.ReadAsStringAsync());
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma][Hotswap] S3 PUT ex: " + ex.Message);
			}
			finally
			{
				done = true;
			}
		});
		while (!done)
		{
			yield return null;
		}
		onDone(ok);
	}

	private static HttpClient MakeClient(string auth)
	{
		return new HttpClient
		{
			DefaultRequestHeaders = 
			{
				{
					"Cookie",
					"auth=" + auth + "; apiKey=JlE5Jldo5Jibnk5O5hTx6XVqsJu4WJ26"
				},
				{ "User-Agent", "VRC.Core.BestHTTP" }
			}
		};
	}

	private static string ComputeMd5Base64(byte[] data)
	{
		using MD5 mD = MD5.Create();
		return Convert.ToBase64String(mD.ComputeHash(data));
	}

	private static void Log(string msg)
	{
		try
		{
			VRConsole.Log("[Hotswap] " + msg);
		}
		catch
		{
		}
		MelonLogger.Msg("[Karma][Hotswap] " + msg);
	}

	private static byte[] GenerateRsyncSignature(byte[] data, int blockLen = 131072, int strongLen = 8)
	{
		int num = ((data.Length != 0) ? ((data.Length + blockLen - 1) / blockLen) : 0);
		byte[] array = new byte[12 + num * (4 + strongLen)];
		WriteBE32(array, 0, 1920139574u);
		WriteBE32(array, 4, (uint)blockLen);
		WriteBE32(array, 8, (uint)strongLen);
		int num2 = 12;
		for (int i = 0; i < num; i++)
		{
			int num3 = i * blockLen;
			int len = Math.Min(blockLen, data.Length - num3);
			uint v = RollingChecksum(data, num3, len);
			WriteBE32(array, num2, v);
			num2 += 4;
			Array.Copy(MD4Block(data, num3, len), 0, array, num2, strongLen);
			num2 += strongLen;
		}
		return array;
	}

	private static uint RollingChecksum(byte[] buf, int offset, int len)
	{
		uint num = 0u;
		uint num2 = 0u;
		for (int i = 0; i < len; i++)
		{
			num += (uint)(buf[offset + i] + 31);
			num2 += num;
		}
		return ((num2 & 0xFFFF) << 16) | (num & 0xFFFF);
	}

	private static void WriteBE32(byte[] buf, int off, uint v)
	{
		buf[off] = (byte)(v >> 24);
		buf[off + 1] = (byte)(v >> 16);
		buf[off + 2] = (byte)(v >> 8);
		buf[off + 3] = (byte)v;
	}

	private static byte[] MD4Block(byte[] data, int offset, int len)
	{
		long value = (long)len * 8L;
		int num = ((len + 8) / 64 + 1) * 64;
		byte[] array = new byte[num];
		Array.Copy(data, offset, array, 0, len);
		array[len] = 128;
		Array.Copy(BitConverter.GetBytes(value), 0, array, num - 8, 8);
		uint num2 = 1732584193u;
		uint num3 = 4023233417u;
		uint num4 = 2562383102u;
		uint num5 = 271733878u;
		for (int i = 0; i < num; i += 64)
		{
			uint[] array2 = new uint[16];
			for (int j = 0; j < 16; j++)
			{
				array2[j] = BitConverter.ToUInt32(array, i + j * 4);
			}
			uint num6 = num2;
			uint num7 = num3;
			uint num8 = num4;
			uint num9 = num5;
			int[] array3 = new int[4] { 3, 7, 11, 19 };
			for (int k = 0; k < 16; k++)
			{
				uint v = num2 + ((num3 & num4) | (~num3 & num5)) + array2[k];
				num2 = num5;
				num5 = num4;
				num4 = num3;
				num3 = Rol(v, array3[k % 4]);
			}
			int[] array4 = new int[16]
			{
				0, 4, 8, 12, 1, 5, 9, 13, 2, 6,
				10, 14, 3, 7, 11, 15
			};
			int[] array5 = new int[4] { 3, 5, 9, 13 };
			for (int l = 0; l < 16; l++)
			{
				uint v2 = num2 + ((num3 & num4) | (num3 & num5) | (num4 & num5)) + array2[array4[l]] + 1518500249;
				num2 = num5;
				num5 = num4;
				num4 = num3;
				num3 = Rol(v2, array5[l % 4]);
			}
			int[] array6 = new int[16]
			{
				0, 8, 4, 12, 2, 10, 6, 14, 1, 9,
				5, 13, 3, 11, 7, 15
			};
			int[] array7 = new int[4] { 3, 9, 11, 15 };
			for (int m = 0; m < 16; m++)
			{
				uint v3 = num2 + (num3 ^ num4 ^ num5) + array2[array6[m]] + 1859775393;
				num2 = num5;
				num5 = num4;
				num4 = num3;
				num3 = Rol(v3, array7[m % 4]);
			}
			num2 += num6;
			num3 += num7;
			num4 += num8;
			num5 += num9;
		}
		byte[] array8 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num2), 0, array8, 0, 4);
		Array.Copy(BitConverter.GetBytes(num3), 0, array8, 4, 4);
		Array.Copy(BitConverter.GetBytes(num4), 0, array8, 8, 4);
		Array.Copy(BitConverter.GetBytes(num5), 0, array8, 12, 4);
		return array8;
	}

	private static uint Rol(uint v, int n)
	{
		return (v << n) | (v >> 32 - n);
	}
}
