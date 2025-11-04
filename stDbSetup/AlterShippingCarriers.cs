// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;

namespace stDbSetup;

public class AlterShippingCarriers(ItemsDbContext dbContext, IEnumerable<ShippingCarriers> trackedCarriers)
{
    public IList<ShippingCarriers> TrackedCarriers { get; set; } = trackedCarriers.ToList();
    public ItemsDbContext _ctx { get; set; } = dbContext;

    public async Task<ItemHeader?> AlterShippingCarrier(ItemHeader header)
    {
        await _ctx.Entry(header).Collection(x => x.ShippingCarriers).LoadAsync();
        if (TrackedCarriers.Count == 0)
        {
            Console.WriteLine("No shipping carriers available.");
            Console.ReadKey(true);
            return null;
        }
        bool done = false;
        while (!done)
        {
            Console.Write($"Enter shipping carrier index (0 to {TrackedCarriers.Count - 1}): ");
            var indexInput = Console.ReadLine();
            if (!int.TryParse(indexInput, out int index) || index < 0 || index >= TrackedCarriers.Count)
            {
                Console.WriteLine("Invalid index. Try again.");
                continue;
            }
            var selectedCarrier = TrackedCarriers[index];
            Console.WriteLine("[1] Alter Name");
            Console.WriteLine("[2] Alter BookingApiUrl");
            Console.WriteLine("[3] Alter DeliveryTypes");
            var fieldInput = Console.ReadLine();
            if (!int.TryParse(fieldInput, out int fieldChoice) || fieldChoice < 1 || fieldChoice > 3)
            {
                Console.WriteLine("Invalid selection. Try again.");
                continue;
            }
            switch (fieldChoice)
            {
                case 1:
                    AlterName(selectedCarrier);
                    break;
                case 2:
                    AlterBookingApiUrl(selectedCarrier);
                    break;
                case 3:
                    await AlterDeliveryTypes(selectedCarrier);
                    break;
            }
            _ctx.Update(selectedCarrier);
            await _ctx.SaveChangesAsync();
            Console.WriteLine("Shipping carrier updated. Press Y to alter another carrier or any other key to exit.");
            var key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Y)
                return header;
        }
        return null;
    }

    private void AlterName(ShippingCarriers carrier)
    {
        Console.Write("Enter new Name: ");
        var newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName))
            carrier.Name = newName;
        else
            Console.WriteLine("Invalid name. No changes made.");
    }

    private void AlterBookingApiUrl(ShippingCarriers carrier)
    {
        Console.Write("Enter new BookingApiUrl: ");
        var newUrl = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newUrl))
            carrier.BookingApiUrl = newUrl;
        else
            Console.WriteLine("Invalid URL. No changes made.");
    }

    private async Task AlterDeliveryTypes(ShippingCarriers carrier)
    {

        await _ctx.Entry(carrier).Collection(x => x.DeliveryTypes).LoadAsync();
        var deliveryTypes = carrier.DeliveryTypes.ToList();
        if (deliveryTypes.Count == 0)
        {
            Console.WriteLine("No delivery types available.");
            return;
        }
        Console.WriteLine("Available Delivery Types:");
        for (int i = 0; i < deliveryTypes.Count; i++)
            Console.WriteLine($"[{i}]: {deliveryTypes[i].Name}");

        Console.Write("Enter delivery type index to add (or leave empty to clear): ");
        var dtInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(dtInput))
        {
            carrier.DeliveryTypes = new List<DeliveryTypes>();
        }
        else if (int.TryParse(dtInput, out int dtIndex) && dtIndex >= 0 && dtIndex < deliveryTypes.Count)
        {
            if (carrier.DeliveryTypes == null)
                carrier.DeliveryTypes = new List<DeliveryTypes>();
            var dt = deliveryTypes[dtIndex];
            if (!carrier.DeliveryTypes.Contains(dt))
                carrier.DeliveryTypes.Add(dt);
        }
        else
        {
            Console.WriteLine("Invalid delivery type index.");
        }
    }
}
