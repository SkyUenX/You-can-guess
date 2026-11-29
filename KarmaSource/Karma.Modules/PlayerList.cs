using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.ColorApi;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.UI;
using VRC;

namespace Karma.Modules;

internal class PlayerList
{
	private const int Rows = 20;

	private const float RowFont = 26f;

	private const float RowFontMin = 4f;

	private static readonly List<TextMeshProUGUI> AllText = new List<TextMeshProUGUI>();

	private static TextMeshProUGUI Title;

	private static TextMeshProUGUI _template;

	private static int _laidOut = -1;

	private static readonly Dictionary<int, string> Known = new Dictionary<int, string>();

	private static bool _seeded;

	public static void Initialize(TextMeshProUGUI template)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)KarmaUI.PlayerList == (Object)null) && !((Object)(object)template == (Object)null) && !((Object)(object)Title != (Object)null))
		{
			_template = template;
			float y = KarmaUI.PlayerList.GetComponent<RectTransform>().sizeDelta.y;
			float num = 1.23f;
			Title = Line(template, "Title", 30f * num, 30f, y - 92f, 64f);
			((TMP_Text)Title).fontStyle = (FontStyles)1;
			Layout(20);
			Refresh();
		}
	}

	private static void Layout(int n)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		n = Math.Max(n, 20);
		if (n == _laidOut)
		{
			return;
		}
		_laidOut = n;
		float y = KarmaUI.PlayerList.GetComponent<RectTransform>().sizeDelta.y;
		float num = (y - 140f) / (float)n;
		float num2 = 520f / (float)n;
		while (AllText.Count < n)
		{
			AllText.Add(Line(_template, "Row_" + AllText.Count, 26f, 30f, 0f, num));
		}
		for (int i = 0; i < AllText.Count; i++)
		{
			TextMeshProUGUI val = AllText[i];
			bool flag = i < n;
			if (((Component)val).gameObject.activeSelf != flag)
			{
				((Component)val).gameObject.SetActive(flag);
			}
			if (flag)
			{
				RectTransform rectTransform = ((TMP_Text)val).rectTransform;
				rectTransform.anchoredPosition = new Vector2(30f, y - 120f - (float)(i + 1) * num);
				rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, num);
				((TMP_Text)val).enableAutoSizing = true;
				((TMP_Text)val).fontSizeMin = 4f;
				((TMP_Text)val).fontSizeMax = num2;
				((TMP_Text)val).fontSize = num2;
			}
		}
	}

	private static TextMeshProUGUI Line(TextMeshProUGUI template, string name, float fontSize, float x, float y, float h)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(((Component)template).gameObject, KarmaUI.PlayerList.transform);
		((Object)val).name = name;
		val.SetActive(true);
		foreach (MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique component3 in val.GetComponents<MonoBehaviourPublicIPointerEnterHandlerIEventSystemHandlerIPointerExitHandlerIPointerDownHandlerIPointerUpHandlerIPointerClickHandlerDi2InObBoDi2InStBoUnique>())
		{
			Object.Destroy((Object)(object)component3);
		}
		RectTransform component = val.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = new Vector2(0f, 0f));
		component.anchorMin = anchorMin;
		component.pivot = new Vector2(0f, 0f);
		component.anchoredPosition = new Vector2(x, y);
		component.sizeDelta = new Vector2(KarmaUI.PlayerList.GetComponent<RectTransform>().sizeDelta.x - 2f * x, h);
		((Transform)component).localScale = Vector3.one;
		TextMeshProUGUI component2 = val.GetComponent<TextMeshProUGUI>();
		((TMP_Text)component2).text = "";
		((TMP_Text)component2).richText = true;
		((TMP_Text)component2).enableWordWrapping = false;
		((TMP_Text)component2).overflowMode = (TextOverflowModes)0;
		((TMP_Text)component2).autoSizeTextContainer = false;
		((TMP_Text)component2).enableAutoSizing = false;
		((TMP_Text)component2).fontSize = fontSize;
		((TMP_Text)component2).fontStyle = (FontStyles)0;
		((TMP_Text)component2).alignment = (TextAlignmentOptions)513;
		((Graphic)component2).color = ColorScheme.ParseColor(Config.TextColor);
		((Graphic)component2).raycastTarget = false;
		return component2;
	}

	internal static bool SafeToRead()
	{
		try
		{
			if (KarmaLoadingScreen.IsLoading)
			{
				return false;
			}
			VRCPlayerApi localPlayer = Networking.LocalPlayer;
			return localPlayer != null && localPlayer.IsValid();
		}
		catch
		{
			return false;
		}
	}

	private static void TrackJoins()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!SafeToRead())
		{
			return;
		}
		List<VRCPlayerApi> allPlayers = VRCPlayerApi.AllPlayers;
		if (allPlayers == null)
		{
			return;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < allPlayers.Count; i++)
		{
			VRCPlayerApi val = allPlayers[i];
			if (val == null)
			{
				continue;
			}
			try
			{
				if (val.IsValid())
				{
					dictionary[val.playerId] = val.displayName;
				}
			}
			catch
			{
			}
		}
		if (_seeded)
		{
			string value = ColorUtility.ToHtmlStringRGB(ColorScheme.ParseColor(Config.TextColor));
			foreach (KeyValuePair<int, string> item in dictionary)
			{
				if (!Known.ContainsKey(item.Key))
				{
					VRConsole.Log($"<color=#{value}>{item.Value}</color> joined the room", VRConsole.Type.OnPlayerJoined);
				}
			}
			foreach (KeyValuePair<int, string> item2 in Known)
			{
				if (!dictionary.ContainsKey(item2.Key))
				{
					VRConsole.Log($"<color=#{value}>{item2.Value}</color> left the room", VRConsole.Type.OnPlayerLeft);
				}
			}
		}
		_seeded = true;
		Known.Clear();
		foreach (KeyValuePair<int, string> item3 in dictionary)
		{
			Known[item3.Key] = item3.Value;
		}
	}

	public static void ResetJoins()
	{
		Known.Clear();
		_seeded = false;
	}

	private static string NameColor(VRCPlayerApi p, bool local, string accent)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Player val = (((Object)(object)p.gameObject != (Object)null) ? p.gameObject.GetComponent<Player>() : null);
			if ((Object)(object)val != (Object)null && val.GetRank() != "Unknown")
			{
				return ColorUtility.ToHtmlStringRGB(val.GetRankColor());
			}
		}
		catch
		{
		}
		if (!local)
		{
			return "ffffff";
		}
		return accent;
	}

	public static void Recolor()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Color color = ColorScheme.ParseColor(Config.TextColor);
		if ((Object)(object)Title != (Object)null)
		{
			((Graphic)Title).color = color;
		}
		foreach (TextMeshProUGUI item in AllText)
		{
			if ((Object)(object)item != (Object)null)
			{
				((Graphic)item).color = color;
			}
		}
		Refresh();
	}

	public static void Refresh()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			TrackJoins();
		}
		catch
		{
		}
		if ((Object)(object)Title == (Object)null || (Object)(object)KarmaUI.PlayerList == (Object)null || !KarmaUI.PlayerList.activeInHierarchy)
		{
			return;
		}
		string accent = ColorUtility.ToHtmlStringRGB(ColorScheme.ParseColor(Config.TextColor));
		string value = ColorUtility.ToHtmlStringRGB(ColorScheme.ParseColor(Config.LogsColor) * 1.6f);
		List<string> list = new List<string>();
		int value2 = 0;
		try
		{
			List<VRCPlayerApi> val = (SafeToRead() ? VRCPlayerApi.AllPlayers : null);
			if (val != null)
			{
				value2 = val.Count;
				for (int i = 0; i < val.Count; i++)
				{
					VRCPlayerApi val2 = val[i];
					if (val2 == null)
					{
						continue;
					}
					try
					{
						if (!val2.IsValid())
						{
							continue;
						}
					}
					catch
					{
						continue;
					}
					string value3 = "?";
					string value4 = "?";
					string text = "";
					bool local = false;
					try
					{
						value3 = val2.displayName;
					}
					catch
					{
					}
					try
					{
						value4 = val2.playerId.ToString();
					}
					catch
					{
					}
					try
					{
						local = val2.isLocal;
					}
					catch
					{
					}
					try
					{
						if (val2.isMaster)
						{
							text += " <color=#f2d600>[M]</color>";
						}
					}
					catch
					{
					}
					try
					{
						text += (val2.IsUserInVR() ? " <color=#6f00ff>[VR]</color>" : " <color=#a6a6a6>[Desktop]</color>");
					}
					catch
					{
					}
					list.Add($"<color=#{value}>[{value4}]</color> <color=#{NameColor(val2, local, accent)}>{value3}</color>" + text);
				}
			}
		}
		catch
		{
		}
		((TMP_Text)Title).text = $"Player list <color=#{value}>[{value2}]</color>";
		Layout(list.Count);
		for (int j = 0; j < AllText.Count; j++)
		{
			((TMP_Text)AllText[j]).text = ((j < list.Count) ? list[j] : "");
		}
	}
}
