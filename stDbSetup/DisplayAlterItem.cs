// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

using System.Text;

namespace stDbSetup;

public class DisplayAlterItem<T> : DisplayItem<T>
{
    public DisplayAlterItem(T Item) : base(Item)
    {
    }
    public override string Display(bool isDetailed)
    {
        int k = 0;
        StringBuilder sb = new();
        string[] split;
        foreach(var i in split = base.Display(isDetailed).Split('\n'))
        {
            if(k > 0 && k < split.Length-3)
            {
                sb.Append($"[{k.ToString()}]: {i}\n");
                k++;
                continue;
            }
            sb.Append($"{i}\n");
            k++;
        }
        return sb.ToString();
    }
}

public class AlterItemheader : DisplayAlterItem<ItemHeader>
{
    protected override DisplayConfig<ItemHeader> ItemDisplayConfig => new ItemDisplayConfig();
    public override int ComplexHeight => ItemDisplayConfig.DetailedProperties.Length;
    public override int SimplifiedHeight => ItemDisplayConfig.SimplifiedProperties.Length;
    public AlterItemheader(ItemHeader Item) : base(Item)
    {
    }
}
public class EditItemHeader : AlterInfo<ItemHeader, DisplayHeaders>
{
    public EditItemHeader(ItemsDbContext context, DisplayItem<ItemHeader> item, DisplayConfig<ItemHeader> config)
        : base(item, context, config)
    {
        context.Entry(Backing).Collection(x => x.Locations).Load();
    }
    public override async Task<AlterInfo<ItemHeader, DisplayHeaders>> InitAsync(DisplayItem<ItemHeader> item, ItemsDbContext context, DisplayConfig<ItemHeader> config)
    {
        var current = await base.InitAsync(item, context, config);
        await context.Entry(current.Backing).Collection(x => x.Locations).LoadAsync();

        await context.Entry(current.Backing)
            .Collection(x => x.Locations)
            .Query()
            .Include(x => x.Country)
            .LoadAsync();

        this._ctx = context;
        this.Backing = current.Backing;
        this.DisplayItem = current.DisplayItem;
        this.Config = config;
        return this;
    }
    public override async Task<ItemHeader> AlterFieldAsync(string field, string value)
    {
        switch (field)
        {
            case "PostTitle":
                Backing.PostTitle = value;
                break;
            case "UnitPrice":
                if (double.TryParse(value, out double parsedPrice))
                    Backing.UnitPrice = parsedPrice;
                else
                    Console.WriteLine("Invalid UnitPrice value");
                break;
            case "ShipmentAvailable":
                if (bool.TryParse(value, out bool parsedBool))
                    Backing.ShipmentAvailable = parsedBool;
                else
                    Console.WriteLine("Invalid ShipmentAvailable value");
                break;
            case "ItemAdress":
                Backing.ItemAdress = value;
                break;
            case "VATLessSaleAvailable":
                if (bool.TryParse(value, out bool parsedVat))
                    Backing.VATLessSaleAvailable = parsedVat;
                else
                    Console.WriteLine("Invalid VATLessSaleAvailable value");
                break;
            case "ThumbnailURL":
                Backing.ThumbnailURL = value;
                break;
            default:
                var temp = AlterComplexFieldAsync(field);
                if(temp is null)
                    Console.WriteLine("Field is Read Only");
                break;
        }
        await UpdateSave();
        return Backing;
    }

    public override async Task<ItemHeader?> AlterComplexFieldAsync(string field)
    {
        switch (field)
        {
            case "Locations":
                return await AlterLocation();
            case "ShippingCarriers":
                return await AlterCarriers();
            case "RegisteredVATs":
                return await AlterVats();
            case "ItemFamily":
                return await AlterFamily();
            case "UnitStock":
                return await AlterStock();
            default:
                return null;
        }
    }

    private async Task<ItemHeader?> AlterStock()
    {
        return await new AlterItem(_ctx, Backing.Item).AlterUnitStock();
    }

    private async Task<ItemHeader?> AlterFamily()
    {
        return await new AlterItem(_ctx, Backing.Item).AlterItemFamily();
    }

