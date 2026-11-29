using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace Karma.Modules;

internal static class GifDecoder
{
	public sealed class Frame
	{
		public Texture2D Tex;

		public float Delay;
	}

	public static List<Frame> Decode(byte[] d, int maxDim = 512)
	{
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		if (d == null || d.Length < 13 || d[0] != 71 || d[1] != 73 || d[2] != 70)
		{
			return null;
		}
		int num = 6;
		int num2 = d[num] | (d[num + 1] << 8);
		num += 2;
		int num3 = d[num] | (d[num + 1] << 8);
		num += 2;
		byte b = d[num++];
		num++;
		num++;
		Color32[] array = null;
		if ((b & 0x80) != 0)
		{
			int n = 2 << (b & 7);
			array = ReadTable(d, ref num, n);
		}
		List<Frame> list = new List<Frame>();
		Color32[] array2 = new Color32[num2 * num3];
		Color32[] array3 = null;
		int num4 = 10;
		int num5 = -1;
		int num6 = 0;
		bool flag = false;
		while (num < d.Length)
		{
			switch (d[num++])
			{
			case 33:
				if (d[num++] == 249)
				{
					int num15 = d[num++];
					byte b3 = d[num];
					num6 = (b3 >> 2) & 7;
					num5 = (((b3 & 1) != 0) ? d[num + 3] : (-1));
					num4 = d[num + 1] | (d[num + 2] << 8);
					num += num15;
					num = SkipSubBlocks(d, num);
					flag = true;
				}
				else
				{
					num = SkipSubBlocks(d, num);
				}
				continue;
			case 44:
			{
				int num7 = d[num] | (d[num + 1] << 8);
				num += 2;
				int num8 = d[num] | (d[num + 1] << 8);
				num += 2;
				int num9 = d[num] | (d[num + 1] << 8);
				num += 2;
				int num10 = d[num] | (d[num + 1] << 8);
				num += 2;
				byte b2 = d[num++];
				Color32[] array4 = null;
				if ((b2 & 0x80) != 0)
				{
					array4 = ReadTable(d, ref num, 2 << (b2 & 7));
				}
				bool flag2 = (b2 & 0x40) != 0;
				Color32[] array5 = array4 ?? array;
				int minCode = d[num++];
				byte[] array6 = LzwDecode(ReadSubBlocks(d, ref num), minCode, num9 * num10);
				if (num6 == 3)
				{
					array3 = (Color32[])array2.Clone();
				}
				if (array5 != null && array6 != null)
				{
					int[] array7 = (flag2 ? InterlaceRows(num10) : null);
					for (int i = 0; i < num10; i++)
					{
						int num11 = num8 + ((array7 != null) ? array7[i] : i);
						if (num11 < 0 || num11 >= num3)
						{
							continue;
						}
						for (int j = 0; j < num9; j++)
						{
							int num12 = i * num9 + j;
							if (num12 >= array6.Length)
							{
								break;
							}
							int num13 = array6[num12];
							if (num13 != num5)
							{
								int num14 = num7 + j;
								if (num14 >= 0 && num14 < num2 && num13 < array5.Length)
								{
									array2[(num3 - 1 - num11) * num2 + num14] = array5[num13];
								}
							}
						}
					}
				}
				list.Add(new Frame
				{
					Tex = MakeFrameTex(array2, num2, num3, maxDim),
					Delay = Mathf.Max(0.02f, (float)(flag ? num4 : 10) / 100f)
				});
				switch (num6)
				{
				case 2:
				{
					for (int k = 0; k < array2.Length; k++)
					{
						array2[k] = new Color32((byte)0, (byte)0, (byte)0, (byte)0);
					}
					break;
				}
				case 3:
					if (array3 != null)
					{
						Array.Copy(array3, array2, array2.Length);
					}
					break;
				}
				flag = false;
				num5 = -1;
				num6 = 0;
				num4 = 10;
				if (list.Count < 4096)
				{
					continue;
				}
				break;
			}
			default:
				continue;
			case 59:
				break;
			}
			break;
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private static Texture2D MakeFrameTex(Color32[] canvas, int sw, int sh, int maxDim)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(1f, (float)maxDim / (float)Mathf.Max(sw, sh));
		int num2 = Mathf.Max(1, Mathf.RoundToInt((float)sw * num));
		int num3 = Mathf.Max(1, Mathf.RoundToInt((float)sh * num));
		Texture2D val = new Texture2D(num2, num3, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
		if (num2 == sw && num3 == sh)
		{
			val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(canvas));
		}
		else
		{
			Color32[] array = new Color32[num2 * num3];
			for (int i = 0; i < num3; i++)
			{
				int num4 = Mathf.Min(sh - 1, (int)((float)i / num));
				for (int j = 0; j < num2; j++)
				{
					int num5 = Mathf.Min(sw - 1, (int)((float)j / num));
					array[i * num2 + j] = canvas[num4 * sw + num5];
				}
			}
			val.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
		}
		val.Apply(false, true);
		return val;
	}

	private static Color32[] ReadTable(byte[] d, ref int p, int n)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Color32[] array = new Color32[n];
		for (int i = 0; i < n; i++)
		{
			array[i] = new Color32(d[p], d[p + 1], d[p + 2], byte.MaxValue);
			p += 3;
		}
		return array;
	}

