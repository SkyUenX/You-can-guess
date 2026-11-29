using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppVRC.Core;
using Karma.Console;
using Karma.Core;
using Karma.Extensions;
using Karma.Menus;
using UnityEngine;
using VRC;

namespace Karma.Patches;

internal static class AvatarSanitizer
{
	private readonly struct Priority
	{
		private sealed class IsActiveDepthNumChildrenRelationalComparer : IComparer<Priority>
		{
			public int Compare(Priority x, Priority y)
			{
				int num = -x.IsActive.CompareTo(y.IsActive);
				if (num == 0)
				{
					return x.Value.CompareTo(y.Value);
				}
				return num;
			}
		}

		public readonly GameObject GameObject;

		public readonly bool IsActive;

		public readonly bool IsActiveInHierarchy;

		public readonly int NumChildren;

		public readonly int Depth;

		public int Value => Depth + NumChildren;

		public static IComparer<Priority> IsActiveDepthNumChildrenComparer { get; } = new IsActiveDepthNumChildrenRelationalComparer();

		public Priority(GameObject Object, int depth, bool parentActive, bool enforceActive = false)
		{
			GameObject = Object;
			Depth = depth;
			IsActive = Object.activeSelf | enforceActive;
			IsActiveInHierarchy = IsActive & parentActive;
			NumChildren = Object.transform.childCount;
		}
	}

	public static List<string> BlacklistedID = new List<string> { "avtr_c1cf01bc-516d-4cd3-8bcf-f3c748761667" };

	public static List<string> BlacklistedNames = new List<string>
	{
		"fullsphere", "sphere", "cube", "cylinder", "crash", "nigga", "clap", "bluescreen", "blue screen", "crasher",
		"gpu", "bpu", "cpu", "malformed", "nigger", "nibba", "infinity", "nan", "blokk", "regards"
	};

	private static readonly PriorityQueue<Priority> OurQueue = new PriorityQueue<Priority>(Priority.IsActiveDepthNumChildrenComparer);

	private static readonly HashSet<IntPtr> _cleaned = new HashSet<IntPtr>();

	public static bool AnyProtection
	{
		get
		{
			if (!Config.AvatarBlacklist && !Config.DestroyNaNObjects && !Config.AudioSourcesLimiter && !Config.AntiGlobalSound && !Config.RemoveAudioMixers && !Config.AnimatorsLimiter && !Config.ClothesLimiter && !Config.RenderersLimiter && !Config.AntiShaderCrash && !Config.AntiMeshCrash && !Config.PolygonsLimiter && !Config.AntiMaterialCrash && !Config.CollidersLimiter && !Config.RigidBodiesLimiter && !Config.ParticleSystemsLimiter && !Config.AntiParticleCrash)
			{
				return Config.LightsLimiter;
			}
			return true;
		}
	}

