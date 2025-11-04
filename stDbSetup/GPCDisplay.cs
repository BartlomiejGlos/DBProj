// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class GPCDisplay : DisplayItem<GPCClassificationAttributeJunction>
{
    protected override DisplayConfig<GPCClassificationAttributeJunction> ItemDisplayConfig => new GPCDisplayConfig();
    public override int ComplexHeight => ItemDisplayConfig.DetailedProperties.Length;
    public override int SimplifiedHeight => ItemDisplayConfig.SimplifiedProperties.Length;
    public GPCDisplay(GPCClassificationAttributeJunction Item) : base(Item)
    {
    }
}









