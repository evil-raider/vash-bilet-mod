using System.Collections.Generic;
using Xamarin.Forms;

namespace TransportMobileClient.Behaviors;

public class MaskedBehavior : Behavior<Entry>
{
	private string _mask = "";

	private IDictionary<int, char> _positions;

	public string Mask
	{
		get
		{
			return _mask;
		}
		set
		{
			_mask = value;
			SetPositions();
		}
	}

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

	private void SetPositions()
	{
		if (string.IsNullOrEmpty(Mask))
		{
			_positions = null;
			return;
		}
		Dictionary<int, char> dictionary = new Dictionary<int, char>();
		for (int i = 0; i < Mask.Length; i++)
		{
			if (Mask[i] != 'X')
			{
				dictionary.Add(i, Mask[i]);
			}
		}
		_positions = dictionary;
	}

	private void OnEntryTextChanged(object sender, TextChangedEventArgs args)
	{
		Entry entry = sender as Entry;
		string text = entry.Text;
		if (string.IsNullOrWhiteSpace(text) || _positions == null)
		{
			return;
		}
		if (text.Length > _mask.Length)
		{
			entry.Text = text.Remove(text.Length - 1);
			return;
		}
		foreach (KeyValuePair<int, char> position in _positions)
		{
			if (text.Length >= position.Key + 1)
			{
				string text2 = position.Value.ToString();
				if (text.Substring(position.Key, 1) != text2)
				{
					text = text.Insert(position.Key, text2);
				}
			}
		}
		if (entry.Text != text)
		{
			entry.Text = text;
		}
	}
}
