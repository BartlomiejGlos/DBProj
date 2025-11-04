// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

public class ClassificationDelete : IClassificationDelete
{
    public async Task RemoveClassifaction(ItemsDbContext ctx, GPCClassificationAttributeJunction junct)
    {
        var exists = await ctx.GPCAttributesJunction.FindAsync(junct.Id);
        if (exists is null)
        {
            CreationHelpers.LockingReturn("Classification does not exist in the Database...");
            return;
        }
        await ctx.Entry(exists).Reference(x => x.GPCClassification).LoadAsync();

        using (var trans = await ctx.Database.BeginTransactionAsync())
        {
            try
            {
                ctx.GPCAttributesJunction.Remove(exists);
                ctx.GPCClassification.Remove(exists.GPCClassification!);
                await ctx.SaveChangesAsync();
                await trans.CommitAsync();
                CreationHelpers.LockingReturn("Classification removed.");
            }
            catch (Exception exc)
            {
                await trans.RollbackAsync();
                await trans.DisposeAsync();
                Console.WriteLine("Something went wrong...");
                Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
            }
        }
    }

    public async Task RemoveChild(ItemsDbContext ctx, GPCClassifications junctParent, GPCClassifications junctChild)
    {
        var parentJunct = await ctx.GPCClassification.FindAsync(junctParent.Id);
        if (parentJunct is null)
        {
            CreationHelpers.LockingReturn("Parent classification does not exist in the Database...");
            return;
        }

        await ctx.Entry(parentJunct).Collection(x => x.Child).LoadAsync();

        var selfJunct = parentJunct?.Child?
            .FirstOrDefault(x => x.Child?.GPCID == junctChild?.GPCID);
        if (selfJunct is null)
        {
            CreationHelpers.LockingReturn("Child relationship not found.");
            return;
        }

        using (var trans = await ctx.Database.BeginTransactionAsync())
        {
            try
            {
                ctx.GPCJunction.Remove(selfJunct);
                await ctx.SaveChangesAsync();
                await trans.CommitAsync();
                CreationHelpers.LockingReturn("Child relationship removed.");
            }
            catch (Exception exc)
            {
                await trans.RollbackAsync();
                await trans.DisposeAsync();
                Console.WriteLine("Something went wrong...");
                Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
            }
        }
    }
}
