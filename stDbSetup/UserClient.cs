// See https://aka.ms/new-console-template for more information

using DBModel.Models;

public class UserClient : Client
{
    public UserClient(IEnumerable<ShippingCarriers> carriers, User user) : base()
    {
        menu = new UserMenu(new(), this, carriers);
        this.User = user;
    }
    public UserClient(IEnumerable<ShippingCarriers> carriers) : base()
    {
        menu = new UserMenu(new(), this, carriers);
    }
    protected override Menu<ItemHeader> menu { get; set; }

    public override async Task<Menu<ItemHeader>> StartMenuAsync()
    {
        return this.menu;
    }
}
