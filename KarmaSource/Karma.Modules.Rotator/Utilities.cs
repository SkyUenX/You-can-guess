using System.Collections.Generic;
using System.Linq;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.Core;
using Il2CppVRC.SDKBase;
using Karma.Extensions;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;
using VRC;
using VRC.UI.Elements;

namespace Karma.Modules.Rotator;

internal static class Utilities
{
	internal static readonly Instance Logger = new Instance("Karma/Rotator");

	private static int _vrCheckFrame = -1;

	private static bool _isInVR;

	private static UIMenu[] _menus;

	private static float _nextMenuScan;

	internal static VRCPlayerApi LocalPlayerApi
	{
		get
		{
			try
			{
				return Networking.LocalPlayer;
			}
			catch
			{
				return null;
			}
		}
	}

	internal static bool IsInVR
	{
		get
		{
			try
			{
				return Networking.LocalPlayer != null && Networking.LocalPlayer.IsUserInVR();
			}
			catch
			{
				return false;
			}
		}
	}

	internal static VRCPlayer GetLocalVRCPlayer()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		try
		{
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			if ((Object)field_Internal_Static_VRCPlayer_ != (Object)null)
			{
				return field_Internal_Static_VRCPlayer_;
			}
			VRCPlayerApi localPlayer = Networking.LocalPlayer;
			GameObject val = ((localPlayer != null) ? localPlayer.gameObject : null);
			return ((Object)val != (Object)null) ? val.GetComponent<VRCPlayer>() : null;
		}
		catch
		{
			return null;
		}
	}

	internal static bool IsStaff(APIUser user)
	{
		if (user == null)
		{
			return false;
		}
		try
		{
			return user.hasModerationPowers || user.HasTag("admin_moderator") || user.HasTag("admin_scripting_access") || user.HasTag("admin_official_thumbnail");
		}
		catch
		{
			return false;
		}
	}

	internal static bool AnyStaffInInstance()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		try
		{
			List<VRCPlayerApi> allPlayers = VRCPlayerApi.AllPlayers;
			if (allPlayers == null)
			{
				return false;
			}
			for (int i = 0; i < allPlayers.Count; i++)
			{
				VRCPlayerApi val = allPlayers[i];
				if (val == null || val.isLocal)
				{
					continue;
				}
				GameObject gameObject = val.gameObject;
				if (!((Object)gameObject == (Object)null))
				{
					Player component = gameObject.GetComponent<Player>();
					if ((Object)component != (Object)null && IsStaff(PlayerUser.Get(component)))
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	internal static bool IsMenuOpen()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		try
		{
			GameObject val = GameObject.Find("UserInterface");
			if ((Object)(object)val != (Object)null)
			{
				string[] array = new string[2] { "Canvas_QuickMenu(Clone)", "Canvas_MainMenu(Clone)" };
				foreach (string text in array)
				{
					Transform val2 = val.transform.Find(text);
					if (!((Object)(object)val2 == (Object)null) && ((Component)val2).gameObject.activeInHierarchy)
					{
						GraphicRaycaster component = ((Component)val2).GetComponent<GraphicRaycaster>();
						if ((Object)(object)component != (Object)null && ((Behaviour)component).enabled)
						{
							return true;
						}
					}
				}
				return false;
			}
		}
		catch
		{
		}
		try
		{
			if (_menus == null || _menus.Length == 0 || Time.unscaledTime > _nextMenuScan)
			{
				_menus = ((IEnumerable<UIMenu>)Resources.FindObjectsOfTypeAll<UIMenu>()).ToArray();
				_nextMenuScan = Time.unscaledTime + 10f;
			}
			UIMenu[] menus = _menus;
			foreach (UIMenu val3 in menus)
			{
				if ((Object)val3 == (Object)null)
				{
					continue;
				}
				GameObject gameObject = ((Component)val3).gameObject;
				if ((Object)gameObject == (Object)null || !gameObject.activeInHierarchy)
				{
					continue;
				}
				Canvas component2 = gameObject.GetComponent<Canvas>();
				if (!((Object)component2 != (Object)null) || ((Behaviour)component2).enabled)
				{
					CanvasGroup component3 = gameObject.GetComponent<CanvasGroup>();
					if (!((Object)component3 != (Object)null) || !(component3.alpha < 0.01f))
					{
						return true;
					}
				}
			}
		}
		catch
		{
			_menus = null;
		}
		return false;
	}

	internal static void LogDebug(string text)
	{
	}

	static Utilities()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}
