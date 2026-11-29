using UnityEngine;

namespace Karma.ColorApi;

public class StyleEngineWrapper
{
	public readonly object StyleEngine;

	public StyleEngineWrapper(object styleEngine)
	{
		StyleEngine = styleEngine;
	}

	public object TryGetBySelector(string normalizedSelector)
	{
		return null;
	}

	public Sprite TryFindOriginalSprite(string key)
	{
		return null;
	}

	public Sprite TryFindOriginalSpriteByShortKey(string key)
	{
		return null;
	}

	public void OverrideSprite(string key, Sprite sprite)
	{
	}

	internal void UpdateStylesForSpriteOverrides()
	{
	}

	internal void RestoreDefaultStyles()
	{
	}

	internal void BackupDefaultStyle()
	{
	}

	public string GetSpriteFullNameByOriginalSprite(Sprite originalSprite)
	{
		return null;
	}
}
