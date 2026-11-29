using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppSystem;
using Il2CppTMPro;
using Il2CppVRC.Core;
using Karma.Core;
using Karma.Modules;
using UnityEngine;
using UnityEngine.UI;
using VRC;

namespace Karma.Extensions;

internal static class Types
{
	public class World
	{
		public string id { get; set; }

		public string name { get; set; }

		public string description { get; set; }

		public bool featured { get; set; }

		public string authorId { get; set; }

		public string authorName { get; set; }

		public int capacity { get; set; }

		public List<string> tags { get; set; }

		public string releaseStatus { get; set; }

		public string imageUrl { get; set; }

		public string thumbnailImageUrl { get; set; }

		public string assetUrl { get; set; }

		public int version { get; set; }

		public string organization { get; set; }

		public object previewYoutubeId { get; set; }

		public int favorites { get; set; }

		public DateTime created_at { get; set; }

		public DateTime updated_at { get; set; }

		public DateTime publicationDate { get; set; }

		public string labsPublicationDate { get; set; }

		public int visits { get; set; }

		public int popularity { get; set; }

		public int heat { get; set; }
	}

	internal class Moderation
	{
		public string type { get; set; }

		public string senderName { get; set; }

		public string senderId { get; set; }

		public string targetName { get; set; }

		public string targetUserId { get; set; }

		public string reason { get; set; }

		public string expires { get; set; }

		public string created { get; set; }

		public string worldId { get; set; }

		public string instanceId { get; set; }

		public bool isPermanent { get; set; }
	}

	public class User
	{
		[CompilerGenerated]
		private DeveloperType developerType__BackingField;

		[CompilerGenerated]
		private readonly UserStatus statusValue__BackingField;

		public string id { get; set; }

		public string displayName { get; set; }

		public string profilePicOverride { get; set; }

		public string currentAvatarImageUrl { get; set; }

		public string currentAvatarThumbnailImageUrl { get; set; }

		public string userIcon { get; set; }

		public string last_platform { get; set; }

		public bool allowAvatarCopying { get; set; }

		public string status { get; set; }

		public string statusDescription { get; set; }

		public string bio { get; set; }

		public List<string> tags { get; set; }

