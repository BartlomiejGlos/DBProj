// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;


namespace stDbSetup;

public class AlterLocations(ItemsDbContext dbContext, IEnumerable<Location> trackedLocations) : IAlterLocations
{
    public IList<Location> TrackedLocks { get; set; } = trackedLocations.ToList();
    public ItemsDbContext _ctx { get; set; } = dbContext;
    public async Task AlterAddress()
    {
        Console.WriteLine("Insert Element Index to Alter");
        var input = Console.ReadLine();
        int parsed = -1;
        if (int.TryParse(input, out parsed))
        {
            if (parsed > TrackedLocks.ToList().Count && parsed >= 0)
            {
                Console.WriteLine("[1] To alter Country");
                Console.WriteLine("[2] To alter Address");
                Console.WriteLine("[3] To alter Longitude and Lattitude");
                var locInput = Console.ReadLine();
                int locParsed = -1;
                if (int.TryParse(locInput, out locParsed) && locParsed - 1 > 0 && locParsed - 1 < 4)
                {
                    await ChangeLocation(parsed, TrackedLocks.ElementAt(locParsed - 1));
                }
            }
        }
        Console.WriteLine("Could'nt parse Index input, exiting..");
        Console.ReadKey(true);
    }
    public async Task ChangeLocation(int field, Location trackedLocation)
    {

        switch (field)
        {
            case 0:
                await ChangeCountry(trackedLocation);
                break;
            case 1:
                ChangeAddress(trackedLocation);
                break;
            case 2:
                ChangeCoords(trackedLocation);
                break;
        }
        await UpdateSave();
    }
    public async Task UpdateSave()
    {
        _ctx.UpdateRange(TrackedLocks);
        await _ctx.SaveChangesAsync();
    }
    public void ChangeCoords(Location trackedLocation)
    {
        Console.WriteLine("Insert Longitude");
        var longi = Console.ReadLine();
        Console.WriteLine("Insert Lattitude");
        var latti = Console.ReadLine();
        double longitude = 0.0d;
        double lattitude = 0.0d;
        if (double.TryParse(longi, out longitude)
            && double.TryParse(latti, out lattitude))
        {
            trackedLocation.Longitude = longitude;
            trackedLocation.Lattitude = lattitude;
        }
        Console.WriteLine("Lattitude or Longitude insertion wrong, returning");
        Console.ReadKey(true);
    }

    public void ChangeAddress(Location trackedLocation)
    {
        Console.WriteLine("Insert new Address");
        var addres = Console.ReadLine();
        if (addres is not null)
            trackedLocation.Adress = addres;
    }

    public async Task ChangeCountry(Location trackedLocation)
    {
        await _ctx.Entry(trackedLocation).Reference(x => x.Country).LoadAsync();
        var countries = await _ctx.Countries.ToListAsync();
        int i = 0;
        Console.WriteLine("Available Options are: \n");
        Console.WriteLine("Select an Option: \n");
        foreach (var item in countries)
        {
            i++;
            Console.WriteLine($"\t[{i}]: {item.Name}\n");
        }
        var country = Console.ReadLine();
        int parsed = 0;
        if (int.TryParse(country, out parsed))
        {
            if (parsed - 1 >= 0 && parsed < countries.Count)
                trackedLocation.Country = countries[0];
        }
        Console.WriteLine("Could'nt Parse Country Index, returning");
        Console.ReadKey(true);
    }
}

    

