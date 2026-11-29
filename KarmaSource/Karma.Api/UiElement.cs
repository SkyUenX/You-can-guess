using System.Text.RegularExpressions;
using UnityEngine;

namespace Karma.Api;

public class UiElement
{
	public string Name { get; }

	public GameObject GameObject { get; }

	public RectTransform RectTransform { get; }

	public Vector3 Position
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Transform)RectTransform).localPosition;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((Transform)RectTransform).localPosition = value;
		}
	}

	public bool Active
	{
		get
		{
			return GameObject.activeSelf;
		}
		set
		{
			GameObject.SetActive(value);
		}
	}

	public UiElement(GameObject prefab, Transform parent, Vector3 position, string name, bool active = true)
		: this(prefab, parent, name, active)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		GameObject.transform.localPosition = position;
	}

	public UiElement(GameObject prefab, Transform parent, string name, bool active = true)
	{
		GameObject = Object.Instantiate<GameObject>(prefab, parent);
		((Object)GameObject).name = SanitizeName(name);
		Name = ((Object)GameObject).name;
		GameObject.SetActive(active);
		RectTransform = GameObject.GetComponent<RectTransform>();
	}

	protected UiElement(GameObject existing)
	{
		GameObject = existing;
		Name = ((Object)GameObject).name;
		RectTransform = GameObject.GetComponent<RectTransform>();
	}

	public void Destroy()
	{
		Object.Destroy((Object)(object)GameObject);
	}

	public static string SanitizeName(string name)
	{
		return Regex.Replace(Regex.Replace(name, "<.*?>", string.Empty), "[^0-9a-zA-Z_]+", string.Empty);
	}
}
