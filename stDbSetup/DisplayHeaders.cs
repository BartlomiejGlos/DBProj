// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class DisplayHeaders : DisplayItem<ItemHeader>
{
    protected override DisplayConfig<ItemHeader> ItemDisplayConfig => new ItemDisplayConfig();
    public DisplayHeaders(ItemHeader Item) : base(Item)
    {
        this.Display(false);
    }
    public override int ComplexHeight => this.ItemDisplayConfig.DetailedProperties.Length;
    public override int SimplifiedHeight => this.ItemDisplayConfig.DetailedProperties.Length;
}
