using System;
using Il2CppPhoton.Client;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Karma.Core;
using Karma.Extensions;
using Newtonsoft.Json;

namespace Karma.Patches;

internal class SendOperationPatch
{
	public static bool Event(byte __0, Dictionary<byte, Object> __1, SendOptions __2)
	{
		try
		{
			if (Config.Logger && Config.SendOperationLogs)
			{
				Logger.Log($"\n[SendOperation {__0}]\nData: [{JsonConvert.SerializeObject(Global.FromIl2Cpp<object>((Object)(object)__1), Formatting.Indented)}]", Logger.Type.SendOperation);
			}
		}
		catch (Exception ex)
		{
			if (Config.Debug)
			{
				Logger.Log(ex.ToString(), Logger.Type.Error);
			}
		}
		return true;
	}
}
