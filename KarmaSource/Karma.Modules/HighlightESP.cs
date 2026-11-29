using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppVRC.SDKBase;
using Il2CppVRC.Udon;
using Il2CppVRCSDK2;
using Karma.ColorApi;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC;

namespace Karma.Modules;

internal class HighlightESP
{
	private static readonly HashSet<IntPtr> _meshPresent = new HashSet<IntPtr>();

	private static readonly HashSet<IntPtr> _present = new HashSet<IntPtr>();

	private const float PickupRescan = 10f;

	private static float _nextPickupRescan;

	private static List<Renderer> _pickupRenderers;

	private static object _pickupSource;

	private static List<Renderer> _triggerRenderers;

	private static object _triggerSource;

	private static object _udonSource;

	private static readonly Dictionary<IntPtr, bool> _lit = new Dictionary<IntPtr, bool>();

	private static float _respawnY = float.NegativeInfinity;

	private static HighlightsFX GetFX()
	{
		try
		{
			return HighlightsFX.Method_Public_Static_get_HighlightsFX_PDM_0();
		}
		catch
		{
			return null;
		}
	}

	private static void EnableHighlight(Renderer renderer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		EnableHighlight(renderer, ColorScheme.ParseColor(Config.TextColor));
	}

	private static void EnableHighlight(Renderer renderer, Color color)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)renderer == (Object)null)
		{
			return;
		}
		HighlightsFX fX = GetFX();
		if ((Object)(object)fX == (Object)null)
		{
			return;
		}
		try
		{
			fX.Method_Public_Void_Renderer_Color_Boolean_0(renderer, color, true);
		}
		catch
		{
		}
	}

	private static void DisableHighlight(Renderer renderer)
	{
		if ((Object)(object)renderer == (Object)null)
		{
			return;
		}
		HighlightsFX fX = GetFX();
		if ((Object)(object)fX == (Object)null)
		{
			return;
		}
		try
		{
			fX.Method_Public_Void_Renderer_0(renderer);
		}
		catch
		{
		}
	}

	public static void OnSceneLoaded()
	{
		HighlightPool.Capsules.Clear();
		HighlightPool.Meshes.Clear();
		_pickupRenderers = null;
		_triggerRenderers = null;
		_lit.Clear();
	}

	private static Color MeshColor(Player player)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Config.MeshEspRank)
		{
			try
			{
				return player.GetRankColor();
			}
			catch
			{
			}
		}
		return ColorScheme.ParseColor(Config.TextColor);
	}

	public static void HighlightAvatar(Player player, bool enabled)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)player == (Object)null)
			{
				return;
			}
			VRCPlayer vrcplayer = player._vrcplayer;
			GameObject val = ((vrcplayer != null) ? vrcplayer.field_Internal_GameObject_0 : null);
			if ((Object)(object)val == (Object)null || ((Il2CppObjectBase)val).Pointer == IntPtr.Zero)
			{
				return;
			}
			Il2CppArrayBase<Renderer> componentsInChildren = val.GetComponentsInChildren<Renderer>(true);
			Renderer[] array = new Renderer[componentsInChildren.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = componentsInChildren[i];
			}
			if (enabled && !IsLocal(player))
			{
				HighlightPool.Meshes.Set(((Il2CppObjectBase)player).Pointer, array, Capsule(player), MeshColor(player));
				return;
			}
			HighlightPool.Meshes.Remove(((Il2CppObjectBase)player).Pointer);
			Renderer[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				DisableHighlight(array2[j]);
			}
		}
		catch
		{
		}
	}

	public static void RefreshMeshes()
	{
		PlayerManager val = PlayerManager.Method_Private_Static_get_PlayerManager_0();
		RefreshMeshes((val != null) ? val.field_Private_List_1_Player_0 : null);
	}

	public static void RefreshMeshes(List<Player> players)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.MeshEsp)
		{
			HighlightPool.Meshes.Clear();
		}
		else
		{
			if (players == null)
			{
				return;
			}
			_meshPresent.Clear();
			for (int i = 0; i < players.Count; i++)
			{
				Player val = players[i];
				if (!((Object)(object)val == (Object)null))
				{
					if (IsLocal(val))
					{
						HighlightPool.Meshes.Remove(((Il2CppObjectBase)val).Pointer);
						continue;
					}
					_meshPresent.Add(((Il2CppObjectBase)val).Pointer);
					HighlightPool.Meshes.Recolor(((Il2CppObjectBase)val).Pointer, MeshColor(val));
				}
			}
			HighlightPool.Meshes.Keep(_meshPresent);
		}
	}

	private static Color CapsuleColor(Player player)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Config.CapsuleEspRank)
		{
			try
			{
				return player.GetRankColor();
			}
			catch
			{
			}
		}
		return ColorScheme.ParseColor(Config.TextColor);
	}

	private static bool IsLocal(Player player)
	{
		try
		{
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			return (Object)(object)field_Internal_Static_VRCPlayer_ != (Object)null && (Object)(object)field_Internal_Static_VRCPlayer_._player != (Object)null && ((Il2CppObjectBase)player).Pointer == ((Il2CppObjectBase)field_Internal_Static_VRCPlayer_._player).Pointer;
		}
		catch
		{
			return false;
		}
	}

	private static Renderer Capsule(Player player)
	{
		Transform val = (((Object)(object)player != (Object)null) ? ((Component)player).gameObject.transform.Find("SelectRegion") : null);
		if (!((Object)(object)val != (Object)null))
		{
			return null;
		}
		return ((Component)val).GetComponent<Renderer>();
	}

	public static void HighlightCapsule(Player player, bool enabled)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Renderer val = Capsule(player);
			if (!((Object)(object)val == (Object)null))
			{
				if (enabled && !IsLocal(player))
				{
					HighlightPool.Capsules.Set(((Il2CppObjectBase)player).Pointer, new Renderer[1] { val }, val, CapsuleColor(player));
				}
				else
				{
					HighlightPool.Capsules.Remove(((Il2CppObjectBase)player).Pointer);
					DisableHighlight(val);
				}
			}
		}
		catch
		{
		}
	}

	public static void RefreshCapsules()
	{
		PlayerManager val = PlayerManager.Method_Private_Static_get_PlayerManager_0();
		RefreshCapsules((val != null) ? val.field_Private_List_1_Player_0 : null);
	}

	public static void RefreshCapsules(List<Player> players)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.CapsuleEsp)
		{
			HighlightPool.Capsules.Clear();
		}
		else
		{
			if (players == null)
			{
				return;
			}
			_present.Clear();
			for (int i = 0; i < players.Count; i++)
			{
				Player val = players[i];
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				if (IsLocal(val))
				{
					HighlightPool.Capsules.Remove(((Il2CppObjectBase)val).Pointer);
					continue;
				}
				_present.Add(((Il2CppObjectBase)val).Pointer);
				if (HighlightPool.Capsules.Has(((Il2CppObjectBase)val).Pointer))
				{
					HighlightPool.Capsules.Recolor(((Il2CppObjectBase)val).Pointer, CapsuleColor(val));
					continue;
				}
				Renderer val2 = null;
				try
				{
					val2 = Capsule(val);
				}
				catch
				{
				}
				if ((Object)(object)val2 != (Object)null)
				{
					HighlightPool.Capsules.Set(((Il2CppObjectBase)val).Pointer, new Renderer[1] { val2 }, val2, CapsuleColor(val));
				}
			}
			HighlightPool.Capsules.Keep(_present);
		}
	}

	private static bool Present(Renderer r)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!r.enabled || r.forceRenderingOff)
		{
			return false;
		}
		GameObject gameObject = ((Component)r).gameObject;
		if (gameObject.activeInHierarchy)
		{
			Scene scene = gameObject.scene;
			if (scene.IsValid())
			{
				if ((int)r.shadowCastingMode == 3)
				{
					return false;
				}
				Bounds bounds = r.bounds;
				return bounds.max.y >= _respawnY;
			}
		}
		return false;
	}

	private static void ReadRespawnHeight()
	{
		_respawnY = float.NegativeInfinity;
		try
		{
			VRC_SceneDescriptor instance = VRC_SceneDescriptor.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				_respawnY = instance.RespawnHeightY;
			}
		}
		catch
		{
		}
	}

	private static List<Renderer> PickupRenderers()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (Time.unscaledTime >= _nextPickupRescan && _pickupRenderers != null)
		{
			_nextPickupRescan = Time.unscaledTime + 10f;
			try
			{
				WorldUtils.AllPickups = WorldUtils.FindAllPickups();
			}
			catch
			{
			}
		}
		if (_pickupRenderers != null && _pickupSource == WorldUtils.AllPickups)
		{
			return _pickupRenderers;
		}
		_nextPickupRescan = Time.unscaledTime + 10f;
		List<Renderer> list = new List<Renderer>();
		try
		{
			foreach (GameObject allPickup in WorldUtils.AllPickups)
			{
				if ((Object)(object)allPickup == (Object)null)
				{
					continue;
				}
				Scene scene = allPickup.scene;
				if (!scene.IsValid() || ((Object)allPickup).name == "AvatarDebugConsole" || ((Object)allPickup).name == "ViewFinder" || ((Object)allPickup).name == "PhotoCamera" || ((Object)allPickup).name == "DebugPanel")
				{
					continue;
				}
				foreach (Renderer componentsInChild in allPickup.GetComponentsInChildren<Renderer>())
				{
					if ((Object)(object)componentsInChild != (Object)null)
					{
						list.Add(componentsInChild);
					}
				}
			}
		}
		catch
		{
		}
		_pickupSource = WorldUtils.AllPickups;
		return _pickupRenderers = list;
	}

	private static List<Renderer> TriggerRenderers()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (_triggerRenderers != null && _triggerSource == WorldUtils.Triggers && _udonSource == WorldUtils.UdonBehaviours)
		{
			return _triggerRenderers;
		}
		List<Renderer> list = new List<Renderer>();
		try
		{
			Scene scene;
			foreach (VRC_Trigger trigger in WorldUtils.Triggers)
			{
				VRC_Trigger val = trigger;
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				scene = ((Component)val).gameObject.scene;
				if (!scene.IsValid())
				{
					continue;
				}
				foreach (Renderer componentsInChild in ((Component)val).gameObject.GetComponentsInChildren<Renderer>(true))
				{
					if ((Object)(object)componentsInChild != (Object)null)
					{
						list.Add(componentsInChild);
					}
				}
			}
			foreach (UdonBehaviour udonBehaviour in WorldUtils.UdonBehaviours)
			{
				if ((Object)(object)udonBehaviour == (Object)null)
				{
					continue;
				}
				scene = ((Component)udonBehaviour).gameObject.scene;
				if (!scene.IsValid())
				{
					continue;
				}
				string name = ((Object)((Component)udonBehaviour).gameObject).name;
				if (name.IndexOf("button", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("trigger", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				foreach (Renderer componentsInChild2 in ((Component)udonBehaviour).gameObject.GetComponentsInChildren<Renderer>(true))
				{
					if ((Object)(object)componentsInChild2 != (Object)null)
					{
						list.Add(componentsInChild2);
					}
				}
			}
		}
		catch
		{
		}
		_triggerSource = WorldUtils.Triggers;
		_udonSource = WorldUtils.UdonBehaviours;
		return _triggerRenderers = list;
	}

	private static void Apply(List<Renderer> renderers, bool enabled)
	{
		if (enabled)
		{
			ReadRespawnHeight();
		}
		for (int num = renderers.Count - 1; num >= 0; num--)
		{
			Renderer val = renderers[num];
			if ((Object)(object)val == (Object)null)
			{
				_lit.Remove(((Il2CppObjectBase)val).Pointer);
				renderers.RemoveAt(num);
			}
			else
			{
				bool flag = false;
				if (enabled)
				{
					try
					{
						flag = Present(val);
					}
					catch
					{
					}
				}
				_lit.TryGetValue(((Il2CppObjectBase)val).Pointer, out var value);
				if (flag)
				{
					EnableHighlight(val);
				}
				else if (value || !enabled)
				{
					DisableHighlight(val);
				}
				if (flag)
				{
					_lit[((Il2CppObjectBase)val).Pointer] = true;
				}
				else
				{
					_lit.Remove(((Il2CppObjectBase)val).Pointer);
				}
			}
		}
	}

	public static void HighlightTriggers(bool enabled)
	{
		BlackBox.Enter("TriggersEsp");
		try
		{
			Apply(TriggerRenderers(), enabled);
		}
		catch
		{
		}
		finally
		{
			BlackBox.Exit();
		}
	}

	public static void HighlightPickups(bool enabled)
	{
		BlackBox.Enter("PickupsEsp");
		try
		{
			Apply(PickupRenderers(), enabled);
		}
		catch
		{
		}
		finally
		{
			BlackBox.Exit();
		}
	}
}
