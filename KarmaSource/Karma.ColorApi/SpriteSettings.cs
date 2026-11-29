using UnityEngine;

namespace Karma.ColorApi;

public class SpriteSettings
{
	public float BorderLeft;

	public float BorderBottom;

	public float BorderRight;

	public float BorderTop;

	public float PivotX = 0.5f;

	public float PivotY = 0.5f;

	public float PixelsPerUnit = 100f;

	public SpriteSettings()
	{
	}

	public SpriteSettings(Sprite sprite)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Vector2 pivot = sprite.pivot;
		Rect rect = sprite.rect;
		Vector2 val = pivot / rect.size;
		Vector4 border = sprite.border;
		PixelsPerUnit = sprite.pixelsPerUnit;
		PivotX = val.x;
		PivotY = val.y;
		BorderLeft = border.x;
		BorderBottom = border.y;
		BorderRight = border.z;
		BorderTop = border.w;
	}
}
