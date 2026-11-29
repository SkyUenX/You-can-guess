using Karma.Api;
using Karma.Modules;

namespace Karma.Menus;

internal class Lewd
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Lewd");
		ButtonCategory buttonCategory = Page.AddCategory("Lovense");
		buttonCategory.AddSingleButton("Connect\n(Copied Link)", Lovense.ConnectFromClipboard, "Copy the toy owner's Lovense control link (https://c.lovense.com/c/...) or its code, then press this.");
		buttonCategory.AddToggleButton("Enabled", () =>
		{
			Lovense.Enabled = true;
		}, () =>
		{
			Lovense.Enabled = false;
			Lovense.Stop();
		}, "Sends the levels below to the connected toy.");
		buttonCategory.AddToggleButton("Randomizer", () =>
		{
			Lovense.Random = true;
		}, () =>
		{
			Lovense.Random = false;
		}, "Random strength every tenth of a second.");
		buttonCategory.AddToggleButton("Voice\nControl", () =>
		{
			Lovense.Voice = true;
		}, () =>
		{
			Lovense.Voice = false;
		}, "Only runs while the voice controller talks (you, unless you give it to a player from their Lewd page).");
		buttonCategory.AddSingleButton("Voice: Me", () =>
		{
			Lovense.VoiceTarget = null;
		}, "Your own voice drives the toy.");
		buttonCategory.AddSingleButton("Stop", Lovense.Stop, "Sets everything to 0.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Levels");
		buttonCategory2.AddSlider("Vibration", "Vibration level (0-20 on Lush / Hush / XMachine, else 0-10).", (float v) =>
		{
			Lovense.Vibration = (int)v;
		}, 0f, 20f, 0f, floor: true, percent: false);
		buttonCategory2.AddSlider("Rotation", "Rotation level (Nora).", (float v) =>
		{
			Lovense.Rotation = (int)v;
		}, 0f, 10f, 0f, floor: true, percent: false);
		buttonCategory2.AddSlider("Contraction", "Contraction level (Max).", (float v) =>
		{
			Lovense.Contraction = (int)v;
		}, 0f, 10f, 0f, floor: true, percent: false);
	}
}
