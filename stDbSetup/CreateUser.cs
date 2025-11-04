// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

internal class CreateUser
{
    ItemsDbContext _ctx;
    
    internal CreateUser(ItemsDbContext ctx)
    {
        _ctx = ctx;
    }
    public async Task<User> CreateNewUser(bool createSeller)
    {
        if (!createSeller)
            return await NewUser();
        return await CreateSeller();
    }
    public async Task<User?> NewUser()
    {
        var userEmail = CreationHelpers.InputForFieldThrow("Insert UserEmail");
        var UserPhoneNumber = CreationHelpers.InputForFieldThrow("Insert Phone Number");
        var BuisnessUser = CreationHelpers.InputForField("Are you a buisness customer? [Y]es/[Any] no", () =>
        {
            var res = Console.ReadKey();
            return res.Key == ConsoleKey.Y;
        });
        var passw = CreationHelpers.InputForFieldThrow("Insert password");
        var user = new User();
        user.password = passw;
        user.UserEmail = userEmail;
        user.UserPhoneNumber = UserPhoneNumber;
        user.ISBuisness = BuisnessUser;
        try
        {
            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();
            return await _ctx.Users.SingleAsync(x => x.password == passw && x.UserPhoneNumber == UserPhoneNumber);
        }
        catch(Exception exc)
        {
            Console.WriteLine("Something Went Wrong");
            Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
            Console.ReadLine();
        }
        return null;
    }
    public async Task<User?> CreateSeller()
    {
        var user = await NewUser();
        try
        {
            var seller = new Seller()
            {
                User = user
            };
            _ctx.Update(seller);
            await _ctx.SaveChangesAsync();
            return user;
        }
        catch(Exception exc)
        {
            Console.WriteLine("Something Went Wrong");
            Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
            Console.ReadLine();
        }
        return null;
    }
}
