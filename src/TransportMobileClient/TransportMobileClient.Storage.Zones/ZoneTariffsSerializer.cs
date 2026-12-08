using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace TransportMobileClient.Storage.Zones;

public static class ZoneTariffsSerializer
{
	private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
	{
		ContractResolver = new DefaultContractResolver(),
		NullValueHandling = NullValueHandling.Ignore
	};

	public static ZoneTariffs Deserialize(string json)
	{
		return JsonConvert.DeserializeObject<ZoneTariffs>(json, Settings);
	}

	public static string Serialize(this ZoneTariffs o)
	{
		return JsonConvert.SerializeObject(o, Settings);
	}
}
