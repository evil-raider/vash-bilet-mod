using System;
using System.Threading.Tasks;
using Prism.Commands;

namespace TransportMobileClient.ViewModels;

public class DelegateCommandAsync : DelegateCommand
{
	private readonly Func<Task> _executeMethod;

	public DelegateCommandAsync(Func<Task> executeMethod)
		: base(async () =>
		{
			await executeMethod();
		})
	{
		_executeMethod = executeMethod;
	}

	public DelegateCommandAsync(Func<Task> executeMethod, Func<bool> canExecuteMethod)
		: base(async () =>
		{
			await executeMethod();
		}, canExecuteMethod)
	{
		_executeMethod = executeMethod;
	}

	public Task ExecuteAsync()
	{
		return _executeMethod();
	}
}
public class DelegateCommandAsync<T> : DelegateCommand<T>
{
	private readonly Func<T, Task> _executeMethod;

	public DelegateCommandAsync(Func<T, Task> executeMethod)
		: base((Action<T>)(async (T p) =>
		{
			await executeMethod(p);
		}))
	{
		_executeMethod = executeMethod;
	}

	public DelegateCommandAsync(Func<T, Task> executeMethod, Func<T, bool> canExecuteMethod)
		: base((Action<T>)(async (T p) =>
		{
			await executeMethod(p);
		}), canExecuteMethod)
	{
		_executeMethod = executeMethod;
	}

	public Task ExecuteAsync(T parameter)
	{
		return _executeMethod(parameter);
	}
}
