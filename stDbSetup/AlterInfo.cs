// See https://aka.ms/new-console-template for more information
using DBModel;


namespace stDbSetup;

//backing fields should get tied to the supplied context if they're not tracked already..
public abstract class AlterInfo<U, T> where T : DisplayItem<U> where U : class 
{
    protected DisplayConfig<U> Config { get; set; }
    protected ItemsDbContext _ctx;
    public U? Backing { get; set; }
    public DisplayItem<U> DisplayItem { get; set; }
    public AlterInfo()
    {

    }
    public AlterInfo(DisplayItem<U> item, ItemsDbContext context, DisplayConfig<U> config)
    {
        Config = config;
        _ctx = context;
        DisplayItem = (T)item;
        var backingItem = context.Find<U>(DisplayItem
            .GetItem()
            .GetType()
            .GetProperties()
            .Select(x => x.GetValue(DisplayItem.GetItem())));
        if(backingItem is not null)
        {
            Backing = backingItem;
        }
    }
    public virtual async Task<AlterInfo<U, T>> InitAsync(DisplayItem<U> item, ItemsDbContext context, DisplayConfig<U> config)
    {
        DisplayItem = item;
        object props = DisplayItem
           .GetItem()
           .GetType()
           .GetProperties()
           .Select(x => x.GetValue(DisplayItem.GetItem())).First();

       var backingItem = await context.FindAsync<U>(props);

        if(backingItem is not null)
        {
            Backing = backingItem;
        }
        return this;
    }
    public string? SelectField(string displayString)
    {
        var splitinfo = displayString.Split('\n');
        Console.WriteLine("Enter Field to Edit");
        var input = Console.ReadLine();
        int parseResult = -1;
        if (int.TryParse(input, out parseResult)
            && (parseResult < Config.DetailedProperties.Length
                && parseResult > -1))
        {
            var fields = splitinfo[parseResult].Split(":");
            var fieldSplit = fields[1].Split(" ");
            return fieldSplit[2];
        }
        CreationHelpers.LockingReturn("No field selected exiting");
        return null;
    }

    public abstract Task<U> AlterFieldAsync(string field, string value);
    public abstract Task<U> AlterComplexFieldAsync(string field);
}

    

