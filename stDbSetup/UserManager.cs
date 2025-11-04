// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup;

public class UserManager : Manager<UserManager>
{
    private readonly string[] Options = ["[A] To Alter User", 
                                                "[K] To Delete User",
                                                "[L] To Exit UserManager"];
    public override async Task RunAsync()
    {
        ConsoleKey? input = null;
        while(input != ConsoleKey.L)
        {
            foreach(var alt in Options)
                Console.WriteLine(alt);

            input = Console.ReadKey(true).Key;
            switch (input)
            {
                case ConsoleKey.A:
                    await AlterUserAsync();
                    break;
                case ConsoleKey.K:
                    await DeleteUser();
                    break;
                case ConsoleKey.L:
                    return;
                default:
                    return;
            }
        }
    }

    private async Task DeleteUser()
    {
        var ctx = new ItemsDbContext();
        var items = await ctx.Users.ToListAsync();
        var delete = new UserDelete(ctx);
        var viewCtx = new ItemsDisplayContext<User>(items.Select(x => new DisplayUserDetails(x)));
        ConsoleKey? input = null;
        viewCtx.DisplayCurrentPage(false);
        Console.WriteLine("[E] To Exit Delete");
        UserInspect(viewCtx, delete.DeleteUserAsync, "Delete");
    }
    private void UserInspect(ItemsDisplayContext<User> viewCtx, Func<User, Task> alter,string action)
    {
        var selected = IExpandView.ExpandView(viewCtx);

        if (selected == -1)
            return;

        if(CreationHelpers.InputForFieldKey($"{action} User?"))
        {
            Task.Run(() =>
            {
                alter(viewCtx.GetItem(selected));
            });
        }
    }
    private async Task AlterUserAsync()
    {
        var ctx = new ItemsDbContext();
        var items = await ctx.Users.ToListAsync();
        var viewCtx = new ItemsDisplayContext<User>(items.Select(x => new DisplayUserDetails(x)));
        ConsoleKey? input = null;
        while (input != ConsoleKey.E)
        {
            viewCtx.DisplayCurrentPage(false);
            Console.WriteLine("[E] To Exit Delete");
            var selected = IExpandView.ExpandView(viewCtx);

            if (selected == -1)
                return;

            if(CreationHelpers.InputForFieldKey("Alter User?"))
            {
                var alter = new DisplayAlterUserInfo(viewCtx.GetItem(selected));
                var alterstring = alter.Display(true);
                var userInfo = await new EditUserInfo().InitAsync(alter, ctx, new UserDetailDisplayConfig());
                var selectedField = userInfo.SelectField(alterstring);
                if (selectedField is null)
                {
                    CreationHelpers.LockingReturn("No input returning");
                    return;
                }
                var newValue = CreationHelpers.InputForFieldNClr("insert new value");
                if(newValue is null)
                {
                    CreationHelpers.LockingReturn("No input returning");
                    return;
                }
                await userInfo.AlterFieldAsync(selectedField, newValue);
                
            }
            input = Console.ReadKey(true).Key;
        }
    }
}

