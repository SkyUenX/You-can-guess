using System;
using System.IO;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace Karma.Extensions;

public static class ImageConversion
{
	private delegate byte LoadTextureDelegate(IntPtr texturePtr, IntPtr arrayPtr, byte makeNonReadable);

	private delegate IntPtr EncodeAsPngDelegate(IntPtr texturePtr);

	private static readonly LoadTextureDelegate ourLoadTextureDelegate = IL2CPP.ResolveICall<LoadTextureDelegate>("UnityEngine.ImageConversion::LoadImage");

	private static readonly EncodeAsPngDelegate ourEncodeAsPng = IL2CPP.ResolveICall<EncodeAsPngDelegate>("UnityEngine.ImageConversion::EncodeToPNG");

	public static Il2CppStructArray<byte> EncodeAsPng(this Texture2D texture)
	{
		IntPtr intPtr = ourEncodeAsPng(((Il2CppObjectBase)texture).Pointer);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		return new Il2CppStructArray<byte>(intPtr);
	}

	public static Texture2D LoadTexture(string filePath)
	{
		return LoadTexture(Il2CppStructArray<byte>.op_Implicit(File.ReadAllBytes(filePath)));
	}

	public static Texture2D LoadTexture(Stream stream)
	{
		return LoadTexture(Il2CppStructArray<byte>.op_Implicit(stream.ReadAllBytes()));
	}

	public static Texture2D LoadTexture(Il2CppStructArray<byte> bytes)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		Texture2D val = new Texture2D(2, 2, (TextureFormat)5, true);
		if (ourLoadTextureDelegate(((Il2CppObjectBase)val).Pointer, ((Il2CppObjectBase)bytes).Pointer, 1) == 0)
		{
			Object.Destroy((Object)(object)val);
			return null;
		}
		return val;
	}
}
