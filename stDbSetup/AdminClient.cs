// See https://aka.ms/new-console-template for more information

using DBModel.Models;

public class AdminClient<T> : Client where T : new()
{
    protected override Menu<ItemHeader> menu { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    private Menu<User> MenuUser { get; set; }
    public override async Task<Menu<ItemHeader>> StartMenuAsync()
    {
        return new AdminMenu();
    }
}
