// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;


namespace stDbSetup;

public interface IAlterLocations
{
    ItemsDbContext _ctx { get; set; }
    IList<Location> TrackedLocks { get; set; }

    Task AlterAddress();
    void ChangeAddress(Location trackedLocation);
    void ChangeCoords(Location trackedLocation);
    Task ChangeCountry(Location trackedLocation);
    Task ChangeLocation(int field, Location trackedLocation);
    Task UpdateSave();
}

    

