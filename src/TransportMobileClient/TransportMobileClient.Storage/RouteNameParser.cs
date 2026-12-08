using System.Text.RegularExpressions;

namespace TransportMobileClient.Storage;

public static class RouteNameParser
{
	public static readonly Regex Regex = new Regex("^№(?<Number>\\d+)(?<Letter>\\w*) ");

	public static (int number, string letter)? Parse(string name)
	{
		Match match = Regex.Match(name);
		if (!match.Success)
		{
			return null;
		}
		if (!int.TryParse(match.Groups["Number"].Value, out var result))
		{
			return null;
		}
		string value = match.Groups["Letter"].Value;
		return (result, value);
	}
}
