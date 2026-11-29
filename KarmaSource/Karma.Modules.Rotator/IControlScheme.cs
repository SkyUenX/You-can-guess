using UnityEngine;

namespace Karma.Modules.Rotator;

internal interface IControlScheme
{
	bool HandleInput(Transform playerTransform, Transform cameraTransform);
}
