using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using MelonLoader;
using UnityEngine;

namespace Karma.Modules;

public sealed class GlowEffect
{
	public string Name;

	public string Label;

	public string Folder;

	public int Order = 100;

	public int Border = 96;

	public float Fps;

	public string Pulse = "none";

	public float SizePulse;

	public bool HueCycle;

	public float HueSpeed = 0.1f;

	public string Particles;

	public int Count;

	public int Length = 16;

	public float Size = 0.5f;

	public float Life = 1f;

	public float Speed = 0.2f;

	public Sprite[] Frames;

	public Sprite[] ParticleSprites;

	public string[] ParticleNames;

	public bool Loaded;

	public bool Failed;

	public bool BuiltIn;

	internal void Parse(string cfg)
	{
		string[] array = cfg.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0 || text[0] == '#')
			{
				continue;
			}
			int num = text.IndexOf('=');
			if (num <= 0)
			{
				continue;
			}
			string text2 = text.Substring(0, num).Trim().ToLowerInvariant();
			string text3 = text.Substring(num + 1).Trim();
			float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out var result);
			switch (text2)
			{
			case "label":
				Label = text3;
				break;
			case "order":
				Order = (int)result;
				break;
			case "border":
				if (result > 0f)
				{
					Border = (int)result;
				}
				break;
			case "fps":
				Fps = Math.Max(0f, result);
				break;
			case "pulse":
				Pulse = text3.ToLowerInvariant();
				break;
			case "sizepulse":
				SizePulse = result;
				break;
			case "hue":
				HueCycle = text3.Equals("cycle", StringComparison.OrdinalIgnoreCase);
				break;
			case "huespeed":
				HueSpeed = result;
				break;
			case "particles":
				Particles = ((text3.Length == 0 || text3 == "none") ? null : text3.ToLowerInvariant());
				break;
			case "count":
				Count = Math.Max(0, Math.Min(64, (int)result));
				break;
			case "length":
				Length = Math.Max(2, Math.Min(64, (int)result));
				break;
			case "size":
				Size = result;
				break;
			case "life":
				Life = Math.Max(0.02f, result);
				break;
			case "speed":
				Speed = result;
				break;
			}
		}
	}

	internal bool EnsureLoaded()
	{
		if (Loaded)
		{
			return !Failed;
		}
		Loaded = true;
		if (BuiltIn)
		{
			Frames = GlowEffects.ClassicFrames();
			return true;
		}
		try
		{
			List<string> list = Directory.GetFiles(Folder, "frame_*.png").OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase).ToList();
			if (list.Count == 0)
			{
				list = (from f in Directory.GetFiles(Folder, "*.png")
					where !IsParticle(f)
					select f).OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase).Take(1).ToList();
			}
			Frames = (from f in list
				select GlowEffects.LoadSprite(f, Border) into s
				where (Object)(object)s != (Object)null
				select s).ToArray();
			var source = (from f in Directory.GetFiles(Folder, "*.png").Where(IsParticle).OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase)
				select new
				{
					Name = Path.GetFileNameWithoutExtension(f).ToLowerInvariant(),
					Sprite = GlowEffects.LoadSprite(f, 0)
				} into p
				where (Object)(object)p.Sprite != (Object)null
				select p).ToArray();
			ParticleSprites = source.Select(p => p.Sprite).ToArray();
			ParticleNames = source.Select(p => p.Name).ToArray();
			if (Frames.Length == 0)
			{
				Failed = true;
				MelonLogger.Warning("[Karma] Menu Glow: effect '" + Name + "' has no frame_*.png");
				return false;
			}
			MelonLogger.Msg($"[Karma] Menu Glow: effect {Label} ({Frames.Length} frame(s){((ParticleSprites.Length != 0) ? $", {ParticleSprites.Length} particle sprite(s)" : "")})");
			return true;
		}
		catch (Exception ex)
		{
			Failed = true;
			MelonLogger.Warning("[Karma] Menu Glow: couldn't load effect '" + Name + "': " + ex.Message);
			return false;
		}
	}

	internal int ParticleIndex(string part)
	{
		if (ParticleNames == null)
		{
			return -1;
		}
		for (int i = 0; i < ParticleNames.Length; i++)
		{
			if (ParticleNames[i].Contains(part))
			{
				return i;
			}
		}
		return -1;
	}

	private static bool IsParticle(string path)
	{
		string text = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
		if (!text.StartsWith("bolt") && !text.StartsWith("star") && !text.StartsWith("comet") && !text.StartsWith("ember"))
		{
			return text.StartsWith("particle");
		}
		return true;
	}
}
