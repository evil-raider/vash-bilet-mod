using System;
using System.Collections.Generic;

namespace TransportMobileClient.Utils;

internal class SubscriptionList
{
	private readonly List<IDisposable> _subscriptions = new List<IDisposable>();

	public static SubscriptionList New(params IDisposable[] subscriptions)
	{
		SubscriptionList subscriptionList = new SubscriptionList();
		subscriptionList.AddRange(subscriptions);
		return subscriptionList;
	}

	public SubscriptionList Add(IDisposable subscription)
	{
		_subscriptions.Add(subscription);
		return this;
	}

	public void AddRange(params IDisposable[] subscriptions)
	{
		foreach (IDisposable item in subscriptions)
		{
			_subscriptions.Add(item);
		}
	}

	public void RemoveAll()
	{
		foreach (IDisposable subscription in _subscriptions)
		{
			subscription.Dispose();
		}
		_subscriptions.Clear();
	}

	public void RemoveAt(int index)
	{
		_subscriptions[index].Dispose();
		_subscriptions.RemoveAt(index);
	}
}
