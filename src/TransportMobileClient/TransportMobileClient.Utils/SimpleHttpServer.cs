using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using NLog;
using Server.Client.Models.Data;

namespace TransportMobileClient.Utils;

internal class SimpleHttpServer
{
	public class TicketConfirmedEventArgs
	{
		public int OrderNumber { get; }

		public string ServierId { get; }

		public TicketConfirmedEventArgs(int orderNumber, string servierId)
		{
			OrderNumber = orderNumber;
			ServierId = servierId;
		}
	}

	private static readonly ILogger Log = Logs.Get<SimpleHttpServer>();

	private const string GetLogs = "Logs";

	private const string GetDb = "Db";

	private const string ConfirmPayment = "ConfirmPayment";

	private const string CreateDemoTicktes = "CreateDemoTickets";

	private const string RemoveAllTickets = "RemoveAllTickets";

	private const string AddDemoTariffs = "AddDemoTariffs";

	private readonly Thread _serverThread;

	private readonly string _dataDir;

	private readonly string _logsDir;

	private readonly int _port;

	private readonly HttpListener _listener;

	private volatile bool _isStopped;

	private const string HtmlPageTemplate = "<!doctype html><html><head><meta charset=\"utf-8\"/><title>Ваш Билет</title></head><body>{0}</body></html>";

	public event Action<TicketConfirmedEventArgs> TicketConfirmed;

	public event Action<string> DemoTicketsRequired;

	public event Action RemoveAllTicketsRequired;

	public event Action<TransportData> DemoTariffsRequired;

	public SimpleHttpServer(string path, string logsDir, int port)
	{
		_dataDir = path;
		_logsDir = logsDir;
		_port = port;
		_listener = new HttpListener();
		_listener.Prefixes.Add($"http://*:{port}/");
		_serverThread = new Thread(ListenLoop)
		{
			IsBackground = true
		};
		_serverThread.Start();
	}

	public void Stop()
	{
		_isStopped = true;
		Log.Trace("Aborting listener");
		_listener.Abort();
		Log.Trace("Joining thread");
		_serverThread.Join();
		Log.Trace("Server stopped");
	}

	public void StopSafe()
	{
		try
		{
			Stop();
		}
		catch (Exception value)
		{
			Log.Error(value);
		}
	}

	private void ListenLoop()
	{
		try
		{
			ListentLoopImpl();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Fatal exception, exit from listen thread");
		}
	}

	private void ListentLoopImpl()
	{
		_listener.Start();
		Log.Trace("Server started on port=" + _port);
		while (!_isStopped)
		{
			try
			{
				HttpListenerContext context = _listener.GetContext();
				using (context.Response.OutputStream)
				{
					Process(context);
				}
			}
			catch (Exception value)
			{
				if (!_isStopped)
				{
					Log.Error(value);
				}
			}
		}
	}

	private void Process(HttpListenerContext context)
	{
		if (context.Request.HttpMethod == "GET")
		{
			ProcessGet(context);
		}
		else if (context.Request.HttpMethod == "POST")
		{
			ProcessPost(context);
		}
	}

	private void ProcessGet(HttpListenerContext context)
	{
		string absolutePath = context.Request.Url.AbsolutePath;
		absolutePath = absolutePath.Substring(1);
		if ("Logs".Equals(absolutePath, StringComparison.InvariantCultureIgnoreCase))
		{
			Process_GetLogsDirList(context, _logsDir);
		}
		else if (absolutePath.StartsWith("Logs/", StringComparison.InvariantCultureIgnoreCase))
		{
			if (context.Request.Url.Query == "?save")
			{
				Process_AttachLogFileContent(context, absolutePath);
			}
			else if (absolutePath.EndsWith(".log") || absolutePath.EndsWith(".zip"))
			{
				Process_GetLogsFileContent(context, absolutePath);
			}
		}
	}

