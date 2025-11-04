// See https://aka.ms/new-console-template for more information
using System.Data.Common;
using DBModel;
using DBModel.Models;
using System.Text.Json;
using stDbSetup.GPCExcavate;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client;
using System.Reflection;
using System.Transactions;
using System.Collections.Immutable;
using MathNet.Numerics.LinearAlgebra.Factorization;
using System.Runtime.Versioning;
using System.Text;



public static class LooseHelpers
{
    public static StringBuilder ConstructString(GPCClassifications classifications, int len)
    {
        var prepend = new StringBuilder();
        prepend.Insert(0, "\t", len);
        foreach (var a in classifications.Child)
        {
            var currLine = (a.Child.GPCID.ToString() + $"\t{a.Child.GPCName}\n");
            prepend.Append(currLine);
            if(a.Child != null)
            prepend.Append(ConstructString(a.Child, len+1));
        }
        return prepend;
    }

    public static async Task DisplayChildren()
    {
        var ctx = new ItemsDbContext();

        var res = await ctx.GPCClassification
            .Where(x => x.Child != null && x.Child.Any(x => x.Child != null))
            .Take(10)
            .Include(x => x.Child)
            .ThenInclude(x => x.Child)
            .ThenInclude(x => x.Child)
            .ThenInclude(x => x.Child)
            .ThenInclude(x => x.Child)
            .ThenInclude(x => x.Child)
            .Distinct()
            .OrderByDescending(x => x.GPCID)
            .ToListAsync();
        var other = await ctx.GPCClassification
            .Where(x => x.GPCID == 70000000)
            .Include(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ThenInclude(x=> x.Child)
            .ToListAsync();
        
            var a = new StringBuilder()
            .AppendLine(other.First().GPCID.ToString() + $"\t\t{other.First().GPCName}\n");
        a.Append(ConstructString(other.First(), 1));
        Console.WriteLine(a.ToString());

        Console.WriteLine((other.FirstOrDefault().GPCID.ToString() ?? "null"));
        StringBuilder sb = new();
        foreach (var groupin in res)
        {
            var display = new StringBuilder()
                .AppendLine(groupin.GPCID.ToString() + $"\t\t{groupin.GPCName}\n");
            sb.Append(ConstructString(groupin, 0));
        }
        Console.WriteLine(sb);
    }
    public static async Task<GPCItems?> DeserializeGPCDoc()
    {
        var json = await JsonDocument.ParseAsync(
        new FileStream("C:\\Users\\Bartek\\source\\repos\\stDbSetup\\stDbSetup\\Assets\\GPC as of November 2024 v20241202 GB.json", FileMode.Open, FileAccess.Read));
        return JsonSerializer.Deserialize<GPCItems>(json, JsonSerializerOptions.Default);
    }

public static async Task Run()
{

    var result = await DeserializeGPCDoc();
    int taskCounter = 0;
    Stopwatch sw = new Stopwatch();
    if(result is null)
    {
        Console.WriteLine("somethings fucking off");
    }
    sw.Start();
    foreach(var child in result.Schema)
    {
        AddChildrenJunct(0, child, new ItemsDbContext(), sw, taskCounter, 0);
        taskCounter++;
    }

}
    static async Task AddIfNotExists(Schema schema, ItemsDbContext context)
    {
        if((await context.GPCClassification.FirstOrDefaultAsync(x=> x.GPCID == (long)schema.Code)) == null){
            context.GPCClassification.Add(new GPCClassifications()
            {
                GPCID = (long)schema.Code,
                GPCName = schema.Title,
                Description = schema.Definition + ((schema.DefinitionExcludes is null) ? "" : $" Excludes: {schema.DefinitionExcludes}")
            });
        }
        await context.SaveChangesAsync();
    }
static void EnumerateChildred(IEnumerable<GPCSelfJunction> c, int level)
{
    string tabs = "";
    for (int i = 0; i <= level; i++)
    {
        tabs += "\t";
    }
    foreach (var b in c)
    {
        if (b.Child is not null)
        {
            Console.WriteLine(tabs + b.Child.GPCName + "\t" + b.Child.GPCID);
            if (b.Child.Child is not null)
                EnumerateChildred(b.Child.Child, level + 1);
        }
    }
}
static async Task<int?> AddChildren(IEnumerable<Schema>? schema, ItemsDbContext context, Stopwatch watch, int taskNumber, int generation)
{
    if (schema is null) return null;

    int taskCounter = 0;
    var res = Excavate(schema,context);
    var saveres = await context.SaveChangesAsync();
    Console.WriteLine("Started new Batch: TaskNumber ::G{0} : {1} -> T:: {2}", generation, taskNumber, watch.Elapsed);
    
    if (saveres >= 0)
    {
        foreach(var item in res)
        {
            taskCounter++;
            Console.WriteLine("TaskNumber: G{0}::{1} -> Finnshed T - {2}s", generation, taskNumber + taskCounter, watch.Elapsed);
            await AddChildren(item, context, watch, taskNumber + taskCounter, generation++);
        }
        return 1;
    }
    return -1;
}
static int AddChildrenJunct(
    long? gpcId,
    Schema schema,
    ItemsDbContext context,
    Stopwatch watch,
    int taskNumber,
    int generation)
{
    Schema nullCoa = new Schema()
    {
        Code = 0
    };
        if (schema is null) return -1;
    
    int taskCounter = 0;
    Console.WriteLine("Started new Batch: TaskNumber ::G{0} : {1} -> T:: {2}", generation, taskNumber, watch.Elapsed);
    var res = ExcavateChildren(schema, context);
    var saveres = context.SaveChanges();

    if (res is not null)
    {
        int i = 0;
        foreach (var item in res)
        {
            i++;
            taskCounter++;
                var sc = schema.Code;
            AddChildrenJunct((long)sc, item, context, watch, taskNumber + taskCounter, generation);
        }
        Console.WriteLine("TaskNumber: G{0}::{1} -> Finnshed T - {2}s", generation, taskNumber + taskCounter, watch.Elapsed);
        return 1;
    }
    return -1;
}

static long HowManyGPCItems(IEnumerable<Schema> schema)
{
    long i = 0;
    foreach(var x in schema)
    {
        i++;
        if(x.Childs != null)
        {
            i += HowManyGPCItems(x.Childs);
        }
    }
    return i;
}
static IEnumerable<IEnumerable<Schema>> Excavate(IEnumerable<Schema> schema, ItemsDbContext context)
{
    List<IEnumerable<Schema>> childSchemas = new List<IEnumerable<Schema>>();
    foreach (var a in schema)
    {
        if (context.GPCClassification.FirstOrDefault(x=> x.GPCID == (long)a.Code) == null)
        {
            context.Add(new GPCClassifications()
            {
                GPCID = (long)a.Code,
                GPCName = a.Title,
                Description = a.Definition + ((a.DefinitionExcludes is null) ? "" : (" Excludes: " + a.DefinitionExcludes))
            });
        }
        if(a.Childs is not null)
        childSchemas.Add(a.Childs);
    }
    return childSchemas;
}
static IEnumerable<Schema> ExcavateChildren(Schema parent, ItemsDbContext context)
{
    GPCClassifications nullCoa = new()
    {
        GPCID = 0
    };
    List<Schema>? children = new List<Schema>();
    var gpcParent = context.GPCClassification.Where(x => x.GPCID == (long)parent.Code).FirstOrDefault();
    foreach (var a in parent.Childs)
    {
        GPCClassifications? child = null;
        if ((child = context.GPCClassification.FirstOrDefault(x => x.GPCID == (long)a.Code)) != null
            && context.GPCClassification.FirstOrDefault(x=> x.GPCID == (long)parent.Code) != null)
        {
            var junction = new GPCSelfJunction()
            {
                Parent = gpcParent,
                Child = child
            };
            if (!context.GPCJunction
                .Include(x=> x.Parent)
                .Include(x=> x.Child).
                Any(x=> x.Parent != null && x.Parent.GPCID == (gpcParent ?? nullCoa).GPCID
            && x.Child != null && x.Child.GPCID == junction.Child.GPCID))
            context.Add(junction);
            children.Add(a);
        }
    }
        return children;
}
    public static class MyDbSeeder
    {
        public static async Task SeedData(ItemsDbContext context)
        {
            // Avoid duplicate seeding if data already exists:
            if (context.ItemHeaders.Any() || context.Items.Any())
            {
                return; // Already seeded or partially seeded
            }

            // --- 1) Create discount targets (2 examples)
            var discountTargets = new[]
            {
            new DiscountTargets
            {
                TargetPropertyName = "Shipping"
            },
            new DiscountTargets
            {
                TargetPropertyName = "ItemPrice"
            }
        };

            var items = new List<Item>();
            for (int i = 1; i <= 15; i++)
            {
                items.Add(new Item
                {
                    GUID = Guid.NewGuid().ToString(),
                    ItemName = $"Test Item {i}",
                    MediaSetURL = "http://example.com/media/item{i}",
                    ItemSpecificDescription = $"Description for Item {i}",
                    UnitStock = 100 + i,
                    ItemsPerUnit = 1
                });
            }
            var random = new Random();
            var itemHeaders = new List<ItemHeader>();
            for (int i = 1; i <= 10; i++)
            {
                var pickedItem = items[random.Next(items.Count)];

                itemHeaders.Add(new ItemHeader
                {
                    FK_ItemId = 0,
                    VATLessSaleAvailable = (i % 2 == 0),
                    PostTitle = $"Header {i}",
                    ThumbnailURL = null,
                    ShipmentAvailable = (i % 3 == 0),
                    ItemAdress = $"123 Fake St Apt {i}",
                    ListedDate = DateTime.Now.AddDays(-i),
                    DeListDate = DateTime.Now.AddDays(i),
                    FK_VatId = 0,  
                    Item = pickedItem
                });
            }

            var sellerDiscount1 = new SellerDiscounts
            {
                DiscountCode = "DISC10",
                DiscountAmount = 10,
                IsPercantageDiscount = true,
                ApplicableTimeStart = DateTime.Now,
                ApplicableTimeEnd = DateTime.Now.AddDays(7),

                DiscountTarget = discountTargets[0] 
            };
            var sellerDiscount2 = new SellerDiscounts
            {
                DiscountCode = "DISC25",
                DiscountAmount = 25,
                IsPercantageDiscount = false,
                ApplicableTimeStart = DateTime.Now,
                ApplicableTimeEnd = DateTime.Now.AddDays(14),
                DiscountTarget = discountTargets[1] 
            };

            var applicable1 = new ApplicableDiscountsItemHeaders
            {
                ItemHeader = itemHeaders[0],
                SellerDiscounts = sellerDiscount1
            };
            var applicable2 = new ApplicableDiscountsItemHeaders
            {
                ItemHeader = itemHeaders[1],
                SellerDiscounts = sellerDiscount2
            };
            context.Add(new Seller()
            {
                Fk_UserId = 1,
                SellerScore = 'A',
                ItemHeaders = [itemHeaders[0], itemHeaders[1]],
                Discounts = [sellerDiscount1]
            });
            context.Add(new Seller()
            {
                Fk_UserId = 2,
                SellerScore = 'B',
                ItemHeaders = [itemHeaders[3], itemHeaders[4], itemHeaders[5]],
                Discounts = [sellerDiscount2]
            });

            context.AddRange(items);
            context.AddRange(itemHeaders);
            context.AddRange(discountTargets);
            context.AddRange(sellerDiscount1, sellerDiscount2);
            context.AddRange(applicable1, applicable2);
            await context.SaveChangesAsync();

        }
        
        public static object ItemsWithDiscounts(ItemsDbContext context)
        {
            return new object();
        }
        public static async Task AddSelfPickup(ItemsDbContext context)
        {
            context.ShippingCarriers.Add(new ShippingCarriers()
            {
                Name = "Self Pickup",
                DeliveryTypes = [new DeliveryTypes() { Name = "Self Pickup" }]
            });
        }
        public static async Task SeedImproved()
        {


        var context = new ItemsDbContext();
        var takes = await context.DiscountTargets.Take(2).ToListAsync();
        var users = await context.Users.Take(5).ToListAsync();
        await context.SaveChangesAsync();
        var sellers = await context.Sellers.Take(5).ToListAsync();
        var items = await context.ItemHeaders.Take(10).Include(x=> x.Sellers).ToListAsync();
        int k = 0;
        var sellerDiscount1 = new SellerDiscounts
        {
            DiscountCode = "DISC10",
            DiscountAmount = 10,
            IsPercantageDiscount = true,
            ApplicableTimeStart = DateTime.Now,
            ApplicableTimeEnd = DateTime.Now.AddDays(7),

            DiscountTarget = takes[0],
            Sellers = [sellers[0], sellers[1]],
        };
        var sellerDiscounts = new List<ApplicableDiscountsItemHeaders>();
        var sellerDiscount2 = new SellerDiscounts
        {
            DiscountCode = "DISC25",
            DiscountAmount = 25,
            IsPercantageDiscount = false,
            ApplicableTimeStart = DateTime.Now,
            ApplicableTimeEnd = DateTime.Now.AddDays(14),

            DiscountTarget = takes[1],
            Sellers = [sellers[1], sellers[2]]
        };
        sellerDiscounts.AddRange([
            new ApplicableDiscountsItemHeaders() {
            ItemHeader = items[5],
            SellerDiscounts = sellerDiscount1

        }, new ApplicableDiscountsItemHeaders()
        {
            ItemHeader = items[2],
            SellerDiscounts = sellerDiscount2
        }]);


        context.SellerDiscounts.AddRange([sellerDiscount1, sellerDiscount2]);

        await context.SaveChangesAsync();
        var res = await context.SellerDiscounts
            .Include(x=> x.Sellers)
            .ThenInclude(x=> x.ItemHeaders).Take(2).ToListAsync();

            foreach(var i in res)
            {
                Console.WriteLine(i.Id);
                if(i.Sellers is not null)
                {
                    foreach(var a in sellers)
                    {
                        Console.WriteLine($"SellerId: {a.Id}");
                    }
                }
            }
        }
        public static void ClearDatabase()
        {
            var ctx = new ItemsDbContext();
            ctx.Countries.ExecuteDelete();
            ctx.OrderDetails.ExecuteDelete();
            ctx.Transactions.ExecuteDelete();
            ctx.ApplicableDiscountsItemHeaders.ExecuteDelete();
            ctx.AppliedDiscounts.ExecuteDelete();
            ctx.Currency.ExecuteDelete();
            ctx.Deliveries.ExecuteDelete();
            ctx.DeliveryTypes.ExecuteDelete();
            ctx.DiscountTargets.ExecuteDelete();
            ctx.GlobalizationLanguages.ExecuteDelete();
            ctx.ItemsOrderQuantities.ExecuteDelete();
            ctx.Locations.ExecuteDelete();
            ctx.OrderDetails.ExecuteDelete();
            ctx.SellerDiscounts.ExecuteDelete();
            ctx.ShippingCarriers.ExecuteDelete();
            ctx.ShippingDetails.ExecuteDelete();
            ctx.Transactions.ExecuteDelete();
            ctx.ItemHeaders.ExecuteDelete();
            ctx.Items.ExecuteDelete();
            ctx.Users.ExecuteDelete();
            ctx.Sellers.ExecuteDelete();
            ctx.Vats.ExecuteDelete();
        }
        public static async Task Seed2()
        {
            var ctx = new ItemsDbContext();

            // Seed Countries
            List<Country> countries = new();
            countries.AddRange([
                new Country() { Name = "Sweden" },
        new Country() { Name = "United Kingdom" },
        new Country() { Name = "United States" },
        new Country() { Name = "Germany" },
        new Country() { Name = "France" },
        new Country() { Name = "Spain" },
        new Country() { Name = "Italy" }
            ]);
            ctx.AddRange(countries);
            await ctx.SaveChangesAsync();
            var cts = await ctx.Countries.ToListAsync();

            // Seed VATs for each country
            List<VAT> vats = new([
                // Sweden VATs
                new VAT(){ Juristdiction = "Sweden", VATValue = 25.0D, Country = cts.First(c => c.Name == "Sweden"), VATType = "Default" },
        new VAT(){ Juristdiction = "Sweden", VATValue = 12.0D, Country = cts.First(c => c.Name == "Sweden"), VATType = "Reduced" },
        new VAT(){ Juristdiction = "Sweden", VATValue = 6.0D,  Country = cts.First(c => c.Name == "Sweden"), VATType = "Further Reduced" },
        // United Kingdom VATs
        new VAT(){ Juristdiction = "United Kingdom", VATValue = 20.0D, Country = cts.First(c => c.Name == "United Kingdom"), VATType = "Default" },
        new VAT(){ Juristdiction = "United Kingdom", VATValue = 5.0D,  Country = cts.First(c => c.Name == "United Kingdom"), VATType = "Reduced" },
        new VAT(){ Juristdiction = "United Kingdom", VATValue = 0.0D,  Country = cts.First(c => c.Name == "United Kingdom"), VATType = "Further Reduced" },
        // United States VAT (using placeholder sales tax)
        new VAT(){ Juristdiction = "United States", VATValue = 7.5D,  Country = cts.First(c => c.Name == "United States"), VATType = "Default" },
        // Germany VATs
        new VAT(){ Juristdiction = "Germany", VATValue = 19.0D, Country = cts.First(c => c.Name == "Germany"), VATType = "Default" },
        new VAT(){ Juristdiction = "Germany", VATValue = 7.0D,  Country = cts.First(c => c.Name == "Germany"), VATType = "Reduced" },
        // France VATs
        new VAT(){ Juristdiction = "France", VATValue = 20.0D, Country = cts.First(c => c.Name == "France"), VATType = "Default" },
        new VAT(){ Juristdiction = "France", VATValue = 5.5D,  Country = cts.First(c => c.Name == "France"), VATType = "Reduced" },
        // Spain VATs
        new VAT(){ Juristdiction = "Spain", VATValue = 21.0D, Country = cts.First(c => c.Name == "Spain"), VATType = "Default" },
        new VAT(){ Juristdiction = "Spain", VATValue = 10.0D, Country = cts.First(c => c.Name == "Spain"), VATType = "Reduced" },
        // Italy VATs
        new VAT(){ Juristdiction = "Italy", VATValue = 22.0D, Country = cts.First(c => c.Name == "Italy"), VATType = "Default" },
        new VAT(){ Juristdiction = "Italy", VATValue = 10.0D, Country = cts.First(c => c.Name == "Italy"), VATType = "Reduced" }
            ]);
            ctx.AddRange(vats);
            await ctx.SaveChangesAsync();
            var vts = await ctx.Vats.ToListAsync();

            // Seed Delivery Types
            var dTypes = new List<DeliveryTypes>([
                new DeliveryTypes(){ Name = "Self Pickup" },
        new DeliveryTypes(){ Name = "Home Delivery" },
        new DeliveryTypes(){ Name = "Curb Side" },
        new DeliveryTypes(){ Name = "Carry In" },
        new DeliveryTypes(){ Name = "Mailbox" },
        new DeliveryTypes(){ Name = "Heavy Delivery" },
        new DeliveryTypes(){ Name = "Drone Delivery" },
        new DeliveryTypes(){ Name = "Locker Pickup" }
            ]);
            ctx.DeliveryTypes.AddRange(dTypes);
            await ctx.SaveChangesAsync();
            var dtps = await ctx.DeliveryTypes.ToListAsync();

            // Seed Shipping Carriers
            List<ShippingCarriers> carriers = new([
                new ShippingCarriers(){
            Name = "NoCarrier",
            BookingApiUrl = "?",
            DeliveryTypes = [ dtps[1], dtps[2], dtps[3] ]
        },
        new ShippingCarriers(){
            Name = "Bring",
            BookingApiUrl = "Bring.com/example",
            DeliveryTypes = [ dtps[2], dtps[3] ]
        },
        new ShippingCarriers(){
            Name = "DHL",
            BookingApiUrl = "dhl.com/example",
            DeliveryTypes = [ dtps[2] ]
        },
        new ShippingCarriers(){
            Name = "PostNord",
            BookingApiUrl = "postnord.com/example",
            DeliveryTypes = [ dtps[1], dtps[4], dtps[5] ]
        },
        // Additional carriers
        new ShippingCarriers(){
            Name = "FedEx",
            BookingApiUrl = "fedex.com/api",
            DeliveryTypes = [ dtps[1], dtps[6] ]
        },
        new ShippingCarriers(){
            Name = "UPS",
            BookingApiUrl = "ups.com/api",
            DeliveryTypes = [ dtps[1], dtps[7] ]
        }
            ]);
            await ctx.ShippingCarriers.AddRangeAsync(carriers);
            await ctx.SaveChangesAsync();
            var crrirs = await ctx.ShippingCarriers.ToListAsync();

            // Seed Locations (existing plus additional for new countries)
            List<Location> locations = new([
                // Sweden & United Kingdom locations
                new Location(){ Adress = "DoeStreet 13, 332 32, Sweden", Country = cts.First(c => c.Name=="Sweden"), Lattitude = 1212.12312D, Longitude = 3112.120232D },
        new Location(){ Adress = "JaneStreet 14, 332 52, Sweden", Country = cts.First(c => c.Name=="Sweden"), Lattitude = 43223.23422D, Longitude = 34220.3424D },
        new Location(){ Adress = "JohnStreet 19, 332 72, Sweden", Country = cts.First(c => c.Name=="Sweden"), Lattitude = 43223.23422D, Longitude = 34220.3424D },
        new Location(){ Adress = "WhaStreet 19, 432-72, United-Kingdom", Country = cts.First(c => c.Name=="United Kingdom"), Lattitude = 3043.23422D, Longitude = 3490.3424D },
        new Location(){ Adress = "SuhStreet 1, 432-723, United-Kingdom", Country = cts.First(c => c.Name=="United Kingdom"), Lattitude = 12043.23422D, Longitude = 4490.3424D },
        new Location(){ Country = cts.First(c => c.Name=="United Kingdom"), Lattitude = 1043.23422D, Longitude = 490.3424D, Adress = "LohStreet 5, 493-123, United-Kingdom" },
        // United States locations
        new Location(){ Adress = "123 Main St, Anytown, USA", Country = cts.First(c => c.Name=="United States"), Lattitude = 40.7128D, Longitude = -74.0060D },
        new Location(){ Adress = "456 Elm St, Somewhere, USA", Country = cts.First(c => c.Name=="United States"), Lattitude = 34.0522D, Longitude = -118.2437D },
        // Germany locations
        new Location(){ Adress = "Musterstraße 1, 10115 Berlin, Germany", Country = cts.First(c => c.Name=="Germany"), Lattitude = 52.5200D, Longitude = 13.4050D },
        new Location(){ Adress = "Beispielweg 5, 80331 München, Germany", Country = cts.First(c => c.Name=="Germany"), Lattitude = 48.1351D, Longitude = 11.5820D },
        // France locations
        new Location(){ Adress = "10 Rue de Rivoli, 75004 Paris, France", Country = cts.First(c => c.Name=="France"), Lattitude = 48.8566D, Longitude = 2.3522D },
        new Location(){ Adress = "20 Avenue des Champs-Élysées, 75008 Paris, France", Country = cts.First(c => c.Name=="France"), Lattitude = 48.8566D, Longitude = 2.3522D },
        // Spain location
        new Location(){ Adress = "Calle de Alcalá, 28014 Madrid, Spain", Country = cts.First(c => c.Name=="Spain"), Lattitude = 40.4168D, Longitude = -3.7038D },
        // Italy location
        new Location(){ Adress = "Via Roma, 00184 Rome, Italy", Country = cts.First(c => c.Name=="Italy"), Lattitude = 41.9028D, Longitude = 12.4964D }
            ]);
            ctx.Locations.AddRange(locations);
            await ctx.SaveChangesAsync();
            var lcs = await ctx.Locations.ToListAsync();

            // Seed Users (existing plus additional)
            List<User> users = new([
                new User(){ ISBuisness = false, password = "Test2323", Locations = [ lcs[0] ], UserEmail = "jhon.doe@example.com", UserPhoneNumber = "07339243233" },
        new User(){ ISBuisness = false, password = "Test2323", Locations = [ lcs[0] ], UserEmail = "jhonson.doe@example.com", UserPhoneNumber = "07335443233" },
        new User(){ ISBuisness = false, password = "Test2323", Locations = [ lcs[2] ], UserEmail = "jane.doe@example.com", UserPhoneNumber = "07534223445" },
        new User(){ ISBuisness = false, password = "Alpha1234", Locations = new List<Location>{ lcs[1] }, UserEmail = "jane.smith@example.com", UserPhoneNumber = "07123456789" },
        new User(){ ISBuisness = true, password = "Beta5678", Locations = new List<Location>{ lcs[2] }, UserEmail = "owner@businessco.com", UserPhoneNumber = "07234567890" },
        new User(){ ISBuisness = false, password = "Gamma9012", Locations = new List<Location>{ lcs[3] }, UserEmail = "michael.jones@example.com", UserPhoneNumber = "07345678901" },
        new User(){ ISBuisness = true, password = "Delta3456", Locations = new List<Location>{ lcs[4] }, UserEmail = "enterprise@example.com", UserPhoneNumber = "07456789012" },
        new User(){ ISBuisness = false, password = "Epsilon7890", Locations = new List<Location>{ lcs[5] }, UserEmail = "sarah.connor@example.com", UserPhoneNumber = "07567890123" },
        new User(){ ISBuisness = false, password = "Zeta2345", Locations = new List<Location>{ lcs[5] }, UserEmail = "peter.parker@example.com", UserPhoneNumber = "07678901234" },
        // Additional users from new countries
        new User(){ ISBuisness = false, password = "Theta1111", Locations = new List<Location>{ lcs[6] }, UserEmail = "alice@example.com", UserPhoneNumber = "07712345678" },
        new User(){ ISBuisness = false, password = "Iota2222", Locations = new List<Location>{ lcs[7] }, UserEmail = "bob@example.com", UserPhoneNumber = "07812345679" },
        new User(){ ISBuisness = false, password = "Kappa3333", Locations = new List<Location>{ lcs[8] }, UserEmail = "charlie@example.com", UserPhoneNumber = "07912345670" },
        new User(){ ISBuisness = false, password = "Lambda4444", Locations = new List<Location>{ lcs[10] }, UserEmail = "diana@example.com", UserPhoneNumber = "07012345671" },
        new User(){ ISBuisness = false, password = "Mu5555", Locations = new List<Location>{ lcs[11] }, UserEmail = "eva@example.com", UserPhoneNumber = "07112345672" },
        new User(){ ISBuisness = false, password = "Nu6666", Locations = new List<Location>{ lcs[12] }, UserEmail = "frank@example.com", UserPhoneNumber = "07212345673" },
        new User(){ ISBuisness = false, password = "Xi7777", Locations = new List<Location>{ lcs[13] }, UserEmail = "grace@example.com", UserPhoneNumber = "07312345674" }
            ]);
            ctx.Users.AddRange(users);
            await ctx.SaveChangesAsync();
            var usrs = await ctx.Users
                .Include(x => x.Locations)
                .ThenInclude(x => x.Country)
                .ToListAsync();

            // Seed Sellers
            List<Seller> sellers = new([
                new Seller(){ SellerScore = 'C', User = usrs[1] },
        new Seller(){ SellerScore = 'A', User = usrs[5] },
        // Additional sellers
        new Seller(){ SellerScore = 'B', User = usrs[9] },
        new Seller(){ SellerScore = 'A', User = usrs[11] }
            ]);
            await ctx.Sellers.AddRangeAsync(sellers);
            await ctx.SaveChangesAsync();
            var sllrs = await ctx.Sellers
                .Include(x => x.User)
                .ThenInclude(x => x.Locations)
                .ToListAsync();

            // Seed Currencies
            List<Currency> currencies = [
                new Currency(){ Name = "Swedish Krona", Sign = "SEK", PluralName = "SEK" },
        new Currency(){ Name = "English Pound", Sign = "£", PluralName = "£" },
        // Additional currencies
        new Currency(){ Name = "US Dollar", Sign = "$", PluralName = "USD" },
        new Currency(){ Name = "Euro", Sign = "€", PluralName = "EUR" }
            ];
            ctx.Currency.AddRange(currencies);
            await ctx.SaveChangesAsync();
            var crrncy = await ctx.Currency.ToListAsync();

            // Seed Items
            var items = new List<Item>
    {
        new Item {
            GUID = "c6a1d7f4-1c4a-4d10-ae57-1f3c9f0ad45a",
            ItemName = "Vintage Clock",
            MediaSetURL = "https://example.com/images/vintageclock.jpg",
            ItemSpecificDescription = "A beautiful antique clock from the 19th century with intricate details.",
            UnitStock = 5,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0], crrncy[1] }
        },
        new Item {
            GUID = "e73f3b15-6d42-4f9f-9c8a-7e49d9d3e8b2",
            ItemName = "Modern Lamp",
            MediaSetURL = "https://example.com/images/modernlamp.jpg",
            ItemSpecificDescription = "A sleek, energy-efficient lamp perfect for modern interiors.",
            UnitStock = 12,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[1] }
        },
        new Item {
            GUID = "72b5fd7e-9d4c-432e-a8a3-5f6e8a3c2d6e",
            ItemName = "Retro Radio",
            MediaSetURL = "https://example.com/images/retroradio.jpg",
            ItemSpecificDescription = "A classic radio with a nostalgic design and modern connectivity.",
            UnitStock = 8,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0], crrncy[1] }
        },
        new Item {
            GUID = "a23e1d34-5f8e-4a3c-9d5b-2c1f6a7e3d1b",
            ItemName = "Elegant Vase",
            MediaSetURL = "https://example.com/images/elegantvase.jpg",
            ItemSpecificDescription = "A handcrafted vase that adds elegance to any living space.",
            UnitStock = 15,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[1] }
        },
        new Item {
            GUID = "f84b2c6a-3c9d-4f1a-a7b2-1e8f5d9c3b6a",
            ItemName = "Artisan Coffee Table",
            MediaSetURL = "https://example.com/images/coffeetable.jpg",
            ItemSpecificDescription = "A unique coffee table handcrafted by local artisans.",
            UnitStock = 3,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0] }
        },
        new Item {
            GUID = "d93a1e7f-6b4c-4e8f-a3d2-7c1f5b9a4d2e",
            ItemName = "Rustic Bookshelf",
            MediaSetURL = "https://example.com/images/bookshelf.jpg",
            ItemSpecificDescription = "A sturdy bookshelf with a rustic design, perfect for any study.",
            UnitStock = 7,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0], crrncy[1] }
        },
        new Item {
            GUID = "b7e2d4c1-9f3a-4b5c-8e2a-1c4d6f7b3a2e",
            ItemName = "Handcrafted Jewelry Box",
            MediaSetURL = "https://example.com/images/jewelrybox.jpg",
            ItemSpecificDescription = "A small, exquisitely crafted box for storing precious jewelry.",
            UnitStock = 10,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[1] }
        },
        new Item {
            GUID = "c1d4f7e2-5a3b-4d1c-8f9e-2a6b7c8d3e1f",
            ItemName = "Designer Rug",
            MediaSetURL = "https://example.com/images/designerug.jpg",
            ItemSpecificDescription = "A luxurious rug designed to add comfort and style to your home.",
            UnitStock = 4,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0] }
        },
        new Item {
            GUID = "e4f7a2c3-6b5d-4c1e-9a7b-2c3d8e9f1a4b",
            ItemName = "Smartphone Stand",
            MediaSetURL = "https://example.com/images/smartphonestand.jpg",
            ItemSpecificDescription = "A sleek and sturdy stand to hold your smartphone at the perfect angle.",
            UnitStock = 20,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0], crrncy[1] }
        },
        new Item {
            GUID = "f5d3a7e2-1c4b-4e9d-8a6c-7b2f1d3a4c5e",
            ItemName = "Eco-friendly Water Bottle",
            MediaSetURL = "https://example.com/images/waterbottle.jpg",
            ItemSpecificDescription = "A reusable water bottle made from sustainable materials.",
            UnitStock = 25,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[0] }
        },
        // Additional items
        new Item {
            GUID = "11111111-2222-3333-4444-555555555555",
            ItemName = "Wireless Headphones",
            MediaSetURL = "https://example.com/images/headphones.jpg",
            ItemSpecificDescription = "Noise-cancelling wireless headphones with high-fidelity sound.",
            UnitStock = 30,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[2], crrncy[3] }
        },
        new Item {
            GUID = "66666666-7777-8888-9999-000000000000",
            ItemName = "Smart Watch",
            MediaSetURL = "https://example.com/images/smartwatch.jpg",
            ItemSpecificDescription = "A smart watch with fitness tracking and notifications.",
            UnitStock = 50,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[2] }
        },
        new Item {
            GUID = "aaaaaaa1-bbbb-cccc-dddd-eeeeeeeeeeee",
            ItemName = "Gaming Console",
            MediaSetURL = "https://example.com/images/gamingconsole.jpg",
            ItemSpecificDescription = "A next-generation gaming console with immersive graphics.",
            UnitStock = 20,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[2], crrncy[3] }
        },
        new Item {
            GUID = "fffffff1-gggg-hhhh-iiii-jjjjjjjjjjjj",
            ItemName = "Bluetooth Speaker",
            MediaSetURL = "https://example.com/images/speaker.jpg",
            ItemSpecificDescription = "Portable Bluetooth speaker with rich sound and long battery life.",
            UnitStock = 40,
            ItemsPerUnit = 1,
            Currencies = new List<Currency> { crrncy[2], crrncy[3] }
        }
    };
            ctx.Items.AddRange(items);
            await ctx.SaveChangesAsync();
            var itms = await ctx.Items.ToListAsync();

            // Seed ItemHeaders (with additional headers for new items)
            var itemHeaders = new List<ItemHeader>()
    {
       new ItemHeader()
       {
          DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
          ListedDate = new DateTime(DateTime.Now.Ticks),
          Sellers = sllrs[0],
          ShipmentAvailable = true,
          ShippingCarriers =  [ crrirs[0], crrirs[1] ],
          PostTitle = "Clock For Sale",
          VATLessSaleAvailable = false,
          RegisteredVATs = [ vts.First(v => v.Juristdiction=="Sweden" && v.VATType=="Default"),
                              vts.First(v => v.Juristdiction=="Sweden" && v.VATType=="Reduced") ],
          ThumbnailURL = "example.here.com/userId/periferals",
          Item = itms[0],
          ItemAdress = sllrs[0].User.Locations.First().Adress,
          Locations = [ sllrs[0].User.Locations.First() ],
          UnitPrice = 130.95D
       },
       new ItemHeader()
       {
          DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
          ListedDate = new DateTime(DateTime.Now.Ticks),
          Sellers = sllrs[1],
          ShipmentAvailable = true,
          ShippingCarriers =  [ crrirs[0], crrirs[1] ],
          PostTitle = "Lamp For Sale",
          VATLessSaleAvailable = false,
          RegisteredVATs = [ vts.First(v => v.Juristdiction=="United Kingdom" && v.VATType=="Default"),
                              vts.First(v => v.Juristdiction=="United Kingdom" && v.VATType=="Reduced") ],
          ThumbnailURL = "example.here.com/userId/periferals",
          Item = itms[1],
          ItemAdress = sllrs[1].User.Locations.First().Adress,
          Locations = [ sllrs[1].User.Locations.First() ],
          UnitPrice = 130.95D,
       },
       new ItemHeader()
       {
          DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
          ListedDate = new DateTime(DateTime.Now.Ticks),
          Sellers = sllrs[2],
          ShipmentAvailable = true,
          ShippingCarriers =  [ crrirs[4], crrirs[5] ],
          PostTitle = "Wireless Headphones For Sale",
          VATLessSaleAvailable = false,
          RegisteredVATs = [ vts.First(v => v.Juristdiction=="United States"), vts.First(v => v.Juristdiction=="United States") ],
          ThumbnailURL = "example.here.com/userId/headphones",
          Item = itms[10],
          ItemAdress = sllrs[2].User.Locations.First().Adress,
          Locations = [ sllrs[2].User.Locations.First() ],
          UnitPrice = 299.99D,
       },
       new ItemHeader()
       {
          DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
          ListedDate = new DateTime(DateTime.Now.Ticks),
          Sellers = sllrs[3],
          ShipmentAvailable = true,
          ShippingCarriers =  [ crrirs[4], crrirs[5] ],
          PostTitle = "Smart Watch For Sale",
          VATLessSaleAvailable = false,
          RegisteredVATs = [ vts.First(v => v.Juristdiction=="United States"), vts.First(v => v.Juristdiction=="United States") ],
          ThumbnailURL = "example.here.com/userId/smartwatch",
          Item = itms[11],
          ItemAdress = sllrs[3].User.Locations.First().Adress,
          Locations = [ sllrs[3].User.Locations.First() ],
          UnitPrice = 199.99D,
       },
       new ItemHeader()
       {
          DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
          ListedDate = new DateTime(DateTime.Now.Ticks),
          Sellers = sllrs[2],
          ShipmentAvailable = true,
          ShippingCarriers =  [ crrirs[4], crrirs[5] ],
          PostTitle = "Gaming Console For Sale",
          VATLessSaleAvailable = false,
          RegisteredVATs = [ vts.First(v => v.Juristdiction=="United States"), vts.First(v => v.Juristdiction=="United States") ],
          ThumbnailURL = "example.here.com/userId/console",
          Item = itms[12],
          ItemAdress = sllrs[2].User.Locations.First().Adress,
          Locations = [ sllrs[2].User.Locations.First() ],
          UnitPrice = 499.99D,
       }
    };
            ctx.ItemHeaders.AddRange(itemHeaders);
            await ctx.SaveChangesAsync();
            var hdrs = await ctx.ItemHeaders
                .Include(x => x.RegisteredVATs)
                .Include(x => x.Locations)
                .Include(x => x.Sellers)
                .ToListAsync();

            // Seed Discount Targets
            List<DiscountTargets> targets = [
                new DiscountTargets(){ TargetPropertyName = "DeliveryTotal" },
        new DiscountTargets(){ TargetPropertyName = "TransactionTotal" },
        // Additional target
        new DiscountTargets(){ TargetPropertyName = "PurchaseTotal" }
            ];
            ctx.DiscountTargets.AddRange(targets);
            await ctx.SaveChangesAsync();
            var trgts = await ctx.DiscountTargets.ToListAsync();

            // Seed Seller Discounts
            List<SellerDiscounts> sellerDiscounts = [
                new SellerDiscounts(){
            ApplicableTimeStart = DateTime.Now,
            ApplicableTimeEnd = DateTime.Now.AddDays(7),
            Applicable = 100,
            DiscountAmount = 25.0D,
            IsPercantageDiscount = true,
            DiscountCode = "DISC25",
            DiscountTarget = trgts[0],
            Sellers = [ sllrs[0] ]
        },
        new SellerDiscounts(){
            ApplicableTimeStart = DateTime.Now,
            ApplicableTimeEnd = DateTime.Now.AddDays(7),
            Applicable = 100,
            DiscountAmount = 25.0D,
            IsPercantageDiscount = true,
            DiscountCode = "DISC25",
            DiscountTarget = trgts[1],
            Sellers = [ sllrs[1] ]
        },
        // Additional discount
        new SellerDiscounts(){
            ApplicableTimeStart = DateTime.Now,
            ApplicableTimeEnd = DateTime.Now.AddDays(10),
            Applicable = 150,
            DiscountAmount = 50.0D,
            IsPercantageDiscount = false,
            DiscountCode = "FLAT50",
            DiscountTarget = trgts[2],
            Sellers = [ sllrs[2] ]
        }
            ];
            ctx.SellerDiscounts.AddRange(sellerDiscounts);
            await ctx.SaveChangesAsync();
            var sllrdscnts = await ctx.SellerDiscounts.ToListAsync();

            // Seed Applicable Discounts ItemHeaders
            List<ApplicableDiscountsItemHeaders> applicable = [
                new ApplicableDiscountsItemHeaders(){
            ItemHeader = hdrs[0],
            SellerDiscounts = sllrdscnts[0]
        },
        new ApplicableDiscountsItemHeaders(){
            ItemHeader = hdrs[1],
            SellerDiscounts = sllrdscnts[1]
        },
        // Additional applicable discount
        new ApplicableDiscountsItemHeaders(){
            ItemHeader = hdrs[2],
            SellerDiscounts = sllrdscnts[2]
        }
            ];
            ctx.ApplicableDiscountsItemHeaders.AddRange(applicable);
            await ctx.SaveChangesAsync();

            // Seed Order Details
            List<OrderDetails> Orderdeits = new List<OrderDetails>()
    {
        new OrderDetails()
        {
           OrderShippingDetails = new ShippingDetails()
           {
               ShippingDate = DateOnly.FromDateTime(DateTime.Now),
               ShippingPrice = 150.95D,
               DeliveryInstructions = "Leave on backporch",
               DeliveryLocation = usrs[2].Locations.First(),
               PickupInstructions = "",
               PickupLocations = [ hdrs[0].Locations.First() ],
               TrackingNumber = Guid.NewGuid().ToString(),
               ShippingCarrier = crrirs[0]
           },
           ItemsOrderQuantities = [ new ItemsOrderQuantity()
           {
               ItemHeader = hdrs[0],
               Quantity = 1,
           } ],
           AdditionalFees = 50,
           AdditionalFeesDescription = "Packaging",
           PurchaseTotal = (50 + (hdrs[0].UnitPrice * 1))
                            * (hdrs[0].RegisteredVATs
                                .Where(x => x.Country == usrs[2].Locations.First().Country)
                                .First()
                                .VATValue / 100),
           PurchaseDate = DateTime.Now,
           DeliveryTotal = 150.95D,
           TransactionTotal = 150.95D + (50 + (hdrs[0].UnitPrice * 1))
                            * (hdrs[0].RegisteredVATs
                                .Where(x => x.Country == usrs[2].Locations.First().Country)
                                .First().VATValue / 100),
           Users = usrs[7],
        },
        // Additional OrderDetail
        new OrderDetails()
        {
           OrderShippingDetails = new ShippingDetails()
           {
               ShippingDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
               ShippingPrice = 99.95D,
               DeliveryInstructions = "Ring the bell",
               DeliveryLocation = usrs[9].Locations.First(),
               PickupInstructions = "Call upon arrival",
               PickupLocations = [ hdrs[1].Locations.First() ],
               TrackingNumber = Guid.NewGuid().ToString(),
               ShippingCarrier = crrirs[3]
           },
           ItemsOrderQuantities = [ new ItemsOrderQuantity()
           {
               ItemHeader = hdrs[1],
               Quantity = 2,
           } ],
           AdditionalFees = 30,
           AdditionalFeesDescription = "Gift wrap",
           PurchaseTotal = (30 + (hdrs[1].UnitPrice * 2))
                            * (hdrs[1].RegisteredVATs
                                .Where(x => x.Country == usrs[9].Locations.First().Country)
                                .First()
                                .VATValue / 100),
           PurchaseDate = DateTime.Now,
           DeliveryTotal = 99.95D,
           TransactionTotal = 99.95D + (30 + (hdrs[1].UnitPrice * 2))
                            * (hdrs[1].RegisteredVATs
                                .Where(x => x.Country == usrs[9].Locations.First().Country)
                                .First().VATValue / 100),
           Users = usrs[10],
        }
    };
            ctx.AddRange(Orderdeits);
            await ctx.SaveChangesAsync();
            var rddts = await ctx.OrderDetails.ToListAsync();

            // Seed User Transactions
            List<UserTransactions> transaction = [
                new UserTransactions(){
            Sellers = hdrs[0].Sellers,
            Users = usrs[7],
            OrderDetails = [ rddts[0] ],
            TransactionScore = (byte)'c',
            TransactionTime = DateTime.Now,
        },
        // Additional transaction
        new UserTransactions(){
            Sellers = hdrs[1].Sellers,
            Users = usrs[10],
            OrderDetails = [ rddts[1] ],
            TransactionScore = (byte)'b',
            TransactionTime = DateTime.Now.AddMinutes(30),
        }
            ];
            ctx.AddRange(transaction);
            await ctx.SaveChangesAsync();
            var trns = await ctx.Transactions.ToListAsync();
        }


        public static async Task Seed()
        {
            var ctx = new ItemsDbContext();
            List<Country> countries = new();
            countries.AddRange([
                new Country()
                {
                    Name = "Sweden",
                },
                new Country()
                {
                    Name = "United Kingdom"
                }]);
            ctx.AddRange(countries);
            await ctx.SaveChangesAsync();
            var cts = await ctx.Countries.ToListAsync();

            List<VAT> vats = new([
                new VAT(){
                    Juristdiction = "Sweden",
                    VATValue = 0.0,
                    Country = cts[0],
                    VATType = "Refurbished"
                },
                new VAT(){
                    Juristdiction = "Sweden",
                    VATValue = 25.0D,
                    Country = cts[0],
                    VATType = "Default"
                },
                new VAT(){
                    Juristdiction = "Sweden",
                    VATValue = 12.0D,
                    Country = cts[0],
                    VATType = "Reduced"
                },
                new VAT(){
                    Juristdiction = "Sweden",
                    VATValue = 6.0D,
                    Country = cts[0],
                    VATType = "Further Reduced"
                },
                new VAT(){
                    Juristdiction = "United Kingdom",
                    VATValue = 20.0D,
                    VATType = "Default",
                    Country = cts[1]
                },
                new VAT(){
                    Juristdiction = "United Kingdom",
                    VATValue = 5.0D,
                    VATType = "Reduced",
                    Country = cts[1]
                },
                new VAT(){
                    Juristdiction = "United Kingdom",
                    VATValue = 0.0D,
                    VATType = "Further Reduced",
                    Country = cts[1]
                },
                ]);
            ctx.AddRange(vats);
            await ctx.SaveChangesAsync();
            var vts = await ctx.Vats.ToListAsync();
            var dTypes = new List<DeliveryTypes>([
                new DeliveryTypes(){
                    Name = "Self Pickup"
                },
                new DeliveryTypes(){
                    Name = "Home Delivery"
                },
                new DeliveryTypes(){
                    Name = "Curb Side"
                }, 
                new DeliveryTypes(){
                    Name = "Carry In"
                },
                new DeliveryTypes(){
                    Name = "Mailbox"
                },
                new DeliveryTypes(){
                    Name = "Heavy Delivery"
                }
                ]);
            ctx.DeliveryTypes.AddRange(dTypes);
            await ctx.SaveChangesAsync();
            var dtps = await ctx.DeliveryTypes.ToListAsync();
            List<ShippingCarriers> carriers = new([
                new ShippingCarriers(){
                    Name = "NoCarrier",
                    BookingApiUrl = "?",
                    DeliveryTypes = [dtps[1], dtps[2], dtps[3]]
                },
                new ShippingCarriers(){
                    Name = "Bring",
                    BookingApiUrl = "Bring.com/example",
                    DeliveryTypes = [dtps[2], dtps[3]]
                },
                new ShippingCarriers(){
                    Name = "DHL",
                    BookingApiUrl = "dhl.com/example",
                    DeliveryTypes = [dtps[2]]
                },
                new ShippingCarriers(){
                    Name = "PostNord",
                    BookingApiUrl = "postnord.com/example",
                    DeliveryTypes = [dtps[1], dtps[4], dtps[5]]
                }
                ]);
            await ctx.ShippingCarriers.AddRangeAsync(carriers);
            await ctx.SaveChangesAsync();
            var crrirs = await ctx.ShippingCarriers.ToListAsync();
            List<Location> locations = new([
                new Location(){
                    Adress = "DoeStreet 13, 332 32, Sweden",
                    Country = cts[0],
                    Lattitude = 1212.12312D,
                    Longitude = 3112.120232D,
                },
                new Location(){
                    Adress = "JaneStreet 14, 332 52, Sweden",
                    Country = cts[0],
                    Lattitude = 43223.23422D,
                    Longitude = 34220.3424D,
                },
                new Location(){
                    Adress = "JohnStreet 19, 332 72, Sweden",
                    Country = cts[0],
                    Lattitude = 43223.23422D,
                    Longitude = 34220.3424D,
                },
                new Location(){
                    Adress = "WhaStreet 19, 432-72, United-Kingdom",
                    Country = cts[1],
                    Lattitude = 3043.23422D,
                    Longitude = 3490.3424D,
                },
                new Location(){
                    Adress = "SuhStreet 1, 432-723, United-Kingdom",
                    Country = cts[1],
                    Lattitude = 12043.23422D,
                    Longitude = 4490.3424D,
                },
                new Location(){
                    Country = cts[1],
                    Lattitude = 1043.23422D,
                    Longitude = 490.3424D,
                    Adress = "LohStreet 5, 493-123, Unitek-Kingdom",
                }
                ]);
            ctx.Locations.AddRange(locations);
            await ctx.SaveChangesAsync();
            var lcs = await ctx.Locations.ToListAsync();
            List<User> users = new([
                new User(){
                    ISBuisness = false,
                    password = "Test2323",
                    Locations = [lcs[0]],
                    UserEmail = "jhon.doe@example.com",
                    UserPhoneNumber = "07339243233",
                },
                new User(){
                    ISBuisness = false,
                    password = "Test2323",
                    Locations = [lcs[0]],
                    UserEmail = "jhonson.doe@example.com",
                    UserPhoneNumber = "07335443233",
                },
                new User(){
                    ISBuisness = false,
                    password = "Test2323",
                    Locations = [lcs[2]],
                    UserEmail = "jane.doe@example.com",
                    UserPhoneNumber = "07534223445",
                },
                new User() {
                    ISBuisness = false,
                    password = "Alpha1234",
                    Locations = new List<Location>{ lcs[1] },
                    UserEmail = "jane.smith@example.com",
                    UserPhoneNumber = "07123456789"
                },
                
                new User() {
                    ISBuisness = true,
                    password = "Beta5678",
                    Locations = new List<Location>{ lcs[2] },
                    UserEmail = "owner@businessco.com",
                    UserPhoneNumber = "07234567890"
                },
                
                new User() {
                    ISBuisness = false,
                    password = "Gamma9012",
                    Locations = new List<Location>{ lcs[3] },
                    UserEmail = "michael.jones@example.com",
                    UserPhoneNumber = "07345678901"
                },
                
                new User() {
                    ISBuisness = true,
                    password = "Delta3456",
                    Locations = new List<Location>{ lcs[4] },
                    UserEmail = "enterprise@example.com",
                    UserPhoneNumber = "07456789012"
                },
                
                new User() {
                    ISBuisness = false,
                    password = "Epsilon7890",
                    Locations = new List<Location>{ lcs[5] },
                    UserEmail = "sarah.connor@example.com",
                    UserPhoneNumber = "07567890123"
                },
                new User() {
                    ISBuisness = false,
                    password = "Zeta2345",
                    Locations = new List<Location>{ lcs[5] },
                    UserEmail = "peter.parker@example.com",
                    UserPhoneNumber = "07678901234"
                }
                ]);
            ctx.Users.AddRange(users);
            await ctx.SaveChangesAsync();
            var usrs =await ctx.Users
                .Include(x=> x.Locations)
                .ThenInclude(x=> x.Country)
                .ToListAsync();
            List<Seller> sellers = new([
                new Seller(){
                    SellerScore = 'C',
                    User = usrs[1],
                },
                new Seller(){
                    SellerScore = 'A',
                    User = usrs[5],
                }
                ]);
            await ctx.Sellers.AddRangeAsync(sellers);
            await ctx.SaveChangesAsync();
            var sllrs = await ctx.Sellers
                .Include(x=> x.User)
                .ThenInclude(x=> x.Locations)
                .ToListAsync();
            List<Currency> currencies = [
                new Currency(){
                    Name = "Swedish Krona",
                    Sign = "SEK",
                    PluralName = "SEK"
                },
                new Currency(){
                    Name = "English Pound",
                    Sign = "£",
                    PluralName = "£"
                }
                ];
            ctx.Currency.AddRange(currencies);
            await ctx.SaveChangesAsync();
            var crrncy = await ctx.Currency.ToListAsync();

            var items = new List<Item>
            {
            new Item {
                GUID = "c6a1d7f4-1c4a-4d10-ae57-1f3c9f0ad45a",
                ItemName = "Vintage Clock",
                MediaSetURL = "https://example.com/images/vintageclock.jpg",
                ItemSpecificDescription = "A beautiful antique clock from the 19th century with intricate details.",
                UnitStock = 5,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0], crrncy[1] }
            },
            new Item {
                GUID = "e73f3b15-6d42-4f9f-9c8a-7e49d9d3e8b2",
                ItemName = "Modern Lamp",
                MediaSetURL = "https://example.com/images/modernlamp.jpg",
                ItemSpecificDescription = "A sleek, energy-efficient lamp perfect for modern interiors.",
                UnitStock = 12,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[1] }
            },
            new Item {
                GUID = "72b5fd7e-9d4c-432e-a8a3-5f6e8a3c2d6e",
                ItemName = "Retro Radio",
                MediaSetURL = "https://example.com/images/retroradio.jpg",
                ItemSpecificDescription = "A classic radio with a nostalgic design and modern connectivity.",
                UnitStock = 8,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0], crrncy[1] }
            },
            new Item {
                GUID = "a23e1d34-5f8e-4a3c-9d5b-2c1f6a7e3d1b",
                ItemName = "Elegant Vase",
                MediaSetURL = "https://example.com/images/elegantvase.jpg",
                ItemSpecificDescription = "A handcrafted vase that adds elegance to any living space.",
                UnitStock = 15,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[1] }
            },
            new Item {
                GUID = "f84b2c6a-3c9d-4f1a-a7b2-1e8f5d9c3b6a",
                ItemName = "Artisan Coffee Table",
                MediaSetURL = "https://example.com/images/coffeetable.jpg",
                ItemSpecificDescription = "A unique coffee table handcrafted by local artisans.",
                UnitStock = 3,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0] }
            },
            new Item {
                GUID = "d93a1e7f-6b4c-4e8f-a3d2-7c1f5b9a4d2e",
                ItemName = "Rustic Bookshelf",
                MediaSetURL = "https://example.com/images/bookshelf.jpg",
                ItemSpecificDescription = "A sturdy bookshelf with a rustic design, perfect for any study.",
                UnitStock = 7,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0], crrncy[1] }
            },
            new Item {
                GUID = "b7e2d4c1-9f3a-4b5c-8e2a-1c4d6f7b3a2e",
                ItemName = "Handcrafted Jewelry Box",
                MediaSetURL = "https://example.com/images/jewelrybox.jpg",
                ItemSpecificDescription = "A small, exquisitely crafted box for storing precious jewelry.",
                UnitStock = 10,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[1] }
            },
            new Item {
                GUID = "c1d4f7e2-5a3b-4d1c-8f9e-2a6b7c8d3e1f",
                ItemName = "Designer Rug",
                MediaSetURL = "https://example.com/images/designerug.jpg",
                ItemSpecificDescription = "A luxurious rug designed to add comfort and style to your home.",
                UnitStock = 4,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0] }
            },
            new Item {
                GUID = "e4f7a2c3-6b5d-4c1e-9a7b-2c3d8e9f1a4b",
                ItemName = "Smartphone Stand",
                MediaSetURL = "https://example.com/images/smartphonestand.jpg",
                ItemSpecificDescription = "A sleek and sturdy stand to hold your smartphone at the perfect angle.",
                UnitStock = 20,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0], crrncy[1] }
            },
            new Item {
                GUID = "f5d3a7e2-1c4b-4e9d-8a6c-7b2f1d3a4c5e",
                ItemName = "Eco-friendly Water Bottle",
                MediaSetURL = "https://example.com/images/waterbottle.jpg",
                ItemSpecificDescription = "A reusable water bottle made from sustainable materials.",
                UnitStock = 25,
                ItemsPerUnit = 1,
                Currencies = new List<Currency> { crrncy[0] }
            }
            };
            ctx.Items.AddRange(items);
            await ctx.SaveChangesAsync();
            var itms = await ctx.Items.ToListAsync();
            var itemHeaders = new List<ItemHeader>()
            {
               new ItemHeader()
               {
                  DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
                  ListedDate = new DateTime(DateTime.Now.Ticks),
                  Sellers = sllrs[0],
                  ShipmentAvailable = true,
                  ShippingCarriers =  [crrirs[0], crrirs[1]],
                  PostTitle = "Clock For Sale",
                  VATLessSaleAvailable = false,
                  RegisteredVATs = [vts[0], vts[1]],
                  ThumbnailURL = "example.here.com/userId/periferals",
                  Item = itms[0],
                  ItemAdress = sllrs[0].User.Locations.First().Adress,
                  Locations = [sllrs[0].User.Locations.ElementAt(0)],
                  UnitPrice = 130.95D
               },
                new ItemHeader()
               {
                  DeListDate = new DateTime(DateTime.Now.AddMonths(2).Ticks),
                  ListedDate = new DateTime(DateTime.Now.Ticks),
                  Sellers = sllrs[1],
                  ShipmentAvailable = true,
                  ShippingCarriers =  [crrirs[0], crrirs[1]],
                  PostTitle = "Lamp For Sale",
                  VATLessSaleAvailable = false,
                  RegisteredVATs = [vts[3], vts[4]],
                  ThumbnailURL = "example.here.com/userId/periferals",
                  Item = itms[1],
                  ItemAdress = sllrs[1].User.Locations.First().Adress,
                  Locations = [sllrs[1].User.Locations.First()],
                  UnitPrice = 130.95D,
               }
            };
            ctx.ItemHeaders.AddRange(itemHeaders);
            await ctx.SaveChangesAsync();
            var hdrs = await ctx.ItemHeaders
                .Include(x=> x.RegisteredVATs)
                .Include(x=> x.Locations)
                .Include(x=> x.Sellers)
                .ToListAsync();
            List<DiscountTargets> targets = [
                new DiscountTargets(){
                    TargetPropertyName = "DeliveryTotal",
                },
                new DiscountTargets(){
                    TargetPropertyName = "TransactionTotal",
                }
                ];
            ctx.DiscountTargets.AddRange(targets);
            await ctx.SaveChangesAsync();
            var trgts =await ctx.DiscountTargets.ToListAsync();

            List<SellerDiscounts> sellerDiscounts = [
                new SellerDiscounts(){
                    ApplicableTimeStart = DateTime.Now,
                    ApplicableTimeEnd = DateTime.Now.AddDays(7),
                    Applicable = 100,
                    DiscountAmount = 25.0D,
                    IsPercantageDiscount = true,
                    DiscountCode = "DISC25",
                    DiscountTarget = trgts[0],
                    Sellers = [sllrs[0]]
                },
                new SellerDiscounts(){
                    ApplicableTimeStart = DateTime.Now,
                    ApplicableTimeEnd = DateTime.Now.AddDays(7),
                    Applicable = 100,
                    DiscountAmount = 25.0D,
                    IsPercantageDiscount = true,
                    DiscountCode = "DISC25",
                    DiscountTarget = trgts[1], 
                    Sellers = [sllrs[1]]
                }
                ];
            ctx.SellerDiscounts.AddRange(sellerDiscounts);
            await ctx.SaveChangesAsync();
            var sllrdscnts = await ctx.SellerDiscounts.ToListAsync();
            List<ApplicableDiscountsItemHeaders> applicable = [
                new ApplicableDiscountsItemHeaders(){
                    ItemHeader = hdrs[0],
                    SellerDiscounts = sllrdscnts[0]
                },
                new ApplicableDiscountsItemHeaders(){
                    ItemHeader = hdrs[1],
                    SellerDiscounts = sllrdscnts[1]
                }
                ];
            ctx.ApplicableDiscountsItemHeaders.AddRange(applicable);
            await ctx.SaveChangesAsync();
            List<OrderDetails> Orderdeits = new List<OrderDetails>()
            {
                new OrderDetails()
                {
                   OrderShippingDetails = new ShippingDetails()
                   {
                       ShippingDate = DateOnly.FromDateTime(DateTime.Now),
                       ShippingPrice = 150.95D,
                       DeliveryInstructions = "Leave on backporch",
                       DeliveryLocation = usrs[2].Locations.First(),
                       PickupInstructions = "",
                       PickupLocations = [hdrs[0].Locations.First()],
                       TrackingNumber = Guid.NewGuid().ToString(),
                       ShippingCarrier = crrirs[0]
                   },
                   ItemsOrderQuantities = [new ItemsOrderQuantity()
                   {
                       ItemHeader = hdrs[0],
                       Quantity = 1,
                   }],
                   AdditionalFees = 50,
                   AdditionalFeesDescription = "Packaging",
                   PurchaseTotal = (50+ (hdrs[0].UnitPrice * 1))
                   * (hdrs[0].RegisteredVATs
                   .Where(x=> x.Country == usrs[2]
                        .Locations
                        .First()
                        .Country)
                   .First()
                   .VATValue/100),
                   PurchaseDate = DateTime.Now,
                   DeliveryTotal = 150.95D,
                   TransactionTotal = 150.95D + (50+ (hdrs[0].UnitPrice * 1))
                   * (hdrs[0].RegisteredVATs
                   .Where(x=> x.Country == usrs[2]
                        .Locations
                        .First()
                        .Country)
                   .First().VATValue/100),
                   Users = usrs[7],
                },
            };
            ctx.AddRange(Orderdeits);
            await ctx.SaveChangesAsync();
            var rddts = await ctx.OrderDetails.ToListAsync();
            List<UserTransactions> transaction = [
                    new UserTransactions(){
                        Sellers = hdrs[0].Sellers,
                        Users = usrs[7],
                        OrderDetails = [rddts[0]],
                        TransactionScore = (byte)'c',
                        TransactionTime = DateTime.Now,
                    }
                ];
            ctx.AddRange(transaction);
            await ctx.SaveChangesAsync();
            var trns = await ctx.Transactions.ToListAsync();
        }
        public static void Clear(List<PropertyInfo> props, int y)
        {
            List<PropertyInfo> props1 = new();
            var ctx = new ItemsDbContext();
            if (ctx.Database.CanConnect())
            {
                ctx.Database.OpenConnection();
            }
            foreach(var i in props)
            {
                if (ctx.Database.CanConnect())
                {
                    ctx.Database.OpenConnection();
                }
                try
                {
                    var target = ctx.GetType().GetProperty(i.Name).GetValue(ctx);
                    var res = i.GetType().InvokeMember("ExecuteDelete", System.Reflection.BindingFlags.InvokeMethod | System.Reflection.BindingFlags.Instance, null, target, null);
                    if (res is int)
                    {
                        Console.WriteLine(i.Name + ":Deletion Succeded");
                    }
                }
                catch (Exception ex)
                {
                    props.Add(i);

                }
            }
            if(y < 100)
            {
                Clear(props1, y++);
            }
        }
    }

}


