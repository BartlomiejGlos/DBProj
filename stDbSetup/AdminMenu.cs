// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup;

internal class AdminMenu : Menu<ItemHeader>
{
    //GPCDisplay
    private ItemsDisplayContext<GPCClassificationAttributeJunction> _AttributeContext;
    //DisplayUserDetails 
    private ItemsDisplayContext<User> _userContext;
    //DisplayDetails
    private ItemsDisplayContext<OrderDetails> _orderDetailsContext;
    private readonly string[] Options = ["[A] to Manage Users",
                                                "[D] To manage Categories",
                                                "[C] To manage PurchaseDetails",
                                                "[K] To View Most Bought",
                                                "[S] To manage Items"];
    public async override Task<Menu<ItemHeader>> InitAsync(Client client)
    {
        throw new NotImplementedException();
    }
    public async override Task RunMainMenuAsync(IEnumerable<ItemHeader> items)
    {
        while (true)
        {
            foreach(var option in Options)
            {
                Console.WriteLine(option);
            }
            var res = Console.ReadKey(true);
            switch (res.Key)
            {
                case ConsoleKey.A:
                    await DeployManager<UserManager, User>();
                    break;
                case ConsoleKey.D:
                    await DeployManager<ClassificationsManager, GPCClassificationAttributeJunction>(null);
                    break;
                case ConsoleKey.C:
                    await DetailManager();
                    break;
                case ConsoleKey.K:
                    await MostPurchased();
                    break;
                case ConsoleKey.S:
                    await DeployManager<AlterItemManager, ItemHeader>();
                    break;
            }
        }
    }

    private async Task DetailManager()
    {
        throw new NotImplementedException();
    }

    private async Task DeployManager<T, U>() where T : Manager<T>, new() where U: class
    {
        var ctx = new ItemsDbContext();
        var items = await ctx.Set<U>().ToListAsync();
        var displayCtx = new ItemsDisplayContext<U>(items.Select(x=> SingleTons.DisplayItemFactorySingleton(x)));
        displayCtx.DisplayCurrentPage(false);
        Console.Clear();
        displayCtx.DisplayCurrentPage(false);
        IExpandView.ExpandView(displayCtx);
        var manager = SingleTons.MangerFactorySingleton<T>();
        await manager.RunAsync();
    }
    private async Task DeployManager<T, U>(object? i) where T: Manager<T>, new() where U: GPCClassificationAttributeJunction
    {
        var ctx = new ItemsDbContext();
        var items = await ctx.Set<GPCClassificationAttributeJunction>()
            .Include(x=> x.GPCClassification)
                .ThenInclude(x=> x.Child).ToListAsync();
        var displayCtx = 
            new ItemsDisplayContext<GPCClassificationAttributeJunction>
            (items.Select(x=> SingleTons.DisplayItemFactorySingleton(x)));
        displayCtx.DisplayCurrentPage(false);
        Console.Clear();
        displayCtx.DisplayCurrentPage(false);
        IExpandView.ExpandView(displayCtx);
        var manager = SingleTons.MangerFactorySingleton<T>();
        await manager.RunAsync();
 
    }
    private async Task MostPurchased()
    {
        await DapperQuery.GetMostSoldCategoriesAsync();
    }
    private async Task CategoryManager()
    {
        var ctx =new ItemsDbContext();
        var items = 
            await ctx.GPCAttributesJunction.OrderBy(x => x.Id).Take(12).ToListAsync();

        var catManager = 
            new ClassificationsManager(ctx, new ClassificationAdd(), new ClassificationDelete());

        var displayCtx =
            new ItemsDisplayContext<GPCClassificationAttributeJunction>(items.Select(x => new GPCDisplay(x)));
        displayCtx.DisplayCurrentPage(false);
        IExpandView.ExpandView(displayCtx);
        await catManager.RunAsync();
    }
    private async Task UserManager()
    {
        var ctx = new ItemsDbContext();
        var items = await ctx.Users.ToListAsync();
    }
    protected override DisplayItem<ItemHeader> ItemFactory(params object[] args)
    {
        throw new NotImplementedException();
    }
}
