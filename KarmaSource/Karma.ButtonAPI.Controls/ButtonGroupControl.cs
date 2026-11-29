using System;
using System.Collections.Generic;
using System.Linq;
using Karma.ButtonAPI.Buttons;
using Karma.ButtonAPI.Buttons.Groups;
using Karma.ButtonAPI.Extras;
using UnityEngine;
using UnityEngine.UI;

namespace Karma.ButtonAPI.Controls;

public class ButtonGroupControl : Root
{
	internal List<VRCButton> _buttons = new List<VRCButton>();

	internal List<VRCToggle> _toggles = new List<VRCToggle>();

	public GameObject headerGameObject { get; internal set; }

	public GameObject GroupContents { get; internal set; }

	public RectMask2D parentMenuMask { get; internal set; }

	public bool WasNoText { get; internal set; }

	public List<VRCButton> Buttons => _buttons.Where((VRCButton x) => (Object)(object)x.gameObject != (Object)null).ToList();

	public List<VRCToggle> Toggles => _toggles.Where((VRCToggle x) => (Object)(object)x.gameObject != (Object)null).ToList();

	public void RemoveAllChildren()
	{
		GroupContents.transform.DestroyChildren();
		_buttons.Clear();
		_toggles.Clear();
	}

	public VRCButton AddButton(string text, string tooltip, Action listener, bool Half = false, bool SubMenuIcon = false, Sprite Icon = null)
	{
		return new VRCButton(gameObject.transform, text, tooltip, listener, Half, SubMenuIcon, Icon);
	}

	public VRCButton AddButton(string text, string tooltip, Action<VRCButton> listener, bool Half = false, bool SubMenuIcon = false, Sprite Icon = null)
	{
		return new VRCButton(gameObject.transform, text, tooltip, listener, Half, SubMenuIcon, Icon);
	}

	public VRCToggle AddToggle(string Ontext, Action<bool> listener, bool DefaultState = false, string OffTooltip = null, string OnToolTip = null, Sprite onSprite = null, Sprite offSprite = null, bool Half = false)
	{
		return new VRCToggle(gameObject.transform, Ontext, listener, DefaultState, OffTooltip, OnToolTip, onSprite, offSprite, Half);
	}

	public VRCLable AddLable(string text, string LowerText, Action onClick = null, bool Bg = true)
	{
		return new VRCLable(gameObject.transform, text, LowerText, onClick, Bg);
	}

	public GrpButtons AddGrpOfButtons(string FirstName, string FirstTooltip, Action action, string SecondName = null, string SecondTooltip = null, Action Secondaction = null, string thirdName = null, string thirdTooltip = null, Action thirdaction = null)
	{
		return new GrpButtons(gameObject, FirstName, FirstTooltip, action, SecondName, SecondTooltip, Secondaction, thirdName, thirdTooltip, thirdaction);
	}

	public DuoToggles AddGrpToggles(string text, string Ontooltip, string OffTooltip, Action<bool> BoolStateChange, string text2, string Ontooltip2, string OffTooltip2, Action<bool> BoolStateChange2, Sprite OnImageSprite = null, Sprite OffImageSprite = null, float FirstFontSize = 24f, float SecondFontSize = 24f, bool FirstState = false, bool SecondState = false)
	{
		return new DuoToggles(gameObject, text, Ontooltip, OffTooltip, BoolStateChange, text2, Ontooltip2, OffTooltip2, BoolStateChange2, OnImageSprite, OffImageSprite, FirstFontSize, SecondFontSize, FirstState, SecondState);
	}

	public DuoButtons AddDuoButtons(string buttonOne, string buttonOneTooltip, Action btnAction, string buttonTwo, string buttonTwoTooltip, Action buttonTwoAction)
	{
		return new DuoButtons(gameObject, buttonOne, buttonOneTooltip, (DuoButtons _) =>
		{
			btnAction();
		}, buttonTwo, buttonTwoTooltip, (DuoButtons _) =>
		{
			buttonTwoAction();
		});
	}

	public DuoButtons AddDuoButtons(string buttonOne, string buttonOneTooltip, Action<DuoButtons> btnAction, string buttonTwo, string buttonTwoTooltip, Action<DuoButtons> buttonTwoAction)
	{
		return new DuoButtons(gameObject, buttonOne, buttonOneTooltip, btnAction, buttonTwo, buttonTwoTooltip, buttonTwoAction);
	}
}
