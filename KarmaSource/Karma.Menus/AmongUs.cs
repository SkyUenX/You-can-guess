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

internal class AmongUs
{
	public static MenuPage Page;

	public static MenuPage VoteMePage;

	public static MenuPage VoteAllPage;

	public static MenuPage TaskMePage;

	public static MenuPage DoorsPage;

	public static void Initialize()
	{
		Page = new MenuPage("Among Us");
		ButtonCategory buttonCategory = Page.AddCategory("Game Control");
		buttonCategory.AddSingleButton("Start\nGame", () =>
		{
			AmongUsGame.SyncStart();
		}, "Force start the Among Us game.");
		buttonCategory.AddSingleButton("Abort\nGame", () =>
		{
			AmongUsGame.SyncAbort();
		}, "Force abort the Among Us game.");
		buttonCategory.AddSingleButton("Impostor\nWin", () =>
		{
			AmongUsGame.ImpostorWin();
		}, "Force impostor victory.");
		buttonCategory.AddSingleButton("Crewmate\nWin", () =>
		{
			AmongUsGame.CrewmateWin();
		}, "Force crewmate victory.");
		buttonCategory.AddSingleButton("Kill All", () =>
		{
			AmongUsGame.KillAll();
		}, "Kill local player (KillLocalPlayer event).");
		buttonCategory.AddSingleButton("Emergency", () =>
		{
			AmongUsGame.CallEmergency();
		}, "Call an emergency meeting.");
		ButtonCategory buttonCategory2 = Page.AddCategory("Sabotage");
		buttonCategory2.AddSingleButton("Sabotage\nLights", () =>
		{
			AmongUsGame.SabotageLights();
		}, "Sabotage the lights.");
		buttonCategory2.AddSingleButton("Sabotage\nReactor", () =>
		{
			AmongUsGame.SabotageReactor();
		}, "Sabotage the reactor.");
		buttonCategory2.AddSingleButton("Fix\nLights", () =>
		{
			AmongUsGame.FixLights();
		}, "Repair the lights.");
		buttonCategory2.AddSingleButton("Fix\nReactor", () =>
		{
			AmongUsGame.FixReactor();
		}, "Repair the reactor.");
		buttonCategory2.AddSingleButton("Close All\nDoors", () =>
		{
			AmongUsGame.CloseDoors();
		}, "Close all doors.");
		buttonCategory2.AddSingleButton("Open All\nDoors", () =>
		{
			AmongUsGame.OpenDoors();
		}, "Open all doors / cancel sabotages.");
		Page.AddCategory("Doors").AddSingleButton("Doors\nMenu", () =>
		{
			DoorsPage?.Open();
		}, "Open per-area door controls.");
		ButtonCategory buttonCategory3 = Page.AddCategory("Tasks");
		buttonCategory3.AddSingleButton("Complete\nAll Tasks", () =>
		{
			AmongUsGame.CompleteAllTasks();
		}, "Complete all tasks for yourself.");
		buttonCategory3.AddSingleButton("My Tasks\nMenu", () =>
		{
			TaskMePage?.Open();
		}, "Pick individual tasks to complete for you.");
		ButtonCategory buttonCategory4 = Page.AddCategory("Voting");
		buttonCategory4.AddSingleButton("Skip Vote\nAll", () =>
		{
			AmongUsGame.SkipVoteAll();
		}, "Everyone skips their vote.");
		buttonCategory4.AddSingleButton("Vote\nChain", () =>
		{
			AmongUsGame.VoteEveryoneByEveryone();
		}, "Each player votes for the next player.");
		buttonCategory4.AddSingleButton("Vote (Me)\nMenu", () =>
		{
			VoteMePage?.Open();
		}, "Choose who you vote for.");
		buttonCategory4.AddSingleButton("Vote All\nMenu", () =>
		{
			VoteAllPage?.Open();
		}, "Choose who everyone votes for.");
		ButtonCategory buttonCategory5 = Page.AddCategory("Patreon");
		buttonCategory5.AddToggleButton("Block\nListPatrons", () =>
		{
			PatreonExploit.BlockEnabled = true;
		}, () =>
		{
			PatreonExploit.BlockEnabled = false;
		}, "Block incoming ListPatrons events (Harmony patch on UdonBehaviour.RunEvent).");
		buttonCategory5.AddToggleButton("Board\nCrash", () =>
		{
			PatreonExploit.BoardCrashEnabled = true;
		}, () =>
		{
			PatreonExploit.BoardCrashEnabled = false;
		}, "Spam ListPatrons on all Patreon boards every 0.2s.");
		buttonCategory5.AddToggleButton("Node Spam\nAll", () =>
		{
			PatreonExploit.SpamAllEnabled = true;
		}, () =>
		{
			PatreonExploit.SpamAllEnabled = false;
		}, "Spam all events on every player's node every 0.15s.");
		buttonCategory5.AddToggleButton("Crash\nAll", () =>
		{
			PatreonExploit.CrashAllEnabled = true;
		}, () =>
		{
			PatreonExploit.CrashAllEnabled = false;
		}, "Set ownership of Patreon boards to every other player and spam ListPatrons as Owner every 0.12s.");
		buttonCategory5.AddToggleButton("Impostor\nIcons", () =>
		{
			PatreonExploit.ImpostorIconsEnabled = true;
		}, () =>
		{
			PatreonExploit.ImpostorIconsEnabled = false;
		}, "Always reveal impostor icons above players.");
		BuildDoorsPage();
		BuildVoteMePage();
		BuildVoteAllPage();
		BuildTaskMePage();
	}

