using System;

namespace Karma.Api;

[Flags]
public enum WingSide
{
	Left = 1,
	Right = 2,
	Both = Left | Right
}
