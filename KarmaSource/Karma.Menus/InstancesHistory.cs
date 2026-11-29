using System.Collections;
using System.Collections.Generic;
using System.IO;
using Il2Cpp;
using Il2CppTMPro;
using Il2CppVRC.SDKBase;
using Karma.Api;
using Karma.Core;
using Karma.Extensions;
using MelonLoader;
using Newtonsoft.Json;
using UnityEngine;

namespace Karma.Menus;

internal class InstancesHistory
{
	public static MenuPage Page;

	public static ButtonCategory Instances;

	public static List<Types.World> AllInstances = new List<Types.World>();

	public static bool Loaded = false;

	public static void Initialize()
	{
		if (JsonConvert.DeserializeObject<List<Types.World>>(File.ReadAllText(Files.InstancesFile)) != null)
		{
			AllInstances = JsonConvert.DeserializeObject<List<Types.World>>(File.ReadAllText(Files.InstancesFile));
		}
		Page = new MenuPage("Instances history");
		Instances = Page.AddCategory("");
		Refresh();
		Loaded = true;
	}

	public static void Refresh()
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		Page.Categories.Remove(Instances);
		foreach (SingleButton single in Instances.Singles)
		{
			Object.Destroy((Object)(object)single.GameObject);
		}
		Instances.Singles.Clear();
		foreach (Types.World Instance in AllInstances)
		{
			string text = Instance.id.Split(':')[1];
			if (text.Contains("~"))
			{
				text = text.Split('~')[0];
			}
			((TMP_Text)Instances.AddSingleButton(Instance.name + ":" + text, () =>
			{
				Networking.GoToRoom(Instance.id);
			}, "Press to go to " + Instance.name + ":" + text).ButtonText).transform.localPosition = new Vector3(0f, -35f, 0f);
		}
		Page.Categories.Add(Instances);
	}

	public static void OnLoaded()
	{
		if (Loaded)
		{
			MelonCoroutines.Start(WaitForRoom());
		}
		static IEnumerator WaitForRoom()
		{
			while (!Object.op_Implicit((Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0))
			{
				yield return null;
			}
			if (AllInstances.Count > 31)
			{
				AllInstances.RemoveAt(AllInstances.Count - 1);
			}
			Types.World item = new Types.World
			{
				name = WorldUtils.GetWorldName(),
				id = WorldUtils.GetInstanceId()
			};
			AllInstances.Insert(0, item);
			File.WriteAllText(Files.InstancesFile, JsonConvert.SerializeObject(AllInstances, Formatting.Indented));
			Refresh();
		}
	}
}
