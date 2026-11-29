using System.Collections.Generic;
using System.IO;
using System.Linq;
using Karma.Api;
using Karma.Core;
using Karma.Modules;
using Karma.Patches;

namespace Karma.Menus;

internal class PhotonMediaPlayer
{
	public static MenuPage Page;

	public static bool RecordMyself = false;

	public static bool RecordTarget = false;

	private static List<string> Songs = new List<string>();

	private static MenuLabel CurrentSong;

	public static int Index = 0;

	public static void Initialize()
	{
		foreach (FileInfo item in (from File in new DirectoryInfo(Directories.KarmaPath + "\\Bots\\Sounds").GetFiles()
			orderby File.LastAccessTime descending
			select File).ToList())
		{
			if (!Songs.Contains(item.Name))
			{
				Songs.Add(item.Name);
			}
		}
		Page = new MenuPage("Photon Media Player");
		ButtonCategory buttonCategory = Page.AddCategory("Controls");
		buttonCategory.AddSingleButton("Previous", () =>
		{
			Index--;
			if (Index < 0)
			{
				Index = Songs.Count - 1;
			}
			PhotonBots.Send("SetSong>" + Songs[Index]);
			CurrentSong.SetText($"[{Index + 1}/{Songs.Count}] " + Songs[Index].Split('.')[0]);
		}, "");
		buttonCategory.AddSingleButton("Play/Pause", () =>
		{
			PhotonBots.Send("ToggleMusic>");
		}, "");
		buttonCategory.AddSingleButton("Next", () =>
		{
			Index++;
			if (Index > Songs.Count - 1)
			{
				Index = 0;
			}
			PhotonBots.Send("SetSong>" + Songs[Index]);
			CurrentSong.SetText($"[{Index + 1}/{Songs.Count}] " + Songs[Index].Split('.')[0]);
		}, "");
		CurrentSong = new MenuLabel(Page, $"[{Index + 1}/{Songs.Count}] " + Songs[0].Split('.')[0]);
		ButtonCategory buttonCategory2 = Page.AddCategory("Recorder");
		buttonCategory2.AddToggleButton("Record\nMyself", () =>
		{
			RecordMyself = true;
			OpRaiseEventPatch.SerilizedUSpeaks.Clear();
		}, () =>
		{
			RecordMyself = false;
		}, "Record myself");
		buttonCategory2.AddToggleButton("Record\nTarget", () =>
		{
			RecordTarget = true;
			OnEventPatch.SerilizedUSpeaks.Clear();
		}, () =>
		{
			RecordTarget = false;
		}, "Record target");
		buttonCategory2.AddSingleButton("Save\nMy Bytes", () =>
		{
			QuickMenuExtensions.InputText("Enter Name", "Save", (string Name) =>
			{
				File.WriteAllLines(Directories.KarmaPath + "\\Bots\\Sounds\\" + Name + ".txt", OpRaiseEventPatch.SerilizedUSpeaks);
				foreach (FileInfo item2 in (from File in new DirectoryInfo(Directories.KarmaPath + "\\Bots\\Sounds").GetFiles()
					orderby File.LastAccessTime descending
					select File).ToList())
				{
					if (!Songs.Contains(item2.Name))
					{
						Songs.Add(item2.Name);
					}
				}
				Songs.Clear();
				Index--;
				CurrentSong.SetText($"[{Index + 1}/{Songs.Count}] " + Songs[Index].Split('.')[0]);
			});
		}, "");
		buttonCategory2.AddSingleButton("Save\nTarget's Bytes", () =>
		{
			QuickMenuExtensions.InputText("Enter Name", "Save", (string Name) =>
			{
				File.WriteAllLines(Directories.KarmaPath + "\\Bots\\Sounds\\" + Name + ".txt", OnEventPatch.SerilizedUSpeaks);
			});
		}, "");
	}
}
