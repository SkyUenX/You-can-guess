using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Controls;

public class Root
{
	public string _text;

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
			if ((Object)(object)TMProCompnt != (Object)null)
			{
				((TMP_Text)TMProCompnt).text = _text;
			}
		}
	}

	public GameObject gameObject { get; internal set; }

	public Transform transform { get; internal set; }

	public TextMeshProUGUI TMProCompnt { get; internal set; }

	public virtual void SetActive(bool Active)
	{
		gameObject.SetActive(Active);
	}

	public void SetTextColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)TMProCompnt).color = color;
	}

	public void SetTextColor(string Hex)
	{
		((TMP_Text)TMProCompnt).text = $"<color={Hex}>{Text}</color>";
	}

	public void SetRotation(Vector3 Poz)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		gameObject.transform.localRotation = Quaternion.Euler(Poz);
	}

	public void SetPostion(Vector3 Poz)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		gameObject.transform.localPosition = Poz;
	}

	public GameObject GetGameObject()
	{
		return gameObject;
	}

	public Transform GetTransform()
	{
		return gameObject.transform;
	}

	public Transform ChangeParent(GameObject newParent)
	{
		return gameObject.transform.parent = newParent.transform;
	}

	public virtual string SetToolTip(string tip)
	{
		return tip;
	}
}
