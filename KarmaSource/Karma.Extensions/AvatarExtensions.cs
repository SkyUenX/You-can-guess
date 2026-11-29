using System;
using System.Reflection;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppVRC.Core;
using Karma.Compat;
using Karma.Console;
using MelonLoader;
using UnityEngine;
using VRC;

namespace Karma.Extensions;

internal static class AvatarExtensions
{
	private static MethodInfo _fetch;

	private static MethodInfo _change;

	private static bool _fetchLooked;

	private static bool _changeLooked;

	public static string GetId(this ApiAvatar apiAvatar)
	{
		return ((ApiModel)apiAvatar).id;
	}

	public static string GetAuthorId(this ApiAvatar apiAvatar)
	{
		return ((ApiContentModel<ApiAvatar>)(object)apiAvatar).authorId;
	}

	public static string GetAuthorName(this ApiAvatar apiAvatar)
	{
		return ((ApiContentModel<ApiAvatar>)(object)apiAvatar).authorName;
	}

	public static void ChangeAvatar(string avatarId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(avatarId))
		{
			return;
		}
		try
		{
			ApiAvatar avatar = new ApiAvatar
			{
				id = avatarId
			};
			MethodInfo methodInfo = FetchMethod();
			if (methodInfo == null)
			{
				MelonLogger.Warning("[Karma] avatar switch: no API fetch method found");
				Wear(avatar);
				return;
			}
			Action<ApiContainer> val = DelegateSupport.ConvertDelegate<Action<ApiContainer>>((Delegate)(Action<ApiContainer>)((ApiContainer c) =>
			{
				ApiAvatar val3 = null;
				try
				{
					object obj2;
					if (c == null)
					{
						obj2 = null;
					}
					else
					{
						ApiModel model = c.Model;
						obj2 = ((model != null) ? ((Il2CppObjectBase)model).TryCast<ApiAvatar>() : null);
					}
					val3 = (ApiAvatar)obj2;
				}
				catch
				{
				}
				if (val3 == null || string.IsNullOrEmpty(((ApiContentModel<ApiAvatar>)(object)val3).assetUrl))
				{
					val3 = avatar;
				}
				if (string.IsNullOrEmpty(((ApiContentModel<ApiAvatar>)(object)val3).assetUrl))
				{
					Say("couldn't load " + avatarId + " (no asset for this platform)");
				}
				else
				{
					Wear(val3);
				}
			}));
			Action<ApiContainer> val2 = DelegateSupport.ConvertDelegate<Action<ApiContainer>>((Delegate)(Action<ApiContainer>)((ApiContainer c) =>
			{
				string text = null;
				try
				{
					text = ((c != null) ? c.Error : null);
				}
				catch
				{
				}
				Say("couldn't fetch " + avatarId + (string.IsNullOrEmpty(text) ? " (private or deleted?)" : (": " + text)));
			}));
			ParameterInfo[] parameters = methodInfo.GetParameters();
			object[] array = new object[parameters.Length];
			array[0] = val;
			array[1] = val2;
			for (int num = 2; num < parameters.Length; num++)
			{
				ref object reference = ref array[num];
				object? obj;
				if (parameters[num].HasDefaultValue)
				{
					obj = parameters[num].DefaultValue;
				}
				else
				{
					obj = (parameters[num].ParameterType.IsValueType ? Activator.CreateInstance(parameters[num].ParameterType) : null);
				}
				reference = obj;
			}
			methodInfo.Invoke(avatar, array);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar switch: " + (ex.InnerException ?? ex).Message);
		}
	}

	public static void Wear(ApiAvatar avatar)
	{
		try
		{
			MethodInfo methodInfo = ChangeMethod();
			if (methodInfo != null)
			{
				methodInfo.Invoke(null, new object[2] { avatar, "" });
				MelonLogger.Msg($"[Karma] switched to {((ApiContentModel<ApiAvatar>)(object)avatar).name} ({((ApiModel)avatar).id})");
			}
			else
			{
				VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
				VRCAvatarManager obj = ((field_Internal_Static_VRCPlayer_ != null) ? field_Internal_Static_VRCPlayer_.Method_Public_get_VRCAvatarManager_0() : null);
				if (obj != null)
				{
					obj.Method_Public_UniTask_1_Boolean_ApiAvatar_Single_PDM_0(avatar, 0f);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar switch: " + (ex.InnerException ?? ex).Message);
		}
	}

	private static void Say(string s)
	{
		MelonLogger.Msg("[Karma] avatar switch: " + s);
		try
		{
			VRConsole.Log("Avatar: " + s);
		}
		catch
		{
		}
	}

	private static MethodInfo FetchMethod()
	{
		if (_fetchLooked)
		{
			return _fetch;
		}
		_fetchLooked = true;
		Type typeFromHandle = typeof(Action<ApiContainer>);
		MethodInfo[] methods = typeof(ApiAvatar).GetMethods(BindingFlags.Instance | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			if ((methodInfo.Name.StartsWith("Get") || methodInfo.Name.StartsWith("Fetch")) && !(methodInfo.ReturnType != typeof(void)))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length >= 2 && !(parameters[0].ParameterType != typeFromHandle) && !(parameters[1].ParameterType != typeFromHandle) && (_fetch == null || parameters.Length < _fetch.GetParameters().Length))
				{
					_fetch = methodInfo;
				}
			}
		}
		MelonLogger.Msg("[Karma] avatar switch: fetch = " + ((_fetch != null) ? _fetch.Name : "none"));
		return _fetch;
	}

	private static MethodInfo ChangeMethod()
	{
		if (_changeLooked)
		{
			return _change;
		}
		_changeLooked = true;
		try
		{
			Type[] exportedTypes = typeof(VRCPlayer).Assembly.GetExportedTypes();
			for (int i = 0; i < exportedTypes.Length; i++)
			{
				MethodInfo[] methods = exportedTypes[i].GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
				foreach (MethodInfo methodInfo in methods)
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 2 && parameters[0].ParameterType == typeof(ApiAvatar) && parameters[1].ParameterType == typeof(string) && methodInfo.ReturnType == typeof(void))
					{
						_change = methodInfo;
						break;
					}
				}
				if (_change != null)
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] avatar switch: " + ex.Message);
		}
		MelonLogger.Msg("[Karma] avatar switch: change = " + ((_change != null) ? (_change.DeclaringType.Name + "." + _change.Name) : "none (avatar manager)"));
		return _change;
	}

	public static void WearLocalVrca(string vrcaPath, string originalAvatarId, string avatarName)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00b7: Expected Obj, but got Unknown
		try
		{
			VRCPlayer field_Internal_Static_VRCPlayer_ = VRCPlayer.field_Internal_Static_VRCPlayer_0;
			VRCAvatarManager val = ((field_Internal_Static_VRCPlayer_ != null) ? field_Internal_Static_VRCPlayer_.Method_Public_get_VRCAvatarManager_0() : null);
			if ((Object)(object)val == (Object)null)
			{
				MelonLogger.Warning("[Karma] WearLocalVrca: no avatar manager");
				return;
			}
			APIUser currentUser = APIUser.CurrentUser;
			string authorId = ((currentUser != null) ? ((ApiModel)currentUser).id : null) ?? "usr_local";
			APIUser currentUser2 = APIUser.CurrentUser;
			string authorName = ((currentUser2 != null) ? currentUser2.displayName : null) ?? "local";
			string absoluteUri = new Uri(vrcaPath).AbsoluteUri;
			MelonLogger.Msg("[Karma] WearLocalVrca: fileUrl=" + absoluteUri + " avatarId=" + originalAvatarId);
			ApiAvatar val2 = new ApiAvatar
			{
				id = originalAvatarId
			};
			((ApiContentModel<ApiAvatar>)val2).name = avatarName;
			((ApiContentModel<ApiAvatar>)val2).assetUrl = absoluteUri;
			((ApiContentModel<ApiAvatar>)val2).authorId = authorId;
			((ApiContentModel<ApiAvatar>)val2).authorName = authorName;
			((ApiContentModel<ApiAvatar>)val2).releaseStatus = "public";
			ApiAvatar val3 = val2;
			val.Method_Public_UniTask_1_Boolean_ApiAvatar_Single_PDM_0(val3, 0f);
			MelonLogger.Msg("[Karma] WearLocalVrca: manager method called");
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] WearLocalVrca threw: " + ex.Message);
		}
	}

	public static Player GetPlayer(this VRCAvatarManager avatarManager)
	{
		return avatarManager.field_Private_VRCPlayer_0._player;
	}

	public static VRCPlayer GetVRCPlayer(this VRCAvatarManager avatarManager)
	{
		return avatarManager.field_Private_VRCPlayer_0;
	}

	public static ApiAvatar GetSelectedAvatar()
	{
		try
		{
			return Resources.FindObjectsOfTypeAll<UiAvatarList>()[0].field_Public_SimpleAvatarPedestal_0.field_Internal_ApiAvatar_0;
		}
		catch
		{
			return null;
		}
	}
}
