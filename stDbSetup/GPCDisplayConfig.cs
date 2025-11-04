// See https://aka.ms/new-console-template for more information
using DBModel.Models;


namespace stDbSetup;

public class GPCDisplayConfig : DisplayConfig<GPCClassificationAttributeJunction>
{
    public override string[] SimplifiedProperties => [
        "GPCClassification.GPCID",
        "GPCClassification.GPCName"];

    public override string[] DetailedProperties => [
        "GPCClassification.Id",
        "GPCClassification.GPCID",
        "GPCClassification.GPCName",
        "GPCClassification.Description",
        "[GPCClassification.Parent.Parent.GPCID]",
        "[GPCClassification.Child.Child.GPCID]",
        ];
}









