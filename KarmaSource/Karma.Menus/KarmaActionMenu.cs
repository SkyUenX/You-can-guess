using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using Il2CppVRC.Localization;
using Karma.Api;
using Karma.ColorApi;
using Karma.Core;
using Karma.Exploits;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Karma.Menus;

internal static class KarmaActionMenu
{
	private sealed class PressGuard
	{
		private readonly Action _press;

		private float _last = -10f;

		private int _funcBurst;

		private float _burstStart;

		private bool _funcIsPolled;

		public PressGuard(Action press)
		{
			_press = press;
		}

		public bool FromFunc()
		{
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime - _burstStart > 1f)
			{
				_burstStart = unscaledTime;
				_funcBurst = 0;
			}
			if (++_funcBurst > 4)
			{
				_funcIsPolled = true;
			}
			if (!_funcIsPolled)
			{
				Fire();
			}
			return true;
		}

		public void FromAction()
		{
		}

		private void Fire()
		{
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime - _pageBuiltAt < 0.35f || unscaledTime - _lastPress < 0.3f || unscaledTime - _last < 0.25f)
			{
				return;
			}
			_last = unscaledTime;
			_lastPress = unscaledTime;
			try
			{
				_press();
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] Action Menu: " + ex.Message);
			}
		}
	}

	private sealed class Item
	{
		public string Name;

		public Toggle Toggle;

		public Button Button;

		public string Label()
		{
			if (!((Object)(object)Toggle != (Object)null))
			{
				return Name;
			}
			return Name + "\n<color=" + (Toggle.isOn ? (GlowTheme.Hex + ">ON") : "#888888>OFF") + "</color>";
		}

		public void Press()
		{
			if ((Object)(object)Toggle != (Object)null)
			{
				Toggle.isOn = !Toggle.isOn;
				return;
			}
			Button button = Button;
			if (button != null)
			{
				((UnityEvent)button.onClick).Invoke();
			}
		}
	}

	private const int PerPage = 7;

	private static readonly HashSet<IntPtr> _wrappedPages = new HashSet<IntPtr>();

	private static PedalOption _rootPedal;

	private static bool _patched;

	private static bool _logged;

	private static float _pageBuiltAt = -10f;

	private static float _lastPress = -10f;

	private const float SettleTime = 0.35f;

	private const float PressGap = 0.3f;

	private const int IconSize = 256;

	private static Color32[] _iconSrc;

	private static Texture2D _icon;

	private static string _iconHex;

	private static Texture2D Icon
	{
		get
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Expected Obj, but got Unknown
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				string hex = GlowTheme.Hex;
				if ((Object)(object)_icon != (Object)null && hex == _iconHex)
				{
					return _icon;
				}
				if (_iconSrc == null)
				{
					Texture2D val = (((Object)(object)Assets.KarmaIcon != (Object)null) ? Assets.KarmaIcon.texture : null);
					if ((Object)(object)val == (Object)null)
					{
						return null;
					}
					_iconSrc = Downscale(Il2CppArrayBase<Color32>.op_Implicit((Il2CppArrayBase<Color32>)(object)val.GetPixels32()), ((Texture)val).width, ((Texture)val).height);
				}
				Color32 val2 = Color32.op_Implicit(GlowTheme.Current);
				Color32[] array = new Color32[_iconSrc.Length];
				for (int i = 0; i < array.Length; i++)
				{
					Color32 val3 = _iconSrc[i];
					array[i] = new Color32((byte)(val3.r * val2.r / 255), (byte)(val3.g * val2.g / 255), (byte)(val3.b * val2.b / 255), val3.a);
				}
				if ((Object)(object)_icon == (Object)null)
				{
					_icon = new Texture2D(256, 256, (TextureFormat)4, false)
					{
						wrapMode = (TextureWrapMode)1,
						filterMode = (FilterMode)1
					};
					Texture2D icon = _icon;
					((Object)icon).hideFlags = (HideFlags)(((Object)icon).hideFlags | 0x20);
				}
				_icon.SetPixels32(Il2CppStructArray<Color32>.op_Implicit(array));
				_icon.Apply(false);
				_iconHex = hex;
				return _icon;
			}
			catch
			{
				return ((Object)(object)Assets.KarmaIcon != (Object)null) ? Assets.KarmaIcon.texture : null;
			}
		}
	}

	private static List<(string Name, Func<MenuPage> Page)> Categories()
	{
		List<(string, Func<MenuPage>)> list = new List<(string, Func<MenuPage>)>
		{
			("Movement", () => Movements.Page),
			("Player", () => PlayerGeneral.Page),
			("Exploits", () => PlayerExploits.Page),
			("Room", () => RoomGeneral.Page),
			("Room Exploits", () => RoomExploits.Page),
			("Protections", () => ProtectionsGeneral.Page)
		};
		try
		{
			if (Murder4Game.IsMurder4World())
			{
				list.Add(("Murder 4", () => Murder4.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (PixelGun.InWorld)
			{
				list.Add(("Pixel Gun", () => PixelGunMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (Deflect.InWorld)
			{
				list.Add(("DEFLECT", () => DeflectMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (GrowGarden.InWorld)
			{
				list.Add(("Garden", () => GrowGardenMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (StealAnEgg.InWorld)
			{
				list.Add(("Steal an egg", () => StealAnEggMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (FindTheNeedle.InWorld)
			{
				list.Add(("Find the Needle", () => FindTheNeedleMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (CratesGame.InWorld)
			{
				list.Add(("Crates", () => CratesMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (FishUnlocks.InWorld)
			{
				list.Add(("FISH!", () => FishMenu.Page));
			}
		}
		catch
		{
		}
		try
		{
			if (VoxelCraft.InWorld)
			{
				list.Add(("Minecraft", () => VoxelCraftMenu.Page));
			}
		}
		catch
		{
		}
		list.Add(("Menu Glow", () => MenuGlowSettings.Page));
		list.Add(("Settings", () => Settings.Page));
		return list;
	}

	internal static void Patch(Harmony harmony)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		if (_patched)
		{
			return;
		}
		try
		{
			HarmonyMethod val = new HarmonyMethod(typeof(KarmaActionMenu).GetMethod("PushPostfix", BindingFlags.Static | BindingFlags.NonPublic));
			int num = 0;
			MethodInfo[] methods = typeof(ActionMenu).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (!(methodInfo.ReturnType != typeof(ObjectNPublicAcFuAc1BoBoUnique)) && parameters.Length == 3 && !(parameters[0].ParameterType != typeof(Action)) && !(parameters[1].ParameterType != typeof(Action)))
				{
					harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num++;
				}
			}
			_patched = num > 0;
			MelonLogger.Msg($"[Karma] Action Menu: hooked {num} page method(s)");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Action Menu: hook failed: " + ex.Message);
		}
	}

	private static void PushPostfix(ActionMenu __instance, ObjectNPublicAcFuAc1BoBoUnique __result)
	{
		try
		{
			if ((Object)(object)__instance == (Object)null || __result == null)
			{
				return;
			}
			List<ObjectNPublicAcFuAc1BoBoUnique> field_Private_List_1_ObjectNPublicAcFuAc1BoBoUnique_ = __instance.field_Private_List_1_ObjectNPublicAcFuAc1BoBoUnique_0;
			if (field_Private_List_1_ObjectNPublicAcFuAc1BoBoUnique_ == null || field_Private_List_1_ObjectNPublicAcFuAc1BoBoUnique_.Count != 1)
			{
				return;
			}
			ActionMenu menu = __instance;
			if (_wrappedPages.Add(((Il2CppObjectBase)__result).Pointer))
			{
				Action original = __result.field_Public_Action_0;
				__result.field_Public_Action_0 = DelegateSupport.ConvertDelegate<Action>((Delegate)(Action)(() =>
				{
					_pageBuiltAt = Time.unscaledTime;
					try
					{
						Action val = original;
						if (val != null)
						{
							val.Invoke();
						}
					}
					catch (Exception ex2)
					{
						MelonLogger.Warning("[Karma] Action Menu: main page: " + ex2.Message);
					}
					AddRootPedal(menu);
				}));
			}
			AddRootPedal(menu);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Action Menu: " + ex.Message);
		}
	}

	private static void AddRootPedal(ActionMenu menu)
	{
		try
		{
			List<PedalOption> field_Private_List_1_PedalOption_ = menu.field_Private_List_1_PedalOption_0;
			if (field_Private_List_1_PedalOption_ == null || field_Private_List_1_PedalOption_.Count == 0)
			{
				return;
			}
			if ((Object)(object)_rootPedal != (Object)null)
			{
				for (int i = 0; i < field_Private_List_1_PedalOption_.Count; i++)
				{
					if ((Object)(object)field_Private_List_1_PedalOption_[i] != (Object)null && ((Il2CppObjectBase)field_Private_List_1_PedalOption_[i]).Pointer == ((Il2CppObjectBase)_rootPedal).Pointer)
					{
						try
						{
							_rootPedal.Method_Public_set_Void_Texture2D_0(Icon);
							return;
						}
						catch
						{
							return;
						}
					}
				}
			}
			_rootPedal = AddPedal(menu, "Karma", Icon, () =>
			{
				OpenRoot(menu);
			});
			if (!_logged)
			{
				_logged = true;
				MelonLogger.Msg($"[Karma] Action Menu: added Karma next to Tools ({field_Private_List_1_PedalOption_.Count} options on the wheel)");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Action Menu: couldn't add the Karma option: " + ex.Message);
		}
	}

	private static void OpenRoot(ActionMenu menu)
	{
		PushPage(menu, () =>
		{
			foreach (var item in Categories())
			{
				(string Name, Func<MenuPage> Page) c = item;
				AddPedal(menu, c.Name, Icon, () =>
				{
					OpenCategory(menu, c.Name, c.Page, 0);
				});
			}
		});
	}

	private static void OpenCategory(ActionMenu menu, string name, Func<MenuPage> page, int pageIndex)
	{
		PushPage(menu, () =>
		{
			MenuPage page2 = null;
			try
			{
				page2 = page();
			}
			catch
			{
			}
			List<Item> list = CollectItems(page2);
			if (list.Count == 0)
			{
				AddPedal(menu, "Nothing here yet", Icon, null);
			}
			else
			{
				int num = pageIndex * 7;
				int num2 = Math.Min(list.Count, num + 7);
				for (int i = num; i < num2; i++)
				{
					Item it = list[i];
					PedalOption pedal = null;
					pedal = AddPedal(menu, it.Label(), Icon, () =>
					{
						it.Press();
						try
						{
							if ((Object)(object)pedal != (Object)null)
							{
								SetText(pedal, it.Label());
							}
						}
						catch
						{
						}
					});
				}
				if (num2 < list.Count)
				{
					AddPedal(menu, $"More ({pageIndex + 2}/{(list.Count + 7 - 1) / 7})", Icon, () =>
					{
						OpenCategory(menu, name, page, pageIndex + 1);
					});
				}
			}
		});
	}

	private static void PushPage(ActionMenu menu, Action open)
	{
		Action val = DelegateSupport.ConvertDelegate<Action>((Delegate)(Action)(() =>
		{
			_pageBuiltAt = Time.unscaledTime;
			try
			{
				open();
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] Action Menu page: " + ex.Message);
			}
		}));
		menu.Method_Public_ObjectNPublicAcFuAc1BoBoUnique_Action_Action_Boolean_0(val, (Action)null, false);
	}

	private static PedalOption AddPedal(ActionMenu menu, string text, Texture2D icon, Action onPress)
	{
		PedalOption val = menu.Method_Public_PedalOption_0();
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		SetText(val, text);
		try
		{
			if ((Object)(object)icon != (Object)null)
			{
				val.Method_Public_set_Void_Texture2D_0(icon);
			}
		}
		catch
		{
		}
		if (onPress != null)
		{
			PressGuard pressGuard = new PressGuard(onPress);
			val.field_Public_Func_1_Boolean_0 = DelegateSupport.ConvertDelegate<Func<bool>>((Delegate)new Func<bool>(pressGuard.FromFunc));
			val.field_Public_Action_0 = DelegateSupport.ConvertDelegate<Action>((Delegate)new Action(pressGuard.FromAction));
		}
		return val;
	}

	private static void SetText(PedalOption p, string text)
	{
		p.Method_Public_set_Void_LocalizableString_0(LocalizableStringExtensions.NoTranslation(text, (Object)null, (Object)null, (Object)null));
	}

	private static Color32[] Downscale(Color32[] src, int w, int h)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Color32[] array = new Color32[65536];
		float num = (float)Math.Max(w, h) / 256f;
		float num2 = (float)(Math.Max(w, h) - w) * 0.5f;
		float num3 = (float)(Math.Max(w, h) - h) * 0.5f;
		int num4 = Math.Max(1, (int)Math.Ceiling(num));
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				int num5 = (int)((float)j * num - num2);
				int num6 = (int)((float)i * num - num3);
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				for (int k = num6; k < num6 + num4; k++)
				{
					for (int l = num5; l < num5 + num4; l++)
					{
						num11++;
						if (l >= 0 && k >= 0 && l < w && k < h)
						{
							Color32 val = src[k * w + l];
							num7 += val.r * val.a;
							num8 += val.g * val.a;
							num9 += val.b * val.a;
							num10 += val.a;
						}
					}
				}
				array[i * 256 + j] = ((num10 == 0) ? new Color32((byte)0, (byte)0, (byte)0, (byte)0) : new Color32((byte)(num7 / num10), (byte)(num8 / num10), (byte)(num9 / num10), (byte)(num10 / num11)));
			}
		}
		return array;
	}

	private static List<Item> CollectItems(MenuPage page)
	{
		List<Item> list = new List<Item>();
		if (page == null || (Object)(object)page.Content == (Object)null)
		{
			return list;
		}
		try
		{
			foreach (Selectable componentsInChild in ((Component)page.Content).GetComponentsInChildren<Selectable>(true))
			{
				if ((Object)(object)componentsInChild == (Object)null)
				{
					continue;
				}
				Toggle val = ((Il2CppObjectBase)componentsInChild).TryCast<Toggle>();
				Button val2 = (((Object)(object)val == (Object)null) ? ((Il2CppObjectBase)componentsInChild).TryCast<Button>() : null);
				if (!((Object)(object)val == (Object)null) || !((Object)(object)val2 == (Object)null))
				{
					string input = ((Object)((Component)componentsInChild).gameObject).name;
					TextMeshProUGUI componentInChildren = ((Component)componentsInChild).GetComponentInChildren<TextMeshProUGUI>(true);
					if ((Object)(object)componentInChildren != (Object)null && !string.IsNullOrWhiteSpace(((TMP_Text)componentInChildren).text))
					{
						input = ((TMP_Text)componentInChildren).text;
					}
					input = Regex.Replace(input, "<[^>]+>", "").Replace("\n", " ").Trim();
					if (input.StartsWith("[Karma] "))
					{
						input = input.Substring(8);
					}
					if (input.Length != 0)
					{
						list.Add(new Item
						{
							Name = ((input.Length > 22) ? (input.Substring(0, 21) + "…") : input),
							Toggle = val,
							Button = val2
						});
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] Action Menu: reading the " + page.PageName + " page: " + ex.Message);
		}
		return list;
	}
}
