// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

public interface IClassificationDelete
{
    public Task RemoveClassifaction(ItemsDbContext ctx, GPCClassificationAttributeJunction junct);
    public Task RemoveChild(ItemsDbContext ctx, GPCClassifications junctParent, GPCClassifications junctChild);
}
