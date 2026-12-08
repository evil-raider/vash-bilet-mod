using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TransportMobileClient.Utils;
using TransportMobileClient.ViewModels;

namespace TransportMobileClient.Services.BankList;

public class BankListLoader : IBankListLoader
{
	private record RootDto(List<RootDto.Item> Dictionary)
	{
		public record Item(string BankName, string Schema);
	}

	public Task<List<BankVM>> Load()
	{
		return Task.Run(() =>
		{
			RootDto rootDto = Deserialize(typeof(BankListLoader).GetResourceUtf8("c2bmembers.json"));
			List<BankVM> list = new List<BankVM>();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (RootDto.Item item in rootDto.Dictionary)
			{
				if (hashSet.Add(item.Schema))
				{
					list.Add(new BankVM(list.Count + 1, item.BankName, item.Schema));
				}
			}
			return list;
		});
	}

	private static RootDto Deserialize(string json)
	{
		return JsonConvert.DeserializeObject<RootDto>(json, new JsonSerializerSettings
		{
			ContractResolver = new DefaultContractResolver
			{
				NamingStrategy = new CamelCaseNamingStrategy()
			}
		});
	}
}
