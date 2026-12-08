using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NLog;
using SQLite;
using TransportMobileClient.Utils;

namespace TransportMobileClient.Storage;

internal static class Migrations
{
	private class Migration
	{
		public int Number { get; init; }

		public string Name { get; init; }

		public string[] Sql { get; init; }

		public Action<SQLiteConnection> Action { get; init; }
	}

	private static readonly ILogger Log = Logs.Get(typeof(Migrations));

	public static Task Apply(SQLiteAsyncConnection connection)
	{
		List<Migration> migrations = new List<Migration>
		{
			new Migration
			{
				Number = 1,
				Name = "Добавлены начальные таблицы",
				Action = CreateInitialTables
			},
			new Migration
			{
				Number = 2,
				Name = "Добавлен цвет билету",
				Action = AddColorToTickets
			},
			new Migration
			{
				Number = 3,
				Name = "Добавлен URL чека в билет",
				Action = AddCheckUrlToTickets
			},
			new Migration
			{
				Number = 4,
				Name = "Добавлено сохранение номера маршрута",
				Action = AddNumberAndLetterToRoute
			},
			new Migration
			{
				Number = 5,
				Name = "Добавлены проездные",
				Action = CreatePassTables
			},
			new Migration
			{
				Number = 6,
				Name = "Добавлен ИД типа проездного в билет",
				Action = AddPassIdToTickets
			},
			new Migration
			{
				Number = 7,
				Name = "Добавлена таблица истории пополнений",
				Action = CreateReplenishmentsTable
			},
			new Migration
			{
				Number = 8,
				Name = "Добавлена таблица активных проездных",
				Action = CreateActivePassesTable
			},
			new Migration
			{
				Number = 9,
				Name = "Добавлен ИД активного проездного в билет",
				Action = AddActivePassIdToTickets
			},
			new Migration
			{
				Number = 10,
				Name = "Добавлен приоритет и алгоритм в типы проездных",
				Action = AddPriorityAndAlgorithmToPasses
			},
			new Migration
			{
				Number = 11,
				Name = "Добавлен ожидаемая дата начала действия проездного",
				Action = AddExpectedTicketStartDateTimeToTickets
			},
			new Migration
			{
				Number = 12,
				Name = "Добавлены поля в тип проездного: IsDelayedActivation, MinutesAfterActivation",
				Action = AddDelayedActionAndMinutesAfterActivationToPass
			},
			new Migration
			{
				Number = 13,
				Name = "Добавлено поле в тип проездного: MinDevVer",
				Action = AddMinDevVerToPass
			},
			new Migration
			{
				Number = 14,
				Name = "Добавлены поля в маршрут: MinDevVer, PayBySbp",
				Action = AddMinDevVerAndPayBySbpToRoute
			},
			new Migration
			{
				Number = 15,
				Name = "Добавлены поля в Ticket: IsDirectPayment, DirectPaymentId, GateUrl",
				Action = AddTicketFields_15
			},
			new Migration
			{
				Number = 16,
				Name = "Добавлено поле в Pass: PayBySbp",
				Action = AddPayBySbpToPass
			},
			new Migration
			{
				Number = 17,
				Name = "Добавлены поля в Route: SubTripRequire, SubTripAskOnline",
				Action = AddSubTripPropertiesToRoute
			},
			new Migration
			{
				Number = 18,
				Name = "Добавлено поле в Route: ParentRouteId",
				Action = AddParentRouteIdToRoute
			},
			new Migration
			{
				Number = 19,
				Name = "Добавлено поле в Pass: SubTripRequire",
				Action = AddSubTripRequireToPass
			},
			new Migration
			{
				Number = 20,
				Name = "Добавлена таблица ActiveSbpSubscriptions",
				Action = AddActiveSbpSubscriptionsTable
			},
			new Migration
			{
				Number = 21,
				Name = "Добавлена поле в Pass: ExtendedDescription",
				Action = AddExtendedDesctiptionToPass
			},
			new Migration
			{
				Number = 22,
				Name = "Добавлены поля в Ticket: InStopNumber, OutStopNumber, IsForwardDirection",
				Action = AddStopNumbersAndDirectionToTicket
			},
			new Migration
			{
				Number = 23,
				Name = "Добавлен таблица CardIncrements",
				Action = AddCardIncrements
			},
			new Migration
			{
				Number = 24,
				Name = "Добавлен столбец OrganizationName в CardIncrements",
				Action = AddOrganizationNameToCardIncrements
			}
		};
		return connection.RunInTransactionAsync((SQLiteConnection c) =>
		{
			ExecuteMigrations(c, migrations);
		});
	}

