namespace TransportMobileClient.ViewModels.Main;

public static class PluralForm
{
	public static string Generate(int number, string nominativ, string genetiv, string plural)
	{
		int num = number % 100;
		if (num > 4 && num < 20)
		{
			return plural;
		}
		int num2 = number % 10;
		if (num2 < 5)
		{
			return num2 switch
			{
				0 => plural, 
				1 => nominativ, 
				_ => genetiv, 
			};
		}
		return plural;
	}
}
