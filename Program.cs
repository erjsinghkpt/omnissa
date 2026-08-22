var devices = new List<Device>
{
	new("LAPTOP-001", "Windows", true),
	new("PHONE-002", "Android", false),
	new("TABLET-003", "iOS", true)
};

var inventory = new DeviceInventory(devices);
var compliantDevices = inventory.GetCompliantDevices();

Console.WriteLine("C# Fundamentals: Device Inventory");
Console.WriteLine("----------------------------------");
Console.WriteLine($"Total devices: {devices.Count}");
Console.WriteLine($"Compliant devices: {compliantDevices.Count}");

foreach (var device in compliantDevices)
{
	Console.WriteLine($"- {device.Name} ({device.Platform})");
}

public sealed record Device(string Name, string Platform, bool IsCompliant);

public sealed class DeviceInventory
{
	private readonly List<Device> devices;

	public DeviceInventory(IEnumerable<Device> devices)
	{
		this.devices = devices.ToList();
	}

	public List<Device> GetCompliantDevices()
	{
		return devices
			.Where(device => device.IsCompliant)
			.OrderBy(device => device.Name)
			.ToList();
	}
}
