using System;
using System.IO;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace Karma.Core;

internal class Assets
{
	public static AudioClip LoadingMusic;

	public static Sprite Panel;

	public static Sprite VRConsole;

	public static Sprite PlayerList;

	public static Sprite Header;

	public static Sprite Nameplates;

	public static Sprite KarmaLogo;

	public static Sprite KarmaIcon;

	public static Sprite PlayerIcon;

	public static Sprite RoomIcon;

	public static Sprite ProtectionsIcon;

	public static Sprite MovementsIcon;

	public static Sprite MusicIcon;

	public static Sprite HistoryIcon;

	public static Sprite LewdIcon;

	public static Sprite LogsIcon;

	public static Sprite SettingsIcon;

	public static Sprite WorldHostIcon;

	public static Sprite GrabberIcon;

	public static Sprite AvatarIcon;

	public static Sprite UIIcon;

	public static Sprite WIPIcon;

	public static Sprite PinIcon;

	public static Sprite BotsIcon;

	public static Sprite TVIcon;

	public static Sprite Murder4Icon;

	public static Sprite PixelGunIcon;

	public static Sprite DeflectIcon;

	public static Sprite GardenIcon;

	public static Sprite EggIcon;

	public static Sprite CratesIcon;

	public static Sprite FishIcon;

	public static Sprite VoxelCraftIcon;

	public static Sprite NeedleIcon;

	public static Sprite BreakNHaulIcon;

	public static Sprite KarmaSplash;

	public static Sprite HorizontalPanel;

	public static Sprite MediaTrack;

	public static Sprite MediaPrevious;

	public static Sprite MediaPlay;

	public static Sprite MediaNext;

	public static Sprite MediaIcon;

	public static void Load()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		KarmaLogo = KarmaLogo ?? LoadSprite("KarmaLogo.png");
		KarmaIcon = LoadSprite("KarmaIcon.png");
		PlayerIcon = LoadSprite("PlayerIcon.png");
		RoomIcon = LoadSprite("RoomIcon.png");
		ProtectionsIcon = LoadSprite("ProtectionsIcon.png");
		MovementsIcon = LoadSprite("MovementsIcon.png");
		MusicIcon = LoadSprite("MusicIcon.png");
		HistoryIcon = LoadSprite("HistoryIcon.png");
		LewdIcon = LoadSprite("LewdIcon.png");
		LogsIcon = LoadSprite("LogsIcon.png");
		SettingsIcon = LoadSprite("SettingsIcon.png");
		WorldHostIcon = LoadSprite("WorldHostIcon.png");
		GrabberIcon = LoadSprite("GrabberIcon.png");
		AvatarIcon = LoadSprite("AvatarIcon.png");
		UIIcon = LoadSprite("UIIcon.png");
		WIPIcon = LoadSprite("WIPIcon.png");
		PinIcon = LoadSprite("PinIcon.png");
		BotsIcon = LoadSprite("BotsIcon.png");
		TVIcon = LoadSprite("TVIcon.png");
		Murder4Icon = LoadSprite("Murder4Icon.png");
		PixelGunIcon = LoadSprite("PixelGunIcon.png");
		DeflectIcon = LoadSprite("DeflectIcon.png");
		GardenIcon = LoadSprite("GardenIcon.png");
		EggIcon = LoadSprite("EggIcon.png");
		CratesIcon = LoadSprite("CratesIcon.png");
		FishIcon = LoadSprite("FishIcon.png");
		VoxelCraftIcon = LoadSprite("VoxelCraftIcon.png");
		NeedleIcon = LoadSprite("NeedleIcon.png");
		BreakNHaulIcon = LoadSprite("BreakNHaulIcon.png");
		KarmaSplash = LoadSprite("KarmaSplash.png");
		Panel = LoadSprite("Panel.png");
		Header = LoadSprite("Header.png");
		VRConsole = LoadSprite("VRConsole.png");
		PlayerList = LoadSprite("PlayerList.png");
		Nameplates = LoadSprite("NameplateOutline.png", new Vector4(241.92f, 241.92f, 241.92f, 241.92f));
		HorizontalPanel = LoadSprite("HorizontalPanel.png", new Vector4(24f, 24f, 24f, 24f));
		MediaTrack = LoadSprite("MediaTrack.png", new Vector4(8f, 7f, 8f, 7f));
		MediaPrevious = LoadSprite("MediaPrevious.png");
		MediaPlay = LoadSprite("MediaPlay.png");
		MediaNext = LoadSprite("MediaNext.png");
		MediaIcon = LoadSprite("MediaIcon.png");
	}

	public static Sprite LoadSprite(string name, Vector4 border = default(Vector4))
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			byte[] array;
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Karma.Resources." + name))
			{
				if (stream == null)
				{
					return null;
				}
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				array = memoryStream.ToArray();
			}
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
			if (!ImageConversion.LoadImage(val, Il2CppStructArray<byte>.op_Implicit(array)))
			{
				return null;
			}
			((Texture)val).wrapMode = (TextureWrapMode)1;
			((Texture)val).filterMode = (FilterMode)1;
			((Object)val).hideFlags = (HideFlags)(((Object)val).hideFlags | 0x20);
			Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, border);
			((Object)val2).hideFlags = (HideFlags)(((Object)val2).hideFlags | 0x20);
			return val2;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[Karma] sprite '" + name + "' failed: " + ex.Message);
			return null;
		}
	}
}
