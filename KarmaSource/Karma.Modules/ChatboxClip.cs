namespace Karma.Modules;

internal sealed class ChatboxClip
{
	public string Name;

	public int Width;

	public int Height;

	public int Fps;

	public int Count;

	public byte[] Bits;

	public bool DotsOnDark;

	public const double DisplayAspect = 1.3812154696132597;

	public int FrameBytes => (Width * Height + 7) / 8;

	public float Length => (float)Count / (float)Fps;
}
