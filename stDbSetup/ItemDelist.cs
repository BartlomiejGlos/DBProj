// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup;

public class ItemDelist : IDelistItem
{
    ItemsDbContext _ctx;
    public ItemsDbContext Ctx => _ctx;
    public ItemDelist(ItemsDbContext ctx)
    {
        _ctx = ctx;
    }
    public async Task DelistAsync(Seller seller)
    {
        ItemsDisplayContext<ItemHeader> headers;

        var ctxSeller = await _ctx.Sellers
            .Where(x => x.Id == seller.Id || x.User.UserPhoneNumber == seller.User.UserPhoneNumber)
            .Include(x=> x.ItemHeaders)
                .ThenInclude(x=> x.Item)
            .FirstOrDefaultAsync();
        var res =
        headers = new ItemsDisplayContext<ItemHeader>(ctxSeller.ItemHeaders.Select(x => new DisplayHeaders(x)));
        headers.DisplayCurrentPage(false);
        var delete = CreationHelpers.InputForFieldNClr("Select Item to Delist");
        int index = -1;
        if(int.TryParse(delete, out index) && index >= 0 && index < res.DisplayItemsCount)
        {
            var focused = new DisplayHeaders(headers.GetItem(index));
            focused.Display(false);
            Console.Clear();
            focused.Display(true);

            if (!CreationHelpers.InputForFieldKey("Delist Item?"))
                return;
            try
            {
                var current = focused.GetItem();
                current.DeListDate = DateTime.Now;
                _ctx.ItemHeaders.Update(current);
                await _ctx.SaveChangesAsync();
                Console.WriteLine("Item was Delisted");
                return;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                Console.ReadKey(true);
            }
        }
        Console.WriteLine("Input was incorrect, returning");
        Console.ReadKey(true);
    }
    public async Task DelistAsync(ItemHeader header)
    {
       var item =  await _ctx.ItemHeaders.Where(x => x.Id == header.Id).SingleAsync();
        item.DeListDate = DateTime.Now;
        _ctx.Update(item);
        await _ctx.SaveChangesAsync();
    }
}
