using System;
using Prism.Events;

namespace TransportMobileClient.Events;

internal class Events : IEvents
{
	private readonly IEventAggregator _eventAggregator;

	public Events(IEventAggregator eventAggregator)
	{
		_eventAggregator = eventAggregator;
	}

	public void Publish<TEvent>(TEvent ev) where TEvent : IEvent
	{
		_eventAggregator.GetEvent<PubSubEvent<TEvent>>().Publish(ev);
	}

	public void Publish<TEvent>() where TEvent : IEvent
	{
		_eventAggregator.GetEvent<PubSubEvent<TEvent>>().Publish(default);
	}

	public IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IEvent
	{
		return _eventAggregator.GetEvent<PubSubEvent<TEvent>>().Subscribe(handler);
	}

	public IDisposable SubscribeUI<TEvent>(Action<TEvent> handler) where TEvent : IEvent
	{
		return _eventAggregator.GetEvent<PubSubEvent<TEvent>>().Subscribe(handler, ThreadOption.UIThread);
	}
}