    private async Task<ItemHeader?> AlterVats()
    {
        await _ctx.Entry(Backing).Collection(x => x.RegisteredVATs).LoadAsync();
        var alterVats = new AlterVAT(_ctx, Backing.RegisteredVATs);
        var res = await alterVats.AlterVATEntity();
        if (res is null)
            return null;
        await UpdateSave();
        return Backing;
    }
    private async Task<ItemHeader?> AlterCarriers()
    {
        return await new AlterShippingCarriers(_ctx, Backing.ShippingCarriers.ToList()).AlterShippingCarrier(Backing);
    }
    private async Task<ItemHeader?> AlterLocation()
    {
        var locations = Backing.Locations.ToList();
        if (locations.Count == 0)
        {
            Console.WriteLine("No locations available.");
            Console.ReadKey(true);
            return Backing;
        }

        bool done = false;
        while (!done)
        {
            Console.Write($"Enter location index (0 to {locations.Count - 1}): ");
            var indexInput = Console.ReadLine();
            if (!int.TryParse(indexInput, out int index) || index < 0 || index >= locations.Count)
            {
                Console.WriteLine("Invalid index. Try again.");
                continue;
            }

            Console.WriteLine("[1] Alter Country");
            Console.WriteLine("[2] Alter Address");
            Console.WriteLine("[3] Alter Coordinates");
            var fieldInput = Console.ReadLine();
            if (!int.TryParse(fieldInput, out int fieldChoice) || fieldChoice < 1 || fieldChoice > 3)
            {
                Console.WriteLine("Invalid selection. Try again.");
                continue;
            }

            IAlterLocations altLoc = SingleTons.AlterLocationsSingleTon(locations, _ctx);
            Location selectedLocation = locations[index];
            await altLoc.ChangeLocation(fieldChoice, selectedLocation);

            Console.WriteLine("Location updated. Press Y to alter another location or any other key to exit.");
            var key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Y)
                done = true;
        }
        return Backing;
    }
    private async Task<ItemHeader> UpdateSave()
    {
        _ctx.ItemHeaders.Update(Backing);
        await _ctx.SaveChangesAsync();
        return Backing;
    }

    public async Task RunAlterLoop()
    {
        bool done = false;
        while (!done)
        {
            Console.Clear();
            Console.WriteLine(DisplayItem.Display(true));

            string? selectedField = this.SelectField(DisplayItem.Display(true));
            if (selectedField is null)
            {
                CreationHelpers.LockingReturn("No field selected, exiting.");
                break;
            }

            string? newValue = CreationHelpers.InputForFieldNClr($"Enter new value for {selectedField}:");
            if (newValue is null)
            {
                CreationHelpers.LockingReturn("No value entered, exiting.");
                break;
            }

            await AlterFieldAsync(selectedField, newValue);

            Console.WriteLine("Field updated. Press any key to continue editing or Q to quit.");
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Q)
                done = true;
        }
    }
}
public class AlterItem(ItemsDbContext ctx, Item item)
{
    ItemsDbContext _ctx = ctx;
    Item Backing = item;

    public async Task<ItemHeader?> AlterUnitStock()
    {
        ItemHeader? header = null;
        int parsedStock = -1;
        if(int.TryParse(CreationHelpers.InputForFieldNClr("Insert UnitStock"), out parsedStock) && parsedStock > -1)
        {
            if(parsedStock == 0)
            {
                ItemDelist delist = new ItemDelist(_ctx);
                await delist.DelistAsync((header = await _ctx.ItemHeaders.Where(x => x.Item.Id == item.Id).SingleAsync()));
            }
            Backing.ItemsPerUnit = parsedStock;
            await _ctx.SaveChangesAsync();
            return header;
        }
        CreationHelpers.LockingReturn("Incorrect input, returning");
        return null;
    }
    public async Task<ItemHeader?> AlterItemFamily()
    {
        var gpcId = CreationHelpers.InputForFieldNClr("Insert GPCID");
        long result = -1;
        if(long.TryParse(gpcId, out result) && result > 70000000)
        {
            var gpc = await _ctx.GPCClassification.Where(x => x.GPCID == result).SingleAsync();
            if(gpc is null)
            {
                CreationHelpers.LockingReturn("Couldn't find GPC");
                return null;
            }
            var header = await _ctx.ItemHeaders.Where(x => x.Id == Backing.Id)
                .Include(x=> x.Item)
                    .ThenInclude(x=> x.ItemFamily)
                        .ThenInclude(x=> x.ClassAttribute)
                            .ThenInclude(x=> x.GPCClassification)
                .SingleAsync();
            var fam = header.Item.ItemFamily.Where(x => x.ClassAttribute.FK_GPCId == gpc.Id);
            foreach(var item in fam)
            {
                item.ClassAttribute.GPCClassification = gpc;
            }
            _ctx.Update(header);
            await _ctx.SaveChangesAsync();
            return header;
        }
        CreationHelpers.LockingReturn("Incorrect Input, returning");
        return null;
    }
}
