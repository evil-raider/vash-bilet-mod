using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace TransportMobileClient.Services.Support;

internal class LogsReader : ILogsReader
{
	public async Task<byte[]> ReadZipped()
	{
		string[] files = Directory.GetFiles(App.LogsDir, "YoutTicket*.log");
		using MemoryStream memoryStream = new MemoryStream();
		using (ZipArchive zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
		{
			string[] array = files;
			foreach (string path in array)
			{
				ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry(Path.GetFileName(path));
				using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using Stream entryStream = zipArchiveEntry.Open();
				await fileStream.CopyToAsync(entryStream).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return memoryStream.ToArray();
	}
}
