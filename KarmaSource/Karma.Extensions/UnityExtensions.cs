using System;
using UnityEngine;

namespace Karma.Extensions;

internal static class UnityExtensions
{
	public static float GetLuminance(this Color color)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return 0.299f * color.r + 0.587f * color.g + 0.114f * color.b;
	}

	public static Color Brighten(this Color color, float factor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		return new Color
		{
			r = Math.Min(color.r * factor, 1f),
			g = Math.Min(color.g * factor, 1f),
			b = Math.Min(color.b * factor, 1f),
			a = color.a
		};
	}

	public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		T component = gameObject.GetComponent<T>();
		if (!((Object)(object)component == (Object)null))
		{
			return component;
		}
		return gameObject.AddComponent<T>();
	}

	public static GameObject FindChild(this GameObject gameObject, string name)
	{
		foreach (Transform componentsInChild in gameObject.GetComponentsInChildren<Transform>(true))
		{
			if (((Object)componentsInChild).name == name)
			{
				return ((Component)componentsInChild).gameObject;
			}
		}
		return null;
	}

	public static string GetPath(this GameObject gameObject)
	{
		string text = "/" + ((Object)gameObject).name;
		while ((Object)(object)gameObject.transform.parent != (Object)null)
		{
			gameObject = ((Component)gameObject.transform.parent).gameObject;
			text = "/" + ((Object)gameObject).name + text;
		}
		return text;
	}

	public static void DestroyChildren(this Transform transform, Func<Transform, bool> predicate)
	{
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			if (predicate == null || predicate(transform.GetChild(num)))
			{
				Object.DestroyImmediate((Object)(object)((Component)transform.GetChild(num)).gameObject);
			}
		}
	}

	public static void DestroyChildren(this Transform transform)
	{
		transform.DestroyChildren(null);
	}
}
