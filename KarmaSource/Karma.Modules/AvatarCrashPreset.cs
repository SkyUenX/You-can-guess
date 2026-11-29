using Karma.Core;
using MelonLoader;

namespace Karma.Modules;

internal static class AvatarCrashPreset
{
	public enum Preset
	{
		Off,
		Basic,
		Full
	}

	public static readonly string[] Names = new string[3] { "Off", "Basic", "Full" };

	public static Preset Current = Preset.Full;

	public static string Name => Names[(int)Current];

	public static void Next()
	{
		Current = (Preset)((int)(Current + 1) % Names.Length);
		Apply();
		MelonLogger.Msg("[Karma] Avatar Anti Crash preset: " + Name);
	}

	public static void DetectCurrent()
	{
		bool num = Config.AntiParticleCrash || Config.AntiShaderCrash || Config.AntiIKCrash || Config.AntiMeshCrash || Config.AntiMaterialCrash || Config.DestroyNaNObjects;
		bool flag = Config.PolygonsLimiter || Config.ParticleSystemsLimiter || Config.CollidersLimiter || Config.RenderersLimiter || Config.LightsLimiter || Config.AudioSourcesLimiter;
		Current = (num ? ((!flag) ? Preset.Basic : Preset.Full) : Preset.Off);
	}

	public static void Apply()
	{
		bool flag = Current != Preset.Off;
		bool flag2 = Current == Preset.Full;
		Config.AntiIKCrash = flag;
		Config.AntiMaterialCrash = flag;
		Config.AntiShaderCrash = flag;
		Config.AntiParticleCrash = flag;
		Config.AntiMeshCrash = flag;
		Config.RemoveAudioMixers = flag;
		Config.DestroyNaNObjects = flag;
		Config.AntiGlobalSound = flag;
		Config.AudioSourcesLimiter = flag2;
		Config.AnimatorsLimiter = flag2;
		Config.PolygonsLimiter = flag2;
		Config.CollidersLimiter = flag2;
		Config.ParticleSystemsLimiter = flag2;
		Config.RenderersLimiter = flag2;
		Config.ClothesLimiter = flag2;
		Config.RigidBodiesLimiter = flag2;
		Config.LightsLimiter = flag2;
	}
}
