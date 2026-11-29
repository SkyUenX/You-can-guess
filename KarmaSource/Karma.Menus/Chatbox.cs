using System;
using Karma.Api;
using Karma.Core;
using Karma.Modules;
using Karma.Patches;

namespace Karma.Menus;

internal class Chatbox
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Chatbox");
		ButtonCategory buttonCategory = Page.AddCategory("Media");
		buttonCategory.AddToggleButton("Media\nChatbox", () =>
		{
			MediaChatbox.Enabled = true;
		}, () =>
		{
			MediaChatbox.Enabled = false;
		}, "Shows what you're playing (Spotify, browser, ...) in your chatbox: song, progress and lyrics.", saveInConfig: true);
		buttonCategory.AddToggleButton("Lyrics", () =>
		{
			MediaChatbox.Lyrics = true;
		}, () =>
		{
			MediaChatbox.Lyrics = false;
		}, "Timed lyric line under the song (lrclib.net).", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Progress\nBar", () =>
		{
			MediaChatbox.ProgressBar = true;
		}, () =>
		{
			MediaChatbox.ProgressBar = false;
		}, "Progress bar and time under the song.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Decorators", () =>
		{
			MediaChatbox.Decorators = true;
		}, () =>
		{
			MediaChatbox.Decorators = false;
		}, "Wraps the chatbox in music notes.", saveInConfig: true);
		buttonCategory.AddToggleButton("Spinner", () =>
		{
			MediaChatbox.Spinner = true;
		}, () =>
		{
			MediaChatbox.Spinner = false;
		}, "Cycling music note after the progress bar.", saveInConfig: true);
		SingleButton effect = null;
		effect = buttonCategory.AddSingleButton("Effect:\n" + MediaChatbox.Effect, () =>
		{
			int num = Array.IndexOf(MediaChatbox.Effects, MediaChatbox.Effect);
			MediaChatbox.Effect = MediaChatbox.Effects[(num + 1) % MediaChatbox.Effects.Length];
			effect.SetText("Effect:\n" + MediaChatbox.Effect);
		}, "Lyric effect: None, Scroll, Typewriter, Karaoke, Wave.");
		buttonCategory.AddSlider("Send Interval", "Seconds between chatbox updates (2.5 s minimum without the rate limit bypass).", (float v) =>
		{
			MediaChatbox.Interval = v;
		}, 0.5f, 10f, 1.5f, floor: false, percent: false);
		ButtonCategory buttonCategory2 = Page.AddCategory("KΛRMΛ");
		buttonCategory2.AddToggleButton("Rep\nKΛRMΛ", () =>
		{
			MediaChatbox.Rep = true;
		}, () =>
		{
			MediaChatbox.Rep = false;
		}, "KΛRMΛ in your chatbox, glitching (on top of the media chatbox when that's on).", saveInConfig: true);
		buttonCategory2.AddSingleButton("Rep\nText", () =>
		{
			MediaChatbox.AskText("Rep text", "Set", MediaChatbox.RepText, (string s) =>
			{
				if (!string.IsNullOrWhiteSpace(s))
				{
					MediaChatbox.RepText = s;
				}
			});
		}, "Change the scrolling text (default: KΛRMΛ).");
		buttonCategory2.AddSingleButton("Reset\nText", () =>
		{
			MediaChatbox.RepText = "KΛRMΛ";
		}, "Back to just KΛRMΛ.");
		buttonCategory2.AddSlider("Glitch Amount", "How often and how hard KΛRMΛ glitches (1 = rarely, 10 = constantly).", (float v) =>
		{
			MediaChatbox.RepGlitch = v;
		}, 1f, 10f, 5f, floor: true, percent: false);
		ButtonCategory buttonCategory3 = Page.AddCategory("Video");
		buttonCategory3.AddToggleButton("Bad Apple", () =>
		{
			BadApple.Start();
		}, () =>
		{
			BadApple.Stop();
		}, "Plays Bad Apple!! in your chatbox (block-character art, 135 characters per frame). Pauses the media chatbox while it plays.");
		buttonCategory3.AddSingleButton("Play Copied\nYouTube Link", () =>
		{
			YouTubeChatbox.LoadFromClipboard();
		}, "Copy a YouTube link, then press this: it's downloaded, turned into block-character frames and played in your chatbox (takes a few seconds per minute of video).");
		buttonCategory3.AddSingleButton("Stop\nVideo", () =>
		{
			YouTubeChatbox.Cancel();
			ChatboxVideo.Stop();
		}, "Stops the chatbox video (and any YouTube video still loading).");
		buttonCategory3.AddToggleButton("Loop", () =>
		{
			ChatboxVideo.Loop = true;
		}, () =>
		{
			ChatboxVideo.Loop = false;
		}, "Starts the video over when it ends.", saveInConfig: true);
		buttonCategory3.AddToggleButton("Invert", () =>
		{
			ChatboxVideo.Invert = true;
		}, () =>
		{
			ChatboxVideo.Invert = false;
		}, "Swaps which parts of the picture get dots.", saveInConfig: true, defaultState: true);
		buttonCategory3.AddSlider("Video FPS", "Chatbox frames per second. Videos keep their real speed (frames are skipped to keep up); higher looks smoother but sends more.", (float v) =>
		{
			ChatboxVideo.SendRate = v;
		}, 0.5f, 10f, 2f, floor: false, percent: false);
		ButtonCategory buttonCategory4 = Page.AddCategory("Rate Limit (Event 34)");
		buttonCategory4.AddToggleButton("Chatbox\nBypass", () =>
		{
			RateLimitPatch.BypassChatbox = true;
		}, () =>
		{
			RateLimitPatch.BypassChatbox = false;
		}, "Rebuilds event 34 (the server's send limits) with chatbox 43 / typing 44 lifted. Applies from the next world join.", saveInConfig: true, defaultState: true);
		buttonCategory4.AddToggleButton("Lift All\nLimits", () =>
		{
			RateLimitPatch.LiftAll = true;
		}, () =>
		{
			RateLimitPatch.LiftAll = false;
		}, "Lifts every code in the event 34 table, not just the chatbox. Applies from the next world join.", saveInConfig: true);
		ButtonCategory buttonCategory5 = Page.AddCategory("Event Logs");
		buttonCategory5.AddToggleButton("Logs To\nChatbox", () =>
		{
			EventLogs.ToChatbox = true;
		}, () =>
		{
			EventLogs.ToChatbox = false;
		}, "Shows the event logs below (joins, blocks, Udon events, pickups) in your VRChat chatbox, newest lines last.", saveInConfig: true);
		buttonCategory5.AddToggleButton("Join /\nLeave", () =>
		{
			Config.JoinLeftLogs = true;
		}, () =>
		{
			Config.JoinLeftLogs = false;
		}, "Log player joins and leaves in the console.", saveInConfig: true, Config.JoinLeftLogs, "JoinLeftLogs");
		buttonCategory5.AddToggleButton("Block /\nMute", () =>
		{
			Config.ModerationLogs = true;
		}, () =>
		{
			Config.ModerationLogs = false;
		}, "Log when someone blocks, unblocks, mutes or unmutes you.", saveInConfig: true, Config.ModerationLogs, "ModerationLogs");
		buttonCategory5.AddToggleButton("Send\nEvent", () =>
		{
			Config.UdonLogs = true;
		}, () =>
		{
			Config.UdonLogs = false;
		}, "Log Udon SendCustomNetworkEvent RPCs from other players.", saveInConfig: true, Config.UdonLogs, "UdonLogs");
		buttonCategory5.AddToggleButton("Pickups", () =>
		{
			Config.PickupLogs = true;
		}, () =>
		{
			Config.PickupLogs = false;
		}, "Log when players grab or drop pickups.", saveInConfig: true, Config.PickupLogs, "PickupLogs");
		ButtonCategory buttonCategory6 = Page.AddCategory("Custom");
		buttonCategory6.AddSingleButton("Custom\nMessage", () =>
		{
			MediaChatbox.StaticFromClipboard();
		}, "Keeps the text you copied in your chatbox (replaces the media chatbox until cleared). Copy the message first.");
		buttonCategory6.AddSingleButton("Clear\nMessage", () =>
		{
			MediaChatbox.SetStatic(null);
		}, "Stops the custom message.");
		buttonCategory6.AddToggleButton("Always\nTyping", () =>
		{
			MediaChatbox.AlwaysTyping = true;
		}, () =>
		{
			MediaChatbox.AlwaysTyping = false;
		}, "Keeps the typing indicator on above your head.", saveInConfig: true);
	}
}
