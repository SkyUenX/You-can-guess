using System;
using System.IO;
using System.Linq;
using Karma.Api;
using Karma.Core;
using Karma.Modules;
using Karma.Patches;
using UnityEngine;

namespace Karma.Menus;

internal class PhotonAnimations
{
	public static MenuPage Page;

	public static ButtonCategory Cuddles;

	public static ButtonCategory Erp;

	public static ButtonCategory Dances;

	public static bool RecordMyself;

	public static bool RecordTarget;

	public static void Initialize()
	{
		Page = new MenuPage("Photon Animations");
		ButtonCategory buttonCategory = Page.AddCategory("Controls");
		buttonCategory.AddToggleButton("Record\nMyself", () =>
		{
			RecordMyself = true;
			OpRaiseEventPatch.SerilizedFlatBuffer.Clear();
		}, () =>
		{
			RecordMyself = false;
		}, "Record myself");
		buttonCategory.AddToggleButton("Record\nTarget", () =>
		{
			RecordTarget = true;
			OnEventPatch.SerilizedFlatBuffer.Clear();
		}, () =>
		{
			RecordTarget = false;
		}, "Record target");
		buttonCategory.AddSingleButton("Save\nMy Bytes", () =>
		{
			QuickMenuExtensions.InputText("Enter Name", "Save", (string Name) =>
			{
				File.WriteAllLines(Directories.KarmaPath + $"\\Bots\\Animations\\{Name}-{new Random().Next(100000, 999999)}.txt", OpRaiseEventPatch.SerilizedFlatBuffer);
				Refresh();
			});
		}, "");
		buttonCategory.AddSingleButton("Save\nTarget's Bytes", () =>
		{
			QuickMenuExtensions.InputText("Enter Name", "Save", (string Name) =>
			{
				File.WriteAllLines(Directories.KarmaPath + $"\\Bots\\Animations\\{Name}-{new Random().Next(100000, 999999)}.txt", OnEventPatch.SerilizedFlatBuffer);
				Refresh();
			});
		}, "");
		buttonCategory.AddSingleButton("Stop", () =>
		{
			PhotonBots.Send("StopAnimation>");
		}, "");
		buttonCategory.AddSingleButton("Random\nDances", () =>
		{
			PhotonBots.Send("PlayAnimation>RandomDances");
		}, "");
		buttonCategory.AddSingleButton("Random\nCuddles", () =>
		{
			PhotonBots.Send("PlayAnimation>RandomCuddles");
		}, "");
		buttonCategory.AddSingleButton("Random\nErp", () =>
		{
			PhotonBots.Send("PlayAnimation>RandomErp");
		}, "");
		Page.AddSlider("Speed", "Set the animation speed", (float Value) =>
		{
			PhotonBots.Send($"SetAnimationSpeed>{(int)Value}");
		}, 10f, 300f, 150f, floor: false, percent: false);
		MenuPage CuddlesPage = new MenuPage("Cuddle animations");
		Cuddles = CuddlesPage.AddCategory("Cuddles");
		MenuPage DancesPage = new MenuPage("Dance animations");
		Dances = DancesPage.AddCategory("Dances");
		MenuPage ErpPage = new MenuPage("Erp animations");
		Erp = ErpPage.AddCategory("Erp");
		ButtonCategory buttonCategory2 = Page.AddCategory("Categories");
		buttonCategory2.AddSingleButton("Dances", () =>
		{
			DancesPage.Open();
		}, "", showJumpBadge: true);
		buttonCategory2.AddSingleButton("Cuddles", () =>
		{
			CuddlesPage.Open();
		}, "", showJumpBadge: true);
		buttonCategory2.AddSingleButton("Erp", () =>
		{
			ErpPage.Open();
		}, "", showJumpBadge: true);
		Refresh();
	}

	public static void Refresh()
	{
		foreach (SingleButton single in Cuddles.Singles)
		{
			Object.Destroy((Object)(object)single.GameObject);
		}
		foreach (SingleButton single2 in Erp.Singles)
		{
			Object.Destroy((Object)(object)single2.GameObject);
		}
		foreach (SingleButton single3 in Dances.Singles)
		{
			Object.Destroy((Object)(object)single3.GameObject);
		}
		Cuddles.Singles.Clear();
		Erp.Singles.Clear();
		Dances.Singles.Clear();
		if (!Directory.Exists(Directories.KarmaPath + "\\Bots\\Animations"))
		{
			return;
		}
		FileInfo[] array = (from f in new DirectoryInfo(Directories.KarmaPath + "\\Bots\\Animations").GetFiles()
			orderby f.LastWriteTime descending
			select f).ToArray();
		foreach (FileInfo File in array)
		{
			if (File.Name.ToLower().Contains("cuddle"))
			{
				Cuddles.AddSingleButton(File.Name.Split('.')[0], () =>
				{
					PhotonBots.Send("PlayAnimation>" + File.Name);
				}, "Will play " + File.Name.Replace(".txt", "") + " on all connected bots");
			}
			else if (File.Name.ToLower().Contains("erp"))
			{
				Erp.AddSingleButton(File.Name.Split('.')[0], () =>
				{
					PhotonBots.Send("PlayAnimation>" + File.Name);
				}, "Will play " + File.Name.Replace(".txt", "") + " on all connected bots");
			}
			else if (File.Name.ToLower().Contains("dance"))
			{
				Dances.AddSingleButton(File.Name.Split('.')[0], () =>
				{
					PhotonBots.Send("PlayAnimation>" + File.Name);
				}, "Will play " + File.Name.Replace(".txt", "") + " on all connected bots");
			}
		}
	}
}
