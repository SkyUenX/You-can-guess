using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppVRC.Core;
using Il2CppVRC.SDKBase;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Extensions;

internal static class PlayerUser
{
	private const BindingFlags Inst = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly PropertyInfo LegacyApiUserProp = typeof(Player).GetProperty("field_Private_APIUser_0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly PropertyInfo IUserProp = typeof(Player).GetProperty("field_Private_IUser_0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly Dictionary<string, APIUser> Fetched = new Dictionary<string, APIUser>();

	private static readonly Dictionary<string, APIUser> Placeholders = new Dictionary<string, APIUser>();

	private static readonly HashSet<string> Pending = new HashSet<string>();

	private static readonly Dictionary<Type, PropertyInfo[]> StringProps = new Dictionary<Type, PropertyInfo[]>();

	private static readonly Dictionary<int, string> _ids = new Dictionary<int, string>();

	public static APIUser Get(Player p)
	{
		if ((Object)(object)p == (Object)null)
		{
			return null;
		}
		if (LegacyApiUserProp != null)
		{
			try
			{
				object? value = LegacyApiUserProp.GetValue(p);
				return (APIUser)((value is APIUser) ? value : null);
			}
			catch
			{
				return null;
			}
		}
		VRCPlayerApi val = null;
		try
		{
			val = p.Method_Public_get_VRCPlayerApi_0();
		}
		catch
		{
		}
		try
		{
			if (val != null && val.isLocal)
			{
				APIUser currentUser = APIUser.CurrentUser;
				if (currentUser != null)
				{
					return currentUser;
				}
			}
		}
		catch
		{
		}
		int num = -1;
		try
		{
			if (val != null)
			{
				num = val.playerId;
			}
		}
		catch
		{
		}
		if (num < 0 || !_ids.TryGetValue(num, out var value2))
		{
			object obj5 = null;
			try
			{
				obj5 = IUserProp?.GetValue(p);
			}
			catch
			{
			}
			Il2CppObjectBase val2 = (Il2CppObjectBase)((obj5 is Il2CppObjectBase) ? obj5 : null);
			if (val2 != null)
			{
				try
				{
					APIUser val3 = val2.TryCast<APIUser>();
					if (val3 != null)
					{
						return val3;
					}
				}
				catch
				{
				}
			}
			value2 = ExtractUserId(obj5);
			if (!string.IsNullOrEmpty(value2) && num >= 0)
			{
				_ids[num] = value2;
			}
		}
		if (string.IsNullOrEmpty(value2))
		{
			return null;
		}
		if (Fetched.TryGetValue(value2, out var value3) && value3 != null)
		{
			return value3;
		}
		RequestFetch(value2);
		return Placeholder(value2, val);
	}

	public static bool IsPlaceholder(APIUser u)
	{
		if (u == null)
		{
			return false;
		}
		try
		{
			APIUser value;
			return ((ApiModel)u).id != null && Placeholders.TryGetValue(((ApiModel)u).id, out value) && value == u;
		}
		catch
		{
			return false;
		}
	}

	public static void OnSceneLoaded()
	{
		Placeholders.Clear();
		Pending.Clear();
		_ids.Clear();
		if (Fetched.Count > 1024)
		{
			Fetched.Clear();
		}
	}

	private static APIUser Placeholder(string id, VRCPlayerApi api)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		if (!Placeholders.TryGetValue(id, out var value) || value == null)
		{
			try
			{
				value = new APIUser();
				((ApiModel)value).id = id;
				Placeholders[id] = value;
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[Karma] PlayerUser: could not create placeholder APIUser: " + ex.Message);
				return null;
			}
		}
		try
		{
			string text = ((api != null) ? api.displayName : null);
			if (!string.IsNullOrEmpty(text) && value.displayName != text)
			{
				value.displayName = text;
			}
		}
		catch
		{
		}
		return value;
	}

	private static void RequestFetch(string id)
	{
		if (!Pending.Add(id))
		{
			return;
		}
		try
		{
			APIUser.FetchUser(id, Action<APIUser>.op_Implicit((Action<APIUser>)((APIUser u) =>
			{
				try
				{
					if (u != null && !string.IsNullOrEmpty(((ApiModel)u).id))
					{
						Fetched[((ApiModel)u).id] = u;
						Placeholders.Remove(((ApiModel)u).id);
					}
				}
				catch
				{
				}
			})), Action<string>.op_Implicit((Action<string>)((string _) =>
			{
			})));
		}
		catch
		{
			Pending.Remove(id);
		}
	}

	private static string ExtractUserId(object iuser)
	{
		if (iuser == null)
		{
			return null;
		}
		try
		{
			Type type = iuser.GetType();
			PropertyInfo[] properties;
			if (!StringProps.TryGetValue(type, out var value))
			{
				List<PropertyInfo> list = new List<PropertyInfo>();
				properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (propertyInfo.PropertyType == typeof(string) && propertyInfo.GetIndexParameters().Length == 0 && propertyInfo.CanRead)
					{
						list.Add(propertyInfo);
					}
				}
				value = list.ToArray();
				StringProps[type] = value;
			}
			properties = value;
			foreach (PropertyInfo propertyInfo2 in properties)
			{
				try
				{
					if (propertyInfo2.GetValue(iuser) is string text && text.StartsWith("usr_", StringComparison.Ordinal))
					{
						return text;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
