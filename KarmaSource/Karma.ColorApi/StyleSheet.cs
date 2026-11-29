using System;
using System.Collections.Generic;
using System.Text;

namespace Karma.ColorApi;

public class StyleSheet
{
	private readonly Dictionary<string, string> MyStyleOverrides = new Dictionary<string, string>();

	private readonly StyleEngineWrapper MyStyleEngine;

	public readonly string Name;

	public StyleSheet(string name, StyleEngineWrapper styleEngine)
	{
		Name = name;
		MyStyleEngine = styleEngine;
	}

	public static StyleSheet ParseFrom(StyleEngineWrapper StyleEngine, string Name, IEnumerable<string> Lines)
	{
		StyleSheet styleSheet = new StyleSheet(Name, StyleEngine);
		bool flag = false;
		bool flag2 = false;
		string lastSelectorText = "";
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (string Line in Lines)
		{
			num++;
			string text = Line.Trim();
			if (text.Length == 0)
			{
				continue;
			}
			if (flag)
			{
				if (text.EndsWith("*/"))
				{
					flag = false;
				}
				else if (text.Contains("*/"))
				{
					throw new ArgumentException($"Multi-line comments mixed into line are not supported (at line {num})");
				}
			}
			else
			{
				if (text.StartsWith("//"))
				{
					continue;
				}
				if (text.StartsWith("/*"))
				{
					flag = true;
					continue;
				}
				if (text.Contains("/*"))
				{
					throw new ArgumentException($"Multi-line comments mixed into line are not supported (at line {num})");
				}
				if (!flag2)
				{
					int num2 = text.IndexOf('{');
					if (num2 != -1 && num2 != text.Length - 1)
					{
						throw new ArgumentException($"Mid-line opening braces are not supported (at line {num})");
					}
					if (text.Length > 1 && num2 != 0)
					{
						lastSelectorText = ((num2 == -1) ? text : text.Substring(0, num2));
					}
					flag2 = num2 >= 0;
				}
				else if (!(text == "}"))
				{
					if (text.Contains("}"))
					{
						throw new ArgumentException($"Mid-line closing braces are not supported (at line {num})");
					}
					stringBuilder.AppendLine(text);
				}
				else
				{
					flag2 = false;
					styleSheet.ParseOverride(lastSelectorText, stringBuilder.ToString());
					lastSelectorText = "";
					stringBuilder.Clear();
				}
			}
		}
		return styleSheet;
	}

	public void ApplyOverrides(ColorScheme Colorizer)
	{
	}

	private void ParseOverride(string lastSelectorText, string bodyText)
	{
		MyStyleOverrides[lastSelectorText] = bodyText;
	}
}
