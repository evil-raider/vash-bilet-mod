using System;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;

namespace TransportMobileClient.ViewModels;

public class AutoUseOptionRowVM : BindableBase
{
	private bool _isEnabled;

	private int _orderNumber;

	private bool _canMoveUp;

	private bool _canMoveDown;

	public int Id { get; }

	public int RegionId { get; }

	public string Title { get; }

	public string Subtitle { get; }

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetProperty(ref _isEnabled, value, "IsEnabled");
		}
	}

	public int OrderNumber
	{
		get
		{
			return _orderNumber;
		}
		set
		{
			SetProperty(ref _orderNumber, value, "OrderNumber");
		}
	}

	public bool CanMoveUp
	{
		get
		{
			return _canMoveUp;
		}
		set
		{
			SetProperty(ref _canMoveUp, value, "CanMoveUp");
		}
	}

	public bool CanMoveDown
	{
		get
		{
			return _canMoveDown;
		}
		set
		{
			SetProperty(ref _canMoveDown, value, "CanMoveDown");
		}
	}

	public ICommand MoveUpCmd { get; }

	public ICommand MoveDownCmd { get; }

	public ICommand ToggleCmd { get; }

	public AutoUseOptionRowVM(int id, int regionId, string title, string subtitle, bool isEnabled, Action<AutoUseOptionRowVM> onMoveUp, Action<AutoUseOptionRowVM> onMoveDown)
	{
		Id = id;
		RegionId = regionId;
		Title = title;
		Subtitle = subtitle;
		_isEnabled = isEnabled;
		MoveUpCmd = new DelegateCommand(() => onMoveUp?.Invoke(this));
		MoveDownCmd = new DelegateCommand(() => onMoveDown?.Invoke(this));
		ToggleCmd = new DelegateCommand(() => IsEnabled = !IsEnabled);
	}
}
