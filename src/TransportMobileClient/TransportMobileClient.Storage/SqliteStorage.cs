using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class SqliteStorage
{
	public SQLiteAsyncConnection Db { get; }

	public static async Task<SqliteStorage> OpenAt(string path, bool trace)
	{
		SQLiteAsyncConnection connection = new SQLiteAsyncConnection(path);
		try
		{
			connection.Trace = trace;
			await Migrations.Apply(connection).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			await connection.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
			ExceptionDispatchInfo.Capture((ex as Exception) ?? throw ex).Throw();
		}
		return new SqliteStorage(connection);
	}

	public static Task<SqliteStorage> OpenInMemory(bool trace = true)
	{
		return OpenAt(":memory:", trace);
	}

	private SqliteStorage(SQLiteAsyncConnection connection)
	{
		Db = connection;
	}

	public Task CloseAsync()
	{
		return Db.CloseAsync();
	}
}
