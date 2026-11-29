using Karma.Extensions;

namespace Karma.Models;

internal class PipelineContent
{
	public string userId { get; set; }

	public Types.User user { get; set; }

	public Types.Moderation moderation { get; set; }

	public string location { get; set; }

	public string instance { get; set; }

	public Types.World world { get; set; }

	public bool canRequestInvite { get; set; }
}
