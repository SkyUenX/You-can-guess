using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

public static class GlowEffects
{
	private static List<GlowEffect> _all;

	public static string Folder => Path.Combine(Environment.CurrentDirectory, "UserData", "Karma", "Assets", "Glow");

	public static List<GlowEffect> All
	{
		get
		{
			if (_all == null)
			{
				Scan();
			}
			return _all;
		}
	}

	public static void Scan()
	{
		EnsureWraithAsset();
		List<GlowEffect> list = new List<GlowEffect>();
		try
		{
			if (Directory.Exists(Folder))
			{
				string[] directories = Directory.GetDirectories(Folder);
				foreach (string text in directories)
				{
					GlowEffect glowEffect = new GlowEffect
					{
						Name = Path.GetFileName(text),
						Folder = text
					};
					glowEffect.Label = glowEffect.Name;
					string path = Path.Combine(text, "effect.cfg");
					try
					{
						if (File.Exists(path))
						{
							glowEffect.Parse(File.ReadAllText(path));
						}
					}
					catch
					{
					}
					if (Directory.GetFiles(text, "*.png").Length != 0)
					{
						list.Add(glowEffect);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Glow: reading " + Folder + ": " + ex.Message);
		}
		list.Sort((GlowEffect a, GlowEffect b) => (a.Order == b.Order) ? string.Compare(a.Label, b.Label, StringComparison.OrdinalIgnoreCase) : a.Order.CompareTo(b.Order));
		list.Add(new GlowEffect
		{
			Name = "Classic",
			Label = "Classic",
			BuiltIn = true,
			Order = 1000,
			Fps = 14f,
			Pulse = "flicker"
		});
		_all = list;
		MelonLogger.Msg($"[Karma] Menu Glow: {list.Count} effect(s): {string.Join(", ", list.Select((GlowEffect x) => x.Label))}");
	}

	public static GlowEffect Find(string name)
	{
		foreach (GlowEffect item in All)
		{
			if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase) || string.Equals(item.Label, name, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return null;
	}

	internal static Sprite LoadSprite(string path, int border)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
			if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(File.ReadAllBytes(path))))
			{
				return null;
			}
			((Texture)val).wrapMode = (TextureWrapMode)1;
			((Texture)val).filterMode = (FilterMode)1;
			((Object)val).name = "KarmaGlow_" + Path.GetFileNameWithoutExtension(path);
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			float num = Math.Min(border, Math.Min(((Texture)val).width, ((Texture)val).height) / 2 - 1);
			Sprite val2 = ((border > 0) ? Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(num, num, num, num)) : Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f));
			((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
			return val2;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Glow: " + Path.GetFileName(path) + ": " + ex.Message);
			return null;
		}
	}

	internal static Texture2D NeonTexture()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(256, 256, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		Color32[] array = new Color32[65536];
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				float num = Math.Max(Math.Max(96 - j, 0), j - 159);
				float num2 = Math.Max(Math.Max(96 - i, 0), i - 159);
				float num3 = (float)Math.Sqrt(num * num + num2 * num2) / 96f;
				if (num3 <= 0f)
				{
					array[i * 256 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0);
					continue;
				}
				float num4 = Mathf.Exp((0f - num3 * num3) / 0.0025000002f);
				float num5 = Mathf.Exp((0f - num3 * num3) / 0.09f) * 0.5f;
				float num6 = Mathf.Clamp01(num4 + num5);
				array[i * 256 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num6 * 255f));
			}
		}
		val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
		val.Apply(false, false);
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		return val;
	}

	internal static Sprite[] NeonFrames()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = NeonTexture();
		int width = ((Texture)val).width;
		int num = 96;
		Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)width, (float)width), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4((float)num, (float)num, (float)num, (float)num));
		((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
		return new Sprite[1] { val2 };
	}

	private static void EnsureWraithAsset()
	{
		try
		{
			string text = Path.Combine(Folder, "Wraith");
			string path = Path.Combine(text, "frame_00.png");
			string path2 = Path.Combine(text, "effect.cfg");
			if (File.Exists(path) && File.Exists(path2))
			{
				return;
			}
			Directory.CreateDirectory(text);
			if (!File.Exists(path))
			{
				Texture2D val = NeonTexture();
				Il2CppStructArray<byte> val2 = ImageConversion.EncodeToPNG(val);
				byte[] array = new byte[((Il2CppArrayBase<byte>)(object)val2).Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ((Il2CppArrayBase<byte>)(object)val2)[i];
				}
				File.WriteAllBytes(path, array);
				try
				{
					Object.Destroy((Object)(object)val);
				}
				catch
				{
				}
			}
			if (!File.Exists(path2))
			{
				File.WriteAllText(path2, "# Karma 'Wraith' neon-outline menu glow (white frame, tinted by the live theme colour)\nlabel=Wraith\norder=0\nborder=96\nfps=0\npulse=neon\nsizepulse=0.04\n");
			}
			MelonLogger.Msg("[Karma] Menu Glow: Wraith asset ready at " + text);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Menu Glow: Wraith asset: " + ex.Message);
		}
	}

	internal static Sprite[] ClassicFrames()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Sprite[] array = new Sprite[4];
		Random random = new Random(1885);
		for (int i = 0; i < array.Length; i++)
		{
			Texture2D val = new Texture2D(256, 256, (TextureFormat)4, false);
			((Texture)val).wrapMode = (TextureWrapMode)1;
			((Texture)val).filterMode = (FilterMode)1;
			float num = (float)random.NextDouble() * 100f;
			Color32[] array2 = new Color32[65536];
			for (int j = 0; j < 256; j++)
			{
				for (int k = 0; k < 256; k++)
				{
					float num2 = Math.Max(Math.Max(96 - k, 0), k - 159);
					float num3 = Math.Max(Math.Max(96 - j, 0), j - 159);
					float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3) / 96f;
					if (num4 <= 0f)
					{
						array2[j * 256 + k] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0);
						continue;
					}
					float num5 = (float)Math.Atan2((float)j - 128f, (float)k - 128f);
					float num6 = Mathf.PerlinNoise(num + num5 * 3.1f, num + num4 * 5f) * 0.6f + Mathf.PerlinNoise(num * 2f + (float)k * 0.09f, num + (float)j * 0.09f) * 0.4f;
					float num7 = 0.45f + 0.5f * num6;
					float num8 = Math.Clamp(1f - num4 / num7, 0f, 1f);
					num8 *= num8;
					float num9 = Math.Clamp(1f - num4 / 0.12f, 0f, 1f);
					num8 = Math.Clamp(num8 * 0.85f + num9 * 0.9f, 0f, 1f);
					array2[j * 256 + k] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num8 * 255f));
				}
			}
			val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array2));
			val.Apply(false, false);
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, 256f, 256f), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(96f, 96f, 96f, 96f));
			((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
			array[i] = val2;
		}
		return array;
	}
}
