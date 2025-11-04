// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

public class UserDelete : IDeleteUser
{
    private ItemsDbContext _ctx;
    public ItemsDbContext Ctx => _ctx;
    public UserDelete(ItemsDbContext ctx)
    {
        _ctx = ctx;
    }
    public async Task DeleteUserAsync(User user)
    {
        if (!CreationHelpers.InputForFieldKey("Are You sure you want to delete accout? All listings will be removed too."))
            return;
        var delete = await Ctx.Users.Where(x => x.Id == user.Id || x.UserEmail == user.UserEmail).SingleAsync();
        var seller = await Ctx.Sellers.Where(x => delete.Id == x.Id).SingleAsync();
        if (seller is not null)
        {
            var res = await Ctx.ItemHeaders.Where(x => x.Sellers.Id == seller.Id).ToListAsync();
            Ctx.ItemHeaders.ToList().ForEach(x => x.DeListDate = DateTime.Now);
            Ctx.UpdateRange(res);
        }
        try
        {
            delete.Deleted = true;
            Ctx.Update(delete);
            await Ctx.SaveChangesAsync();
        }
        catch(Exception exc)
        {
            Console.WriteLine("something went wrong..");
            Console.WriteLine($"{exc.Message} \n");
        }
    }
}
