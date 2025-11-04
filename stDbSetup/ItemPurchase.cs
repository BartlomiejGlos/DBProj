// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup;

using System.Text;

internal class ItemPurchase
{
    private List<UserTransactions>? _transactions;
    private OrderDetails? _orderDeits;
    private ShippingDetails? _shippingDeits;
    private User _currentUser;
    private double _purchaseTotal;
    private ItemsDbContext _context;

    public async Task<ItemPurchase?> InitAsync(
        ItemsDbContext cntx,
        IEnumerable<ItemHeader> headers,
        User user,
        ShippingCarriers carrier,
        Location deliveryLoc,
        string delInst,
        Dictionary<ItemHeader, int> itemQuantities)
    {
        _context = cntx;
        _currentUser = user;
        if(await CreateDelivery(headers.ToList(), carrier, deliveryLoc, delInst) is null)
        {
            Helpers.ExceptionMessage("Couldn't create delivery");
            return null;
        }
        if(!(await CreateOrder(itemQuantities, deliveryLoc.Country)))
        {
            Helpers.ExceptionMessage("Couldn't create order");
            _context.Remove(_shippingDeits);
            return null;
        }
        await _context.SaveChangesAsync();
        return this;
    }
    private async Task<bool> CreateOrder(Dictionary<ItemHeader, int> quantities, Country purchaseCountry)
    {
        var grouped =
            quantities.Where(x => x.Key.RegisteredVATs
            .Any(x => x.Country.Id == purchaseCountry.Id))
            .GroupBy(x => x.Key.RegisteredVATs
            .First(x => x.Country.Id == purchaseCountry.Id))
            .ToList();

        List<ItemsOrderQuantity> quants = new();
        foreach(var group in grouped)

        {
            double groupTotal = 0.0d;
            if(group.ToList().Count > 0)
            foreach(var item in group)
            {
                quants.Add(new ItemsOrderQuantity()
                {
                    ItemHeader = item.Key,
                    Quantity = item.Value
                });
                groupTotal += (item.Value * item.Key.UnitPrice) * (1 + (group.Key.VATValue / 100));
            }
            _purchaseTotal += groupTotal;
        }
        _context.OrderDetails.Add(
            new()
            {
                OrderShippingDetails = _shippingDeits,
                ItemsOrderQuantities = quants,
                AdditionalFees = 0,
                AdditionalFeesDescription = "none",
                PurchaseTotal = _purchaseTotal,
                PurchaseDate = DateTime.Now,
                Users = _currentUser,
                TransactionTotal = _purchaseTotal + _shippingDeits.ShippingPrice
            }
            );
        try {
            await _context.SaveChangesAsync();
            _orderDeits = (await _context.OrderDetails
                .Where(x => x.OrderShippingDetails.Id == _shippingDeits.Id)
                .ToListAsync())
                .FirstOrDefault();
            if (_orderDeits is null)
                return false;
            var headerSeller = await _context.ItemHeaders
                .Include(x => x.Sellers)
                .Where(x=> quantities.Keys.Select(y=> y.Id).Contains(x.Id))
                .ToListAsync();
                
            foreach(var pair in quantities)
            {
                _context.Add(new UserTransactions()
                {
                    TransactionTime = _orderDeits.PurchaseDate,
                    TransactionScore = (byte)'U',
                    OrderDetails = [_orderDeits],
                    Sellers = pair.Key.Sellers,
                    Users = _currentUser
                });
                await _context.SaveChangesAsync();
            }
            return true;
        }catch(Exception exc)
        {
            Console.WriteLine(exc.Message + exc.InnerException ? .Message);
            return false;
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }
    }
    private async Task<List<Location>> GetItemLocations(ItemHeader itemHeader)
    {
        if (itemHeader.Locations is null)
            return await _context.Locations
                            .Where(x => itemHeader.Id == x.Id).ToListAsync();
        return itemHeader.Locations.ToList();
    }
    //User must display their country of connection -> only display items with VAT item for that country
    // if user changes delivery country to not the current connection the VAT changes to that country.

    public async Task<ShippingDetails?> CreateDelivery(
        List<ItemHeader> headers,
        ShippingCarriers shippingCarrier,
        Location deliveryLocation,
        string deliveryInstruc)
    {
        var pickupLocations = new Dictionary<ItemHeader, List<Location>>();
        List<Location> locations = new();
        foreach(var item in headers)
        {
            var locs = await GetItemLocations(item);
            var exists = locs
                .Select(x => x.Country.Id == deliveryLocation.Country.Id)
                .Any();
            var location = (exists) ? locs.First(x => x.Country.Id == deliveryLocation.Country.Id)//hangs/dies here?
                                      : locs.FirstOrDefault();

            if (pickupLocations.TryAdd(item, new())){
                pickupLocations.TryGetValue(item, out locations);
                locations.Add(location);
            }
            else
            {
                pickupLocations.TryGetValue(item, out locations);
                locations.Add(location);
            }
        }
        StringBuilder pickupInstructions = new();
        string guid = Guid.NewGuid().ToString();
        List<Location> addLocations = new();
        foreach (var items in pickupLocations.ToList())
        {
            foreach(var loc in items.Value)
            {
                pickupInstructions.Append($"[PickUpAddress]: {loc.Adress}\n[PackageId]: {guid}:\n [DeliveryAddres]: {deliveryLocation.Adress}");
                addLocations.Add(loc);
            }
        }
        _context.Add(new ShippingDetails()
        {
            ShippingCarrier = shippingCarrier,
            ShippingDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3)),
            DeliveryLocation = deliveryLocation,
            DeliveryInstructions = deliveryInstruc,
            ShippingPrice = this.CalculateShippingTotal(locations),
            PickupLocations = addLocations,
            TrackingNumber = guid,
            PickupInstructions = pickupInstructions.ToString()
        });
        try { 
        await _context.SaveChangesAsync();
            _shippingDeits = (await _context.ShippingDetails.Where(x => x.TrackingNumber == guid).ToListAsync())
                .FirstOrDefault();
            return _shippingDeits;
        }catch(Exception exc)
        {
            Console.WriteLine(exc.Message + "\n " + exc.InnerException.Message);
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }
        return null;
    }

    public void DisplayResultTotal()
    {
        
    }
    public ItemPurchase(ItemsDbContext context, User user)
    {
        _context = context;
        _currentUser = user;
    }
    private double CalculateShippingTotal(IEnumerable<Location> locations)
    {
        Random rand = new Random();
        double res = 0.00;
        int mantissa = 0;
        foreach(var i in locations)
        {
            res += rand.Next(50, 250);
        }
        mantissa += rand.Next(69, 99);
        var stringi = "." + mantissa.ToString();
        double parsed = 0;
        res += double.Parse(stringi);
        return res;
    }
    public async Task<List<OrderDetails>> GetOrderHistory(User _currentUser)
    {
        return await _context.OrderDetails
            .Where(x => x.Users.Id == _currentUser.Id)
            .Include(x=> x.UserTransactions)
                 .ThenInclude(x=> x.Sellers)
            .Include(x=> x.OrderShippingDetails)
                .ThenInclude(x=> x.ShippingCarrier)
            .Include(x=> x.OrderShippingDetails)
                .ThenInclude(x=> x.PickupLocations)
            .Include(x=> x.OrderShippingDetails)
                .ThenInclude(x=> x.DeliveryLocation)
            .Include(x=> x.ItemsOrderQuantities)
                .ThenInclude(x=> x.ItemHeader)
                    .ThenInclude(x=> x.Item)
            .ToListAsync();
    }
}   

