using System;
using SQLite;

namespace TransportMobileClient.Storage;

public static class SQLiteConnectionsExtensions
{
	public static bool IndexExists(this SQLiteConnection connection, string indexName)
	{
		return connection.ExecuteScalar<int>("SELECT COUNT(*) FROM sqlite_master WHERE type=\"index\" AND name=?", new object[1] { indexName }) > 0;
	}

	public static void SetDbVersion(this SQLiteConnection connection, int version)
	{
		connection.Execute($"PRAGMA user_version = {version};");
	}

	public static int GetDbVersion(this SQLiteConnection connection)
	{
		return connection.ExecuteScalar<int>("PRAGMA user_version;", Array.Empty<object>());
	}

	public static bool TableExists(this SQLiteConnection connection, string tableName)
	{
		return connection.ExecuteScalar<long>("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='" + tableName + "'", Array.Empty<object>()) > 0;
	}
}
