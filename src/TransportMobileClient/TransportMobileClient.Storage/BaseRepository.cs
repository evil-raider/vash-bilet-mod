using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public abstract class BaseRepository<T> where T : new()
{
	private readonly SqliteStorage _storage;

	protected SQLiteAsyncConnection Db => _storage.Db;

	protected BaseRepository(SqliteStorage storage)
	{
		_storage = storage;
	}

	public Task<int> Count()
	{
		return Db.Table<T>().CountAsync();
	}

	public async Task<long> CountLong()
	{
		string tableName = (await Db.GetMappingAsync<T>()).TableName;
		return await Db.ExecuteScalarAsync<long>("SELECT Count(1) FROM " + tableName, Array.Empty<object>());
	}

	public Task<int> Add(T entity)
	{
		return Db.InsertAsync(entity);
	}

	public Task<int> AddRange(IEnumerable<T> entities)
	{
		return Db.InsertAllAsync(entities);
	}

	public Task<int> AddRange(params T[] entities)
	{
		return Db.InsertAllAsync(entities);
	}

	public Task AddOrReplaceRange(IEnumerable<T> entities)
	{
		return Db.RunInTransactionAsync((SQLiteConnection c) =>
		{
			foreach (T entity in entities)
			{
				c.InsertOrReplace(entity);
			}
		});
	}

	public Task Update(T entity)
	{
		return Db.UpdateAsync(entity);
	}

	public Task DeleteAll()
	{
		return Db.DeleteAllAsync<T>();
	}

	protected AsyncTableQuery<T> Table()
	{
		return Db.Table<T>();
	}
}