	private static void BuildDoorsPage()
	{
		DoorsPage = new MenuPage("Doors");
		ButtonCategory buttonCategory = DoorsPage.AddCategory("All Doors");
		buttonCategory.AddSingleButton("Close All", () =>
		{
			AmongUsGame.CloseDoors();
		}, "Close every door.");
		buttonCategory.AddSingleButton("Open All", () =>
		{
			AmongUsGame.OpenDoors();
		}, "Open every door.");
		ButtonCategory buttonCategory2 = DoorsPage.AddCategory("By Area");
		string[] doorAreas = AmongUsGame.DoorAreas;
		foreach (string text in doorAreas)
		{
			string a = text;
			buttonCategory2.AddSingleButton("Close\n" + a, () =>
			{
				AmongUsGame.CloseDoor(a);
			}, "Close " + a + " doors.");
			buttonCategory2.AddSingleButton("Open\n" + a, () =>
			{
				AmongUsGame.OpenDoor(a);
			}, "Open " + a + " doors.");
		}
	}

	private static void BuildVoteMePage()
	{
		VoteMePage = new MenuPage("Vote (Me)");
		ButtonCategory buttonCategory = VoteMePage.AddCategory("Actions");
		buttonCategory.AddSingleButton("Skip\nMy Vote", () =>
		{
			AmongUsGame.SkipVoteSelected(PlayerExtensions.GetLocalPlayer());
		}, "You skip the vote.");
		buttonCategory.AddSingleButton("Refresh\nPlayers", () =>
		{
			RebuildVotePlayerButtons(VoteMePage, voteAll: false);
		}, "Refresh the player list.");
		RebuildVotePlayerButtons(VoteMePage, voteAll: false);
	}

	private static void BuildVoteAllPage()
	{
		VoteAllPage = new MenuPage("Vote All For");
		ButtonCategory buttonCategory = VoteAllPage.AddCategory("Actions");
		buttonCategory.AddSingleButton("Skip All\nVotes", () =>
		{
			AmongUsGame.SkipVoteAll();
		}, "Everyone skips their vote.");
		buttonCategory.AddSingleButton("Vote\nChain", () =>
		{
			AmongUsGame.VoteEveryoneByEveryone();
		}, "Each player votes for the next.");
		buttonCategory.AddSingleButton("Refresh\nPlayers", () =>
		{
			RebuildVotePlayerButtons(VoteAllPage, voteAll: true);
		}, "Refresh the player list.");
		RebuildVotePlayerButtons(VoteAllPage, voteAll: true);
	}

	private static void RebuildVotePlayerButtons(MenuPage page, bool voteAll)
	{
		try
		{
			List<Player> field_Private_List_1_Player_ = PlayerManager.Method_Private_Static_get_PlayerManager_0().field_Private_List_1_Player_0;
			Player localPlayer = PlayerExtensions.GetLocalPlayer();
			ButtonCategory buttonCategory = page.AddCategory("Players");
			for (int i = 0; i < field_Private_List_1_Player_.Count; i++)
			{
				Player val = field_Private_List_1_Player_[i];
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				try
				{
					if ((Object)(object)localPlayer != (Object)null && ((Object)val).GetInstanceID() == ((Object)localPlayer).GetInstanceID())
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
				if (voteAll)
				{
					buttonCategory.AddSingleButton(displayName, () =>
					{
						AmongUsGame.VoteAllFor(captured);
					}, "Everyone votes for " + displayName + ".");
				}
				else
				{
					buttonCategory.AddSingleButton(displayName, () =>
					{
						AmongUsGame.VoteLocalFor(captured);
					}, "You vote for " + displayName + ".");
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AmongUs] Vote list build failed: " + ex.Message);
		}
	}

	private static void BuildTaskMePage()
	{
		TaskMePage = new MenuPage("Tasks (Me)");
		ButtonCategory buttonCategory = TaskMePage.AddCategory("Actions");
		buttonCategory.AddSingleButton("Complete\nAll", () =>
		{
			AmongUsGame.CompleteAllTasks();
		}, "Complete every task for you.");
		buttonCategory.AddSingleButton("Refresh\nTasks", () =>
		{
			RebuildTaskButtons(TaskMePage, forSelected: false);
		}, "Refresh the task list.");
		RebuildTaskButtons(TaskMePage, forSelected: false);
	}

	private static void RebuildTaskButtons(MenuPage page, bool forSelected)
	{
		try
		{
			List<UdonBehaviour> taskList = AmongUsGame.GetTaskList();
			ButtonCategory buttonCategory = page.AddCategory("Tasks");
			foreach (UdonBehaviour item in taskList)
			{
				if (!((Object)(object)item == (Object)null))
				{
					string text = (((Object)(object)((Component)item).gameObject != (Object)null) ? ((Object)((Component)item).gameObject).name : "Task");
					UdonBehaviour captured = item;
					buttonCategory.AddSingleButton(text, () =>
					{
						Player owner = (forSelected ? QuickMenuUtils.GetSelectedPlayer() : PlayerExtensions.GetLocalPlayer());
						AmongUsGame.CompleteTaskFor(captured, owner);
					}, (forSelected ? "Selected user completes: " : "You complete: ") + text);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AmongUs] Task list build failed: " + ex.Message);
		}
	}
}
