// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup;

using System.Collections.Immutable;
using System.Security;

public abstract class Client
{
    public User User;
    public Country CurrentCountry { get; set; }
    public Cart ShoppingCart { get; set; } = new Cart();
    public bool IsSignedIn { get; set; }
    public ClientType ClientType { get; set; } = ClientType.Unauthenticated;
    protected abstract Menu<ItemHeader> menu { get; set; }
    protected ItemsDbContext ctx = new();
    public virtual async Task<Client?> SignInAsync()
    {
        Client cli = this;
        for(int i = 0; i<5; i++)
        {
            Helpers.DisplayList("[Email:]", ConsoleColor.Green);
            string res = Console.ReadLine();
            Helpers.DisplayList("[Password:]", ConsoleColor.Green);
            string passw = Console.ReadLine();
            cli = await CredentialsCheck(passw, res, 5-i);
            if(cli != null)
            {
                return cli;
            }
        }
        return this;
    }
    public Dictionary<ItemHeader, int> GetQuantities()
    {
        Dictionary<ItemHeader, int> quants = new();
        foreach(var i in this.ShoppingCart.Items)
        {
            if(!quants.TryAdd(i.Item, i.Quantity))
            {
                quants[i.Item] += i.Quantity;
            }
        }
        return quants;
    }
    protected async Task<Client?> CredentialsCheck(string passw, string email, int attmpts)
    {
       var usr = await ctx.Users.Where(x => x.password == passw.ToString() && x.UserEmail == email && x.Deleted == null)
            .Include(x=> x.Locations)
            .ThenInclude(x=> x.Country)
            .ToListAsync();
        if (usr.FirstOrDefault() is null)
        {
            Helpers.ExceptionMessage($"Wrong credentials you have {attmpts} tries remaining.");
        }
        else
        {
            Console.Clear();
            Helpers.StandardWrite("Sign in successfull!", ConsoleColor.Green);
            User = usr.First();
            var carriers = await ctx.ShippingCarriers.ToListAsync();
            this.IsSignedIn = true;
            if (await ctx.Admins.FirstOrDefaultAsync(x=> x.User.Id == usr.First().Id) is not null)
            {
                App.adminClient = true;
                return new AdminClient<ItemHeader>();
            }
            else if (ctx.Sellers.FirstOrDefaultAsync(x=> x.Id == usr.First().Id) is not null)
                return new SellerClient(carriers, this.IsSignedIn, User, CurrentCountry);
            else
                return new UserClient(carriers, User);
        }
        return null;
    }
    public void AddItem(ItemHeader item, int quantity)
    {
        ShoppingCart.AddItem(item, quantity);
    }
    public void ClearCart()
    {
        ShoppingCart.Clear();
    }
    public virtual async Task<Menu<ItemHeader>> StartMenuAsync()
    {
        if(menu != null)
        {
            return menu;
        }
        return await menu.InitAsync(this);
    }
}