	private static int SkipSubBlocks(byte[] d, int p)
	{
		while (p < d.Length)
		{
			int num = d[p++];
			if (num == 0)
			{
				break;
			}
			p += num;
		}
		return p;
	}

	private static byte[] ReadSubBlocks(byte[] d, ref int p)
	{
		List<byte> list = new List<byte>();
		while (p < d.Length)
		{
			int num = d[p++];
			if (num == 0)
			{
				break;
			}
			for (int i = 0; i < num; i++)
			{
				if (p >= d.Length)
				{
					break;
				}
				list.Add(d[p++]);
			}
		}
		return list.ToArray();
	}

	private static int[] InterlaceRows(int h)
	{
		int[] array = new int[h];
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			int num2 = i switch
			{
				2 => 2, 
				1 => 4, 
				0 => 0, 
				_ => 1, 
			};
			int num3 = i switch
			{
				2 => 4, 
				1 => 8, 
				0 => 8, 
				_ => 2, 
			};
			for (int j = num2; j < h; j += num3)
			{
				array[num++] = j;
			}
		}
		return array;
	}

	private static byte[] LzwDecode(byte[] data, int minCode, int pixelCount)
	{
		if (data == null || data.Length == 0)
		{
			return null;
		}
		int num = 1 << minCode;
		int num2 = num + 1;
		int num3 = minCode + 1;
		int num4 = num2 + 1;
		int num5 = (1 << num3) - 1;
		int[] array = new int[4096];
		int[] array2 = new int[4096];
		byte[] array3 = new byte[4096];
		for (int i = 0; i < num; i++)
		{
			array[i] = -1;
			array2[i] = i;
		}
		byte[] array4 = new byte[pixelCount];
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = -1;
		int num12 = 0;
		while (num6 < pixelCount)
		{
			if (num9 < num3)
			{
				if (num10 >= data.Length)
				{
					break;
				}
				num8 |= data[num10++] << num9;
				num9 += 8;
				continue;
			}
			int num13 = num8 & num5;
			num8 >>= num3;
			num9 -= num3;
			if (num13 == num)
			{
				num3 = minCode + 1;
				num5 = (1 << num3) - 1;
				num4 = num2 + 1;
				num11 = -1;
				continue;
			}
			if (num13 == num2)
			{
				break;
			}
			if (num11 == -1)
			{
				array4[num6++] = (byte)array2[num13];
				num11 = num13;
				num12 = num13;
				continue;
			}
			int num14 = num13;
			if (num13 >= num4)
			{
				array3[num7++] = (byte)num12;
				num13 = num11;
			}
			while (num13 >= num)
			{
				array3[num7++] = (byte)array2[num13];
				num13 = array[num13];
			}
			num12 = array2[num13];
			array3[num7++] = (byte)num12;
			while (num7 > 0 && num6 < pixelCount)
			{
				array4[num6++] = array3[--num7];
			}
			if (num4 < 4096)
			{
				array[num4] = num11;
				array2[num4] = num12;
				num4++;
				if ((num4 & num5) == 0 && num4 < 4096)
				{
					num3++;
					num5 = (1 << num3) - 1;
				}
			}
			num11 = num14;
		}
		return array4;
	}
}
