// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;
using Microsoft.EntityFrameworkCore;

using stDbSetup;

public class ClassificationsManager : Manager<ClassificationsManager>
{
    private readonly ItemsDbContext _ctx;
    private readonly IAddClassification _addClassification;
    private readonly IClassificationDelete _deleteClassification;

    public ClassificationsManager(
        ItemsDbContext ctx,
        IAddClassification addClassification,
        IClassificationDelete deleteClassification)
    {
        _ctx = ctx;
        _addClassification = addClassification;
        _deleteClassification = deleteClassification;
    }
    public ClassificationsManager()
    {
        _ctx = new ItemsDbContext();
        _addClassification = new ClassificationAdd();
        _deleteClassification = new ClassificationDelete();
    }
    public override async Task RunAsync()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("Select an operation:");
            Console.WriteLine("[A]: Add Classification");
            Console.WriteLine("[s]: Add Child");
            Console.WriteLine("[D]: Remove Classification");
            Console.WriteLine("[C]: Remove Child Relationship");
            Console.WriteLine("[E]: Exit");
            var key = Console.ReadKey();
            Console.WriteLine();

            switch (key.Key)
            {
                case ConsoleKey.A:
                    await AddClassificationAsync();
                    break;
                case ConsoleKey.D:
                    await RemoveClassificationAsync();
                    break;
                case ConsoleKey.C:
                    await RemoveChildAsync();
                    break;
                case ConsoleKey.E:
                    exit = true;
                    break;
                case ConsoleKey.S:
                    await AddChildAsync();
                    break;
                default:
                    CreationHelpers.LockingReturn("Invalid option. Press any key to continue...");
                    break;
            }
        }
    }
    private async Task AddChildAsync()
    {
        var input = CreationHelpers.InputForField("Insert GCP For Parent");
        long result = -1;
        if(!long.TryParse(input, out result) || result < 0)
        {
            CreationHelpers.InputForFieldKey("Input Incorrect, Returning...");
            return;
        }
        var res = await _ctx.GPCClassification.Where(x => x.GPCID == result).FirstOrDefaultAsync();
        if(res is null)
        {
            CreationHelpers.InputForField("No Such GCP In Database");
            return;
        }
        await _addClassification.AddGPCChildren(res, _ctx);
    }
    private async Task AddClassificationAsync()
    {
        var result = await _addClassification.AddClassification(_ctx);
        if (result is null)
        {
            CreationHelpers.LockingReturn("Addition failed. Press any key to continue...");
        }
        else
        {
            CreationHelpers.LockingReturn("Classification added successfully. Press any key to continue...");
        }
    }
    private async Task RemoveClassificationAsync()
    {
        string? input = CreationHelpers.InputForFieldNClr("Enter the ID of the classification junction to remove:");
        if (string.IsNullOrWhiteSpace(input) || !long.TryParse(input, out long id))
        {
            CreationHelpers.LockingReturn("Invalid input. Press any key to continue...");
            return;
        }
        var junct = await _ctx.GPCAttributesJunction.FindAsync(id);
        if (junct is null)
        {
            CreationHelpers.LockingReturn("Classification not found. Press any key to continue...");
            return;
        }
        await _deleteClassification.RemoveClassifaction(_ctx, junct);
    }
    private async Task RemoveChildAsync()
    {
        string? parentInput = CreationHelpers.InputForFieldNClr("Enter the ID of the parent classification junction:");
        string? childInput = CreationHelpers.InputForFieldNClr("Enter the ID of the child classification junction:");
        if (string.IsNullOrWhiteSpace(parentInput) || !long.TryParse(parentInput, out long parentId))
        {
            CreationHelpers.LockingReturn("Invalid parent input. Press any key to continue...");
            return;
        }
        if (string.IsNullOrWhiteSpace(childInput) || !long.TryParse(childInput, out long childId))
        {
            CreationHelpers.LockingReturn("Invalid child input. Press any key to continue...");
            return;
        }
        var resC =await _ctx.GPCClassification.Where(x => x.GPCID == childId).FirstOrDefaultAsync();
        var resP =await _ctx.GPCClassification.Where(x => x.GPCID == parentId).FirstOrDefaultAsync();
        if (resC is null || resP is null)
        {
            CreationHelpers.LockingReturn("One or both junctions not found. Press any key to continue...");
            return;
        }
        await _deleteClassification.RemoveChild(_ctx, resP, resC);
    }
}