		public DeveloperType developerType
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return developerType__BackingField;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				developerType__BackingField = value;
			}
		}

		public List<VRCEvent> events { get; set; }

		public string profilePicImageUrl { get; }

		public string profilePicThumbnailImageUrl { get; }

		public List<string> PlaylistPrivacy { get; set; }

		public List<string> favoriteWorldIds { get; set; }

		public List<string> favoriteAvatarIds { get; set; }

		public bool hasNoPowers { get; }

		public bool hasScriptingAccess { get; }

		public bool hasModerationPowers { get; }

		public bool hasVIPAccess { get; }

		public bool hasSuperPowers { get; }

		public bool canPublishAllContent { get; }

		public bool canPublishAvatars { get; }

		public bool canPublishWorlds { get; }

		public bool isUntrusted { get; }

		public bool IsOnMobile { get; }

		public bool isNewUser { get; }

		public bool isSupporter { get; }

		public bool hasBasicTrustLevel { get; }

		public bool hasKnownTrustLevel { get; }

		public bool hasTrustedTrustLevel { get; }

		public bool hasVeteranTrustLevel { get; }

		public bool hasLegendTrustLevel { get; }

		public bool hasNegativeTrustLevel { get; }

		public bool hasVeryNegativeTrustLevel { get; }

		public bool hasFeedbackAccess { get; }

		public bool showSocialRank { get; }

		public bool showModTag { get; }

		public bool canSetStatusOffline { get; }

		public bool statusIsSetToOffline { get; }

		public bool statusIsSetToJoinMe { get; }

		public bool isEarlyAdopter { get; }

		public int acceptedTOSVersion { get; set; }

		public List<string> AvatarGroupsNames { get; set; }

		public List<string> PlaylistNames { get; }

		public string authToken { get; set; }

		public bool emailVerified { get; set; }

		public bool hasPendingEmail { get; set; }

		public string obfuscatedPendingEmail { get; set; }

		public List<string> friendIDs { get; set; }

		public string currentAvatarAssetUrl { get; set; }

		public Dictionary<string, Object> steamDetails { get; set; }

		public string worldId { get; set; }

		public string instanceId { get; set; }

		public string obfuscatedEmail { get; set; }

		public bool unsubscribe { get; set; }

		public bool hasLoggedInFromClient { get; set; }

		public List<string> pastDisplayNames { get; set; }

		public List<string> AvatarGroupsDisplayNames { get; set; }

		public string homeLocation { get; set; }

		public List<string> statusHistory { get; set; }

		public string state { get; set; }

		public bool twoFactorAuthEnabled { get; set; }

		public Dictionary<string, Object> twoFactorAuthMethods { get; set; }

		public List<string> languagesDisplayNames { get; set; }

		public List<string> FriendGroupsDisplayNames { get; set; }

		public List<string> FriendGroupsNames { get; }

		public List<string> PlaylistDisplayNames { get; set; }

		public UserStatus statusValue
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return statusValue__BackingField;
			}
		}

		public bool canSeeAllUsersStatus { get; }

		public bool IsSelf { get; }

		public bool statusIsSetToDoNotDisturb { get; }

		public string date_joined { get; set; }

		public string last_login { get; set; }

		public string friendKey { get; set; }

		public bool isFriend { get; set; }

		public bool hasBirthday { get; set; }

		public bool hasEmail { get; set; }

		public string location { get; set; }

		public string avatarId { get; set; }

		public List<string> bioLinks { get; set; }

		public string username { get; set; }

		public string blob { get; set; }

		public string fallbackId { get; set; }

		public static bool hasFetchedFavoriteAvatars { get; set; }

		public static bool IsLoggedIn { get; }
	}

	public class Friend
	{
		public string id { get; set; }

		public string displayName { get; set; }

		public string username { get; set; }

		public bool isFriend { get; set; }

		public string developerType { get; set; }

		public string profilePicOverride { get; set; }

		public string currentAvatarImageUrl { get; set; }

		public string currentAvatarThumbnailImageUrl { get; set; }

		public string userIcon { get; set; }

		public string last_platform { get; set; }

		public bool allowAvatarCopying { get; set; }

		public string status { get; set; }

		public string statusDescription { get; set; }

		public string bio { get; set; }

		public object[] tags { get; set; }
	}

	public class Favatar
	{
		public string id { get; set; }

		public string assetUrl { get; set; }

		public string authorId { get; set; }

		public string authorName { get; set; }

		public DateTime updated_at { get; set; }

		public string description { get; set; }

		public bool featured { get; set; }

		public string imageUrl { get; set; }

		public string thumbnailImageUrl { get; set; }

		public string name { get; set; }

		public string releaseStatus { get; set; }

		public int version { get; set; }

		public object[] tags { get; set; }

		public Unitypackage[] unityPackages { get; set; }
	}

	public class Avatar
	{
		public string name { get; set; }

		public string description { get; set; }

		public string authorId { get; set; }

		public string authorName { get; set; }

		public string imageUrl { get; set; }

		public string thumbnailImageUrl { get; set; }

		public string assetUrl { get; set; }

		public object[] tags { get; set; }

		public string releaseStatus { get; set; }

		public int version { get; set; }

		public string unityPackageUrl { get; set; }

		public object unityPackageUrlObject { get; set; }

		public string unityVersion { get; set; }

		public int assetVersion { get; set; }

		public string platform { get; set; }

		public bool featured { get; set; }

		public bool imported { get; set; }

		public DateTime created_at { get; set; }

		public DateTime updated_at { get; set; }

		public string id { get; set; }

		public Unitypackage[] unityPackages { get; set; }
	}

	public class Unitypackage
	{
		public string id { get; set; }

		public string assetUrl { get; set; }

		public object assetUrlObject { get; set; }

		public string unityVersion { get; set; }

		public long unitySortNumber { get; set; }

		public float assetVersion { get; set; }

		public string platform { get; set; }

		public DateTime created_at { get; set; }
	}

	public class AvatarJson
	{
		public string ThumbnailImageUrl { get; set; }

		public string Id { get; set; }

		public string Name { get; set; }
	}

	public class Tag
	{
		public GameObject GameObject;

		public string Name;

		public Image Icon;

		public void SetText(string Text)
		{
			((TMP_Text)GameObject.GetComponentInChildren<TextMeshProUGUI>()).text = Text;
		}
	}

	public class Karmaplate : MonoBehaviour
	{
		public GameObject TagsKeeper;

		public Player Player;

		public VRCPlayer VRCPlayer;

		public Stopwatch Timer;

		public Tag BlockedTag;

		public Tag MutedTag;

		public Tag PingFramesTag;

		public Tag LaggingTag;

		public Tag CrashedTag;

		public Tag MasterTag;

		public Tag PlatformTag;

		public Tag ActorTag;

		public Tag AvatarReleaseTag;

		public Tag RankTag;

		public string RankText;

		public string PlatformText;

		public Transform Fragment;

		public TextMeshProUGUI NameText;

		public string ShownName;

		public Transform VrcName;

		public Transform VrcNameParent;

		public int VrcNameIndex;

		public Vector3 VrcNameScale;

		public Vector2 VrcNameAnchorMin;

		public Vector2 VrcNameAnchorMax;

		public Vector2 VrcNamePivot;

		public Vector2 VrcNamePos;

		public Vector2 VrcNameSize;

		public int VrcNameAlignment;

		public PlayerNameplate Nameplate;

		public RectTransform BubbleRect;

		public string ReleaseText;

		public Material PlateMaterial;

		public Material TextMaterial;

		public Graphic MatGraphic;

		public TextMeshProUGUI MatText;

		public Image NameBarImage;

		public Image StatsBarImage;

		public Tag KarmaTag;

		public GameObject KarmaTagObj;

		public string KarmaTagText;

		public Karmaplate(IntPtr ptr)
			: base(ptr)
		{
		}

		public void Refresh()
		{
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((Object)(object)Player == (Object)null || (Object)(object)VRCPlayer == (Object)null || Timer == null || Timer.Elapsed.TotalSeconds < 0.25)
				{
					return;
				}
				try
				{
					bool flag = (Object)(object)VRCPlayer == (Object)(object)VRCPlayer.field_Internal_Static_VRCPlayer_0;
					NetActivity.Info info = (flag ? null : NetActivity.Get(VRCPlayer.GetActorId()));
					bool flag2 = Config.CrashedTag && NetActivity.Crashed(info);
					bool flag3 = !flag2 && Config.LaggingTag && NetActivity.Lagging(info);
					if (CrashedTag != null && CrashedTag.GameObject.activeSelf != flag2)
					{
						CrashedTag.GameObject.SetActive(flag2);
					}
					if (LaggingTag != null && LaggingTag.GameObject.activeSelf != flag3)
					{
						LaggingTag.GameObject.SetActive(flag3);
					}
					if (Config.PingFramesTag && PingFramesTag != null)
					{
						short ping = VRCPlayer.GetPing();
						int frames = VRCPlayer.GetFrames();
						string text;
						if (ping > 0 || frames > 0)
						{
							text = "[P]: " + VRCPlayer.GetPingColored() + " | [F]: " + VRCPlayer.GetFramesColored();
						}
						else if (flag || info == null)
						{
							text = "<color=#00cc00>Online</color>";
						}
						else
						{
							float value = NetActivity.Rate(info);
							int value2 = (int)(NetActivity.Silence(info) * 1000f);
							NetActivity.State state = NetActivity.Status(info);
							string text2 = state switch
							{
								NetActivity.State.Slow => "#ffcc00", 
								NetActivity.State.Lagging => "#ff8000", 
								NetActivity.State.Crashed => "#ff0000", 
								_ => "#00cc00", 
							};
							string value3 = ((state == NetActivity.State.Good) ? "#59D365" : text2);
							text = $"[Net]: <color={value3}>{value:0} Hz</color> | <color={text2}>{value2} ms</color>";
							Color color = default;
							if ((Object)(object)PingFramesTag.Icon != (Object)null && ColorUtility.TryParseHtmlString(text2, ref color))
							{
								((Graphic)PingFramesTag.Icon).color = color;
							}
						}
						PingFramesTag.SetText(text);
					}
				}
				catch
				{
				}
				Timer.Restart();
			}
			catch
			{
			}
		}
	}
}
