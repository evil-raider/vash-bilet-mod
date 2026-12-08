using System.Linq;
using Xamarin.Forms;

namespace TransportMobileClient.Behaviors;

public class HexOnlyBehavior : Behavior<Entry>
{
	protected override void OnAttachedTo(Entry entry)
	{
		entry.TextChanged += OnEntryTextChanged;
		base.OnAttachedTo(entry);
	}

	protected override void OnDetachingFrom(Entry entry)
	{
		entry.TextChanged -= OnEntryTextChanged;
		base.OnDetachingFrom(entry);
	}

	private void OnEntryTextChanged(object sender, TextChangedEventArgs args)
	{
		Entry entry = sender as Entry;
		string value = entry?.Text;
		if (!string.IsNullOrWhiteSpace(value))
		{
			value = SanitizeCardNumber(value);
			if (entry.Text != value)
			{
				entry.Text = value;
			}
		}
	}

	private static string SanitizeCardNumber(string value)
	{
		value = value.ToUpper().Replace('А', 'A').Replace('В', 'B')
			.Replace('Е', 'E')
			.Replace('С', 'C');
		return new string(value.Where((char x) => char.IsDigit(x) || x == 'A' || x == 'B' || x == 'C' || x == 'D' || x == 'E' || x == 'F').ToArray());
	}
}
