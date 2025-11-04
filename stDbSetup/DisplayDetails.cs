// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class DisplayDetails : DisplayItem<OrderDetails>
{
    public DisplayDetails(OrderDetails Item) : base(Item)
    {
    }
    protected override DisplayConfig<OrderDetails> ItemDisplayConfig => new OrderDetailsDisplayConfig();
    public override int ComplexHeight => this.ItemDisplayConfig.DetailedProperties.Length;
    public override int SimplifiedHeight => this.ItemDisplayConfig.SimplifiedProperties.Length;
}
