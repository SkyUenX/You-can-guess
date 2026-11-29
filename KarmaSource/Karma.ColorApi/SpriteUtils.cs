using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Karma.Extensions;
using UnityEngine;

namespace Karma.ColorApi;

public class SpriteUtils
{
	public static readonly Dictionary<Texture2D, Texture2D> ourTextureToReadableMap = new Dictionary<Texture2D, Texture2D>();

	public static readonly Dictionary<Sprite, Sprite> ourGrayscaledSpritesMap = new Dictionary<Sprite, Sprite>();

	public static Sprite GetGrayscaledSprite(Sprite original, bool normalizeWhite)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!ourGrayscaledSpritesMap.ContainsKey(original))
		{
			Texture2D val = Copy(EnsureReadable(original.texture), original.textureRect, (Il2CppStructArray<Color> pixels) =>
			{
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				float num = 1f;
				if (normalizeWhite)
				{
					num = 0f;
					for (int i = 0; i < ((Il2CppArrayBase<Color>)(object)pixels).Count; i++)
					{
						Color val6 = ((Il2CppArrayBase<Color>)(object)pixels)[i];
						if (val6.a != 0f)
						{
							float luminance = val6.GetLuminance();
							if (!(luminance <= num))
							{
								num = luminance;
							}
						}
					}
				}
				for (int j = 0; j < ((Il2CppArrayBase<Color>)(object)pixels).Count; j++)
				{
					Color val7 = ((Il2CppArrayBase<Color>)(object)pixels)[j];
					float num2 = val7.GetLuminance() / num;
					((Il2CppArrayBase<Color>)(object)pixels)[j] = new Color
					{
						r = num2,
						g = num2,
						b = num2,
						a = val7.a
					};
				}
			});
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			Rect val2 = new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height);
			Vector2 pivot = original.pivot;
			Rect rect = original.rect;
			Vector2 val3 = pivot / rect.size;
			Vector4 border = original.border;
			Sprite val4 = Sprite.Create(val, val2, val3, original.pixelsPerUnit, 0u, (SpriteMeshType)0, border);
			((Object)val4).hideFlags = (HideFlags)(((Object)val4).hideFlags | 0x20);
			return ourGrayscaledSpritesMap[original] = val4;
		}
		return ourGrayscaledSpritesMap[original];
	}

	private static Texture2D EnsureReadable(Texture2D source)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!((Texture)source).isReadable)
		{
			if (!ourTextureToReadableMap.ContainsKey(source))
			{
				Texture2D val = (ourTextureToReadableMap[source] = ForceReadTexture(source));
				((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
				return val;
			}
			return ourTextureToReadableMap[source];
		}
		return source;
	}

	public static Texture2D Copy(Texture2D orig, Rect rect, Action<Il2CppStructArray<Color>> processPixels = null)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		if (!((Texture)orig).isReadable)
		{
			orig = ForceReadTexture(orig);
		}
		Il2CppStructArray<Color> pixels = orig.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
		Texture2D val = new Texture2D((int)rect.width, (int)rect.height);
		processPixels?.Invoke(pixels);
		val.SetPixels(pixels);
		val.Apply();
		return val;
	}

	public static Texture2D ForceReadTexture(Texture2D Texture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		FilterMode filterMode = ((Texture)Texture).filterMode;
		((Texture)Texture).filterMode = (FilterMode)0;
		RenderTexture temporary = RenderTexture.GetTemporary(((Texture)Texture).width, ((Texture)Texture).height, 0, (RenderTextureFormat)0);
		((Texture)temporary).filterMode = (FilterMode)0;
		RenderTexture.active = temporary;
		Graphics.Blit2((Texture)(object)Texture, temporary);
		Texture2D val = new Texture2D(((Texture)Texture).width, ((Texture)Texture).height, (TextureFormat)5, false);
		val.ReadPixels(new Rect(0f, 0f, (float)((Texture)Texture).width, (float)((Texture)Texture).height), 0, 0);
		val.Apply(false, false);
		RenderTexture.active = null;
		((Texture)Texture).filterMode = filterMode;
		RenderTexture.ReleaseTemporary(temporary);
		return val;
	}
}
