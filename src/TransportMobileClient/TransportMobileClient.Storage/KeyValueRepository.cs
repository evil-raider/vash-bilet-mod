using System.Threading;
using System.Threading.Tasks;
using SQLite;

namespace TransportMobileClient.Storage;

public class KeyValueRepository : BaseRepository<KeyValue>
{
	public KeyValueRepository(SqliteStorage storage)
		: base(storage)
	{
	}

	public async Task<string> GetValue(string key)
	{
		return (await (from x in Table()
			where x.Key == key
			select x).FirstOrDefaultAsync())?.Value;
	}

	public Task SetValue(string key, string value)
	{
		return Db.InsertOrReplaceAsync(new KeyValue
		{
			Key = key,
			Value = value
		});
	}

	public async Task<int> GetInt(string key, int defaultValue = 0)
	{
		string text = await GetValue(key);
		if (text == null)
		{
			return defaultValue;
		}
		int result;
		return int.TryParse(text, out result) ? result : defaultValue;
	}

	public static void UpdateTariffsVersion(SQLiteConnection c, int newTariffsVersion, CancellationToken cancel)
	{
		cancel.ThrowIfCancellationRequested();
		c.InsertOrReplace(new KeyValue
		{
			Key = "TariffsFileVersion",
			Value = newTariffsVersion.ToString()
		});
	}

	public Task SetTariffsVersion(int newTariffsVersion)
	{
		return Db.InsertOrReplaceAsync(new KeyValue
		{
			Key = "TariffsFileVersion",
			Value = newTariffsVersion.ToString()
		});
	}

	public Task<int> GetTariffsVersion()
	{
		return GetInt("TariffsFileVersion", -1);
	}
}