	public static void OnAvatarChanged(Player player, GameObject avatar)
	{
		if ((Object)(object)player == (Object)null || (Object)(object)avatar == (Object)null || !AnyProtection)
		{
			return;
		}
		try
		{
			if (player.Method_Public_get_VRCPlayerApi_0() == null || player.Method_Public_get_VRCPlayerApi_0().isLocal)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		if (_cleaned.Add(((Il2CppObjectBase)avatar).Pointer))
		{
			if (_cleaned.Count > 2000)
			{
				_cleaned.Clear();
			}
			VRCAvatarManager val = null;
			try
			{
				val = player._vrcplayer.Method_Public_get_VRCAvatarManager_0();
			}
			catch
			{
			}
			if (!((Object)(object)val == (Object)null))
			{
				Event(val, avatar);
			}
		}
	}

	private static string AvatarId(VRCAvatarManager manager)
	{
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = manager.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null)
			{
				return ((ApiModel)field_Private_ApiAvatar_).id;
			}
		}
		catch
		{
		}
		return null;
	}

	private static string AvatarName(VRCAvatarManager manager)
	{
		try
		{
			ApiAvatar field_Private_ApiAvatar_ = manager.field_Private_ApiAvatar_0;
			if (field_Private_ApiAvatar_ != null && ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name != null)
			{
				return ((ApiContentModel<ApiAvatar>)(object)field_Private_ApiAvatar_).name;
			}
		}
		catch
		{
		}
		return "";
	}

	public static void Event(VRCAvatarManager Manager, GameObject Object)
	{
		try
		{
			Player player = Manager.GetPlayer();
			string avatarId = AvatarId(Manager);
			int TotalDestroyed;
			int CheckedAudioSources;
			int CheckedAnimators;
			int CheckedClothes;
			int CheckedRenderers;
			int CheckedColliders;
			int CheckedRigidBodies;
			int CheckedParticleSystems;
			int CheckedLights;
			int CheckedTransform;
			Animator Animator;
			if (avatarId == null || !AvatarWhitelist.AllAvatars.Any((Types.Avatar Avi) => Avi.id == avatarId))
			{
				if (Config.AvatarBlacklist && avatarId != null && AvatarBlacklist.AllAvatars.Any((Types.Avatar Avi) => Avi.id == avatarId))
				{
					((Component)Manager).gameObject.SetActive(false);
					Object.DestroyImmediate((Object)(object)Object);
					VRConsole.Log("Destroyed " + Global.Colorize(player.GetDisplayName()) + "'s avatar because it's blacklisted.", VRConsole.Type.Blacklist);
					Logger.Log("Destroyed " + player.GetDisplayName() + "'s avatar because it's blacklisted.", Logger.Type.Blacklist);
				}
				if (avatarId != null && (BlacklistedNames.Contains(AvatarName(Manager).ToLower()) || BlacklistedID.Contains(avatarId)))
				{
					((Component)Manager).gameObject.SetActive(false);
					Object.DestroyImmediate((Object)(object)Object);
					VRConsole.Log("Destroyed " + Global.Colorize(player.GetDisplayName()) + "'s avatar because it was detected as a " + Global.Colorize("crasher") + ".", VRConsole.Type.Crasher);
					Logger.Log("Destroyed " + player.GetDisplayName() + "'s avatar because it was detected as a crasher.", Logger.Type.Crasher);
				}
				if (!((Object)(object)Object != (Object)null))
				{
					return;
				}
				Stopwatch stopwatch = Stopwatch.StartNew();
				TotalDestroyed = 0;
				CheckedAudioSources = 0;
				CheckedAnimators = 0;
				CheckedClothes = 0;
				CheckedRenderers = 0;
				CheckedColliders = 0;
				CheckedRigidBodies = 0;
				CheckedParticleSystems = 0;
				CheckedLights = 0;
				CheckedTransform = 0;
				Animator = Object.GetComponent<Animator>();
				ProcessObject(new Priority(Object, 0, parentActive: true));
				while (OurQueue.Count > 0)
				{
					ProcessObject(OurQueue.Dequeue());
				}
				stopwatch.Stop();
				if (TotalDestroyed == 0)
				{
					return;
				}
				VRConsole.Log("Destroyed " + Global.Colorize(TotalDestroyed.ToString()) + " objects on " + Global.Colorize(player.GetDisplayName()) + "'s avatar in " + Global.Colorize(stopwatch.Elapsed.Milliseconds + " ms") + ".", VRConsole.Type.OnAvatarInstantiate);
				Logger.Log(string.Format("Destroyed {0} objects on {1}'s avatar in {2}.", TotalDestroyed, player.GetDisplayName(), stopwatch.Elapsed.Milliseconds + " ms"), Logger.Type.OnAvatarInstantiate);
				if (TotalDestroyed <= 1000 || !Config.CrasherLogs)
				{
					if (TotalDestroyed > 2500 && Config.CrasherLogs)
					{
						VRConsole.Log(Global.Colorize(player.GetDisplayName()) + " crashed the room.", VRConsole.Type.Crasher);
						Logger.Log(player.GetDisplayName() + " crashed the room.", Logger.Type.Crasher);
					}
				}
				else
				{
					VRConsole.Log("Suspicion on " + Global.Colorize(player.GetDisplayName()) + ", might be a crasher or could be a very heavy avatar.", VRConsole.Type.Crasher);
					Logger.Log("Suspicion on " + player.GetDisplayName() + ", might be a crasher or could be a very heavy avatar.", Logger.Type.Crasher);
				}
			}
			else
			{
				VRConsole.Log("Not cleaning " + Global.Colorize(player.GetDisplayName()) + "'s avatar because it's whitelisted.", VRConsole.Type.OnAvatarInstantiate);
				Logger.Log("Not cleaning " + player.GetDisplayName() + "'s avatar because it's whitelisted.", Logger.Type.OnAvatarInstantiate);
			}
			void ProcessObject(Priority priority)
			{
				GameObject gameObject = priority.GameObject;
				if (!((Object)(object)gameObject == (Object)null))
				{
					Animator val = Animator;
					if (((Object)(object)val != (Object)null && val.IsBoneTransform(gameObject.transform)) || CheckedTransform++ < 5000)
					{
						if (priority.Depth < 50)
						{
							foreach (Component component in gameObject.GetComponents<Component>())
							{
								try
								{
									if (!((Object)(object)component == (Object)null))
									{
										if (Config.DestroyNaNObjects)
										{
											CheckPosition(component.gameObject, ref TotalDestroyed);
										}
										if (Config.AudioSourcesLimiter || Config.AntiGlobalSound || Config.RemoveAudioMixers)
										{
											((Il2CppObjectBase)component).TryCast<AudioSource>()?.Clean(ref CheckedAudioSources, ref TotalDestroyed);
										}
										if (Config.AnimatorsLimiter)
										{
											((Il2CppObjectBase)component).TryCast<Animator>()?.Clean(ref CheckedAnimators, ref TotalDestroyed);
										}
										if (Config.ClothesLimiter)
										{
											((Il2CppObjectBase)component).TryCast<Cloth>()?.Clean(ref CheckedClothes, ref TotalDestroyed);
										}
										if (Config.RenderersLimiter || Config.AntiShaderCrash || Config.AntiMeshCrash || Config.PolygonsLimiter || Config.AntiMaterialCrash)
										{
											((Il2CppObjectBase)component).TryCast<Renderer>()?.Clean(ref CheckedRenderers, ref TotalDestroyed);
										}
										if (Config.CollidersLimiter)
										{
											((Il2CppObjectBase)component).TryCast<Collider>()?.Clean(ref CheckedColliders, ref TotalDestroyed);
										}
										if (Config.RigidBodiesLimiter)
										{
											((Il2CppObjectBase)component).TryCast<Rigidbody>()?.Clean(ref CheckedRigidBodies, ref TotalDestroyed);
										}
										if (Config.ParticleSystemsLimiter || Config.AntiParticleCrash)
										{
											((Il2CppObjectBase)component).TryCast<ParticleSystem>()?.Clean(ref CheckedParticleSystems, ref TotalDestroyed);
										}
										if (Config.LightsLimiter)
										{
											((Il2CppObjectBase)component).TryCast<Light>()?.Clean(ref CheckedLights, ref TotalDestroyed);
										}
									}
								}
								catch
								{
								}
							}
							Transform transform = gameObject.transform;
							for (int i = 0; i < transform.childCount; i++)
							{
								OurQueue.Enqueue(new Priority(((Component)transform.GetChild(i)).gameObject, priority.Depth + 1, priority.IsActiveInHierarchy));
							}
						}
						else
						{
							Object.DestroyImmediate((Object)(object)gameObject);
							TotalDestroyed++;
						}
					}
					else
					{
						Object.DestroyImmediate((Object)(object)gameObject);
						TotalDestroyed++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void CheckPosition(GameObject Object, ref int TotalDestroyed)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!(Object.transform.position == Vector3.negativeInfinity) && !(Object.transform.position == Vector3.positiveInfinity))
			{
				if (!(Object.transform.position.x <= 999999f) || !(Object.transform.position.y <= 999999f) || !(Object.transform.position.z <= 999999f))
				{
					TotalDestroyed++;
					Object.DestroyImmediate((Object)(object)Object);
				}
				if (!(Object.transform.position.x >= -999999f) || !(Object.transform.position.y >= -999999f) || Object.transform.position.z < -999999f)
				{
					TotalDestroyed++;
					Object.DestroyImmediate((Object)(object)Object);
				}
				if (!(Object.transform.rotation.x <= 999999f) || Object.transform.rotation.y > 999999f || !(Object.transform.rotation.z <= 999999f) || !(Object.transform.rotation.w <= 999999f))
				{
					TotalDestroyed++;
					Object.DestroyImmediate((Object)(object)Object);
				}
				if (Object.transform.rotation.x < -999999f || !(Object.transform.rotation.y >= -999999f) || Object.transform.rotation.z < -999999f || !(Object.transform.rotation.w >= -999999f))
				{
					TotalDestroyed++;
					Object.DestroyImmediate((Object)(object)Object);
				}
				if (!(Object.transform.localScale.x <= 9999f) || Object.transform.localScale.y > 9999f || Object.transform.localScale.z > 9999f)
				{
					TotalDestroyed++;
					Object.DestroyImmediate((Object)(object)Object);
				}
				if (Object.transform.localScale.x < -9999f || !(Object.transform.localScale.y >= -9999f) || !(Object.transform.localScale.z >= -9999f))
				{
					TotalDestroyed++;
					Object.DestroyImmediate((Object)(object)Object);
				}
			}
			else
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Object);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this AudioSource Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.AudioSourcesLimiter && CheckedCount > Config.MaxAudioSources)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (Config.AntiGlobalSound)
			{
				ONSPAudioSource component = ((Component)Component).gameObject.GetComponent<ONSPAudioSource>();
				if ((Object)(object)component != (Object)null)
				{
					component.volumetricRadius = Mathf.Min(component.volumetricRadius, 10f);
					component.far = Mathf.Min(component.far, 10f);
					component.near = Mathf.Min(component.near, 1f);
					component.gain = Mathf.Min(component.gain, 1f);
					component.enableSpatialization = true;
				}
				Component.volume = Mathf.Max(Component.volume, 1f);
				Component.maxDistance = Mathf.Max(Component.maxDistance, 10f);
				Component.minDistance = Mathf.Max(Component.minDistance, 1f);
				Component.spatialBlend = 1f;
			}
			if (Config.RemoveAudioMixers)
			{
				Component.outputAudioMixerGroup = null;
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()) || BlacklistedNames.Contains(((Object)Component.clip).name.ToLower()))
			{
				Component.clip = null;
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this Animator Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.AnimatorsLimiter && CheckedCount > Config.MaxAnimators)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this Collider Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.CollidersLimiter && CheckedCount > Config.MaxColliders)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this Renderer Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		try
		{
			CheckedCount++;
			if (Config.RenderersLimiter && CheckedCount > Config.MaxRenderers)
			{
				TotalDestroyed++;
				goto IL_01d2;
			}
			if (Config.AntiMaterialCrash && ((Il2CppArrayBase<Material>)(object)Component.materials).Count > 50)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (!Config.AntiMeshCrash)
			{
				goto IL_0095;
			}
			SkinnedMeshRenderer val = ((Il2CppObjectBase)Component).TryCast<SkinnedMeshRenderer>();
			MeshFilter component = ((Component)Component).gameObject.GetComponent<MeshFilter>();
			object obj;
			if ((Object)(object)val == (Object)null)
			{
				obj = null;
			}
			else
			{
				obj = val.sharedMesh;
				if (obj != null)
				{
					goto IL_013f;
				}
			}
			obj = (((Object)(object)component != (Object)null) ? component.sharedMesh : null);
			goto IL_013f;
			IL_017d:
			if (!Config.PolygonsLimiter)
			{
				goto IL_00e7;
			}
			SkinnedMeshRenderer val2 = ((Il2CppObjectBase)Component).TryCast<SkinnedMeshRenderer>();
			MeshFilter component2 = ((Component)Component).gameObject.GetComponent<MeshFilter>();
			object obj2;
			if ((Object)(object)val2 == (Object)null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = val2.sharedMesh;
				if (obj2 != null)
				{
					goto IL_0114;
				}
			}
			obj2 = (((Object)(object)component2 != (Object)null) ? component2.sharedMesh : null);
			goto IL_0114;
			IL_0095:
			if (!Config.AntiShaderCrash || (!BlacklistedNames.Contains(((Object)Component.material.shader).name.ToLower()) && !BlacklistedNames.Contains(((Object)Component.material).name.ToLower())))
			{
				goto IL_017d;
			}
			goto IL_01d2;
			IL_0114:
			Mesh val3 = (Mesh)obj2;
			if ((Object)(object)val3 != (Object)null && CountMeshPolygons(val3) > Config.MaxPolygons)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			goto IL_00e7;
			IL_00e7:
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			return;
			IL_01d2:
			TotalDestroyed++;
			Object.DestroyImmediate((Object)(object)Component);
			goto IL_017d;
			IL_013f:
			Mesh val4 = (Mesh)obj;
			if ((Object)(object)val4 != (Object)null && BlacklistedNames.Contains(((Object)val4).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			goto IL_0095;
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this Rigidbody Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.RigidBodiesLimiter && CheckedCount > Config.MaxRigidBodies)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this ParticleSystem Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.ParticleSystemsLimiter && CheckedCount > Config.MaxParticleSystems)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (Config.AntiParticleCrash && (Component.maxParticles > 5000 || Component.collision.maxCollisionShapes > 256 || Component.maxParticles == 0))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this Cloth Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.ClothesLimiter && CheckedCount > Config.MaxClothes)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	public static void Clean(this Light Component, ref int CheckedCount, ref int TotalDestroyed)
	{
		try
		{
			CheckedCount++;
			if (Config.LightsLimiter && CheckedCount > Config.MaxLights)
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
			if (BlacklistedNames.Contains(((Object)((Component)Component).gameObject).name.ToLower()))
			{
				TotalDestroyed++;
				Object.DestroyImmediate((Object)(object)Component);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
	}

	private static int CountMeshPolygons(Mesh Mesh)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		int num = 0;
		for (int i = 0; i < Mesh.subMeshCount; i++)
		{
			uint num2 = Mesh.GetIndexCount(i);
			switch ((int)Mesh.GetTopology(i))
			{
			case 3:
				num2 /= 2;
				break;
			case 2:
				num2 /= 4;
				break;
			case 0:
				num2 /= 3;
				break;
			}
			num += (int)num2;
		}
		return num;
	}
}
