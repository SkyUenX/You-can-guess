using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Karma.Modules;

internal static class MfFrames
{
	public sealed class Result
	{
		public int Width;

		public int Height;

		public int Fps;

		public int Count;

		public List<byte[]> Frames = new List<byte[]>();

		public double Seconds;
	}

	[ComImport]
	[Guid("2cd2d921-c447-44a7-a13c-4adabfc247e3")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMFAttributes
	{
		void GetItem();

		void GetItemType();

		void CompareItem();

		void Compare();

		[PreserveSig]
		int GetUINT32(in Guid key, out uint value);

		[PreserveSig]
		int GetUINT64(in Guid key, out ulong value);

		void GetDouble();

		void GetGUID();

		void GetStringLength();

		void GetString();

		void GetAllocatedString();

		void GetBlobSize();

		void GetBlob();

		void GetAllocatedBlob();

		void GetUnknown();

		void SetItem();

		void DeleteItem();

		void DeleteAllItems();

		[PreserveSig]
		int SetUINT32(in Guid key, uint value);

		void SetUINT64();

		void SetDouble();

		[PreserveSig]
		int SetGUID(in Guid key, in Guid value);

		void SetString();

		void SetBlob();

		void SetUnknown();

		void LockStore();

		void UnlockStore();

		void GetCount();

		void GetItemByIndex();

		void CopyAllItems();
	}

	[ComImport]
	[Guid("c40a00f2-b93a-4d80-ae8c-5a1c634f58e4")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMFSample
	{
		void a0();

		void a1();

		void a2();

		void a3();

		void a4();

		void a5();

		void a6();

		void a7();

		void a8();

		void a9();

		void a10();

		void a11();

		void a12();

		void a13();

		void a14();

		void a15();

		void a16();

		void a17();

		void a18();

		void a19();

		void a20();

		void a21();

		void a22();

		void a23();

		void a24();

		void a25();

		void a26();

		void a27();

		void a28();

		void a29();

		void GetSampleFlags();

		void SetSampleFlags();

		void GetSampleTime();

		void SetSampleTime();

		void GetSampleDuration();

		void SetSampleDuration();

		void GetBufferCount();

		void GetBufferByIndex();

		[PreserveSig]
		int ConvertToContiguousBuffer(out IMFMediaBuffer buffer);
	}

	[ComImport]
	[Guid("045FA593-8799-42b8-BC8D-8968C6453507")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMFMediaBuffer
	{
		[PreserveSig]
		int Lock(out IntPtr buffer, out int maxLength, out int currentLength);

		[PreserveSig]
		int Unlock();
	}

	[ComImport]
	[Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMFSourceReader
	{
		void GetStreamSelection();

		[PreserveSig]
		int SetStreamSelection(uint stream, [MarshalAs(UnmanagedType.Bool)] bool selected);

		void GetNativeMediaType();

		[PreserveSig]
		int GetCurrentMediaType(uint stream, out IMFAttributes type);

		[PreserveSig]
		int SetCurrentMediaType(uint stream, IntPtr reserved, IMFAttributes type);

		void SetCurrentPosition();

		[PreserveSig]
		int ReadSample(uint stream, uint control, out uint actualStream, out uint flags, out long timestamp, out IMFSample sample);
	}

	private const uint FIRST_VIDEO_STREAM = 4294967292u;

	private const uint ALL_STREAMS = 4294967294u;

	private const uint ENDOFSTREAM = 2u;

	private static readonly Guid MF_SOURCE_READER_ENABLE_VIDEO_PROCESSING = new Guid("fb394f3d-ccf1-42ee-bbb3-f9b845d5681d");

	private static readonly Guid MF_MT_MAJOR_TYPE = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");

	private static readonly Guid MF_MT_SUBTYPE = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");

	private static readonly Guid MF_MT_FRAME_SIZE = new Guid("1652c33d-d6b2-4012-b834-72030849a37d");

	private static readonly Guid MF_MT_DEFAULT_STRIDE = new Guid("644b4e48-1e02-4516-b0eb-c01ca9d49ac6");

	private static readonly Guid MFMediaType_Video = new Guid("73646976-0000-0010-8000-00AA00389B71");

	private static readonly Guid MFVideoFormat_RGB32 = new Guid("00000016-0000-0010-8000-00AA00389B71");

	public static Result Decode(string path, int width, int height, int fps, double aspect = 0.0, Func<bool> cancelled = null, Action<double> progress = null)
	{
		Check(MFStartup(131184, 0), "MFStartup");
		IMFSourceReader reader = null;
		try
		{
			Check(MFCreateAttributes(out var attributes, 1), "MFCreateAttributes");
			Check(attributes.SetUINT32(in MF_SOURCE_READER_ENABLE_VIDEO_PROCESSING, 1u), "SetUINT32");
			Check(MFCreateSourceReaderFromURL(path, attributes, out reader), "MFCreateSourceReaderFromURL");
			Marshal.ReleaseComObject(attributes);
			reader.SetStreamSelection(4294967294u, selected: false);
			reader.SetStreamSelection(4294967292u, selected: true);
			Check(MFCreateMediaType(out var type), "MFCreateMediaType");
			type.SetGUID(in MF_MT_MAJOR_TYPE, in MFMediaType_Video);
			type.SetGUID(in MF_MT_SUBTYPE, in MFVideoFormat_RGB32);
			Check(reader.SetCurrentMediaType(4294967292u, IntPtr.Zero, type), "SetCurrentMediaType");
			Marshal.ReleaseComObject(type);
			Check(reader.GetCurrentMediaType(4294967292u, out var type2), "GetCurrentMediaType");
			Check(type2.GetUINT64(in MF_MT_FRAME_SIZE, out var value), "frame size");
			int num = (int)(value >> 32);
			int num2 = (int)(value & 0xFFFFFFFFu);
			int stride = num * 4;
			if (type2.GetUINT32(in MF_MT_DEFAULT_STRIDE, out var value2) == 0)
			{
				stride = (int)value2;
			}
			Marshal.ReleaseComObject(type2);
			double num3 = ((aspect > 0.0) ? aspect : ((double)width / (double)height));
			double num4 = (double)num / (double)num2;
			int num5 = num;
			int num6 = num2;
			if (num4 > num3)
			{
				num5 = (int)((double)num2 * num3);
			}
			else
			{
				num6 = (int)((double)num / num3);
			}
			int cx = (num - num5) / 2;
			int cy = (num2 - num6) / 2;
			Result result = new Result
			{
				Width = width,
				Height = height,
				Fps = fps
			};
			long num7 = 0L;
			while (cancelled == null || !cancelled())
			{
				Check(reader.ReadSample(4294967292u, 0u, out var _, out var flags, out var timestamp, out var sample), "ReadSample");
				if ((flags & 2) != 0)
				{
					if (sample != null)
					{
						Marshal.ReleaseComObject(sample);
					}
					break;
				}
				if (sample == null)
				{
					continue;
				}
				try
				{
					double num8 = (double)timestamp / 10000000.0;
					if (num8 * (double)fps + 1E-06 < (double)num7)
					{
						continue;
					}
					Check(sample.ConvertToContiguousBuffer(out var buffer), "ConvertToContiguousBuffer");
					try
					{
						Check(buffer.Lock(out var buffer2, out var _, out var currentLength), "Lock");
						try
						{
							byte[] item = Shrink(buffer2, currentLength, num, num2, stride, cx, cy, num5, num6, width, height);
							for (; num7 <= (long)(num8 * (double)fps + 1E-06); num7++)
							{
								result.Frames.Add(item);
							}
						}
						finally
						{
							buffer.Unlock();
						}
					}
					finally
					{
						Marshal.ReleaseComObject(buffer);
					}
					result.Seconds = num8;
					progress?.Invoke(num8);
				}
				finally
				{
					Marshal.ReleaseComObject(sample);
				}
			}
			result.Count = result.Frames.Count;
			return result;
		}
		finally
		{
			if (reader != null)
			{
				Marshal.ReleaseComObject(reader);
			}
			MFShutdown();
		}
	}

	private unsafe static byte[] Shrink(IntPtr data, int length, int srcW, int srcH, int stride, int cx, int cy, int cw, int ch, int w, int h)
	{
		byte[] array = new byte[w * h];
		byte* ptr = (byte*)(void*)data;
		int num = Math.Abs(stride);
		for (int i = 0; i < h; i++)
		{
			int num2 = cy + i * ch / h;
			int num3 = cy + (i + 1) * ch / h;
			for (int j = 0; j < w; j++)
			{
				int num4 = cx + j * cw / w;
				int num5 = cx + (j + 1) * cw / w;
				long num6 = 0L;
				int num7 = 0;
				for (int k = num2; k < num3; k += 2)
				{
					long num8 = (long)((stride >= 0) ? k : (srcH - 1 - k)) * (long)num;
					for (int l = num4; l < num5; l += 2)
					{
						long num9 = num8 + l * 4;
						if (num9 + 2 < length)
						{
							int num10 = ptr[num9];
							int num11 = ptr[num9 + 1];
							int num12 = ptr[num9 + 2];
							num6 += (num12 * 299 + num11 * 587 + num10 * 114) / 1000;
							num7++;
						}
					}
				}
				array[i * w + j] = (byte)((num7 > 0) ? (num6 / num7) : 0);
			}
		}
		return array;
	}

	private static void Check(int hr, string what)
	{
		if (hr < 0)
		{
			throw new COMException("Media Foundation " + what + " failed", hr);
		}
	}

	[DllImport("mfplat.dll")]
	private static extern int MFStartup(int version, int flags);

	[DllImport("mfplat.dll")]
	private static extern int MFShutdown();

	[DllImport("mfplat.dll")]
	private static extern int MFCreateAttributes(out IMFAttributes attributes, int size);

	[DllImport("mfplat.dll")]
	private static extern int MFCreateMediaType(out IMFAttributes type);

	[DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)]
	private static extern int MFCreateSourceReaderFromURL(string url, IMFAttributes attributes, out IMFSourceReader reader);
}
