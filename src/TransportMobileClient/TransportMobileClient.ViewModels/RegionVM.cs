namespace TransportMobileClient.ViewModels;

public class RegionVM
{
	public int Id { get; }

	public string Name { get; }

	public string DisplayText => $"{Id} - {Name}";

	public RegionVM(int id, string name)
	{
		Id = id;
		Name = name;
	}
}
