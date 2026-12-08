using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TransportMobileClient.Annotations;
using TransportMobileClient.Storage;
using TransportMobileClient.Utils;

namespace TransportMobileClient.ViewModels;

public class TicketRow : INotifyPropertyChanged
{
	private readonly IDeviceTime _deviceTime;

	public DateTimeOffset DateStart => Source.DateStart.ToLocalTime();

	public decimal Price => Source.Price;

	public string RouteName => Source.RouteName;

	public bool IsPass => Source.IsLong;

	public TicketStates TicketState => Source.GetTicketState(_deviceTime.Now());

	public bool IsInConfirmedButOldState => TicketState == TicketStates.ConfirmedButOld;

	public Ticket Source { get; }

	public string RouteNumber { get; }

	public event PropertyChangedEventHandler PropertyChanged;

	public TicketRow(Ticket ticket, IDeviceTime deviceTime)
	{
		Source = ticket;
		_deviceTime = deviceTime;
		RouteNumber = ticket.GetRouteNumberOrFullName();
	}

	[NotifyPropertyChangedInvocator]
	private void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void UpdateStateToConfirmed()
	{
		Source.State = 1;
		OnPropertyChanged("TicketState");
		OnPropertyChanged("IsInConfirmedButOldState");
	}

	public void UpdateStateToCancelled()
	{
		Source.State = 3;
		OnPropertyChanged("TicketState");
		OnPropertyChanged("IsInConfirmedButOldState");
	}
}
