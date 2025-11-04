// See https://aka.ms/new-console-template for more information
using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;


namespace stDbSetup;

public class EditUserInfo : AlterInfo<User, DisplayUserDetails>
{
    public EditUserInfo() : base()
    {

    }
    public EditUserInfo(DisplayItem<User> item, ItemsDbContext context, DisplayConfig<User> config) : base(item, context, config)
    {
        context.Entry(Backing).Collection(x => x.Locations).Load();
        _alterLocations = SingleTons.AlterLocationsSingleTon(Backing.Locations.ToList(), context);
    }
    private IAlterLocations _alterLocations;
    /// <summary>
    /// Call to parse out Field.
    /// </summary>
    /// <param name="displayString">string that displays alternatives</param>
    /// <returns></returns>
    
    public override async Task<User> AlterFieldAsync(string? field, string? value)
    {
        switch (field)
        {
            case "UserEmail":
                Backing.UserEmail = value;
                break;
            case "UserPhoneNumber":
                Backing.UserPhoneNumber = value;
                break;
            case "ISBuisness":
                await SetBuisness(value);
                break;
            case "Password":
                Backing.password = value;
                break;
            case "Locations":
                await AlterComplexFieldAsync(field);
                break;
            default:
                Console.WriteLine("Field is Read Only");
                break;
        }
        await UpdateSave();
        return Backing;
    }
    public override async Task<AlterInfo<User, DisplayUserDetails>> InitAsync(DisplayItem<User> item, ItemsDbContext context, DisplayConfig<User> config)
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
        _alterLocations = SingleTons.AlterLocationsSingleTon(Backing.Locations.ToList(), context);
        return this;
    }
    private async Task<User> UpdateSave()
    {
        _ctx.Users.Update(Backing);
        await _ctx.SaveChangesAsync();
        return Backing;
    }
    private async Task SetBuisness(string value)
    {
        bool res = false;
        if (bool.TryParse(value, out res))
            Backing.ISBuisness = res;
        await UpdateSave();
    }
    public override async Task<User> AlterComplexFieldAsync(string field)
    {
        await _alterLocations.AlterAddress();
        return Backing;
    }
}

