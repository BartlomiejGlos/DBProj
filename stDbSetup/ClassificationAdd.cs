// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup.GPCExcavate;

public class ClassificationAdd : IAddClassification
{
    public async Task<GPCClassificationAttributeJunction?> AddClassification(ItemsDbContext ctx)
    {
        var gpcId = CreationHelpers.InputForFieldNClr("Insert GPCID, gpc will be verified");
        if (gpcId is null)
        {
            Console.WriteLine("nothing inserted, returning...");
            Console.ReadKey(true);
            return null;
        }
        ulong gpcParsed = 0;
        if (!ulong.TryParse(gpcId, out gpcParsed))
        {
            CreationHelpers.LockingReturn("Not a Number quitting operation..");
            return null;
        }
        return await CreateGpcAttrbJunct(gpcParsed, ctx);
    }
    private async Task<GPCClassificationAttributeJunction?> CreateGpcAttrbJunct(ulong code, ItemsDbContext ctx)
    {
        var ctxCla = await CreateClassification(code);
       if (ctxCla is null)
            return null;
       if(CreationHelpers.InputForFieldKey("Add Current Classification?"))
        {
            using(var trans = await ctx.Database.BeginTransactionAsync())
            {
                try
                {
                    var exists =  await ctx.GPCClassification.FirstOrDefaultAsync(x => x.GPCID == ctxCla.GPCID);
                    if(exists is null)
                        ctx.GPCClassification.Add(ctxCla);
                    await ctx.SaveChangesAsync();
                    var outside = await ctx.OutsideAttribute.Where(x => x.Name == "null").FirstOrDefaultAsync();
                    var gpcAttribJunct = 
                    ctx.GPCAttributesJunction.Update(new GPCClassificationAttributeJunction()
                    {
                        GPCClassification = ctxCla,
                        OutsideAttribute = outside,
                    });
                    await ctx.SaveChangesAsync();
                    await gpcAttribJunct.ReloadAsync();
                    await trans.CommitAsync();
                    return gpcAttribJunct.Entity;
                }
                catch (Exception exc)
                {
                    await trans.RollbackAsync();
                    await trans.DisposeAsync();
                    Console.WriteLine("Something went wrong..");
                    Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
                }
            }
        }
        CreationHelpers.LockingReturn("Item not added, returning...");
        return null;
    }
    private async Task<GPCClassifications?> CreateClassification(ulong gpcId)
    {
        var schemaItem = await IterateFile(gpcId);
        if(schemaItem is null)
        {
            CreationHelpers.LockingReturn("Not Official GPC Classification, Cannot be Added, Try Adding as OutsideAttribute or Update GPC file.");
            return null;
        }
        Console.WriteLine($"GPC Classifictaion Found: [{schemaItem.Code}]: {schemaItem.Title} \n\t {schemaItem.Definition}");
        GPCClassifications ctxCla = new GPCClassifications()
        {
            GPCID = (long)schemaItem.Code,
            Description = $"{schemaItem.Definition} \n Excludes: {schemaItem.DefinitionExcludes}",
            GPCName = schemaItem.Title
        };
        return ctxCla;
    }
    private async Task<Schema?> IterateFile(ulong gpcParsed)
    {
        var deserial = await LooseHelpers.DeserializeGPCDoc();
        Schema? item = null;
        List<Task<Schema?>> tasks = new();
        List<(CancellationTokenSource, Task<Schema?>)> cancelTokens = new();
        var topItems = deserial.Schema.ToArray();
        var semaphore = new SemaphoreSlim(11);
        for (int i = 0; i < topItems.Length; i++)
        {
            var token = new CancellationTokenSource();
            var currentTask = FindGPCItem(gpcParsed, topItems[i], semaphore, token);
            cancelTokens.Add((token, currentTask));
            tasks.Add(currentTask);
        }
        while(tasks.Count > 0)
        {
            var finnished = await Task.WhenAny(tasks);
            if((item = await finnished) is not null)
            {
                foreach(var token in cancelTokens)
                {
                    token.Item1.Cancel();
                    token.Item1.Dispose();
                }
                return item;
            }
            tasks.Remove(finnished);
            var remove = cancelTokens.Where(x => x.Item2 == finnished).Single();
            cancelTokens.Remove(remove);
        }
        return null;
    }
    //put me in jail later but right now there's no time to write a n-tree traversal algorithm.
    private Task<Schema?> FindGPCItem(ulong gpcId, Schema schema, SemaphoreSlim semaphore, CancellationTokenSource cancelToken)
    {
       
        return Task.Run<Schema?>(async () =>
        {
            try
            {
                await semaphore.WaitAsync(cancelToken.Token);

                return Traverse(gpcId, schema, cancelToken.Token);
            }
            finally
            {
                semaphore.Release();
            }
        }, cancelToken.Token);
    }
    private Schema? Traverse(ulong gpcId, Schema subStruct, CancellationToken token)
    {
        if(!token.IsCancellationRequested)
        {
            var children = subStruct.Childs.ToArray();
            if (subStruct.Code == gpcId)
            {
                return subStruct;
            }
            for(int i = 0; i < children.Length; i++)
            {
                Schema? schema = null;
               if((schema = Traverse(gpcId, children[i], token)) is not null)
               {
                    return schema;
               }
            }
        }
        return null;
    }
    public async Task AddGPCChildren(GPCClassifications junct, ItemsDbContext ctx)
    {
        var res= await ctx.GPCClassification.FindAsync(junct.Id);
        if(res is null)
        {
            CreationHelpers.LockingReturn("Classification Did not exists in the Database...");
            return;
        }
        await ctx.Entry(res).Collection(x => x.Child).LoadAsync();
        var childToAdd = CreationHelpers.InputForFieldNClr("Insert GPC Code for Child");
        long childParsed = -1;
        if (!long.TryParse(childToAdd, out childParsed))
        {
            CreationHelpers.LockingReturn("Input was not a number, returning");
            return;
        }
        List<Task<GPCClassifications?>> findItem = new();
        findItem.Add(ctx.GPCClassification.Where(x => x.GPCID == childParsed).FirstOrDefaultAsync());
        findItem.Add(Task.Run<GPCClassifications?>(async () =>
        {
            return await CreateClassification((ulong)childParsed);
        }));
        var finnished = await Task.WhenAll(findItem);
        if (finnished[1] is null)
        {
            CreationHelpers.LockingReturn("Child Does not exist, exiting");
            return;
        }
        if (finnished[0] is null && finnished[1] is null)
        {
            CreationHelpers.LockingReturn("Supplied Child Code was invalid... why you make me do unnessecary work?");
            return;
        }
        if ((finnished[0] is null 
            && finnished[1] is not null)
            && CreationHelpers.InputForFieldKey("Child Hasn't been added to DB, do you want to Add it?"))
        {
            using(var trans = await ctx.Database.BeginTransactionAsync())
            {
                try
                {
                    ctx.GPCClassification.Add(finnished[1]!);
                    await ctx.SaveChangesAsync();
                    var selfJunct =
                    new GPCSelfJunction()
                    {
                        Parent = res,
                        Child = finnished[1]
                    };
                    finnished[1]?.Parent?.Add(selfJunct);
                    res.Child?.Add(selfJunct);
                    ctx.GPCClassification.Update(finnished[1]!);
                    await ctx.SaveChangesAsync();
                    await trans.CommitAsync();
                }
                catch(Exception exc)
                {
                    await trans.RollbackAsync();
                    await trans.DisposeAsync();
                    Console.WriteLine("Something went wrong...");
                    Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
                }
                CreationHelpers.LockingReturn("Child Added");
                return;
            }
        }
        if (finnished[0] is not null)
        {
            using(var trans=  await ctx.Database.BeginTransactionAsync())
            {
                try
                {
                    var ctxjunct = new GPCSelfJunction()
                    {
                        Parent = res,
                        Child = finnished[0]
                    };
                    ctx.GPCJunction.Add(ctxjunct);
                    await ctx.SaveChangesAsync();
                }
                catch(Exception exc)
                {
                    await trans.RollbackAsync();
                    await trans.DisposeAsync();
                    Console.WriteLine("Something went wrong...");
                    Console.WriteLine($"{exc.Message}\n {exc.InnerException}");
                }
            }
            CreationHelpers.LockingReturn("Child Added");
            return;
        }
    }
}
