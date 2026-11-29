using System.Collections.Generic;

namespace Karma.ColorApi;

public class StyleMetadata
{
	public string Name = "<unnamed>";

	public string Description = "";

	public string Author = "";

	public string VrcBuildNumber;

	public bool IsMixin;

	public int MixinPriority = 1;

	public bool DisabledByDefault;

	public List<string> SpritesToGrayscale = new List<string>();

	public const string UnnamedName = "<unnamed>";
}
