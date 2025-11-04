// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class DisplayUserDetails : DisplayItem<User>
{
    public DisplayUserDetails(User Item) : base(Item)
    {
    }
    protected override DisplayConfig<User> ItemDisplayConfig => new UserDetailDisplayConfig();
    public override int ComplexHeight => this.ItemDisplayConfig.DetailedProperties.Length;
    public override int SimplifiedHeight => this.ItemDisplayConfig.SimplifiedProperties.Length;
}
