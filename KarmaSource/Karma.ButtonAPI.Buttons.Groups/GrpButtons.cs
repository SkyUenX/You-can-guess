using System;
using Karma.ButtonAPI.Controls;
using Karma.ButtonAPI.Extras;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Buttons.Groups;

public class GrpButtons : Root
{
	public Transform ObjectHolder { get; private set; }

	public VRCButton ButtonOne { get; private set; }

	public VRCButton ButtonTwo { get; private set; }

	public VRCButton ButtonThree { get; private set; }

	public GrpButtons(GameObject menu, string FirstName, string FirstTooltip, Action action, string SecondName = null, string SecondTooltip = null, Action Secondaction = null, string thirdName = null, string thirdTooltip = null, Action thirdaction = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0019: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Button_GroupOfHalfButtons");
		GameObject val2 = val;
		gameObject = val;
		(transform = val2.transform).parent = menu.transform;
		QMUtils.ResetTransform(transform);
		gameObject.AddComponent<LayoutElement>();
		(ObjectHolder = new GameObject("Holder").transform).parent = gameObject.transform;
		QMUtils.ResetTransform(ObjectHolder);
		ObjectHolder.localPosition = new Vector3(0f, -3f, 0f);
		ButtonOne = new VRCButton(ObjectHolder, FirstName, FirstTooltip, action, Half: true, subMenuIcon: false, null, ExtentedControl.HalfType.Top, IsGroup: true);
		ButtonOne.transform.localPosition = new Vector3(0f, 10.7f, 0f);
		if (Secondaction != null)
		{
			(ButtonTwo = new VRCButton(ObjectHolder, SecondName, SecondTooltip, Secondaction, Half: true, subMenuIcon: false, null, ExtentedControl.HalfType.Normal, IsGroup: true)).transform.localPosition = new Vector3(0f, -1.36f, 0f);
		}
		if (thirdaction != null)
		{
			(ButtonThree = new VRCButton(ObjectHolder, thirdName, thirdTooltip, thirdaction, Half: true, subMenuIcon: false, null, ExtentedControl.HalfType.Bottom, IsGroup: true)).transform.localPosition = new Vector3(0f, -13.88f, 0f);
		}
	}

	public GrpButtons(ButtonGroupControl grp, string FirstName, string FirstTooltip, Action action, string SecondName = null, string SecondTooltip = null, Action Secondaction = null, string thirdName = null, string thirdTooltip = null, Action thirdaction = null)
		: this(grp.GroupContents, FirstName, FirstTooltip, action, SecondName, SecondTooltip, Secondaction, thirdName, thirdTooltip, thirdaction)
	{
	}
}
