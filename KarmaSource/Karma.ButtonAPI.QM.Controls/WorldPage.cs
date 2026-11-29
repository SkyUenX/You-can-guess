using System;
using Karma.ButtonAPI.Controls;
using UnityEngine;
using VRC.UI.Elements;

namespace Karma.ButtonAPI.QM.Controls;

public class WorldPage : Root
{
	public string MenuName { get; internal set; }

	public Action OnMenuOpen { get; set; }

	public UIPage Page { get; internal set; }

	public Transform MenuContents { get; internal set; }
}