public class AlterItemManager : Manager<AlterItemManager>
{
    private readonly ItemsDbContext _ctx;
    private readonly ItemDelist _delister;

    public AlterItemManager()
    {
        _ctx = new ItemsDbContext();
        _delister = new ItemDelist(_ctx);
    }

    public override async Task RunAsync()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("Select an operation:");
            Console.WriteLine("[E]: Edit an ItemHeader");
            Console.WriteLine("[D]: Delist an ItemHeader");
            Console.WriteLine("[Q]: Exit");

            var key = Console.ReadKey(true);
            Console.WriteLine();

            switch (key.Key)
            {
                case ConsoleKey.E:
                    await EditItemAsync();
                    break;
                case ConsoleKey.D:
                    await DelistItemAsync();
                    break;
                case ConsoleKey.Q:
                    exit = true;
                    break;
                default:
                    CreationHelpers.LockingReturn("Invalid option. Press any key to continue...");
                    break;
            }
        }
    }

    private async Task EditItemAsync()
    {
        var items = await _ctx.ItemHeaders
            .Include(x => x.Item)
            .ThenInclude(x => x.ItemFamily)
            .ThenInclude(x => x.ClassAttribute)
            .ThenInclude(x => x.GPCClassification)
            .ToListAsync();

        if (items.Count == 0)
        {
            CreationHelpers.LockingReturn("No ItemHeaders found. Press any key to continue...");
            return;
        }

        var displayCtx = new ItemsDisplayContext<ItemHeader>(
            items.Select(x => SingleTons.DisplayItemFactorySingleton(x))
        );
        displayCtx.DisplayCurrentPage(false);

        string? indexStr = CreationHelpers.InputForFieldNClr("Select the index of the ItemHeader to edit:");
        if (string.IsNullOrWhiteSpace(indexStr) || !int.TryParse(indexStr, out int index))
        {
            CreationHelpers.LockingReturn("Invalid index. Press any key to continue...");
            return;
        }

        var selectedItem = displayCtx.GetItem(index);
        if (selectedItem == null)
        {
            CreationHelpers.LockingReturn("Invalid selection. Press any key to continue...");
            return;
        }

        var editHelper = new EditItemHeader(_ctx, new DisplayHeaders(selectedItem), new ItemDisplayConfig());
        await editHelper.RunAlterLoop();

        CreationHelpers.LockingReturn("Editing complete. Press any key to continue...");
    }

    private async Task DelistItemAsync()
    {
        var items = await _ctx.ItemHeaders
            .Include(x => x.Item)
            .ToListAsync();

        if (items.Count == 0)
        {
            CreationHelpers.LockingReturn("No ItemHeaders found to delist. Press any key to continue...");
            return;
        }

        var displayCtx = new ItemsDisplayContext<ItemHeader>(
            items.Select(x => SingleTons.DisplayItemFactorySingleton(x))
        );
        displayCtx.DisplayCurrentPage(false);

        string? indexStr = CreationHelpers.InputForFieldNClr("Select the index of the ItemHeader to delist:");
        if (string.IsNullOrWhiteSpace(indexStr) || !int.TryParse(indexStr, out int index))
        {
            CreationHelpers.LockingReturn("Invalid index. Press any key to continue...");
            return;
        }

        var selectedItem = displayCtx.GetItem(index);
        if (selectedItem == null)
        {
            CreationHelpers.LockingReturn("Invalid selection. Press any key to continue...");
            return;
        }

        try
        {
            await _delister.DelistAsync(selectedItem);
            CreationHelpers.LockingReturn("Item delisted successfully. Press any key to continue...");
        }
        catch (Exception ex)
        {
            CreationHelpers.LockingReturn($"Failed to delist item: {ex.Message}");
        }
    }
}
