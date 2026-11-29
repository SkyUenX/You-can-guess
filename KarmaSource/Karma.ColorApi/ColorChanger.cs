using System.Collections;
using Karma.Console;
using UnityEngine;

namespace Karma.ColorApi;

public class ColorChanger
{
	public static ColorChanger Instance;

	private static StyleEngineWrapper myStyleEngine;

	public static Loader Loader;

	public static void Initialize()
	{
		QmTheme.Enabled = true;
	}

	private static IEnumerator WaitForStyleInit()
	{
		while ((Object)(object)GameObject.Find("UserInterface/Canvas_QuickMenu(Clone)") == (Object)null)
		{
			yield return null;
		}
		VRConsole.Log("Changing colors...", VRConsole.Type.Debug);
		myStyleEngine = new StyleEngineWrapper(null);
		myStyleEngine.BackupDefaultStyle();
		Loader = new Loader(myStyleEngine);
	}
}
