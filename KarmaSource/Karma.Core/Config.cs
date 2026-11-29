using UnityEngine;

namespace Karma.Core;

internal class Config
{
	public static Color BackgroundColor;

	public static Color TextColor;

	public static Color LogsColor;

	public static bool DesktopLogs;

	public static bool Debug;

	public static bool Logger;

	public static bool PhotonBots;

	public static bool SendOperationLogs;

	public static bool AntiInfinity;

	public static bool UnlimitedFPS;

	public static bool ThirsPersonKeybind;

	public static bool ZoomKeybind;

	public static bool AntiTheft;

	public static bool AvatarBlacklist;

	public static bool HideAvatar;

	public static bool PickupsOrbit;

	public static bool MasterTag;

	public static bool PlatformTag;

	public static bool EspKeybind;

	public static bool TeleportCursor;

	public static bool LaggingTag;

	public static bool CrashedTag;

	public static bool ActorTag;

	public static bool AvatarReleaseTag;

	public static bool AvatarsDistance;

	public static float AvatarDistanceMeters;

	public static string LicenseLabel;

	public static float LicenseNudgeX;

	public static float LicenseNudgeY;

	public static bool Blink;

	public static bool HeadTilt;

	public static float HeadTiltSpeed;

	public static bool PingFramesTag;

	public static bool SpeakingTag;

	public static bool AbyssLoading;

	public static bool JoinLeftLogs;

	public static bool SpeedBoost;

	public static bool JumpBoost;

	public static bool VRLogs;

	public static bool AntiEventSpamGlobal;

	public static bool MasterLockRoom;

	public static bool DisconnectMaster;

	public static bool PortalSpam;

	public static bool PickupsCrash;

	public static bool GlobalTriggers;

	public static bool AntiIKCrash;

	public static bool WorldSpoof;

	public static bool PickupsLag;

	public static bool OfflineSpoof;

	public static bool PingSpoof;

	public static bool AntiShaderCrash;

	public static bool FramesSpoof;

	public static bool QuestSpoof;

	public static bool EcoSpoof;

	public static bool SteamSpoof;

	public static bool AntiMeshCrash;

	public static bool AntiParticleCrash;

	public static bool CrasherLogs;

	public static bool AudioSourcesLimiter;

	public static bool BlockedEventsLogs;

	public static bool PolygonsLimiter;

	public static bool EventsFilter;

	public static bool AntiGlobalSound;

	public static bool AntiMaterialCrash;

	public static bool RemoveAudioMixers;

	public static bool AnimatorsLimiter;

	public static bool ClothesLimiter;

	public static bool NoClip;

	public static bool LightsLimiter;

	public static bool ParticleSystemsLimiter;

	public static bool RenderersLimiter;

	public static bool RigidBodiesLimiter;

	public static bool CollidersLimiter;

	public static bool AntiBlock;

	public static bool AntiMute;

	public static bool AntiKick;

	public static bool AntiMasterLockRoom;

	public static bool BlockedRPCsLogs;

	public static bool HidePickups;

	public static bool AntiPortals;

	public static bool BlockedUdonEventsLogs;

	public static bool Invisibility;

	public static bool BlockSmillarEvents;

	public static bool AntiEventSpamTargetted;

	public static bool PickupsEsp;

	public static bool OnMasterClientSwitchedLogs;

	public static bool RPCLogs;

	public static bool UdonLogs;

	public static bool TriggersEsp;

	public static bool BlockAllRPCS;

	public static bool StealPickups;

	public static bool ColliderFit;

	public static bool CapsuleEsp;

	public static bool CapsuleEspRank;

	public static bool InfiniteRange;

	public static bool ForceGrab;

	public static bool MeshEsp;

	public static bool MeshEspRank;

	public static bool NoInstantiate;

	public static bool ClippingFix;

	public static bool OnVRCPlayerAwakeLogs;

	public static bool OnVRCPlayerDestroyLogs;

	public static bool OnAvatarInstantiateLogs;

	public static bool OnPlayerEnteredRoomLogs;

	public static bool OnPlayerLeftRoomLogs;

	public static bool ApiLogs;

	public static bool EmojisSpam;

	public static bool PickupLogs;

	public static bool ModerationLogs;

	public static bool SilenceNonFriends;

	public static bool DestroyNaNObjects;

	public static bool BlockAllUdonEvents;

	public static bool Fly;

	public static bool FlyKeybind;

	public static float FramesSpoofValue;

	public static float PingSpoofValue;

	public static float FlySpeed;

	public static float SpeedBoostValue;

	public static float JumpBoostValue;

	public static int MaxAudioSources;

	public static int MaxPolygons;

	public static int MaxColliders;

	public static int MaxParticleSystems;

	public static int MaxRigidBodies;

	public static int MaxLights;

	public static int MaxRenderers;

	public static int MaxClothes;

	public static int MaxAnimators;

	static Config()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		BackgroundColor = new Color(30f, 30f, 55f, 255f);
		TextColor = new Color(255f, 0f, 70f, 255f);
		LogsColor = new Color(80f, 80f, 80f, 255f);
		DesktopLogs = true;
		Debug = false;
		Logger = false;
		PhotonBots = false;
		AvatarDistanceMeters = 20f;
		LicenseLabel = "LIFETIME ∞";
		LicenseNudgeX = 0f;
		LicenseNudgeY = 0f;
		HeadTiltSpeed = 30f;
		SpeakingTag = true;
		JoinLeftLogs = true;
		VRLogs = true;
		UdonLogs = true;
		PickupLogs = true;
		ModerationLogs = true;
		FlySpeed = 5f;
		SpeedBoostValue = 5f;
		JumpBoostValue = 7f;
		MaxAudioSources = 8;
		MaxPolygons = 250000;
		MaxColliders = 2;
		MaxParticleSystems = 1;
		MaxRigidBodies = 2;
		MaxLights = 1;
		MaxRenderers = 25;
		MaxClothes = 1;
		MaxAnimators = 5;
	}
}
