using System;
using System.Collections.Generic;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace TransportMobileClient.ViewModels;

public class RegionSelectionDialogVM : BindableBase, IDialogAware
{
	public static class Params
	{
		public const string Regions = "Regions";

		public const string CanCancel = "CanCancel";

		public const string SelectedRegion = "SelectedRegion";
	}

	private int _listHeight;

	private List<RegionVM> _regions;

	private RegionVM _selectedRegion;

	private bool _canCancel;

	public ICommand CloseCmd => new DelegateCommand(Close);

	public int ListHeight
	{
		get
		{
			return _listHeight;
		}
		private set
		{
			SetProperty(ref _listHeight, value, "ListHeight");
		}
	}

	public List<RegionVM> Regions
	{
		get
		{
			return _regions;
		}
		private set
		{
			SetProperty(ref _regions, value, "Regions");
		}
	}

	public RegionVM SelectedRegion
	{
		get
		{
			return _selectedRegion;
		}
		set
		{
			SetProperty(ref _selectedRegion, value, OnSelectedRegionChanged, "SelectedRegion");
		}
	}

	public bool CanCancel
	{
		get
		{
			return _canCancel;
		}
		set
		{
			SetProperty(ref _canCancel, value, OnSelectedRegionChanged, "CanCancel");
		}
	}

	public event Action<IDialogParameters> RequestClose;

	public bool CanCloseDialog()
	{
		return true;
	}

	public void OnDialogClosed()
	{
	}

	public void OnDialogOpened(IDialogParameters parameters)
	{
		Regions = parameters.GetValue<List<RegionVM>>("Regions");
		CanCancel = parameters.GetValue<bool>("CanCancel");
		int num = ((Regions == null || Regions.Count == 0) ? 1 : Regions.Count);
		int num2 = 10 + 60 * num;
		ListHeight = ((num2 > 500) ? 500 : num2);
	}

	private void Close()
	{
		RequestClose?.Invoke(new DialogParameters { { "SelectedRegion", SelectedRegion } });
	}

	private void OnSelectedRegionChanged()
	{
		Close();
	}
}
