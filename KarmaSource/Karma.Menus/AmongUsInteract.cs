using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Udon;
using Karma.Api;
using Karma.Exploits;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Menus;

internal class AmongUsInteract
{
	public static MenuPage Page;

	public static MenuPage VoteSelectedPage;

	public static MenuPage TaskSelectedPage;

	public static void Initialize()
	{
		Page = new MenuPage("Among Us Target");
		ButtonCategory buttonCategory = Page.AddCategory("Roles");
		buttonCategory.AddSingleButton("Set\nImpostor", () =>
		{
			AmongUsGame.SetImpostor(QuickMenuUtils.GetSelectedPlayer());
		}, "Make the selected player impostor.");
		buttonCategory.AddSingleButton("Set\nCrewmate", () =>
		{
			AmongUsGame.SetCrewmate(QuickMenuUtils.GetSelectedPlayer());
		}, "Make the selected player crewmate.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Actions");
		buttonCategory2.AddSingleButton("Kill\nSelected", () =>
		{
			AmongUsGame.KillSelected(QuickMenuUtils.GetSelectedPlayer());
		}, "Kill the selected player.");
		buttonCategory2.AddSingleButton("Vote Out\nSelected", () =>
		{
			AmongUsGame.VoteOutSelected(QuickMenuUtils.GetSelectedPlayer());
		}, "Vote out the selected player.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Voting");
		buttonCategory3.AddSingleButton("Skip Their\nVote", () =>
		{
			AmongUsGame.SkipVoteSelected(QuickMenuUtils.GetSelectedPlayer());
		}, "The selected player skips their vote.");
		buttonCategory3.AddSingleButton("Vote\n(Selected)", () =>
		{
			VoteSelectedPage?.Open();
		}, "Choose who the selected player votes for.");
		buttonCategory3.AddSingleButton("Vote All\nFor Them", () =>
		{
			AmongUsGame.VoteAllFor(QuickMenuUtils.GetSelectedPlayer());
		}, "Everyone votes for the selected player.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Tasks");
		buttonCategory4.AddSingleButton("Complete\nAll Tasks", () =>
		{
			AmongUsGame.CompleteAllTasksFor(QuickMenuUtils.GetSelectedPlayer());
		}, "Complete all tasks for the selected player.");
		buttonCategory4.AddSingleButton("Task\nMenu", () =>
		{
			TaskSelectedPage?.Open();
		}, "Pick individual tasks for the selected player.");
		ButtonCategory buttonCategory5 = Page.AddCategory("Patreon");
		buttonCategory5.AddToggleButton("Node Spam\nSelected", () =>
		{
			QuickMenuUtils.CaptureSelected();
			PatreonExploit.SpamSelectedEnabled = true;
		}, () =>
		{
			PatreonExploit.SpamSelectedEnabled = false;
		}, "Spam all events on the selected player's node every 0.08s.");
		buttonCategory5.AddToggleButton("Crash\nSelected", () =>
		{
			QuickMenuUtils.CaptureSelected();
			PatreonExploit.CrashSelectedEnabled = true;
		}, () =>
		{
			PatreonExploit.CrashSelectedEnabled = false;
		}, "Set ownership of Patreon boards to target, send ListPatrons as Owner every 0.12s.");
		BuildVoteSelectedPage();
		BuildTaskSelectedPage();
	}

	private static void BuildVoteSelectedPage()
	{
		VoteSelectedPage = new MenuPage("Vote (Selected)");
		ButtonCategory buttonCategory = VoteSelectedPage.AddCategory("Actions");
		buttonCategory.AddSingleButton("Skip Their\nVote", () =>
		{
			AmongUsGame.SkipVoteSelected(QuickMenuUtils.GetSelectedPlayer());
		}, "The selected player skips their vote.");
		buttonCategory.AddSingleButton("Refresh\nPlayers", () =>
		{
			RebuildVotePlayers();
		}, "Refresh the player list.");
		RebuildVotePlayers();
	}

	private static void RebuildVotePlayers()
	{
		try
		{
			List<Player> field_Private_List_1_Player_ = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0;
			Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
			ButtonCategory buttonCategory = VoteSelectedPage.AddCategory("Players");
			for (int i = 0; i < field_Private_List_1_Player_.Count; i++)
			{
				Player val = field_Private_List_1_Player_[i];
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				try
				{
					if ((Object)(object)selectedPlayer != (Object)null && ((Object)val).GetInstanceID() == ((Object)selectedPlayer).GetInstanceID())
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				string displayName = val.GetDisplayName();
				Player captured = val;
				buttonCategory.AddSingleButton(displayName, () =>
				{
					AmongUsGame.VoteSelectedFor(QuickMenuUtils.GetSelectedPlayer(), captured);
				}, "The selected player votes for " + displayName + ".");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AmongUsInteract] Vote list build failed: " + ex.Message);
		}
	}

	private static void BuildTaskSelectedPage()
	{
		TaskSelectedPage = new MenuPage("Tasks (Selected)");
		ButtonCategory buttonCategory = TaskSelectedPage.AddCategory("Actions");
		buttonCategory.AddSingleButton("Complete\nAll", () =>
		{
			AmongUsGame.CompleteAllTasksFor(QuickMenuUtils.GetSelectedPlayer());
		}, "Complete every task for the selected player.");
		buttonCategory.AddSingleButton("Refresh\nTasks", () =>
		{
			RebuildTaskButtons();
		}, "Refresh the task list.");
		RebuildTaskButtons();
	}

	private static void RebuildTaskButtons()
	{
		try
		{
			List<UdonBehaviour> taskList = AmongUsGame.GetTaskList();
			ButtonCategory buttonCategory = TaskSelectedPage.AddCategory("Tasks");
			foreach (UdonBehaviour item in taskList)
			{
				if (!((Object)(object)item == (Object)null))
				{
					string text = (((Object)(object)((Component)item).gameObject != (Object)null) ? ((Object)((Component)item).gameObject).name : "Task");
					UdonBehaviour captured = item;
					buttonCategory.AddSingleButton(text, () =>
					{
						Player selectedPlayer = QuickMenuUtils.GetSelectedPlayer();
						AmongUsGame.CompleteTaskFor(captured, selectedPlayer);
					}, "Selected player completes: " + text);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AmongUsInteract] Task list build failed: " + ex.Message);
		}
	}
}
