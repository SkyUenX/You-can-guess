using System;
using Karma.ButtonAPI.Controls;
using Karma.ButtonAPI.Extras;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Buttons.Groups;

public class DuoButtons : Root
{
	public Transform ObjectHolder { get; private set; }

	public VRCButton ButtonOne { get; private set; }

	public VRCButton ButtonTwo { get; private set; }

	public DuoButtons(GameObject menu, string buttonOne, string buttonOneTooltip, Action<DuoButtons> btnAction, string buttonTwo, string buttonTwoTooltip, Action<DuoButtons> buttonTwoAction)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_004b: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		DuoButtons _this = this;
		if (!APIBase.IsReady())
		{
			throw new NullReferenceException("Object Search had FAILED!");
		}
		GameObject val = new GameObject("Button_DuoToggles");
		GameObject val2 = val;
		gameObject = val;
		(transform = val2.transform).parent = menu.transform;
		QMUtils.ResetTransform(transform);
		gameObject.AddComponent<LayoutElement>();
		(ObjectHolder = new GameObject("Holder").transform).parent = gameObject.transform;
		QMUtils.ResetTransform(ObjectHolder);
		ObjectHolder.localPosition = new Vector3(0f, -3f, 0f);
		(ButtonOne = new VRCButton(ObjectHolder, buttonOne, buttonOneTooltip, () =>
		{
			btnAction(_this);
		}, Half: true)).transform.localPosition = new Vector3(0f, 50f, 0f);
		(ButtonTwo = new VRCButton(ObjectHolder, buttonTwo, buttonTwoTooltip, () =>
		{
			buttonTwoAction(_this);
		}, Half: true)).transform.localPosition = new Vector3(0f, -51f, 0f);
	}

	public DuoButtons(ButtonGroupControl grp, string buttonOne, string buttonOneTooltip, Action btnAction, string buttonTwo, string buttonTwoTooltip, Action buttonTwoAction)
		: this(grp.GroupContents, buttonOne, buttonOneTooltip, (DuoButtons _) =>
		{
			btnAction();
		}, buttonTwo, buttonTwoTooltip, (DuoButtons _) =>
		{
			buttonTwoAction();
		})
	{
	}

	public DuoButtons(ButtonGroupControl grp, string buttonOne, string buttonOneTooltip, Action<DuoButtons> btnAction, string buttonTwo, string buttonTwoTooltip, Action<DuoButtons> buttonTwoAction)
		: this(grp.GroupContents, buttonOne, buttonOneTooltip, btnAction, buttonTwo, buttonTwoTooltip, buttonTwoAction)
	{
	}
}
