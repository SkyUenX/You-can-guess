using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Karma.Core;
using Karma.Extensions;
using UnityEngine;
using VRC;

namespace Karma.Modules;

internal class AvatarDistanceHider
{
	public static void Update()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.AvatarsDistance)
		{
			return;
		}
		VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
		if ((Object)(object)field_Internal_Static_VRCPlayer_ == (Object)null)
		{
			return;
		}
		Transform transform = ((Component)field_Internal_Static_VRCPlayer_).transform;
		if ((Object)(object)transform == (Object)null)
		{
			return;
		}
		Vector3 position = transform.position;
		float num = Mathf.Max(2f, Config.AvatarDistanceMeters);
		float num2 = Mathf.Max(1f, num - 2f);
		float num3 = num * num;
		float num4 = num2 * num2;
		PlayerManager val = PlayerManager.Method_Private_Static_get_PlayerManager_0();
		if (val == null)
		{
			return;
		}
		List<Player> field_Private_List_1_Player_ = val.field_Private_List_1_Player_0;
		if (field_Private_List_1_Player_ == null)
		{
			return;
		}
		Enumerator<Player> enumerator = field_Private_List_1_Player_.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Player current = enumerator.Current;
			if ((Object)(object)current == (Object)null || (Object)(object)current == (Object)(object)field_Internal_Static_VRCPlayer_)
			{
				continue;
			}
			Transform transform2 = ((Component)current).transform;
			if ((Object)(object)transform2 == (Object)null)
			{
				continue;
			}
			VRCAvatarManager avatarManager = current.GetAvatarManager();
			GameObject val2 = (((Object)(object)avatarManager != (Object)null) ? ((Component)avatarManager).gameObject : null);
			if (!((Object)(object)val2 == (Object)null))
			{
				Vector3 val3 = position - transform2.position;
				float sqrMagnitude = val3.sqrMagnitude;
				bool activeSelf = val2.activeSelf;
				if (activeSelf && sqrMagnitude > num3)
				{
					val2.SetActive(false);
				}
				else if (!activeSelf && sqrMagnitude <= num4)
				{
					val2.SetActive(true);
				}
			}
		}
	}
}