	private void Process_GetLogsDirList(HttpListenerContext context, string dirPath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] files = Directory.GetFiles(dirPath, "*.log", SearchOption.TopDirectoryOnly);
		Array.Sort(files);
		string[] array = files;
		foreach (string text in array)
		{
			string text2 = ("Logs/" + text.Replace(dirPath, "")).Replace("//", "/");
			string fileName = Path.GetFileName(text2);
			stringBuilder.Append("<a href=\"" + text2 + "\">" + fileName + "</a>&nbsp;&nbsp;&nbsp;");
			stringBuilder.AppendLine("<a href=\"" + text2 + "?save\">Сохранить</a><br/>");
		}
		string text3 = $"<!doctype html><html><head><meta charset=\"utf-8\"/><title>Ваш Билет</title></head><body>{stringBuilder}</body></html>";
		context.Response.StatusCode = 200;
		context.Response.ContentType = "text/html; charset=utf-8";
		context.Response.ContentLength64 = text3.Length;
		using StreamWriter streamWriter = new StreamWriter(context.Response.OutputStream);
		streamWriter.Write(text3);
	}

	private void Process_GetLogsFileContent(HttpListenerContext context, string filePath)
	{
		string fileName = Path.GetFileName(filePath);
		filePath = Path.Combine(_logsDir, fileName);
		if (!File.Exists(filePath))
		{
			context.Response.StatusCode = 404;
			Log.Trace("File not found");
			return;
		}
		using Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		context.Response.StatusCode = 200;
		context.Response.ContentType = "text/plain; charset=utf-8";
		context.Response.ContentLength64 = stream.Length;
		byte[] array = new byte[102400];
		int count;
		while ((count = stream.Read(array, 0, array.Length)) > 0)
		{
			context.Response.OutputStream.Write(array, 0, count);
		}
	}

	private void Process_AttachLogFileContent(HttpListenerContext context, string filePath)
	{
		string fileName = Path.GetFileName(filePath);
		filePath = Path.Combine(_logsDir, fileName);
		context.Response.StatusCode = 200;
		context.Response.ContentType = "application/octet-stream";
		context.Response.AddHeader("Content-Disposition", "Attachment; filename=\"" + fileName + "\"");
		using Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		context.Response.ContentLength64 = stream.Length;
		byte[] array = new byte[65536];
		int count;
		while ((count = stream.Read(array, 0, array.Length)) > 0)
		{
			context.Response.OutputStream.Write(array, 0, count);
		}
	}

	private void Process_AttachFileContent(HttpListenerContext context, string fileName, Stream s)
	{
		context.Response.StatusCode = 200;
		context.Response.ContentType = "application/octet-stream";
		context.Response.AddHeader("Content-Disposition", "Attachment; filename=\"" + fileName + "\"");
		context.Response.ContentLength64 = s.Length;
		byte[] array = new byte[65536];
		int count;
		while ((count = s.Read(array, 0, array.Length)) > 0)
		{
			context.Response.OutputStream.Write(array, 0, count);
		}
	}

	private void Process_GetHtmlPage(HttpListenerContext context, string resourceName)
	{
		using Stream stream = GetEmbeddedResourceStream(resourceName);
		context.Response.StatusCode = 200;
		context.Response.ContentType = "Content-Type: text/html; charset=utf-8";
		context.Response.ContentLength64 = stream.Length;
		byte[] array = new byte[65536];
		int count;
		while ((count = stream.Read(array, 0, array.Length)) > 0)
		{
			context.Response.OutputStream.Write(array, 0, count);
		}
	}

	private void ProcessPost(HttpListenerContext context)
	{
		string absolutePath = context.Request.Url.AbsolutePath;
		absolutePath = absolutePath.Substring(1);
		if (absolutePath == "ConfirmPayment")
		{
			Process_PostConfirmPayment(context);
		}
		else if (absolutePath == "CreateDemoTickets")
		{
			Process_CreateDemoTickets(context);
		}
		context.Response.Redirect(context.Request.Url.OriginalString);
	}

	private void Process_CreateDemoTickets(HttpListenerContext context)
	{
		NameValueCollection nameValueCollection = ParseQuery(context.Request);
		if (!nameValueCollection["RemoveAllTickets"].IsNullOrEmpty())
		{
			RemoveAllTicketsRequired?.Invoke();
		}
		else if (!nameValueCollection["CreateDemoTickets"].IsNullOrEmpty())
		{
			string text = nameValueCollection["PhoneNumber"];
			if (!text.IsNullOrEmpty())
			{
				DemoTicketsRequired?.Invoke(text);
			}
		}
	}

	private void Process_PostConfirmPayment(HttpListenerContext context)
	{
		NameValueCollection nameValueCollection = ParseQuery(context.Request);
		int.TryParse(nameValueCollection["OrderNumber"], out var result);
		string text = nameValueCollection["ServerId"];
		if (result > 0 && !text.IsNullOrEmpty())
		{
			TicketConfirmed?.Invoke(new TicketConfirmedEventArgs(result, text));
		}
	}

	public static Stream Zip(string[] filesToZip)
	{
		MemoryStream memoryStream = new MemoryStream();
		using (ZipArchive destination = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
		{
			foreach (string text in filesToZip)
			{
				destination.CreateEntryFromFile(text, Path.GetFileName(text), CompressionLevel.Optimal);
			}
		}
		memoryStream.Position = 0L;
		return memoryStream;
	}

	private static NameValueCollection ParseQuery(HttpListenerRequest rq)
	{
		return HttpUtility.ParseQueryString(new StreamReader(rq.InputStream, rq.ContentEncoding).ReadToEnd());
	}

	private static Stream GetEmbeddedResourceStream(string resourceFileName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		List<string> source = (from x in executingAssembly.GetManifestResourceNames()
			where x.EndsWith(resourceFileName, StringComparison.OrdinalIgnoreCase)
			select x).ToList();
		return executingAssembly.GetManifestResourceStream(source.Single());
	}
}
