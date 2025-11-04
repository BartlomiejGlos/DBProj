// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;
using Microsoft.EntityFrameworkCore;
using stDbSetup;
using MathNet.Numerics;
using System.ComponentModel.DataAnnotations;

public partial class App
{
    
    public static bool adminClient = false;
    private Client? _client;
    public static readonly long hexWeek = 0x58028E44000;
    ItemsDbContext dbContext { get; set; } = new ItemsDbContext();
    IEnumerable<ShippingCarriers> Carriers { get; set; }
    public async Task<App> InitAsync()
    {
        Carriers = await GetShippingCarriersAsync();
        _client = new UserClient(Carriers);
        return this;
    }
    public App()
    {

    }
    private int ParseInt()
    {
        var input = Helpers.StandardIn(ConsoleColor.White);
        Helpers.StandardWrite("[E] to exit", ConsoleColor.Green);
        var normalized = input.ToLower().Trim();
        while (input != "e")
        {
            int res = 0;
            if (int.TryParse(input, out res))
            {
                return res;
            }
        }
        return -1;
    }
    private async Task HandleSignIn()
    {
        if (_client.IsSignedIn)
        {
            Console.WriteLine("You are already signed in!");
            return;
        }
        _client = await _client.SignInAsync();
        if (_client is null)
        {
            Helpers.ExceptionMessage("Sign in failed");
            Console.Clear();
            Console.ReadKey(true);
            return;
        }
        _client.IsSignedIn = true;
    }
    private bool SelectLocation(IEnumerable<Country> countries)
    {
        int i = 0;
        Helpers.StandardWrite("Select the country you're purchasing from.", ConsoleColor.Green);
        foreach (var item in countries)
        {
            Helpers.DisplayList($"[{i}]: {item.Name}", ConsoleColor.Green);
            i++;
        }
        int country = 0;
        if ((country = ParseInt()) > -1 && country < countries.Count())
        {
            this._client.CurrentCountry = countries.ElementAt(country);
            return true;
        }
        Helpers.ExceptionMessage("No support for the country you selected");
        return false;
    }
    public async Task StartMenuFlowAsync()
    {
        if (_client is null)
        {
            await InitAsync();
        }
        var countries = await GetCountriesAsync();
        if (!SelectLocation(countries))
        {
            return;
        }
        var mostPurchased = await App.GetMostPurchasedItemHeadersAsync(12, _client);
        if (Carriers is null)
        {
            Carriers = await GetShippingCarriersAsync();
        }
        var mainMenu = await _client.StartMenuAsync();
        
        if (_client is UserClient)
        {
            await mainMenu.RunMainMenuAsync(mostPurchased);
        }
        _client = (mainMenu as UserMenu)._client;
        if(_client is AdminClient<ItemHeader>)
        {
            var menu = await _client.StartMenuAsync();
            await menu.RunMainMenuAsync(mostPurchased);
        }
    }
    async Task<IEnumerable<ShippingCarriers>> GetShippingCarriersAsync()
    {
        return await dbContext.ShippingCarriers.Take(5).ToListAsync();
    }
    private async Task<List<Country>> GetCountriesAsync()
    {
        return await new ItemsDbContext().Countries.ToListAsync();
    }
    public static async Task<List<ItemHeader>> GetMostPurchasedItemHeadersAsync(int limit, Client _client)
    {
        var items = await RunQueryByWithinWindow(limit, 0, hexWeek, _client);
        if(items.ToArray().Length < 12)
        {
            var retry = await RunQueryByWithinWindow(limit - items.ToArray().Length, hexWeek, hexWeek * 2, _client);
            if(retry.Count() > 0)
            {
                items.AddRange(retry);
            }
        }
        return items;
    }
    public static async Task<List<ItemHeader>>? RunQueryByWithinWindow(int limit, long StartTicks, long EndTicks, Client _client)
    {
        var start = DateTime.Now.Subtract(new TimeSpan(StartTicks));
        var end = DateTime.Now.Subtract(new TimeSpan(EndTicks));
        var task = new ItemsDbContext();
        var res = await task.ItemHeaders?
            .Where(x => (x.ListedDate <= start
            && x.ListedDate >= end) && x.DeListDate >= DateTime.Now)?
            .Take(limit)?
            .Include(x => x.Item)?
            .ThenInclude(x => x.ItemFamily)?
            .ThenInclude(x=> x.ClassAttribute)?
            .ThenInclude(x=> x.GPCClassification)?
            .ThenInclude(x=> x.Parent)?
            .Include(x => x.Sellers)?
            .Include(x => x.Locations)?
            .Include(x => x.ShippingCarriers)?
            .Include(x=> x.RegisteredVATs)?
            .ThenInclude(x=> x.Country)?
            .ToListAsync();
        var eval = res.SelectMany((x, y) =>
            x.RegisteredVATs.Select(x => x.Country.Id == _client.CurrentCountry.Id),
            (x, y) => new { x, y })
            .Where(x => x.y);
                       
        return eval.Select(x => x.x).Distinct().Where(x=> x.DeListDate > DateTime.Now).ToList();
    }

}

