using Karma.Api;
using Karma.Core;
using Karma.Modules;

namespace Karma.Menus;

internal class ProtectionsAvatars
{
	public static MenuPage Page;

	public static void Initialize()
	{
		Page = new MenuPage("Protections Avatars");
		ButtonCategory buttonCategory = Page.AddCategory("");
		AvatarCrashPreset.DetectCurrent();
		SingleButton preset = null;
		preset = buttonCategory.AddSingleButton("Anti Crash: " + AvatarCrashPreset.Name, () =>
		{
			AvatarCrashPreset.Next();
			preset.SetText("Anti Crash: " + AvatarCrashPreset.Name);
		}, "Cycle the avatar anti-crash preset.\nOff - no protection.\nBasic - crash checks (IK / material / shader / particle / mesh / NaN / mixers / global sound).\nFull - also every count limiter (polygons, particles, colliders, renderers, lights...).", showJumpBadge: false, null, half: true);
		buttonCategory.AddToggleButton("Anti\nIK Crash", () =>
		{
			Config.AntiIKCrash = true;
		}, () =>
		{
			Config.AntiIKCrash = false;
		}, "Will prevent people crashing you with ik scripts.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nMaterial Crash", () =>
		{
			Config.AntiMaterialCrash = true;
		}, () =>
		{
			Config.AntiMaterialCrash = false;
		}, "Will check the amount of material on each renderer.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nShader Crash", () =>
		{
			Config.AntiShaderCrash = true;
		}, () =>
		{
			Config.AntiShaderCrash = false;
		}, "Will check if the shaders are meant to crash you.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nParticle Crash", () =>
		{
			Config.AntiParticleCrash = true;
		}, () =>
		{
			Config.AntiParticleCrash = false;
		}, "Will check if the particles are meant to crash you.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nMesh Crash", () =>
		{
			Config.AntiMeshCrash = true;
		}, () =>
		{
			Config.AntiMeshCrash = false;
		}, "Will check if the meshes are meant to crash you.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nMixer Crash", () =>
		{
			Config.RemoveAudioMixers = true;
		}, () =>
		{
			Config.RemoveAudioMixers = false;
		}, "Will remove audio mixers on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nNaN Crash", () =>
		{
			Config.DestroyNaNObjects = true;
		}, () =>
		{
			Config.DestroyNaNObjects = false;
		}, "Will check if the values on each objects are valid.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Anti\nGlobal Sound", () =>
		{
			Config.AntiGlobalSound = true;
		}, () =>
		{
			Config.AntiGlobalSound = false;
		}, "Will remove global sounds.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Audio Sources\nLimiter", () =>
		{
			Config.AudioSourcesLimiter = true;
		}, () =>
		{
			Config.AudioSourcesLimiter = false;
		}, "Will limit audio sources on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Animators Limiter", () =>
		{
			Config.AnimatorsLimiter = true;
		}, () =>
		{
			Config.AnimatorsLimiter = false;
		}, "Will limit animators count on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Polygons Limiter", () =>
		{
			Config.PolygonsLimiter = true;
		}, () =>
		{
			Config.PolygonsLimiter = false;
		}, "Will block object with too much polygons on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Colliders Limiter", () =>
		{
			Config.CollidersLimiter = true;
		}, () =>
		{
			Config.CollidersLimiter = false;
		}, "Will limit colliders count on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Particle Systems Limiter", () =>
		{
			Config.ParticleSystemsLimiter = true;
		}, () =>
		{
			Config.ParticleSystemsLimiter = false;
		}, "Will limit particles count on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Renderers Limiter", () =>
		{
			Config.RenderersLimiter = true;
		}, () =>
		{
			Config.RenderersLimiter = false;
		}, "Will limit renderers count on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Clothes Limiter", () =>
		{
			Config.ClothesLimiter = true;
		}, () =>
		{
			Config.ClothesLimiter = false;
		}, "Will limit clothes count on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("RigidBodies Limiter", () =>
		{
			Config.RigidBodiesLimiter = true;
		}, () =>
		{
			Config.RigidBodiesLimiter = false;
		}, "Will limit rigidbodies count on avatars.", saveInConfig: true, defaultState: true);
		buttonCategory.AddToggleButton("Lights Limiter", () =>
		{
			Config.LightsLimiter = true;
		}, () =>
		{
			Config.LightsLimiter = false;
		}, "Will limit lights count on avatars.", saveInConfig: true, defaultState: true);
		Page.AddCategory("Values");
		Page.AddSlider("Max Audio Sources", "Set the max audio sources an avatar can have", (float Value) =>
		{
			Config.MaxAudioSources = (int)Value;
		}, 0f, 30f, 5f, floor: false, percent: false);
		Page.AddSlider("Max Animators", "Set the max animator an avatar can have", (float Value) =>
		{
			Config.MaxAnimators = (int)Value;
		}, 0f, 8f, 5f, floor: false, percent: false);
		Page.AddSlider("Max Polygons", "Set the max polygones a mesh can have", (float Value) =>
		{
			Config.MaxPolygons = (int)Value;
		}, 0f, 800000f, 250000f, floor: false, percent: false);
		Page.AddSlider("Max Colliders", "Set the max colliders an avatar can have", (float Value) =>
		{
			Config.MaxColliders = (int)Value;
		}, 0f, 20f, 2f, floor: false, percent: false);
		Page.AddSlider("Max Particle System", "Set the max particle systems an avatar can have", (float Value) =>
		{
			Config.MaxParticleSystems = (int)Value;
		}, 0f, 15f, 1f, floor: false, percent: false);
		Page.AddSlider("Max Renderers", "Set the max renderers an avatar can have", (float Value) =>
		{
			Config.MaxRenderers = (int)Value;
		}, 0f, 40f, 25f, floor: false, percent: false);
		Page.AddSlider("Max Clothes", "Set the max clothes an avatar can have", (float Value) =>
		{
			Config.MaxClothes = (int)Value;
		}, 0f, 10f, 1f, floor: false, percent: false);
		Page.AddSlider("Max RigidBodies", "Set the max rigidbodies an avatar can have", (float Value) =>
		{
			Config.MaxRigidBodies = (int)Value;
		}, 0f, 10f, 2f, floor: false, percent: false);
		Page.AddSlider("Max Lights", "Set the max lights an avatar can have", (float Value) =>
		{
			Config.MaxLights = (int)Value;
		}, 0f, 10f, 1f, floor: false, percent: false);
	}
}
