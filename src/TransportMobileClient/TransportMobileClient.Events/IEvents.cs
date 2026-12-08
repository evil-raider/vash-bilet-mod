using System;

namespace TransportMobileClient.Events;

public interface IEvents
{
	void Publish<TEvent>(TEvent ev) where TEvent : IEvent;

	void Publish<TEvent>() where TEvent : IEvent;

	IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IEvent;

	IDisposable SubscribeUI<TEvent>(Action<TEvent> handler) where TEvent : IEvent;
}