	private static void ExecuteMigrations(SQLiteConnection cn, List<Migration> migrations)
	{
		int dbVersion = cn.GetDbVersion();
		foreach (Migration migration in migrations)
		{
			if (dbVersion >= migration.Number)
			{
				continue;
			}
			Log.Debug($"Миграция БД v{dbVersion} -> v{migration.Number}, {migration.Name}");
			if (migration.Sql != null)
			{
				string[] sql = migration.Sql;
				foreach (string query in sql)
				{
					cn.Execute(query);
				}
			}
			migration.Action?.Invoke(cn);
			cn.SetDbVersion(migration.Number);
		}
	}

	private static bool IsColumnExists(SQLiteConnection cn, string tableName, string columnName)
	{
		return cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { tableName, columnName }) > 0;
	}

	private static void CreateInitialTables(SQLiteConnection cn)
	{
		cn.CreateTable<Route>();
		cn.CreateTable<KeyValue>();
		cn.CreateTable<Ticket>();
	}

	private static void AddColorToTickets(SQLiteConnection cn)
	{
		if (cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { "Tickets", "PictureColorId" }) <= 0)
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN PictureColorId TEXT DEFAULT NULL");
		}
	}

	private static void AddCheckUrlToTickets(SQLiteConnection cn)
	{
		if (cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { "Tickets", "CheckUrl" }) <= 0)
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN CheckUrl TEXT DEFAULT NULL");
		}
	}

	private static void AddNumberAndLetterToRoute(SQLiteConnection cn)
	{
		AddNumberToRoutes(cn);
		AddLetterToRoutes(cn);
		foreach (Route item in cn.Query<Route>("SELECT * FROM Routes WHERE Number IS NULL", Array.Empty<object>()))
		{
			(int, string)? tuple = RouteNameParser.Parse(item.Name);
			if (tuple.HasValue)
			{
				item.Number = tuple.Value.Item1;
				item.Letter = tuple.Value.Item2;
				cn.Update(item);
			}
		}
	}

	private static void AddNumberToRoutes(SQLiteConnection cn)
	{
		if (cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { "Routes", "Number" }) <= 0)
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN Number INTEGER DEFAULT NULL");
		}
	}

	private static void AddLetterToRoutes(SQLiteConnection cn)
	{
		if (cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { "Routes", "Letter" }) <= 0)
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN Letter TEXT DEFAULT NULL");
		}
	}

	private static void CreatePassTables(SQLiteConnection cn)
	{
		cn.CreateTable<Pass>();
		cn.Execute("CREATE TABLE PassRouteLinks (PassId INTEGER NOT NULL,RouteId INTEGER NOT NULL,PRIMARY KEY (PassId, RouteId));");
	}

	private static void AddPassIdToTickets(SQLiteConnection cn)
	{
		if (cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { "Tickets", "PassId" }) <= 0)
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN PassId INTEGER DEFAULT NULL");
		}
	}

	private static void CreateReplenishmentsTable(SQLiteConnection cn)
	{
		cn.CreateTable<Replenishment>();
	}

	private static void CreateActivePassesTable(SQLiteConnection cn)
	{
		cn.CreateTable<ActivePass>();
	}

	private static void AddActivePassIdToTickets(SQLiteConnection cn)
	{
		if (cn.ExecuteScalar<long>("SELECT COUNT(*) FROM pragma_table_info(?) WHERE name = ?", new object[2] { "Tickets", "ActivePassId" }) <= 0)
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN ActivePassId INTEGER DEFAULT NULL");
		}
	}

	private static void AddPriorityAndAlgorithmToPasses(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Passes", "Priority"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN Priority INTEGER DEFAULT 0");
		}
		if (!IsColumnExists(cn, "Passes", "PropertiesAlgorithm"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN PropertiesAlgorithm INTEGER DEFAULT NULL");
		}
	}

	private static void AddExpectedTicketStartDateTimeToTickets(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Tickets", "ExpectedTicketStartDateTime"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN ExpectedTicketStartDateTime INTEGER DEFAULT 0");
		}
	}

	private static void AddDelayedActionAndMinutesAfterActivationToPass(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Passes", "IsDelayedActivation"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN IsDelayedActivation INTEGER DEFAULT 0");
		}
		if (!IsColumnExists(cn, "Passes", "MinutesAfterActivation"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN MinutesAfterActivation INTEGER DEFAULT NULL");
		}
	}

	private static void AddMinDevVerToPass(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Passes", "MinDevVer"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN MinDevVer STRING DEFAULT NULL");
		}
	}

	private static void AddMinDevVerAndPayBySbpToRoute(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Routes", "MinDevVer"))
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN MinDevVer STRING DEFAULT NULL");
		}
		if (!IsColumnExists(cn, "Routes", "PayBySbp"))
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN PayBySbp INTEGER DEFAULT 0");
		}
	}

	private static void AddTicketFields_15(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Tickets", "IsDirectPayment"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN IsDirectPayment INTEGER DEFAULT 0");
		}
		if (!IsColumnExists(cn, "Tickets", "DirectPaymentId"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN DirectPaymentId INTEGER DEFAULT NULL");
		}
		if (!IsColumnExists(cn, "Tickets", "GateUrl"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN GateUrl STRING DEFAULT NULL");
		}
	}

	private static void AddPayBySbpToPass(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Passes", "PayBySbp"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN PayBySbp INTEGER DEFAULT 0");
		}
	}

	private static void AddSubTripPropertiesToRoute(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Routes", "SubTripRequire"))
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN SubTripRequire INTEGER DEFAULT 0");
		}
		if (!IsColumnExists(cn, "Routes", "SubTripAskOnline"))
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN SubTripAskOnline INTEGER DEFAULT 0");
		}
	}

	private static void AddParentRouteIdToRoute(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Routes", "ParentRouteId"))
		{
			cn.Execute("ALTER TABLE Routes ADD COLUMN ParentRouteId INTEGER DEFAULT NULL");
		}
	}

	private static void AddSubTripRequireToPass(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Passes", "SubTripRequire"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN SubTripRequire INTEGER DEFAULT 0");
		}
	}

	private static void AddActiveSbpSubscriptionsTable(SQLiteConnection cn)
	{
		cn.CreateTable<ActiveSbpSubscription>();
	}

	private static void AddExtendedDesctiptionToPass(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Passes", "ExtendedDescription"))
		{
			cn.Execute("ALTER TABLE Passes ADD COLUMN ExtendedDescription STRING DEFAULT NULL");
		}
	}

	private static void AddStopNumbersAndDirectionToTicket(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "Tickets", "InStopNumber"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN InStopNumber INTEGER DEFAULT NULL");
		}
		if (!IsColumnExists(cn, "Tickets", "OutStopNumber"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN OutStopNumber INTEGER DEFAULT NULL");
		}
		if (!IsColumnExists(cn, "Tickets", "IsForwardDirection"))
		{
			cn.Execute("ALTER TABLE Tickets ADD COLUMN IsForwardDirection INTEGER DEFAULT NULL");
		}
	}

	private static void AddCardIncrements(SQLiteConnection cn)
	{
		cn.CreateTable<CardIncrement>();
	}

	private static void AddOrganizationNameToCardIncrements(SQLiteConnection cn)
	{
		if (!IsColumnExists(cn, "CardIncrements", "OrganizationName"))
		{
			cn.Execute("ALTER TABLE CardIncrements ADD COLUMN OrganizationName STRING DEFAULT ''");
		}
	}
}
