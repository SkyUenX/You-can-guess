using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Karma.Console;
using Karma.Core;
using MelonLoader;
using MelonLoader.Utils;

namespace Karma.ColorApi;

public class Loader
{
	public const string StylesSubDir = "StyletorStyles";

	private readonly Dictionary<string, OverrideStyle> myStyles = new Dictionary<string, OverrideStyle>();

	private readonly Dictionary<string, OverrideStyle> myMixins = new Dictionary<string, OverrideStyle>();

	private readonly StyleEngineWrapper myStyleEngineWrapper;

	public readonly ColorScheme Colorizer;

	public Loader(StyleEngineWrapper styleEngineWrapper)
	{
		myStyleEngineWrapper = styleEngineWrapper;
		Colorizer = new ColorScheme();
		ReloadStyles();
		MelonCoroutines.Start(WarmUpGrayImages());
	}

	internal IEnumerator WarmUpGrayImages()
	{
		yield return null;
		try
		{
			foreach (OverrideStyle value in myStyles.Values)
			{
				IEnumerator it = value.WarmUpGrayscaleImages();
				while (it.MoveNext())
				{
					yield return it.Current;
				}
			}
		}
		finally
		{
			FinishInitialization();
		}
	}

	internal void FinishInitialization()
	{
		ApplyStyle();
	}

	private void DoLoadStyle(Func<OverrideStyle> loadDelegate)
	{
		try
		{
			OverrideStyle overrideStyle = loadDelegate();
			(overrideStyle.Metadata.IsMixin ? myMixins : myStyles)["KarmaColors"] = overrideStyle;
		}
		catch
		{
		}
	}

	internal void ReloadStyles()
	{
		string path = Path.Combine(MelonEnvironment.UserDataDirectory, "StyletorStyles");
		if (Directory.Exists(path))
		{
			path = Path.GetFullPath(path);
			DoLoadStyle(() => OverrideStyle.LoadFromZip(myStyleEngineWrapper));
		}
	}

	internal void ApplyStyle()
	{
		if (myStyles.TryGetValue("KarmaColors", out var value))
		{
			value.ApplyOverrides(Colorizer);
		}
		myStyleEngineWrapper.UpdateStylesForSpriteOverrides();
		VRConsole.Log("Applied colors.", VRConsole.Type.Debug);
		Logger.Log("Applied colors.", Logger.Type.Debug);
	}
}
