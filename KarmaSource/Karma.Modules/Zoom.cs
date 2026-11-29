using Karma.Console;
using Karma.Core;
using UnityEngine;

namespace Karma.Modules;

internal static class Zoom
{
	private const float DefaultFov = 60f;

	private const float MinFov = 5f;

	private const float MaxFov = 100f;

	private const float LerpRate = 15f;

	private static bool _active;

	private static float _savedFov = 60f;

	private static float _targetFov = 60f;

	private static Camera _cam;

	public static bool Active => _active;

	public static void Update()
	{
		if (!Config.ZoomKeybind)
		{
			if (_active)
			{
				SetZoom(on: false);
			}
			return;
		}
		if (Input.GetKeyDown((KeyCode)308))
		{
			SetZoom(!_active);
		}
		if (!_active)
		{
			return;
		}
		Camera main = Camera.main;
		if (!((Object)(object)main == (Object)null))
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (axis != 0f)
			{
				float num;
				if (axis > 0f)
				{
					num = ((_targetFov > 17f) ? 5f : 2f);
				}
				else
				{
					num = ((_targetFov < 80f) ? 5f : 2f);
				}
				_targetFov -= ((axis > 0f) ? num : (0f - num));
				_targetFov = Mathf.Clamp(_targetFov, 5f, 100f);
			}
			main.fieldOfView = Mathf.Lerp(main.fieldOfView, _targetFov, 1f - Mathf.Exp(-15f * Time.unscaledDeltaTime));
		}
	}

	public static void SetZoom(bool on)
	{
		Camera main = Camera.main;
		if (on)
		{
			if (!((Object)(object)main == (Object)null))
			{
				if (!_active)
				{
					_savedFov = main.fieldOfView;
					_cam = main;
					_active = true;
					_targetFov = 20f;
				}
				VRConsole.Log("Zoom: ON");
			}
		}
		else if (_active)
		{
			_active = false;
			Camera val = (((Object)(object)_cam != (Object)null) ? _cam : main);
			if ((Object)(object)val != (Object)null)
			{
				val.fieldOfView = _savedFov;
			}
			_targetFov = _savedFov;
			_cam = null;
			VRConsole.Log("Zoom: OFF");
		}
	}
}
