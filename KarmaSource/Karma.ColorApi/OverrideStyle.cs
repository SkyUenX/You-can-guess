using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Karma.Extensions;
using UnityEngine;

namespace Karma.ColorApi;

public class OverrideStyle
{
	private readonly StyleSheet myStyleSheet;

	private readonly StyleEngineWrapper myStyleEngineWrapper;

	private readonly Dictionary<string, Sprite> myOverrideSprites = new Dictionary<string, Sprite>();

	private readonly List<Object> myObjectsToDelete = new List<Object>();

	public readonly StyleMetadata Metadata;

	internal OverrideStyle(StyleEngineWrapper styleEngineWrapper, StyleSheet styleSheet, StyleMetadata metadata)
	{
		myStyleSheet = styleSheet;
		Metadata = metadata;
		myStyleEngineWrapper = styleEngineWrapper;
	}

	internal IEnumerator WarmUpGrayscaleImages()
	{
		foreach (string item in Metadata.SpritesToGrayscale)
		{
			Sprite val = myStyleEngineWrapper.TryFindOriginalSprite(item);
			if (!((Object)(object)val == (Object)null))
			{
				SpriteUtils.GetGrayscaledSprite(val, normalizeWhite: true);
				yield return null;
			}
		}
	}

	public void ApplyOverrides(ColorScheme colorizer)
	{
		foreach (string item in Metadata.SpritesToGrayscale)
		{
			Sprite val = myStyleEngineWrapper.TryFindOriginalSprite(item);
			if (!((Object)(object)val == (Object)null))
			{
				Sprite grayscaledSprite = SpriteUtils.GetGrayscaledSprite(val, normalizeWhite: true);
				myStyleEngineWrapper.OverrideSprite(item, grayscaledSprite);
			}
		}
		foreach (KeyValuePair<string, Sprite> myOverrideSprite in myOverrideSprites)
		{
			myStyleEngineWrapper.OverrideSprite(myOverrideSprite.Key, myOverrideSprite.Value);
		}
		myStyleSheet.ApplyOverrides(colorizer);
	}

	public static OverrideStyle LoadFromStreams(StyleEngineWrapper styleEngine)
	{
		StyleMetadata styleMetadata = new StyleMetadata();
		StyleSheet styleSheet = StyleSheet.ParseFrom(styleEngine, styleMetadata.Name, Assembly.GetExecutingAssembly().GetManifestResourceStream(Global.GetResourcePath("overrides.karma")).ReadAllLines());
		return new OverrideStyle(styleEngine, styleSheet, styleMetadata);
	}

	public static OverrideStyle LoadFromZip(StyleEngineWrapper styleEngine)
	{
		return LoadFromZip(styleEngine, closeStream: true);
	}

	public static OverrideStyle LoadFromZip(StyleEngineWrapper styleEngine, bool closeStream = false)
	{
		return LoadFromStreams(styleEngine);
	}
}
