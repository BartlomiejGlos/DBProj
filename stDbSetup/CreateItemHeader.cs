// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

internal class CreateItemHeader
{
    ItemsDbContext _ctx;
    public async Task<ItemHeader?> CreateItemheaderAsync(Seller seller)
    {
        ItemHeader? header = null;
        ulong gpcId;
        uint unitstock, perunit = 0;
        var itemName = CreationHelpers.InputForFieldThrow("ItemName");
        var itemDesc = CreationHelpers.InputForField("ItemDescription");
        var unitStock = CreationHelpers.InputForFieldThrow("How many are you selling?");
        var perUnit = CreationHelpers.InputForFieldThrow("How many per Unit?");
        var gpcItem = CreationHelpers.InputForFieldThrow("What GPC Classification? Currently Only Art Supplies Supported, Insert ID");
        var currency = CreationHelpers.InputForFieldThrow("Insert Currency, Currently Only UK pound and Swedish crowns Supported");
        /*------------------------------------------ITEMHEADER-DATA---------------------------------------------------------------------------*/
        #region HeaderData
        var headerPostT = CreationHelpers.InputForFieldThrow("Insert Title For Post");
        var headerShipment = CreationHelpers.InputForField("is ShipmentAvailable? [Y]es/[Any] no", () =>
        {
            var key = Console.ReadKey();
            return key.Key == ConsoleKey.Y;
        });
        var headerAdress = CreationHelpers.InputForFieldThrow("Insert Address for Item");
        var headerCountry = CreationHelpers.InputForFieldThrow("Country where the item is sold: Currently only UK and Sweden supported, VAT will be inferred from this.");
        var UnitPrice = CreationHelpers.InputForFieldThrow("Price VAT excluded");
        var VatLessSale = CreationHelpers.InputForField("is the Item Refurbished? [Y]es/[Any] no", () =>
        {
            var key = Console.ReadKey();
            return key.Key == ConsoleKey.Y;
        });
        DateTime listed = DateTime.Now;
        DateTime delist = DateTime.Now.AddDays(31);
        string Vat = string.Empty;
        float vatValue = 0.0f;
        VAT? ctxVat = null;
        List<ShippingCarriers> ctxCarriers = new();
        if (!VatLessSale)
        {
            Vat = CreationHelpers.InputForField("Insert Vat For item");

            ctxVat = await _ctx.Vats.Where(x => x.VATValue == vatValue && x.Country.Name == headerCountry).SingleAsync();
            if (ctxVat is null)
                throw new ArgumentNullException("VatValue or Country not inserted");
        }
        else
        {
            ctxVat = await _ctx.Vats.Where(x => x.VATValue == 0.0 && x.Country.Name == headerCountry).SingleAsync();
        }
        if (headerShipment)
        {
            var headerShippingName = CreationHelpers.InputForField("Insert ShippingCarriers Available for the item, comma seperated list, Currently only Bring, DHL, PostNord supported");
            var carriersSplit = headerShippingName.Split(",");
            ctxCarriers = await _ctx.ShippingCarriers.Where(x => carriersSplit.Contains(x.Name)).ToListAsync();
        }
        #endregion
        
        if (!uint.TryParse(unitStock, out unitstock))
        {
            Console.WriteLine($"Must insert Value between {int.MinValue} and {int.MaxValue}");
            return null;
        }
        if(!uint.TryParse(perUnit, out perunit))
        {
            Console.WriteLine($"Must insert Value between {int.MinValue} and {int.MaxValue}");
            return null;
        }
        if(!ulong.TryParse(gpcItem, out gpcId))
        {
            Console.WriteLine($"Must insert Value between {long.MinValue} nad {long.MaxValue}");
        }
        var item = new Item()
        {
            ItemName = itemName,
            ItemSpecificDescription = itemDesc,
            UnitStock = (int)unitstock,
            ItemsPerUnit = (int)perunit,
            GUID = Guid.NewGuid().ToString(),
            MediaSetURL = "example.com/mediaSet/gpcid"
        };
        using (var trans = await _ctx.Database.BeginTransactionAsync())
        {
            try
            {
                _ctx.Items.Add(item);
                await _ctx.SaveChangesAsync();
                var curr = _ctx.Currency.Where(x => x.Name == currency).SingleOrDefault();
                if (curr != null)
                {
                    if (item.Currencies is not null)
                        item.Currencies.Add(curr);
                    else
                        item.Currencies = [curr];
                    _ctx.Update(item);
                    await _ctx.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentNullException("Currency not found");
                }

                var gpc = await _ctx.GPCClassification.Where(x => x.GPCID == (long)gpcId).SingleAsync();
                GPCClassificationAttributeJunction gAttribJunct = new();
                gAttribJunct.OutsideAttribute = await _ctx.OutsideAttribute.Where(x => x.Name == "null").FirstOrDefaultAsync();
                if(gpc is not null)
                    gAttribJunct.GPCClassification = gpc;
                else
                    throw new ArgumentNullException("Gpc Incorrect");
                _ctx.GPCAttributesJunction.Add(gAttribJunct);
                await _ctx.SaveChangesAsync();
                var attribItemJunct = new AttributeItemJuction();
                attribItemJunct.Item = item;
                attribItemJunct.ClassAttribute = gAttribJunct;
                _ctx.Add(attribItemJunct);
                await _ctx.SaveChangesAsync();
                header = new();
                header.PostTitle = headerPostT;
                header.VATLessSaleAvailable = VatLessSale;
                header.ShipmentAvailable = headerShipment;
                double unitPrice = 0.0;
                if (!double.TryParse(UnitPrice, out unitPrice) || unitPrice < 1.0)
                    throw new ArgumentNullException("UnitPrice Not inserted correctly");
                header.UnitPrice = unitPrice;
                header.ListedDate = listed;
                header.DeListDate = delist;
                header.Item = item;
                var ctxCountry = await _ctx.Countries.Where(x => x.Name == headerCountry).SingleAsync();
                header.Locations = [new Location() { Adress = headerAdress, Country = ctxCountry }];
                header.ShippingCarriers = (ctxCarriers.Count > 0) ? ctxCarriers : null;
                header.RegisteredVATs = [ctxVat];
                header.ItemAdress = headerAdress;
                header.Sellers = seller;
                _ctx.Update(item);
                _ctx.Update(header);
                await _ctx.SaveChangesAsync();
                await trans.CommitAsync();
            }
            catch(Exception exc)
            {
                await trans.RollbackAsync();
                Console.WriteLine($"{exc.Message}\n {exc.InnerException}\n \n {exc.StackTrace}\n {exc.Source}\n\nAt CreateHeader");
                Console.ReadLine();
            }
            finally
            {
                await trans.DisposeAsync();
            }
        }
        return header;
    }
    
    public CreateItemHeader(ItemsDbContext ctx)
    {
        _ctx = ctx;
    }
}
